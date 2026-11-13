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

namespace EMR.BusinessManager.SignerBO.EmrSigner.Create
{
    class EmrSignerCreateBehaviorSDO : BusinessBase, IExecute
    {
        private List<EMR_SIGNER> recentSigners = new List<EMR_SIGNER>();
        private EmrSignerSDO entity;
        private bool isRun = false;

        internal EmrSignerCreateBehaviorSDO(EmrSignerSDO data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignerCreateBehaviorSDO(CommonParam param, EmrSignerSDO data)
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
                valid = valid && IsNotNull(this.entity.EmrSigner);
                valid = valid && EmrSignerCheckVerifyValidData.Verify(param, this.entity.EmrSigner);
                valid = valid && EmrSignerCheckVerifyExistsLoginname.Verify(param, this.entity.EmrSigner.LOGINNAME, null);
                if (valid)
                {
                    if (EMR.ConfigManager.EmrSignCFG.HSM_INTEGRATE_OPTION == ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_ESIGNCLOUD
                        && !String.IsNullOrEmpty(this.entity.EmrSigner.HSM_USER_CODE))
                    {
                        string afterCryptPcode = BVTimHN.ConvertUtil.cryptPcode(this.entity.EmrSigner.HSM_USER_CODE);
                        if (!String.IsNullOrEmpty(afterCryptPcode))
                            this.entity.EmrSigner.HSM_USER_CODE = afterCryptPcode;
                    }
                    if (!String.IsNullOrWhiteSpace(this.entity.ImgBase64Data))
                    {
                        this.entity.EmrSigner.SIGN_IMAGE = Convert.FromBase64String(this.entity.ImgBase64Data);
                    }
                    if (!DAOWorker.EmrSignerDAO.Create(this.entity.EmrSigner))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSigner__TaoThatBai);
                        throw new Exception("Tao EMR_SIGNER that bai");
                    }
                    result = true;
                    this.entity.EmrSigner.SIGN_IMAGE = null;
                    this.recentSigners.Add(this.entity.EmrSigner);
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
                    if (!DAOWorker.EmrSignerDAO.TruncateList(this.recentSigners))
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
