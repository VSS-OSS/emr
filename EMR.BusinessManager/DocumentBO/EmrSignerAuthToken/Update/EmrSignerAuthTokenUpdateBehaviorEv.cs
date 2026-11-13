using EMR.BusinessManager.EventLogUtil;
using EMR.CheckBusiness.EmrAttachment;
using EMR.CheckBusiness.EmrSign;
using EMR.CheckBusiness.EmrSignerAuthToken;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrSignerAuthToken.Update
{
    class EmrSignerAuthTokenUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_SIGNER_AUTH_TOKEN> recentSignAuth = new List<EMR_SIGNER_AUTH_TOKEN>();
        private EMR_SIGNER_AUTH_TOKEN entity;
        private EMR_SIGNER_AUTH_TOKEN before;
        private bool isRun = false;

        internal EmrSignerAuthTokenUpdateBehaviorEv(EMR_SIGNER_AUTH_TOKEN data, EMR_SIGNER_AUTH_TOKEN beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrSignerAuthTokenUpdateBehaviorEv(CommonParam param, EMR_SIGNER_AUTH_TOKEN data, EMR_SIGNER_AUTH_TOKEN beforeUpdate)
            : base(param)
        {
            this.entity = data;
            this.before = beforeUpdate;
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
                EMR_SIGNER_AUTH_TOKEN raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrSignerAuthTokenCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrSignerAuthTokenCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrSignerAuthTokenCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    if (!DAOWorker.EmrSignerAuthTokenDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSignAuthToken__SuaThatBai);
                        throw new Exception("Sua EMR_SIGNER_AUTH_TOKEN that bai");
                    }
                    result = true;
                    this.recentSignAuth.Add(raw);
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
                if (IsNotNullOrEmpty(this.recentSignAuth))
                {
                    if (!DAOWorker.EmrSignerAuthTokenDAO.UpdateList(this.recentSignAuth))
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
