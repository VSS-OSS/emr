using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.GetManager.GetSignerBO.EmrSigner.Ev;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EMR.BusinessManager.Processor
{
    enum SendType
    {
        TRINH_KY = 1,
        KY_DUYET = 2,
        TU_CHOI_KY = 3,
        TRINH_KY_VA_KY_DUYET = 4
    }

    class NotifyData
    {
        public long documentId { get; set; }
        public string SignedLoginname { get; set; }
        public string NextLoginname { get; set; }
        public string RejectLoginname { get; set; }
        public SendType sendType { get; set; }
    }

    class FireBaseNotificationProcessor : BusinessBase
    {
        internal FireBaseNotificationProcessor()
            : base()
        {

        }

        internal FireBaseNotificationProcessor(CommonParam param)
            : base(param)
        {

        }

        internal void Run(NotifyData data)
        {
            try
            {
                this.InitThreadSendNotify(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void InitThreadSendNotify(NotifyData data)
        {
            try
            {
                Thread thread = new Thread(new ParameterizedThreadStart(SendNotification));
                thread.Start(data);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SendNotification(object threadData)
        {
            try
            {
                NotifyData data = (NotifyData)threadData;
                V_EMR_DOCUMENT document = null;
                List<EMR_SIGNER> signers = null;
                List<EMR_SIGN> listSign = null;
                if (this.Check(data, ref document, ref signers, ref listSign))
                {
                    if (data.sendType == SendType.KY_DUYET)
                    {
                        this.ProcessKyDuyet(data, document, listSign);
                    }
                    else if (data.sendType == SendType.TRINH_KY)
                    {
                        this.ProcessTrinhKy(data, document, listSign, signers);
                    }
                    else if (data.sendType == SendType.TU_CHOI_KY)
                    {
                        this.ProcessTuChoiKy(data, document, listSign);
                    }
                    else if (data.sendType == SendType.TRINH_KY_VA_KY_DUYET)
                    {
                        this.ProcessKyDuyet(data, document, listSign);

                        this.ProcessTrinhKy(data, document, listSign, signers);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void ProcessKyDuyet(NotifyData data, V_EMR_DOCUMENT document, List<EMR_SIGN> listSign)
        {
            try
            {
                EMR_SIGN signed = null;
                if (!String.IsNullOrWhiteSpace(data.SignedLoginname))
                {
                    signed = listSign != null ? listSign.FirstOrDefault(o => o.LOGINNAME == data.SignedLoginname && o.SIGN_TIME.HasValue && o.IS_SIGNING != Constant.IS_TRUE) : null;
                }
                else
                {
                    signed = listSign != null ? listSign.Where(o => o.SIGN_TIME.HasValue && o.IS_SIGNING != Constant.IS_TRUE).OrderByDescending(o => o.SIGN_TIME.Value).FirstOrDefault() : null;
                }

                if (signed == null)
                {
                    LogSystem.Warn("FireBaseNotificationProcessor. Khong lay duoc sign da ky: \n" + LogUtil.TraceData("Data", data));
                    return;
                }

                if (String.IsNullOrWhiteSpace(document.REQUEST_LOGINNAME))
                {
                    LogSystem.Warn("FireBaseNotificationProcessor. Van ban khong co thong tin nguoi trinh ky: \n" + LogUtil.TraceData("Document", document));
                    return;
                }

                EmrNotifySDO notify = new EmrNotifySDO();
                notify.DocumentId = document.ID.ToString();
                notify.DocumentTypeName = document.DOCUMENT_TYPE_NAME;
                notify.Username = !String.IsNullOrWhiteSpace(signed.LOGINNAME) ? signed.USERNAME : signed.VIR_PATIENT_NAME;
                notify.NotifyType = Constant.NOTIFY_TYPE__KY_DUYET;

                string title = MessageUtil.GetMessage(LibraryMessage.Message.Enum.Common__TitleBenhAnDienTu);
                string body = MessageUtil.GetMessage(LibraryMessage.Message.Enum.Common__BodyVanBanKyDuyet, signed.USERNAME, (document.DOCUMENT_NAME ?? document.DOCUMENT_TYPE_NAME));

                this.SendNotify(document.REQUEST_LOGINNAME, title, body, notify);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void ProcessTrinhKy(NotifyData data, V_EMR_DOCUMENT document, List<EMR_SIGN> listSign, List<EMR_SIGNER> signers)
        {
            try
            {
                List<EMR_SIGN> unsigns = null;
                List<EMR_SIGNER> unsigners = null;
                if (!String.IsNullOrWhiteSpace(data.NextLoginname))
                {
                    unsigns = listSign != null ? listSign.Where(o => o.LOGINNAME == data.NextLoginname || !o.SIGN_TIME.HasValue).ToList() : null;
                }
                else
                {
                    unsigns = listSign != null ? listSign.Where(o => !o.SIGN_TIME.HasValue).ToList() : null;
                }
                if (document.IS_SIGN_PARALLEL != Constant.IS_TRUE)
                {
                    unsigns = unsigns != null ? unsigns.OrderBy(o => o.NUM_ORDER).Take(1).ToList() : null;
                }

                if (!IsNotNullOrEmpty(unsigns))
                {
                    LogSystem.Warn("FireBaseNotificationProcessor. Khong lay duoc sign cho ky: \n" + LogUtil.TraceData("Data", data));
                    return;
                }

                unsigners = signers != null ? signers.Where(o => unsigns.Any(a => a.LOGINNAME == o.LOGINNAME)).ToList() : null;
                if (!IsNotNullOrEmpty(unsigners))
                {
                    LogSystem.Warn("FireBaseNotificationProcessor. Khong lay duoc thong tin signer theo loginname: \n" + LogUtil.TraceData("Signs", unsigns));
                    return;
                }

                foreach (EMR_SIGNER signer in unsigners)
                {
                    try
                    {
                        EmrNotifySDO notify = new EmrNotifySDO();
                        notify.DocumentId = document.ID.ToString();
                        notify.DocumentTypeName = document.DOCUMENT_TYPE_NAME;
                        notify.Username = signer.USERNAME;
                        notify.NotifyType = Constant.NOTIFY_TYPE__TRINH_KY;

                        string title = MessageUtil.GetMessage(LibraryMessage.Message.Enum.Common__TitleBenhAnDienTu);
                        string body = MessageUtil.GetMessage(LibraryMessage.Message.Enum.Common__BodyVanBanTrinhKy, document.REQUEST_USERNAME, (document.DOCUMENT_NAME ?? document.DOCUMENT_TYPE_NAME));

                        this.SendNotify(signer.LOGINNAME, title, body, notify);
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(ex);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void ProcessTuChoiKy(NotifyData data, V_EMR_DOCUMENT document, List<EMR_SIGN> listSign)
        {
            try
            {
                EMR_SIGN rejecter = null;
                if (!String.IsNullOrWhiteSpace(data.RejectLoginname))
                {
                    rejecter = listSign != null ? listSign.FirstOrDefault(o => o.LOGINNAME == data.RejectLoginname && o.REJECT_TIME.HasValue) : null;
                }
                else
                {
                    rejecter = listSign != null ? listSign.Where(o => o.REJECT_TIME.HasValue).OrderByDescending(o => o.REJECT_TIME.Value).FirstOrDefault() : null;
                }

                if (rejecter == null)
                {
                    LogSystem.Warn("FireBaseNotificationProcessor. Khong lay duoc sign tu choi ky: \n" + LogUtil.TraceData("Data", data));
                    return;
                }

                if (String.IsNullOrWhiteSpace(document.REQUEST_LOGINNAME))
                {
                    LogSystem.Warn("FireBaseNotificationProcessor. Van ban khong co thong tin nguoi trinh ky: \n" + LogUtil.TraceData("Document", document));
                    return;
                }

                EmrNotifySDO notify = new EmrNotifySDO();
                notify.DocumentId = document.ID.ToString();
                notify.DocumentTypeName = document.DOCUMENT_TYPE_NAME;
                notify.Username = !String.IsNullOrWhiteSpace(rejecter.LOGINNAME) ? rejecter.USERNAME : rejecter.VIR_PATIENT_NAME;
                notify.NotifyType = Constant.NOTIFY_TYPE__TU_CHOI_KY;

                string title = MessageUtil.GetMessage(LibraryMessage.Message.Enum.Common__TitleBenhAnDienTu);
                string body = MessageUtil.GetMessage(LibraryMessage.Message.Enum.Common__BodyVanBanTuChoiKy, rejecter.USERNAME, (document.DOCUMENT_NAME ?? document.DOCUMENT_TYPE_NAME));

                this.SendNotify(document.REQUEST_LOGINNAME, title, body, notify);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void SendNotify(string loginname, string title, string body, EmrNotifySDO notify)
        {
            try
            {
                List<EMR_DEVICE> devices = DAOWorker.SqlDAO.GetSql<EMR_DEVICE>("SELECT * FROM EMR_DEVICE WHERE LOGINNAME = :param1", loginname);
                if (!IsNotNullOrEmpty(devices))
                {
                    LogSystem.Warn("FireBaseNotificationProcessor. Khong co device theo loginname: " + loginname);
                    return;
                }

                foreach (EMR_DEVICE device in devices)
                {
                    string msg = "";

                    if (device.DEVICE_TYPE == IMSys.DbConfig.EMR_RS.EMR_DEVICE.DEVICE_TYPE__ANDROID
                        || device.DEVICE_TYPE == IMSys.DbConfig.EMR_RS.EMR_DEVICE.DEVICE_TYPE__IOS)
                    {
                        msg = GetMessage(title, body, notify, device.TOKEN_DEVICE);
                    }
                    else
                    {
                        LogSystem.Warn("FireBaseNotificationProcessor. DeviceType invalid: \n" + LogUtil.TraceData("Device", device));
                        continue;
                    }
                    this.SendMessageToFirebaseV2(msg);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private async void SendMessageToFirebaseV2(string msg)
        {
            try
            {
                if (!String.IsNullOrWhiteSpace(EMR.ConfigManager.WebConfig.FIREBASE_URL) && !String.IsNullOrWhiteSpace(msg) && msg != "{}")
                {
                    using (var httpClient = new HttpClient())
                    {
                        string base64message = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(msg));

                        Inventec.Common.Logging.LogSystem.Info("SendMessageToFirebaseV2: " + base64message);
                        var responseMessage = await httpClient.PostAsJsonAsync(EMR.ConfigManager.WebConfig.FIREBASE_URL, base64message);
                        if (responseMessage.IsSuccessStatusCode)
                        {
                            string responseJson = await responseMessage.Content.ReadAsStringAsync();
                            LogSystem.Debug("FireBaseNotificationProcessor. ResponseData: " + responseJson + "____"
                           + Inventec.Common.Logging.LogUtil.TraceData("___message__", msg));
                        }
                        else
                        {
                            LogSystem.Error("FireBaseNotificationProcessor. Goi api gui notify cho firebase that bai. StatusCode: " + responseMessage.StatusCode + ".\n Notification: " + msg);
                        }
                    }
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Error("ERROR FIREBASE_URL:" + EMR.ConfigManager.WebConfig.FIREBASE_URL);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private string GetMessage(string title, string body, EmrNotifySDO notify, string deviceToken)
        {
            Dictionary<string, object> messageDic = new Dictionary<string, object>();
            Dictionary<string, string> notification = new Dictionary<string, string>();
            Dictionary<string, object> appMessageDic = new Dictionary<string, object>();

            notification.Add("title", title);
            notification.Add("body", body);

            appMessageDic.Add("notification", notification);
            appMessageDic.Add("data", notify);
            appMessageDic.Add("token", deviceToken);

            messageDic.Add("message", appMessageDic);

            return JsonConvert.SerializeObject(messageDic).ToString();
        }

        private async void SendMessageToFirebase(string message, EMR_DEVICE device)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", "Bearer " + EMR.ConfigManager.WebConfig.FIREBASE_FCM_KEY);

                    var content = new StringContent(message, Encoding.UTF8, "application/json");
                    LogSystem.Debug("FireBaseNotificationProcessor. ContentRequest: " + message);
                    var responseMessage = await httpClient.PostAsync(EMR.ConfigManager.WebConfig.FIREBASE_URL, content);


                    if (responseMessage.IsSuccessStatusCode)
                    {
                        string responseJson = await responseMessage.Content.ReadAsStringAsync();
                        LogSystem.Debug("FireBaseNotificationProcessor. ResponseData: " + responseJson + "____" + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => device), device)
                       + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => message), message));

                    }
                    else
                    {
                        LogSystem.Error("FireBaseNotificationProcessor. Goi api gui notify cho firebase that bai. StatusCode: " + responseMessage.StatusCode + ".\n Notification: " + message);
                    }
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private bool Check(NotifyData data, ref V_EMR_DOCUMENT document, ref List<EMR_SIGNER> signers, ref List<EMR_SIGN> listSign)
        {
            bool valid = true;

            if (String.IsNullOrWhiteSpace(EMR.ConfigManager.WebConfig.FIREBASE_URL) || String.IsNullOrWhiteSpace(EMR.ConfigManager.WebConfig.FIREBASE_FCM_KEY))
            {
                LogSystem.Warn("FireBaseNotificationProcessor. FIREBASE_URL or FIREBASE_FCM_KEY is null");
                return false;
            }

            document = new GetManager.GetDocumentBO.GetDocumentBusiness().GetView<V_EMR_DOCUMENT>(data.documentId);

            if (document == null)
            {
                LogSystem.Warn("FireBaseNotificationProcessor. DocumentId is invalid: " + data.documentId);
                return false;
            }

            EmrSignFilterQuery filter = new EmrSignFilterQuery();
            filter.DOCUMENT_ID = data.documentId;
            filter.ORDER_DIRECTION = "ASC";
            filter.ORDER_FIELD = "NUM_ORDER";

            listSign = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(filter);

            List<string> loginnames = listSign.Where(o => !String.IsNullOrWhiteSpace(o.LOGINNAME)).Select(s => s.LOGINNAME).ToList();
            if (IsNotNullOrEmpty(loginnames) && (data.sendType == SendType.TRINH_KY_VA_KY_DUYET || data.sendType == SendType.TRINH_KY))
            {
                EmrSignerFilterQuery signerFilter = new EmrSignerFilterQuery();
                signerFilter.LOGINNAMEs = loginnames;
                signers = new GetManager.GetSignerBO.GetSignerBusiness().Get<List<EMR_SIGNER>>(signerFilter);
            }
            return valid;
        }

        private static string GetAndroidMessage(string title, string body, EmrNotifySDO data, string tokenDevice)
        {
            Dictionary<string, object> notification = new Dictionary<string, object>();
            Dictionary<string, object> appMessageDic = new Dictionary<string, object>();

            notification.Add("title", title);
            notification.Add("body", body);

            appMessageDic.Add("notification", notification);
            appMessageDic.Add("data", data);
            appMessageDic.Add("to", tokenDevice);

            return JsonConvert.SerializeObject(appMessageDic).ToString();
        }

        public static string GetIosMessage(string title, string body, EmrNotifySDO data, string tokenDevice)
        {
            Dictionary<string, object> notification = new Dictionary<string, object>();
            Dictionary<string, object> appMessageDic = new Dictionary<string, object>();

            notification.Add("title", title);
            notification.Add("body", body);
            notification.Add("sound", "adcmover_notify_sound.m4r");
            notification.Add("mutable_content", true);
            notification.Add("badge", 1);

            appMessageDic.Add("priority", "high");
            appMessageDic.Add("notification", notification);
            appMessageDic.Add("data", data);
            appMessageDic.Add("to", tokenDevice);

            return JsonConvert.SerializeObject(appMessageDic).ToString();
        }
    }
}
