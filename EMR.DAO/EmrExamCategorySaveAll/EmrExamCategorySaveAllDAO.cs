using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.EFMODEL.Decorator;
using EMR.SDO;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Transactions;

namespace EMR.DAO.EmrExamCategorySaveAll
{
    /// <summary>
    /// DAO chuyen biet cho API SaveAll cau hinh phan loai xet nghiem.
    ///
    /// Chua TOAN BO logic transaction:
    /// - 1 AppContext duy nhat cho ca batch
    /// - 1 ctx.Database.BeginTransaction() bao quanh moi thao tac
    /// - SaveChanges() goi 2 lan (sau Add NEW de lay ID, va sau khi Update/Delete xong)
    ///   nhung van trong 1 transaction duy nhat -> dung chu spec "Single EF transaction"
    /// - Throw exception bat ky o giua -> trans.Rollback() -> rollback toan bo
    ///
    /// LUU Y: bypass BridgeDAO nen khong co decorator chay tu dong.
    /// Phai goi tay AppCreatorDecorator/CreatorDecorator/GroupCodeDecorator/IsActiveDecorator/IsDeleteDecorator.
    /// </summary>
    public partial class EmrExamCategorySaveAllDAO : EntityBase
    {
        public EmrExamCategorySaveAllDAO() : base() { }

