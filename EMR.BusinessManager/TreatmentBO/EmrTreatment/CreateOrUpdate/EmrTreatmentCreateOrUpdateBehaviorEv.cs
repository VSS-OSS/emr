using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.CheckBusiness.EmrTreatment;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.UTILITY;
using System.Threading;
using EMR.GetManager.GetPatientBO.EmrPatientCertificate.Ev;
using EMR.GetManager.GetPatientBO;
using EMR.GetManager.GetDocumentBO.EmrDocument.Ev;
using EMR.GetManager.GetDocumentBO;
using System.Configuration;

namespace EMR.BusinessManager.TreatmentBO.EmrTreatment.CreateOrUpdate
{
    class EmrTreatmentCreateOrUpdateBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_TREATMENT> recentTreatments = new List<EMR_TREATMENT>();
        private EMR_TREATMENT entity;
        private bool isRun = false;

        internal EmrTreatmentCreateOrUpdateBehaviorEv(EMR_TREATMENT data)
            : base()
        {
            this.entity = data;
        }

        internal EmrTreatmentCreateOrUpdateBehaviorEv(CommonParam param, EMR_TREATMENT data)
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
                EMR_TREATMENT rawData = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrTreatmentCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && EmrTreatmentCheckVerifyCode.VerifyNoSetError(param, this.entity.TREATMENT_CODE, ref rawData);
                valid = valid && EMR.CheckBusiness.License.LicenseCheck.Verify(param, this.entity.MEDI_ORG_CODE, Constant.APPLICATION_CODE);
                if (valid)
                {
                    if (rawData != null)
                    {
                        Inventec.Common.Logging.LogSystem.Info("Sua EMR_TREATMENT");
                        bool isUpdateFolderName = !string.Equals(rawData.FIRST_NAME, this.entity.FIRST_NAME) || !string.Equals(rawData.LAST_NAME, this.entity.LAST_NAME);
                        UpdateData(rawData, this.entity);
                        if (String.IsNullOrWhiteSpace(rawData.STORAGE_FOLDER_NAME))
                        {
                            EMR_DOCUMENT tmp = new EMR_DOCUMENT { TREATMENT_CODE = rawData.TREATMENT_CODE };
                            rawData.STORAGE_FOLDER_NAME = Generator.DocumentSaveFolderGenerator.GetFolderName(rawData, tmp);
                        }
                        else
                        {
                            if (isUpdateFolderName)
                            {
                                EmrDocumentFilterQuery filter = new EmrDocumentFilterQuery();
                                filter.TREATMENT_ID = rawData.ID;
                                List<EMR_DOCUMENT> lstDocument = new GetDocumentBusiness().Get<List<EMR_DOCUMENT>>(filter);
                                if (!IsNotNullOrEmpty(lstDocument))
                                {
                                    rawData.VIR_PATIENT_NAME = "";
                                    EMR_DOCUMENT tmp = new EMR_DOCUMENT { TREATMENT_CODE = rawData.TREATMENT_CODE };
                                    rawData.STORAGE_FOLDER_NAME = Generator.DocumentSaveFolderGenerator.GetFolderName(rawData, tmp, isUpdateFolderName);
                                }
                            }
                        }
                        
                        if (!DAOWorker.EmrTreatmentDAO.Update(rawData))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrTreatment__SuaThatBai);
                            throw new Exception("Sua EMR_TREATMENT that bai");
                        }
                    }
                    else
                    {
                        Inventec.Common.Logging.LogSystem.Info("Tao EMR_TREATMENT");
                        //entity truyền lên luôn không có nên không để xử lý chung.
                        if (String.IsNullOrWhiteSpace(this.entity.STORAGE_FOLDER_NAME))
                        {
                            EMR_DOCUMENT tmp = new EMR_DOCUMENT { TREATMENT_CODE = this.entity.TREATMENT_CODE };
                            this.entity.STORAGE_FOLDER_NAME = Generator.DocumentSaveFolderGenerator.GetFolderName(this.entity, tmp);
                        }

                        if (!DAOWorker.EmrTreatmentDAO.Create(this.entity))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrTreatment__TaoThatBai);
                            throw new Exception("Tao EMR_TREATMENT that bai");
                        }
                    }

                    this.entity = rawData;
                    string cmcCaUrl = ConfigurationManager.AppSettings["Inventec.Sign.Cmcca.BaseUrl"];
                    //tao thread Thực hiện tạo/sửa thông tin chứng thư của bệnh nhân
                    if (rawData != null || this.entity != null && !string.IsNullOrWhiteSpace(cmcCaUrl))
                    {
                        Thread thread = new Thread(new ParameterizedThreadStart(this.ThreadProcessCreateUpdatePatientCertificate));
                        EMR_TREATMENT threadData = new EMR_TREATMENT();
                        threadData = rawData != null ? rawData : this.entity;
                        thread.Start(threadData);
                    }

                    //gửi lên cloud
                    new Sync.EmrCloud.CreateOrUpdateTreatment().Run(this.entity);

                    result = true;
                    this.recentTreatments.Add(this.entity);
                }
                Inventec.Common.Logging.LogSystem.Info("CreateOrUpdate: " + valid + " " + result);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ThreadProcessCreateUpdatePatientCertificate(object threadData)
        {
            try
            {
                EMR_TREATMENT td = (EMR_TREATMENT)threadData;
                if (!String.IsNullOrWhiteSpace(td.CCCD_NUMBER))
                {
                    EmrPatientCertificateFilterQuery filter = new EmrPatientCertificateFilterQuery();
                    filter.PATIENT_CODE = td.PATIENT_CODE;
                    List<EMR_PATIENT_CERTIFICATE> cer = new GetPatientBusiness().Get<List<EMR_PATIENT_CERTIFICATE>>(filter);
                    if (IsNotNullOrEmpty(cer))
                    {
                        bool isUpdate = false;
                        EMR_PATIENT_CERTIFICATE patientCer = cer.FirstOrDefault();
                        if (!string.IsNullOrWhiteSpace(td.PERSON_CODE))
                        {
                            patientCer.PERSON_CODE = td.PERSON_CODE;
                            isUpdate = true;
                        }
                        if (patientCer.CCCD_NUMBER != td.CCCD_NUMBER)
                        {
                            patientCer.CCCD_NUMBER = td.CCCD_NUMBER;
                            isUpdate = true;
                        }
                        if (isUpdate && !DAOWorker.EmrPatientCertificateDAO.Update(patientCer))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrPatientCertificate__SuaThatBai);
                            throw new Exception("Sua EMR_PATIENT_CERTIFICATE that bai");
                        }
                    }
                    else
                    {
                        EMR_PATIENT_CERTIFICATE patientCer = new EMR_PATIENT_CERTIFICATE();
                        patientCer.PATIENT_CODE = td.PATIENT_CODE;
                        patientCer.PERSON_CODE = td.PERSON_CODE;
                        patientCer.CCCD_NUMBER = td.CCCD_NUMBER;
                        if (!DAOWorker.EmrPatientCertificateDAO.Create(patientCer))
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.EmrPatientCertificate__TaoThatBai);
                            throw new Exception("Tao EMR_PATIENT_CERTIFICATE that bai");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        void UpdateData(EMR_TREATMENT raw, EMR_TREATMENT dto)
        {
            raw.BRANCH_CODE = dto.BRANCH_CODE;
            raw.CARD_CODE = dto.CARD_CODE;
            raw.CLINICAL_IN_TIME = dto.CLINICAL_IN_TIME;
            raw.CURRENT_DEPARTMENT_CODE = dto.CURRENT_DEPARTMENT_CODE;
            raw.CURRENT_DEPARTMENT_NAME = dto.CURRENT_DEPARTMENT_NAME;
            raw.DATA_STORE_CODE = dto.DATA_STORE_CODE;
            raw.DATA_STORE_NAME = dto.DATA_STORE_NAME;
            raw.DOB = dto.DOB;
            raw.END_CODE = dto.END_CODE;
            raw.FIRST_NAME = dto.FIRST_NAME;
            raw.GENDER_CODE = dto.GENDER_CODE;
            raw.GENDER_NAME = dto.GENDER_NAME;
            raw.HEIN_CARD_NUMBER = dto.HEIN_CARD_NUMBER;
            raw.HEIN_TREATMENT_TYPE_CODE = dto.HEIN_TREATMENT_TYPE_CODE;
            raw.ICD_CODE = dto.ICD_CODE;
            raw.ICD_NAME = dto.ICD_NAME;
            raw.ICD_SUB_CODE = dto.ICD_SUB_CODE;
            raw.ICD_TEXT = dto.ICD_TEXT;
            raw.IN_CODE = dto.IN_CODE;
            raw.IN_DATE = dto.IN_DATE;
            raw.IN_TIME = dto.IN_TIME;
            raw.IS_EMERGENCY = dto.IS_EMERGENCY;
            raw.IS_HAS_NOT_DAY_DOB = dto.IS_HAS_NOT_DAY_DOB;
            raw.LAST_NAME = dto.LAST_NAME;
            raw.OUT_CODE = dto.OUT_CODE;
            raw.OUT_DATE = dto.OUT_DATE;
            raw.OUT_TIME = dto.OUT_TIME;
            raw.PATIENT_TYPE_CODE = dto.PATIENT_TYPE_CODE;
            raw.PATIENT_TYPE_NAME = dto.PATIENT_TYPE_NAME;
            raw.STORE_CODE = dto.STORE_CODE;
            raw.STORE_DATE = dto.STORE_DATE;
            raw.STORE_TIME = dto.STORE_TIME;
            raw.TREATMENT_END_TYPE_CODE = dto.TREATMENT_END_TYPE_CODE;
            raw.TREATMENT_END_TYPE_NAME = dto.TREATMENT_END_TYPE_NAME;
            raw.TREATMENT_RESULT_CODE = dto.TREATMENT_RESULT_CODE;
            raw.TREATMENT_RESULT_NAME = dto.TREATMENT_RESULT_NAME;
            raw.TREATMENT_TYPE_CODE = dto.TREATMENT_TYPE_CODE;
            raw.TREATMENT_TYPE_NAME = dto.TREATMENT_TYPE_NAME;
            raw.PERSON_CODE = dto.PERSON_CODE;
            raw.CCCD_DATE = dto.CCCD_DATE;
            raw.CCCD_NUMBER = dto.CCCD_NUMBER;
            raw.CCCD_PLACE = dto.CCCD_PLACE;
            raw.APPROVAL_STORE_STT_ID = dto.APPROVAL_STORE_STT_ID;
            raw.APPROVAL_TIME = dto.APPROVAL_TIME;

            //ghép mã bệnh nhân sẽ thay đổi
            if (!String.IsNullOrWhiteSpace(raw.PATIENT_CODE) && !String.IsNullOrWhiteSpace(dto.PATIENT_CODE) && !raw.PATIENT_CODE.Equals(dto.PATIENT_CODE))
            {
                raw.PATIENT_CODE = dto.PATIENT_CODE;
            }
        }

        void IExecute.Rollback()
        {
            //Nothing
        }
    }
}
