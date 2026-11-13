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
    class EmrSignerCreateBehaviorListEv : BusinessBase, IExecute
    {
        private List<EMR_SIGNER> recentSigners = new List<EMR_SIGNER>();
        private List<EMR_SIGNER> CreateData = new List<EMR_SIGNER>();
        private List<EmrSignerSDO> entity;
        private bool isRun = false;

        internal EmrSignerCreateBehaviorListEv(List<EmrSignerSDO> data)
            : base()
        {
            this.entity = data;
        }

        internal EmrSignerCreateBehaviorListEv(CommonParam param, List<EmrSignerSDO> data)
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
                valid = valid && Check();
                if (valid)
                {
                    foreach (var data in this.entity)
                    {
                        if (EMR.ConfigManager.EmrSignCFG.HSM_INTEGRATE_OPTION == ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_ESIGNCLOUD
                            && !String.IsNullOrEmpty(data.EmrSigner.HSM_USER_CODE))
                        {
                            string afterCryptPcode = BVTimHN.ConvertUtil.cryptPcode(data.EmrSigner.HSM_USER_CODE);
                            if (!String.IsNullOrEmpty(afterCryptPcode))
                                data.EmrSigner.HSM_USER_CODE = afterCryptPcode;
                        }
                    }
                    if (!DAOWorker.EmrSignerDAO.CreateList(this.CreateData))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSigner__TaoThatBai);
                        throw new Exception("Tao EMR_SIGNER that bai");
                    }
                    result = true;
                    this.recentSigners.AddRange(this.CreateData);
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

        private bool Check()
        {
            bool result = false;
            try
            {
                bool valid = true;
                foreach (var emrSigner in this.entity)
                {
                    valid = valid && IsNotNull(emrSigner);
                    valid = valid && EmrSignerCheckVerifyValidData.Verify(param, emrSigner.EmrSigner);
                    valid = valid && EmrSignerCheckVerifyExistsLoginname.Verify(param, emrSigner.EmrSigner.LOGINNAME, null);
                    if (valid)
                    {
                        if (EMR.ConfigManager.EmrSignCFG.HSM_INTEGRATE_OPTION == ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_ESIGNCLOUD
                            && !String.IsNullOrEmpty(emrSigner.EmrSigner.HSM_USER_CODE))
                        {
                            string afterCryptPcode = BVTimHN.ConvertUtil.cryptPcode(emrSigner.EmrSigner.HSM_USER_CODE);
                            if (!String.IsNullOrEmpty(afterCryptPcode))
                                emrSigner.EmrSigner.HSM_USER_CODE = afterCryptPcode;
                        }
                        if (!String.IsNullOrWhiteSpace(emrSigner.ImgBase64Data))
                        {
                            emrSigner.EmrSigner.SIGN_IMAGE = Convert.FromBase64String(emrSigner.ImgBase64Data);
                        }
                    }
                }

                if (valid)
                {
                    this.CreateData.AddRange(this.entity.Select(o => o.EmrSigner));
                    result = true;
                }
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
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
