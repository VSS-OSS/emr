using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.BusinessManager.EmrSignFlowUserBO;
using EMR.BusinessManager.Processor;
using EMR.BusinessManager.Sync.Integrate;
using EMR.CheckBusiness.EmrBusiness;
using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrDocumentType;
using EMR.CheckBusiness.EmrFlow;
using EMR.CheckBusiness.EmrSign;
using EMR.CheckBusiness.EmrSigner;
using EMR.CheckBusiness.EmrTreatment;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetBusinessBO.EmrFlow.Ev;
using EMR.GetManager.GetBusinessBO.EmrSignerFlow.V;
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

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Create
{
    class EmrDocumentCreateBehaviorTDO : BusinessBase, IExecute
    {
        private DocumentTDO entity;
        private EMR_DOCUMENT recentDocument;
        private EMR_VERSION recentVersion;
        private List<EMR_SIGN> recentSigns;

        private IExecute emrDocumentCreate;
        private IExecute emrSignCreate;
        private IExecute emrVersionCreate;
        private IExecute emrContentCreate;
        private IExecute emrSignFlowUserCreate;

        private SendEmailToSignProcessor sendEmailProcessor;
        private FireBaseNotificationProcessor notificationProcessor;

        internal EmrDocumentCreateBehaviorTDO(DocumentTDO data)
            : base()
        {
            this.entity = data;
            this.sendEmailProcessor = new SendEmailToSignProcessor();
        }

        internal EmrDocumentCreateBehaviorTDO(CommonParam param, DocumentTDO data)
            : base(param)
        {
            this.entity = data;
            this.sendEmailProcessor = new SendEmailToSignProcessor();
            this.notificationProcessor = new FireBaseNotificationProcessor();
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
                    Inventec.Common.Logging.LogAction.Info("Dữ liệu đầu ra của api/EmrDocument/CreateByTdo");
                    Inventec.Common.Logging.LogAction.Info(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => this.entity), this.entity));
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
                Inventec.Common.Logging.LogAction.Info("Dữ liệu đầu vào của api/EmrDocument/CreateByTdo");
                Inventec.Common.Logging.LogAction.Info(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => this.entity), this.entity));
                bool valid = true;
                EMR_TREATMENT treatment = null;
                List<EMR_SIGNER> emrSigners = null;
                List<EMR_FLOW> emrFlows = null;
                valid = valid && EmrDocumentCheckVerifyValidData.Verify(param, this.entity);
                if (!this.entity.IsOutsideTreatment)
                {
                    valid = valid && EmrTreatmentCheckVerifyCode.Verify(param, this.entity.TreatmentCode, ref treatment);
                    valid = valid && EmrTreatmentCheckVerifyHasStoreWithKeyConfig.Verify(param, treatment, this.entity.DocumentTypeId);
                    valid = valid && EmrTreatmentCheckVerifyApprovalSign.Verify(param, treatment);
                    valid = valid && EmrTreatmentCheckVerifyApprovalStore.Verify(param, treatment);
                }
                else
                {
                    valid = valid && EmrDocumentCheckVerifyOutSideTreatment.Verify(param, this.entity.IsOutsideTreatment, this.entity.Signs);
                }
                valid = valid && EmrSignCheckVerifyDuplicate.Verify(param, this.entity.Signs);
                valid = valid && EmrSignCheckVerifyIsSigned.Verify(param, this.entity.Signs);
                if (!String.IsNullOrWhiteSpace(entity.BusinessCode))
                {
                    EMR_BUSINESS business = null;
                    valid = valid && EmrBusinessCheckVerifyCode.Verify(param, this.entity.BusinessCode, ref business);
                    valid = valid && EmrBusinessCheckVerifyIsUnlock.Verify(param, business);
                    valid = valid && GetFlowByBusiness(business, ref emrFlows);
                    result = result && EmrFlowCheckVerifyIsUnlock.Verify(param, emrFlows);
                }
                if (IsNotNullOrEmpty(this.entity.Signs))
                {
                    valid = valid && EmrSignCheckVerifyDuplicate.Verify(param, this.entity.Signs);
                    valid = valid && EmrFlowCheckVerifyValidData.Verify(param, this.entity.Signs, ref emrFlows, ref emrSigners);
                    valid = valid && EmrSignerCheckVerifyValidData.Verify(param, this.entity.Signs, ref emrSigners);
                }
                if (valid)
                {                    
                    this.ProcessDocument(treatment);
                    this.ProcessVersion(treatment);
                    this.ProcessSign(treatment, emrSigners, emrFlows);
                    this.UpdateDocument();
                    this.ProcessContent(treatment, recentDocument, this.entity.OriginalVersion.Base64Data);
                    
                    this.entity.DocumentCode = this.recentDocument.DOCUMENT_CODE;
                    this.entity.DocumentId = this.recentDocument.ID;
                    this.entity.OriginalVersion.Url = this.recentVersion.URL;
                    this.entity.OriginalVersion.UrlJson = this.recentVersion.JSON_URL;
                    this.entity.OriginalVersion.UrlXml = this.recentVersion.XML_URL;
                    result = true;
                    this.SendEmail();
                    this.SendNotification();
                    this.SyncIntegrate();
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

        private bool GetFlowByBusiness(EMR_BUSINESS business, ref List<EMR_FLOW> flows)
        {
            bool valid = true;
            try
            {
                EmrFlowFilterQuery flowFilter = new EmrFlowFilterQuery();
                flowFilter.BUSINESS_ID = business.ID;
                List<EMR_FLOW> emrFlows = new GetManager.GetBusinessBO.GetBusinessBusiness().Get<List<EMR_FLOW>>(flowFilter);
                if (!IsNotNullOrEmpty(emrFlows))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrBusiness_NghiepVuKyChuaDuocThietLapThuTuKy);
                    return false;
                }
                flows = emrFlows.OrderBy(o => o.NUM_ORDER).ToList();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        private void ProcessDocument(EMR_TREATMENT treatment)
        {
            EMR_DOCUMENT doc = new EMR_DOCUMENT();
            doc.TREATMENT_CODE = this.entity.TreatmentCode;
            doc.DOCUMENT_NAME = this.entity.DocumentName;
            doc.DOCUMENT_TYPE_ID = this.entity.DocumentTypeId;
            doc.DOCUMENT_GROUP_ID = this.entity.DocumentGroupId;
            doc.HIS_CODE = this.entity.HisCode;
            doc.MERGE_CODE = this.entity.MergeCode;
            doc.ORIGINAL_HIGH = this.entity.OriginalHigh;
            doc.CREATOR = this.entity.Loginname;
            doc.IS_CAPTURE = this.entity.IsCapture ? (short?)Constant.IS_TRUE : null;
            doc.IS_SIGN_PARALLEL = (this.entity.IsSignParallel.HasValue && this.entity.IsSignParallel.Value) ? (short?)Constant.IS_TRUE : null;
            doc.DOCUMENT_TIME = this.entity.DocumentTime;
            doc.DOCUMENT_DATE = doc.DOCUMENT_TIME.HasValue ? (long?)(doc.DOCUMENT_TIME.Value - (doc.DOCUMENT_TIME.Value % 1000000)) : null;
            doc.DEPENDENT_CODE = this.entity.DependentCode;
            doc.PARENT_DEPENDENT_CODE = this.entity.ParentDependentCode;
            doc.ATTACHMENT_COUNT = this.entity.AttachmentCount;
            doc.HIS_ORDER = this.entity.HisOrder;
            doc.PAPER_NAME = this.entity.PaperName;
            doc.RAW_KIND = this.entity.RawKind;
            doc.WIDTH = this.entity.Width;
            doc.HEIGHT = this.entity.Height;
            doc.DEPARTMENT_CODE = this.entity.DepartmentCode;
            doc.IS_OUTSIDE_TREATMENT = this.entity.IsOutsideTreatment ? (short?)1 : null;
            doc.MEDI_ORG_CODE = this.entity.MediOrgCode;

            // Resolve DOC_ROLE, PAIR_KEY, EXAM_CATEGORY_ID
            if (doc.DOCUMENT_TYPE_ID.HasValue)
            {
                var docType = new GetDocumentBusiness().Get<EMR_DOCUMENT_TYPE>(doc.DOCUMENT_TYPE_ID.Value);
                if (docType != null)
                {
                    doc.DOC_ROLE = docType.DOC_ROLE_TAG;

                    if (!String.IsNullOrWhiteSpace(docType.SORT_MODE)
                        && docType.SORT_MODE == "PAIR"
                        && !String.IsNullOrWhiteSpace(doc.HIS_CODE))
                    {
                        string pairKey;
                        long? examCategoryId;
                        PairRuleResolver.Resolve(doc.HIS_CODE, doc.GROUP_CODE, out pairKey, out examCategoryId);
                        doc.PAIR_KEY = pairKey;
                        doc.EXAM_CATEGORY_ID = examCategoryId;
                    }
                }
            }

            switch (this.entity.FileType)
            {
                case FileType.XML:
                    doc.DOCUMENT_FILE_TYPE = Constant.DOCUMENT_FILE_TYPE_XML;
                    break;
                case FileType.JSON:
                    doc.DOCUMENT_FILE_TYPE = Constant.DOCUMENT_FILE_TYPE_JSON;
                    break;
                case FileType.PDF:
                default:
                    doc.DOCUMENT_FILE_TYPE = Constant.DOCUMENT_FILE_TYPE_PDF;
                    break;
            }

            if (!String.IsNullOrWhiteSpace(this.entity.Base64Header))
            {
                MemoryStream headerStream = ConvertUtil.Base64ToStream(this.entity.Base64Header);
                headerStream.Position = 0;
                FileUploadInfo upInfo = null;
                try
                {
                    string fileName = String.Format("{0}_{1}.pdf", this.entity.TreatmentCode, Constant.DOCUMENT_HEADER);

                    string fileStoreLocation = Generator.DocumentSaveFolderGenerator.GetFolderName(treatment, doc);
                    if (String.IsNullOrEmpty(fileStoreLocation)) fileStoreLocation = doc.TREATMENT_CODE;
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
                doc.HEADER_URL = upInfo.Url;
            }

            this.emrDocumentCreate = new DocumentBusinessObject(param).CreateBehavior<EMR_DOCUMENT>(doc);
            if (this.emrDocumentCreate == null || !this.emrDocumentCreate.Run())
            {
                throw new Exception("Tao EMR_DOCUMENT that bai");
            }

            this.recentDocument = doc;
        }

        private void ProcessSign(EMR_TREATMENT treatment, List<EMR_SIGNER> emrSigners, List<EMR_FLOW> emrFlows)
        {
            List<EMR_SIGN> signs = new List<EMR_SIGN>();
            if (!IsNotNullOrEmpty(this.entity.Signs) && String.IsNullOrWhiteSpace(this.entity.BusinessCode))
            {
                return;
            }
            if (emrFlows != null && !IsNotNullOrEmpty(this.entity.Signs))
            {
                EmrSignerFlowViewFilterQuery flowFilter = new EmrSignerFlowViewFilterQuery();
                flowFilter.FLOW_IDs = emrFlows.Select(s => s.ID).ToList();
                List<V_EMR_SIGNER_FLOW> signerFlows = new GetManager.GetBusinessBO.GetBusinessBusiness().GetView<List<V_EMR_SIGNER_FLOW>>(flowFilter);

                emrFlows = emrFlows.OrderBy(o => o.NUM_ORDER).ToList();
                foreach (var item in emrFlows)
                {
                    List<V_EMR_SIGNER_FLOW> unSigner = IsNotNullOrEmpty(signerFlows) ? signerFlows.Where(o => o.FLOW_ID == item.ID).ToList() : null;
                    EMR_SIGN s = new EMR_SIGN();
                    s.FLOW_ID = item.ID;
                    s.DOCUMENT_ID = this.recentDocument.ID;
                    s.ROOM_CODE = item.ROOM_CODE;
                    s.ROOM_NAME = item.ROOM_NAME;
                    s.ROOM_TYPE_CODE = item.ROOM_TYPE_CODE;
                    s.NUM_ORDER = item.NUM_ORDER;
                    s.UN_SIGNERS = null;
                    signs.Add(s);
                }
            }
            else
            {
                List<SignTDO> signTDOs = this.entity.Signs.OrderBy(o => o.NumOrder).ToList();
                foreach (SignTDO item in signTDOs)
                {
                    EMR_SIGN s = new EMR_SIGN();

                    EMR_SIGNER signer = null;
                    EMR_FLOW flow = null;
                    if (item.SignerId.HasValue)
                    {
                        signer = emrSigners != null ? emrSigners.FirstOrDefault(o => o.ID == item.SignerId.Value) : null;
                    }
                    else if (!String.IsNullOrWhiteSpace(item.Loginname))
                    {
                        signer = emrSigners != null ? emrSigners.FirstOrDefault(o => o.LOGINNAME == item.Loginname) : null;
                    }
                    else if (item.FlowId.HasValue)
                    {
                        flow = emrFlows != null ? emrFlows.FirstOrDefault(o => o.ID == item.FlowId.Value) : null;
                    }

                    if (signer != null)
                    {
                        s.DEPARTMENT_CODE = signer.DEPARTMENT_CODE;
                        s.DEPARTMENT_NAME = signer.DEPARTMENT_NAME;
                        s.LOGINNAME = signer.LOGINNAME;
                        s.USERNAME = signer.USERNAME;
                        s.TITLE = signer.TITLE;
                        s.PCA_SERIAL = signer.PCA_SERIAL;
                        s.PASSWORD = signer.PASSWORD;
                        s.SECRET_KEY = signer.SECRET_KEY;
                    }
                    else if (flow != null)
                    {
                        s.FLOW_ID = flow.ID;
                        s.ROOM_CODE = flow.ROOM_CODE;
                        s.ROOM_NAME = flow.ROOM_NAME;
                        s.ROOM_TYPE_CODE = flow.ROOM_TYPE_CODE;
                        s.UN_SIGNERS = item.UnSigners;
                    }
                    else
                    {
                        s.PATIENT_CODE = treatment.PATIENT_CODE;
                        s.FIRST_NAME = treatment.FIRST_NAME;
                        s.LAST_NAME = treatment.LAST_NAME;
                    }

                    s.DOCUMENT_ID = this.recentDocument.ID;
                    s.NUM_ORDER = item.NumOrder;
                    s.DESCRIPTION = item.Description;
                    if (item.IsSigned)
                    {
                        s.VERSION_ID = this.recentVersion.ID;
                        s.SIGN_TIME = item.SignTime;
                    }
                    signs.Add(s);
                }
            }

            if (IsNotNullOrEmpty(signs))
            {
                this.emrSignCreate = new DocumentBusinessObject(param).CreateBehavior<EMR_SIGN>(signs);
                if (this.emrSignCreate == null || !this.emrSignCreate.Run())
                {
                    throw new Exception("Tao EMR_SIGN that bai");
                }
                this.recentSigns = signs;
            }

            List<EMR_SIGN_FLOW_USER> flowUsers = new List<EMR_SIGN_FLOW_USER>();

            // Lấy tất cả FLOW_ID cần query
            var flowIds = signs.Where(s => s.FLOW_ID.HasValue).Select(s => s.FLOW_ID.Value).Distinct().ToList();
            
            // Lấy tất cả signerFlows một lần duy nhất
            List<V_EMR_SIGNER_FLOW> allSignerFlows = null;
            if (flowIds.Any())
            {
                allSignerFlows = new GetManager.GetBusinessBO.GetBusinessBusiness().GetView<List<V_EMR_SIGNER_FLOW>>(new EmrSignerFlowViewFilterQuery { FLOW_IDs = flowIds });
            }

            foreach (var sign in signs)
            {
                // Nếu có UN_SIGNERS, tách ra từng loginname và tạo bản ghi cho từng người
                if (!String.IsNullOrWhiteSpace(sign.UN_SIGNERS))
                {
                    var unSignerList = sign.UN_SIGNERS
                        .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrEmpty(s))
                        .Distinct()
                        .ToList();

                    foreach (var loginname in unSignerList)
                    {
                        flowUsers.Add(new EMR_SIGN_FLOW_USER
                        {
                            SIGN_ID = sign.ID,
                            LOGINNAME = loginname,
                            IS_ACTIVE = 1,
                            IS_DELETE = 0,
                            CREATE_TIME = long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss")),
                            CREATOR = this.entity.Loginname
                        });
                    }
                }
                // Nếu có FLOW_ID và không có UN_SIGNERS, xử lý như cũ (nếu cần)
                else if (sign.FLOW_ID.HasValue && allSignerFlows != null)
                {
                    var signerFlows = allSignerFlows.Where(sf => sf.FLOW_ID == sign.FLOW_ID.Value).ToList();
                    foreach (var u in signerFlows)
                    {
                        flowUsers.Add(new EMR_SIGN_FLOW_USER
                        {
                            SIGN_ID = sign.ID,
                            LOGINNAME = u.LOGINNAME,
                            IS_ACTIVE = 1,
                            IS_DELETE = 0,
                            CREATE_TIME = long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss")),
                            CREATOR = this.entity.Loginname
                        });
                    }
                }
                // Nếu có LOGINNAME trực tiếp (không qua Flow)
                //else if (!String.IsNullOrWhiteSpace(sign.LOGINNAME))
                //{
                //    flowUsers.Add(new EMR_SIGN_FLOW_USER
                //    {
                //        SIGN_ID = sign.ID,
                //        LOGINNAME = sign.LOGINNAME,
                //        IS_ACTIVE = 1,
                //        IS_DELETE = 0,
                //        CREATE_TIME = long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss")),
                //        CREATOR = this.entity.Loginname
                //    });
                //}
            }

            if (IsNotNullOrEmpty(flowUsers))
            {
                this.emrSignFlowUserCreate = new EmrSignFlowUserBusinessObject(param).CreateBehavior<EMR_SIGN_FLOW_USER>(flowUsers);
                if (this.emrSignFlowUserCreate == null || !this.emrSignFlowUserCreate.Run())
                {
                    throw new Exception("Tao EMR_SIGN_FLOW_USER that bai");
                }
            }
        }
        
        private void ProcessContent(EMR_TREATMENT treatment, EMR_DOCUMENT document, string base64Data)
        {
            if (!String.IsNullOrWhiteSpace(document.MERGE_CODE) && !String.IsNullOrWhiteSpace(base64Data))
            {
                MemoryStream resultStream = ConvertUtil.Base64ToStream(base64Data);
                List<EMR_DOCUMENT_CONTENT> contents = EMR.BusinessManager.DocumentBO.EmrDocumentContent.EmrDocumentContentUtil.ProcessContentCreate(treatment, document, resultStream);
                if (IsNotNullOrEmpty(contents))
                {
                    this.emrContentCreate = new DocumentBusinessObject(param).CreateBehavior<List<EMR_DOCUMENT_CONTENT>>(contents);
                    if (this.emrContentCreate == null || !this.emrContentCreate.Run())
                    {
                        Inventec.Common.Logging.LogSystem.Error("Tao EMR_DOCUMENT_CONTENT that bai");
                    }
                }
            }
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

        private void UpdateDocument()
        {
            if (this.recentDocument != null && IsNotNullOrEmpty(this.recentSigns))
            {
                EmrDocumentUtil.UpdateTDL(this.recentDocument, this.recentSigns);
            }
        }

        private void SendEmail()
        {
            try
            {
                this.sendEmailProcessor.Run(this.recentDocument.ID);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SyncIntegrate()
        {
            try
            {
                new SyncIntegrateProcessor().InitThreadSync(this.recentDocument.ID);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SendNotification()
        {
            try
            {
                if (IsNotNullOrEmpty(this.recentSigns))
                {
                    NotifyData data = new NotifyData();
                    data.documentId = this.recentDocument.ID;
                    data.NextLoginname = this.recentSigns.OrderBy(o => o.NUM_ORDER).FirstOrDefault().LOGINNAME;
                    data.sendType = SendType.TRINH_KY;
                    this.notificationProcessor.Run(data);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        void IExecute.Rollback()
        {

        }

        private void RollbackData()
        {
            try
            {
                if (this.emrContentCreate != null) this.emrContentCreate.Rollback();
                if (this.emrSignFlowUserCreate != null) this.emrSignFlowUserCreate.Rollback();
                if (this.emrSignCreate != null) this.emrSignCreate.Rollback();
                if (this.emrVersionCreate != null) this.emrVersionCreate.Rollback();
                if (this.emrDocumentCreate != null) this.emrDocumentCreate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
