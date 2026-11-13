using EMR.BusinessManager.Processor;
using EMR.ConfigManager;
using EMR.HSMServer;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Sign.ViettelCa.Model;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml;

namespace EMR.BusinessManager.DocumentBO.EmrSign.SignXml09Bh
{
    /// <summary>
    /// Ký HSM file XML hồ sơ điều chỉnh mẫu 09/BH, sinh ra ĐÚNG profile chữ ký mà cổng giám định
    /// BHXH đã tiếp nhận (giống bản ký USB Token của FE). Xem Xml09BHHsmSigner để biết chi tiết profile.
    ///
    /// Vì sao tách khỏi EmrSignXmlBhytBehaviorSDO thay vì sửa nó:
    /// luồng SignXmlBhyt dùng Inventec.Common.SignFile.SignData.SignHashXml130 - profile khác hẳn
    /// (1 Reference URI="" + Transform enveloped-signature, không có Object/SigningTime). Đang có
    /// client khác gọi luồng đó nên không đổi hành vi của nó, dựng endpoint riêng cho mẫu 09/BH.
    ///
    /// Credential HSM do client gửi trong body (XmlConfigDataSDO), luồng này KHÔNG tra EMR_SIGNER.
    /// </summary>
    class EmrSignXml09BhBehaviorSDO : BusinessBase, IExecute
    {
        private SignXml09BhSDO entity;
        private string recentSignedData;
        private IHSMServer hsmServer;
        private SignerAuthProcessor signerAuthProcessor;

        /// <summary>Thông điệp lỗi từ HSM/bước ký, để gộp vào message trả ra cho người dùng.</summary>
        private string signErrorMessage;

        internal EmrSignXml09BhBehaviorSDO(SignXml09BhSDO data)
            : base()
        {
            this.Init(data);
        }

        internal EmrSignXml09BhBehaviorSDO(CommonParam param, SignXml09BhSDO data)
            : base(param)
        {
            this.Init(data);
        }

        private void Init(SignXml09BhSDO data)
        {
            this.entity = data;
            this.signerAuthProcessor = new SignerAuthProcessor(param);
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
                    resultData = this.recentSignedData;
                }
                else
                {
                    result = false;
                    resultData = null;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
                resultData = null;
            }
            return result;
        }

