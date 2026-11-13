using EMR.DAO.Base;
using EMR.DAO.StagingObject;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EMR.CheckBusiness.EmrExamCategory
{
    /// <summary>
    /// Validate batch Categories trong request SaveAll. Chi validate item co ROW_STATE NEW/UPDATED.
    /// DELETED/UNCHANGED bo qua.
    /// </summary>
    public class EmrExamCategoryCheckVerifySaveAll
    {
        public static bool Verify(CommonParam param, EmrExamCategorySaveAllSDO request)
        {
            bool result = true;
            try
            {
                if (request == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                    return false;
                }
                var categories = request.Categories ?? new List<EmrExamCategoryItemSDO>();

                // Item active = NEW + UPDATED (khong tinh DELETED/UNCHANGED)
                var activeItems = categories.Where(IsNewOrUpdated).ToList();

                // 1. Validate tung field bat buoc
                // GROUP_CODE khong check o day: Behavior da normalize tu token neu FE thieu
                foreach (var c in activeItems)
                {
                    if (string.IsNullOrWhiteSpace(c.CATEGORY_CODE))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                        Inventec.Common.Logging.LogSystem.Warn("EMR_EXAM_CATEGORY thieu CATEGORY_CODE");
                        return false;
                    }
                    if (string.IsNullOrWhiteSpace(c.CATEGORY_NAME))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                        Inventec.Common.Logging.LogSystem.Warn("EMR_EXAM_CATEGORY thieu CATEGORY_NAME");
                        return false;
                    }
                    if (c.NUM_ORDER < 1)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                        Inventec.Common.Logging.LogSystem.Warn("EMR_EXAM_CATEGORY NUM_ORDER < 1");
                        return false;
                    }
                }

                // 2. ID hop le voi ROW_STATE
                foreach (var c in categories)
                {
                    if (IsNew(c) && c.ID > 0)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                        Inventec.Common.Logging.LogSystem.Warn("Category ROW_STATE = NEW nhung ID > 0");
                        return false;
                    }
                    if ((IsUpdated(c) || IsDeleted(c)) && c.ID <= 0)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__IdDuLieuKhongChinhXac);
                        Inventec.Common.Logging.LogSystem.Warn("Category ROW_STATE = UPDATED/DELETED nhung ID <= 0");
                        return false;
                    }
                }

                // 3. Validate theo tung GROUP_CODE: NUM_ORDER, CATEGORY_CODE unique
                var deletedIdsInBatch = new HashSet<long>(
                    categories.Where(IsDeleted).Select(x => x.ID));
                var groupKeys = activeItems.Select(c => c.GROUP_CODE).Distinct().ToList();
                foreach (var groupCode in groupKeys)
                {
                    var itemsInGroup = activeItems.Where(c => c.GROUP_CODE == groupCode).ToList();

                    // Load DB categories active trong group de check count + uniqueness
                    // Luu y: EF + Oracle khi groupCode = null se generate SQL "= NULL" (khong match row nao).
                    // Phai dung IS NULL explicit cho case groupCode null.
                    List<EMR_EXAM_CATEGORY> dbCategories;
                    try
                    {
                        var so = new EmrExamCategorySO();
                        if (groupCode == null)
                        {
                            so.listEmrExamCategoryExpression.Add(x =>
                                x.GROUP_CODE == null
                                && (!x.IS_DELETE.HasValue || x.IS_DELETE.Value != 1));
                        }
                        else
                        {
                            var groupCodeLocal = groupCode;
                            so.listEmrExamCategoryExpression.Add(x =>
                                x.GROUP_CODE == groupCodeLocal
                                && (!x.IS_DELETE.HasValue || x.IS_DELETE.Value != 1));
                        }
                        dbCategories = DAOWorker.EmrExamCategoryDAO.Get(so, param) ?? new List<EMR_EXAM_CATEGORY>();
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(ex);
                        param.HasException = true;
                        return false;
                    }

                    // Tong so item active sau khi save = (DB record con lai sau soft delete) + (NEW trong batch)
                    // UPDATED da co trong dbCategories -> khong cong them
                    int deletedFromDbInGroup = dbCategories.Count(x => deletedIdsInBatch.Contains(x.ID));
                    int newInBatchInGroup = itemsInGroup.Count(IsNew);
                    int totalAfterSaveInGroup = dbCategories.Count - deletedFromDbInGroup + newInBatchInGroup;

                    // 3a. NUM_ORDER <= tong item active sau save (trong group)
                    foreach (var c in itemsInGroup)
                    {
                        if (c.NUM_ORDER > totalAfterSaveInGroup)
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                            Inventec.Common.Logging.LogSystem.Warn(string.Format(
                                "Category NUM_ORDER ({0}) > tong item active sau save trong group ({1})",
                                c.NUM_ORDER, totalAfterSaveInGroup));
                            return false;
                        }
                    }

                    // 3b. NUM_ORDER khong trung trong group (trong batch)
                    var dupNum = itemsInGroup.GroupBy(c => c.NUM_ORDER).FirstOrDefault(g => g.Count() > 1);
                    if (dupNum != null)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                        Inventec.Common.Logging.LogSystem.Warn(string.Format(
                            "Category NUM_ORDER trung trong group {0}: {1}", groupCode, dupNum.Key));
                        return false;
                    }

                    // 3c. CATEGORY_CODE unique trong batch (cung group)
                    var dupCode = itemsInGroup
                        .GroupBy(c => (c.CATEGORY_CODE ?? "").Trim().ToUpper())
                        .FirstOrDefault(g => g.Count() > 1);
                    if (dupCode != null)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                        Inventec.Common.Logging.LogSystem.Warn(string.Format(
                            "Category CATEGORY_CODE trung trong batch group {0}: {1}", groupCode, dupCode.Key));
                        return false;
                    }

                    // 3d. CATEGORY_CODE unique vs DB (loai chinh ID dang UPDATED + cac category dang DELETED trong batch)
                    foreach (var c in itemsInGroup)
                    {
                        var code = (c.CATEGORY_CODE ?? "").Trim().ToUpper();
                        long? selfId = IsUpdated(c) ? (long?)c.ID : null;

                        bool dupInDb = dbCategories.Any(x =>
                            (x.CATEGORY_CODE ?? "").Trim().ToUpper() == code
                            && (selfId == null || x.ID != selfId.Value)
                            && !deletedIdsInBatch.Contains(x.ID));

                        if (dupInDb)
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuKhongChinhXac);
                            Inventec.Common.Logging.LogSystem.Warn(string.Format(
                                "Category CATEGORY_CODE trung voi record da ton tai trong DB: {0} (group {1})",
                                c.CATEGORY_CODE, groupCode));
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                param.HasException = true;
            }
            return result;
        }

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
        private static bool IsNewOrUpdated(EmrExamCategoryItemSDO c)
        {
            return IsNew(c) || IsUpdated(c);
        }
    }
}
