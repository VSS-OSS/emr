using EMR.ConfigManager;
using EMR.DAO.Base;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDocumentBO.EmrSign.Ev;
using EMR.TDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;

namespace EMR.BusinessManager.Sync.Integrate
{
    /// <summary>
    /// Báo cho hệ thống của bệnh viện khi tới lượt bệnh nhân/người nhà ký một văn bản, để bệnh viện gửi thông báo
    /// (mã bệnh nhân, nội dung, REF_LINK) cho bệnh nhân. Bật bằng khóa EMR.INTERGRATE.API_ADDRESS.NOTIFY_PATIENT_SIGN.
    /// "Tới lượt" theo đúng quy tắc của EmrSignCheckVerifyNumOrderSign: ký song song thì luôn tới lượt;
    /// ký tuần tự thì mọi lượt có NUM_ORDER nhỏ hơn đã ký xong.
    /// </summary>
    class PatientSignNotifyProcessor : BusinessBase
    {
        private const int HTTP_TIMEOUT_SECONDS = 30;
        private const int SEND_ATTEMPTS = 3;
        private const int RETRY_DELAY_MILLISECONDS = 10000;
        private static readonly TimeSpan NOTIFIED_KEEP_TIME = TimeSpan.FromDays(1);

        // EMR_SIGN.ID đã báo trong tiến trình hiện tại, chống gửi trùng khi nhiều nghiệp vụ cùng kích hoạt cho một văn bản
        // (ký song song: mỗi lượt ký của nhân viên đều gọi lại). Khởi động lại EMR thì có thể báo lại một lần;
        // bệnh viện chống trùng thêm theo EmrSignId.
        private static readonly ConcurrentDictionary<long, DateTime> notifiedSigns = new ConcurrentDictionary<long, DateTime>();

        internal PatientSignNotifyProcessor()
            : base()
        {

        }

        internal PatientSignNotifyProcessor(CommonParam param)
            : base(param)
        {

        }

