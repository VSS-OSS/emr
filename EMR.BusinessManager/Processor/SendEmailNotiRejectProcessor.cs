using EMR.ConfigManager;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.GetManager.GetSignerBO.EmrSigner.Ev;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Common.Mail;
using Inventec.Core;
using SDA.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EMR.BusinessManager.Processor
{
    class SendEmailNotiRejectProcessor : BusinessBase
    {
        internal SendEmailNotiRejectProcessor()
            : base()
        {

        }

        internal SendEmailNotiRejectProcessor(CommonParam param)
            : base(param)
        {

        }

        internal void Run(long documentId)
        {
            try
            {
                this.InitThreadSendEmail(documentId);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void InitThreadSendEmail(long documentId)
        {
            try
            {
                Thread thread = new Thread(new ParameterizedThreadStart(SendNotify));
                thread.Start(documentId);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SendNotify(object data)
        {
            try
            {
                if (!ConfigManager.EmrDocumentCFG.NOTIFY_NEXT_SIGNER)
                {
                    return;
                }
                if (data != null && data is long)
                {
                    long documentId = (long)data;

                    V_EMR_DOCUMENT document = null;
                    EMR_SIGNER reqSigner = null;
                    EMR_SIGN rejectSign = null;
                    if (!this.Check(documentId, ref document, ref reqSigner, ref rejectSign))
                    {
                        return;
                    }

                    this.ProcessSendMail(document, reqSigner, rejectSign);
                    this.ProcessNotify(document, rejectSign);

                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void ProcessNotify(V_EMR_DOCUMENT document, EMR_SIGN rejectSign)
        {
            try
            {
                if (ConfigManager.EmrDocumentCFG.NOTIFY_NEXT_SIGNER && !String.IsNullOrWhiteSpace(document.REQUEST_LOGINNAME))
                {
                    string username = String.IsNullOrWhiteSpace(rejectSign.USERNAME) ? "" : String.Format("({0})", rejectSign.USERNAME);
                    string loginname = rejectSign.LOGINNAME ?? "";

                    SDA_NOTIFY notify = new SDA_NOTIFY();
                    notify.CONTENT = String.Format(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrDocument__NoiDungThongBaoVanBanBiTuChoiKy), loginname, username, document.DOCUMENT_TYPE_NAME, document.DOCUMENT_CODE, document.DOCUMENT_NAME, document.VIR_PATIENT_NAME, document.TREATMENT_CODE);
                    notify.FROM_TIME = Inventec.Common.DateTime.Get.Now().Value;
                    notify.RECEIVER_LOGINNAME = document.REQUEST_LOGINNAME;
                    notify.TITLE = String.Format(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrDocument__TieuDeThongBaoVanBanBiTuChoiKy), document.DOCUMENT_CODE);

                    var rs = ApiConsumerManager.ApiConsumerWrapperStore.SdaConsumerWrapper.Post<SDA_NOTIFY>(true, "api/SdaNotify/Create", param, notify);
                    if (rs == null)
                    {
                        LogSystem.Warn("SendEmailNotiRejectProcessor. Send Create SdaNotify Failed.\n" + LogUtil.TraceData("Param", param));
                    }
                    else
                    {
                        LogSystem.Debug("SendEmailNotiRejectProcessor. Send Create SdaNotify Success.");
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void ProcessSendMail(V_EMR_DOCUMENT document, EMR_SIGNER reqSigner, EMR_SIGN rejectSign)
        {
            try
            {
                if (CommonCFG.EMAIL_ADDRESS == null || String.IsNullOrWhiteSpace(CommonCFG.EMAIL_ADDRESS.Email) || String.IsNullOrWhiteSpace(CommonCFG.EMAIL_ADDRESS.Password))
                {
                    LogSystem.Info("Khong cau hinh dia chi email gui thong bao van ban tu choi ky: \n" + LogUtil.TraceData("EmailAddress", CommonCFG.EMAIL_ADDRESS));
                    return;
                }
                if (!String.IsNullOrWhiteSpace(reqSigner.EMAIL))
                {

                    string username = String.IsNullOrWhiteSpace(rejectSign.USERNAME) ? "" : String.Format("({0})", rejectSign.USERNAME);
                    string loginname = rejectSign.LOGINNAME ?? "";

                    Mail mail = new Mail();
                    MailServerGmail serverGmail = new MailServerGmail();
                    serverGmail.User = CommonCFG.EMAIL_ADDRESS.Email;
                    serverGmail.Password = CommonCFG.EMAIL_ADDRESS.Password;
                    mail.SetTo(reqSigner.EMAIL);
                    mail.Body = String.Format(MessageUtil.GetMessage(LibraryMessage.Message.Enum.SendEmail__VanBanTuChoKy), loginname, username, document.DOCUMENT_TYPE_NAME, document.DOCUMENT_CODE, document.DOCUMENT_NAME);
                    mail.FromEmail = CommonCFG.EMAIL_ADDRESS.Email;
                    mail.FromName = MessageUtil.GetMessage(LibraryMessage.Message.Enum.SendEmail__FromName);
                    mail.IsBodyHtml = true;
                    mail.Subject = MessageUtil.GetMessage(LibraryMessage.Message.Enum.SendEmail__Subject_RejectDocument, document.DOCUMENT_CODE);
                    mail.SubjectEncoding = System.Text.Encoding.UTF8;
                    if (!mail.SendMail(serverGmail))
                    {
                        LogSystem.Warn(String.Format("Gui mail van ban tu cho ky that bai email: {0}, Loginname: {1}, DocumentCode: {2} ", reqSigner.EMAIL, reqSigner.LOGINNAME, document.DOCUMENT_CODE));
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private bool Check(long documentId, ref V_EMR_DOCUMENT document, ref EMR_SIGNER requestSigner, ref EMR_SIGN rejectSign)
        {
            bool valid = true;
            document = new GetManager.GetDocumentBO.GetDocumentBusiness().GetView<V_EMR_DOCUMENT>(documentId);

            if (document == null)
            {
                LogSystem.Warn("SendEmailNotiRejectProcessor. DocumentId is invalid: " + documentId);
                return false;
            }

            EmrSignFilterQuery filter = new EmrSignFilterQuery();
            filter.DOCUMENT_ID = documentId;
            filter.ORDER_DIRECTION = "ASC";
            filter.ORDER_FIELD = "NUM_ORDER";

            List<EMR_SIGN> listSign = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(filter);

            rejectSign = listSign != null ? listSign.FirstOrDefault(o => o.REJECT_TIME.HasValue) : null;

            if (!IsNotNull(rejectSign))
            {
                LogSystem.Info("SendEmailNotiRejectProcessor. Van ban chua bi tu choi ky. DocumentCode: " + document.DOCUMENT_CODE);
                return false;
            }
            if (!String.IsNullOrWhiteSpace(document.REQUEST_LOGINNAME))
            {
                EmrSignerFilterQuery signerFilter = new EmrSignerFilterQuery();
                signerFilter.LOGINNAME__EXACT = document.REQUEST_LOGINNAME;
                var signers = new GetManager.GetSignerBO.GetSignerBusiness().Get<List<EMR_SIGNER>>(signerFilter);
                requestSigner = signers != null ? signers.FirstOrDefault() : null;
                if (!IsNotNull(requestSigner))
                {
                    LogSystem.Warn("SendEmailNotiRejectProcessor. Khong tim thay signer theo req_loginname trong document: \n" + LogUtil.TraceData("document", document));
                    return false;
                }
            }
            return valid;
        }
    }
}
