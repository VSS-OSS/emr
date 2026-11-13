using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using EMR.CheckBusiness.EmrPatientCertificate;

namespace EMR.BusinessManager.PatientBO.EmrPatientCertificate.Update
{
    class EmrPatientCertificateUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_PATIENT_CERTIFICATE> recentPatientCertificates = new List<EMR_PATIENT_CERTIFICATE>();
        private EMR_PATIENT_CERTIFICATE entity;
        private EMR_PATIENT_CERTIFICATE before;
        private bool isRun = false;

        internal EmrPatientCertificateUpdateBehaviorEv(EMR_PATIENT_CERTIFICATE data, EMR_PATIENT_CERTIFICATE beforeUpdate)
            : base()
        {
            this.entity = data;
            this.before = beforeUpdate;
        }

        internal EmrPatientCertificateUpdateBehaviorEv(CommonParam param, EMR_PATIENT_CERTIFICATE data, EMR_PATIENT_CERTIFICATE beforeUpdate)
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
                EMR_PATIENT_CERTIFICATE raw = null;
                valid = valid && IsNotNull(this.entity);
                if (this.before == null)
                {
                    valid = valid && EmrPatientCertificateCheckVerifyId.Verify(param, this.entity.ID, ref raw);
                }
                else
                {
                    raw = this.before;
                }
                valid = valid && EmrPatientCertificateCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrPatientCertificateCheckVerifyIsUnlock.Verify(param, raw);
                if (valid)
                {
                    //if (EMR.ConfigManager.EmrSignCFG.HSM_INTEGRATE_OPTION == ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_ESIGNCLOUD &&
                    //    raw != null && this.entity.HSM_USER_CODE != raw.HSM_USER_CODE)
                    //{
                    //    string afterCryptPcode = BVTimHN.ConvertUtil.cryptPcode(this.entity.HSM_USER_CODE);
                    //    if (!String.IsNullOrEmpty(afterCryptPcode))
                    //        this.entity.HSM_USER_CODE = afterCryptPcode;
                    //}
                    if (!DAOWorker.EmrPatientCertificateDAO.Update(this.entity))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrSigner__SuaThatBai);
                        throw new Exception("Sua EMR_PATIENT_CERTIFICATE that bai");
                    }
                    result = true;
                    this.recentPatientCertificates.Add(raw);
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
                if (IsNotNullOrEmpty(this.recentPatientCertificates))
                {
                    if (!DAOWorker.EmrPatientCertificateDAO.UpdateList(this.recentPatientCertificates))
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
