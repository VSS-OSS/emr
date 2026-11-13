using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.BusinessManager.Processor;
using EMR.BusinessManager.SplitPdf;
using EMR.BusinessManager.Sync.Integrate;
using EMR.CheckBusiness.EmrBusiness;
using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrFlow;
using EMR.CheckBusiness.EmrSign;
using EMR.CheckBusiness.EmrSigner;
using EMR.CheckBusiness.EmrTreatment;
using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetBusinessBO.EmrFlow.Ev;
using EMR.GetManager.GetBusinessBO.EmrSignerFlow.V;
using EMR.GetManager.GetPatientBO;
using EMR.GetManager.GetPatientBO.EmrPatientCertificate.Ev;
using EMR.HSMServer;
using EMR.TDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Common.SignFile;
using Inventec.Core;
using Inventec.Fss.Utility;
using Inventec.Sign.ViettelCa.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using EMR.BusinessManager.EmrSignFlowUserBO;
using EMR.GetManager.GetSignerBO.EmrSigner.Ev;
namespace EMR.BusinessManager.DocumentBO.EmrDocument.CreateAndSign
{
    public enum PatientSignatureDisplayTypeOption
    {
        noDisplaySignature = 0, //Không hiển thị chữ ký
        displayRectangleText = 1,//Chỉ hiển thị thông tin ký
        displayImageStamp = 2,//Chỉ hiển thị ảnh chữ ký
    }
    class EmrDocumentCreateAndSignHsmBehaviorTDO : BusinessBase, IExecute
    {
        private HsmSignCreateTDO entity;
        private EMR_DOCUMENT recentDocument;
        private EMR_VERSION recentVersionOriginal;
        private EMR_VERSION recentVersionSign;

        private IExecute emrDocumentCreate;
        private IExecute emrSignCreate;
        private IExecute emrVersionCreate;
        private IExecute emrOfflineSignCreate;
        private IExecute emrContentCreate;

        private IHSMServer hsmServer;

        private string cmnd = "";
        private string HsmUserCode = "";
        private string cardCodeOrSerial = "";
        private bool isSignElectronic = false;
        private string password = "";
        private string secretKey = "";
        private SendEmailToSignProcessor sendEmailProcessor;
        private FireBaseNotificationProcessor notificationProcessor;
        private SignerAuthProcessor signerAuthProcessor;
        EmrSignCFG.HSMIntegrateOption signType;
        FileType FileType;
        //Ghi chú in trong khung ký và lưu ở ký offline. Bệnh nhân/người nhà ký khi khóa EMR.EMR_SIGN.PATIENT_SIGN_DESCRIPTION_INFO.OPTION tắt thì bỏ ghi chú
        private string signDescription = null;

        internal EmrDocumentCreateAndSignHsmBehaviorTDO(HsmSignCreateTDO data)
            : base()
        {
            this.Init(data);
        }

        internal EmrDocumentCreateAndSignHsmBehaviorTDO(CommonParam param, HsmSignCreateTDO data)
            : base(param)
        {
            this.Init(data);
        }

        private void Init(HsmSignCreateTDO data)
        {
            this.entity = data;
            this.signDescription = data != null ? data.Description : null;
            this.sendEmailProcessor = new SendEmailToSignProcessor();
            this.notificationProcessor = new FireBaseNotificationProcessor();
            this.signerAuthProcessor = new SignerAuthProcessor(param);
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
                    Inventec.Common.Logging.LogAction.Info("Dữ liệu đầu ra của api/EmrDocument/CreateAndSignHsm");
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
                LogSystem.Info("Begin create and sign hsm");
                Inventec.Common.Logging.LogAction.Info("Dữ liệu đầu vào của api/EmrDocument/CreateAndSignHsm");
                Inventec.Common.Logging.LogAction.Info(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => this.entity), this.entity));
                bool valid = true;
                EMR_TREATMENT treatment = null;
                EMR_RELATION relation = null;
                V_EMR_SIGNER_FLOW signerFlow = null;

