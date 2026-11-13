using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrSigner;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;

namespace EMR.BusinessManager.SignerBO.EmrSigner.Update
{
    class EmrSignerUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_SIGNER> recentSigners = new List<EMR_SIGNER>();
        private EMR_SIGNER entity;
        private EMR_SIGNER before;
        private bool isRun = false;

        internal EmrSignerUpdateBehaviorEv(EMR_SIGNER data, EMR_SIGNER beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrSignerUpdateBehaviorEv(CommonParam param, EMR_SIGNER data, EMR_SIGNER beforeUpdate)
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
                EMR_SIGNER raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrSignerCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrSignerCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrSignerCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignerCheckVerifyExistsLoginname.Verify(param, this.entity.LOGINNAME, this.entity.ID);
                if (valid)
                {
                    if (EMR.ConfigManager.EmrSignCFG.HSM_INTEGRATE_OPTION == ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_ESIGNCLOUD &&
                        raw != null && this.entity.HSM_USER_CODE != raw.HSM_USER_CODE)
                    {
                        string afterCryptPcode = BVTimHN.ConvertUtil.cryptPcode(this.entity.HSM_USER_CODE);
                        if (!String.IsNullOrEmpty(afterCryptPcode))
                            this.entity.HSM_USER_CODE = afterCryptPcode;
                    }
                    if (!DAOWorker.EmrSignerDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSigner__SuaThatBai);
                        throw new Exception("Sua EMR_SIGNER that bai");
                    }
                    result = true;
                    this.recentSigners.Add(raw);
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
                if (IsNotNullOrEmpty(this.recentSigners))
                {
                    if (!DAOWorker.EmrSignerDAO.UpdateList(this.recentSigners))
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
