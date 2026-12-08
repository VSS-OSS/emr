using EMR.BusinessManager.DocumentBO;
using EMR.BusinessManager.EventLogUtil;
using EMR.BusinessManager.Processor;
using EMR.CheckBusiness.EmrSigner;
using EMR.CheckBusiness.EmrTreatment;
using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrDocument.Ev;
using EMR.HSMServer;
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
using System.Text;

namespace EMR.BusinessManager.TreatmentBO.EmrTreatment.ApproveSign.Approve
{
    class EmrTreatmentApproveBehaviorEv : BusinessBase, IExecute
    {
        private List<EMR_TREATMENT> recentTreatments = new List<EMR_TREATMENT>();

        private long entity;
        private bool isRun = false;
        IHSMServer hsmServer = null;
        HSMData hsmData = null;
        EmrSignCFG.HSMIntegrateOption signType;
        private SignerAuthProcessor signerAuthProcessor;

        private X509Certificate2 currentCertificate;


        internal EmrTreatmentApproveBehaviorEv(long data)
            : base()
        {
            this.entity = data;
            this.signerAuthProcessor = new SignerAuthProcessor(param);
        }

        internal EmrTreatmentApproveBehaviorEv(CommonParam param, long data)
            : base(param)
        {
            this.entity = data;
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

                EMR_TREATMENT raw = null;
                EMR_SIGNER signer = null;
                List<EMR_DOCUMENT> listDocument = null;
                X509Certificate2 certificate = null;

                valid = valid && IsNotNull(this.entity);
                valid = valid && EmrTreatmentCheckVerifyIsUnlock.Verify(param, this.entity, ref raw);
                valid = valid && EmrTreatmentCheckVerifyApprovalSign.Verify(param, raw);
                valid = valid && this.ValidateDocument(raw, ref listDocument);
                valid = valid && this.ValidateConfig(listDocument, ref signer, ref certificate);
                if (valid)
                {
                    AutoMapper.Mapper.CreateMap<EMR_TREATMENT, EMR_TREATMENT>();
                    EMR_TREATMENT before = AutoMapper.Mapper.Map<EMR_TREATMENT>(raw);

                    raw.APPROVAL_SIGN_STATUS = IMSys.DbConfig.EMR_RS.EMR_APPROVAL_SIGN_STATUS.DXL;
                    raw.LAST_APPROVAL_SIGNER_ID = signer.ID;

                    if (!DAOWorker.EmrTreatmentDAO.Update(raw))
                    {
                        throw new Exception("Cap nhat trang thai dang xu ly that bai");
                    }

                    this.recentTreatments.Add(before);

                    //xử lý ký từng văn bản
                    valid = valid && ProcessHsmSign(signer, raw, listDocument, certificate);

                    if (valid)
                    {
                        raw.APPROVAL_SIGN_STATUS = IMSys.DbConfig.EMR_RS.EMR_APPROVAL_SIGN_STATUS.HT;
                    }

                    raw.LAST_APPROVAL_SIGNER_ID = signer.ID;

                    if (!DAOWorker.EmrTreatmentDAO.Update(raw))
                    {
                        LogSystem.Error("Cap nhat trang thai hoan thanh that bai");
                    }

                    result = valid;

                    //lưu nhật ký tác động
                    new EventLogGenerator(LibraryEventLog.EventLog.Enum.EmrTreatment_KyDuyetHoSo).TreatmentCode(raw.TREATMENT_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                this.isRun = false;
                this.RollbackData();
            }
            return result;
        }

        private bool ProcessHsmSign(EMR_SIGNER signerHsm, EMR_TREATMENT treatment, List<EMR_DOCUMENT> listDocument, X509Certificate2 certificate)
        {
            bool valid = true;

            #region displayConfig
            DisplayConfig displayConfig = new DisplayConfig();
            displayConfig.CoorXRectangle = CommonCFG.APPROVAL_SIGN_POINT.CoorXRectangle;
            displayConfig.CoorYRectangle = CommonCFG.APPROVAL_SIGN_POINT.CoorYRectangle;

            displayConfig.IsDisplaySignature = true;

            if (EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.WidthRectangle.HasValue)
            {
                displayConfig.WidthRectangle = EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.WidthRectangle.Value;
            }

            if (EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.HeightRectangle.HasValue)
            {
                displayConfig.HeightRectangle = EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.HeightRectangle.Value;
            }

            if (EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.SizeFont.HasValue)
            {
                displayConfig.SizeFont = EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.SizeFont.Value;
            }

            if (EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.TextPosition.HasValue)
            {
                displayConfig.TextPosition = (Inventec.Common.SignFile.Constans.TEXT_POSITON)EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.TextPosition.Value;
            }

            if (displayConfig.TextFormat == null)
                displayConfig.TextFormat = new FontConfig();

            if (EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.Alignment.HasValue)
            {
                displayConfig.TextFormat.Alignment = (Inventec.Common.SignFile.ALIGNMENT_OPTION)EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.Alignment.Value;
            }

            if (EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.IsBold.HasValue)
            {
                displayConfig.TextFormat.IsBold = EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.IsBold.Value;
            }

            if (EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.IsItalic.HasValue)
            {
                displayConfig.TextFormat.IsItalic = EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.IsItalic.Value;
            }

            if (EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.IsUnderlined.HasValue)
            {
                displayConfig.TextFormat.IsUnderlined = EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.IsUnderlined.Value;
            }

            if (!string.IsNullOrEmpty(EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.FontName))
            {
                displayConfig.TextFormat.FontName = EmrSignCFG.APPROVE_SIGN_APPEARANCE_OPTION.FontName;
            }

            if (EmrTreatmentCFG.APPROVAL_SIGN__SIGN_DISPLAY_OPTION == 1)
            {
                displayConfig.TypeDisplay = Inventec.Common.SignFile.Constans.DISPLAY_RECTANGLE_TEXT;
            }

            else if (EmrTreatmentCFG.APPROVAL_SIGN__SIGN_DISPLAY_OPTION == 2)
            {
                displayConfig.TypeDisplay = Inventec.Common.SignFile.Constans.DISPLAY_IMAGE_STAMP;
            }
            else if (EmrTreatmentCFG.APPROVAL_SIGN__SIGN_DISPLAY_OPTION == 3)
            {
                displayConfig.IsDisplaySignature = false;
            }
            else
            {
                displayConfig.TypeDisplay = Inventec.Common.SignFile.Constans.DISPLAY_IMAGE_STAMP_WITH_TEXT;
            }

            if (EmrTreatmentCFG.APPROVAL_SIGN__SIGN_INFO_DISPLAY_OPTION == 1)
            {
                displayConfig.FormatRectangleText = Inventec.Common.SignFile.Constans.SIGN_TEXT_FORMAT_3_1;
            }
            else if (EmrTreatmentCFG.APPROVAL_SIGN__SIGN_INFO_DISPLAY_OPTION == 2)
            {
                displayConfig.FormatRectangleText = Inventec.Common.SignFile.Constans.SIGN_TEXT_FORMAT_3__NO_DATE;
            }
            else if (EmrTreatmentCFG.APPROVAL_SIGN__SIGN_INFO_DISPLAY_OPTION == 3)
            {
                displayConfig.FormatRectangleText = Inventec.Common.SignFile.Constans.SIGN_TEXT_FORMAT_3__NO_TITLE;
            }
            else if (EmrTreatmentCFG.APPROVAL_SIGN__SIGN_INFO_DISPLAY_OPTION > 0)//4, 5, ...
            {
                displayConfig.FormatRectangleText = EmrTreatmentCFG.APPROVAL_SIGN__SIGN_INFO_DISPLAY_OPTION + "";
            }

            if (CommonCFG.PLACE_SIGN_OPTION == 2)
            {
                displayConfig.Location = "|" + signerHsm.TITLE;
            }
            else
            {
                displayConfig.Location = signerHsm.DEPARTMENT_NAME + "|" + signerHsm.TITLE;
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

            foreach (var document in listDocument)
            {
                MemoryStream signStream = null;
                if (document == null)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.Common__KXDDDuLieuCanXuLy);
                    throw new Exception("document is null ");
                }

                if (this.ValidDocument(document, ref signStream))
                {
                    MemoryStream resultStream = null;

                    //ký tất cả các trang -> SignHash được gọi nhiều lần cho cùng 1 văn bản, báo HSM đúng văn bản đang ký
                    if (this.hsmData != null)
                    {
                        this.hsmData.CurrentDocument = new Document(document.ID, document.DOCUMENT_NAME);
                    }

                    ProcessSignDocument(signStream, displayConfig, ref resultStream, certificate);

                    this.ProcessVersion(document, treatment, resultStream);

                    //cập nhật trạng thái văn bản
                    string sql = " UPDATE EMR_DOCUMENT SET APPROVAL_SIGNER_ID = :param0 WHERE ID = :param1";
                    if (!DAOWorker.SqlDAO.Execute(sql, signerHsm.ID, document.ID))
                    {
                        throw new Exception("UPDATE EMR_DOCUMENT that bai");
                    }

                    resultStream.Dispose();
                }
                else if (document.DOCUMENT_FILE_TYPE == Constant.DOCUMENT_FILE_TYPE_PDF)
                {
                    valid = false;
                }
            }

            return valid;
        }

