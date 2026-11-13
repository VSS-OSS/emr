using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrExamCategory;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.EmrExamCategoryBO.EmrExamCategory.Update
{
    class EmrExamCategoryUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_EXAM_CATEGORY> recentDatas = new List<EMR_EXAM_CATEGORY>();
        private List<EMR_EXAM_CATEGORY> entity;
        private List<EMR_EXAM_CATEGORY> befores;
        private bool isRun = false;

        internal EmrExamCategoryUpdateBehaviorListEv(List<EMR_EXAM_CATEGORY> data, List<EMR_EXAM_CATEGORY> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrExamCategoryUpdateBehaviorListEv(CommonParam param, List<EMR_EXAM_CATEGORY> data, List<EMR_EXAM_CATEGORY> beforeUpdates)
            : base(param)
        {
            this.entity = data;
            this.befores = beforeUpdates;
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
                    resultData = this.entity;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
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
                bool valid = true;
                List<EMR_EXAM_CATEGORY> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrExamCategoryCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrExamCategoryCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrExamCategoryCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_EXAM_CATEGORY data in this.entity)
                    {
                        
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrExamCategoryDAO.UpdateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrExamCategory_CapNhatThatBai);
                            throw new Exception("Sua EMR_EXAM_CATEGORY that bai");
                        }
                        result = true;
                        this.recentDatas.AddRange(listRaw);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        void IExecute.Rollback()
        {
            this.RollbackData();
        }

        private void RollbackData()
        {
            try
            {
                if (IsNotNullOrEmpty(this.recentDatas))
                {
                    if (!DAOWorker.EmrExamCategoryDAO.UpdateList(this.recentDatas))
                    {
                        LogSystem.Warn("Rollback that bai. Kiem tra lai du lieu");
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