                List<EMR_SIGNER> emrSigners = null;
                List<EMR_FLOW> emrFlows = null;
                List<EMR_SIGN> signs = new List<EMR_SIGN>();
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();

                Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => this.entity), this.entity));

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
                    valid = valid && this.GetFlowByBusiness(business, ref emrFlows, ref emrSigners);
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
                    MemoryStream signStream = null;
                    MemoryStream signStreamJson = null;
                    MemoryStream signStreamXml = null;
                    EMR_SIGN emrSignBkav = null;
                    SignTDO signBkavTDO = null;
                    EMR_SIGNER emrSiger = null;
                    string base64Sign = null;
                    string base64SignJson = null;
                    string base64SignXml = null;
                    this.ProcessSign(treatment, signerFlow, emrSigners, emrFlows, signs, loginname, ref emrSignBkav, ref signBkavTDO, ref emrSiger);
                    if (valid && EmrSignCFG.IS_PATIENT_SIGN_DESCRIPTION_INFO)
                    {
                        foreach (EMR_SIGN patientSign in signs.Where(o => !String.IsNullOrWhiteSpace(o.PATIENT_CODE)))
                        {
                            valid = valid && EmrSignCheckVerifyDescriptionLength.Verify(param, null, patientSign.DESCRIPTION);
                        }
                    }
                    valid = valid && EmrSignCheckVerifyLoginname.Verify(param, emrSignBkav);
                    valid = valid && EmrSignCheckVerifyPatient.Verify(param, treatment, emrSignBkav, signBkavTDO, null, this.entity.IsSignElectronic, ref relation);

                    if (valid)
                    {
                        DisplayConfig display = null;
                        bool isWait = false;

                        this.ProcessDocument(treatment);
                        if (!this.entity.IsSignElectronic || signBkavTDO.SignedImageData != null)
                        {
                            this.ProcessHsmSign(treatment, emrSignBkav, signBkavTDO, emrSiger, relation, ref signStream, ref display, ref isWait, ref signStreamJson, ref signStreamXml);
                            this.ProcessVersion(treatment, signStream, signStreamJson, signStreamXml, isWait, ref base64Sign, ref base64SignJson, ref base64SignXml);
                        }
                        else
                        {
                            this.ProcessVersion(treatment, signStream, signStreamJson, signStreamXml, true, ref base64Sign, ref base64SignJson, ref base64SignXml);
                        }

                        this.ProcessCurrentSign(emrSignBkav, signBkavTDO, isWait);
                        this.CreateEmrSign(signs);
                        this.UpdateDocumentNextFlowIdWhenCreate(signs);
                        this.ProcessOfflineSign(emrSignBkav, display, isWait);
                        this.UpdateDocument(signs);
                        this.ProcessContent(treatment, recentDocument, signStream);
                        if (isWait)
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongKetNoiDuocServerKyTuDongThucHienKyOffline);
                        }
                        this.entity.DocumentCode = this.recentDocument.DOCUMENT_CODE;
                        this.entity.DocumentId = this.recentDocument.ID;
                        if (this.recentVersionOriginal != null)
                        {
                            this.entity.OriginalVersion.Url = this.recentVersionOriginal.URL;
                            this.entity.OriginalVersion.UrlJson = this.recentVersionOriginal.JSON_URL;
                            this.entity.OriginalVersion.UrlXml = this.recentVersionOriginal.XML_URL;
                        }

                        VersionTDO v = new VersionTDO();
                        v.DocumentCode = this.recentDocument.DOCUMENT_CODE;
                        v.Base64Data = base64Sign;
                        v.Base64DataJson = base64SignJson;
                        v.Base64DataXml = base64SignXml;
                        if (this.recentVersionSign != null)
                        {
                            v.Url = this.recentVersionSign.URL;
                            v.UrlJson = this.recentVersionSign.JSON_URL;
                            v.UrlXml = this.recentVersionSign.XML_URL;
                        }
                        signBkavTDO.Version = v;
                        if (!IsNotNullOrEmpty(this.entity.Signs))
                        {
                            this.entity.Signs = new List<SignTDO>() { signBkavTDO };
                        }
                        result = true;
                        this.SendEmail();
                        this.SendNotification(emrSignBkav);
                        this.SyncIntegrate();
                        //gửi lên cloud
                        new Sync.EmrCloud.DocumentCreate().Run(recentDocument);
                    }
                }
                LogSystem.Info("End create and sign hsm");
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

        private void ProcessContent(EMR_TREATMENT treatment, EMR_DOCUMENT document, MemoryStream resultStream)
        {
            if (!String.IsNullOrWhiteSpace(document.MERGE_CODE) && IsNotNull(resultStream) && resultStream.Length > 0)
            {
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

        private void ProcessCurrentSign(EMR_SIGN emrSignBkav, SignTDO signBkavTDO, bool isWait)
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

            if (isWait)
            {
                emrSignBkav.SIGN_STT_ID = IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING;
            }

            if (this.entity.IsSignElectronic)
            {
                emrSignBkav.IS_SIGN_ELECTRONIC = Constant.IS_TRUE;
                emrSignBkav.COOR_X_RECTANGLE = (decimal)this.entity.PointSign.CoorXRectangle;
                emrSignBkav.COOR_Y_RECTANGLE = (decimal)this.entity.PointSign.CoorYRectangle;
                emrSignBkav.MAX_PAGE_NUMBER = this.entity.PointSign.MaxPageNumber;
                emrSignBkav.PAGE_NUMBER = this.entity.PointSign.PageNumber;
            }
            else
            {
                emrSignBkav.IS_SIGN_ELECTRONIC = this.isSignElectronic ? (short?)Constant.IS_TRUE : null;
            }

            if (signBkavTDO.SignedImageData != null)
            {
                emrSignBkav.IS_SIGN_BOARD = Constant.IS_TRUE;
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
            doc.MEDI_ORG_CODE = this.entity.MediOrgCode;
            doc.IS_OUTSIDE_TREATMENT = this.entity.IsOutsideTreatment ? (short?)1 : null;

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

        private void ProcessSign(EMR_TREATMENT treatment, V_EMR_SIGNER_FLOW signerFlow, List<EMR_SIGNER> emrSigners, List<EMR_FLOW> flows, List<EMR_SIGN> signs, string loginname, ref EMR_SIGN emrSignBkav, ref SignTDO signBkavTDO, ref EMR_SIGNER signerHsm)
        {
            if (IsNotNullOrEmpty(this.entity.Signs))
            {
                List<SignTDO> signTDOs = this.entity.Signs.OrderBy(o => o.NumOrder).ToList();

                foreach (SignTDO item in signTDOs)
                {
                    EMR_SIGN s = new EMR_SIGN();
                    EMR_SIGNER signer = null;
                    EMR_FLOW flow = null;
                    List<EMR_SIGN_FLOW_USER> emrSignFlowUsers = null;

                    if (item.SignerId.HasValue)
                    {
                        signer = emrSigners.FirstOrDefault(o => o.ID == item.SignerId.Value);
                    }
                    else if (!string.IsNullOrWhiteSpace(item.Loginname))
                    {
                        signer = emrSigners.FirstOrDefault(o => o.LOGINNAME == item.Loginname);
                    }
                    else if (item.FlowId.HasValue && flows != null)
                    {
                        emrSignFlowUsers = new List<EMR_SIGN_FLOW_USER>();
                        flow = flows.FirstOrDefault(o => o.ID == item.FlowId.Value);
                        List<string> unSigners = item.UnSigners.Split(',').ToList();
                        foreach (var signerName in unSigners)
                        {
                            emrSignFlowUsers.Add(new EMR_SIGN_FLOW_USER { LOGINNAME = signerName });
                        }
                    }

                    if (signer != null)
                    {
                        s.LOGINNAME = signer.LOGINNAME;
                        s.DEPARTMENT_CODE = signer.DEPARTMENT_CODE;
                        s.DEPARTMENT_NAME = signer.DEPARTMENT_NAME;
                        s.TITLE = signer.TITLE;
                        s.USERNAME = signer.USERNAME;
                        s.PCA_SERIAL = signer.PCA_SERIAL;

                        if (signerHsm == null && signer.LOGINNAME == loginname)
                        {
                            signerHsm = signer;
                            emrSignBkav = s;
                            signBkavTDO = item;
                        }
                    }
                    else if (IsNotNull(flow))
                    {
                        s.FLOW_ID = flow.ID;
                        s.ROOM_CODE = flow.ROOM_CODE;
                        s.ROOM_NAME = flow.ROOM_NAME;
                        s.ROOM_TYPE_CODE = flow.ROOM_TYPE_CODE;
                        s.EMR_SIGN_FLOW_USER = emrSignFlowUsers;
                    }
                    else if (treatment != null)
                    {
                        s.PATIENT_CODE = treatment.PATIENT_CODE;
                        s.FIRST_NAME = treatment.FIRST_NAME;
                        s.LAST_NAME = treatment.LAST_NAME;
                    }

                    s.NUM_ORDER = item.NumOrder;
                    //Dòng ký bệnh nhân/người nhà: chỉ nhận ghi chú khi khóa EMR.EMR_SIGN.PATIENT_SIGN_DESCRIPTION_INFO.OPTION = 1. Dòng nhân viên, dòng theo phòng không đổi
                    s.DESCRIPTION = (!String.IsNullOrWhiteSpace(s.PATIENT_CODE) && !EmrSignCFG.IS_PATIENT_SIGN_DESCRIPTION_INFO) ? null : item.Description;

                    signs.Add(s);
                }

                if (emrSignBkav == null && signs.Any())
                {
                    emrSignBkav = signs.First();
                    signBkavTDO = signTDOs.First();
                }
            }
            else if (IsNotNullOrEmpty(flows))
            {
                EmrSignerFlowViewFilterQuery flowFilter = new EmrSignerFlowViewFilterQuery();
                flowFilter.FLOW_IDs = flows.Select(o => o.ID).ToList();

                List<V_EMR_SIGNER_FLOW> signerFlows =
                    new GetManager.GetBusinessBO.GetBusinessBusiness().GetView<List<V_EMR_SIGNER_FLOW>>(flowFilter);
                if (IsNotNullOrEmpty(signerFlows))
                {
                    EmrSignerFilterQuery signFilter = new EmrSignerFilterQuery();
                    signFilter.IDs = signerFlows.Select(o => o.SIGNER_ID).ToList();

                    emrSigners = new GetManager.GetSignerBO.GetSignerBusiness().Get<List<EMR_SIGNER>>(signFilter);

                    foreach (var flow in flows)
                    {
                        EMR_SIGN s = new EMR_SIGN
                        {
                            FLOW_ID = flow.ID,
                            ROOM_CODE = flow.ROOM_CODE,
                            ROOM_NAME = flow.ROOM_NAME,
                            ROOM_TYPE_CODE = flow.ROOM_TYPE_CODE,
                            NUM_ORDER = flow.NUM_ORDER
                        };

                        List<EMR_SIGN_FLOW_USER> emrSignFlowUsers = new List<EFMODEL.DataModels.EMR_SIGN_FLOW_USER>();

                        // Lấy danh sách user của flow, loại bỏ người ký hiện tại
                        List<string> unSigners = signerFlows.Where(o => o.FLOW_ID == flow.ID).Select(o => o.LOGINNAME).Distinct().ToList();
                        if (IsNotNullOrEmpty(unSigners))
                        {
                            foreach (var item in unSigners)
                            {
                                emrSignFlowUsers.Add(new EMR_SIGN_FLOW_USER { LOGINNAME = item });
                            }
                        }
                        s.EMR_SIGN_FLOW_USER = emrSignFlowUsers;

                        if (signerFlows.Any(o => o.FLOW_ID == flow.ID && o.LOGINNAME == loginname))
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
                                signerHsm = signer;
                            }

                            if (emrSignBkav == null)
                            {
                                emrSignBkav = s;
                                signBkavTDO = new SignTDO
                                {
                                    FlowId = s.FLOW_ID,
                                    RoomCode = s.ROOM_CODE,
                                    RoomName = s.ROOM_NAME,
                                    RoomTypeCode = s.ROOM_TYPE_CODE,
                                    NumOrder = s.NUM_ORDER
                                };
                            }
                        }

                        signs.Add(s);
                    }
                }

            }
        }

        private void CreateEmrSign(List<EMR_SIGN> signs)
        {
            signs.ForEach(o => o.DOCUMENT_ID = this.recentDocument.ID);
            this.emrSignCreate = new DocumentBusinessObject(param).CreateBehavior<EMR_SIGN>(signs);
            if (this.emrSignCreate == null || !this.emrSignCreate.Run())
            {
                throw new Exception("Tao EMR_SIGN that bai");
            }
        }

        private void UpdateDocumentNextFlowIdWhenCreate(List<EMR_SIGN> signs)
        {
            if (this.entity.IsSignParallel == true || signs == null || !signs.Any())
            {
                this.recentDocument.NEXT_FLOW_ID = null;
                return;
            }

            EMR_SIGN firstSign = signs.OrderBy(o => o.NUM_ORDER).First();
            this.recentDocument.NEXT_FLOW_ID = firstSign.ID;
        }


        private void ProcessHsmSign(EMR_TREATMENT treatment, EMR_SIGN emrSignBka, SignTDO signBkavTDO, EMR_SIGNER signerHsm, EMR_RELATION relation, ref MemoryStream signStream, ref DisplayConfig display, ref bool isWait, ref MemoryStream signStreamJson, ref MemoryStream signStreamXml)
        {
            string fullFileName = "";
            string fullFileNameXml = "";
            string fullFileNameJson = "";
            if (emrSignBka != null && signBkavTDO != null)
            {
                this.signType = EmrSignCFG.HSM_INTEGRATE_OPTION;

                #region dataSign
                DisplayConfig displayConfig = new DisplayConfig();
                displayConfig.CoorXRectangle = this.entity.PointSign.CoorXRectangle;
                displayConfig.CoorYRectangle = this.entity.PointSign.CoorYRectangle;
                displayConfig.NumberPageSign = this.entity.PointSign.PageNumber;
                displayConfig.TotalPageSign = this.entity.PointSign.MaxPageNumber;
                if (this.entity.PointSign.IsDisplaySignature.HasValue)
                {
                    displayConfig.IsDisplaySignature = this.entity.PointSign.IsDisplaySignature.Value;
                }

                if (this.entity.PointSign.WidthRectangle.HasValue)
                {
                    displayConfig.WidthRectangle = this.entity.PointSign.WidthRectangle.Value;
                }
                else if (EmrSignCFG.APPEARANCE_OPTION.WidthRectangle.HasValue)
                {
                    displayConfig.WidthRectangle = EmrSignCFG.APPEARANCE_OPTION.WidthRectangle.Value;
                }

                if (this.entity.PointSign.HeightRectangle.HasValue)
                {
                    displayConfig.HeightRectangle = this.entity.PointSign.HeightRectangle.Value;
                }
                else if (EmrSignCFG.APPEARANCE_OPTION.HeightRectangle.HasValue)
                {
                    displayConfig.HeightRectangle = EmrSignCFG.APPEARANCE_OPTION.HeightRectangle.Value;
                }
                if (this.entity.PointSign.SizeFont.HasValue)
                {
                    displayConfig.SizeFont = this.entity.PointSign.SizeFont.Value;
                }
                else if (EmrSignCFG.APPEARANCE_OPTION.SizeFont.HasValue)
                {
                    displayConfig.SizeFont = EmrSignCFG.APPEARANCE_OPTION.SizeFont.Value;
                }
                if (this.entity.PointSign.TextPosition.HasValue)
                {
                    displayConfig.TextPosition = (Inventec.Common.SignFile.Constans.TEXT_POSITON)this.entity.PointSign.TextPosition.Value;
                }
                else if (EmrSignCFG.APPEARANCE_OPTION.TextPosition.HasValue)
                {
                    displayConfig.TextPosition = (Inventec.Common.SignFile.Constans.TEXT_POSITON)EmrSignCFG.APPEARANCE_OPTION.TextPosition.Value;
                }
                if (this.entity.PointSign.TypeDisplay.HasValue)
                {
                    displayConfig.TypeDisplay = this.entity.PointSign.TypeDisplay.Value;
                }
                else
                {
                    if (EmrSignCFG.SIGN_DISPLAY_OPTION == 1)
                    {
                        displayConfig.TypeDisplay = Inventec.Common.SignFile.Constans.DISPLAY_RECTANGLE_TEXT;
                    }
                    else if (EmrSignCFG.SIGN_DISPLAY_OPTION == 2)
                    {
                        displayConfig.TypeDisplay = Inventec.Common.SignFile.Constans.DISPLAY_IMAGE_STAMP;
                    }
                    else if (EmrSignCFG.SIGN_DISPLAY_OPTION == 3)
                    {
                        displayConfig.IsDisplaySignature = false;
                    }
                    else
                    {
                        displayConfig.TypeDisplay = Inventec.Common.SignFile.Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
                    }
                }

                if (!String.IsNullOrWhiteSpace(this.entity.PointSign.FormatRectangleText))
                {
                    displayConfig.FormatRectangleText = this.entity.PointSign.FormatRectangleText;
                }
                else
                {
                    if (EmrSignCFG.SIGN_INFO_DISPLAY_OPTION == 1)
                    {
                        displayConfig.FormatRectangleText = Inventec.Common.SignFile.Constans.SIGN_TEXT_FORMAT_3_1;
                    }
                    else if (EmrSignCFG.SIGN_INFO_DISPLAY_OPTION == 2)
                    {
                        displayConfig.FormatRectangleText = Inventec.Common.SignFile.Constans.SIGN_TEXT_FORMAT_3__NO_DATE;
                    }
                    else if (EmrSignCFG.SIGN_INFO_DISPLAY_OPTION == 3)
                    {
                        displayConfig.FormatRectangleText = Inventec.Common.SignFile.Constans.SIGN_TEXT_FORMAT_3__NO_TITLE;
                    }
                    else if (EmrSignCFG.SIGN_INFO_DISPLAY_OPTION > 0)//4, 5, ...
                    {
                        displayConfig.FormatRectangleText = EmrSignCFG.SIGN_INFO_DISPLAY_OPTION + "";
                    }
                }

                if (displayConfig.TextFormat == null)
                    displayConfig.TextFormat = new FontConfig();
                if (this.entity.PointSign.Alignment.HasValue)
                {
                    displayConfig.TextFormat.Alignment = (Inventec.Common.SignFile.ALIGNMENT_OPTION)this.entity.PointSign.Alignment.Value;
                }
                else if (EmrSignCFG.APPEARANCE_OPTION.Alignment != null)
                {
                    displayConfig.TextFormat.Alignment = (Inventec.Common.SignFile.ALIGNMENT_OPTION)EmrSignCFG.APPEARANCE_OPTION.Alignment;
                }

                if (this.entity.PointSign.IsBold.HasValue)
                {
                    displayConfig.TextFormat.IsBold = this.entity.PointSign.IsBold.Value;
                }
                else if (EmrSignCFG.APPEARANCE_OPTION.IsBold != null)
                {
                    displayConfig.TextFormat.IsBold = EmrSignCFG.APPEARANCE_OPTION.IsBold.Value;
                }

                if (this.entity.PointSign.IsItalic.HasValue)
                {
                    displayConfig.TextFormat.IsItalic = this.entity.PointSign.IsItalic.Value;
                }
                else if (EmrSignCFG.APPEARANCE_OPTION.IsItalic != null)
                {
                    displayConfig.TextFormat.IsItalic = EmrSignCFG.APPEARANCE_OPTION.IsItalic.Value;
                }

                if (this.entity.PointSign.IsUnderlined.HasValue)
                {
                    displayConfig.TextFormat.IsUnderlined = this.entity.PointSign.IsUnderlined.Value;
                }
                else if (EmrSignCFG.APPEARANCE_OPTION.IsUnderlined != null)
                {
                    displayConfig.TextFormat.IsUnderlined = EmrSignCFG.APPEARANCE_OPTION.IsUnderlined.Value;
                }

                if (!string.IsNullOrEmpty(this.entity.PointSign.FontName))
                {
                    displayConfig.TextFormat.FontName = this.entity.PointSign.FontName;
                }
                else if (!string.IsNullOrEmpty(EmrSignCFG.APPEARANCE_OPTION.FontName))
                {
                    displayConfig.TextFormat.FontName = EmrSignCFG.APPEARANCE_OPTION.FontName;
                }

                bool isSignPatient = false;
                EMR_PATIENT_CERTIFICATE cer = null;
                if (signerHsm != null)
                {
                    var title = IsNotNullOrEmpty(emrSignBka.TITLE) ? emrSignBka.TITLE : (signerHsm != null ? signerHsm.TITLE : null);
                    if (CommonCFG.PLACE_SIGN_OPTION == 2)
                    {
                        displayConfig.Location = this.entity.WorkingDepartmentName + "|" + title;
                    }
                    else if (CommonCFG.PLACE_SIGN_OPTION == 3)
                    {
                        displayConfig.Location = (this.entity.WorkingDepartmentName ?? emrSignBka.DEPARTMENT_NAME) + "|" + title;
                    }
                    else
                    {
                        displayConfig.Location = emrSignBka.DEPARTMENT_NAME + "|" + title;
                    }

                    if (signerHsm != null && signerHsm.SIGNATURE_DISPLAY_TYPE.HasValue)
                    {
                        if (signerHsm.SIGNATURE_DISPLAY_TYPE.Value == Constant.SIGNATURE_DISPLAY_TYPE__ANH_VA_TT_KY)
                        {
                            //hiển thị ảnh và chữ mà không có thông tin ảnh thì chỉ hiển thị chữ.
                            if (signerHsm.SIGN_IMAGE != null && signerHsm.SIGN_IMAGE.Length > 0)
                            {
                                displayConfig.BImage = signerHsm.SIGN_IMAGE;
                                displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
                            }
                            else
                            {
                                displayConfig.TypeDisplay = Constans.DISPLAY_RECTANGLE_TEXT;
                            }
                        }
                        else if (signerHsm.SIGNATURE_DISPLAY_TYPE.Value == Constant.SIGNATURE_DISPLAY_TYPE__CHI_ANH_KY)
                        {
                            //hiển thị ảnh mà không có thông tin ảnh thì không hiển thị.
                            if (signerHsm.SIGN_IMAGE != null && signerHsm.SIGN_IMAGE.Length > 0)
                            {
                                displayConfig.BImage = signerHsm.SIGN_IMAGE;
                                displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP;
                            }
                        }
                        else if (signerHsm.SIGNATURE_DISPLAY_TYPE.Value == Constant.SIGNATURE_DISPLAY_TYPE__CHI_TT_KY)
                        {
                            displayConfig.TypeDisplay = Constans.DISPLAY_RECTANGLE_TEXT;
                        }
                        else if (signerHsm.SIGNATURE_DISPLAY_TYPE.Value == Constant.SIGNATURE_DISPLAY_TYPE__KHONG_HIEN_THI)
                        {
                            //Khong hien thi chu ky: ky vo hinh, khong ve o anh/chu. Truoc day khong co nhanh nay nen roi xuong ve o anh rong co vien -> hien 1 vach ngang (vCong 62054)
                            displayConfig.IsDisplaySignature = false;
                        }
                    }
                    else if (signerHsm != null && signerHsm.SIGN_IMAGE != null && signerHsm.SIGN_IMAGE.Length > 0)
                    {
                        if (displayConfig.TypeDisplay <= 0)
                        {
                            displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
                        }
                        displayConfig.BImage = signerHsm.SIGN_IMAGE;
                    }
                    else
                    {
                        if (displayConfig.TypeDisplay == Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT)
                        {
                            displayConfig.TypeDisplay = Constans.DISPLAY_RECTANGLE_TEXT;
                        }
                    }

                    if (signerHsm != null && signerHsm.SIGNALTURE_IMAGE_WIDTH.HasValue && signerHsm.SIGNALTURE_IMAGE_WIDTH.Value > 0)
                    {
                        displayConfig.SignaltureImageWidth = (float)signerHsm.SIGNALTURE_IMAGE_WIDTH.Value;
                    }

                    emrSignBka.LOGINNAME = signerHsm.LOGINNAME;
                    emrSignBka.DEPARTMENT_CODE = signerHsm.DEPARTMENT_CODE;
                    emrSignBka.DEPARTMENT_NAME = signerHsm.DEPARTMENT_NAME;
                    emrSignBka.PCA_SERIAL = signerHsm.PCA_SERIAL;
                    emrSignBka.TITLE = signerHsm.TITLE;
                    emrSignBka.USERNAME = signerHsm.USERNAME;
                    emrSignBka.PASSWORD = signerHsm.PASSWORD;
                    emrSignBka.SECRET_KEY = signerHsm.SECRET_KEY;
                    if (signerHsm != null && !String.IsNullOrWhiteSpace(signerHsm.PCA_SERIAL) &&
                        (!String.IsNullOrWhiteSpace(signerHsm.CMND_NUMBER) || !String.IsNullOrWhiteSpace(signerHsm.HSM_USER_CODE) || !String.IsNullOrWhiteSpace(signerHsm.PASSWORD) || !String.IsNullOrWhiteSpace(signerHsm.SECRET_KEY)))
                    {
                        this.cmnd = signerHsm.CMND_NUMBER;
                        this.HsmUserCode = signerHsm.HSM_USER_CODE;
                        this.cardCodeOrSerial = signerHsm.PCA_SERIAL;
                        this.password = signerHsm.PASSWORD;
                        this.secretKey = signerHsm.SECRET_KEY;
                    }
                    else if (signerHsm != null && this.signType == EmrSignCFG.HSMIntegrateOption.HSM_CMC && EmrSignCFG.IS_CMC_PLATFORM
                        && String.IsNullOrWhiteSpace(signerHsm.PCA_SERIAL) && !String.IsNullOrWhiteSpace(signerHsm.CMND_NUMBER))
                    {
                        //Nen tang CMC: CMC cap san CTS bac si, Nguoi ky chi khai CCCD (So CMND) -> tim CTS tren HubCA theo CCCD
                        string cmcError;
                        bool cmcLookupError;
                        string cmcCertAlias = HSMServer.CMC.CmcSignerCertFinder.FindCertAliasByCccd(signerHsm.CMND_NUMBER.Trim(), out cmcError, out cmcLookupError);
                        if (!String.IsNullOrWhiteSpace(cmcCertAlias))
                        {
                            this.cmnd = signerHsm.CMND_NUMBER.Trim();
                            this.HsmUserCode = signerHsm.HSM_USER_CODE;
                            this.cardCodeOrSerial = cmcCertAlias;
                            this.password = signerHsm.PASSWORD;
                            this.secretKey = signerHsm.SECRET_KEY;
                            if (cmcCertAlias.Length <= 50)
                            {
                                emrSignBka.PCA_SERIAL = cmcCertAlias;
                            }
                        }
                        else if (!cmcLookupError && EmrSignCFG.SIGNING_OPTION == 2)
                        {
                            //Chua co CTS CMC: ky dien tu nhu nguoi ky khong khai bao Serial chung thu
                            LogSystem.Info("CMC: nguoi ky " + signerHsm.LOGINNAME + " chua co CTS theo CCCD, ky dien tu. " + cmcError);
                            this.isSignElectronic = true;
                            displayConfig.Contact = signerHsm.USERNAME;
                        }
                        else
                        {
                            //Loi tra cuu HubCA (ket noi, keyAuth, cau hinh), CTS khong mang CCCD nguoi ky, hoac khong cho ky dien tu: bao loi, khong ky dien tu thay
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongLayDuocChuKySo);
                            if (!String.IsNullOrWhiteSpace(cmcError))
                            {
                                param.Messages.Add(cmcError);
                            }
                            throw new Exception("Khong lay duoc CTS CMC theo CCCD cua nguoi ky " + signerHsm.LOGINNAME + (cmcLookupError ? " (loi tra cuu HubCA)" : ""));
                        }
                    }
                    else if (signerHsm != null && EmrSignCFG.SIGNING_OPTION == 2)
                    {
                        this.isSignElectronic = String.IsNullOrWhiteSpace(signerHsm.PCA_SERIAL);
                        if (this.isSignElectronic)
                        {
                            displayConfig.Contact = signerHsm.USERNAME;
                        }
                    }
                    else
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSigner__KhongCoThongTinCKSHoacCMNND);
                        throw new Exception("Nguoi ky khong co thong tin CKS hoac CMND");
                    }
                }
                else
                {
                    //bệnh nhân ký không có thông tin HSM
                    //bệnh nhân và người nhà sẽ thực hiện như cũ. gọi của bkav
                    isSignPatient = true;
                    displayConfig.TypeDisplay = Constans.DISPLAY_RECTANGLE_TEXT;
                    this.cmnd = signBkavTDO.CmndNumber;
                    this.HsmUserCode = signBkavTDO.CmndNumber;
                    emrSignBka.CARD_CODE = signBkavTDO.CardCode;
                    emrSignBka.SERVICE_CODE = signBkavTDO.ServiceCode;
                    emrSignBka.LINK_CODE = signBkavTDO.LinkCode;
                    if (signType != EmrSignCFG.HSMIntegrateOption.HSM_BKAV && signType != EmrSignCFG.HSMIntegrateOption.HSM_VIETSENS && signType != EmrSignCFG.HSMIntegrateOption.HSM_CMC && signType != EmrSignCFG.HSMIntegrateOption.HSM_VIETELCA && signType != EmrSignCFG.HSMIntegrateOption.HSM_INTRUSTCA)
                    {
                        signType = EmrSignCFG.HSMIntegrateOption.HSM_BKAV;
                    }

                    if (signType == EmrSignCFG.HSMIntegrateOption.HSM_BKAV)
                    {
                        this.cardCodeOrSerial = signBkavTDO.LinkCode;
                    }
                    else if (signType == EmrSignCFG.HSMIntegrateOption.HSM_VIETSENS)
                    {
                        this.cardCodeOrSerial = signBkavTDO.CardCode;
                    }
                    //nếu người nhà ký không kiểm tra chứng thư
                    if (relation != null || signBkavTDO.SignedImageData != null)
                    {
                        if (relation != null)
                        {
                            emrSignBka.RELATION_NAME = relation.RELATION_NAME;
                            emrSignBka.RELATION_PEOPLE_NAME = signBkavTDO.RelationPeopleName;
                            if (!String.IsNullOrWhiteSpace(signBkavTDO.CmndNumber))
                            {
                                EmrPatientCertificateFilterQuery pFilter = new EmrPatientCertificateFilterQuery();
                                pFilter.CCCD_NUMBER__EXACT = signBkavTDO.CmndNumber;
                                List<EMR_PATIENT_CERTIFICATE> cers = new GetPatientBusiness().Get<List<EMR_PATIENT_CERTIFICATE>>(pFilter);
                                if (cer != null)
                                {
                                    cer = cers.FirstOrDefault(o => !o.EXPIRED_DATE.HasValue || o.EXPIRED_DATE.Value > Inventec.Common.DateTime.Get.Now());
                                    Inventec.Common.Logging.LogSystem.Info(string.Format("cers: {0}", cer));
                                    if (cer != null && !string.IsNullOrWhiteSpace(cer.SERIAL_NUMBER))
                                    {
                                        this.cmnd = cer.CCCD_NUMBER;
                                        this.cardCodeOrSerial = cer.SERIAL_NUMBER;
                                        this.HsmUserCode = "";
                                        this.secretKey = "";
                                        this.password = "";
                                        this.isSignElectronic = false;
                                        emrSignBka.PCA_SERIAL = cer.SERIAL_NUMBER;
                                        displayConfig.BImage = cer.SIGN_IMAGE;
                                        Inventec.Common.Logging.LogSystem.Info(string.Format("signBkavTDO.SignedImageData: {0}", signBkavTDO.SignedImageData));
                                        // Nếu có ảnh chữ ký gửi lên thì giữ nguyên, ngược lại lấy ảnh từ DB
                                        if (signBkavTDO.SignedImageData != null)
                                        {
                                            displayConfig.BImage = signBkavTDO.SignedImageData;
                                            // Convert sang Base64 để log
                                            string base64String = Convert.ToBase64String(signBkavTDO.SignedImageData);

                                            // Ghi log
                                            LogSystem.Info("SignedImageData Base64: " + base64String);
                                        }
                                        else
                                        {
                                            displayConfig.BImage = cer.SIGN_IMAGE;
                                        }
                                        displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
                                        Inventec.Common.Logging.LogSystem.Info(string.Format("SIGN_IMAGE: {0}", cer.SIGN_IMAGE));
                                        signType = EmrSignCFG.HSMIntegrateOption.HSM_CMC;
                                    }
                                    else
                                    {
                                        cer = null;
                                    }
                                }
                            }
                        }
                        else
                        {
                            emrSignBka.RELATION_NAME = signBkavTDO.RelationName;
                            emrSignBka.RELATION_PEOPLE_NAME = signBkavTDO.RelationPeopleName;

                            // Kiểm tra chứng thư số của bệnh nhân. Không có CCCD thì không tra: filter bỏ qua điều kiện CCCD rỗng nên sẽ lấy nhầm CTS của bệnh nhân khác
                            List<EMR_PATIENT_CERTIFICATE> cers = null;
                            if (!String.IsNullOrWhiteSpace(signBkavTDO.CmndNumber))
                            {
                                EmrPatientCertificateFilterQuery pFilter = new EmrPatientCertificateFilterQuery();
                                pFilter.CCCD_NUMBER__EXACT = signBkavTDO.CmndNumber;
                                cers = new GetPatientBusiness().Get<List<EMR_PATIENT_CERTIFICATE>>(pFilter);
                            }
                            if (IsNotNullOrEmpty(cers))
                            {
                                cer = cers.FirstOrDefault(o => !o.EXPIRED_DATE.HasValue || o.EXPIRED_DATE.Value > Inventec.Common.DateTime.Get.Now());
                                Inventec.Common.Logging.LogSystem.Info(string.Format("cers222222: {0}", cer));
                                if (cer != null && !string.IsNullOrWhiteSpace(cer.SERIAL_NUMBER))
                                {
                                    // Gán thông tin chứng thư số cho bệnh nhân
                                    this.cmnd = cer.CCCD_NUMBER;
                                    this.cardCodeOrSerial = cer.SERIAL_NUMBER;
                                    this.HsmUserCode = "";
                                    this.secretKey = "";
                                    this.password = "";
                                    this.isSignElectronic = false;
                                    emrSignBka.PCA_SERIAL = cer.SERIAL_NUMBER;
                                    displayConfig.BImage = cer.SIGN_IMAGE;
                                    displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
                                    Inventec.Common.Logging.LogSystem.Info(string.Format("signBkavTDO.SignedImageData222222: {0}", signBkavTDO.SignedImageData));
                                    // Nếu có ảnh chữ ký gửi lên thì giữ nguyên, ngược lại lấy ảnh từ DB
                                    if (signBkavTDO.SignedImageData != null)
                                    {
                                        displayConfig.BImage = signBkavTDO.SignedImageData;
                                        // Convert sang Base64 để log
                                        string base64String = Convert.ToBase64String(signBkavTDO.SignedImageData);

                                        // Ghi log
                                        LogSystem.Info("SignedImageData111 Base64: " + base64String);
                                    }
                                    else
                                    {
                                        displayConfig.BImage = cer.SIGN_IMAGE;
                                    }
                                    Inventec.Common.Logging.LogSystem.Info(string.Format("SIGN_IMAGE222222222: {0}", cer.SIGN_IMAGE));
                                    signType = EmrSignCFG.HSMIntegrateOption.HSM_CMC;
                                }
                                else { cer = null; }
                            }

                            // Nếu có ảnh chữ ký gửi lên mà không có chứng thư số thì ký điện tử
                            if (signBkavTDO.SignedImageData != null && (cers == null || cers.Count == 0))
                            {
                                displayConfig.BImage = signBkavTDO.SignedImageData;
                                displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
                                this.isSignElectronic = true;
                            }

                            // Gán thông tin username và password rỗng cho bệnh nhân
                            emrSignBka.USERNAME = "";
                            emrSignBka.PASSWORD = "";

                            // Nếu có các thông tin khác cần gán cho emrSignBka thì xử lý tại đây
                            // Ví dụ: emrSignBka.SERVICE_CODE, emrSignBka.LINK_CODE, v.v.
                            emrSignBka.SERVICE_CODE = signBkavTDO.ServiceCode;
                            emrSignBka.LINK_CODE = signBkavTDO.LinkCode;
                            emrSignBka.CARD_CODE = signBkavTDO.CardCode;
                        }

                    }
                    else
                    {
                        //Kiểm tra chứng thư của bệnh nhân. Không có CCCD thì không tra: filter bỏ qua điều kiện CCCD rỗng nên sẽ lấy nhầm CTS của bệnh nhân khác
                        List<EMR_PATIENT_CERTIFICATE> cers = null;
                        if (!String.IsNullOrWhiteSpace(signBkavTDO.CmndNumber))
                        {
                            EmrPatientCertificateFilterQuery pFilter = new EmrPatientCertificateFilterQuery();
                            pFilter.CCCD_NUMBER__EXACT = signBkavTDO.CmndNumber;
                            cers = new GetPatientBusiness().Get<List<EMR_PATIENT_CERTIFICATE>>(pFilter);
                        }
                        if (IsNotNullOrEmpty(cers))
                        {
                            cer = cers.FirstOrDefault(o => !o.EXPIRED_DATE.HasValue || o.EXPIRED_DATE.Value > Inventec.Common.DateTime.Get.Now());
                            Inventec.Common.Logging.LogSystem.Info(string.Format("cers1111: {0}", cer));
                            if (cer != null && !string.IsNullOrWhiteSpace(cer.SERIAL_NUMBER))
                            {
                                this.cmnd = cer.CCCD_NUMBER;
                                this.cardCodeOrSerial = cer.SERIAL_NUMBER;
                                this.HsmUserCode = "";
                                this.secretKey = "";
                                this.password = "";
                                this.isSignElectronic = false;
                                emrSignBka.PCA_SERIAL = cer.SERIAL_NUMBER;
                                displayConfig.BImage = cer.SIGN_IMAGE;
                                displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;

                                Inventec.Common.Logging.LogSystem.Info(string.Format("SignedImageData1111: {0}", signBkavTDO.SignedImageData));
                                // Nếu có ảnh chữ ký gửi lên thì giữ nguyên, ngược lại lấy ảnh từ DB
                                if (signBkavTDO.SignedImageData != null)
                                {
                                    displayConfig.BImage = signBkavTDO.SignedImageData;
                                    // Convert sang Base64 để log
                                    string base64String = Convert.ToBase64String(signBkavTDO.SignedImageData);

                                    // Ghi log
                                    LogSystem.Info("SignedImageData22 Base64: " + base64String);
                                }
                                else
                                {
                                    displayConfig.BImage = cer.SIGN_IMAGE;
                                }
                                Inventec.Common.Logging.LogSystem.Info(string.Format("SIGN_IMAGE111: {0}", cer.SIGN_IMAGE));
                                signType = EmrSignCFG.HSMIntegrateOption.HSM_CMC;
                            }
                            else { cer = null; }
                        }
                    }

                    emrSignBka.USERNAME = "";
                    emrSignBka.PASSWORD = "";
                }
                if (!string.IsNullOrWhiteSpace(emrSignBka.PATIENT_CODE))
                {
                    V_EMR_DOCUMENT document = new GetManager.GetDocumentBO.GetDocumentBusiness().GetView<V_EMR_DOCUMENT>(emrSignBka.DOCUMENT_ID);
                    if (document != null)
                    {
                        if (document.PATIENT_SIGNATURE_DISPLAY_TYPE == null)
                        {
                            displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
                        }
                        else
                        {
                            if (document.PATIENT_SIGNATURE_DISPLAY_TYPE == (long)PatientSignatureDisplayTypeOption.noDisplaySignature)
                            {
                                displayConfig.IsDisplaySignature = true;
                            }
                            else if (document.PATIENT_SIGNATURE_DISPLAY_TYPE == (long)PatientSignatureDisplayTypeOption.displayRectangleText)
                            {
                                displayConfig.TypeDisplay = Constans.DISPLAY_RECTANGLE_TEXT;
                            }
                            else if (document.PATIENT_SIGNATURE_DISPLAY_TYPE == (long)PatientSignatureDisplayTypeOption.displayImageStamp)
                            {
                                displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP;
                            }
                        }
                    }
                }

                #endregion

                //bệnh nhân ký không có chứng thư và có ảnh vân tay/chữ ký thì ký điện tử 
                if (signBkavTDO.SignedImageData != null && cer == null)
                {
                    displayConfig.BImage = signBkavTDO.SignedImageData;
                    displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
                    //gán đề bỏ qua bước lấy chữ ký số
                    this.isSignElectronic = true;
                }

                LogSystem.Info("____isSignElectronic: " + isSignElectronic + "____signType: " + signType);

                X509Certificate2 certificate = null;
                TimestampConfig timestampConfig = null;
                if (!this.isSignElectronic)
                {
                    SignHashData signHashData = new SignHashData();

                    if (recentDocument != null && this.signType == EmrSignCFG.HSMIntegrateOption.HSM_VIETELCA)
                    {
                        signHashData.documents = new List<Document>() { new Document(this.recentDocument.ID, this.recentDocument.DOCUMENT_NAME) };
                    }

                    LogSystem.Info(string.Format("HSMData: Key={0}, Cmnd={1}, Id={2}, Password={3}, SecretKey={4}, signType={5}", cardCodeOrSerial, cmnd, HsmUserCode, password, secretKey, signType));
                    HSMData dataProcess = new HSMData { Key = cardCodeOrSerial, Cmnd = cmnd, Id = HsmUserCode, Password = password, SecretKey = secretKey, HsmUserCode = HsmUserCode, signHashData = signHashData, IsPatientSign = isSignPatient };

                    dataProcess.UpdateAuthen = signerAuthProcessor.UpdateAuthen;
                    dataProcess.GetAuthenJson = signerAuthProcessor.GetAuthenJson;
                    hsmServer = HSMServer.HSMFactory.GetProcessor(param, dataProcess, signType);

                    if (hsmServer == null)
                    {
                        LogSystem.Error("hsmServer is null after HSMFactory.GetProcessor");
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__KetNoiServerKyHSMThatBaiVuiLongLienHQuanTri);
                        throw new Exception("IsReadySign is false");
                    }

                    LogSystem.Info(string.Format("CheckSignOffline input: FLOW_ID={0}, LOGINNAME={1}", emrSignBka.FLOW_ID, emrSignBka.LOGINNAME));
                    object[] data = new object[] { emrSignBka.FLOW_ID, emrSignBka.LOGINNAME };
                    LogSystem.Info(string.Format("CheckSignOffline result: {0}", data));
                    if (hsmServer.CheckSignOffline(data))
                    {
                        display = displayConfig;
                        isWait = true;
                        return;
                    }

                    LogSystem.Info("end hsmServer");

                    timestampConfig = new TimestampConfig();
                    timestampConfig.UseTimestamp = false;
                    string certBase64 = null;
                    try
                    {
                        LogSystem.Info(string.Format("GetCertificate input: cardCodeOrSerial={0}, cmnd={1}", cardCodeOrSerial, cmnd));
                        object[] datacer = new object[] { cardCodeOrSerial, cmnd };
                        LogSystem.Info(string.Format("GetCertificate output: certBase64={0}", certBase64 != null ? certBase64.Substring(0, Math.Min(certBase64.Length, 50)) + "..." : "null"));
                        certBase64 = hsmServer.GetCertificate();
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(ex);
                        LogSystem.Error(string.Format("Exception in GetCertificate: {0}", ex.Message));
                    }

                    if (String.IsNullOrWhiteSpace(certBase64) && !isSignPatient)
                    {
                        LogSystem.Error(string.Format("certBase64 is null or empty. Cmnd={0}, LinkCodeOrSerial={1}, isSignPatient={2}", cmnd, cardCodeOrSerial, isSignPatient));
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongLayDuocChuKySo);
                        throw new Exception("Khong lay duoc chu ky so: Cmnd, LinkCodeOrSerial: " + cmnd + "," + cardCodeOrSerial);
                    }

                    try
                    {
                        certificate = new X509Certificate2(Convert.FromBase64String(certBase64));
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(ex);
                        LogSystem.Error("certBase64: " + certBase64 + "; Cmnd, LinkCodeOrSerial: " + cmnd + "," + cardCodeOrSerial);
                    }

                    if (certificate == null && !isSignPatient)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__ChuKySoKhongChinhXac);
                        throw new Exception("Chu Ky So Khong Chinh Xac. Cmnd, LinkCodeOrSerial: " + cmnd + "," + cardCodeOrSerial);
                    }
                    else
                    {
                        LogSystem.Debug("certBase64: " + certBase64);
                        LogSystem.Debug("isSignPatient: " + isSignPatient);
                    }
                }

                //Trường hợp thông tin lượt ký hiện tại là bệnh nhân ký
                //Lấy thông tin chứng thư số của bệnh nhân(EMR_PATIENT_CERTIFICATE) theo thông tin mã bệnh nhân
                //Nếu có thông tin chứng thư số thì thực hiện gọi đến server ký số như đối với bác sĩ ký.
                //Nếu không có thông tin chứng thư số thì thực hiện ký điện tử như hiện tại.
                if (isSignPatient)
                {
                    if (relation != null || signBkavTDO.SignedImageData != null)
                    {
                        //Câu hình hệ thống bằng 1 thì luôn xử lý ký điện tử với BN ký, không quan tâm thẻ kcb của BN được cấp chứng thư số hay không
                        //Thẻ kcb của bệnh nhân chưa được cấp phát chứng thư số thì tự động chuyển sang ký điện tử
                        //Nếu thẻ kcb của bệnh nhân đã cấp phát chứng thư số thì ký số như cũ
                        if (isSignPatient && (certificate == null || EmrSignCFG.PATIENT_SIGN_OPTION == 1))
                        {
                            this.isSignElectronic = true;
                            //bệnh nhân ký
                            if (!String.IsNullOrWhiteSpace(emrSignBka.RELATION_PEOPLE_NAME))
                            {
                                displayConfig.Contact = string.Format("{0} - {1}", emrSignBka.RELATION_PEOPLE_NAME, emrSignBka.RELATION_NAME);
                            }
                            else
                            {
                                displayConfig.Contact = string.Format("{0} {1}", emrSignBka.LAST_NAME, emrSignBka.FIRST_NAME).Trim();
                            }
                        }
                    }
                    else
                    {
                        //Câu hình hệ thống bằng 1 thì luôn xử lý ký điện tử với BN ký, không quan tâm thẻ kcb của BN được cấp chứng thư số hay không
                        //Thẻ kcb của bệnh nhân chưa được cấp phát chứng thư số thì tự động chuyển sang ký điện tử
                        //Nếu thẻ kcb của bệnh nhân đã cấp phát chứng thư số thì ký số như cũ
                        if (isSignPatient && (certificate == null || EmrSignCFG.PATIENT_SIGN_OPTION == 1))
                        {
                            this.isSignElectronic = true;
                            //bệnh nhân ký
                            if (!String.IsNullOrWhiteSpace(emrSignBka.RELATION_PEOPLE_NAME))
                            {
                                displayConfig.Contact = string.Format("{0} - {1}", emrSignBka.RELATION_PEOPLE_NAME, emrSignBka.RELATION_NAME);
                            }
                            else
                            {
                                displayConfig.Contact = string.Format("{0} {1}", emrSignBka.LAST_NAME, emrSignBka.FIRST_NAME).Trim();
                            }
                        }
                    }
                }
                //CMC: người nhà ký SỐ (có chứng thư, không chuyển sang ký điện tử) vẫn hiển thị "Tên người nhà - Quan hệ" như khi ký điện tử;
                //không gán thì thư viện ký lấy tên chủ chứng thư (CN) nên thiếu quan hệ.
                if (EmrSignCFG.IS_CMC_PLATFORM && isSignPatient && !this.isSignElectronic && certificate != null
                    && !String.IsNullOrWhiteSpace(emrSignBka.RELATION_PEOPLE_NAME))
                {
                    displayConfig.Contact = String.IsNullOrWhiteSpace(emrSignBka.RELATION_NAME)
                        ? emrSignBka.RELATION_PEOPLE_NAME
                        : string.Format("{0} - {1}", emrSignBka.RELATION_PEOPLE_NAME, emrSignBka.RELATION_NAME);
                    //Ký số HSM (ký hash) cần Inventec.Common.SignFile có GetSignerDisplayName (dùng Contact thay cho CN chứng thư)
                }
                // Khi gọi vào thư viện ký số(Inventec.Common.SignFile) cần truyền vào trong đối tượng DisplayConfig trường IsDisplaySignNote = true
                // Bệnh nhân/người nhà ký: in ghi chú trong khung ký theo khóa riêng EMR.EMR_SIGN.PATIENT_SIGN_DESCRIPTION_INFO.OPTION, khóa tắt thì bỏ ghi chú; nhân viên ký: theo khóa chung như cũ
                if (isSignPatient)
                {
                    if (EmrSignCFG.IS_PATIENT_SIGN_DESCRIPTION_INFO)
                    {
                        displayConfig.IsDisplaySignNote = true;
                        // Ghi chú của bệnh nhân/người nhà in nguyên văn, không có nhãn "Lý Do:" (khung ký nhân viên giữ "Lý Do: ...")
                        displayConfig.IsSignNoteWithoutLabel = true;
                    }
                    else
                    {
                        this.signDescription = null;
                    }
                }
                else if (EmrSignCFG.SIGN_DESCRIPTION_INFO_OPTION == EmrSignCFG.SignDescriptionInfoOption.DISPLAY_SIGN_NOTE)
                {
                    displayConfig.IsDisplaySignNote = true;
                }

                if (EMR.ConfigManager.EmrSignCFG.HSM_INTEGRATE_OPTION == EMR.ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_EASYSIGN
                           && EmrSignerCFG.AUTO_UPDATE_SIGN_IMAGE == EmrSignerCFG.AutoUpdateSignImageOption.SIGN_IMAGE_AUTO_UPLOAD
                           && !string.IsNullOrWhiteSpace(this.cardCodeOrSerial) && (displayConfig.TypeDisplay == Constans.DISPLAY_IMAGE_STAMP || displayConfig.TypeDisplay == Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT))
                {
                    Inventec.Sign.EasySignca.Model.GetImageADO resultData = new Inventec.Sign.EasySignca.SignProcessor().GetImage(this.cardCodeOrSerial);
                    if (resultData != null)
                    {
                        if (resultData.Success && IsNotNullOrEmpty(resultData.Base64Image))
                        {
                            displayConfig.BImage = Convert.FromBase64String(resultData.Base64Image);
                        }
                        else
                            Inventec.Common.Logging.LogSystem.Error("Khong lay duoc anh chu ky :" + Inventec.Common.Logging.LogUtil.TraceData("resultData(GetImageADO)", resultData));
                    }
                    else
                        Inventec.Common.Logging.LogSystem.Error("Khong lay duoc anh chu ky :" + Inventec.Common.Logging.LogUtil.TraceData("resultData(GetImageADO)", resultData));
                }

                string message = null;

                if (!String.IsNullOrWhiteSpace(this.entity.OriginalVersion.Base64Data))
                {
                    MemoryStream oriStream = ConvertUtil.Base64ToStream(this.entity.OriginalVersion.Base64Data);
                    oriStream.Position = 0;

                    signStream = Signfile(oriStream, this.entity.FileType, certificate, displayConfig, this.signDescription, timestampConfig, this.isSignElectronic, ref fullFileName, ref message);
                }

                if (!String.IsNullOrWhiteSpace(this.entity.OriginalVersion.Base64DataJson))
                {
                    MemoryStream oriStream = ConvertUtil.Base64ToStream(this.entity.OriginalVersion.Base64DataJson);
                    oriStream.Position = 0;

                    signStreamJson = Signfile(oriStream, FileType.JSON, certificate, displayConfig, this.signDescription, timestampConfig, this.isSignElectronic, ref fullFileNameJson, ref message);
                }

                if (!String.IsNullOrWhiteSpace(this.entity.OriginalVersion.Base64DataXml))
                {
                    MemoryStream oriStream = ConvertUtil.Base64ToStream(this.entity.OriginalVersion.Base64DataXml);
                    oriStream.Position = 0;

                    signStreamXml = Signfile(oriStream, FileType.XML, certificate, displayConfig, this.signDescription, timestampConfig, this.isSignElectronic, ref fullFileNameXml, ref message);
                }

            }
            else
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                throw new Exception("sign == null || tdo == null");
            }

            if (File.Exists(fullFileName))
            {
                File.Delete(fullFileName);
            }

            if (File.Exists(fullFileNameJson))
            {
                File.Delete(fullFileNameJson);
            }

            if (File.Exists(fullFileNameXml))
            {
                File.Delete(fullFileNameXml);
            }
        }

        private MemoryStream Signfile(MemoryStream oriStream, FileType type, X509Certificate2 certificate, DisplayConfig displayConfig, string description,
            TimestampConfig timestampConfig, bool signElectronic, ref string fullFileName, ref string message)
        {
            MemoryStream streamResult = new MemoryStream();
            SignPdfFile signPdf = new SignPdfFile();
            using (var newStream = new MemoryStream())
            {
                oriStream.CopyTo(newStream);
                newStream.Position = 0;

                switch (type)
                {
                    case FileType.XML:
                        XmlConfig xmlConfig = new XmlConfig();
                        xmlConfig.Reason = description;
                        byte[] xmlResult = null;
                        this.FileType = TDO.FileType.XML;
                        if (!signPdf.SignXml(certificate, newStream.ToArray(), ref xmlResult, xmlConfig, GetHSMResponseData, ref message, null))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KySoThatBai, message);
                            throw new Exception("XML Ky so that bai");
                        }

                        streamResult = new MemoryStream(xmlResult);
                        break;
                    case FileType.JSON:
                        this.FileType = TDO.FileType.JSON;
                        string tempFileJson = ProcessFile.GenerateTempFileWithin();
                        fullFileName = tempFileJson.Replace(".pdf", ".json");
                        using (var fileStream = new FileStream(fullFileName, FileMode.OpenOrCreate, FileAccess.Write))
                        {
                            newStream.CopyTo(fileStream);
                        }

                        if (!signPdf.SignJson(certificate, fullFileName, streamResult, description, null, displayConfig, GetHSMResponseData, ref message, null))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KySoThatBai, message);
                            throw new Exception("Ky so that bai");
                        }
                        break;
                    case FileType.PDF:
                    default:
                        this.FileType = TDO.FileType.PDF;
                        if (!signPdf.SignPDF(certificate, newStream, streamResult, description, null, timestampConfig, displayConfig, GetHSMResponseData, ref message, (this.signType == EmrSignCFG.HSMIntegrateOption.HSM_VINHSM ? true : false), signElectronic))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KySoThatBai, message);
                            throw new Exception("Ky so that bai");
                        }
                        break;
                }
            }

            return streamResult;
        }

        private void ProcessVersion(EMR_TREATMENT treatment, MemoryStream signStream, MemoryStream signStreamJson, MemoryStream signStreamXml,
            bool isWait, ref string base64Sign, ref string base64SignJson, ref string base64SignXml)
        {
            List<FileHolder> fileHolders = new List<FileHolder>();

            //sửa lại chỉ lưu 1 văn bản
            if (!isWait)
            {
                if (signStream != null && signStream.Length > 0)
                {
                    signStream.Position = 0;
                    MemoryStream streamSign = new MemoryStream();
                    signStream.CopyTo(streamSign);
                    streamSign.Position = 0;
                    base64Sign = ConvertUtil.StreamToBase64Plus(streamSign);
                    if (String.IsNullOrWhiteSpace(base64Sign)) LogSystem.Warn("base64Sign is empty: " + base64Sign);
                    streamSign.Position = 0;
                    FileHolder signFile = new FileHolder(streamSign, Constant.VERSION_SIGN + "." + (this.recentDocument.DOCUMENT_FILE_TYPE ?? "pdf").ToLower());
                    fileHolders.Add(signFile);
                }

                if (signStreamJson != null && signStreamJson.Length > 0)
                {
                    signStreamJson.Position = 0;
                    MemoryStream streamSign = new MemoryStream();
                    signStreamJson.CopyTo(streamSign);
                    streamSign.Position = 0;
                    base64SignJson = ConvertUtil.StreamToBase64Plus(streamSign);
                    if (String.IsNullOrWhiteSpace(base64SignJson)) LogSystem.Warn("base64SignJson is empty: " + base64SignJson);
                    streamSign.Position = 0;
                    FileHolder signFile = new FileHolder(streamSign, Constant.VERSION_SIGN_JSON + ".json");
                    fileHolders.Add(signFile);
                }

                if (signStreamXml != null && signStreamXml.Length > 0)
                {
                    signStreamXml.Position = 0;
                    MemoryStream streamSign = new MemoryStream();
                    signStreamXml.CopyTo(streamSign);
                    streamSign.Position = 0;
                    base64SignXml = ConvertUtil.StreamToBase64Plus(streamSign);
                    if (String.IsNullOrWhiteSpace(base64SignXml)) LogSystem.Warn("base64SignXml is empty: " + base64SignXml);
                    streamSign.Position = 0;
                    FileHolder signFile = new FileHolder(streamSign, Constant.VERSION_SIGN_XML + ".xml");
                    fileHolders.Add(signFile);
                }
            }
            else
            {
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

                    if (isWait)
                    {
                        if (!IsNotNull(this.recentVersionSign))
                        {
                            this.recentVersionSign = new EMR_VERSION();
                            this.recentVersionSign.DOCUMENT_ID = this.recentDocument.ID;
                        }

                        if (item.OriginalName.Contains(Constant.VERSION_ORIGINAL_JSON))
                        {
                            this.recentVersionSign.JSON_URL = item.Url;
                        }
                        else if (item.OriginalName.Contains(Constant.VERSION_ORIGINAL_XML))
                        {
                            this.recentVersionSign.XML_URL = item.Url;
                        }
                        else
                        {
                            this.recentVersionSign.URL = item.Url;
                        }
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

        private void ProcessOfflineSign(EMR_SIGN emrSignBka, DisplayConfig display, bool isWait)
        {
            if (isWait && IsNotNull(display))
            {
                EMR_OFFLINE_SIGN offline = new EMR_OFFLINE_SIGN();
                offline.CMND_NUMBER = this.cmnd;
                offline.COOR_X_RECTANGLE = (decimal)display.CoorXRectangle;
                offline.COOR_Y_RECTANGLE = (decimal)display.CoorYRectangle;
                offline.DESCRIPTION = this.signDescription;
                offline.FONT_SIZE = display.SizeFont;
                offline.HEIGHT_RECTANGLE = (decimal)display.HeightRectangle;
                offline.IS_DISPLAY_SIGNATURE = display.IsDisplaySignature ? (short?)Constant.IS_TRUE : null;
                offline.LOCATION = display.Location;
                offline.MAX_PAGE_NUMBER = display.TotalPageSign;
                offline.PAGE_NUMBER = display.NumberPageSign;
                offline.PCA_SERIAL = this.cardCodeOrSerial;
                offline.SIGN_ID = emrSignBka.ID;
                offline.SIGN_STT_ID = IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING;
                offline.TDL_DOCUMENT_ID = emrSignBka.DOCUMENT_ID;
                offline.TEXT_POSITION = (long)display.TextPosition;
                offline.TYPE_DISPLAY = display.TypeDisplay;
                offline.WIDTH_RECTANGLE = (decimal)display.WidthRectangle;
                offline.SIGN_IMAGE = display.BImage;
                offline.FORMAT_RECTANGLE_TEXT = display.FormatRectangleText;

                this.emrOfflineSignCreate = new DocumentBusinessObject(param).CreateBehavior<EMR_OFFLINE_SIGN>(offline);
                if (this.emrOfflineSignCreate == null || !this.emrOfflineSignCreate.Run())
                {
                    throw new Exception("Tao EMR_OFFLINE_SIGN that bai");
                }
            }
        }

        private void UpdateDocument(List<EMR_SIGN> signs)
        {
            if (this.recentDocument != null)
            {
                EmrDocumentUtil.UpdateTDL(this.recentDocument, signs);
            }
        }

        private string GetHSMResponseData(string hashData, ref string errMessage)
        {
            try
            {
                if (this.FileType == FileType.XML)
                {
                    return hsmServer.SignXml(hashData);
                }
                else
                {
                    return hsmServer.SignHash(hashData);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                errMessage = ex.Message;
                return null;
            }
        }

        private bool GetFlowByBusiness(EMR_BUSINESS business, ref List<EMR_FLOW> flows, ref List<EMR_SIGNER> emrSigners)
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
                emrSigners = new GetManager.GetSignerBO.GetSignerBusiness().Get<List<EMR_SIGNER>>(new EmrSignerFilterQuery());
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

        void IExecute.Rollback()
        {

        }

        private void RollbackData()
        {
            try
            {
                if (this.emrContentCreate != null) this.emrContentCreate.Rollback();
                if (this.emrOfflineSignCreate != null) this.emrOfflineSignCreate.Rollback();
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