        public bool SaveAll(
            EmrExamCategorySaveAllSDO request,
            out List<EMR_EXAM_CATEGORY> savedCategories,
            out List<EMR_DOCUMENT_PAIR_RULE> savedRules,
            out Dictionary<long, long> tempIdMap)
        {
            savedCategories = new List<EMR_EXAM_CATEGORY>();
            savedRules = new List<EMR_DOCUMENT_PAIR_RULE>();
            tempIdMap = new Dictionary<long, long>();

            if (request == null) throw new ArgumentNullException("request");

            string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
            string defaultGroupCode = Inventec.Token.ResourceSystem.ResourceTokenManager.GetGroupCode();

            // EF5 + Oracle: dung TransactionScope voi 1 AppContext duy nhat.
            // Vi chi co 1 connection, KHONG promote distributed transaction (khong can MSDTC).
            // Tat ca SaveChanges() trong scope se enroll vao cung 1 transaction local.
            using (var scope = new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions { IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted }))
            using (var ctx = new AppContext())
            {
                try
                {
                    var categories = request.Categories ?? new List<EmrExamCategoryItemSDO>();
                    var rules = request.Rules ?? new List<EmrDocumentPairRuleItemSDO>();

                    var catDeleted = categories.Where(IsDeleted).ToList();
                    var catNew = categories.Where(IsNew).ToList();
                    var catUpdated = categories.Where(IsUpdated).ToList();
                    var ruleDeleted = rules.Where(IsDeleted).ToList();
                    var ruleNew = rules.Where(IsNew).ToList();
                    var ruleUpdated = rules.Where(IsUpdated).ToList();

                    // Track rule da bi cascade soft delete tu category bi xoa, de tranh xoa lai
                    var cascadedRuleIds = new HashSet<long>();

                    // ===== 1. Soft delete categories DELETED + cascade rule =====
                    foreach (var c in catDeleted)
                    {
                        var raw = ctx.EMR_EXAM_CATEGORY.Find(c.ID);
                        if (raw == null)
                            throw new Exception("Khong tim thay EMR_EXAM_CATEGORY.ID = " + c.ID + " de soft delete");

                        raw.IS_DELETE = 1;
                        ApplyModifier(raw, loginName);
                        ctx.Entry(raw).State = EntityState.Modified;

                        // Cascade soft delete cac rule active thuoc category nay
                        var childRules = ctx.EMR_DOCUMENT_PAIR_RULE
                            .Where(r => r.EXAM_CATEGORY_ID == raw.ID
                                     && (!r.IS_DELETE.HasValue || r.IS_DELETE.Value != 1))
                            .ToList();
                        foreach (var r in childRules)
                        {
                            r.IS_DELETE = 1;
                            ApplyModifier(r, loginName);
                            ctx.Entry(r).State = EntityState.Modified;
                            cascadedRuleIds.Add(r.ID);
                        }
                    }

                    // ===== 2. Add categories NEW =====
                    // Sau buoc nay phai SaveChanges() de DB trigger/sequence sinh ID,
                    // tu do build tempIdMap cho rule NEW tham chieu
                    var newCategoryEntities = new List<EMR_EXAM_CATEGORY>();
                    foreach (var c in catNew)
                    {
                        var entity = BuildCategoryNewEntity(c, loginName, defaultGroupCode);
                        ctx.EMR_EXAM_CATEGORY.Add(entity);
                        newCategoryEntities.Add(entity);
                    }

                    if (newCategoryEntities.Count > 0)
                    {
                        // Flush de lay ID — VAN nam trong cung 1 TransactionScope (chua Complete)
                        ctx.SaveChanges();

                        for (int i = 0; i < catNew.Count; i++)
                        {
                            var src = catNew[i];
                            var saved = newCategoryEntities[i];
                            if (src.TEMP_ID.HasValue && src.TEMP_ID.Value < 0)
                            {
                                if (tempIdMap.ContainsKey(src.TEMP_ID.Value))
                                    throw new Exception("TEMP_ID trung trong batch: " + src.TEMP_ID);
                                tempIdMap[src.TEMP_ID.Value] = saved.ID;
                            }
                            savedCategories.Add(saved);
                        }
                    }

                    // ===== 3. Update categories UPDATED =====
                    foreach (var c in catUpdated)
                    {
                        var raw = ctx.EMR_EXAM_CATEGORY.Find(c.ID);
                        if (raw == null)
                            throw new Exception("Khong tim thay EMR_EXAM_CATEGORY.ID = " + c.ID + " de update");

                        ApplyCategoryChange(raw, c);
                        ApplyModifier(raw, loginName);
                        ctx.Entry(raw).State = EntityState.Modified;
                        savedCategories.Add(raw);
                    }

                    // ===== 4. Map TEMP_ID am cho rule NEW =====
                    foreach (var r in ruleNew)
                    {
                        if (r.EXAM_CATEGORY_ID.HasValue && r.EXAM_CATEGORY_ID.Value < 0)
                        {
                            long realId;
                            if (!tempIdMap.TryGetValue(r.EXAM_CATEGORY_ID.Value, out realId))
                                throw new Exception("Rule NEW tham chieu TEMP_ID khong ton tai: " + r.EXAM_CATEGORY_ID);
                            r.EXAM_CATEGORY_ID = realId;
                        }
                    }

                    // ===== 5. Soft delete rules DELETED (loai bot rule da bi cascade buoc 1) =====
                    foreach (var r in ruleDeleted)
                    {
                        if (cascadedRuleIds.Contains(r.ID)) continue; // da xoa o cascade

                        var raw = ctx.EMR_DOCUMENT_PAIR_RULE.Find(r.ID);
                        if (raw == null)
                            throw new Exception("Khong tim thay EMR_DOCUMENT_PAIR_RULE.ID = " + r.ID + " de soft delete");

                        raw.IS_DELETE = 1;
                        ApplyModifier(raw, loginName);
                        ctx.Entry(raw).State = EntityState.Modified;
                    }

                    // ===== 6. Add rules NEW =====
                    var newRuleEntities = new List<EMR_DOCUMENT_PAIR_RULE>();
                    foreach (var r in ruleNew)
                    {
                        var entity = BuildRuleNewEntity(r, loginName, defaultGroupCode);
                        ctx.EMR_DOCUMENT_PAIR_RULE.Add(entity);
                        newRuleEntities.Add(entity);
                    }

                    // ===== 7. Update rules UPDATED =====
                    foreach (var r in ruleUpdated)
                    {
                        var raw = ctx.EMR_DOCUMENT_PAIR_RULE.Find(r.ID);
                        if (raw == null)
                            throw new Exception("Khong tim thay EMR_DOCUMENT_PAIR_RULE.ID = " + r.ID + " de update");

                        ApplyRuleChange(raw, r);
                        ApplyModifier(raw, loginName);
                        ctx.Entry(raw).State = EntityState.Modified;
                        savedRules.Add(raw);
                    }

                    // ===== 8. SaveChanges + Complete TransactionScope =====
                    ctx.SaveChanges();

                    // Sau SaveChanges: rule NEW da co ID thuc -> them vao response
                    foreach (var saved in newRuleEntities) savedRules.Add(saved);

                    scope.Complete();
                    return true;
                }
                catch (Exception ex)
                {
                    // scope dispose ma chua Complete() -> tu dong rollback
                    LogSystem.Error("EmrExamCategorySaveAllDAO.SaveAll that bai - rollback toan bo", ex);
                    throw;
                }
            }
        }

        // ----- Helpers: classify ROW_STATE -----

