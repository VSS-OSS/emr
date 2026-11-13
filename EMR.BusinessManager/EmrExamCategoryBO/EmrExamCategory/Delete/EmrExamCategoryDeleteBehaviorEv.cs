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

namespace EMR.BusinessManager.EmrExamCategoryBO.EmrExamCategory.Delete
{
    class EmrExamCategoryDeleteBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_EXAM_CATEGORY> recentDatas = new List<EMR_EXAM_CATEGORY>();
        private EMR_EXAM_CATEGORY entity;
        private bool isRun = false;

        internal EmrExamCategoryDeleteBehaviorEv(EMR_EXAM_CATEGORY data)
            : base()
        {
            this.entity = data;
        }

        internal EmrExamCategoryDeleteBehaviorEv(CommonParam param, EMR_EXAM_CATEGORY data)
            : base(param)
        {
            this.entity = data;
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
                EMR_EXAM_CATEGORY raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrExamCategoryCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                valid = valid && EmrExamCategoryCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_EXAM_CATEGORY, EMR_EXAM_CATEGORY>();
                    EMR_EXAM_CATEGORY before = AutoMapper.Mapper.Map<EMR_EXAM_CATEGORY>(raw);

                    if (!DAOWorker.EmrExamCategoryDAO.Delete(raw))
                    {
                        throw new Exception("Xoa EMR_EXAM_CATEGORY that bai");
                    }
                    result = true;
                    this.recentDatas.Add(before);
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
