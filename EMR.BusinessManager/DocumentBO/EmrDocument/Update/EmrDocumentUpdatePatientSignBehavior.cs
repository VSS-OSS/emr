using AutoMapper;
using EMR.BusinessManager.DocumentBO.EmrDocument.CreateAndSign;
using EMR.BusinessManager.DocumentBO.EmrDocument.Util;
using EMR.BusinessManager.Processor;
using EMR.BusinessManager.Sync.Integrate;
using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrSign;
using EMR.CheckBusiness.EmrTreatment;
using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.GetManager.GetDocumentBO.EmrVersion.Ev;
using EMR.GetManager.GetPatientBO;
using EMR.GetManager.GetPatientBO.EmrPatientCertificate.Ev;
using EMR.TDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Common.SignFile;
using Inventec.Core;
using Inventec.Fss.Utility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Update
{
    class EmrDocumentUpdatePatientSignBehavior : BusinessBase, IExecute
    {
        DocumentSignatureGeneratorTDO entity;

        private EMR_VERSION recentVersion;
        private EMR_SIGN recentSign;

        private SendEmailToSignProcessor sendEmailProcessor;
        private FireBaseNotificationProcessor notificationProcessor;

        private IExecute emrSignUpdate;
        private IExecute emrVersionCreate;
        private IExecute emrContentCreate;
        private IExecute emrContentDelete;

        private bool isSameHash;
        private string fieldSignName = "";

        internal EmrDocumentUpdatePatientSignBehavior(DocumentSignatureGeneratorTDO data)
            : base()
        {
            this.entity = data;
            this.Init();
        }

        internal EmrDocumentUpdatePatientSignBehavior(CommonParam param, DocumentSignatureGeneratorTDO data)
            : base(param)
        {
            this.entity = data;
            this.Init();
        }

        private void Init()
        {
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
                    resultData = entity;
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

        void IExecute.Rollback()
        {
            this.RollbackData();
        }

        private void RollbackData()
        {
            try
            {
                if (this.emrContentCreate != null) this.emrContentCreate.Rollback();
                if (this.emrContentDelete != null) this.emrContentDelete.Rollback();
                if (this.emrVersionCreate != null) this.emrVersionCreate.Rollback();
                if (this.emrSignUpdate != null) this.emrSignUpdate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        bool Run()
        {
            bool result = false;
            try
            {
                LogSystem.Info("Begin_sign_hsm_UpdatePatientSign");
                bool valid = true;
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                EMR_DOCUMENT document = null;
                EMR_TREATMENT treatment = null;
                EMR_SIGN raw = null;
                List<EMR_SIGN> listSign = null;
                MemoryStream signStream = null;
                EMR_SIGN oldSigned = null;

                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => this.entity), this.entity));

                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrSignCheckVerifyId.Verify(param, this.entity.EmrSignId, ref raw);
                valid = valid && !String.IsNullOrWhiteSpace(raw.PATIENT_CODE);
                valid = valid && EmrSignCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsUnSigned.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsNoReject.Verify(param, raw);
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, raw.DOCUMENT_ID, ref document);
                valid = valid && EmrDocumentCheckVerifyIsUnlock.Verify(param, document);
                valid = valid && EmrDocumentCheckVerifyIsNotFailed.Verify(param, document);
                valid = valid && EmrSignCheckVerifyNumOrderSign.Verify(param, document, raw, listSign);
                if (document.TREATMENT_ID.HasValue)
                {
                    valid = valid && EmrTreatmentCheckVerifyId.Verify(param, document.TREATMENT_ID.Value, ref treatment);
                    valid = valid && EmrTreatmentCheckVerifyIsUnlock.Verify(param, treatment);
                    valid = valid && EmrTreatmentCheckVerifyHasStoreWithKeyConfig.Verify(param, treatment, document.DOCUMENT_TYPE_ID);
                    valid = valid && EmrTreatmentCheckVerifyApprovalSign.Verify(param, treatment);
                    valid = valid && EmrTreatmentCheckVerifyApprovalStore.Verify(param, treatment);
                }

                valid = valid && this.ValidData(document, raw, ref oldSigned, ref signStream, ref listSign);

                if (valid)
                {
                    MemoryStream resultStream = null;
                    Mapper.CreateMap<EMR_SIGN, EMR_SIGN>();
                    EMR_SIGN before = Mapper.Map<EMR_SIGN>(raw);

                    DisplayConfig display = null;

                    this.ProcessHsmSign(raw, document, signStream, oldSigned, ref resultStream, ref display);
                    this.ProcessVersion(document, treatment, signStream, resultStream);

                    this.ProcessSign(raw, before, document);
                    this.UpdateDocument(document);
                    this.ProcessContent(treatment, document, resultStream);
                    result = true;
                    this.SendEmail(document);
                    this.SendNotification(document, raw);
                    this.SyncIntegrate(document);
                    this.DeleteVersion(this.recentVersion);
                }
                LogSystem.Info("End_sign_hsm_UpdatePatientSign");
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

        private void ProcessHsmSign(EMR_SIGN raw, EMR_DOCUMENT document, MemoryStream signStream, EMR_SIGN previousSign, ref MemoryStream resultStream, ref DisplayConfig display)
        {
            #region displayConfig
            DisplayConfig displayConfig = new DisplayConfig();
            displayConfig.CoorXRectangle = this.entity.PointSign.CoorXRectangle;
            displayConfig.CoorYRectangle = this.entity.PointSign.CoorYRectangle;
            displayConfig.NumberPageSign = this.entity.PointSign.PageNumber;
            displayConfig.TotalPageSign = this.entity.PointSign.MaxPageNumber;
            displayConfig.SignDate = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(this.entity.SignTime) ?? DateTime.Now;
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

            //kí bệnh nhân có thể ký hsm bkav và vietsens
            //bệnh nhân ký không có thông tin HSM
            displayConfig.TypeDisplay = Constans.DISPLAY_RECTANGLE_TEXT;
            //nếu người nhà ký không kiểm tra chứng thư
            {
                //Kiểm tra chứng thư của bệnh nhân
                EmrPatientCertificateFilterQuery pFilter = new EmrPatientCertificateFilterQuery();
                pFilter.PATIENT_CODE = raw.PATIENT_CODE;
                List<EMR_PATIENT_CERTIFICATE> cers = new GetPatientBusiness().Get<List<EMR_PATIENT_CERTIFICATE>>(pFilter);
                if (IsNotNullOrEmpty(cers))
                {
                    EMR_PATIENT_CERTIFICATE cer = cers.FirstOrDefault(o => o.SIGN_IMAGE != null && o.SIGN_IMAGE.Length > 0 && (!o.EXPIRED_DATE.HasValue || o.EXPIRED_DATE.Value > Inventec.Common.DateTime.Get.Now()));
                    if (cer != null)
                    {
                        displayConfig.BImage = cer.SIGN_IMAGE;
                        displayConfig.TypeDisplay = Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
                    }
                }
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

            display = displayConfig;

            timestampConfig = new TimestampConfig();
            timestampConfig.UseTimestamp = false;

            try
            {
                certificate = new X509Certificate2(Convert.FromBase64String(this.entity.Base64Certificate));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            if (certificate == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__ChuKySoKhongChinhXac);
                throw new Exception("Chu Ky So Khong Chinh Xac. ");
            }

            //Câu hình hệ thống bằng 1 thì luôn xử lý ký điện tử với BN ký, không quan tâm thẻ kcb của BN được cấp chứng thư số hay không
            //Thẻ kcb của bệnh nhân chưa được cấp phát chứng thư số thì tự động chuyển sang ký điện tử
            //Nếu thẻ kcb của bệnh nhân đã cấp phát chứng thư số thì ký số như cũ

            displayConfig.Contact = raw.VIR_PATIENT_NAME;
            // Khi gọi vào thư viện ký số(Inventec.Common.SignFile) cần truyền vào trong đối tượng DisplayConfig trường IsDisplaySignNote = true
            if (EmrSignCFG.SIGN_DESCRIPTION_INFO_OPTION == EmrSignCFG.SignDescriptionInfoOption.DISPLAY_SIGN_NOTE)
            {
                displayConfig.IsDisplaySignNote = true;
            }
            #endregion

            string message = null;

            if (signStream != null && signStream.Length > 0)
            {
                resultStream = Signfile(signStream, certificate, displayConfig, "", timestampConfig, ref message);
            }

            if (!String.IsNullOrWhiteSpace(message))
            {
                Inventec.Common.Logging.LogSystem.Info("signhsm message: " + message);
            }
        }

        private MemoryStream Signfile(MemoryStream oriStream, X509Certificate2 certificate, DisplayConfig displayConfig, string description,
            TimestampConfig timestampConfig, ref string message)
        {
            MemoryStream streamResult = new MemoryStream();
            SignPdfFile signPdf = new SignPdfFile();
            using (var newStream = new MemoryStream())
            {
                oriStream.Position = 0;
                oriStream.CopyTo(newStream);
                newStream.Position = 0;
                byte[] hashRaw = Convert.FromBase64String(this.entity.Base64HashRawData);
                if (!signPdf.InsertSignatureIntegrate(certificate, newStream, streamResult, entity.Base64SignedData, entity.FieldSignName, displayConfig, timestampConfig, hashRaw, ref message))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KySoThatBai, message);
                    throw new Exception("Ky so that bai");
                }
            }

            return streamResult;
        }

        private void ProcessVersion(EMR_DOCUMENT document, EMR_TREATMENT treatment, MemoryStream oldStream, MemoryStream resultStream)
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
            raw.IS_SIGNING = null;
            raw.COOR_X_RECTANGLE = (decimal)this.entity.PointSign.CoorXRectangle;
            raw.COOR_Y_RECTANGLE = (decimal)this.entity.PointSign.CoorYRectangle;
            raw.MAX_PAGE_NUMBER = this.entity.PointSign.MaxPageNumber;
            raw.PAGE_NUMBER = this.entity.PointSign.PageNumber;
            raw.UN_SIGNERS = null;

            this.emrSignUpdate = new DocumentBusinessObject(param).UpdateBehavior<EMR_SIGN>(raw, before);
            if (this.emrSignUpdate == null || !this.emrSignUpdate.Run())
            {
                throw new Exception("Update EMR_SIGN that bai");
            }
            this.recentSign = raw;
        }

        private bool ValidData(EMR_DOCUMENT document, EMR_SIGN raw, ref EMR_SIGN oldSigned, ref MemoryStream signStream, ref List<EMR_SIGN> listSign)
        {
            bool valid = true;
            try
            {
                EmrSignFilterQuery filter = new EmrSignFilterQuery();
                filter.DOCUMENT_ID = document.ID;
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
                    verFilterSeq.DOCUMENT_ID = document.ID;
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
                    signStream = stream;
                }
                else
                {
                    EmrVersionFilterQuery verFilter = new EmrVersionFilterQuery();
                    verFilter.DOCUMENT_ID = document.ID;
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
                    signStream = stream;
                }

                //Khởi tạo file lấy từ file đã đánh dấu vùng ký trước đó đê chèn chữ ký,  không lấy file từ fss vì file fss không được đánh dấu vùng ký
                //this.entity.Base64FileHashed
                // convert chuỗi base 64 của file pdf sang dạng stream
                if (!String.IsNullOrWhiteSpace(this.entity.Base64FileHashed))
                {
                    MemoryStream stream = ConvertUtil.Base64ToStream(this.entity.Base64FileHashed);
                    stream.Position = 0;
                    signStream = stream;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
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
    }
}
