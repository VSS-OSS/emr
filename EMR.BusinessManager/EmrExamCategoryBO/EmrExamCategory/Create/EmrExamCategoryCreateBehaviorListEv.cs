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

namespace EMR.BusinessManager.EmrExamCategoryBO.EmrExamCategory.Create
{
    class EmrExamCategoryCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_EXAM_CATEGORY> recentDevices = new List<EMR_EXAM_CATEGORY>();
        private List<EMR_EXAM_CATEGORY> entity;
        private bool isRun = false;

        internal EmrExamCategoryCreateBehaviorListEv(List<EMR_EXAM_CATEGORY> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrExamCategoryCreateBehaviorListEv(CommonParam param, List<EMR_EXAM_CATEGORY> data)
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
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrExamCategoryCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_EXAM_CATEGORY data in this.entity)
                    {
                        
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrExamCategoryDAO.CreateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrExamCategory_ThemMoiThatBai);
                            throw new Exception("Tao EMR_EXAM_CATEGORY that bai");
                        }
                        result = true;
                        this.recentDevices.AddRange(this.entity);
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
                if (IsNotNullOrEmpty(this.recentDevices))
                {
                    if (!DAOWorker.EmrExamCategoryDAO.TruncateList(this.recentDevices))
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
