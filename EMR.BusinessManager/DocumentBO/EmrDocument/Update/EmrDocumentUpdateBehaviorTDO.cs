using AutoMapper;
using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrTreatment;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.GetManager.GetTreatmentBO;
using EMR.TDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using Inventec.Fss.Utility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Update
{
    class EmrDocumentUpdateBehaviorTDO : BusinessBase, IExecute
    {
        private DocumentTDO entity;
        private EMR_DOCUMENT recentDocument;
        private EMR_VERSION recentVersion;

        private IExecute emrDocumentUpdate;
        private IExecute emrVersionCreate;

        internal EmrDocumentUpdateBehaviorTDO(DocumentTDO data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentUpdateBehaviorTDO(CommonParam param, DocumentTDO data)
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
                    result = true;
                    resultData = this.entity;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                resultData = null;
            }
            return result;
        }

        bool Run()
        {
            bool result = false;
            try
            {
                bool valid = true;
                EMR_DOCUMENT raw = null;
                valid = valid && EmrDocumentCheckVerifyValidData.VerifyForUpdateByCode(param, this.entity);
                valid = valid && EmrDocumentCheckVerifyCode.Verify(param, this.entity.DocumentCode, ref raw);
                valid = valid && EmrDocumentCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && this.IsNotSignOrReject(raw);
                if (valid && raw.TREATMENT_ID.HasValue)
                {
                    EMR_TREATMENT treatmentForCheck = new GetTreatmentBusiness().Get<EMR_TREATMENT>(raw.TREATMENT_ID);
                    valid = valid && EmrTreatmentCheckVerifyApprovalStore.Verify(param, treatmentForCheck);
                }
                if (this.entity.IsOutsideTreatment)
                {
                    valid = valid && EmrDocumentCheckVerifyOutSideTreatment.Verify(param, this.entity.IsOutsideTreatment, this.entity.Signs);
                }
                if (valid)
                {
                    EMR_TREATMENT treatment = new GetTreatmentBusiness().Get<EMR_TREATMENT>(raw.TREATMENT_ID);
                    this.ProcessDocument(raw, treatment);
                    this.ProcessVersion(treatment);
                    this.entity.DocumentCode = this.recentDocument.DOCUMENT_CODE;
                    this.entity.DocumentId = this.recentDocument.ID;
                    this.entity.OriginalVersion.Url = this.recentVersion.URL;
                    this.entity.OriginalVersion.DocumentCode = this.recentDocument.DOCUMENT_CODE;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.RollbackData();
                result = false;
            }
            return result;
        }

        private void ProcessDocument(EMR_DOCUMENT raw, EMR_TREATMENT treatment)
        {
            Mapper.CreateMap<EMR_DOCUMENT, EMR_DOCUMENT>();
            EMR_DOCUMENT before = Mapper.Map<EMR_DOCUMENT>(raw);

            raw.DOCUMENT_NAME = this.entity.DocumentName;
            raw.DOCUMENT_TYPE_ID = this.entity.DocumentTypeId;
            raw.DOCUMENT_GROUP_ID = this.entity.DocumentGroupId;
            raw.HIS_CODE = this.entity.HisCode;
            raw.MERGE_CODE = this.entity.MergeCode;
            raw.ORIGINAL_HIGH = this.entity.OriginalHigh;
            if (this.entity.IsCapture)
            {
                raw.IS_CAPTURE = Constant.IS_TRUE;
            }
            raw.IS_SIGN_PARALLEL = (this.entity.IsSignParallel.HasValue && this.entity.IsSignParallel.Value) ? (short?)Constant.IS_TRUE : null;
            raw.DOCUMENT_TIME = this.entity.DocumentTime;
            if (raw.DOCUMENT_TIME.HasValue)
            {
                raw.DOCUMENT_DATE = (raw.DOCUMENT_TIME.Value - (raw.DOCUMENT_TIME.Value % 1000000));
            }
            else
            {
                raw.DOCUMENT_DATE = null;
            }
            raw.DEPENDENT_CODE = this.entity.DependentCode;
            raw.PARENT_DEPENDENT_CODE = this.entity.ParentDependentCode;
            raw.ATTACHMENT_COUNT = this.entity.AttachmentCount;
            raw.HIS_ORDER = this.entity.HisOrder;
            raw.PAPER_NAME = this.entity.PaperName;
            raw.RAW_KIND = this.entity.RawKind;
            raw.WIDTH = this.entity.Width;
            raw.HEIGHT = this.entity.Height;
            raw.IS_OUTSIDE_TREATMENT = this.entity.IsOutsideTreatment ? (short?)1 : null;
            raw.MEDI_ORG_CODE = this.entity.MediOrgCode;

            // Tach lai 5 cot phieu kho tu HIS_CODE moi (Apply tu reset 5 cot truoc khi gan
            // nen HIS_CODE doi/xoa thi cot cung theo, khong giu gia tri cu).
            HisCodeStockParser.Apply(raw);

            // Resolve DOC_ROLE, PAIR_KEY, EXAM_CATEGORY_ID
            if (raw.DOCUMENT_TYPE_ID.HasValue)
            {
                var docType = new GetDocumentBusiness().Get<EMR_DOCUMENT_TYPE>(raw.DOCUMENT_TYPE_ID.Value);
                if (docType != null)
                {
                    raw.DOC_ROLE = docType.DOC_ROLE_TAG;
                    raw.PAIR_KEY = null;
                    raw.EXAM_CATEGORY_ID = null;

                    if (!String.IsNullOrWhiteSpace(docType.SORT_MODE)
                        && docType.SORT_MODE == "PAIR"
                        && !String.IsNullOrWhiteSpace(raw.HIS_CODE))
                    {
                        string pairKey;
                        long? examCategoryId;
                        PairRuleResolver.Resolve(raw.HIS_CODE, raw.GROUP_CODE, out pairKey, out examCategoryId);
                        raw.PAIR_KEY = pairKey;
                        raw.EXAM_CATEGORY_ID = examCategoryId;
                    }
                }
            }

            if (!String.IsNullOrWhiteSpace(this.entity.Base64Header))
            {
                MemoryStream headerStream = ConvertUtil.Base64ToStream(this.entity.Base64Header);
                headerStream.Position = 0;
                FileUploadInfo upInfo = null;
                try
                {
                    string fileName = String.Format("{0}_{1}.pdf", this.entity.TreatmentCode, Constant.DOCUMENT_HEADER);
                    string fileStoreLocation = Generator.DocumentSaveFolderGenerator.GetFolderName(treatment, raw);
                    if (String.IsNullOrEmpty(fileStoreLocation)) fileStoreLocation = raw.TREATMENT_CODE;

                    upInfo = Inventec.Fss.Client.FileUpload.UploadFile(Constant.APPLICATION_CODE, fileStoreLocation, headerStream, fileName);
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(ex);
                }
                if (upInfo == null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__LuuFileThatBai);
                    throw new Exception("Khong upload duoc file header len Fss");
                }
                raw.HEADER_URL = upInfo.Url;
            }

            this.emrDocumentUpdate = new DocumentBusinessObject(param).UpdateBehavior<EMR_DOCUMENT>(raw, before);
            if (this.emrDocumentUpdate == null || !this.emrDocumentUpdate.Run())
            {
                throw new Exception("Sua EMR_DOCUMENT that bai");
            }
            this.recentDocument = raw;
        }

        private void ProcessVersion(EMR_TREATMENT treatment)
        {
            List<FileHolder> fileHolders = new List<FileHolder>();

            if (!String.IsNullOrWhiteSpace(this.entity.OriginalVersion.Base64Data))
            {
                MemoryStream originalStream = ConvertUtil.Base64ToStream(this.entity.OriginalVersion.Base64Data);
                originalStream.Position = 0;
                FileHolder oriFile = new FileHolder(originalStream, Constant.VERSION_ORIGINAL + "." + (this.recentDocument.DOCUMENT_FILE_TYPE ?? "pdf").ToLower());
                fileHolders.Add(oriFile);
            }

            if (!String.IsNullOrWhiteSpace(this.entity.OriginalVersion.Base64DataXml))
            {
                MemoryStream originalStreamXML = ConvertUtil.Base64ToStream(this.entity.OriginalVersion.Base64DataXml);
                originalStreamXML.Position = 0;
                FileHolder oriFile = new FileHolder(originalStreamXML, Constant.VERSION_ORIGINAL_XML + ".xml");
                fileHolders.Add(oriFile);
            }

            if (!String.IsNullOrWhiteSpace(this.entity.OriginalVersion.Base64DataJson))
            {
                MemoryStream originalStreamJson = ConvertUtil.Base64ToStream(this.entity.OriginalVersion.Base64DataJson);
                originalStreamJson.Position = 0;
                FileHolder oriFile = new FileHolder(originalStreamJson, Constant.VERSION_ORIGINAL_JSON + ".json");
                fileHolders.Add(oriFile);
            }

            List<FileUploadInfo> upInfos = null;
            try
            {
                string fileStoreLocation = Generator.DocumentSaveFolderGenerator.GetFolderName(treatment, this.recentDocument);
                if (String.IsNullOrEmpty(fileStoreLocation)) fileStoreLocation = this.recentDocument.TREATMENT_CODE;
                upInfos = Inventec.Fss.Client.FileUpload.UploadFile(Constant.APPLICATION_CODE, fileStoreLocation, fileHolders, false);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            if (upInfos == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__LuuFileThatBai);
                throw new Exception("Khong upload duoc file version len Fss");
            }

            EMR_VERSION version = new EMR_VERSION();
            version.DOCUMENT_ID = this.recentDocument.ID;

            foreach (FileUploadInfo item in upInfos)
            {
                if (item.OriginalName.Contains(Constant.VERSION_ORIGINAL_JSON))
                {
                    version.JSON_URL = item.Url;
                }
                else if (item.OriginalName.Contains(Constant.VERSION_ORIGINAL_XML))
                {
                    version.XML_URL = item.Url;
                }
                else if (item.OriginalName.Contains(Constant.VERSION_ORIGINAL))
                {
                    version.URL = item.Url;
                }
            }

            this.emrVersionCreate = new DocumentBusinessObject(param).CreateBehavior<EMR_VERSION>(version);
            if (this.emrVersionCreate == null || !this.emrVersionCreate.Run())
            {
                throw new Exception("Tao EMR_VERSION that bai");
            }
            this.recentVersion = version;
        }

        private bool IsNotSignOrReject(EMR_DOCUMENT raw)
        {
            bool valid = true;
            try
            {
                EmrSignFilterQuery filter = new EmrSignFilterQuery();
                filter.DOCUMENT_ID = raw.ID;
                List<EMR_SIGN> signs = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(filter);
                if (IsNotNullOrEmpty(signs) && signs.Any(a => a.VERSION_ID.HasValue || a.SIGN_TIME.HasValue))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__VanBanDaCoNguoiKy);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        void IExecute.Rollback()
        {

        }

        private void RollbackData()
        {
            try
            {
                if (this.emrVersionCreate != null) this.emrVersionCreate.Rollback();
                if (this.emrDocumentUpdate != null) this.emrDocumentUpdate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
