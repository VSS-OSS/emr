using AutoMapper;
using EMR.BusinessManager.DocumentBO.EmrDocument.CreateAndSign;
using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.BusinessManager.Processor;
using EMR.BusinessManager.SplitPdf;
using EMR.BusinessManager.Sync.Integrate;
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
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrDocumentContent.Ev;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.GetManager.GetDocumentBO.EmrVersion.Ev;
using EMR.GetManager.GetPatientBO;
using EMR.GetManager.GetPatientBO.EmrPatientCertificate.Ev;
using EMR.HSMServer;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Common.SignFile;
using Inventec.Core;
using Inventec.Fss.Utility;
using Inventec.Sign.Bkavca;
using Inventec.Sign.Bkavca.Util;
using Inventec.Sign.ViettelCa.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DocumentBO.EmrSign.SignPdf
{
    class EmrSignHsmPdfBehaviorSDO : BusinessBase, IExecute
    {
        private EmrSignHsmSDO entity;
        private EMR_SIGN recentSign;
        private EMR_VERSION recentVersion;

        private IExecute emrSignUpdate;
        private IExecute emrSignHistoryCreate;
        private IExecute emrVersionCreate;
        private IExecute emrOfflineSignCreate;
        private IHSMServer hsmServer;
        private IExecute emrContentCreate;
        private IExecute emrContentDelete;

        private SendEmailToSignProcessor sendEmailProcessor;
        private FireBaseNotificationProcessor notificationProcessor;
        private SignerAuthProcessor signerAuthProcessor;
        private X509Certificate2 currentCertificate;

        private string cmnd;
        private string HsmUserCode;
        private string cardCodeOrSerial;
        private bool isSignElectronic = false;
        private string userName = "";
        private string password = "";
        private string secretKey = "";
        EmrSignCFG.HSMIntegrateOption signType;
        string FileType = Constant.DOCUMENT_FILE_TYPE_PDF;

        internal EmrSignHsmPdfBehaviorSDO(EmrSignHsmSDO data)
            : base()
        {
            this.Init(data);
        }

        internal EmrSignHsmPdfBehaviorSDO(CommonParam param, EmrSignHsmSDO data)
            : base(param)
        {
            this.Init(data);
        }

        private void Init(EmrSignHsmSDO data)
        {
            this.entity = data;
            this.sendEmailProcessor = new SendEmailToSignProcessor();
            this.notificationProcessor = new FireBaseNotificationProcessor();
            this.signerAuthProcessor = new SignerAuthProcessor(param);
        }

        bool IExecute.Run()
        {
            return this.Run();
        }

        /// <summary>true: người ký là bệnh nhân/người nhà (dòng ký không có signer nhân viên)</summary>
        private bool isPatientSigner = false;
        /// <summary>Ghi chú kèm chữ ký thực dùng: bệnh nhân ký mà khóa EMR.EMR_SIGN.PATIENT_SIGN_DESCRIPTION_INFO.OPTION khác 1 thì null</summary>
        private string signDescription = null;

        bool IExecute.Run(ref object resultData)
        {
            bool result = false;
            try
            {
                if (this.Run())
                {
                    result = true;
                    EmrSignResultSDO rs = new EmrSignResultSDO();
                    rs.EmrSign = this.recentSign;
                    rs.EmrVersion = this.recentVersion;
                    resultData = rs;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                this.RollbackData();
                result = false;
            }
            return result;
        }

        private bool Run()
        {
            bool result = false;
            try
            {
                LogSystem.Info("Begin sign hsm");
                bool valid = true;
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                EMR_DOCUMENT document = null;
                EMR_TREATMENT treatment = null;
                EMR_RELATION relation = null;
                EMR_SIGN raw = null;
                List<EMR_SIGN> listSign = null;
                MemoryStream signStream = null;
                MemoryStream signStreamJson = null;
                MemoryStream signStreamXml = null;
                EMR_SIGNER signer = null;
                EMR_SIGN oldSigned = null;

                Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => this.entity), this.entity));

                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, this.entity.EmrDocumentId, ref document);
                if (document.TREATMENT_ID.HasValue)
                {
                    valid = valid && EmrTreatmentCheckVerifyId.Verify(param, document.TREATMENT_ID.Value, ref treatment);
                    valid = valid && EmrTreatmentCheckVerifyIsUnlock.Verify(param, treatment);
                    valid = valid && EmrTreatmentCheckVerifyHasStoreWithKeyConfig.Verify(param, treatment, document.DOCUMENT_TYPE_ID);
                    valid = valid && EmrTreatmentCheckVerifyApprovalSign.Verify(param, treatment);
                    valid = valid && EmrTreatmentCheckVerifyApprovalStore.Verify(param, treatment);
                }
                valid = valid && EmrSignCheckVerifyId.Verify(param, this.entity.EmrSignId, ref raw);
                valid = valid && EmrSignCheckVerifyLoginname.Verify(param, raw);
                valid = valid && this.ValidData(document, raw, ref oldSigned, ref signStream, ref listSign, ref signStreamJson, ref signStreamXml);
                valid = valid && EmrDocumentCheckVerifyIsUnlock.Verify(param, document);
                valid = valid && EmrSignCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsUnSigned.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsNoReject.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyNumOrderSign.Verify(param, document, raw, listSign);
                valid = valid && EmrSignCheckVerifyPatient.Verify(param, treatment, raw, entity, oldSigned, ref relation);
                valid = valid && EmrDocumentCheckVerifyIsNotFailed.Verify(param, document);
                valid = valid && EMR.CheckBusiness.License.LicenseCheck.Verify(param, !string.IsNullOrWhiteSpace(document.MEDI_ORG_CODE) ? document.MEDI_ORG_CODE : treatment != null ? treatment.MEDI_ORG_CODE : null, Constant.SIGN_LICENSE_CODE);
                if (valid && raw.FLOW_ID.HasValue && (!String.IsNullOrWhiteSpace(raw.UN_SIGNERS) || !String.IsNullOrWhiteSpace(raw.LOGINNAME)))
                {
                    valid = valid && EmrFlowCheckVerifyIsAllowSign.Verify(param, raw, loginname, this.entity.RoomCode, this.entity.RoomTypeCode, ref signer);
                }
                else if (valid && raw.FLOW_ID.HasValue)
                {
                    V_EMR_SIGNER_FLOW signerFlow = null;
                    valid = valid && EmrFlowCheckVerifyIsAllowSign.Verify(param, raw.FLOW_ID.Value, loginname, this.entity.RoomCode, this.entity.RoomTypeCode, ref signerFlow);
                    valid = valid && EmrSignerCheckVerifyId.Verify(param, signerFlow.SIGNER_ID, ref signer);
                }
                else if (valid && !String.IsNullOrWhiteSpace(raw.LOGINNAME))
                {
                    valid = valid && EmrSignerCheckVerifyLoginname.Verify(param, raw.LOGINNAME, ref signer);
                }
                //Ký và ghi chú cho luồng bệnh nhân/người nhà (không có signer nhân viên): chỉ nhận ghi chú khi khóa EMR.EMR_SIGN.PATIENT_SIGN_DESCRIPTION_INFO.OPTION = 1.
                //Nhân viên ký không đổi, vẫn theo khóa chung EMR.EMR_SIGN.SIGN_DESCRIPTION_INFO.OPTION.
                if (valid)
                {
                    this.isPatientSigner = (signer == null);
                    this.signDescription = (this.isPatientSigner && !EmrSignCFG.IS_PATIENT_SIGN_DESCRIPTION_INFO) ? null : this.entity.Description;
                    if (this.isPatientSigner && EmrSignCFG.IS_PATIENT_SIGN_DESCRIPTION_INFO)
                    {
                        valid = valid && EmrSignCheckVerifyDescriptionLength.Verify(param, raw, this.signDescription);
                    }
                }
                if (valid)
                {
                    MemoryStream resultStream = null;
                    MemoryStream resultStreamJson = null;
                    MemoryStream resultStreamXml = null;
                    Mapper.CreateMap<EMR_SIGN, EMR_SIGN>();
                    EMR_SIGN before = Mapper.Map<EMR_SIGN>(raw);

                    DisplayConfig display = null;
                    bool isWait = false;
                    if (!this.entity.IsSignElectronic || this.entity.SignedImageData != null)
                    {
                        this.ProcessHsmSign(raw, document, signStream, signStreamJson, signStreamXml, treatment, signer, relation, oldSigned, ref resultStream, ref resultStreamJson, ref resultStreamXml, ref display, ref isWait);
                        this.ProcessVersion(document, treatment, signStream, signStreamJson, signStreamXml, resultStream, resultStreamJson, resultStreamXml, isWait);
                    }
                    else
                    {
                        this.ProcessVersion(document, treatment, signStream, signStreamJson, signStreamXml, resultStream, resultStreamJson, resultStreamXml, true);
                    }

                    this.ProcessSign(raw, before, document, isWait);
                    this.ProcessOfflineSign(raw, display, isWait);
                    this.UpdateDocument(document);
                    this.ProcessContent(treatment, document, resultStream);
                    if (isWait)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongKetNoiDuocServerKyTuDongThucHienKyOffline);
                    }
                    result = true;
                    this.SendEmail(document);
                    this.SendNotification(document, raw);
                    this.SyncIntegrate(document);
                    this.DeleteVersion(this.recentVersion);

                    //gửi lên cloud
                    new Sync.EmrCloud.DocumentCreate().Run(document);
                }
                LogSystem.Info("End sign hsm");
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
                List<EMR_DOCUMENT_CONTENT> contentCreate = new List<EMR_DOCUMENT_CONTENT>();
                List<EMR_DOCUMENT_CONTENT> contentDelete = new List<EMR_DOCUMENT_CONTENT>();

                EmrDocumentContent.EmrDocumentContentUtil.ProcessContentEdit(treatment, document, resultStream, ref contentCreate, ref contentDelete);

                if (IsNotNullOrEmpty(contentCreate))
                {
                    this.emrContentCreate = new DocumentBusinessObject(param).CreateBehavior<List<EMR_DOCUMENT_CONTENT>>(contentCreate);
                    if (this.emrContentCreate == null || !this.emrContentCreate.Run())
                    {
                        Inventec.Common.Logging.LogSystem.Error("Tao EMR_DOCUMENT_CONTENT that bai");
                    }
                }

                if (IsNotNullOrEmpty(contentDelete))
                {
                    this.emrContentDelete = new DocumentBusinessObject(param).TruncateBehavior<List<EMR_DOCUMENT_CONTENT>>(contentDelete, null);
                    if (this.emrContentDelete == null || !this.emrContentDelete.Run())
                    {
                        Inventec.Common.Logging.LogSystem.Error("Xoa EMR_DOCUMENT_CONTENT that bai");
                    }
                }
            }
        }

        private bool ValidData(EMR_DOCUMENT document, EMR_SIGN raw, ref EMR_SIGN oldSigned, ref MemoryStream oldVerStream, ref List<EMR_SIGN> listSign, ref MemoryStream oldVerStreamJson, ref MemoryStream oldVerStreamXml)
        {
            bool valid = true;
            try
            {
                if (raw.DOCUMENT_ID != this.entity.EmrDocumentId)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__DuLieuDauVaoKhongHopLe);
                    throw new Exception("raw.DOCUMENT_ID != this.entity.DocumentId");
                }
                EmrSignFilterQuery filter = new EmrSignFilterQuery();
                filter.DOCUMENT_ID = this.entity.EmrDocumentId;
                listSign = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(filter);
                if (listSign == null || listSign.Count <= 0)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new Exception("Van ban chua duoc thiet lap thu tu ky");
                }
                if (listSign.Exists(e => e.VERSION_ID.HasValue) && document.IS_SIGN_PARALLEL != Constant.IS_TRUE)
                {
                    oldSigned = listSign.Where(o => o.VERSION_ID.HasValue).OrderByDescending(o => o.NUM_ORDER).FirstOrDefault();
                    // Lấy version mới nhất CHƯA bị xóa (IS_DELETE != 1) của văn bản, thay vì tin tưởng oldSigned.VERSION_ID.
                    // Khi luồng ký có từ 3 người trở lên, version mà người ký trước trỏ tới có thể đã bị
                    // DeleteOldVersionProcessor xóa file trên FSS -> tải file thất bại (FileDownloadException: Not Found).
                    EmrVersionFilterQuery verFilterSeq = new EmrVersionFilterQuery();
                    verFilterSeq.DOCUMENT_ID = this.entity.EmrDocumentId;
                    List<EMR_VERSION> listVersionSeq = new GetDocumentBusiness().Get<List<EMR_VERSION>>(verFilterSeq);
                    EMR_VERSION version = listVersionSeq != null ? listVersionSeq.Where(o => o.IS_DELETE != Constant.IS_TRUE).OrderByDescending(o => o.ID).FirstOrDefault() : null;
                    if (version == null || String.IsNullOrWhiteSpace(version.URL))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                        throw new Exception("EMR_VERSION khong co URL");
                    }
                    MemoryStream stream = Inventec.Fss.Client.FileDownload.GetFile(version.URL);
                    if (stream == null || stream.Length <= 0)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                        throw new Exception("EMR_VERSION.URL invalid");
                    }
                    stream.Position = 0;
                    oldVerStream = stream;

                    if (!String.IsNullOrWhiteSpace(version.JSON_URL))
                    {
                        MemoryStream streamJson = Inventec.Fss.Client.FileDownload.GetFile(version.JSON_URL);
                        if (streamJson == null || streamJson.Length <= 0)
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                            throw new Exception("EMR_VERSION.JSON_URL invalid");
                        }
                        streamJson.Position = 0;
                        oldVerStreamJson = streamJson;
                    }

                    if (!String.IsNullOrWhiteSpace(version.XML_URL))
                    {
                        MemoryStream streamXml = Inventec.Fss.Client.FileDownload.GetFile(version.XML_URL);
                        if (streamXml == null || streamXml.Length <= 0)
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                            throw new Exception("EMR_VERSION.JSON_URL invalid");
                        }
                        streamXml.Position = 0;
                        oldVerStreamXml = streamXml;
                    }
                }
                else
                {
                    EmrVersionFilterQuery verFilter = new EmrVersionFilterQuery();
                    verFilter.DOCUMENT_ID = this.entity.EmrDocumentId;
                    List<EMR_VERSION> listVersion = new GetDocumentBusiness().Get<List<EMR_VERSION>>(verFilter);
                    // Bỏ qua các version đã bị xóa (IS_DELETE = 1) vì file trên FSS đã bị xóa vật lý,
                    // chỉ lấy version mới nhất còn sống để tránh FileDownloadException: Not Found.
                    EMR_VERSION version = listVersion != null ? listVersion.Where(o => o.IS_DELETE != Constant.IS_TRUE).OrderByDescending(o => o.ID).FirstOrDefault() : null;
                    if (version == null || String.IsNullOrWhiteSpace(version.URL))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                        throw new Exception("EMR_VERSION is null or EMR_VERSION khong co URL");
                    }
                    MemoryStream stream = Inventec.Fss.Client.FileDownload.GetFile(version.URL);
                    if (stream == null || stream.Length <= 0)
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                        throw new Exception("EMR_VERSION.URL invalid");
                    }
                    stream.Position = 0;
                    oldVerStream = stream;

                    if (!String.IsNullOrWhiteSpace(version.JSON_URL))
                    {
                        MemoryStream streamJson = Inventec.Fss.Client.FileDownload.GetFile(version.JSON_URL);
                        if (streamJson == null || streamJson.Length <= 0)
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                            throw new Exception("EMR_VERSION.JSON_URL invalid");
                        }
                        streamJson.Position = 0;
                        oldVerStreamJson = streamJson;
                    }

                    if (!String.IsNullOrWhiteSpace(version.XML_URL))
                    {
                        MemoryStream streamXml = Inventec.Fss.Client.FileDownload.GetFile(version.XML_URL);
                        if (streamXml == null || streamXml.Length <= 0)
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                            throw new Exception("EMR_VERSION.JSON_URL invalid");
                        }
                        streamXml.Position = 0;
                        oldVerStreamXml = streamXml;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        private void ProcessHsmSign(EMR_SIGN raw, EMR_DOCUMENT document, MemoryStream signStream, MemoryStream signStreamJson, MemoryStream signStreamXml, EMR_TREATMENT treatment, EMR_SIGNER signerHsm, EMR_RELATION relation, EMR_SIGN previousSign, ref MemoryStream resultStream, ref MemoryStream resultStreamJson, ref MemoryStream resultStreamXml, ref  DisplayConfig display, ref bool isWait)
        {
            string fullFileName = "";
            string fullFileNameJson = "";
            string fullFileNameXml = "";

            this.signType = EmrSignCFG.HSM_INTEGRATE_OPTION;

            #region displayConfig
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
                var title = IsNotNullOrEmpty(raw.TITLE) ? raw.TITLE : (signerHsm != null ? signerHsm.TITLE : null);
                if (CommonCFG.PLACE_SIGN_OPTION == 2)
                {
                    displayConfig.Location = this.entity.WorkingDepartmentName + "|" + title;
                }
                else if (CommonCFG.PLACE_SIGN_OPTION == 3)
                {
                    displayConfig.Location = (this.entity.WorkingDepartmentName ?? raw.DEPARTMENT_NAME) + "|" + title;
                }
                else
                {
                    displayConfig.Location = raw.DEPARTMENT_NAME + "|" + title;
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
                if (signerHsm != null && (!String.IsNullOrWhiteSpace(signerHsm.PASSWORD) || !String.IsNullOrWhiteSpace(signerHsm.SECRET_KEY)))
                {
                    raw.PASSWORD = signerHsm.PASSWORD;
                    raw.SECRET_KEY = signerHsm.SECRET_KEY;
                }

                raw.LOGINNAME = signerHsm.LOGINNAME;
                raw.DEPARTMENT_CODE = signerHsm.DEPARTMENT_CODE;
                raw.DEPARTMENT_NAME = signerHsm.DEPARTMENT_NAME;
                raw.PCA_SERIAL = signerHsm.PCA_SERIAL;
                raw.TITLE = signerHsm.TITLE;
                raw.USERNAME = signerHsm.USERNAME;
                raw.PASSWORD = signerHsm.PASSWORD;
                raw.SECRET_KEY = signerHsm.SECRET_KEY;

                if (signerHsm != null && !String.IsNullOrWhiteSpace(signerHsm.PCA_SERIAL) &&
                    (!String.IsNullOrWhiteSpace(signerHsm.CMND_NUMBER) || !String.IsNullOrWhiteSpace(signerHsm.HSM_USER_CODE) || !String.IsNullOrWhiteSpace(signerHsm.PASSWORD) || !String.IsNullOrWhiteSpace(signerHsm.SECRET_KEY)))
                {
                    this.cmnd = signerHsm.CMND_NUMBER;
                    this.HsmUserCode = signerHsm.HSM_USER_CODE;
                    this.cardCodeOrSerial = signerHsm.PCA_SERIAL;
                    this.secretKey = signerHsm.SECRET_KEY;
                    this.password = signerHsm.PASSWORD;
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
                        this.secretKey = signerHsm.SECRET_KEY;
                        this.password = signerHsm.PASSWORD;
                        if (cmcCertAlias.Length <= 50)
                        {
                            raw.PCA_SERIAL = cmcCertAlias;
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
                //kí bệnh nhân có thể ký hsm bkav và vietsens
                //bệnh nhân ký không có thông tin HSM
                isSignPatient = true;
                displayConfig.TypeDisplay = Constans.DISPLAY_RECTANGLE_TEXT;
                this.cmnd = this.entity.CmndNumber;
                this.cardCodeOrSerial = this.entity.LinkCode;
                this.HsmUserCode = this.entity.CmndNumber;
                raw.CARD_CODE = this.entity.CardCode;
                raw.SERVICE_CODE = this.entity.ServiceCode;
                raw.LINK_CODE = this.entity.LinkCode;
                if (signType != EmrSignCFG.HSMIntegrateOption.HSM_BKAV && signType != EmrSignCFG.HSMIntegrateOption.HSM_VIETSENS && signType != EmrSignCFG.HSMIntegrateOption.HSM_CMC && signType != EmrSignCFG.HSMIntegrateOption.HSM_VIETELCA && signType != EmrSignCFG.HSMIntegrateOption.HSM_INTRUSTCA && signType != EmrSignCFG.HSMIntegrateOption.HSM_VINHSM)
                {
                    signType = EmrSignCFG.HSMIntegrateOption.HSM_BKAV;
                }

                if (signType == EmrSignCFG.HSMIntegrateOption.HSM_BKAV)
                {
                    this.cardCodeOrSerial = this.entity.LinkCode;
                }
                else if (signType == EmrSignCFG.HSMIntegrateOption.HSM_VIETSENS)
                {
                    this.cardCodeOrSerial = this.entity.CardCode;
                }
                if (relation != null)
                {
                    //Inventec.Common.Logging.LogSystem.Info(this.entity.RelationId.ToString() + "__" + relation.RELATION_NAME);
                    raw.RELATION_NAME = relation.RELATION_NAME;
                    raw.RELATION_PEOPLE_NAME = this.entity.RelationPeopleName;

                    if (!String.IsNullOrWhiteSpace(this.entity.CmndNumber))
                    {
                        EmrPatientCertificateFilterQuery pFilter = new EmrPatientCertificateFilterQuery();
                        pFilter.CCCD_NUMBER__EXACT = this.entity.CmndNumber;
                        List<EMR_PATIENT_CERTIFICATE> cers = new GetPatientBusiness().Get<List<EMR_PATIENT_CERTIFICATE>>(pFilter);
                        if (IsNotNullOrEmpty(cers))
                        {
                            cer = cers.FirstOrDefault(o => !o.EXPIRED_DATE.HasValue || o.EXPIRED_DATE.Value > Inventec.Common.DateTime.Get.Now());
                            if (cer != null && !string.IsNullOrWhiteSpace(cer.SERIAL_NUMBER))
                            {
                                this.cmnd = cer.CCCD_NUMBER;
                                this.cardCodeOrSerial = cer.SERIAL_NUMBER;
                                this.HsmUserCode = "";
                                this.secretKey = "";
                                this.password = "";
                                this.userName = "";
                                this.isSignElectronic = false;
                                raw.PCA_SERIAL = cer.SERIAL_NUMBER;
                                displayConfig.BImage = cer.SIGN_IMAGE;

                                // Ưu tiên lấy ảnh client gửi lên, nếu không có thì lấy trong DB
                                if (this.entity.SignedImageData != null && this.entity.SignedImageData.Length > 0)
                                {
                                    displayConfig.BImage = this.entity.SignedImageData;
                                    // Convert sang Base64 để log
                                    string base64String = Convert.ToBase64String(this.entity.SignedImageData);

                                    // Ghi log
                                    LogSystem.Info("SignedImageData111 Base64: " + base64String);
                                }
                                else
                                {
                                    displayConfig.BImage = cer.SIGN_IMAGE;
                                }
                                displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
                                signType = EmrSignCFG.HSMIntegrateOption.HSM_CMC;
                            }
                        }
                    }
                }
                //nếu người nhà ký không kiểm tra chứng thư
                else if (!String.IsNullOrWhiteSpace(this.entity.CmndNumber))
                {
                    //Kiểm tra chứng thư của bệnh nhân
                    EmrPatientCertificateFilterQuery pFilter = new EmrPatientCertificateFilterQuery();
                    pFilter.CCCD_NUMBER__EXACT = this.entity.CmndNumber;
                    List<EMR_PATIENT_CERTIFICATE> cers = new GetPatientBusiness().Get<List<EMR_PATIENT_CERTIFICATE>>(pFilter);
                    if (IsNotNullOrEmpty(cers))
                    {
                        cer = cers.FirstOrDefault(o => !o.EXPIRED_DATE.HasValue || o.EXPIRED_DATE.Value > Inventec.Common.DateTime.Get.Now());
                        if (cer != null && !string.IsNullOrWhiteSpace(cer.SERIAL_NUMBER))
                        {
                            this.cmnd = cer.CCCD_NUMBER;
                            this.cardCodeOrSerial = cer.SERIAL_NUMBER;
                            this.HsmUserCode = "";
                            this.secretKey = "";
                            this.password = "";
                            this.userName = "";
                            this.isSignElectronic = false;
                            raw.PCA_SERIAL = cer.SERIAL_NUMBER;
                            displayConfig.BImage = cer.SIGN_IMAGE;

                            // Ưu tiên lấy ảnh client gửi lên, nếu không có thì lấy trong DB
                            if (this.entity.SignedImageData != null && this.entity.SignedImageData.Length > 0)
                            {
                                displayConfig.BImage = this.entity.SignedImageData;
                            }
                            else
                            {
                                displayConfig.BImage = cer.SIGN_IMAGE;
                            }
                            displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
                            signType = EmrSignCFG.HSMIntegrateOption.HSM_CMC;
                        }
                    }
                }
                raw.USERNAME = "";
                raw.PASSWORD = "";
            }

            if (this.entity.SignedImageData != null && cer == null)
            {
                displayConfig.BImage = this.entity.SignedImageData;
                displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
                this.isSignElectronic = true;
            }

            if (!string.IsNullOrWhiteSpace(raw.PATIENT_CODE))
            {
                V_EMR_DOCUMENT emrdocument = new GetManager.GetDocumentBO.GetDocumentBusiness().GetView<V_EMR_DOCUMENT>(raw.DOCUMENT_ID);
                if (emrdocument != null)
                {
                    if (emrdocument.PATIENT_SIGNATURE_DISPLAY_TYPE == null)
                    {
                        displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
                    }
                    else
                    {
                        if (emrdocument.PATIENT_SIGNATURE_DISPLAY_TYPE == (long)PatientSignatureDisplayTypeOption.noDisplaySignature)
                        {
                            displayConfig.IsDisplaySignature = true;
                        }
                        else if (emrdocument.PATIENT_SIGNATURE_DISPLAY_TYPE == (long)PatientSignatureDisplayTypeOption.displayRectangleText)
                        {
                            displayConfig.TypeDisplay = Constans.DISPLAY_RECTANGLE_TEXT;
                        }
                        else if (emrdocument.PATIENT_SIGNATURE_DISPLAY_TYPE == (long)PatientSignatureDisplayTypeOption.displayImageStamp)
                        {
                            displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP;
                        }
                    }
                }
            }
            #endregion

            #region certificate
            X509Certificate2 certificate = null;
            TimestampConfig timestampConfig = null;
            if (!this.isSignElectronic)
            {
                SignHashData signHashData = new SignHashData();
                if (document != null && this.signType == EmrSignCFG.HSMIntegrateOption.HSM_VIETELCA)
                {
                    signHashData.documents = new List<Document>() { new Document(document.ID, document.DOCUMENT_NAME) };
                }
                HSMData dataProcess = new HSMData { Key = cardCodeOrSerial, Cmnd = cmnd, Id = HsmUserCode, Password = password, UserName = userName, SecretKey = secretKey, HsmUserCode = HsmUserCode, signHashData = signHashData, IsPatientSign = isSignPatient };

                dataProcess.UpdateAuthen = signerAuthProcessor.UpdateAuthen;
                dataProcess.GetAuthenJson = signerAuthProcessor.GetAuthenJson;
                hsmServer = HSMServer.HSMFactory.GetProcessor(param, dataProcess, signType);
                if (hsmServer == null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__KetNoiServerKyHSMThatBaiVuiLongLienHQuanTri);
                    throw new Exception("IsReadySign is false");
                }

                object[] data = new object[] { raw.FLOW_ID, raw.LOGINNAME };
                if (hsmServer.CheckSignOffline(data))
                {
                    display = displayConfig;
                    isWait = true;
                    return;
                }

                if (raw.SIGN_STT_ID.HasValue && raw.SIGN_STT_ID.Value == IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING)
                {
                    display = displayConfig;
                    isWait = true;
                    return;
                }

                if (previousSign != null && previousSign.SIGN_STT_ID.HasValue && previousSign.SIGN_STT_ID.Value == IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING)
                {
                    display = displayConfig;
                    isWait = true;
                    return;
                }

                timestampConfig = new TimestampConfig();
                timestampConfig.UseTimestamp = false;
                string certBase64 = null;
                try
                {
                    certBase64 = hsmServer.GetCertificate();
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(ex);
                    certBase64 = null;
                }

                if (String.IsNullOrWhiteSpace(certBase64) && !isSignPatient)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongLayDuocChuKySo);
                    throw new Exception("Khong lay duoc chu ky so. Cmnd, LinkCodeOrSerial: " + cmnd + ", " + cardCodeOrSerial + ", " + HsmUserCode + ", " + password + ", " + secretKey);
                }

                try
                {
                    certificate = new X509Certificate2(Convert.FromBase64String(certBase64));
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(ex);
                    LogSystem.Error("certBase64: " + certBase64 + ". Cmnd, LinkCodeOrSerial: " + cmnd + ", " + cardCodeOrSerial + ", " + HsmUserCode + ", " + password + ", " + secretKey);
                }

                if (certificate == null && !isSignPatient)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__ChuKySoKhongChinhXac);
                    throw new Exception("Chu Ky So Khong Chinh Xac. Cmnd, LinkCodeOrSerial: " + cmnd + ", " + cardCodeOrSerial + ", " + HsmUserCode + ", " + password + ", " + secretKey);
                }
            }

            //Câu hình hệ thống bằng 1 thì luôn xử lý ký điện tử với BN ký, không quan tâm thẻ kcb của BN được cấp chứng thư số hay không
            //Thẻ kcb của bệnh nhân chưa được cấp phát chứng thư số thì tự động chuyển sang ký điện tử
            //Nếu thẻ kcb của bệnh nhân đã cấp phát chứng thư số thì ký số như cũ
            if (isSignPatient && treatment != null)
            {
                Inventec.Common.Logging.LogSystem.Info(relation + "__" + this.entity.SignedImageData);

                if (relation != null || this.entity.SignedImageData != null)
                {
                    //Inventec.Common.Logging.LogSystem.Info(raw.RELATION_PEOPLE_NAME + "__" + raw.LAST_NAME);
                    if (certificate == null || EmrSignCFG.PATIENT_SIGN_OPTION == 1)
                    {
                        this.isSignElectronic = true;
                        //bệnh nhân ký
                        if (!String.IsNullOrWhiteSpace(raw.RELATION_PEOPLE_NAME))
                        {
                            displayConfig.Contact = string.Format("{0} - {1}", raw.RELATION_PEOPLE_NAME, raw.RELATION_NAME);
                        }
                        else
                        {
                            displayConfig.Contact = string.Format("{0} {1}", raw.LAST_NAME, raw.FIRST_NAME).Trim();
                        }
                    }
                }
                else
                {
                    if (certificate == null || EmrSignCFG.PATIENT_SIGN_OPTION == 1)
                    {
                        this.isSignElectronic = true;
                        if (!String.IsNullOrWhiteSpace(raw.RELATION_PEOPLE_NAME))
                        {
                            displayConfig.Contact = string.Format("{0} - {1}", raw.RELATION_PEOPLE_NAME, raw.RELATION_NAME);
                        }
                        else
                        {
                            displayConfig.Contact = raw.VIR_PATIENT_NAME;
                        }
                    }
                }
            }
            //CMC: người nhà ký SỐ (có chứng thư, không chuyển sang ký điện tử) vẫn hiển thị "Tên người nhà - Quan hệ" như khi ký điện tử;
            //không gán thì thư viện ký lấy tên chủ chứng thư (CN) nên thiếu quan hệ.
            if (EmrSignCFG.IS_CMC_PLATFORM && isSignPatient && !this.isSignElectronic && certificate != null)
            {
                string relationPeopleName = !String.IsNullOrWhiteSpace(raw.RELATION_PEOPLE_NAME) ? raw.RELATION_PEOPLE_NAME : this.entity.RelationPeopleName;
                string relationName = !String.IsNullOrWhiteSpace(raw.RELATION_NAME) ? raw.RELATION_NAME : this.entity.RelationName;
                if (!String.IsNullOrWhiteSpace(relationPeopleName))
                {
                    //Ký số HSM (ký hash) cần Inventec.Common.SignFile có GetSignerDisplayName (dùng Contact thay cho CN chứng thư)
                    displayConfig.Contact = String.IsNullOrWhiteSpace(relationName) ? relationPeopleName : string.Format("{0} - {1}", relationPeopleName, relationName);
                }
            }
            // Khi gọi vào thư viện ký số(Inventec.Common.SignFile) cần truyền vào trong đối tượng DisplayConfig trường IsDisplaySignNote = true
            // Bệnh nhân/người nhà ký: in ghi chú trong khung ký theo khóa riêng EMR.EMR_SIGN.PATIENT_SIGN_DESCRIPTION_INFO.OPTION; nhân viên ký: theo khóa chung như cũ
            if (isSignPatient)
            {
                if (EmrSignCFG.IS_PATIENT_SIGN_DESCRIPTION_INFO)
                {
                    displayConfig.IsDisplaySignNote = true;
                    // Ghi chú của bệnh nhân/người nhà in nguyên văn, không có nhãn "Lý Do:" (khung ký nhân viên giữ "Lý Do: ...")
                    displayConfig.IsSignNoteWithoutLabel = true;
                }
            }
            else if (EmrSignCFG.SIGN_DESCRIPTION_INFO_OPTION == EmrSignCFG.SignDescriptionInfoOption.DISPLAY_SIGN_NOTE)
            {
                displayConfig.IsDisplaySignNote = true;
            }
            if (EMR.ConfigManager.EmrSignCFG.HSM_INTEGRATE_OPTION == EMR.ConfigManager.EmrSignCFG.HSMIntegrateOption.HSM_EASYSIGN
                   && EmrSignerCFG.AUTO_UPDATE_SIGN_IMAGE == EmrSignerCFG.AutoUpdateSignImageOption.SIGN_IMAGE_AUTO_UPLOAD
                   && !string.IsNullOrWhiteSpace(signerHsm.PCA_SERIAL) && (displayConfig.TypeDisplay == Constans.DISPLAY_IMAGE_STAMP || displayConfig.TypeDisplay == Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT))
            {
                Inventec.Sign.EasySignca.Model.GetImageADO resultData = new Inventec.Sign.EasySignca.SignProcessor().GetImage(signerHsm.PCA_SERIAL);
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
            #endregion

            string message = null;

            if (signStream != null && signStream.Length > 0)
            {
                this.FileType = document.DOCUMENT_FILE_TYPE;
                resultStream = Signfile(signStream, document.DOCUMENT_FILE_TYPE, certificate, displayConfig, this.signDescription, timestampConfig, this.isSignElectronic, ref fullFileName, ref message);
            }

            if (signStreamJson != null && signStreamJson.Length > 0)
            {
                this.FileType = Constant.DOCUMENT_FILE_TYPE_JSON;
                resultStreamJson = Signfile(signStreamJson, Constant.DOCUMENT_FILE_TYPE_JSON, certificate, displayConfig, this.signDescription, timestampConfig, this.isSignElectronic, ref fullFileNameJson, ref message);
            }

            if (signStreamXml != null && signStreamXml.Length > 0)
            {
                this.FileType = Constant.DOCUMENT_FILE_TYPE_XML;
                resultStreamXml = Signfile(signStreamXml, Constant.DOCUMENT_FILE_TYPE_XML, certificate, displayConfig, this.signDescription, timestampConfig, this.isSignElectronic, ref fullFileNameXml, ref message);
            }

            if (!String.IsNullOrWhiteSpace(message))
            {
                Inventec.Common.Logging.LogSystem.Info("signhsm message: " + message);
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

        private MemoryStream Signfile(MemoryStream oriStream, string fileType, X509Certificate2 certificate, DisplayConfig displayConfig, string description,
            TimestampConfig timestampConfig, bool signElectronic, ref string fullFileName, ref string message)
        {
            MemoryStream streamResult = new MemoryStream();
            SignPdfFile signPdf = new SignPdfFile();
            using (var newStream = new MemoryStream())
            {
                oriStream.Position = 0;
                oriStream.CopyTo(newStream);
                newStream.Position = 0;

                switch (fileType)
                {
                    case Constant.DOCUMENT_FILE_TYPE_XML:
                        XmlConfig xmlConfig = new XmlConfig();
                        xmlConfig.Reason = description;
                        byte[] xmlResult = null;

                        if (!signPdf.SignXml(certificate, newStream.ToArray(), ref xmlResult, xmlConfig, GetHSMResponseData, ref message, null))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KySoThatBai, message);
                            throw new Exception("XML Ky so that bai");
                        }

                        streamResult = new MemoryStream(xmlResult);
                        break;
                    case Constant.DOCUMENT_FILE_TYPE_JSON:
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
                    case Constant.DOCUMENT_FILE_TYPE_PDF:
                    default:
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

        private string GetHSMResponseData(string hashData, ref string errMessage)
        {
            try
            {
                if (this.FileType == Constant.DOCUMENT_FILE_TYPE_XML)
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

        private void ProcessVersion(EMR_DOCUMENT document, EMR_TREATMENT treatment, MemoryStream oldStream, MemoryStream oldStreamJson, MemoryStream oldStreamXml, MemoryStream resultStream, MemoryStream resultStreamJson, MemoryStream resultStreamXml, bool isWait)
        {
            List<FileHolder> fileHolders = new List<FileHolder>();

            if (isWait)
            {
                if (oldStream != null && oldStream.Length > 0)
                {
                    oldStream.Position = 0;
                    FileHolder oriFile = new FileHolder(oldStream, Constant.VERSION_SIGN + "." + (document.DOCUMENT_FILE_TYPE ?? "pdf").ToLower());
                    fileHolders.Add(oriFile);
                }

                if (oldStreamJson != null && oldStreamJson.Length > 0)
                {
                    oldStreamJson.Position = 0;
                    FileHolder oriFile = new FileHolder(oldStreamJson, Constant.VERSION_SIGN_JSON + ".json");
                    fileHolders.Add(oriFile);
                }

                if (oldStreamXml != null && oldStreamXml.Length > 0)
                {
                    oldStreamXml.Position = 0;
                    FileHolder oriFile = new FileHolder(oldStreamXml, Constant.VERSION_SIGN_XML + ".xml");
                    fileHolders.Add(oriFile);
                }
            }
            else
            {
                if (resultStream != null && resultStream.Length > 0)
                {
                    resultStream.Position = 0;
                    MemoryStream file = new MemoryStream();
                    resultStream.CopyTo(file);
                    file.Position = 0;
                    FileHolder oriFile = new FileHolder(file, Constant.VERSION_SIGN + "." + (document.DOCUMENT_FILE_TYPE ?? "pdf").ToLower());
                    fileHolders.Add(oriFile);
                }

                if (resultStreamJson != null && resultStreamJson.Length > 0)
                {
                    resultStreamJson.Position = 0;
                    MemoryStream file = new MemoryStream();
                    resultStreamJson.CopyTo(file);
                    file.Position = 0;
                    FileHolder oriFile = new FileHolder(file, Constant.VERSION_SIGN_JSON + ".json");
                    fileHolders.Add(oriFile);
                }

                if (resultStreamXml != null && resultStreamXml.Length > 0)
                {
                    resultStreamXml.Position = 0;
                    MemoryStream file = new MemoryStream();
                    resultStreamXml.CopyTo(file);
                    file.Position = 0;
                    FileHolder oriFile = new FileHolder(file, Constant.VERSION_SIGN_XML + ".xml");
                    fileHolders.Add(oriFile);
                }
            }

            List<FileUploadInfo> upInfos = null;
            try
            {
                //Đối với văn bản của hồ sơ đang lưu tập trung vào đường dẫn lưu trong hồ sơ STORAGE_FOLDER_NAME. Đường dẫn được tạo ra theo cấu hình hệ thống bệnh án điện tử EMR.DOCUMENT.SAVE_FOLDER_FORMAT.
                //Do không có thông tin hồ sơ nên cần sửa lại để lấy giá trị theo cấu hình hệ thống bệnh án điện tử EMR.DOCUMENT.SAVE_FOLDER_FORMAT
                //<#TREATMENT_CODE;>: Mã định danh
                //<#IN_DATE;>: Ngày tháng năm tạo văn bản theo định dạng yyyyMMdd
                //<#IN_MONTH;>: Ngày tháng tạo văn bản theo định dạng yyyyMM
                string fileStoreLocation = Generator.DocumentSaveFolderGenerator.GetFolderName(treatment, document);
                if (String.IsNullOrEmpty(fileStoreLocation)) fileStoreLocation = document.TREATMENT_CODE;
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

            EMR_VERSION version = new EMR_VERSION();
            version.DOCUMENT_ID = document.ID;

            foreach (FileUploadInfo item in upInfos)
            {
                if (item.OriginalName.Contains(Constant.VERSION_SIGN_JSON))
                {
                    version.JSON_URL = item.Url;
                }
                else if (item.OriginalName.Contains(Constant.VERSION_SIGN_XML))
                {
                    version.XML_URL = item.Url;
                }
                else if (item.OriginalName.Contains(Constant.VERSION_SIGN))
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

        private void ProcessSign(EMR_SIGN raw, EMR_SIGN before, EMR_DOCUMENT document, bool isWait)
        {
            //Patient multi sign: keep the previous electronic signature as a history row (no-op for staff rows)
            this.emrSignHistoryCreate = EMR.BusinessManager.DocumentBO.EmrSign.PatientSign.PatientSignUtil.CreateHistorySign(param, before);

            raw.VERSION_ID = this.recentVersion.ID;
            raw.SIGN_TIME = Convert.ToInt64(DateTime.Now.ToString("yyyyMMddHHmmss"));
            if (this.entity.IsSigning.HasValue)
            {
                if (this.entity.IsSigning.Value)
                {
                    raw.IS_SIGNING = Constant.IS_TRUE;
                }
                else
                {
                    raw.IS_SIGNING = null;
                }
            }
            else if (document.IS_MULTI_SIGN.HasValue
                && document.IS_MULTI_SIGN.Value == UTILITY.Constant.IS_TRUE
                && !this.entity.IsFinishSign)
            {
                raw.IS_SIGNING = UTILITY.Constant.IS_TRUE;
            }
            else
            {
                raw.IS_SIGNING = null;
            }

            if (isWait)
            {
                raw.SIGN_STT_ID = IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING;
            }

            if (this.entity.IsSignElectronic)
            {
                raw.IS_SIGN_ELECTRONIC = Constant.IS_TRUE;
                raw.COOR_X_RECTANGLE = (decimal)this.entity.PointSign.CoorXRectangle;
                raw.COOR_Y_RECTANGLE = (decimal)this.entity.PointSign.CoorYRectangle;
                raw.MAX_PAGE_NUMBER = this.entity.PointSign.MaxPageNumber;
                raw.PAGE_NUMBER = this.entity.PointSign.PageNumber;
            }
            else
            {
                raw.IS_SIGN_ELECTRONIC = this.isSignElectronic ? (short?)Constant.IS_TRUE : null;
            }

            if (this.entity.SignedImageData != null)
            {
                raw.IS_SIGN_BOARD = Constant.IS_TRUE;
            }

            if (String.IsNullOrWhiteSpace(raw.RELATION_NAME) && !String.IsNullOrWhiteSpace(this.entity.RelationName))
            {
                raw.RELATION_NAME = this.entity.RelationName;
            }

            if (String.IsNullOrWhiteSpace(raw.RELATION_PEOPLE_NAME) && !String.IsNullOrWhiteSpace(this.entity.RelationPeopleName))
            {
                raw.RELATION_PEOPLE_NAME = this.entity.RelationPeopleName;
            }

            //Bệnh nhân/người nhà ký: chỉ lưu ghi chú khi khóa EMR.EMR_SIGN.PATIENT_SIGN_DESCRIPTION_INFO.OPTION = 1 và có ghi chú; nhân viên ký giữ như cũ
            if (!this.isPatientSigner || !String.IsNullOrWhiteSpace(this.signDescription))
            {
                raw.DESCRIPTION = !String.IsNullOrWhiteSpace(raw.DESCRIPTION) ? string.Format("{0}<br>{1}", raw.DESCRIPTION, this.signDescription) : this.signDescription;
            }
            raw.UN_SIGNERS = null;
            this.emrSignUpdate = new DocumentBusinessObject(param).UpdateBehavior<EMR_SIGN>(raw, before);
            if (this.emrSignUpdate == null || !this.emrSignUpdate.Run())
            {
                throw new Exception("Update EMR_SIGN that bai");
            }
            this.recentSign = raw;
        }

        private void ProcessOfflineSign(EMR_SIGN raw, DisplayConfig display, bool isWait)
        {
            if (isWait && display != null)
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
                offline.SIGN_ID = raw.ID;
                offline.SIGN_STT_ID = IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING;
                offline.TDL_DOCUMENT_ID = raw.DOCUMENT_ID;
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

        private void UpdateDocument(EMR_DOCUMENT document)
        {
            if (document != null)
            {
                EmrDocumentUtil.UpdateTDL(document, null);
            }
        }

        private void SendEmail(EMR_DOCUMENT document)
        {
            try
            {
                this.sendEmailProcessor.Run(document.ID);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SendNotification(EMR_DOCUMENT document, EMR_SIGN raw)
        {
            try
            {
                if (raw.IS_SIGNING != Constant.IS_TRUE)
                {
                    NotifyData d = new NotifyData();
                    d.documentId = document.ID;
                    d.SignedLoginname = raw.LOGINNAME;
                    if (document.IS_SIGN_PARALLEL == Constant.IS_TRUE)
                    {
                        d.sendType = SendType.KY_DUYET;
                    }
                    else
                    {
                        d.sendType = SendType.TRINH_KY_VA_KY_DUYET;
                    }
                    this.notificationProcessor.Run(d);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SyncIntegrate(EMR_DOCUMENT document)
        {
            try
            {
                new SyncIntegrateProcessor().InitThreadSync(document.ID);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void DeleteVersion(EMR_VERSION version)
        {
            try
            {
                List<EMR_VERSION> lst = new List<EMR_VERSION>() { version };
                new DeleteOldVersionProcessor().Run(lst);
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
                if (this.emrOfflineSignCreate != null) this.emrOfflineSignCreate.Rollback();
                if (this.emrSignUpdate != null) this.emrSignUpdate.Rollback();
                if (this.emrSignHistoryCreate != null) this.emrSignHistoryCreate.Rollback();
                if (this.emrVersionCreate != null) this.emrVersionCreate.Rollback();
                if (this.emrContentCreate != null) this.emrContentCreate.Rollback();
                if (this.emrContentDelete != null) this.emrContentDelete.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
