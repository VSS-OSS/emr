using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.BusinessManager.Processor;
using EMR.BusinessManager.SplitPdf;
using EMR.BusinessManager.Sync.Integrate;
using EMR.CheckBusiness.EmrBusiness;
using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrDocumentType;
using EMR.CheckBusiness.EmrFlow;
using EMR.CheckBusiness.EmrSign;
using EMR.CheckBusiness.EmrSigner;
using EMR.CheckBusiness.EmrTreatment;
using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.FileStorage;
using EMR.FileStorage.Models;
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
using EMR.BusinessManager.EmrSignFlowUserBO;
using EMR.GetManager.GetSignerBO.EmrSigner.Ev;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.CreateAndSign
{
    class EmrDocumentCreateAndSignUsbBehaviorTDO : BusinessBase, IExecute
    {
        private UsbSignCreateTDO entity;
        private EMR_DOCUMENT recentDocument;
        private EMR_VERSION recentVersionOriginal;
        private EMR_VERSION recentVersionSign;

        private IExecute emrDocumentCreate;
        private IExecute emrSignCreate;
        private IExecute emrVersionCreate;
        private IExecute emrContentCreate;

        private SendEmailToSignProcessor sendEmailProcessor;
        private FireBaseNotificationProcessor notificationProcessor;

        internal EmrDocumentCreateAndSignUsbBehaviorTDO(UsbSignCreateTDO data)
            : base()
        {
            this.Init(data);
        }

        internal EmrDocumentCreateAndSignUsbBehaviorTDO(CommonParam param, UsbSignCreateTDO data)
            : base(param)
        {
            this.Init(data);
        }

        private void Init(UsbSignCreateTDO data)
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
                    Inventec.Common.Logging.LogAction.Info("Dữ liệu đầu ra của api/EmrDocument/CreateAndSignUsb");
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

        private bool Run()
        {
            bool result = false;
            Dictionary<EMR_SIGN, List<string>> signFlowUsers = null;

            try
            {
                Inventec.Common.Logging.LogAction.Info("Dữ liệu đầu vào của api/EmrDocument/CreateAndSignUsb");
                Inventec.Common.Logging.LogAction.Info(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => this.entity), this.entity));
                bool valid = true;
                EMR_TREATMENT treatment = null;
                List<EMR_SIGNER> emrSigners = null;
                List<EMR_FLOW> emrFlows = null;
                List<EMR_SIGN> signs = new List<EMR_SIGN>();
                V_EMR_SIGNER_FLOW signerFlow = null;
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();

                valid = valid && EmrDocumentCheckVerifyValidData.Verify(param, this.entity);
                valid = valid && (IsNotNullOrEmpty(this.entity.Signs) || !String.IsNullOrWhiteSpace(this.entity.BusinessCode));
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

                if (!String.IsNullOrWhiteSpace(this.entity.BusinessCode))
                {
                    EMR_BUSINESS business = null;
                    valid = valid && EmrBusinessCheckVerifyCode.Verify(param, this.entity.BusinessCode, ref business);
                    valid = valid && EmrBusinessCheckVerifyIsUnlock.Verify(param, business);
                    valid = valid && this.GetFlowByBusiness(business, ref emrFlows);
                    valid = valid && EmrFlowCheckVerifyIsAllowSign.Verify(param, this.entity.IsSignParallel, emrFlows, loginname, this.entity.RoomCode, this.entity.RoomTypeCode, ref signerFlow);
                }
                if (IsNotNullOrEmpty(this.entity.Signs))
                {
                    valid = valid && EmrSignCheckVerifyDuplicate.Verify(param, this.entity.Signs);
                    valid = valid && EmrFlowCheckVerifyValidData.Verify(param, this.entity.Signs, ref emrFlows, ref emrSigners);
                    valid = valid && EmrSignerCheckVerifyValidData.Verify(param, this.entity.Signs, ref emrSigners);
                }
                valid = valid && EMR.CheckBusiness.License.LicenseCheck.Verify(param, !string.IsNullOrWhiteSpace(this.entity.MediOrgCode) ? this.entity.MediOrgCode : treatment != null ? treatment.MEDI_ORG_CODE : null, Constant.SIGN_LICENSE_CODE);
                if (valid)
                {
                    EMR_SIGN emrSignBkav = null;
                    SignTDO signBkavTDO = null;
                    this.ProcessSign(treatment, emrSigners, signerFlow, emrFlows, signs, loginname, ref emrSignBkav, ref signBkavTDO, out signFlowUsers);
                    valid = valid && EmrSignCheckVerifyLoginname.Verify(param, emrSignBkav);

                    if (valid)
                    {
                        this.ProcessDocument(treatment);
                        this.ProcessVersion(treatment, signBkavTDO);
                        this.ProcessCurrentSign(emrSignBkav, signBkavTDO);
                        this.CreateEmrSign(signs);
                        this.UpdateDocument(signs);
                        this.CreateEmrSignFlowUser(signFlowUsers, signs);

                        this.ProcessContent(this.recentDocument, treatment, signBkavTDO);
                        this.entity.DocumentCode = this.recentDocument.DOCUMENT_CODE;
                        this.entity.DocumentId = this.recentDocument.ID;
                        if (this.recentVersionOriginal != null)
                        {
                            this.entity.OriginalVersion.Url = this.recentVersionOriginal.URL;
                            this.entity.OriginalVersion.UrlJson = this.recentVersionOriginal.JSON_URL;
                            this.entity.OriginalVersion.UrlXml = this.recentVersionOriginal.XML_URL;
                        }
                        if (this.recentVersionSign != null)
                        {
                            signBkavTDO.Version.Url = this.recentVersionSign.URL;
                            signBkavTDO.Version.UrlJson = this.recentVersionSign.JSON_URL;
                            signBkavTDO.Version.UrlXml = this.recentVersionSign.XML_URL;
                        }
                        result = true;
                        this.SendEmail();
                        this.SendNotification(emrSignBkav);
                        this.SyncIntegrate();
                        //gửi lên cloud
                        new Sync.EmrCloud.DocumentCreate().Run(recentDocument);
                    }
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

        private void CreateEmrSignFlowUser(Dictionary<EMR_SIGN, List<string>> signFlowUsers, List<EMR_SIGN> signs)
        {
            List<EMR_SIGN_FLOW_USER> users = new List<EMR_SIGN_FLOW_USER>();
            foreach (var item in signFlowUsers)
            {
                foreach (string login in item.Value)
                {
                    EMR_SIGN sign = IsNotNullOrEmpty(signs) ? signs.Where(o => o.LOGINNAME == login).FirstOrDefault() : null;
                    users.Add(new EMR_SIGN_FLOW_USER
                    {
                        SIGN_ID = sign != null ? sign.ID : item.Key.ID,
                        LOGINNAME = login,
                        IS_ACTIVE = 0
                    });
                }
            }
            if (!users.Any()) return;
            var bo = new EmrSignFlowUserBusinessObject(param).CreateBehavior<EMR_SIGN_FLOW_USER>(users);
            if (bo == null || !bo.Run())
            {
                throw new Exception("Tao EMR_SIGN_FLOW_USER that bai");
            }
        }

        private void ProcessContent(EMR_DOCUMENT document, EMR_TREATMENT treatment, SignTDO signBkavTDO)
        {
            if (!String.IsNullOrWhiteSpace(document.MERGE_CODE) && IsNotNull(signBkavTDO) && IsNotNull(signBkavTDO.Version) && !String.IsNullOrWhiteSpace(signBkavTDO.Version.Base64Data))
            {
                MemoryStream stream = ConvertUtil.Base64ToStream(signBkavTDO.Version.Base64Data);
                List<EMR_DOCUMENT_CONTENT> contents = EMR.BusinessManager.DocumentBO.EmrDocumentContent.EmrDocumentContentUtil.ProcessContentCreate(treatment, document, stream);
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

        private void ProcessCurrentSign(EMR_SIGN emrSignBkav, SignTDO signBkavTDO)
        {
            emrSignBkav.VERSION_ID = this.recentVersionSign.ID;
            emrSignBkav.SIGN_TIME = Convert.ToInt64(DateTime.Now.ToString("yyyyMMddHHmmss"));
            if (this.entity.IsSigning.HasValue)
            {
                if (this.entity.IsSigning.Value)
                {
                    emrSignBkav.IS_SIGNING = Constant.IS_TRUE;
                }
                else
                {
                    emrSignBkav.IS_SIGNING = null;
                }
            }
            else if (this.recentDocument.IS_MULTI_SIGN == Constant.IS_TRUE
                && !this.entity.IsFinishSign
                && String.IsNullOrWhiteSpace(emrSignBkav.PATIENT_CODE))
            {
                emrSignBkav.IS_SIGNING = Constant.IS_TRUE;
            }
            else
            {
                emrSignBkav.IS_SIGNING = null;
            }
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
            doc.IS_SIGN_PARALLEL = (this.entity.IsSignParallel.HasValue && this.entity.IsSignParallel.Value) ? (short?)Constant.IS_TRUE : null;
            doc.DOCUMENT_TIME = this.entity.DocumentTime;
            if (doc.DOCUMENT_TIME.HasValue)
            {
                doc.DOCUMENT_DATE = (doc.DOCUMENT_TIME.Value - (doc.DOCUMENT_TIME.Value % 1000000));
            }
            else
            {
                doc.DOCUMENT_DATE = null;
            }

            doc.DEPENDENT_CODE = this.entity.DependentCode;
            doc.PARENT_DEPENDENT_CODE = this.entity.ParentDependentCode;
            doc.ATTACHMENT_COUNT = this.entity.AttachmentCount;
            doc.HIS_ORDER = this.entity.HisOrder;
            doc.PAPER_NAME = this.entity.PaperName;
            doc.RAW_KIND = this.entity.RawKind;
            doc.WIDTH = this.entity.Width;
            doc.HEIGHT = this.entity.Height;
            doc.IS_OUTSIDE_TREATMENT = this.entity.IsOutsideTreatment ? (short?)1 : null;
            doc.MEDI_ORG_CODE = this.entity.MediOrgCode;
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

        private void ProcessSign(EMR_TREATMENT treatment, List<EMR_SIGNER> emrSigners, V_EMR_SIGNER_FLOW signerFlow, List<EMR_FLOW> flows, List<EMR_SIGN> signs, string loginname, ref EMR_SIGN emrSignBkav, ref SignTDO signBkavTDO, out Dictionary<EMR_SIGN, List<string>> signFlowUsers)
        {
            signFlowUsers = new Dictionary<EMR_SIGN, List<string>>();
            if (!IsNotNullOrEmpty(this.entity.Signs) && !IsNotNullOrEmpty(flows))
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                throw new Exception("Khong co du lieu nguoi ky");
            }
            if (IsNotNullOrEmpty(flows) && IsNotNull(signerFlow))
            {
                EmrSignerFlowViewFilterQuery flowFilter = new EmrSignerFlowViewFilterQuery();
                flowFilter.FLOW_IDs = flows.Select(s => s.ID).ToList();
                List<V_EMR_SIGNER_FLOW> signerFlows = new GetManager.GetBusinessBO.GetBusinessBusiness().GetView<List<V_EMR_SIGNER_FLOW>>(flowFilter);
                if (IsNotNullOrEmpty(signerFlows))
                {
                    EmrSignerFilterQuery signFilter = new EmrSignerFilterQuery();
                    signFilter.IDs = signerFlows.Select(o => o.SIGNER_ID).ToList();

                    emrSigners = new GetManager.GetSignerBO.GetSignerBusiness().Get<List<EMR_SIGNER>>(signFilter);
                }
                foreach (var item in flows)
                {
                    List<V_EMR_SIGNER_FLOW> unSigner = IsNotNullOrEmpty(signerFlows) ? signerFlows.Where(o => o.FLOW_ID == item.ID).ToList() : null;
                    EMR_SIGN s = new EMR_SIGN();
                    s.FLOW_ID = item.ID;
                    s.ROOM_CODE = item.ROOM_CODE;
                    s.ROOM_NAME = item.ROOM_NAME;
                    s.ROOM_TYPE_CODE = item.ROOM_TYPE_CODE;
                    s.NUM_ORDER = item.NUM_ORDER;
                    s.UN_SIGNERS = null;
                    // Lấy danh sách user của flow, loại bỏ người ký hiện tại
                    List<string> unSigners = signerFlows.Where(o => o.FLOW_ID == item.ID).Select(o => o.LOGINNAME).Distinct().ToList();

                    if (unSigners.Contains(loginname))
                        unSigners.Remove(loginname);

                    if (IsNotNullOrEmpty(unSigners))
                    {
                        signFlowUsers[s] = unSigners;
                    }

                    if (signerFlows.Any(o => o.FLOW_ID == item.ID && o.LOGINNAME == loginname))
                    {
                        EMR_SIGNER signer = emrSigners.FirstOrDefault(o => o.LOGINNAME == loginname);
                        if (signer != null)
                        {
                            s.LOGINNAME = signer.LOGINNAME;
                            s.DEPARTMENT_CODE = signer.DEPARTMENT_CODE;
                            s.DEPARTMENT_NAME = signer.DEPARTMENT_NAME;
                            s.PCA_SERIAL = signer.PCA_SERIAL;
                            s.TITLE = signer.TITLE;
                            s.USERNAME = signer.USERNAME;
                            //signerHsm = signer;
                        }

                        if (emrSignBkav == null)
                        {
                            emrSignBkav = s;
                        }
                    }

                    signs.Add(s);
                }

                emrSignBkav = signs.FirstOrDefault(o => o.FLOW_ID == signerFlow.FLOW_ID);
                
                signBkavTDO = new SignTDO();
                signBkavTDO.FlowId = emrSignBkav.FLOW_ID;
                signBkavTDO.RoomCode = emrSignBkav.ROOM_CODE;
                signBkavTDO.RoomName = emrSignBkav.ROOM_NAME;
                signBkavTDO.RoomTypeCode = emrSignBkav.ROOM_TYPE_CODE;
                signBkavTDO.NumOrder = emrSignBkav.NUM_ORDER;
                signBkavTDO.Version = this.entity.OriginalVersion;
                EMR_SIGNER signerHsm = new GetManager.GetSignerBO.GetSignerBusiness().Get<EMR_SIGNER>(signerFlow.SIGNER_ID);
                if (signerHsm != null)
                {
                    emrSignBkav.LOGINNAME = signerHsm.LOGINNAME;
                    emrSignBkav.DEPARTMENT_CODE = signerHsm.DEPARTMENT_CODE;
                    emrSignBkav.DEPARTMENT_NAME = signerHsm.DEPARTMENT_NAME;
                    emrSignBkav.PCA_SERIAL = signerHsm.PCA_SERIAL;
                    emrSignBkav.TITLE = signerHsm.TITLE;
                    emrSignBkav.USERNAME = signerHsm.USERNAME;
                    emrSignBkav.UN_SIGNERS = null;
                }

                this.entity.Signs = new List<SignTDO>() { signBkavTDO };
                //foreach (var sign in signs)
                //{
                //    var users = signerFlows.Where(o => o.FLOW_ID == sign.FLOW_ID).Select(o => o.LOGINNAME).Distinct().ToList();

                //    foreach (var user in users)
                //    {
                //        InsertSignFlowUser(sign.ID, user);
                //    }
                //}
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
                        flow = flows != null ? flows.FirstOrDefault(o => o.ID == item.FlowId.Value) : null;
                    }

                    if (IsNotNull(signer))
                    {
                        s.DEPARTMENT_CODE = signer.DEPARTMENT_CODE;
                        s.DEPARTMENT_NAME = signer.DEPARTMENT_NAME;
                        s.LOGINNAME = signer.LOGINNAME;
                        s.TITLE = signer.TITLE;
                        s.USERNAME = signer.USERNAME;
                        s.PCA_SERIAL = signer.PCA_SERIAL;
                    }
                    else if (IsNotNull(flow))
                    {
                        s.FLOW_ID = flow.ID;
                        s.ROOM_CODE = flow.ROOM_CODE;
                        s.ROOM_NAME = flow.ROOM_NAME;
                        s.ROOM_TYPE_CODE = flow.ROOM_TYPE_CODE;                        
                    }
                    else
                    {
                        if (treatment != null)
                        {
                            s.PATIENT_CODE = treatment.PATIENT_CODE;
                            s.FIRST_NAME = treatment.FIRST_NAME;
                            s.LAST_NAME = treatment.LAST_NAME;
                        }
                    }

                    s.NUM_ORDER = item.NumOrder;
                    s.DESCRIPTION = item.Description;

                    if (this.entity.IsSignParallel.HasValue && this.entity.IsSignParallel.Value)
                    {
                        if (emrSignBkav == null && s.LOGINNAME == loginname)
                        {
                            emrSignBkav = s;
                            signBkavTDO = item;
                        }
                    }
                    signs.Add(s);
                }

                if (emrSignBkav == null)
                {
                    emrSignBkav = signs[0];
                    signBkavTDO = signTDOs[0];
                }
            }
        }

        private void InsertSignFlowUser(long signId, string loginname)
        {
            EMR_SIGN_FLOW_USER item = new EMR_SIGN_FLOW_USER();

            item.CREATE_TIME = long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss"));
            item.CREATOR = loginname;
            item.IS_ACTIVE = 1;
            item.IS_DELETE = 0;

            item.SIGN_ID = signId;
            item.LOGINNAME = loginname;

            this.emrContentCreate = new EmrSignFlowUserBusinessObject(param).CreateBehavior<List<EMR_SIGN_FLOW_USER>>(item);
            if (this.emrContentCreate == null || !this.emrContentCreate.Run())
            {
                Inventec.Common.Logging.LogSystem.Error("Tao EMR_SIGN_FLOW_USER that bai");
            }
        }

        private void CreateEmrSign(List<EMR_SIGN> signs)
        {
            signs.ForEach(o => o.DOCUMENT_ID = this.recentDocument.ID);
            this.emrSignCreate = new DocumentBusinessObject(param).CreateBehavior<List<EMR_SIGN>>(signs);
            if (this.emrSignCreate == null || !this.emrSignCreate.Run())
            {
                throw new Exception("Tao EMR_SIGN that bai");
            }
        }

        private void ProcessVersion(EMR_TREATMENT treatment, SignTDO signBkavTDO)
        {
            if (signBkavTDO.Version == null || String.IsNullOrWhiteSpace(signBkavTDO.Version.Base64Data))
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                throw new Exception("Khong co du lieu file da ky");
            }

            List<FileHolder> fileHolders = new List<FileHolder>();

            //sửa lại chỉ lưu 1 văn bản
            if (!String.IsNullOrWhiteSpace(signBkavTDO.Version.Base64Data))
            {
                MemoryStream signStream = ConvertUtil.Base64ToStream(signBkavTDO.Version.Base64Data);
                signStream.Position = 0;

                FileHolder signFile = new FileHolder(signStream, Constant.VERSION_SIGN + "." + (this.recentDocument.DOCUMENT_FILE_TYPE ?? "pdf").ToLower());
                fileHolders.Add(signFile);

                if (!String.IsNullOrWhiteSpace(signBkavTDO.Version.Base64DataJson))
                {
                    MemoryStream signStreamJson = ConvertUtil.Base64ToStream(signBkavTDO.Version.Base64DataJson);
                    signStreamJson.Position = 0;

                    FileHolder signFileJson = new FileHolder(signStreamJson, Constant.VERSION_SIGN_JSON + ".json");
                    fileHolders.Add(signFileJson);
                }

                if (!String.IsNullOrWhiteSpace(signBkavTDO.Version.Base64DataXml))
                {
                    MemoryStream signStreamXml = ConvertUtil.Base64ToStream(signBkavTDO.Version.Base64DataXml);
                    signStreamXml.Position = 0;

                    FileHolder signFileXml = new FileHolder(signStreamXml, Constant.VERSION_SIGN_XML + ".xml");
                    fileHolders.Add(signFileXml);
                }
            }
            else
            {
                MemoryStream oriStream = ConvertUtil.Base64ToStream(this.entity.OriginalVersion.Base64Data);
                oriStream.Position = 0;

                FileHolder oriFile = new FileHolder(oriStream, Constant.VERSION_ORIGINAL + "." + (this.recentDocument.DOCUMENT_FILE_TYPE ?? "pdf").ToLower());
                fileHolders.Add(oriFile);

                if (!String.IsNullOrWhiteSpace(this.entity.OriginalVersion.Base64DataJson))
                {
                    MemoryStream signStreamJson = ConvertUtil.Base64ToStream(this.entity.OriginalVersion.Base64DataJson);
                    signStreamJson.Position = 0;

                    FileHolder signFileJson = new FileHolder(signStreamJson, Constant.VERSION_ORIGINAL_JSON + ".json");
                    fileHolders.Add(signFileJson);
                }

                if (!String.IsNullOrWhiteSpace(this.entity.OriginalVersion.Base64DataXml))
                {
                    MemoryStream signStreamXml = ConvertUtil.Base64ToStream(this.entity.OriginalVersion.Base64DataXml);
                    signStreamXml.Position = 0;

                    FileHolder signFileXml = new FileHolder(signStreamXml, Constant.VERSION_ORIGINAL_XML + ".xml");
                    fileHolders.Add(signFileXml);
                }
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

            if (!IsNotNullOrEmpty(upInfos))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__LuuFileThatBai);
                throw new Exception("Khong upload duoc file version len Fss");
            }

            List<EMR_VERSION> versions = new List<EMR_VERSION>();

            foreach (FileUploadInfo item in upInfos)
            {
                if (item.OriginalName.Contains(Constant.VERSION_ORIGINAL))
                {
                    if (!IsNotNull(this.recentVersionOriginal))
                    {
                        this.recentVersionOriginal = new EMR_VERSION();
                        this.recentVersionOriginal.DOCUMENT_ID = this.recentDocument.ID;
                    }

                    if (item.OriginalName.Contains(Constant.VERSION_ORIGINAL_JSON))
                    {
                        this.recentVersionOriginal.JSON_URL = item.Url;
                    }
                    else if (item.OriginalName.Contains(Constant.VERSION_ORIGINAL_XML))
                    {
                        this.recentVersionOriginal.XML_URL = item.Url;
                    }
                    else
                    {
                        this.recentVersionOriginal.URL = item.Url;
                    }
                }
                else if (item.OriginalName.Contains(Constant.VERSION_SIGN))
                {
                    if (!IsNotNull(this.recentVersionSign))
                    {
                        this.recentVersionSign = new EMR_VERSION();
                        this.recentVersionSign.DOCUMENT_ID = this.recentDocument.ID;
                    }

                    if (item.OriginalName.Contains(Constant.VERSION_SIGN_JSON))
                    {
                        this.recentVersionSign.JSON_URL = item.Url;
                    }
                    else if (item.OriginalName.Contains(Constant.VERSION_SIGN_XML))
                    {
                        this.recentVersionSign.XML_URL = item.Url;
                    }
                    else
                    {
                        this.recentVersionSign.URL = item.Url;
                    }
                }
            }

            if (IsNotNull(this.recentVersionSign) && this.recentVersionSign.DOCUMENT_ID > 0)
            {
                versions.Add(this.recentVersionSign);
            }

            if (IsNotNull(this.recentVersionOriginal) && this.recentVersionOriginal.DOCUMENT_ID > 0)
            {
                versions.Add(this.recentVersionOriginal);
            }

            this.emrVersionCreate = new DocumentBusinessObject(param).CreateBehavior<List<EMR_VERSION>>(versions);
            if (this.emrVersionCreate == null || !this.emrVersionCreate.Run())
            {
                throw new Exception("Tao EMR_VERSION that bai");
            }
        }

        private void UpdateDocument(List<EMR_SIGN> signs)
        {
            if (this.recentDocument != null)
            {
                EmrDocumentUtil.UpdateTDL(this.recentDocument, signs);
            }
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

        private void SendNotification(EMR_SIGN signed)
        {
            try
            {
                NotifyData d = new NotifyData();
                d.documentId = this.recentDocument.ID;
                if (signed != null)
                {
                    if (signed.IS_SIGNING == Constant.IS_TRUE)
                    {
                        d.NextLoginname = signed.LOGINNAME;
                    }
                    else
                    {
                        d.SignedLoginname = signed.LOGINNAME;
                    }
                }
                d.sendType = SendType.TRINH_KY_VA_KY_DUYET;

                this.notificationProcessor.Run(d);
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

        void IExecute.Rollback()
        {

        }

        private void RollbackData()
        {
            try
            {
                if (this.emrContentCreate != null) this.emrContentCreate.Rollback();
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