        private void ProcessSignDocument(MemoryStream signStream, DisplayConfig displayConfig, ref MemoryStream resultStream, X509Certificate2 certificate)
        {
            string fullFileName = "";

            string message = null;
            TimestampConfig timestampConfig = new TimestampConfig();
            timestampConfig.UseTimestamp = false;

            if (signStream != null && signStream.Length > 0)
            {
                MemoryStream streamResult = new MemoryStream();
                SignPdfFile signPdf = new SignPdfFile();
                using (var newStream = new MemoryStream())
                {
                    signStream.Position = 0;
                    signStream.CopyTo(newStream);
                    newStream.Position = 0;
                    bool isAutoChangeSignLocation = true;
                    if (!signPdf.SignPDFAllPage(certificate, newStream, streamResult, null, null, timestampConfig, displayConfig, GetHSMResponseData, ref message, (EmrSignCFG.HSM_INTEGRATE_OPTION == EmrSignCFG.HSMIntegrateOption.HSM_VINHSM ? true : false), isAutoChangeSignLocation))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KySoThatBai, message);
                        throw new Exception("Ky so that bai");
                    }
                }

                resultStream = streamResult;
            }

            if (!String.IsNullOrWhiteSpace(message))
            {
                Inventec.Common.Logging.LogSystem.Info("signhsm message: " + message);
            }

