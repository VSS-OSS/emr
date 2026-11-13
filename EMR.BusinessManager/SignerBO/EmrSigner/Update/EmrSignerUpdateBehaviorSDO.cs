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
using EMR.SDO;

namespace EMR.BusinessManager.SignerBO.EmrSigner.Update
{
    class EmrSignerUpdateBehaviorSDO : BusinessBase, IExecute
    {
        private List<EMR_SIGNER> recentSigners = new List<EMR_SIGNER>();
        private EmrSignerSDO entity;
        private bool isRun = false;

        internal EmrSignerUpdateBehaviorSDO(EmrSignerSDO data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignerUpdateBehaviorSDO(CommonParam param, EmrSignerSDO data)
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
                EMR_SIGNER raw = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && IsNotNull(this.entity.EmrSigner);
                valid = valid && EmrSignerCheckVerifyId.Verify(param, this.entity.EmrSigner.ID, ref raw);
                valid = valid && EmrSignerCheckVerifyValidData.Verify(param, this.entity.EmrSigner);
                valid = valid && EmrSignerCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignerCheckVerifyExistsLoginname.Verify(param, this.entity.EmrSigner.LOGINNAME, this.entity.EmrSigner.ID);
                if (valid)
                {
                    if (EMR.ConfigManager.EmrSignCFG.HSM_INTEGRATE_OPTION == ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_ESIGNCLOUD && 
                        raw!= null && this.entity.EmrSigner.HSM_USER_CODE != raw.HSM_USER_CODE)
                    {
                        string afterCryptPcode = BVTimHN.ConvertUtil.cryptPcode(this.entity.EmrSigner.HSM_USER_CODE);
                        if (!String.IsNullOrEmpty(afterCryptPcode))
                            this.entity.EmrSigner.HSM_USER_CODE = afterCryptPcode;
                    }
                    if (!String.IsNullOrWhiteSpace(this.entity.ImgBase64Data))
                    {
                        this.entity.EmrSigner.SIGN_IMAGE = Convert.FromBase64String(this.entity.ImgBase64Data);
                    }
                    else
                    {
                        this.entity.EmrSigner.SIGN_IMAGE = null;
                    }
                    if (!DAOWorker.EmrSignerDAO.Update(this.entity.EmrSigner))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSigner__SuaThatBai);
                        throw new Exception("Sua EMR_SIGNER that bai");
                    }
                    result = true;
                    this.entity.EmrSigner.SIGN_IMAGE = null;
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
