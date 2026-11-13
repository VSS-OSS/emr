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
    class EmrExamCategoryDeleteBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_EXAM_CATEGORY> recentDevices = new List<EMR_EXAM_CATEGORY>();
        private List<EMR_EXAM_CATEGORY> entity;
        private bool isRun = false;

        internal EmrExamCategoryDeleteBehaviorListEv(List<EMR_EXAM_CATEGORY> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrExamCategoryDeleteBehaviorListEv(CommonParam param, List<EMR_EXAM_CATEGORY> data)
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
                List<EMR_EXAM_CATEGORY> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                valid = valid && EmrExamCategoryCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                valid = valid && EmrExamCategoryCheckVerifyIsUnlock.Verify(param, listRaw);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_EXAM_CATEGORY, EMR_EXAM_CATEGORY>();
                    List<EMR_EXAM_CATEGORY> befores = AutoMapper.Mapper.Map<List<EMR_EXAM_CATEGORY>>(listRaw);

                    if (!DAOWorker.EmrExamCategoryDAO.DeleteList(listRaw))
                    {
                        throw new Exception("Xoa EMR_EXAM_CATEGORY that bai");
                    }
                    result = true;
                    this.recentDevices.AddRange(befores);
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
                if (IsNotNullOrEmpty(this.recentDevices))
                {
                    if (!DAOWorker.EmrExamCategoryDAO.UpdateList(this.recentDevices))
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