        private static bool IsNew(EmrExamCategoryItemSDO c)
        {
            return string.Equals(c.ROW_STATE, RowStateSDO.NEW, StringComparison.OrdinalIgnoreCase);
        }
        private static bool IsUpdated(EmrExamCategoryItemSDO c)
        {
            return string.Equals(c.ROW_STATE, RowStateSDO.UPDATED, StringComparison.OrdinalIgnoreCase);
        }
        private static bool IsDeleted(EmrExamCategoryItemSDO c)
        {
            return string.Equals(c.ROW_STATE, RowStateSDO.DELETED, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsNew(EmrDocumentPairRuleItemSDO r)
        {
            return string.Equals(r.ROW_STATE, RowStateSDO.NEW, StringComparison.OrdinalIgnoreCase);
        }
        private static bool IsUpdated(EmrDocumentPairRuleItemSDO r)
        {
            return string.Equals(r.ROW_STATE, RowStateSDO.UPDATED, StringComparison.OrdinalIgnoreCase);
        }
        private static bool IsDeleted(EmrDocumentPairRuleItemSDO r)
        {
            return string.Equals(r.ROW_STATE, RowStateSDO.DELETED, StringComparison.OrdinalIgnoreCase);
        }

        // ----- Helpers: build entity NEW (replicate BridgeDAO.Create() decorator chain) -----

        private static EMR_EXAM_CATEGORY BuildCategoryNewEntity(EmrExamCategoryItemSDO src, string loginName, string defaultGroupCode)
        {
            var entity = new EMR_EXAM_CATEGORY
            {
                CATEGORY_CODE = src.CATEGORY_CODE,
                CATEGORY_NAME = src.CATEGORY_NAME,
                NUM_ORDER = src.NUM_ORDER,
                GROUP_CODE = string.IsNullOrWhiteSpace(src.GROUP_CODE) ? defaultGroupCode : src.GROUP_CODE,
                CREATE_TIME = NowYyyyMMddHHmmss(),
            };

            AppCreatorDecorator.Set<EMR_EXAM_CATEGORY>(entity);
            CreatorDecorator.Set<EMR_EXAM_CATEGORY>(entity, loginName);
            IsActiveDecorator.Set<EMR_EXAM_CATEGORY>(entity);
            IsDeleteDecorator.Set<EMR_EXAM_CATEGORY>(entity);
            return entity;
        }

        private static EMR_DOCUMENT_PAIR_RULE BuildRuleNewEntity(EmrDocumentPairRuleItemSDO src, string loginName, string defaultGroupCode)
        {
            var entity = new EMR_DOCUMENT_PAIR_RULE
            {
                EXAM_CATEGORY_ID = src.EXAM_CATEGORY_ID,
                PATTERN = src.PATTERN,
                MATCH_TYPE = src.MATCH_TYPE,
                KEY_EXTRACTOR = src.KEY_EXTRACTOR,
                NUM_ORDER = src.NUM_ORDER,
                GROUP_CODE = string.IsNullOrWhiteSpace(src.GROUP_CODE) ? defaultGroupCode : src.GROUP_CODE,
                CREATE_TIME = NowYyyyMMddHHmmss(),
            };

            AppCreatorDecorator.Set<EMR_DOCUMENT_PAIR_RULE>(entity);
            CreatorDecorator.Set<EMR_DOCUMENT_PAIR_RULE>(entity, loginName);
            IsActiveDecorator.Set<EMR_DOCUMENT_PAIR_RULE>(entity);
            IsDeleteDecorator.Set<EMR_DOCUMENT_PAIR_RULE>(entity);
            return entity;
        }

        // ----- Helpers: apply change UPDATED -----

        private static void ApplyCategoryChange(EMR_EXAM_CATEGORY raw, EmrExamCategoryItemSDO src)
        {
            raw.CATEGORY_CODE = src.CATEGORY_CODE;
            raw.CATEGORY_NAME = src.CATEGORY_NAME;
            raw.NUM_ORDER = src.NUM_ORDER;
            if (!string.IsNullOrWhiteSpace(src.GROUP_CODE))
                raw.GROUP_CODE = src.GROUP_CODE;
        }

        private static void ApplyRuleChange(EMR_DOCUMENT_PAIR_RULE raw, EmrDocumentPairRuleItemSDO src)
        {
            raw.EXAM_CATEGORY_ID = src.EXAM_CATEGORY_ID;
            raw.PATTERN = src.PATTERN;
            raw.MATCH_TYPE = src.MATCH_TYPE;
            raw.KEY_EXTRACTOR = src.KEY_EXTRACTOR;
            raw.NUM_ORDER = src.NUM_ORDER;
            if (!string.IsNullOrWhiteSpace(src.GROUP_CODE))
                raw.GROUP_CODE = src.GROUP_CODE;
        }

        // ----- Helpers: modifier / time -----

        private static void ApplyModifier<T>(T entity, string loginName) where T : class
        {
            AppModifierDecorator.Set<T>(entity);
            ModifierDecorator.Set<T>(entity, loginName);

            // MODIFY_TIME khong co decorator -> set thu cong
            var pi = typeof(T).GetProperty("MODIFY_TIME");
            if (pi != null)
            {
                pi.SetValue(entity, (long?)NowYyyyMMddHHmmss());
            }
        }

        private static long NowYyyyMMddHHmmss()
        {
            return long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss"));
        }
    }
}
