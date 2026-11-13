using AutoMapper;
using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.BusinessManager.Processor;
using EMR.BusinessManager.SplitPdf;
using EMR.BusinessManager.Sync.Integrate;
using EMR.CheckBusiness.EmrDocument;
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
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Common.SignFile;
using Inventec.Core;
using Inventec.Fss.Utility;
using Inventec.Sign.SimCa.Viettel;
using Org.BouncyCastle.X509;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace EMR.BusinessManager.DocumentBO.EmrSign.SignPdf
{
    class EmrSignSimCaPdfBehaviorSDO : BusinessBase, IExecute
    {
        private EmrSignSimCaSDO entity;
        private EMR_SIGN recentSign;
        private EMR_VERSION recentVersion;

        private IExecute emrSignUpdate;
        private IExecute emrVersionCreate;
        private IExecute emrContentCreate;
        private IExecute emrContentDelete;

        private SimCaViettelProcessor simCaProcessor = null;

        private SendEmailToSignProcessor sendEmailProcessor;
        private FireBaseNotificationProcessor notificationProcessor;

        private string Phone = null;
        private string DataDisplay = null;
        private string HASH_ALGORITHM_SHA_1 = "SHA1";
        private string HASH_ALGORITHM_SHA_256 = "SHA256";

        internal EmrSignSimCaPdfBehaviorSDO(EmrSignSimCaSDO data)
            : base()
        {
            this.Init(data);
        }

        internal EmrSignSimCaPdfBehaviorSDO(CommonParam param, EmrSignSimCaSDO data)
            : base(param)
        {
            this.Init(data);
        }

        private void Init(EmrSignSimCaSDO data)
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
                valid = valid && this.ValidData(document, raw, ref oldSigned, ref signStream, ref signStreamJson, ref signStreamXml, ref listSign);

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
                if (valid)
                {
                    MemoryStream resultStream = null;
                    MemoryStream resultStreamJson = null;
                    MemoryStream resultStreamXml = null;
                    Mapper.CreateMap<EMR_SIGN, EMR_SIGN>();
                    EMR_SIGN before = Mapper.Map<EMR_SIGN>(raw);

                    this.ProcessSimSign(raw, document, signStream, signStreamJson, signStreamXml, signer, relation, oldSigned, ref resultStream, ref resultStreamJson, ref resultStreamXml);
                    this.ProcessVersion(document, treatment, signStream, signStreamJson, signStreamXml, resultStream, resultStreamJson, resultStreamXml);
                    this.ProcessSign(raw, before, document);
                    this.UpdateDocument(document);
                    this.ProcessContent(treatment, document, resultStream);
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

        private bool ValidData(EMR_DOCUMENT document, EMR_SIGN raw, ref EMR_SIGN oldSigned, ref MemoryStream oldVerStream, ref MemoryStream oldVerStreamJson, ref MemoryStream oldVerStreamXml, ref List<EMR_SIGN> listSign)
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
                    // Bỏ qua các version đã bị xóa (IS_DELETE = 1) vì file trên FSS đã bị xóa vật lý.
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

        private void ProcessSimSign(EMR_SIGN raw, EMR_DOCUMENT document, MemoryStream signStream, MemoryStream signStreamJson, MemoryStream signStreamXml, EMR_SIGNER signerHsm, EMR_RELATION relation, EMR_SIGN previousSign, ref MemoryStream resultStream, ref MemoryStream resultStreamJson, ref MemoryStream resultStreamXml)
        {
            string fullFileName = "";
            string fullFileNameJson = "";
            string fullFileNameXml = "";

            simCaProcessor = new SimCaViettelProcessor();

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
                else if (EmrSignCFG.SIGN_INFO_DISPLAY_OPTION == 6 && signerHsm != null && (!signerHsm.SIGNATURE_DISPLAY_TYPE.HasValue || signerHsm.SIGNATURE_DISPLAY_TYPE.Value != 2))
                {
                    // Hiển thị "Chức danh" + "Tên người ký" (không có tiêu đề)
                    var title = signerHsm.TITLE ?? "";
                    var fullName = (signerHsm.USERNAME ?? "").Trim();
                    displayConfig.FormatRectangleText = (title + " " + fullName).Trim();
                }
                else if (EmrSignCFG.SIGN_INFO_DISPLAY_OPTION > 0)//4, 5, ...
                {
                    displayConfig.FormatRectangleText = EmrSignCFG.SIGN_INFO_DISPLAY_OPTION + "";
                }
            }

            string certSerial = null;
            if (signerHsm != null)
            {
                if (String.IsNullOrWhiteSpace(signerHsm.PHONE))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSigner__KhongCoThongTinSoDt);
                    throw new Exception("Nguoi ky khong co thong tin so dien thoai");
                }

                if (CommonCFG.PLACE_SIGN_OPTION == 2)
                {
                    displayConfig.Location = this.entity.WorkingDepartmentName + "|" + raw.TITLE;
                }
                else if (CommonCFG.PLACE_SIGN_OPTION == 3)
                {
                    displayConfig.Location = (this.entity.WorkingDepartmentName ?? signerHsm.DEPARTMENT_NAME) + "|" + raw.TITLE;
                }
                else
                {
                    displayConfig.Location = signerHsm.DEPARTMENT_NAME + "|" + raw.TITLE;
                }

                if (signerHsm != null && signerHsm.SIGN_IMAGE != null && signerHsm.SIGN_IMAGE.Length > 0)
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

                Phone = signerHsm.PHONE;
                certSerial = signerHsm.SCA_SERIAL;

                raw.LOGINNAME = signerHsm.LOGINNAME;
                raw.DEPARTMENT_CODE = signerHsm.DEPARTMENT_CODE;
                raw.DEPARTMENT_NAME = signerHsm.DEPARTMENT_NAME;
                raw.PCA_SERIAL = signerHsm.PCA_SERIAL;
                raw.TITLE = signerHsm.TITLE;
                raw.USERNAME = signerHsm.USERNAME;
            }
            else
            {
                displayConfig.TypeDisplay = Constans.DISPLAY_RECTANGLE_TEXT;
                raw.CARD_CODE = entity.CardCode;
                raw.SERVICE_CODE = entity.ServiceCode;
                raw.LINK_CODE = entity.LinkCode;

                if (relation != null)
                {
                    raw.RELATION_NAME = relation.RELATION_NAME;
                    raw.RELATION_PEOPLE_NAME = entity.RelationPeopleName;
                }
            }

            // Khi gọi vào thư viện ký số(Inventec.Common.SignFile) cần truyền vào trong đối tượng DisplayConfig trường IsDisplaySignNote = true
            if (EmrSignCFG.SIGN_DESCRIPTION_INFO_OPTION == EmrSignCFG.SignDescriptionInfoOption.DISPLAY_SIGN_NOTE)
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

            #region certificate
            TimestampConfig timestampConfig = new TimestampConfig();
            timestampConfig.UseTimestamp = false;
            String[] certList = null;
            try
            {
                certList = simCaProcessor.GetCertificatefromPrikey(Phone, certSerial);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                certList = null;
            }
            if (certList == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongLayDuocChuKySo);
                throw new Exception("Khong lay duoc chu ky so. So dien thoai: " + Phone);
            }

            X509Certificate2 certificate = null;
            try
            {
                certificate = new X509Certificate2(Convert.FromBase64String(certList[0]));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                LogSystem.Error("certList: " + certList[0] + ". So dien thoai: " + Phone);
            }
            if (certificate == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__ChuKySoKhongChinhXac);
                throw new Exception("Chu Ky So Khong Chinh Xac. So dien thoai: " + Phone);
            }

            DataDisplay = Inventec.Common.String.Convert.UnSignVNese2(document.DOCUMENT_NAME) + "_" + document.TREATMENT_CODE;
            #endregion

            string message = null;

            if (signStream != null && signStream.Length > 0)
            {
                resultStream = Signfile(signStream, document.DOCUMENT_FILE_TYPE, certificate, displayConfig, this.entity.Description, timestampConfig, ref fullFileName, ref message);
            }

            if (signStreamJson != null && signStreamJson.Length > 0)
            {
                resultStreamJson = Signfile(signStreamJson, Constant.DOCUMENT_FILE_TYPE_JSON, certificate, displayConfig, this.entity.Description, timestampConfig, ref fullFileNameJson, ref message);
            }

            if (signStreamXml != null && signStreamXml.Length > 0)
            {
                resultStreamXml = Signfile(signStreamXml, Constant.DOCUMENT_FILE_TYPE_XML, certificate, displayConfig, this.entity.Description, timestampConfig, ref fullFileNameXml, ref message);
            }

            if (!String.IsNullOrWhiteSpace(message))
            {
                Inventec.Common.Logging.LogSystem.Info("signSimCa message: " + message);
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
            TimestampConfig timestampConfig, ref string fullFileName, ref string message)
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
                            throw new Exception("JSON Ky so that bai");
                        }
                        break;
                    case Constant.DOCUMENT_FILE_TYPE_PDF:
                    default:
                        if (!signPdf.SignPDF(certificate, newStream, streamResult, description, null, timestampConfig, displayConfig, GetHSMResponseData, ref message))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KySoThatBai, message);
                            throw new Exception("PDF Ky so that bai");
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
                byte[] data = ConvertUtil.StringToByteArray(hashData);
                string algorithm = this.HASH_ALGORITHM_SHA_1;
                string dataSignByteSHa1 = Convert.ToBase64String(this.encodeData(data, algorithm));
                if (this.Phone.StartsWith("0"))
                {
                    this.Phone = "84" + this.Phone.Substring(1, this.Phone.Length - 1);
                }
                string rs = this.simCaProcessor.signSynchronouswithPrikey(dataSignByteSHa1, this.Phone, this.DataDisplay);
                if (rs == null)
                {
                    return null;
                }
                return rs;
            }
            catch (Exception ex)
            {
                errMessage = ex.Message;
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        private byte[] encodeData(byte[] orginalData, string algorithm)
        {
            byte[] result = null;
            bool flag = this.HASH_ALGORITHM_SHA_1.Equals(algorithm);
            if (flag)
            {
                SHA1 sHA = new SHA1Managed();
                result = sHA.ComputeHash(orginalData);
            }
            else
            {
                bool flag2 = this.HASH_ALGORITHM_SHA_256.Equals(algorithm);
                if (flag2)
                {
                    SHA256 sHA2 = new SHA256Managed();
                    result = sHA2.ComputeHash(orginalData);
                }
            }
            return result;
        }

        private void ProcessVersion(EMR_DOCUMENT document, EMR_TREATMENT treatment, MemoryStream oldStream, MemoryStream oldStreamJson, MemoryStream oldStreamXml, MemoryStream resultStream, MemoryStream resultStreamJson, MemoryStream resultStreamXml)
        {
            List<FileHolder> fileHolders = new List<FileHolder>();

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

            List<FileUploadInfo> upInfos = null;

            try
            {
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

        private void ProcessSign(EMR_SIGN raw, EMR_SIGN before, EMR_DOCUMENT document)
        {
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

            if (String.IsNullOrWhiteSpace(raw.RELATION_NAME) && !String.IsNullOrWhiteSpace(this.entity.RelationName))
            {
                raw.RELATION_NAME = this.entity.RelationName;
            }

            if (String.IsNullOrWhiteSpace(raw.RELATION_PEOPLE_NAME) && !String.IsNullOrWhiteSpace(this.entity.RelationPeopleName))
            {
                raw.RELATION_PEOPLE_NAME = this.entity.RelationPeopleName;
            }

            raw.DESCRIPTION = !String.IsNullOrWhiteSpace(raw.DESCRIPTION) ? string.Format("{0}<br>{1}", raw.DESCRIPTION, this.entity.Description) : this.entity.Description;
            raw.UN_SIGNERS = null;

            this.emrSignUpdate = new DocumentBusinessObject(param).UpdateBehavior<EMR_SIGN>(raw, before);
            if (this.emrSignUpdate == null || !this.emrSignUpdate.Run())
            {
                throw new Exception("Update EMR_SIGN that bai");
            }
            this.recentSign = raw;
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
                if (this.emrSignUpdate != null) this.emrSignUpdate.Rollback();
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
