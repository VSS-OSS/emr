using AutoMapper;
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
using EMR.GetManager.GetDocumentBO.EmrDocumentContent.Ev;
using EMR.SDO;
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

namespace EMR.BusinessManager.DocumentBO.EmrSign.SignPdf
{
    class EmrSignUsbPdfBehaviorSDO : BusinessBase, IExecute
    {
        private EmrSignUsbSDO entity;
        private EMR_SIGN recentSign;
        private EMR_VERSION recentVersion;

        private IExecute emrSignUpdate;
        private IExecute emrVersionCreate;
        private IExecute emrContentCreate;
        private IExecute emrContentDelete;

        private SendEmailToSignProcessor sendEmailProcessor;
        private FireBaseNotificationProcessor notificationProcessor;

        internal EmrSignUsbPdfBehaviorSDO(EmrSignUsbSDO data)
            : base()
        {
            this.Init(data);
        }

        internal EmrSignUsbPdfBehaviorSDO(CommonParam param, EmrSignUsbSDO data)
            : base(param)
        {
            this.Init(data);
        }

        private void Init(EmrSignUsbSDO data)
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
                bool valid = true;
                EMR_DOCUMENT document = null;
                EMR_SIGN raw = null;
                EMR_SIGNER signer = null;
                EMR_TREATMENT treatment = null;
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();

                valid = valid && IsNotNull(this.entity);
                valid = valid && !String.IsNullOrWhiteSpace(this.entity.Base64FileData);
                valid = valid && EmrDocumentCheckVerifyId.Verify(param, this.entity.EmrDocumentId, ref document);
                valid = valid && EmrSignCheckVerifyId.Verify(param, this.entity.EmrSignId, ref raw);
                valid = valid && EmrDocumentCheckVerifyIsUnlock.Verify(param, document);
                valid = valid && EmrSignCheckVerifyIsUnlock.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyLoginname.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsUnSigned.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyIsNoReject.Verify(param, raw);
                valid = valid && EmrSignCheckVerifyNumOrderSign.Verify(param, document, raw);
                valid = valid && EmrDocumentCheckVerifyIsNotFailed.Verify(param, document);
                valid = valid && EmrDocumentCheckVerifyIsNoWaiting.Verify(param, document);
                if (document.TREATMENT_ID.HasValue)
                {
                    valid = valid && EmrTreatmentCheckVerifyId.Verify(param, document.TREATMENT_ID.Value, ref treatment);
                    valid = valid && EmrTreatmentCheckVerifyHasStoreWithKeyConfig.Verify(param, treatment, document.DOCUMENT_TYPE_ID);
                    valid = valid && EmrTreatmentCheckVerifyApprovalSign.Verify(param, treatment);
                    valid = valid && EmrTreatmentCheckVerifyApprovalStore.Verify(param, treatment);
                }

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
                    Mapper.CreateMap<EMR_SIGN, EMR_SIGN>();
                    EMR_SIGN before = Mapper.Map<EMR_SIGN>(raw);
                    this.ProcessVersion(treatment, document);
                    this.ProcessSign(signer, raw, before, document);
                    this.UpdateDocument(document);
                    this.ProcessContent(treatment, document);
                    result = true;
                    this.SendEmail(document);
                    this.SendNotification(document, raw);
                    this.SyncIntegrate(document);
                    this.DeleteVersion(this.recentVersion);
                    //gửi lên cloud
                    new Sync.EmrCloud.DocumentCreate().Run(document);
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

        private void ProcessContent(EMR_TREATMENT treatment, EMR_DOCUMENT document)
        {
            if (!String.IsNullOrWhiteSpace(document.MERGE_CODE) && IsNotNull(this.entity) && !String.IsNullOrWhiteSpace(this.entity.Base64FileData))
            {
                List<EMR_DOCUMENT_CONTENT> contentCreate = new List<EMR_DOCUMENT_CONTENT>();
                List<EMR_DOCUMENT_CONTENT> contentDelete = new List<EMR_DOCUMENT_CONTENT>();

                MemoryStream stream = ConvertUtil.Base64ToStream(this.entity.Base64FileData);
                EmrDocumentContent.EmrDocumentContentUtil.ProcessContentEdit(treatment, document, stream, ref contentCreate, ref contentDelete);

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

        private void ProcessVersion(EMR_TREATMENT treatment, EMR_DOCUMENT document)
        {
            List<FileHolder> fileHolders = new List<FileHolder>();

            //sửa lại chỉ lưu 1 văn bản
            if (!String.IsNullOrWhiteSpace(this.entity.Base64FileData))
            {
                MemoryStream signStream = ConvertUtil.Base64ToStream(this.entity.Base64FileData);
                signStream.Position = 0;

                FileHolder signFile = new FileHolder(signStream, Constant.VERSION_SIGN + "." + (document.DOCUMENT_FILE_TYPE ?? "pdf").ToLower());
                fileHolders.Add(signFile);

                if (!String.IsNullOrWhiteSpace(this.entity.Base64FileDataJson))
                {
                    MemoryStream signStreamJson = ConvertUtil.Base64ToStream(this.entity.Base64FileDataJson);
                    signStreamJson.Position = 0;
                    FileHolder signFileJson = new FileHolder(signStreamJson, Constant.VERSION_SIGN_JSON + ".json");
                    fileHolders.Add(signFileJson);
                }

                if (!String.IsNullOrWhiteSpace(this.entity.Base64FileDataXml))
                {
                    MemoryStream signStreamXml = ConvertUtil.Base64ToStream(this.entity.Base64FileDataXml);
                    signStreamXml.Position = 0;
                    FileHolder signFileXml = new FileHolder(signStreamXml, Constant.VERSION_SIGN_XML + ".xml");
                    fileHolders.Add(signFileXml);
                }
            }

            List<FileUploadInfo> upInfos = null;
            try
            {
                string fileStoreLocation = fileStoreLocation = Generator.DocumentSaveFolderGenerator.GetFolderName(treatment, document);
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

        private void ProcessSign(EMR_SIGNER signer, EMR_SIGN raw, EMR_SIGN before, EMR_DOCUMENT document)
        {
            if (signer != null)
            {
                raw.LOGINNAME = signer.LOGINNAME;
                raw.DEPARTMENT_CODE = signer.DEPARTMENT_CODE;
                raw.DEPARTMENT_NAME = signer.DEPARTMENT_NAME;
                raw.PCA_SERIAL = signer.PCA_SERIAL;
                raw.TITLE = signer.TITLE;
                raw.USERNAME = signer.USERNAME;
            }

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