            if (File.Exists(fullFileName))
            {
                File.Delete(fullFileName);
            }
        }

        private string GetHSMResponseData(string hashData, ref string errMessage)
        {
            try
            {
                return hsmServer.SignHash(hashData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        private bool ValidDocument(EMR_DOCUMENT document, ref MemoryStream signStream)
        {
            bool result = true;
            try
            {
                if (String.IsNullOrWhiteSpace(document.LAST_VERSION_URL))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrTreatment__KhongCoFileVanBan, document.TREATMENT_CODE, document.DOCUMENT_CODE);
                    throw new Exception("LAST_VERSION_URL khong co URL");
                }

                if (document.DOCUMENT_FILE_TYPE != Constant.DOCUMENT_FILE_TYPE_PDF)
                {
                    Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => document), document));
                    throw new Exception("DOCUMENT_FILE_TYPE khong phai PDF");
                }

                string extend = document.LAST_VERSION_URL.Split('.').Last();
                if (document.DOCUMENT_FILE_TYPE == Constant.DOCUMENT_FILE_TYPE_PDF && extend.ToUpper() != Constant.DOCUMENT_FILE_TYPE_PDF)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrTreatment__KhongPhaiFilePdf, document.TREATMENT_CODE, document.DOCUMENT_CODE);
                    throw new Exception("DOCUMENT_FILE_TYPE_PDF khong phai PDF");
                }

                MemoryStream stream = Inventec.Fss.Client.FileDownload.GetFile(document.LAST_VERSION_URL);
                if (stream == null || stream.Length <= 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrTreatment__KhongTaiDuocVanBan, document.TREATMENT_CODE, document.DOCUMENT_CODE);
                    throw new Exception("LAST_VERSION_URL invalid: " + document.LAST_VERSION_URL);
                }

                stream.Position = 0;
                signStream = stream;
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return result;
        }

        private void ProcessVersion(EMR_DOCUMENT document, EMR_TREATMENT treatment, MemoryStream resultStream)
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

            var emrVersionCreate = new DocumentBusinessObject(param).CreateBehavior<EMR_VERSION>(version);
            if (emrVersionCreate == null || !emrVersionCreate.Run())
            {
                throw new Exception("Tao EMR_VERSION that bai");
            }

            DeleteVersion(version);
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

        private bool ValidateConfig(List<EMR_DOCUMENT> listDocument, ref EMR_SIGNER signer, ref X509Certificate2 certificate)
        {
            bool result = true;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                bool valid = true;
                valid = valid && EmrSignerCheckVerifyLoginname.Verify(param, loginname, ref signer);
                valid = valid && EmrSignerCheckVerifyIsUnlock.Verify(param, signer);
                //(có CMND_NUMBER, PCA_SERIAL hoặc SCA_SERIAL ≠ NULL)
                if (!valid ||
                    signer.IS_DELETE == IMSys.DbConfig.EMR_RS.COMMON.IS_ACTIVE__TRUE
                    || (String.IsNullOrWhiteSpace(signer.PCA_SERIAL) && String.IsNullOrWhiteSpace(signer.CMND_NUMBER) && String.IsNullOrWhiteSpace(signer.SCA_SERIAL)))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSigner_KhongCoThongTinTaiKhoanKyHoacChuKySo, loginname);
                    throw new Exception("Nguoi ky khong co thong tin CKS hoac CMND");
                }

                if (!IsNotNull(CommonCFG.APPROVAL_SIGN_POINT) || CommonCFG.APPROVAL_SIGN_POINT.CoorXRectangle < 0 || CommonCFG.APPROVAL_SIGN_POINT.CoorYRectangle < 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrTreatment_ChuaThietLapViTriKy);
                    Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => CommonCFG.APPROVAL_SIGN_POINT), CommonCFG.APPROVAL_SIGN_POINT));
                    throw new Exception("Chua thiet lap vi tri ky");
                }

                string cmnd = signer.CMND_NUMBER;
                string HsmUserCode = signer.HSM_USER_CODE;
                string cardCodeOrSerial = signer.PCA_SERIAL;
                string password = signer.PASSWORD;
                string secretKey = signer.SECRET_KEY;
                string userName = signer.USERNAME;
                SignHashData signHashData = new SignHashData();
                if (listDocument != null)
                {
                    signHashData.documents = new List<Document>();
                    foreach (var item in listDocument)
                    {
                        signHashData.documents.Add(new Document(item.ID, item.DOCUMENT_NAME));
                    }
                }
                HSMData dataProcess = new HSMData { Key = cardCodeOrSerial, Cmnd = cmnd, Id = HsmUserCode, Password = password, UserName = userName, SecretKey = secretKey, HsmUserCode = HsmUserCode, signHashData = signHashData };
                dataProcess.UpdateAuthen = signerAuthProcessor.UpdateAuthen;
                dataProcess.GetAuthenJson = signerAuthProcessor.GetAuthenJson;
                this.hsmData = dataProcess;
                hsmServer = HSMServer.HSMFactory.GetProcessor(param, dataProcess, EmrSignCFG.HSM_INTEGRATE_OPTION);
                if (hsmServer == null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__KetNoiServerKyHSMThatBaiVuiLongLienHQuanTri);
                    throw new Exception("IsReadySign is false");
                }

                object[] data = new object[] { null, signer.LOGINNAME };
                if (hsmServer.CheckSignOffline(data))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__KetNoiServerKyHSMThatBaiVuiLongLienHQuanTri);
                    throw new Exception("IsReadySign is false");
                }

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

                if (String.IsNullOrWhiteSpace(certBase64))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongLayDuocChuKySo);
                    throw new Exception("Khong lay duoc chu ky so. Cmnd, LinkCodeOrSerial: " + cmnd + ", " + cardCodeOrSerial + ", " + HsmUserCode);
                }

                try
                {
                    certificate = new X509Certificate2(Convert.FromBase64String(certBase64));
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(ex);
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongLayDuocChuKySo);
                    throw new Exception("certBase64: " + certBase64 + ". Cmnd, LinkCodeOrSerial: " + cmnd + ", " + cardCodeOrSerial + ", " + HsmUserCode);
                }
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private bool ValidateDocument(EMR_TREATMENT raw, ref List<EMR_DOCUMENT> listDocument)
        {
            bool result = true;
            try
            {
                EmrDocumentFilterQuery filter = new EmrDocumentFilterQuery();
                filter.TREATMENT_ID = raw.ID;
                List<EMR_DOCUMENT> listData = new GetDocumentBusiness().Get<List<EMR_DOCUMENT>>(filter);

                if (IsNotNullOrEmpty(listData))
                {
                    listData = listData.Where(o => String.IsNullOrWhiteSpace(o.REJECTER) && !o.APPROVAL_SIGNER_ID.HasValue && (o.IS_DELETE ?? 0) == 0).ToList();
                }

                if (!IsNotNullOrEmpty(listData))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrTreatment_KhongTonTaiVanBanCanKyDuyet, raw.TREATMENT_CODE);
                    throw new Exception("Không có văn bản cần ký");
                }

                listDocument = listData;
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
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
                if (IsNotNullOrEmpty(this.recentTreatments))
                {
                    if (!DAOWorker.EmrTreatmentDAO.UpdateList(this.recentTreatments))
                    {
                        LogSystem.Warn("Rollback that bai. Kiem tra lai du lieu");
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
