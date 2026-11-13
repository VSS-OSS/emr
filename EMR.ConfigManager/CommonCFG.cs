using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.ConfigManager
{
    public class CommonCFG
    {
        private const string CONFIG_KEY__EMR_WEBSITE_ADDRESS = "EMR.WEBSITE_ADDRESS";
        private const string CONFIG_KEY__IS_USING_OFFLINE_SIGN = "EMR.IS_USING_OFFLINE_SIGN";
        private const string CONFIG_KEY__OFFLINE_SIGN_MAX_NUMBER = "EMR.OFFLINE_SIGN.MAX_NUMBER_RE_SIGN";
        private const string CONFIG_KEY__SIGNING_CONNETION_TIME_OUT = "EMR.SIGNING_SYSTEM_CONNECTION_TIME_OUT";
        private const string CONFIG_KEY__EMAIL_ADDRESS = "EMR.SEND_EMAIL.ADDRESS";
        private const string CONFIG_KEY__PLACE_SIGN_OPTION = "EMR.EMR_SIGN.PLACE_SIGN_OPTION";
        private const string CONFIG_KEY__SYNC_INTEGRATE_DOC_STATUS = "EMR.INTERGRATE.API_ADDRESS.NOTIFY_DOCUMENT_STATUS";
        private const string CONFIG_KEY__NOTIFY_PATIENT_SIGN_ADDRESS = "EMR.INTERGRATE.API_ADDRESS.NOTIFY_PATIENT_SIGN";
        private const string CONFIG_KEY__NOTIFY_PATIENT_SIGN_REF_LINK_FORMAT = "EMR.INTERGRATE.NOTIFY_PATIENT_SIGN.REF_LINK_FORMAT";
        private const string CONFIG_KEY__APPROVAL_SIGN__LOCATION = "EMR.EMR_TREATMENT.APPROVAL_SIGN.LOCATION";
        private const string CONFIG_KEY__OFFLINE_SIGN__DAY_NUMBER = "EMR.OFFLINE_SIGN.DAY_NUMBER";
        private const string CONFIG_KEY__DOCUMENT__SAVE_FOLDER_FORMAT = "EMR.DOCUMENT.SAVE_FOLDER_FORMAT";
        private const string CONFIG_KEY__EMR_CLOUD_CONNECTION_INFO = "EMR.CLOUD.CONNECTION_INFO";

        private static string websiteAddress = null;
        public static string WEBSITE_ADDRESS
        {
            get
            {
                if (String.IsNullOrWhiteSpace(websiteAddress))
                {
                    websiteAddress = ConfigUtil.GetStrConfig(CONFIG_KEY__EMR_WEBSITE_ADDRESS);
                }
                return websiteAddress;
            }
        }

        private static bool? usingOfflineSign;
        public static bool USING_OFFLINE_SIGN
        {
            get
            {
                if (!usingOfflineSign.HasValue)
                {
                    usingOfflineSign = ConfigUtil.GetIntConfig(CONFIG_KEY__IS_USING_OFFLINE_SIGN) == 1;
                }
                return usingOfflineSign.Value;
            }
        }

        private static int? reSignMaxNumber;
        public static int RE_SIGN_MAX_NUMBER
        {
            get
            {
                if (!reSignMaxNumber.HasValue)
                {
                    reSignMaxNumber = ConfigUtil.GetIntConfig(CONFIG_KEY__OFFLINE_SIGN_MAX_NUMBER);
                }
                return reSignMaxNumber.Value;
            }
        }

        private static int? systemConnectionTimeout;
        public static int SYSTEM_CONNECTION_TIME_OUT
        {
            get
            {
                if (!systemConnectionTimeout.HasValue)
                {
                    systemConnectionTimeout = ConfigUtil.GetIntConfig(CONFIG_KEY__SIGNING_CONNETION_TIME_OUT);
                }
                return systemConnectionTimeout.Value;
            }
        }

        private static int? placeSignOption;
        public static int PLACE_SIGN_OPTION
        {
            get
            {
                if (!placeSignOption.HasValue)
                {
                    placeSignOption = ConfigUtil.GetIntConfig(CONFIG_KEY__PLACE_SIGN_OPTION);
                }
                return placeSignOption.Value;
            }
        }

        private static EmailAddress emailAddress;
        public static EmailAddress EMAIL_ADDRESS
        {
            get
            {
                if (emailAddress == null)
                {
                    emailAddress = ParseEmailAddress(CONFIG_KEY__EMAIL_ADDRESS);
                }
                return emailAddress;
            }
        }

        private static EmailAddress ParseEmailAddress(string code)
        {
            try
            {
                EmailAddress result = new EmailAddress();
                string data = ConfigUtil.GetStrConfig(code);
                if (!string.IsNullOrWhiteSpace(data))
                {
                    result = Newtonsoft.Json.JsonConvert.DeserializeObject<EmailAddress>(data);
                }
                return result;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return new EmailAddress();
            }
        }

        private static List<string> integrateAddresses = null;
        public static List<string> SYNC_INTEGRATE_ADDRESSES
        {
            get
            {
                if (integrateAddresses == null)
                {
                    integrateAddresses = ParseIntegrateAddress(CONFIG_KEY__SYNC_INTEGRATE_DOC_STATUS);
                }
                return integrateAddresses;
            }
        }

        private static List<string> notifyPatientSignAddresses = null;
        /// <summary>
        /// Địa chỉ API của bệnh viện nhận thông báo "tới lượt bệnh nhân/người nhà ký" (ngăn cách bằng "|"). Trống = tắt.
        /// </summary>
        public static List<string> NOTIFY_PATIENT_SIGN_ADDRESSES
        {
            get
            {
                if (notifyPatientSignAddresses == null)
                {
                    notifyPatientSignAddresses = ParseIntegrateAddress(CONFIG_KEY__NOTIFY_PATIENT_SIGN_ADDRESS);
                }
                return notifyPatientSignAddresses;
            }
        }

        private static string notifyPatientSignRefLinkFormat = null;
        /// <summary>
        /// Mẫu REF_LINK gửi kèm thông báo bệnh nhân ký, ví dụ https://ky.benhvien.vn/ky?doc={DOCUMENT_ID}&amp;sign={EMR_SIGN_ID}.
        /// Trống = không gửi link (bệnh viện tự dựng từ DocumentId/EmrSignId).
        /// </summary>
        public static string NOTIFY_PATIENT_SIGN_REF_LINK_FORMAT
        {
            get
            {
                if (notifyPatientSignRefLinkFormat == null)
                {
                    notifyPatientSignRefLinkFormat = ConfigUtil.GetStrConfig(CONFIG_KEY__NOTIFY_PATIENT_SIGN_REF_LINK_FORMAT) ?? "";
                }
                return notifyPatientSignRefLinkFormat;
            }
        }

        private static List<string> ParseIntegrateAddress(string key)
        {
            List<string> result = new List<string>();
            try
            {
                var value = ConfigUtil.GetStrConfig(key);
                if (!String.IsNullOrWhiteSpace(value))
                {
                    result = value.Split('|').Where(x => !String.IsNullOrWhiteSpace(x.Trim())).Select(s => s.Trim()).ToList();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = new List<string>();
            }
            return result;
        }

        private static ApprovalSignPoint approvalSignPoint;
        public static ApprovalSignPoint APPROVAL_SIGN_POINT
        {
            get
            {
                if (approvalSignPoint == null)
                {
                    approvalSignPoint = ParseApprovalSignPoint(CONFIG_KEY__APPROVAL_SIGN__LOCATION);
                }
                return approvalSignPoint;
            }
        }

        private static ApprovalSignPoint ParseApprovalSignPoint(string key)
        {
            ApprovalSignPoint result = new ApprovalSignPoint();
            try
            {
                var value = ConfigUtil.GetStrConfig(key);
                if (!String.IsNullOrWhiteSpace(value))
                {
                    string[] split = value.Split(';');
                    if (split.Length >= 2)
                    {
                        float pointX = 0;
                        if (float.TryParse(split[0], out pointX))
                        {
                            result.CoorXRectangle = pointX;
                        }

                        float pointY = 0;
                        if (float.TryParse(split[1], out pointY))
                        {
                            result.CoorYRectangle = pointY;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result = new ApprovalSignPoint();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return result;
        }

        private static int? offlineSignDayNumber = null;
        public static int OFFLINE_SIGN__DAY_NUMBER
        {
            get
            {
                if (!offlineSignDayNumber.HasValue)
                {
                    offlineSignDayNumber = ConfigUtil.GetIntConfig(CONFIG_KEY__OFFLINE_SIGN__DAY_NUMBER);
                }
                return offlineSignDayNumber.Value;
            }
        }

        private static string saveFolderFormat = null;
        public static string SAVE_FOLDER_FORMAT
        {
            get
            {
                if (String.IsNullOrWhiteSpace(saveFolderFormat))
                {
                    saveFolderFormat = ConfigUtil.GetStrConfig(CONFIG_KEY__DOCUMENT__SAVE_FOLDER_FORMAT);
                }
                return saveFolderFormat;
            }
        }

        private static EMR_CLOUD_INFO emrCloudConnectionInfo = null;
        public static EMR_CLOUD_INFO EMR_CLOUD_CONNECTION_INFO
        {
            get
            {
                if (emrCloudConnectionInfo == null)
                {
                    emrCloudConnectionInfo = ParseCloudConfig(CONFIG_KEY__EMR_CLOUD_CONNECTION_INFO);
                }
                return emrCloudConnectionInfo;
            }
        }

        private static bool? HasEmrCloudConnectionInfo = null;
        public static bool HAS_EMR_CLOUD_CONNECTION_INFO
        {
            get
            {
                return HasEmrCloudConnectionInfo ?? false;
            }
        }

        private static string emrCloudMediOrgCode = null;
        public static string EMR_CLOUD_MEDI_ORG_CODE
        {
            get
            {
                return emrCloudMediOrgCode;
            }
        }

        private static EMR_CLOUD_INFO ParseCloudConfig(string key)
        {
            EMR_CLOUD_INFO result = new EMR_CLOUD_INFO();
            try
            {
                var value = ConfigUtil.GetStrConfig(key);
                if (!String.IsNullOrWhiteSpace(value))
                {
                    string[] split = value.Split('|');
                    if (split.Length > 0)
                    {
                        result.ACS = split[0];
                    }
                    if (split.Length > 1)
                    {
                        result.EMR = split[1];
                    }
                    if (split.Length > 2)
                    {
                        result.USER = split[2];
                    }
                    if (split.Length > 3)
                    {
                        result.PASS = split[3];
                    }
                    if (split.Length > 4)
                    {
                        emrCloudMediOrgCode = split[4];
                    }
                    if (!String.IsNullOrWhiteSpace(result.EMR))
                    {
                        HasEmrCloudConnectionInfo = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        public static void Reload()
        {
            var email = ParseEmailAddress(CONFIG_KEY__EMAIL_ADDRESS);
            var address = ParseIntegrateAddress(CONFIG_KEY__SYNC_INTEGRATE_DOC_STATUS);
            integrateAddresses = address;
            notifyPatientSignAddresses = ParseIntegrateAddress(CONFIG_KEY__NOTIFY_PATIENT_SIGN_ADDRESS);
            notifyPatientSignRefLinkFormat = ConfigUtil.GetStrConfig(CONFIG_KEY__NOTIFY_PATIENT_SIGN_REF_LINK_FORMAT) ?? "";
            websiteAddress = ConfigUtil.GetStrConfig(CONFIG_KEY__EMR_WEBSITE_ADDRESS);
            usingOfflineSign = ConfigUtil.GetIntConfig(CONFIG_KEY__IS_USING_OFFLINE_SIGN) == 1;
            reSignMaxNumber = ConfigUtil.GetIntConfig(CONFIG_KEY__OFFLINE_SIGN_MAX_NUMBER);
            systemConnectionTimeout = ConfigUtil.GetIntConfig(CONFIG_KEY__SIGNING_CONNETION_TIME_OUT);
            emailAddress = email;
            placeSignOption = ConfigUtil.GetIntConfig(CONFIG_KEY__PLACE_SIGN_OPTION);
            approvalSignPoint = ParseApprovalSignPoint(CONFIG_KEY__APPROVAL_SIGN__LOCATION);
            offlineSignDayNumber = ConfigUtil.GetIntConfig(CONFIG_KEY__OFFLINE_SIGN__DAY_NUMBER);
            saveFolderFormat = ConfigUtil.GetStrConfig(CONFIG_KEY__DOCUMENT__SAVE_FOLDER_FORMAT);
            emrCloudConnectionInfo = ParseCloudConfig(CONFIG_KEY__EMR_CLOUD_CONNECTION_INFO);
        }

    }

    public class EmailAddress
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class ApprovalSignPoint
    {
        public ApprovalSignPoint()
        {
            CoorXRectangle = -1;
            CoorYRectangle = -1;
        }

        public float CoorXRectangle { get; set; }
        public float CoorYRectangle { get; set; }
    }

    public class EMR_CLOUD_INFO
    {
        public string ACS { get; set; }
        public string EMR { get; set; }
        public string USER { get; set; }
        public string PASS { get; set; }
    }
}
