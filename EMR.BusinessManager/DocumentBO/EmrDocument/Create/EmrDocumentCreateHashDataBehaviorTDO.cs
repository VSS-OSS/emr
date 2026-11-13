using EMR.BusinessManager.DocumentBO.EmrDocument.CreateAndSign;
using EMR.CheckBusiness.EmrDocument;
using EMR.CheckBusiness.EmrSign;
using EMR.CheckBusiness.EmrTreatment;
using EMR.ConfigManager;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.GetManager.GetPatientBO;
using EMR.GetManager.GetPatientBO.EmrPatientCertificate.Ev;
using EMR.TDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Common.SignFile;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace EMR.BusinessManager.DocumentBO.EmrDocument.Create
{
    class EmrDocumentCreateHashDataBehaviorTDO : BusinessBase, IExecute
    {
        DocumentSignatureGeneratorTDO entity;
        string HashData;
        string FieldSignName;
        byte[] HashRawData;

        internal EmrDocumentCreateHashDataBehaviorTDO(DocumentSignatureGeneratorTDO data)
            : base()
        {
            this.entity = data;
        }

        internal EmrDocumentCreateHashDataBehaviorTDO(CommonParam param, DocumentSignatureGeneratorTDO data)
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

        void IExecute.Rollback()
        {
            this.RollbackData();
        }

        void RollbackData()
        {
        }

        bool Run()
        {
            bool result = false;
            try
            {
                Inventec.Common.Logging.LogSystem.Info("Begin_CreateHashData");
                bool valid = true;
                EMR_SIGN raw = null;
                EMR_DOCUMENT document = null;
                EMR_TREATMENT treatment = null;
                MemoryStream signStream = null;
                EMR_SIGN oldSigned = null;
                valid = valid && IsNotNull(this.entity);
                valid = valid && !String.IsNullOrWhiteSpace(this.entity.Base64Certificate);
                valid = valid && IsNotNull(this.entity.PointSign);
                valid = valid && EmrSignCheckVerifyId.Verify(param, this.entity.EmrSignId, ref raw);
                valid = valid && !String.IsNullOrWhiteSpace(raw.PATIENT_CODE);
                valid = valid && EmrSignCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsUnSigned.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsNoReject.Verify(param, raw);
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, raw.DOCUMENT_ID, ref document);
                if (document.TREATMENT_ID.HasValue)
                {
                    valid = valid && EmrTreatmentCheckVerifyId.Verify(param, document.TREATMENT_ID.Value, ref treatment);
                    valid = valid && EmrTreatmentCheckVerifyIsUnlock.Verify(param, treatment);
                    valid = valid && EmrTreatmentCheckVerifyHasStoreWithKeyConfig.Verify(param, treatment, document.DOCUMENT_TYPE_ID);
                    valid = valid && EmrTreatmentCheckVerifyApprovalSign.Verify(param, treatment);
                    valid = valid && EmrTreatmentCheckVerifyApprovalStore.Verify(param, treatment);
                }

                valid = valid && this.ValidData(document, raw, ref oldSigned, ref signStream);

                if (valid)
                {
                    if (this.entity.SignTime == 0)
                    {
                        this.entity.SignTime = Inventec.Common.DateTime.Get.Now() ?? 0;
                    }
                    MemoryStream resultStream = null;
                    this.ProcessHsmSign(raw, document, signStream, oldSigned, ref resultStream);
                    if (resultStream != null && resultStream.Length > 0 && !String.IsNullOrEmpty(this.HashData))
                    {
                        //Chuyển file đã thêm vùng chữ ký sang dạng base64 để trả về cho vnyte, sau này khi gọi api EmbedderPdfSignature sẽ truyền lên dữ liệu file này để làm file đầu vào
                        //Vì khi chèn chữ ký vào thì phải lấy file đã chèn vùng ký  khớp với dữ liệu hash đã tạo ra chữ ký thì file ký mới verify được
                        this.entity.Base64FileHashed = Convert.ToBase64String(resultStream.ToArray());

                        this.entity.HashData = this.HashData;
                        this.entity.FieldSignName = this.FieldSignName;
                        this.entity.Base64HashRawData = Convert.ToBase64String(HashRawData);
                        Inventec.Common.Logging.LogSystem.Info("Base64FileHashed: " + this.entity.Base64FileHashed);
                        Inventec.Common.Logging.LogSystem.Info("Base64HashRawData: " + this.entity.Base64HashRawData);
                        Inventec.Common.Logging.LogSystem.Info("FieldSignName: " + this.entity.FieldSignName);
                    }

                    result = true;
                }
                Inventec.Common.Logging.LogSystem.Info("End_CreateHashData");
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

        private void ProcessHsmSign(EMR_SIGN raw, EMR_DOCUMENT document, MemoryStream signStream, EMR_SIGN previousSign, ref MemoryStream resultStream)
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
                resultStream = Signfile(signStream, certificate, timestampConfig, displayConfig, ref message);
            }

            if (!String.IsNullOrWhiteSpace(message))
            {
                Inventec.Common.Logging.LogSystem.Info("signhsm message: " + message);
            }
        }

        private MemoryStream Signfile(MemoryStream oriStream, X509Certificate2 certificate, TimestampConfig timestampConfig, DisplayConfig displayConfig, ref string message)
        {
            MemoryStream streamResult = new MemoryStream();
            SignPdfFile signPdf = new SignPdfFile();
            using (var newStream = new MemoryStream())
            {
                oriStream.Position = 0;
                oriStream.CopyTo(newStream);
                newStream.Position = 0;

                this.HashData = signPdf.GetHashSignalture(certificate, newStream, streamResult, null, null, displayConfig, ref message, ref HashRawData, ref FieldSignName);
                Inventec.Common.Logging.LogSystem.Info("HashData: " + this.HashData);
                if (string.IsNullOrWhiteSpace(this.HashData))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__LayThongTinHashThatbai);
                    throw new Exception("Lay thong tin Hash that bai");
                }
            }

            return streamResult;
        }

        private bool ValidData(EMR_DOCUMENT document, EMR_SIGN raw, ref EMR_SIGN previousSign, ref MemoryStream oldVerStream)
        {
            bool valid = true;
            try
            {
                EmrSignFilterQuery filter = new EmrSignFilterQuery();
                filter.DOCUMENT_ID = document.ID;
                List<EMR_SIGN> listSign = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(filter);
                if (listSign == null || listSign.Count <= 0)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new Exception("Van ban chua duoc thiet lap thu tu ky");
                }

                if (listSign.Exists(e => e.VERSION_ID.HasValue) && document.IS_SIGN_PARALLEL != Constant.IS_TRUE)
                {
                    previousSign = listSign.Where(o => o.VERSION_ID.HasValue).OrderByDescending(o => o.NUM_ORDER).FirstOrDefault();
                }

                if (previousSign != null && previousSign.SIGN_STT_ID.HasValue
                    && previousSign.SIGN_STT_ID.Value == IMSys.DbConfig.EMR_RS.EMR_SIGN_STT.ID__WAITING)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__NguoiKyDangChoKyNgoaiTuyenKhongChoPhepThucHienKyBenhNhan, previousSign.LOGINNAME, previousSign.USERNAME);
                    return false;
                }

                MemoryStream stream = Inventec.Fss.Client.FileDownload.GetFile(document.LAST_VERSION_URL);
                if (stream == null || stream.Length <= 0)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new Exception("EMR_VERSION.URL invalid");
                }
                stream.Position = 0;
                oldVerStream = stream;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }
    }
}