        internal void InitThread(long documentId)
        {
            try
            {
                if (!IsNotNullOrEmpty(CommonCFG.NOTIFY_PATIENT_SIGN_ADDRESSES))
                {
                    return;
                }
                Thread thread = new Thread(new ParameterizedThreadStart(Run));
                thread.Start(documentId);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void Run(object data)
        {
            try
            {
                long documentId = (long)data;
                List<string> addresses = CommonCFG.NOTIFY_PATIENT_SIGN_ADDRESSES;
                if (!IsNotNullOrEmpty(addresses))
                {
                    return;
                }

                V_EMR_DOCUMENT document = DAOWorker.SqlDAO.GetSqlSingle<V_EMR_DOCUMENT>("SELECT * FROM V_EMR_DOCUMENT WHERE ID = :param1", documentId);
                if (!IsWaitingSign(document))
                {
                    return;
                }

                EmrSignFilterQuery filter = new EmrSignFilterQuery();
                filter.DOCUMENT_ID = documentId;
                List<EMR_SIGN> signs = new GetManager.GetDocumentBO.GetDocumentBusiness().Get<List<EMR_SIGN>>(filter);
                List<EMR_SIGN> dueSigns = GetDuePatientSigns(document, signs);
                if (!IsNotNullOrEmpty(dueSigns))
                {
                    return;
                }

                this.RemoveExpired();
                foreach (EMR_SIGN sign in dueSigns)
                {
                    if (!notifiedSigns.TryAdd(sign.ID, DateTime.Now))
                    {
                        continue;
                    }

                    PatientSignNotifyTDO tdo = this.MakeData(document, sign);
                    bool sent = false;
                    foreach (string address in addresses)
                    {
                        sent = this.SendWithRetry(address, tdo) || sent;
                    }
                    if (!sent)
                    {
                        // Không gửi được tới địa chỉ nào: bỏ đánh dấu để lần kích hoạt sau gửi lại.
                        DateTime ignore;
                        notifiedSigns.TryRemove(sign.ID, out ignore);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private static bool IsWaitingSign(V_EMR_DOCUMENT document)
        {
            return document != null
                && document.IS_DELETE != Constant.IS_TRUE
                && document.IS_ACTIVE == IMSys.DbConfig.EMR_RS.COMMON.IS_ACTIVE__TRUE
                && String.IsNullOrWhiteSpace(document.REJECTER)
                && !document.REJECT_TIME.HasValue
                && String.IsNullOrWhiteSpace(document.CANCEL_LOGINNAME)
                && document.IS_OUTSIDE_TREATMENT != Constant.IS_TRUE;
        }

        private static List<EMR_SIGN> GetDuePatientSigns(V_EMR_DOCUMENT document, List<EMR_SIGN> signs)
        {
            List<EMR_SIGN> result = new List<EMR_SIGN>();
            List<EMR_SIGN> actives = signs != null ? signs.Where(o => o.IS_DELETE != Constant.IS_TRUE).ToList() : null;
            if (actives == null || actives.Count <= 0 || actives.Exists(e => e.REJECT_TIME.HasValue))
            {
                return result;
            }

            foreach (EMR_SIGN sign in actives.Where(o => IsPatientSign(o) && IsWaitingPatient(o)).OrderBy(o => o.NUM_ORDER))
            {
                if (document.IS_SIGN_PARALLEL == Constant.IS_TRUE
                    || !actives.Exists(e => e.NUM_ORDER < sign.NUM_ORDER && IsUnsigned(e)))
                {
                    result.Add(sign);
                }
            }
            return result;
        }

        // Lượt của bệnh nhân/người nhà: không có tài khoản, không theo vai trò, có mã bệnh nhân.
        private static bool IsPatientSign(EMR_SIGN sign)
        {
            return String.IsNullOrWhiteSpace(sign.LOGINNAME) && !sign.FLOW_ID.HasValue && !String.IsNullOrWhiteSpace(sign.PATIENT_CODE);
        }

        // Bệnh nhân chưa thao tác gì trên lượt này (chưa ký, chưa chờ ký offline, chưa từ chối).
        private static bool IsWaitingPatient(EMR_SIGN sign)
        {
            return !sign.VERSION_ID.HasValue && !sign.SIGN_TIME.HasValue && sign.IS_SIGNING != Constant.IS_TRUE && !sign.REJECT_TIME.HasValue;
        }

        // Cùng tiêu chí "chưa ký" với EmrSignCheckVerifyNumOrderSign.
        private static bool IsUnsigned(EMR_SIGN sign)
        {
            return !sign.VERSION_ID.HasValue || sign.IS_SIGNING == Constant.IS_TRUE;
        }

        private PatientSignNotifyTDO MakeData(V_EMR_DOCUMENT document, EMR_SIGN sign)
        {
            PatientSignNotifyTDO tdo = new PatientSignNotifyTDO();
            tdo.PatientCode = sign.PATIENT_CODE;
            tdo.PatientName = !String.IsNullOrWhiteSpace(sign.VIR_PATIENT_NAME) ? sign.VIR_PATIENT_NAME : document.VIR_PATIENT_NAME;
            tdo.TreatmentCode = document.TREATMENT_CODE;
            tdo.DepartmentName = document.CURRENT_DEPARTMENT_NAME;
            tdo.DocumentId = document.ID;
            tdo.DocumentCode = document.DOCUMENT_CODE;
            tdo.DocumentName = !String.IsNullOrWhiteSpace(document.DOCUMENT_NAME) ? document.DOCUMENT_NAME : document.DOCUMENT_TYPE_NAME;
            tdo.DocumentTypeCode = document.DOCUMENT_TYPE_CODE;
            tdo.DocumentTypeName = document.DOCUMENT_TYPE_NAME;
            tdo.HisCode = document.HIS_CODE;
            tdo.DocumentTime = document.DOCUMENT_TIME;
            tdo.RequestLoginname = document.REQUEST_LOGINNAME;
            tdo.RequestUsername = document.REQUEST_USERNAME;
            tdo.EmrSignId = sign.ID;
            tdo.NumOrder = sign.NUM_ORDER;
            tdo.SignDescription = !String.IsNullOrWhiteSpace(sign.DESCRIPTION) ? sign.DESCRIPTION.Trim() : null;
            tdo.Content = MakeContent(tdo);
            tdo.RefLink = MakeRefLink(CommonCFG.NOTIFY_PATIENT_SIGN_REF_LINK_FORMAT, document, sign);
            tdo.NotifyTime = Convert.ToInt64(DateTime.Now.ToString("yyyyMMddHHmmss"));
            return tdo;
        }

        private static string MakeContent(PatientSignNotifyTDO tdo)
        {
            string content = MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__ThongBaoBenhNhanKy, tdo.PatientName ?? "", tdo.DocumentName ?? "", tdo.TreatmentCode ?? "");
            if (!String.IsNullOrWhiteSpace(tdo.SignDescription))
            {
                content = String.Format("{0} {1}", content, MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__ThongBaoBenhNhanKyGhiChu, tdo.SignDescription));
            }
            return content;
        }

        /// <summary>
        /// Thay các tham số trong mẫu REF_LINK: {DOCUMENT_ID}, {DOCUMENT_CODE}, {EMR_SIGN_ID}, {PATIENT_CODE}, {TREATMENT_CODE}, {HIS_CODE}.
        /// </summary>
        private static string MakeRefLink(string format, V_EMR_DOCUMENT document, EMR_SIGN sign)
        {
            if (String.IsNullOrWhiteSpace(format))
            {
                return null;
            }
            return format.Trim()
                .Replace("{DOCUMENT_ID}", document.ID.ToString())
                .Replace("{DOCUMENT_CODE}", Escape(document.DOCUMENT_CODE))
                .Replace("{EMR_SIGN_ID}", sign.ID.ToString())
                .Replace("{PATIENT_CODE}", Escape(sign.PATIENT_CODE))
                .Replace("{TREATMENT_CODE}", Escape(document.TREATMENT_CODE))
                .Replace("{HIS_CODE}", Escape(document.HIS_CODE));
        }

        private static string Escape(string value)
        {
            return Uri.EscapeDataString(value ?? "");
        }

        // Chạy trong luồng nền nên chờ giữa các lần gửi không ảnh hưởng nghiệp vụ ký.
        private bool SendWithRetry(string address, PatientSignNotifyTDO tdo)
        {
            for (int attempt = 1; attempt <= SEND_ATTEMPTS; attempt++)
            {
                if (this.Send(address, tdo))
                {
                    return true;
                }
                if (attempt < SEND_ATTEMPTS)
                {
                    Thread.Sleep(RETRY_DELAY_MILLISECONDS);
                }
            }
            LogSystem.Error(String.Format("PatientSignNotify. Gui that bai sau {0} lan. Address: {1}. DocumentCode: {2}. EmrSignId: {3}", SEND_ATTEMPTS, address, tdo.DocumentCode, tdo.EmrSignId));
            return false;
        }

        private bool Send(string address, PatientSignNotifyTDO tdo)
        {
            ApiTDO<PatientSignNotifyTDO> apiData = new ApiTDO<PatientSignNotifyTDO> { ApiData = tdo };
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(HTTP_TIMEOUT_SECONDS);
                    HttpResponseMessage resp = client.PostAsJsonAsync(address, apiData).Result;
                    string responseData = resp.Content != null ? resp.Content.ReadAsStringAsync().Result : null;
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Warn(String.Format("PatientSignNotify. Loi khi goi API: {0}. StatusCode: {1}. Input: {2}. Response: {3}", address, (int)resp.StatusCode, JsonConvert.SerializeObject(apiData), responseData));
                        return false;
                    }
                    LogSystem.Info(String.Format("PatientSignNotify. Da bao benh nhan ky. Address: {0}. DocumentCode: {1}. EmrSignId: {2}. PatientCode: {3}. Response: {4}", address, tdo.DocumentCode, tdo.EmrSignId, tdo.PatientCode, responseData));
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(String.Format("PatientSignNotify. Exception khi goi API: {0}. Input: {1}", address, JsonConvert.SerializeObject(apiData)), ex);
                return false;
            }
        }

        private void RemoveExpired()
        {
            try
            {
                DateTime limit = DateTime.Now - NOTIFIED_KEEP_TIME;
                foreach (KeyValuePair<long, DateTime> item in notifiedSigns.Where(o => o.Value < limit).ToList())
                {
                    DateTime ignore;
                    notifiedSigns.TryRemove(item.Key, out ignore);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
