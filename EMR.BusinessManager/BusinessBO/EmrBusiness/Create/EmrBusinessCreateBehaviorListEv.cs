using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrBusiness;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.BusinessBO.EmrBusiness.Create
{
    class EmrBusinessCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_BUSINESS> recentBusinesss = new List<EMR_BUSINESS>();
        private List<EMR_BUSINESS> entity;
        private bool isRun = false;

        internal EmrBusinessCreateBehaviorListEv(List<EMR_BUSINESS> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrBusinessCreateBehaviorListEv(CommonParam param, List<EMR_BUSINESS> data)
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
                valid = valid && EmrBusinessCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    foreach (EMR_BUSINESS data in this.entity)
                    {
                        valid = valid && EmrBusinessCheckVerifyExistsCode.Verify(param, data.BUSINESS_CODE, null);
                    }
                    if (valid)
                    {
                        if (!DAOWorker.EmrBusinessDAO.CreateList(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrBusiness__TaoThatBai);
                            throw new Exception("Tao EMR_BUSINESS that bai");
                        }
                        result = true;
                        this.recentBusinesss.AddRange(this.entity);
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
                if (IsNotNullOrEmpty(this.recentBusinesss))
                {
                    if (!DAOWorker.EmrBusinessDAO.TruncateList(this.recentBusinesss))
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
