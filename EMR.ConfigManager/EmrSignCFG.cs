using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.ConfigManager
{
    public class EmrSignCFG
    {
        private const string CFG__SIGN_DISPLAY_OPTION = "EMR.EMR_SIGN.SIGN_DISPLAY_OPTION";
        private const string CFG_SIGN_INFO_DISPLAY_OPTION = "EMR.EMR_SIGN.SIGN_INFO_DISPLAY_OPTION";
        private const string CFG_SIGNATURE_APPEARANCE_OPTION = "EMR.EMR_SIGN.SIGNATURE_APPEARANCE_OPTION";
        private const string HSM_INTEGRATE_OPTION_CFG = "EMR.HSM.INTEGRATE_OPTION";
        private const string HSM_VIETRAD_CFG = "EMR.HSM.VIETRAD.CONFIG";
        private const string CFG_EMR_SIGN_SIGNING_OPTION = "EMR.EMR_SIGN.SIGNING_OPTION";
        private const string CFG_EMR_SIGN_PATIENT_SIGN_OPTION = "EMR.EMR_SIGN.PATIENT_SIGN.OPTION";
        private const string CFG_EMR_SIGN_DESCRIPTION_INFO_OPTION = "EMR.EMR_SIGN.SIGN_DESCRIPTION_INFO.OPTION";
        /// <summary>
        /// Ky va ghi chu cho luong benh nhan / nguoi nha ky (doc lap voi CFG_EMR_SIGN_DESCRIPTION_INFO_OPTION cua nhan vien).
        /// 1: nhan ghi chu kem chu ky cua benh nhan (luu vao EMR_SIGN.DESCRIPTION va in trong khung ky). Khac 1 hoac trong: bo qua ghi chu (mac dinh).
        /// </summary>
        private const string CFG_EMR_SIGN_PATIENT_SIGN_DESCRIPTION_INFO_OPTION = "EMR.EMR_SIGN.PATIENT_SIGN_DESCRIPTION_INFO.OPTION";
        private const string CFG_APPROVE_SIGN_SIGNATURE_APPEARANCE_OPTION = "EMR.EMR_TREATMENT.APPROVE_SIGN.SIGNATURE_APPEARANCE_OPTION";

        private const string CFG_SIGN_CERTIFICATE_OPTION = "EMR.EMR_PATIENT.SIGN_CERTIFICATE.OPTION";

        /// <summary>
        /// Nen tang cua nha cung cap HSM_CMC (= 9): ky so bac si, cap CTS benh nhan, ky bang CTS benh nhan.
        /// - 0 / khong khai bao: nen tang 2ID (giu nguyen hanh vi cu)
        /// - Gia tri khac 0: nen tang CMC (HubCA ky hash; cap CTS qua HubCA on-premise hoac CSign Gateway theo Inventec.Sign.Cmcca.CmcRegisterChannel), cau hinh nhom khoa Inventec.Sign.Cmcca.Cmc*
        /// Client (man cap phat chung thu so) doc cung key nay de mo giao dien 2ID hay CMC.
        /// </summary>
        private const string CFG_HSM_CMC_INTEGRATE_OPTION = "EMR.HSM.CMC.INTEGRATE_OPTION";

        /// <summary>
        /// Cau hinh benh nhan co the ky so hay khong
        /// </summary>
        public enum SignCertificateOption
        {
            /// <summary>
            ///- 1: Ký bằng tab thẻ.
            /// </summary>
            ALLOW = 1
        }

        /// <summary>
        /// Chon cac he thong chung thu so tich hop
        /// </summary>
        public enum HSMIntegrateOption
        {
            /// <summary>
            /// He thong BKAV
            /// </summary>
            HSM_BKAV = 1,
            /// <summary>
            /// He thong Vietrad
            /// </summary>
            HSM_VIETRAD = 2,
            /// <summary>
            /// He thong Vietsens
            /// </summary>
            HSM_VIETSENS = 3,
            /// <summary>
            /// He thong EasySign
            /// </summary>
            HSM_EASYSIGN = 4,
            /// <summary>
            /// He thong ESignCloud
            /// </summary>
            HSM_ESIGNCLOUD = 5,
            /// <summary>
            /// He thong VinHsm
            /// </summary>
            HSM_VINHSM = 6,
            /// <summary>
            /// He thong VNPT
            /// </summary>
            HSM_VNPT = 7,
            /// <summary>
            /// He thong VGCA
            /// </summary>
            HSM_VGCA = 8,
            /// <summary>
            /// He thong CMC CA
            /// </summary>
            HSM_CMC = 9,
            /// <summary>
            /// He thong HSM của Viettel
            /// </summary>
            HSM_VIETELCA = 10,
            /// <summary>
            /// He thong HSM của IntrustCA
            /// </summary>
            HSM_INTRUSTCA = 11,
            /// <summary>
            /// Su dung file chung thu mem
            /// </summary>
            HSM_CER = 12,
        }

        public enum DisplayOptionEnum
        {
            DEFAULT = 0,
            DISPLAY_RECTANGLE_TEXT = 1,
            DISPLAY_IMAGE_STAMP = 2,
            NOT_DISPLAY = 3
        }

        public enum InfoDisplayOptionEnum
        {
            DEFAULT = 0,
            SIGN_TEXT_FORMAT_3_1 = 1,
            SIGN_TEXT_FORMAT_3__NO_DATE = 2
        }

        public enum SignDescriptionInfoOption
        {
            /// <summary>
            /// Khi goi thu vien ki so can truyen vao trong doi tuong DisplayConfig truong IsDisplaySignNote = true
            /// </summary>
            DISPLAY_SIGN_NOTE = 1,
            /// <summary>
            /// Khi goi thu vien ki so khong can truyen vao trong doi tuong DisplayConfig
            /// </summary>
            NOT_DISPLAY_SIGN_NOTE = 2
        }

        private static SignCertificateOption? signCertificateOption;
        public static SignCertificateOption SIGN_CERTIFICATE_OPTION
        {
            get
            {
                if (!signCertificateOption.HasValue)
                {
                    signCertificateOption = (SignCertificateOption)ConfigUtil.GetIntConfig(CFG_SIGN_CERTIFICATE_OPTION);
                }
                return signCertificateOption.Value;
            }
            set
            {
                signCertificateOption = value;
            }
        }

        private static bool? isCmcPlatform;
        /// <summary>true: HSM_CMC chay nen tang CMC (HubCA, CSign); false: nen tang 2ID</summary>
        public static bool IS_CMC_PLATFORM
        {
            get
            {
                if (!isCmcPlatform.HasValue)
                {
                    isCmcPlatform = GetIsCmcPlatform();
                }
                return isCmcPlatform.Value;
            }
            set
            {
                isCmcPlatform = value;
            }
        }

        private static bool GetIsCmcPlatform()
        {
            return ConfigUtil.GetIntConfig(CFG_HSM_CMC_INTEGRATE_OPTION) != 0;
        }

        private static int? signDisplayOption;
        public static int SIGN_DISPLAY_OPTION
        {
            get
            {
                if (!signDisplayOption.HasValue)
                {
                    signDisplayOption = ConfigUtil.GetIntConfig(CFG__SIGN_DISPLAY_OPTION);
                }
                return signDisplayOption.Value;
            }
        }

        private static int? signInfoDisplayOption;
        public static int SIGN_INFO_DISPLAY_OPTION
        {
            get
            {
                if (!signInfoDisplayOption.HasValue)
                {
                    signInfoDisplayOption = ConfigUtil.GetIntConfig(CFG_SIGN_INFO_DISPLAY_OPTION);
                }
                return signInfoDisplayOption.Value;
            }
        }

        private static HSMIntegrateOption? hsmIntegrateOption;
        public static HSMIntegrateOption HSM_INTEGRATE_OPTION
        {
            get
            {
                if (!hsmIntegrateOption.HasValue)
                {
                    hsmIntegrateOption = (HSMIntegrateOption)ConfigUtil.GetIntConfig(HSM_INTEGRATE_OPTION_CFG);
                }
                return hsmIntegrateOption.Value;
            }
            set
            {
                hsmIntegrateOption = value;
            }
        }

        private static string hsmVietradCfg;
        public static string HSM_VIETRAD
        {
            get
            {
                if (String.IsNullOrWhiteSpace(hsmVietradCfg))
                {
                    hsmVietradCfg = ConfigUtil.GetStrConfig(HSM_VIETRAD_CFG);
                }
                return hsmVietradCfg;
            }
            set
            {
                hsmVietradCfg = value;
            }
        }

        private static DisplayConfigData appearanceOption;
        public static DisplayConfigData APPEARANCE_OPTION
        {
            get
            {
                if (appearanceOption == null)
                {
                    appearanceOption = GetConfig(CFG_SIGNATURE_APPEARANCE_OPTION);
                }
                return appearanceOption;
            }
        }

        private static int? signingOption;
        public static int SIGNING_OPTION
        {
            get
            {
                if (!signingOption.HasValue)
                {
                    signingOption = ConfigUtil.GetIntConfig(CFG_EMR_SIGN_SIGNING_OPTION);
                }
                return signingOption.Value;
            }
        }

        private static int? patientSignOption;
        public static int PATIENT_SIGN_OPTION
        {
            get
            {
                if (!patientSignOption.HasValue)
                {
                    patientSignOption = ConfigUtil.GetIntConfig(CFG_EMR_SIGN_PATIENT_SIGN_OPTION);
                }
                return patientSignOption.Value;
            }
        }

        private static DisplayConfigData approveSignAppearanceOption;
        public static DisplayConfigData APPROVE_SIGN_APPEARANCE_OPTION
        {
            get
            {
                if (approveSignAppearanceOption == null)
                {
                    approveSignAppearanceOption = GetConfig(CFG_APPROVE_SIGN_SIGNATURE_APPEARANCE_OPTION);
                }
                return approveSignAppearanceOption;
            }
        }

        private static SignDescriptionInfoOption? signDescriptionInfoOption;
        public static SignDescriptionInfoOption SIGN_DESCRIPTION_INFO_OPTION
        {
            get
            {
                if (!signDescriptionInfoOption.HasValue)
                {
                    signDescriptionInfoOption = (SignDescriptionInfoOption)ConfigUtil.GetIntConfig(CFG_EMR_SIGN_DESCRIPTION_INFO_OPTION);
                }
                return signDescriptionInfoOption.Value;
            }
        }

        private static int? patientSignDescriptionInfoOption;
        public static int PATIENT_SIGN_DESCRIPTION_INFO_OPTION
        {
            get
            {
                if (!patientSignDescriptionInfoOption.HasValue)
                {
                    patientSignDescriptionInfoOption = ConfigUtil.GetIntConfig(CFG_EMR_SIGN_PATIENT_SIGN_DESCRIPTION_INFO_OPTION);
                }
                return patientSignDescriptionInfoOption.Value;
            }
        }

        /// <summary>true: luong benh nhan/nguoi nha ky co nhan ghi chu kem chu ky (khoa = 1)</summary>
        public static bool IS_PATIENT_SIGN_DESCRIPTION_INFO
        {
            get
            {
                return PATIENT_SIGN_DESCRIPTION_INFO_OPTION == 1;
            }
        }

        private static DisplayConfigData GetConfig(string code)
        {
            DisplayConfigData rs = new DisplayConfigData();
            try
            {
                string value = ConfigUtil.GetStrConfig(code);
                if (String.IsNullOrWhiteSpace(value))
                {
                    return rs;
                }
                var arrOT = value.Split(new string[] { "|" }, StringSplitOptions.RemoveEmptyEntries);
                if (arrOT != null && arrOT.Count() > 0)
                {
                    foreach (string vop in arrOT)
                    {
                        if (!String.IsNullOrEmpty(vop))
                        {
                            var arrOTDetail = vop.Split(new string[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                            if (arrOTDetail != null && arrOTDetail.Count() > 1)
                            {
                                if (!String.IsNullOrEmpty(arrOTDetail[1]))
                                {
                                    string k = arrOTDetail[0].ToLower();
                                    switch (k)
                                    {
                                        case "p":
                                            int p = Inventec.Common.TypeConvert.Parse.ToInt32(arrOTDetail[1]);
                                            if (p >= 0)
                                            {
                                                rs.TextPosition = p;
                                            }
                                            break;
                                        case "f":
                                            int f = Inventec.Common.TypeConvert.Parse.ToInt32(arrOTDetail[1]);
                                            if (f > 0)
                                            {
                                                rs.SizeFont = f;
                                            }
                                            break;
                                        case "w":
                                            int w = Inventec.Common.TypeConvert.Parse.ToInt32(arrOTDetail[1]);
                                            if (w > 0)
                                            {
                                                rs.WidthRectangle = w;
                                            }
                                            break;
                                        case "h":
                                            int h = Inventec.Common.TypeConvert.Parse.ToInt32(arrOTDetail[1]);
                                            if (h > 0)
                                            {
                                                rs.HeightRectangle = h;
                                            }
                                            break;
                                        case "a":
                                            int a = Inventec.Common.TypeConvert.Parse.ToInt32(arrOTDetail[1]);
                                            if (a > 0 && rs.Alignment.HasValue)
                                            {
                                                rs.Alignment = a;
                                            }
                                            break;
                                        case "fs":
                                            string fs = (arrOTDetail[1]).ToUpper();
                                            if (!string.IsNullOrEmpty(fs))
                                            {
                                                if (fs.Contains("B") && !rs.IsBold.HasValue)
                                                    rs.IsBold = true;
                                                if (fs.Contains("I") && !rs.IsItalic.HasValue)
                                                    rs.IsItalic = true;
                                                if (fs.Contains("U") && !rs.IsUnderlined.HasValue)
                                                    rs.IsUnderlined = true;
                                            }
                                            break;
                                        case "fn":
                                            string fn = arrOTDetail[1];
                                            if (!string.IsNullOrEmpty(fn) && string.IsNullOrEmpty(rs.FontName))
                                            {
                                                rs.FontName = fn;
                                            }
                                            break;
                                        default:
                                            break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                rs = new DisplayConfigData();
            }
            return rs;
        }

        public static void Reload()
        {
            signDisplayOption = ConfigUtil.GetIntConfig(CFG__SIGN_DISPLAY_OPTION);
            signInfoDisplayOption = ConfigUtil.GetIntConfig(CFG_SIGN_INFO_DISPLAY_OPTION);
            var tem = GetConfig(CFG_SIGNATURE_APPEARANCE_OPTION);
            appearanceOption = tem;
            hsmIntegrateOption = (HSMIntegrateOption)ConfigUtil.GetIntConfig(HSM_INTEGRATE_OPTION_CFG);
            hsmVietradCfg = ConfigUtil.GetStrConfig(HSM_VIETRAD_CFG);
            signingOption = ConfigUtil.GetIntConfig(CFG_EMR_SIGN_SIGNING_OPTION);
            patientSignOption = ConfigUtil.GetIntConfig(CFG_EMR_SIGN_PATIENT_SIGN_OPTION);
            signDescriptionInfoOption = (SignDescriptionInfoOption)ConfigUtil.GetIntConfig(CFG_EMR_SIGN_DESCRIPTION_INFO_OPTION);
            patientSignDescriptionInfoOption = ConfigUtil.GetIntConfig(CFG_EMR_SIGN_PATIENT_SIGN_DESCRIPTION_INFO_OPTION);
            approveSignAppearanceOption = GetConfig(CFG_APPROVE_SIGN_SIGNATURE_APPEARANCE_OPTION);
            signCertificateOption = (SignCertificateOption)ConfigUtil.GetIntConfig(CFG_SIGN_CERTIFICATE_OPTION);
            isCmcPlatform = GetIsCmcPlatform();

        }
    }

    public class DisplayConfigData
    {
        public float? WidthRectangle { get; set; }
        public float? HeightRectangle { get; set; }
        public int? TextPosition { get; set; }
        public int? SizeFont { get; set; }
        private int? alignment { get; set; }
        public int? Alignment { get { return alignment ?? 2; } set { alignment = value; } }
        public bool? IsBold { get; set; }
        public bool? IsItalic { get; set; }
        public bool? IsUnderlined { get; set; }
        public string FontName { get; set; }
    }
}
