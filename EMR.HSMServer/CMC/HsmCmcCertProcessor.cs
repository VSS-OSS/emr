using Inventec.Backend.MANAGER;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Sign.Cmcca;
using EMR.ConfigManager;
using EMR.SDO;
using System.Security.Cryptography.X509Certificates;

namespace EMR.HSMServer.CMC
{
    internal class HsmCmcCertProcessor : BusinessBase, ICertServer
    {
        private CertificateData hSMData;
        private SignProcessor signProcessor;
        private CertificateProcessor certProcessor;

        public HsmCmcCertProcessor(Inventec.Core.CommonParam param, CertificateData data)
            : base(param)
        {
            // TODO: Complete member initialization
            this.hSMData = data;
            if (EmrSignCFG.IS_CMC_PLATFORM)
            {
                // Nen tang CMC (HubCA, CSign): khong khoi tao SignProcessor/CertificateProcessor cua 2ID
                return;
            }
            this.signProcessor = new SignProcessor(true);
            this.certProcessor = new CertificateProcessor();
        }

        CmcCertInfo ICertServer.GetCertificate()
        {
            if (EmrSignCFG.IS_CMC_PLATFORM)
            {
                return this.GetCmcCertificate();
            }
            var cert = this.signProcessor.GetCert(hSMData.Key, hSMData.Cmnd);
            if (cert != null && cert.data != null && cert.data.Count > 0)
            {
                CmcCertInfoDto dataCert = cert.data.First();

                CmcCertInfo data = new CmcCertInfo();
                data.certAlias = dataCert.certAlias;
                data.certBase64 = dataCert.certBase64;
                data.issuerDn = dataCert.issuerDn;
                data.serialNumber = dataCert.serialNumber;
                data.signatureAlgorithm = dataCert.signatureAlgorithm;
                data.status = dataCert.status;
                data.subjectDn = dataCert.subjectDn;
                if (!String.IsNullOrWhiteSpace(dataCert.validTo))
                {
                    try
                    {
                        DateTime timeTo = DateTime.ParseExact(dataCert.validTo, "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                        data.validTo = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(timeTo);
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(ex);
                    }
                }

                return data;
            }
            return null;
        }

        bool ICertServer.ChangeActive()
        {
            if (EmrSignCFG.IS_CMC_PLATFORM)
            {
                // CMC CSign/HubCA khong co API kich hoat lai / gia han CTS; het han thi dang ky lai
                Inventec.Common.Logging.LogSystem.Warn("CMC khong co API doi trang thai chung thu so; CTS het han can dang ky lai.");
                return false;
            }
            return this.certProcessor.ChangeActive(hSMData.Key, true); ;
        }

        CmcCertInfo ICertServer.Register(EmrPatientCertificateRegisterSDO registerData)
        {
            if (registerData == null) return null;
            if (EmrSignCFG.IS_CMC_PLATFORM)
            {
                return this.RegisterCmc(registerData);
            }

            CmcCertIssueInputTDO certInput = new CmcCertIssueInputTDO();
            certInput.email = registerData.email;
            certInput.phone = registerData.phone;
            certInput.userInfoDTO = new CmcUserInfoTDO();
            certInput.userInfoDTO.citizenIdentify = registerData.citizenIdentify;
            certInput.userInfoDTO.coupleName = registerData.coupleName;
            certInput.userInfoDTO.dateOfBirth = registerData.dateOfBirth;
            certInput.userInfoDTO.dateOfExpired = registerData.dateOfExpired;
            certInput.userInfoDTO.dateOfProvide = registerData.dateOfProvide;
            certInput.userInfoDTO.ethnic = registerData.ethnic;
            certInput.userInfoDTO.faceImage = registerData.faceImage;
            certInput.userInfoDTO.fatherName = registerData.fatherName;
            certInput.userInfoDTO.fullName = registerData.fullName;
            certInput.userInfoDTO.gender = registerData.gender;
            certInput.userInfoDTO.motherName = registerData.motherName;
            certInput.userInfoDTO.nationality = registerData.nationality;
            certInput.userInfoDTO.oldCitizenIdentify = registerData.oldCitizenIdentify;
            certInput.userInfoDTO.otherName = registerData.otherName;
            certInput.userInfoDTO.personalIdentification = registerData.personalIdentification;
            certInput.userInfoDTO.placeOfOrigin = registerData.placeOfOrigin;
            certInput.userInfoDTO.placeOfProvide = registerData.placeOfProvide;
            certInput.userInfoDTO.placeOfResidence = registerData.placeOfResidence;
            certInput.userInfoDTO.religion = registerData.religion;
            certInput.userInfoDTO.signatureImage = registerData.signatureImage;

            try
            {
                C06CheckCard cardData = new C06CheckCard();
                cardData.sodData = registerData.sodData;
                cardData.dg1DataB64 = registerData.dg1DataB64;
                cardData.dg2DataB64 = registerData.dg2DataB64;
                cardData.dg13DataB64 = registerData.dg13DataB64;
                cardData.dg14DataB64 = registerData.dg14DataB64;
                certInput.userInfoDTO.c06Result = this.certProcessor.CheckC06(cardData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw new Exception("Kiểm tra thông tin CCCD trên hệ thống C06 thất bại. " + ex.Message);
            }

            string certBase64 = this.certProcessor.CreateCertificate(certInput);

            if (!String.IsNullOrWhiteSpace(certBase64))
            {
                var cert = this.signProcessor.GetCert(registerData.citizenIdentify, registerData.citizenIdentify);

                CmcCertInfoDto dataCert = cert.data.First();

                CmcCertInfo data = new CmcCertInfo();
                data.certAlias = dataCert.certAlias;
                data.certBase64 = dataCert.certBase64;
                data.issuerDn = dataCert.issuerDn;
                data.serialNumber = dataCert.serialNumber;
                data.signatureAlgorithm = dataCert.signatureAlgorithm;
                data.status = dataCert.status;
                data.subjectDn = dataCert.subjectDn;
                if (!String.IsNullOrWhiteSpace(dataCert.validTo))
                {
                    try
                    {
                        DateTime timeTo = DateTime.ParseExact(dataCert.validTo, "yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                        data.validTo = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(timeTo);
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(ex);
                    }
                }

                return data;
            }

            return null;
        }

        /// <summary>
        /// CMC HubCA cert/info. Key khac CCCD => Key la certAlias (SERIAL_NUMBER); Key = CCCD => tra theo keyAlias = CCCD
        /// (CMC chua xac nhan keyAlias cua CTS cap qua HubCA/CSign co phai la CCCD khong).
        /// </summary>
        private CmcCertInfo GetCmcCertificate()
        {
            string key = hSMData != null ? hSMData.Key : null;
            string cmnd = hSMData != null ? hSMData.Cmnd : null;
            bool keyIsAlias = !String.IsNullOrWhiteSpace(key) && !String.Equals(key, cmnd, StringComparison.OrdinalIgnoreCase);
            CmcHubCaSignProcessor processor = new CmcHubCaSignProcessor(true);
            CmcCertInfoDto cert = processor.GetCertificate(keyIsAlias ? key : null, keyIsAlias ? null : (cmnd ?? key));
            if (cert == null) return null;

            CmcCertInfo data = new CmcCertInfo();
            data.certAlias = cert.certAlias;
            data.certBase64 = cert.certBase64;
            data.issuerDn = cert.issuerDn;
            data.serialNumber = cert.serialNumber;
            data.signatureAlgorithm = cert.signatureAlgorithm;
            data.status = cert.status;
            data.subjectDn = cert.subjectDn;
            DateTime? validTo = CmcHubCaSignProcessor.ParseValidTo(cert.validTo);
            if (!validTo.HasValue)
            {
                validTo = ReadNotAfter(cert.certBase64);
            }
            data.validTo = validTo.HasValue ? (long?)Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(validTo.Value) : null;
            return data;
        }

        /// <summary>
        /// Cap CTS qua CMC theo Inventec.Sign.Cmcca.CmcRegisterChannel (HUBCA on-premise mac dinh, hoac CSIGN):
        /// du lieu kiem tra C06 la du lieu chip CCCD (sodData, dg1/dg2/dg13DataB64, HubCA tu goi C06)
        /// hoac registerData.citizenIdentifyFile (PDF anh 2 mat CCCD da duoc Vien ky so).
        /// certAlias tra ve la certAlias do CMC sinh => luu vao SERIAL_NUMBER de ky ve sau.
        /// </summary>
        private CmcCertInfo RegisterCmc(EmrPatientCertificateRegisterSDO d)
        {
            CmcRegisterInput input = new CmcRegisterInput();
            input.citizenIdentify = d.citizenIdentify;
            input.oldCitizenIdentify = d.oldCitizenIdentify;
            input.fullName = d.fullName;
            input.dateOfBirth = d.dateOfBirth;
            input.dateOfExpired = d.dateOfExpired;
            input.placeOfProvide = d.placeOfProvide;
            input.gender = d.gender;
            input.nationality = d.nationality;
            input.ethnic = d.ethnic;
            input.religion = d.religion;
            input.placeOfOrigin = d.placeOfOrigin;
            input.placeOfResidence = d.placeOfResidence;
            input.personalIdentification = d.personalIdentification;
            input.dateOfProvide = d.dateOfProvide;
            input.fatherName = d.fatherName;
            input.motherName = d.motherName;
            input.coupleName = d.coupleName;
            input.otherName = d.otherName;
            input.faceImage = d.faceImage;
            input.signatureImage = d.signatureImage;
            input.citizenIdentifyFile = d.citizenIdentifyFile;
            input.sod = d.sodData;
            input.dg1 = d.dg1DataB64;
            input.dg2 = d.dg2DataB64;
            input.dg13 = d.dg13DataB64;
            input.email = d.email;
            input.phone = d.phone;

            CmcRegisterResult rs = new CmcCertRegisterProcessor().RegisterIndividual(input);

            CmcCertInfo data = new CmcCertInfo();
            data.certAlias = rs.CertAlias;
            data.certBase64 = rs.CertData;
            data.status = "ACTIVE";
            try
            {
                if (!String.IsNullOrWhiteSpace(rs.CertData))
                {
                    X509Certificate2 x509 = new X509Certificate2(Convert.FromBase64String(rs.CertData.Trim()));
                    data.serialNumber = x509.SerialNumber;
                    data.subjectDn = x509.Subject;
                    data.issuerDn = x509.Issuer;
                    data.signatureAlgorithm = x509.SignatureAlgorithm != null ? x509.SignatureAlgorithm.FriendlyName : null;
                    data.validTo = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(x509.NotAfter);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(String.Format("Khong doc duoc certData CMC tra ve (certAlias={0}). {1}", rs.CertAlias, ex.Message));
            }
            return data;
        }

        private static DateTime? ReadNotAfter(string certBase64)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(certBase64)) return null;
                return new X509Certificate2(Convert.FromBase64String(certBase64.Trim())).NotAfter;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn("Khong doc duoc NotAfter cua CTS. " + ex.Message);
                return null;
            }
        }
    }

    /// <summary>Cau hinh nen tang CMC can cho tang nghiep vu (khong tra ve khoa bi mat)</summary>
    public static class CmcPlatformConfig
    {
        /// <summary>certAlias CKS Vien tren CMC HubCA (Inventec.Sign.Cmcca.CmcOrgCertAlias), dung ky PDF anh 2 mat CCCD</summary>
        public static string OrgCertAlias { get { return CmcConfigs.OrgCertAlias; } }
    }
}
