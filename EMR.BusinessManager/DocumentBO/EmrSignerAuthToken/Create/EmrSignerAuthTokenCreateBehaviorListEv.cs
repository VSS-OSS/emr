using EMR.CheckBusiness.EmrSign;
using EMR.CheckBusiness.EmrSignerAuthToken;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrSignerAuthToken.Create
{
    class EmrSignerAuthTokenCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_SIGNER_AUTH_TOKEN> recentSigns = new List<EMR_SIGNER_AUTH_TOKEN>();
        private List<EMR_SIGNER_AUTH_TOKEN> entity;
        private bool isRun = false;

        internal EmrSignerAuthTokenCreateBehaviorListEv(List<EMR_SIGNER_AUTH_TOKEN> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignerAuthTokenCreateBehaviorListEv(CommonParam param, List<EMR_SIGNER_AUTH_TOKEN> data)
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
                valid = valid && EmrSignerAuthTokenCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    if (!DAOWorker.EmrSignerAuthTokenDAO.CreateList(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSignAuthToken__TaoThatBai);
                        throw new Exception("Tao EMR_SIGNER_AUTH_TOKEN that bai");
                    }
                    result = true;
                    this.recentSigns.AddRange(this.entity);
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
                if (IsNotNullOrEmpty(this.recentSigns))
                {
                    if (!DAOWorker.EmrSignerAuthTokenDAO.TruncateList(this.recentSigns))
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
