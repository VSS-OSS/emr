using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.CheckBusiness.EmrDocumentPairRule;
using EMR.CheckBusiness.EmrExamCategory;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace EMR.BusinessManager.EmrExamCategoryBO.EmrExamCategory.SaveAll
{
    /// <summary>
    /// Behavior mong cho API SaveAll cau hinh phan loai xet nghiem.
    /// Trach nhiem:
    /// - Validate batch (CheckBusiness goi 2 lan: category + rule).
    /// - Goi DAO SaveAll (DAO chua transaction logic).
    /// - Invalidate cache PairRuleResolver theo cac GROUP_CODE bi anh huong (sau khi DAO Commit).
    /// - Build response gop categories + rules da luu (kem ID thuc).
    /// </summary>
    class EmrExamCategorySaveAllBehaviorEv : BusinessBase, IExecute
    {
        private EmrExamCategorySaveAllSDO request;
        private EmrExamCategorySaveAllResultSDO resultSdo;
        private bool isRun = false;

        internal EmrExamCategorySaveAllBehaviorEv(EmrExamCategorySaveAllSDO data)
            : base()
        {
            this.request = data;
        }

        internal EmrExamCategorySaveAllBehaviorEv(CommonParam param, EmrExamCategorySaveAllSDO data)
            : base(param)
        {
            this.request = data;
        }

        bool IExecute.Run()
        {
            return this.Run();
        }

        bool IExecute.Run(ref object resultData)
        {
            bool result = false;
            try
            {
                if (this.Run())
                {
                    resultData = this.resultSdo;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                resultData = null;
            }
            return result;
        }

        private bool Run()
        {
            bool result = false;
            try
            {
                if (this.isRun)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__NghiepVuDaDuocXuLy);
                    LogSystem.Error("Nghiep vu da duoc xu ly, khong cho phep xu ly lai");
                    return false;
                }
                this.isRun = true;

                if (!IsNotNull(this.request))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                    return false;
                }

                // Normalize GROUP_CODE tu token neu FE khong gui
                // -> validator + DAO + cache invalidation deu thay gia tri da normalize
                string defaultGroupCode = Inventec.Token.ResourceSystem.ResourceTokenManager.GetGroupCode();
                if (this.request.Categories != null)
                {
                    foreach (var c in this.request.Categories)
                    {
                        if (string.IsNullOrWhiteSpace(c.GROUP_CODE)) c.GROUP_CODE = defaultGroupCode;

                        // Nhan ID am nhu TEMP_ID khi FE dung ID lam temp thay vi gui TEMP_ID rieng
                        // (NEW + ID < 0 + khong co TEMP_ID -> TEMP_ID = ID)
                        if (string.Equals(c.ROW_STATE, RowStateSDO.NEW, StringComparison.OrdinalIgnoreCase)
                            && c.ID < 0
                            && (!c.TEMP_ID.HasValue || c.TEMP_ID.Value == 0))
                        {
                            c.TEMP_ID = c.ID;
                        }
                    }
                }
                if (this.request.Rules != null)
                {
                    foreach (var r in this.request.Rules)
                        if (string.IsNullOrWhiteSpace(r.GROUP_CODE)) r.GROUP_CODE = defaultGroupCode;
                }

                // 1. Validate FULL truoc khi cham DB
                if (!EmrExamCategoryCheckVerifySaveAll.Verify(param, this.request))    return false;
                if (!EmrDocumentPairRuleCheckVerifySaveAll.Verify(param, this.request)) return false;

                // 2. Goi DAO SaveAll — toan bo DB op trong 1 EF transaction
                List<EMR_EXAM_CATEGORY> savedCategories;
                List<EMR_DOCUMENT_PAIR_RULE> savedRules;
                Dictionary<long, long> tempIdMap;
                bool ok;
                try
                {
                    ok = DAOWorker.EmrExamCategorySaveAllDAO.SaveAll(
                        this.request, out savedCategories, out savedRules, out tempIdMap);
                }
                catch (Exception ex)
                {
                    // DAO da rollback. Set bug tong quan, log chi tiet.
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuDauVaoKhongHopLe);
                    LogSystem.Error("EmrExamCategorySaveAll: DAO throw - rollback toan bo", ex);
                    param.HasException = true;
                    return false;
                }
                if (!ok)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuDauVaoKhongHopLe);
                    return false;
                }

                // 3. Invalidate cache theo tat ca GROUP_CODE bi anh huong (chi sau khi commit thanh cong)
                var groupCodes = new HashSet<string>();
                if (this.request.Categories != null)
                {
                    foreach (var c in this.request.Categories)
                        if (!string.IsNullOrWhiteSpace(c.GROUP_CODE)) groupCodes.Add(c.GROUP_CODE);
                }
                if (this.request.Rules != null)
                {
                    foreach (var r in this.request.Rules)
                        if (!string.IsNullOrWhiteSpace(r.GROUP_CODE)) groupCodes.Add(r.GROUP_CODE);
                }
                foreach (var g in groupCodes) PairRuleResolver.InvalidateCache(g);

                // 4. Build response
                this.resultSdo = new EmrExamCategorySaveAllResultSDO
                {
                    Categories = savedCategories,
                    Rules = savedRules
                };
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        void IExecute.Rollback()
        {
            // No-op. DAO da rollback EF transaction noi tai khi throw.
            // Khong co trang thai trung gian de phuc hoi.
        }
    }
}
