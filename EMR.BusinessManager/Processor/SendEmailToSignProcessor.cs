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
    class SendEmailToSignProcessor : BusinessBase
    {
        internal SendEmailToSignProcessor()
            : base()
        {

        }

        internal SendEmailToSignProcessor(CommonParam param)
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
                Thread thread = new Thread(new ParameterizedThreadStart(SendEmail));
                thread.Start(documentId);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SendEmail(object data)
        {
            try
            {
                if (data != null && data is long)
                {
                    long documentId = (long)data;

                    V_EMR_DOCUMENT document = null;
                    List<EMR_SIGNER> signers = null;
                    List<EMR_SIGN> nextSigns = null;
                    if (!this.Check(documentId, ref document, ref signers, ref nextSigns))
                    {
                        return;
                    }

                    foreach (EMR_SIGN nextSign in nextSigns)
                    {
                        try
                        {
                            EMR_SIGNER signer = signers.FirstOrDefault(o => o.LOGINNAME == nextSign.LOGINNAME);
                            this.ProcessSendMail(document, signer, nextSign);
                            this.ProcessNotify(document, nextSign);
                        }
                        catch (Exception ex)
                        {
                            Inventec.Common.Logging.LogSystem.Error("Send Email, Notify that bai: \n" + LogUtil.TraceData("NextSign", nextSign), ex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void ProcessNotify(V_EMR_DOCUMENT document, EMR_SIGN nextSign)
        {
            try
            {
                if (ConfigManager.EmrDocumentCFG.NOTIFY_NEXT_SIGNER && !String.IsNullOrWhiteSpace(nextSign.LOGINNAME))
                {
                    string username = String.IsNullOrWhiteSpace(document.REQUEST_USERNAME) ? "" : String.Format("({0})", document.REQUEST_USERNAME);
                    string loginname = document.REQUEST_LOGINNAME ?? "";

                    SDA_NOTIFY notify = new SDA_NOTIFY();
                    notify.CONTENT = String.Format(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrDocument_NoiDungThongBaoVanBanChoKy), loginname, username, document.DOCUMENT_TYPE_NAME, document.DOCUMENT_CODE, document.DOCUMENT_NAME, document.VIR_PATIENT_NAME, document.TREATMENT_CODE);
                    notify.FROM_TIME = Inventec.Common.DateTime.Get.Now().Value;
                    notify.RECEIVER_LOGINNAME = nextSign.LOGINNAME;
                    notify.TITLE = String.Format(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrDocument_TieuDeThongBaoVanBanChoKy), document.TREATMENT_CODE);

                    var rs = ApiConsumerManager.ApiConsumerWrapperStore.SdaConsumerWrapper.Post<SDA_NOTIFY>(true, "api/SdaNotify/Create", param, notify);
                    if (rs == null)
                    {
                        LogSystem.Warn("SendEmailToSignProcessor. Send Create SdaNotify Failed.\n" + LogUtil.TraceData("Param", param));
                    }
                    else
                    {
                        LogSystem.Debug("SendEmailToSignProcessor. Send Create SdaNotify Success.");
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void ProcessSendMail(V_EMR_DOCUMENT document, EMR_SIGNER signer, EMR_SIGN nextSign)
        {
            try
            {
                if (CommonCFG.EMAIL_ADDRESS == null || String.IsNullOrWhiteSpace(CommonCFG.EMAIL_ADDRESS.Email) || String.IsNullOrWhiteSpace(CommonCFG.EMAIL_ADDRESS.Password))
                {
                    LogSystem.Info("Khong cau hinh dia chi email gui thong bao van ban trinh ky: \n" + LogUtil.TraceData("EmailAddress", CommonCFG.EMAIL_ADDRESS));
                    return;
                }
                if (!String.IsNullOrWhiteSpace(signer.EMAIL))
                {

                    string username = String.IsNullOrWhiteSpace(document.REQUEST_USERNAME) ? "" : String.Format("({0})", document.REQUEST_USERNAME);
                    string loginname = document.REQUEST_LOGINNAME ?? "";

                    string link = "";
                    if (!String.IsNullOrWhiteSpace(ConfigManager.CommonCFG.WEBSITE_ADDRESS))
                    {
                        link = String.Format("<br/>{0}: {1}", MessageUtil.GetMessage(LibraryMessage.Message.Enum.SendEmail__LinkKy), ConfigManager.CommonCFG.WEBSITE_ADDRESS);
                    }

                    Mail mail = new Mail();
                    MailServerGmail serverGmail = new MailServerGmail();
                    serverGmail.User = CommonCFG.EMAIL_ADDRESS.Email;
                    serverGmail.Password = CommonCFG.EMAIL_ADDRESS.Password;
                    mail.SetTo(signer.EMAIL);
                    mail.Body = String.Format(MessageUtil.GetMessage(LibraryMessage.Message.Enum.SendEmail__TrinhKyVanBan), loginname, username, document.DOCUMENT_TYPE_NAME, document.DOCUMENT_CODE, document.DOCUMENT_NAME, link);
                    mail.FromEmail = CommonCFG.EMAIL_ADDRESS.Email;
                    mail.FromName = MessageUtil.GetMessage(LibraryMessage.Message.Enum.SendEmail__FromName);
                    mail.IsBodyHtml = true;
                    mail.Subject = MessageUtil.GetMessage(LibraryMessage.Message.Enum.SendEmail__Subject);
                    mail.SubjectEncoding = System.Text.Encoding.UTF8;
                    if (!mail.SendMail(serverGmail))
                    {
                        LogSystem.Warn(String.Format("Gui mail van ban trinh ky email: {0}, Loginname: {1}, DocumentCode: {2} ", signer.EMAIL, nextSign.LOGINNAME, document.DOCUMENT_CODE));
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private bool Check(long documentId, ref V_EMR_DOCUMENT document, ref List<EMR_SIGNER> signers, ref List<EMR_SIGN> nextSigns)
        {
            bool valid = true;
            document = new GetManager.GetDocumentBO.GetDocumentBusiness().GetView<V_EMR_DOCUMENT>(documentId);

            if (document == null)
            {
                LogSystem.Warn("SendEmailToSignProcessor. DocumentId is invalid: " + documentId);
                return false;
            }

            EmrSignFilterQuery filter = new EmrSignFilterQuery();
            filter.DOCUMENT_ID = documentId;
            filter.ORDER_DIRECTION = "ASC";
            filter.ORDER_FIELD = "NUM_ORDER";

            List<EMR_SIGN> listSign = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(filter);
            if (listSign.Any(a => a.REJECT_TIME.HasValue))
            {
                LogSystem.Warn("SendEmailToSignProcessor. Van ban da bi tu choi ky. DocumentCode: " + document.DOCUMENT_CODE);
                return false;
            }

            nextSigns = listSign.Where(o => !o.SIGN_TIME.HasValue || (o.IS_SIGNING.HasValue && o.IS_SIGNING.Value == Constant.IS_TRUE)).ToList();
            if (document.IS_SIGN_PARALLEL != Constant.IS_TRUE)
            {
                nextSigns = IsNotNullOrEmpty(nextSigns) ? nextSigns.Take(1).ToList() : null;
            }

            if (!IsNotNullOrEmpty(nextSigns))
            {
                LogSystem.Info("SendEmailToSignProcessor. Van ban da duoc ky het. DocumentCode: " + document.DOCUMENT_CODE);
                return false;
            }

            if (document.IS_SIGN_PARALLEL != Constant.IS_TRUE && nextSigns[0].IS_SIGNING.HasValue && nextSigns[0].IS_SIGNING.Value == Constant.IS_TRUE)
            {
                LogSystem.Info("SendEmailToSignProcessor. Nguoi ky chua ky xong IS_SIGNING = 1. Khong can gui lai mail");
                return false;
            }
            nextSigns = nextSigns.Where(o => !String.IsNullOrWhiteSpace(o.LOGINNAME)).ToList();
            if (!IsNotNullOrEmpty(nextSigns))
            {
                LogSystem.Warn("SendEmailToSignProcessor. Sign khong co loginname (co the la ky cua benh nhan hoac ky theo nghiep vu)");
                return false;
            }

            EmrSignerFilterQuery signerFilter = new EmrSignerFilterQuery();
            signerFilter.LOGINNAMEs = nextSigns.Select(s => s.LOGINNAME).ToList();
            signers = new GetManager.GetSignerBO.GetSignerBusiness().Get<List<EMR_SIGNER>>(signerFilter);
            if (!IsNotNullOrEmpty(signers))
            {
                LogSystem.Warn("SendEmailToSignProcessor. Khong tim thay signer theo loginname trong sign \n" + LogUtil.TraceData("nextSigns", nextSigns));
                return false;
            }
            return valid;
        }
    }
}
