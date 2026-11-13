using EMR.ConfigManager;
using EMR.BusinessManager.DocumentBO;
using EMR.BusinessManager.SplitPdf;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO;
using EMR.GetManager.GetDocumentBO.EmrVersion.Ev;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Common.SignFile;
using Inventec.Core;
using Inventec.Fss.Utility;
using Inventec.Sign.Bkavca;
using Inventec.Sign.Bkavca.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using EMR.GetManager.GetTreatmentBO;
using AutoMapper;

namespace EMR.BusinessManager.Scheduler.OfflineSign
{
    class EmrOfflineSignProcessor : BusinessBase
    {
        private string cmnd = "";
        private string serial = "";
        private SignProcessor signBkavProcessor = null;
        private IExecute emrVersionCreate = null;
        private IExecute emrContentCreate;

        internal EmrOfflineSignProcessor()
            : base()
        {

        }

        internal EmrOfflineSignProcessor(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(Document doc, EMR_SIGN sign, EMR_OFFLINE_SIGN offlineSign, ref List<string> sqls, ref EMR_VERSION newVersion)
        {
            bool result = false;
            try
            {
                this.signBkavProcessor = new SignProcessor();
                if (!this.signBkavProcessor.IsReadySign)
                {
                    sqls.Add(String.Format("UPDATE EMR_OFFLINE_SIGN SET ATTEMPT_NUMBER = NVL(ATTEMPT_NUMBER, 0) + 1 WHERE ID = {0}", offlineSign.ID));
                    sqls.Add(String.Format("UPDATE EMR_SIGN SET ATTEMPT_NUMBER = NVL(ATTEMPT_NUMBER, 0) + 1 WHERE ID = {0}", sign.ID));
                    LogSystem.Info("IsReadySign failed. Increase ATTEMPT_NUMBER. OfflineSignId: " + offlineSign.ID);
                    return false;
                }

                if (String.IsNullOrWhiteSpace(offlineSign.CMND_NUMBER) || String.IsNullOrWhiteSpace(offlineSign.PCA_SERIAL))
                {
                    sqls.Add(String.Format("UPDATE EMR_OFFLINE_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", offlineSign.ID));
                    sqls.Add(String.Format("UPDATE EMR_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", sign.ID));
                    LogSystem.Info("Cmnd or Serial is null. Update SIGN_STT_ID is failed. OfflineSignId: " + offlineSign.ID);
                    return false;
                }

                this.cmnd = offlineSign.CMND_NUMBER;
                this.serial = offlineSign.PCA_SERIAL;

                DisplayConfig displayConfig = new DisplayConfig();
                displayConfig.CoorXRectangle = (float)offlineSign.COOR_X_RECTANGLE.Value;
                displayConfig.CoorYRectangle = (float)offlineSign.COOR_Y_RECTANGLE.Value;
                displayConfig.NumberPageSign = (int)offlineSign.PAGE_NUMBER.Value;
                displayConfig.TotalPageSign = (int)offlineSign.MAX_PAGE_NUMBER.Value;
                displayConfig.IsDisplaySignature = offlineSign.IS_DISPLAY_SIGNATURE == Constant.IS_TRUE;
                displayConfig.WidthRectangle = (float)offlineSign.WIDTH_RECTANGLE.Value;
                displayConfig.HeightRectangle = (float)offlineSign.HEIGHT_RECTANGLE.Value;
                displayConfig.SizeFont = (int)offlineSign.FONT_SIZE.Value;
                displayConfig.TextPosition = (Inventec.Common.SignFile.Constans.TEXT_POSITON)offlineSign.TEXT_POSITION.Value;
                displayConfig.TypeDisplay = (int)offlineSign.TYPE_DISPLAY.Value;
                displayConfig.BImage = offlineSign.SIGN_IMAGE;
                displayConfig.FormatRectangleText = offlineSign.FORMAT_RECTANGLE_TEXT;
                displayConfig.Location = offlineSign.LOCATION;

                // Khi gọi vào thư viện ký số(Inventec.Common.SignFile) cần truyền vào trong đối tượng DisplayConfig trường IsDisplaySignNote = true
                if (EmrSignCFG.SIGN_DESCRIPTION_INFO_OPTION == EmrSignCFG.SignDescriptionInfoOption.DISPLAY_SIGN_NOTE)
                {
                    displayConfig.IsDisplaySignNote = true;
                }

                EmrVersionFilterQuery verFilter = new EmrVersionFilterQuery();
                verFilter.DOCUMENT_ID = doc.ID;
                List<EMR_VERSION> listVersion = new GetDocumentBusiness().Get<List<EMR_VERSION>>(verFilter);
                EMR_VERSION version = listVersion != null ? listVersion.OrderByDescending(o => o.ID).FirstOrDefault() : null;

                if (version == null || String.IsNullOrWhiteSpace(version.URL))
                {
                    sqls.Add(String.Format("UPDATE EMR_OFFLINE_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", offlineSign.ID));
                    sqls.Add(String.Format("UPDATE EMR_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", sign.ID));
                    LogSystem.Info("oldVersion is null or Url is null. Update SIGN_STT_ID is failed. OfflineSignId: " + offlineSign.ID);
                    return false;
                }

                MemoryStream signStream = Inventec.Fss.Client.FileDownload.GetFile(version.URL);
                if (signStream == null || signStream.Length <= 0)
                {
                    sqls.Add(String.Format("UPDATE EMR_OFFLINE_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", offlineSign.ID));
                    sqls.Add(String.Format("UPDATE EMR_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", sign.ID));
                    LogSystem.Info("Get file by url is failed. Update SIGN_STT_ID is failed. OfflineSignId: " + offlineSign.ID);
                    return false;
                }

                TimestampConfig timestampConfig = new TimestampConfig();
                timestampConfig.UseTimestamp = false;
                string certBase64 = null;
                try
                {
                    certBase64 = this.signBkavProcessor.GetCertificate(offlineSign.PCA_SERIAL, offlineSign.CMND_NUMBER);
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(ex);
                    LogSystem.Error("GetCertificate that bai. Cmnd, LinkCodeOrSerial: " + offlineSign.CMND_NUMBER + ", " + offlineSign.PCA_SERIAL);
                    certBase64 = null;
                }
                if (String.IsNullOrWhiteSpace(certBase64))
                {
                    sqls.Add(String.Format("UPDATE EMR_OFFLINE_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", offlineSign.ID));
                    sqls.Add(String.Format("UPDATE EMR_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", sign.ID));
                    LogSystem.Info("GetCertificate is failed. Update SIGN_STT_ID is failed. OfflineSignId: " + offlineSign.ID);
                    return false;
                }

                X509Certificate2 certificate = null;
                try
                {
                    certificate = new X509Certificate2(Convert.FromBase64String(certBase64));
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(ex);
                    LogSystem.Error("certBase64: " + certBase64 + ". Cmnd, LinkCodeOrSerial: " + offlineSign.CMND_NUMBER + ", " + offlineSign.PCA_SERIAL);
                }
                if (certificate == null)
                {
                    sqls.Add(String.Format("UPDATE EMR_OFFLINE_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", offlineSign.ID));
                    sqls.Add(String.Format("UPDATE EMR_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", sign.ID));
                    LogSystem.Info("Certificate base64 is invalid. Update SIGN_STT_ID is failed. OfflineSignId: " + offlineSign.ID);
                    return false;
                }

                MemoryStream streamResult = new MemoryStream();
                string message = null;
                SignPdfFile signPdf = new SignPdfFile();
                string fullFileName = "";
                bool signError = false;
                switch (doc.DOCUMENT_FILE_TYPE)
                {
                    case Constant.DOCUMENT_FILE_TYPE_XML:
                        XmlConfig xmlConfig = new XmlConfig();
                        xmlConfig.Reason = offlineSign.DESCRIPTION;
                        byte[] xmlResult = null;
                        if (!signPdf.SignXml(certificate, signStream.ToArray(), ref xmlResult, xmlConfig, GetHSMResponseData, ref message, null))
                        {
                            signError = true;
                        }
                        streamResult = new MemoryStream(xmlResult);
                        break;
                    case Constant.DOCUMENT_FILE_TYPE_JSON:
                        string tempFileJson = ProcessFile.GenerateTempFileWithin();
                        fullFileName = tempFileJson.Replace(".pdf", ".json");
                        using (var fileStream = new FileStream(fullFileName, FileMode.OpenOrCreate, FileAccess.Write))
                        {
                            signStream.CopyTo(fileStream);
                        }

                        if (!signPdf.SignJson(certificate, fullFileName, streamResult, offlineSign.DESCRIPTION, null, displayConfig, GetHSMResponseData, ref message, null))
                        {
                            signError = true;
                        }
                        break;
                    case Constant.DOCUMENT_FILE_TYPE_PDF:
                    default:
                        if (!signPdf.SignPDF(certificate, signStream, streamResult, offlineSign.DESCRIPTION, null, timestampConfig, displayConfig, GetHSMResponseData, ref message))
                        {
                            signError = true;
                        }
                        break;
                }

                if (File.Exists(fullFileName))
                {
                    File.Delete(fullFileName);
                }

                if (signError)
                {
                    sqls.Add(String.Format("UPDATE EMR_OFFLINE_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", offlineSign.ID));
                    sqls.Add(String.Format("UPDATE EMR_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", sign.ID));
                    LogSystem.Info("Sign file is failed. Update SIGN_STT_ID is failed. OfflineSignId: " + offlineSign.ID);
                    return false;
                }

                MemoryStream verStream = new MemoryStream();
                streamResult.Position = 0;
                streamResult.CopyTo(verStream);
                EMR_TREATMENT treatment = new GetTreatmentBusiness().Get<EMR_TREATMENT>(doc.TREATMENT_CODE);
                if (!this.ProcessVersion(doc, treatment, verStream, ref newVersion))
                {
                    sqls.Add(String.Format("UPDATE EMR_OFFLINE_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", offlineSign.ID));
                    sqls.Add(String.Format("UPDATE EMR_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", sign.ID));
                    LogSystem.Info("Process create Verion is failed. Update SIGN_STT_ID is failed. OfflineSignId: " + offlineSign.ID);
                    return false;
                }

                sqls.Add(String.Format("UPDATE EMR_OFFLINE_SIGN SET SIGN_STT_ID = 1 WHERE ID = {0}", offlineSign.ID));
                sqls.Add(String.Format("UPDATE EMR_SIGN SET ATTEMPT_NUMBER = 0 WHERE ID = {0}", sign.ID));
                sqls.Add(String.Format("UPDATE EMR_SIGN SET VERSION_ID = {0} WHERE SIGN_STT_ID = 2 AND DOCUMENT_ID = {1}", newVersion.ID, doc.ID));

                this.ProcessContent(treatment, doc, verStream);
                result = true;
            }
            catch (Exception ex)
            {
                sqls.Add(String.Format("UPDATE EMR_OFFLINE_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", offlineSign.ID));
                sqls.Add(String.Format("UPDATE EMR_SIGN SET SIGN_STT_ID = 3 WHERE ID = {0}", sign.ID));
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private void ProcessContent(EMR_TREATMENT treatment, Document doc, MemoryStream resultStream)
        {
            if (!String.IsNullOrWhiteSpace(doc.MERGE_CODE) && IsNotNull(resultStream) && resultStream.Length > 0)
            {
                Mapper.CreateMap<Document, EMR_DOCUMENT>();
                EMR_DOCUMENT document = Mapper.Map<EMR_DOCUMENT>(doc);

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

        private bool ProcessVersion(Document doc, EMR_TREATMENT treatment, MemoryStream resultStream, ref EMR_VERSION newVersion)
        {
            bool result = false;
            try
            {
                FileUploadInfo upInfo = null;
                try
                {
                    resultStream.Position = 0;
                    MemoryStream file = new MemoryStream();
                    resultStream.CopyTo(file);

                    Mapper.CreateMap<Document, EMR_DOCUMENT>();
                    EMR_DOCUMENT document = Mapper.Map<EMR_DOCUMENT>(doc);
                    string fileStoreLocation = Generator.DocumentSaveFolderGenerator.GetFolderName(treatment, document);
                    if (String.IsNullOrEmpty(fileStoreLocation)) fileStoreLocation = document.TREATMENT_CODE;
                    upInfo = Inventec.Fss.Client.FileUpload.UploadFile(Constant.APPLICATION_CODE, fileStoreLocation, file, Constant.VERSION_SIGN + ".pdf", false);
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(ex);
                }
                if (!IsNotNull(upInfo))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrDocument__LuuFileThatBai);
                    throw new Exception("Khong upload duoc file version len Fss");
                }

                EMR_VERSION version = new EMR_VERSION();
                version.DOCUMENT_ID = doc.ID;
                version.URL = upInfo.Url;

                this.emrVersionCreate = new DocumentBusinessObject(param).CreateBehavior<EMR_VERSION>(version);
                if (this.emrVersionCreate == null || !this.emrVersionCreate.Run())
                {
                    throw new Exception("Tao EMR_VERSION that bai");
                }
                result = true;
                newVersion = version;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private string GetHSMResponseData(string hashData, ref string errMessage)
        {
            try
            {
                ResponseData rs = this.signBkavProcessor.SignHash(hashData, this.serial, this.cmnd);
                if (rs == null || !rs.status)
                {
                    return null;
                }
                return rs.dataResponse;
            }
            catch (Exception ex)
            {
                errMessage = ex.Message;
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        internal void Rollback()
        {
            try
            {
                if (this.emrContentCreate != null) this.emrContentCreate.Rollback();
                if (this.emrVersionCreate != null) this.emrVersionCreate.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
