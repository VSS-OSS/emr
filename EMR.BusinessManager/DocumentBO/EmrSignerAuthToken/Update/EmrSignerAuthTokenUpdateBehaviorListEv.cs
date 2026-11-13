using EMR.CheckBusiness.EmrAttachment;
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

namespace EMR.BusinessManager.DocumentBO.EmrSignerAuthToken.Update
{
    class EmrSignerAuthTokenUpdateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_SIGNER_AUTH_TOKEN> recentSignAuths = new List<EMR_SIGNER_AUTH_TOKEN>();
        private List<EMR_SIGNER_AUTH_TOKEN> entity;
        private List<EMR_SIGNER_AUTH_TOKEN> befores;
        private bool isRun = false;

        internal EmrSignerAuthTokenUpdateBehaviorListEv(List<EMR_SIGNER_AUTH_TOKEN> data, List<EMR_SIGNER_AUTH_TOKEN> beforeUpdates)
            : base()
        {
            this.entity = data;
            this.befores = beforeUpdates;
        }

        internal EmrSignerAuthTokenUpdateBehaviorListEv(CommonParam param, List<EMR_SIGNER_AUTH_TOKEN> data, List<EMR_SIGNER_AUTH_TOKEN> beforeUpdates)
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
                List<EMR_SIGNER_AUTH_TOKEN> listRaw = null;
                valid = valid && IsNotNullOrEmpty(this.entity);
                if (IsNotNullOrEmpty(this.befores))
                {
                    listRaw = this.befores;
                }
                else
                {
                    valid = valid && EmrSignerAuthTokenCheckVerifyId.Verify(param, this.entity.Select(s => s.ID).ToList(), ref listRaw);
                }
                valid = valid && EmrSignerAuthTokenCheckVerifyIsUnlock.Verify(param, listRaw);
                valid = valid && EmrSignerAuthTokenCheckVerifyValidData.Verify(param, this.entity);
                if (valid)
                {
                    if (!DAOWorker.EmrSignerAuthTokenDAO.UpdateList(this.recentSignAuths))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSignAuthToken__SuaThatBai);
                        throw new Exception("Sua EMR_ATTACHMENT that bai");
                    }
                    result = true;
                    this.recentSignAuths.AddRange(listRaw);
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
                if (IsNotNullOrEmpty(this.recentSignAuths))
                {
                    if (!DAOWorker.EmrSignerAuthTokenDAO.UpdateList(this.recentSignAuths))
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
