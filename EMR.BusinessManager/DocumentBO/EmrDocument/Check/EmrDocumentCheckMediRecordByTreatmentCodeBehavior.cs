using EMR.CheckBusiness.EmrTreatment;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrDocument.V;
using EMR.GetManager.GetDocumentBO.EmrDocumentType.Ev;
using EMR.GetManager.Manager;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Check
{
    class EmrDocumentCheckMediRecordByTreatmentCodeBehavior : BusinessBase, IExecute
    {
        private string entity;
        private MediRecordCheckingResultSDO resultData;
        private bool isRun = false;

        internal EmrDocumentCheckMediRecordByTreatmentCodeBehavior(string data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentCheckMediRecordByTreatmentCodeBehavior(CommonParam param, string data)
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
                    resultData = this.resultData;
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
                EMR_TREATMENT treatment = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrTreatmentCheckVerifyCode.Verify(param, this.entity, ref treatment);
                if (valid)
                {
                    this.resultData = new MediRecordCheckingResultSDO();

                    EmrDocumentTypeFilterQuery typeFilter = new EmrDocumentTypeFilterQuery();
                    typeFilter.IS_ACTIVE = Constant.IS_TRUE;
                    List<EMR_DOCUMENT_TYPE> documentTypes = new EmrDocumentTypeGetManager(param).Get<List<EMR_DOCUMENT_TYPE>>(typeFilter);

                    EmrDocumentViewFilterQuery filter = new EmrDocumentViewFilterQuery();
                    filter.TREATMENT_ID = treatment.ID;
                    filter.IS_DELETE = false;
                    List<V_EMR_DOCUMENT> documents = new EmrDocumentGetManager(param).GetView<List<V_EMR_DOCUMENT>>(filter);
                    if (IsNotNullOrEmpty(documents))
                    {
                        this.resultData.SignatureMissingDocuments = new List<V_EMR_DOCUMENT>();
                        //thiếu chữ ký
                        //không bị từ chối ký
                        //có người ký tiếp theo hoặc là chưa có người ký
                        List<V_EMR_DOCUMENT> missSignature = documents.Where(o => (String.IsNullOrWhiteSpace(o.REJECTER) && (!String.IsNullOrWhiteSpace(o.NEXT_SIGNER))) || (String.IsNullOrWhiteSpace(o.SIGNERS) && String.IsNullOrWhiteSpace(o.UN_SIGNERS) && o.IS_CAPTURE == null)).ToList();

                        //loại văn bản có thiết lập người không ký
                        //lọc lại văn bản có tất cả người chưa ký nằm trong danh sách thiết lập
                        if (IsNotNullOrEmpty(missSignature) && IsNotNullOrEmpty(documentTypes))
                        {
                            List<EMR_DOCUMENT_TYPE> documentTypeExps = documentTypes.Where(o => missSignature.Exists(e => e.DOCUMENT_TYPE_ID == o.ID)).ToList();
                            List<string> loginnameException = new List<string>();
                            if (IsNotNullOrEmpty(documentTypeExps))
                            {
                                foreach (var docType in documentTypeExps)
                                {
                                    if (!String.IsNullOrWhiteSpace(docType.SIGNER_EXCEPTION_LOGINNAME))
                                    {
                                        string[] splitNames = docType.SIGNER_EXCEPTION_LOGINNAME.Split(',');
                                        loginnameException.AddRange(splitNames);
                                    }
                                }
                            }

                            loginnameException = loginnameException.Distinct().ToList();
                            if (IsNotNullOrEmpty(loginnameException))
                            {
                                foreach (var document in missSignature)
                                {
                                    bool notNeedSign = false;
                                    if (!String.IsNullOrWhiteSpace(document.UN_SIGNERS))
                                    {
                                        //tất cả người chưa ký có trong danh sách ngoại lệ thì bỏ qua cảnh báo.
                                        List<string> splitNames = document.UN_SIGNERS.Split(',').ToList();
                                        notNeedSign = !splitNames.Exists(o => !loginnameException.Contains(o));
                                    }
                                    if (!notNeedSign)
                                    {
                                        this.resultData.SignatureMissingDocuments.Add(document);
                                    }
                                }
                            }
                            else
                            {
                                this.resultData.SignatureMissingDocuments = missSignature;
                            }
                        }
                        else if (IsNotNullOrEmpty(missSignature))
                        {
                            this.resultData.SignatureMissingDocuments = missSignature;
                        }
                    }
                    if (IsNotNullOrEmpty(documentTypes))
                    {
                        List<EMR_DOCUMENT_TYPE> missMandatory = documentTypes.Where(o => o.IS_MANDATORY == Constant.IS_TRUE).ToList();
                        if (IsNotNullOrEmpty(documents))
                        {
                            missMandatory = missMandatory.Where(o => !documents.Select(s => s.DOCUMENT_TYPE_ID).Contains(o.ID)).ToList();
                        }

                        if (IsNotNullOrEmpty(missMandatory))
                        {
                            this.resultData.MandatoryMissingDocuments = missMandatory.Select(s => s.DOCUMENT_TYPE_NAME).ToList();
                        }
                    }

                    result = true;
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
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