        private bool Run()
        {
            bool result = false;
            try
            {
                LogSystem.Info("Begin EmrSignXml09BhBehavior");

                bool valid = true;
                XmlDocument xmlDocument = null;
                EmrSignCFG.HSMIntegrateOption signType = EmrSignCFG.HSMIntegrateOption.HSM_VNPT;

                valid = valid && IsNotNull(this.entity);
                valid = valid && this.ValidData(this.entity, ref xmlDocument, ref signType);

                if (valid)
                {
                    X509Certificate2 certificate = null;
                    valid = valid && this.InitHsm(signType, ref certificate);

                    if (valid)
                    {
                        string errorMessage = null;
                        bool signed = Xml09BHHsmSigner.Sign(
                            xmlDocument,
                            certificate,
                            this.entity.SignatureTagName,
                            this.entity.ReferenceTagName,
                            this.SignHashByHsm,
                            ref errorMessage);

                        if (!signed)
                        {
                            // Uu tien thong diep cu the tu HSM neu co
                            string message = !String.IsNullOrWhiteSpace(this.signErrorMessage)
                                ? this.signErrorMessage
                                : errorMessage;
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KySoThatBai, message);
                            LogSystem.Error("Ky XML 09/BH qua HSM that bai: " + message);
                            return false;
                        }

                        byte[] signedBytes = Xml09BHHsmSigner.SaveWithoutBom(xmlDocument);
                        if (signedBytes == null || signedBytes.Length <= 0)
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KySoThatBai);
                            LogSystem.Error("Ghi file XML sau khi ky that bai");
                            return false;
                        }

                        this.recentSignedData = Convert.ToBase64String(signedBytes);
                        result = true;
                    }
                }

                if (!result)
                {
                    this.recentSignedData = null;
                }
                LogSystem.Info("End EmrSignXml09BhBehavior");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                this.recentSignedData = null;
            }
            return result;
        }

        private bool ValidData(SignXml09BhSDO data, ref XmlDocument xmlDocument, ref EmrSignCFG.HSMIntegrateOption signType)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (String.IsNullOrWhiteSpace(data.XmlBase64)) throw new ArgumentNullException("data.XmlBase64");
                if (data.ConfigData == null) throw new ArgumentNullException("data.ConfigData");
                if (data.ConfigData.HsmType <= 0) throw new ArgumentNullException("data.ConfigData.HsmType");

                byte[] rawXml = Convert.FromBase64String(data.XmlBase64);
                string xmlContent = RemoveByteOrderMark(Encoding.UTF8.GetString(rawXml));

                // PreserveWhitespace = true la BAT BUOC: neu de false, .NET chuan hoa lai khoang trang
                // khi ghi ra file -> digest tinh luc ky khac digest luc cong BHXH kiem tra -> "Ky sai".
                xmlDocument = new XmlDocument();
                xmlDocument.PreserveWhitespace = true;
                xmlDocument.LoadXml(xmlContent);

                signType = (EmrSignCFG.HSMIntegrateOption)data.ConfigData.HsmType;
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, EMR.LibraryBug.Bug.Enum.Common__ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (FormatException ex)
            {
                BugUtil.SetBugCode(param, EMR.LibraryBug.Bug.Enum.Common__DuLieuDauVaoKhongHopLe);
                LogSystem.Warn("XmlBase64 khong phai base64 hop le", ex);
                valid = false;
            }
            catch (XmlException ex)
            {
                BugUtil.SetBugCode(param, EMR.LibraryBug.Bug.Enum.Common__DuLieuDauVaoKhongHopLe);
                LogSystem.Warn("Noi dung khong phai XML hop le", ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Khởi tạo processor HSM theo cấu hình client gửi lên và lấy chứng thư để dựng KeyInfo.
        /// Lưu ý: luồng này KHÔNG dùng nhánh riêng của VinHsm (SignXmlBhxh) như SignXmlBhyt, vì
        /// nhánh đó tự dựng profile XMLDSig của nó, không ra được profile 09/BH. Mọi provider đều
        /// đi qua IHSMServer.SignHash để phần cấu trúc do Xml09BHHsmSigner kiểm soát hoàn toàn.
        /// </summary>
        private bool InitHsm(EmrSignCFG.HSMIntegrateOption signType, ref X509Certificate2 certificate)
        {
            bool valid = true;
            try
            {
                // Mot so processor (vd Viettel) doc signHashData.documents trong constructor -> phai co san.
                SignHashData signHashData = new SignHashData();
                signHashData.documents = new List<Document>() { new Document(1, "Ky XML 09/BH") };

                HSMData dataProcess = new HSMData
                {
                    Key = this.entity.ConfigData.HsmSerialNumber,
                    Cmnd = this.entity.ConfigData.IdentityNumber,
                    Id = this.entity.ConfigData.HsmUserCode,
                    Password = this.entity.ConfigData.Password,
                    SecretKey = this.entity.ConfigData.SecretKey,
                    HsmUserCode = this.entity.ConfigData.HsmUserCode,
                    signHashData = signHashData
                };
                dataProcess.UpdateAuthen = this.signerAuthProcessor.UpdateAuthen;
                dataProcess.GetAuthenJson = this.signerAuthProcessor.GetAuthenJson;

                this.hsmServer = HSMServer.HSMFactory.GetProcessor(param, dataProcess, signType);
                if (this.hsmServer == null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__KetNoiServerKyHSMThatBaiVuiLongLienHQuanTri);
                    LogSystem.Error("HSMFactory khong tao duoc processor cho HsmType = " + this.entity.ConfigData.HsmType);
                    return false;
                }

                string certBase64 = null;
                string certError = null;
                try
                {
                    certBase64 = this.hsmServer.GetCertificate();
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(ex);
                    certError = (ex.InnerException ?? ex).Message;
                    certBase64 = null;
                }

                if (String.IsNullOrWhiteSpace(certBase64))
                {
                    // Kem theo nguyen nhan cu the de nguoi dung/tester biet phai sua thong tin nao,
                    // thay vi chi thay cau chung "Khong lay duoc chu ky so".
                    // KHONG dua Password/SecretKey vao thong diep hay log.
                    if (String.IsNullOrWhiteSpace(certError) && param != null && param.Messages != null && param.Messages.Count > 0)
                    {
                        certError = String.Join(" | ", param.Messages);
                    }
                    string detail = String.Format("HSM={0}, serial={1}, userCode={2}, cccd={3}{4}",
                        this.entity.ConfigData.HsmType,
                        this.entity.ConfigData.HsmSerialNumber,
                        this.entity.ConfigData.HsmUserCode,
                        this.entity.ConfigData.IdentityNumber,
                        String.IsNullOrWhiteSpace(certError) ? "" : ", loi: " + certError);

                    // Them chi tiet thanh MOT MESSAGE RIENG, khong truyen vao SetMessage:
                    // template "Khong lay duoc chu ky so" khong co placeholder nen String.Format
                    // trong MessageUtil.SetMessage se bo qua tham so phu -> mat thong tin chan doan.
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongLayDuocChuKySo);
                    if (param != null && param.Messages != null)
                    {
                        param.Messages.Add("Chi tiet: " + detail);
                    }
                    LogSystem.Error("Khong lay duoc chung thu tu HSM. " + detail);
                    return false;
                }

                try
                {
                    certificate = new X509Certificate2(Convert.FromBase64String(certBase64));
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(ex);
                    certificate = null;
                }

                if (certificate == null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__ChuKySoKhongChinhXac);
                    LogSystem.Error("Chung thu HSM tra ve khong doc duoc. HsmType, Serial: "
                        + this.entity.ConfigData.HsmType + ", " + this.entity.ConfigData.HsmSerialNumber);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Gửi hash SHA-256 thô của SignedInfo cho HSM và nhận chữ ký RSA thô.
        /// Giữ đúng hợp đồng đang dùng ở EmrSignXmlBhytBehaviorSDO/SignHashXml130:
        /// hash được đổi sang chuỗi HEX trước khi gọi IHSMServer.SignHash.
        /// </summary>
        private byte[] SignHashByHsm(byte[] signedInfoHash)
        {
            try
            {
                string hexHash = ConvertUtil.ByteArrayToHexString(signedInfoHash);
                string response = this.hsmServer.SignHash(hexHash);

                if (String.IsNullOrWhiteSpace(response))
                {
                    // Cac processor HSM day thong diep loi vao param.Messages roi tra null
                    this.signErrorMessage = (param != null && param.Messages != null && param.Messages.Count > 0)
                        ? String.Join(" | ", param.Messages)
                        : "HSM khong tra ve chu ky.";
                    LogSystem.Error("IHSMServer.SignHash tra ve rong. " + this.signErrorMessage);
                    return null;
                }

                byte[] signature = ParseSignature(response);
                if (signature == null)
                {
                    this.signErrorMessage = "Khong doc duoc chu ky HSM tra ve (khong phai base64 va cung khong phai hex).";
                    LogSystem.Error(this.signErrorMessage + " response.Length = " + response.Length);
                }
                return signature;
            }
            catch (Exception ex)
            {
                this.signErrorMessage = ex.Message;
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Chữ ký HSM trả về thường là base64; một số provider trả HEX. Thử base64 trước rồi tới hex.
        /// </summary>
        private static byte[] ParseSignature(string response)
        {
            string value = response.Trim();
            try
            {
                return Convert.FromBase64String(value);
            }
            catch (FormatException)
            {
                // khong phai base64, thu hex
            }

            try
            {
                if (value.Length % 2 == 0)
                {
                    byte[] bytes = new byte[value.Length / 2];
                    for (int i = 0; i < bytes.Length; i++)
                    {
                        bytes[i] = Convert.ToByte(value.Substring(i * 2, 2), 16);
                    }
                    return bytes;
                }
            }
            catch (Exception)
            {
                // khong phai hex
            }
            return null;
        }

        private static string RemoveByteOrderMark(string xml)
        {
            if (String.IsNullOrEmpty(xml)) return xml;
            string bom = Encoding.UTF8.GetString(Encoding.UTF8.GetPreamble());
            if (xml.StartsWith(bom, StringComparison.Ordinal))
            {
                return xml.Substring(bom.Length);
            }
            // Truong hop chuoi bat dau bang ky tu U+FEFF
            return xml.TrimStart('﻿');
        }

        void IExecute.Rollback()
        {

        }
    }
}
