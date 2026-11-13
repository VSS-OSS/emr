using EMR.ConfigManager;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Core;
using Inventec.Sign.Cmcca;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace EMR.HSMServer.CMC
{
    class HsmCmcProcessor : BusinessBase, IHSMServer
    {
        private SignProcessor signProcessor;
        /// <summary>Nen tang CMC (EMR.HSM.CMC.INTEGRATE_OPTION khac 0): ky hash qua CMC HubCA</summary>
        private CmcHubCaSignProcessor cmcProcessor;
        private HSMData hSMData;

        internal HsmCmcProcessor(CommonParam param, HSMData data)
            : base(param)
        {
            if (EmrSignCFG.IS_CMC_PLATFORM)
            {
                // Nen tang CMC: khong dung SignProcessor (2ID)
                if (data == null)
                {
                    throw new Exception("Sai thong tin cau nguoi ky");
                }
                this.cmcProcessor = new CmcHubCaSignProcessor(data.IsPatientSign);
            }
            else
            {
                this.signProcessor = new SignProcessor(data.IsPatientSign);
            }

            if (data == null)
            {
                throw new Exception("Sai thong tin cau nguoi ky");
            }

            this.hSMData = data;
        }

        bool IHSMServer.CheckSignOffline(object[] data)
        {
            return false;
        }

        string IHSMServer.GetCertificate()
        {
            if (this.cmcProcessor != null)
            {
                return this.GetCmcCertificate();
            }
            return this.signProcessor.GetCertificate(hSMData.Key, hSMData.Cmnd);
        }

        string IHSMServer.SignHash(string hashData)
        {
            if (this.cmcProcessor != null)
            {
                return this.SignCmc(hashData);
            }
            string rs = this.signProcessor.SignHash(hashData, hSMData.Key);
            if (string.IsNullOrWhiteSpace(rs))
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
                Inventec.Common.Logging.LogSystem.Error("Ky so HSM that bai. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
                return null;
            }

            return rs;
        }

        string IHSMServer.SignXml(string hashData)
        {
            if (this.cmcProcessor != null)
            {
                return this.SignCmc(hashData);
            }
            string rs = this.signProcessor.SignHash(hashData, hSMData.Key);
            if (string.IsNullOrWhiteSpace(rs))
            {
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
                Inventec.Common.Logging.LogSystem.Error("Ky so HSM that bai. " + Inventec.Common.Logging.LogUtil.TraceData("ResponseDataSignHsm", rs));
                return null;
            }

            return rs;
        }

        /// <summary>
        /// CMC HubCA: hSMData.Key = certAlias (bac si: PCA_SERIAL; benh nhan: SERIAL_NUMBER; CKS Vien: CmcOrgCertAlias).
        /// Chi dung keyAlias (hSMData.Cmnd) khi khong co certAlias.
        /// </summary>
        private string GetCmcCertificate()
        {
            try
            {
                string certAlias = hSMData.Key;
                CmcCertInfoDto cert = this.cmcProcessor.GetCertificate(certAlias, String.IsNullOrWhiteSpace(certAlias) ? hSMData.Cmnd : null);
                if (cert == null)
                {
                    param.Messages.Add("Chứng thư số CMC" + (String.IsNullOrWhiteSpace(certAlias) ? "" : " (certAlias = " + certAlias + ")") + " không ở trạng thái hoạt động hoặc không tồn tại.");
                    return null;
                }
                return cert.certBase64;
            }
            catch (CmcException ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.Messages.Add(ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>Ky hash qua CMC HubCA bang certAlias da chon o GetCertificate</summary>
        private string SignCmc(string hashData)
        {
            try
            {
                string errorMessage;
                string rs = this.cmcProcessor.SignHash(hSMData.Key, hashData, out errorMessage);
                if (string.IsNullOrWhiteSpace(rs))
                {
                    param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
                    if (!string.IsNullOrWhiteSpace(errorMessage))
                    {
                        param.Messages.Add(errorMessage);
                    }
                    return null;
                }
                return rs;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.Messages.Add(MessageUtil.GetMessage(LibraryMessage.Message.Enum.EmrSign__KySoThatBai));
                if (ex is CmcException)
                {
                    param.Messages.Add(ex.Message);
                }
                return null;
            }
        }
    }

    /// <summary>
    /// Nen tang CMC: tim CTS cua nguoi ky (bac si) tren HubCA theo CCCD (keyAlias) khi danh muc Nguoi ky khong khai bao Serial chung thu.
    /// CMC cap san CTS cho bac si, benh vien chi nhap CCCD vao o So CMND.
    /// </summary>
    public static class CmcSignerCertFinder
    {
        /// <summary>
        /// certAlias cua CTS ACTIVE moi nhat theo CCCD; null neu khong dung duoc (ly do tra ve qua errorMessage).
        /// isLookupError = false: HubCA tra loi binh thuong la CCCD chua co CTS ACTIVE.
        /// isLookupError = true: loi ket noi/timeout, keyAuth sai, thieu cau hinh, hoac CTS tra ve khong mang CCCD nay => khong duoc coi la chua co CTS.
        /// </summary>
        public static string FindCertAliasByCccd(string cccd, out string errorMessage, out bool isLookupError)
        {
            errorMessage = null;
            isLookupError = false;
            try
            {
                CmcCertInfoDto cert = new CmcHubCaSignProcessor(false).GetCertificate(null, cccd);
                if (cert == null || String.IsNullOrWhiteSpace(cert.certAlias))
                {
                    errorMessage = "Không có chứng thư số CMC đang hoạt động theo CCCD " + cccd + " của người ký.";
                    return null;
                }
                string certAlias = cert.certAlias.Trim();
                if (!IsCertOfCccd(cert, certAlias, cccd))
                {
                    Inventec.Common.Logging.LogSystem.Warn("CMC: CTS tra theo CCCD khong mang CCCD nguoi ky. certAlias=" + certAlias + ", subjectDn=" + cert.subjectDn);
                    errorMessage = "Chứng thư số CMC (certAlias = " + certAlias + ") tìm theo CCCD " + cccd + " không mang CCCD của người ký. Cần khai báo Serial chứng thư cho người ký.";
                    isLookupError = true;
                    return null;
                }
                return certAlias;
            }
            catch (CmcException ex)
            {
                //HubCA tra HTTP 2xx, ma thanh cong nhung khong co ban ghi (GetCertificate nem "Khong tim thay"): CCCD chua co CTS
                string code = ex.ErrorCode != null ? ex.ErrorCode.Trim() : "";
                bool notFound = !ex.IsTransport && ex.HttpStatus >= 200 && ex.HttpStatus < 300 && code.TrimStart('0').Length == 0;
                Inventec.Common.Logging.LogSystem.Warn("CMC: khong tim duoc CTS nguoi ky theo CCCD. HTTP " + ex.HttpStatus + ", code=" + code + ". " + ex.Message);
                errorMessage = notFound ? "Không có chứng thư số CMC đang hoạt động theo CCCD " + cccd + " của người ký." : ex.Message;
                isLookupError = !notFound;
                return null;
            }
            catch (Exception ex)
            {
                //Thieu cau hinh Inventec.Sign.Cmcca.* hoac loi khac: khong coi la chua co CTS
                Inventec.Common.Logging.LogSystem.Warn("CMC: khong tra cuu duoc CTS nguoi ky theo CCCD. " + ex.Message);
                errorMessage = ex.Message;
                isLookupError = true;
                return null;
            }
        }

        /// <summary>CTS mang CCCD nguoi ky: certAlias = CCCD hoac CCCD_xxx (HubCA dat certAlias theo keyAlias), hoac subject (UID=CCCD:...) chua dung so CCCD</summary>
        private static bool IsCertOfCccd(CmcCertInfoDto cert, string certAlias, string cccd)
        {
            if (String.Equals(certAlias, cccd, StringComparison.OrdinalIgnoreCase) || certAlias.StartsWith(cccd + "_", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            string subject = cert.subjectDn;
            if (String.IsNullOrWhiteSpace(subject) && !String.IsNullOrWhiteSpace(cert.certBase64))
            {
                try
                {
                    subject = new System.Security.Cryptography.X509Certificates.X509Certificate2(Convert.FromBase64String(cert.certBase64.Trim())).Subject;
                }
                catch (Exception)
                {
                    subject = null;
                }
            }
            if (String.IsNullOrWhiteSpace(subject))
            {
                return false;
            }
            //So CCCD dung rieng (khong dinh lien chu/so khac), tranh khop mot phan cua so dai hon
            int i = subject.IndexOf(cccd, StringComparison.OrdinalIgnoreCase);
            while (i >= 0)
            {
                int end = i + cccd.Length;
                if ((i == 0 || !Char.IsLetterOrDigit(subject[i - 1])) && (end == subject.Length || !Char.IsLetterOrDigit(subject[end])))
                {
                    return true;
                }
                i = subject.IndexOf(cccd, i + 1, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }
    }
}
