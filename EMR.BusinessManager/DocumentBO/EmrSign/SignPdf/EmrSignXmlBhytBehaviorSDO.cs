using EMR.BusinessManager.Processor;
using EMR.ConfigManager;
using EMR.HSMServer;
using EMR.SDO;
using EMR.UTILITY;
using Inventec.Backend.MANAGER;
using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Sign.ViettelCa.Model;
using Inventec.Sign.VinHsmca;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace EMR.BusinessManager.DocumentBO.EmrSign.SignPdf
{
    class EmrSignXmlBhytBehaviorSDO : BusinessBase, IExecute
    {
        //Ma VinHSM tra khi chu ky HMAC cua yeu cau khong hop le (vCong 63027)
        private const int VINHSM_STATUS_HMAC_INVALID = 2010;

        private SignXmlBhytSDO entity;
        private string recentSignedData;
        private IHSMServer hsmServer;
        private SignerAuthProcessor signerAuthProcessor;

        internal EmrSignXmlBhytBehaviorSDO(SignXmlBhytSDO data)
            : base()
        {
            this.Init(data);
        }

        internal EmrSignXmlBhytBehaviorSDO(CommonParam param, SignXmlBhytSDO data)
            : base(param)
        {
            this.Init(data);
        }

        private void Init(SignXmlBhytSDO data)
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
                    resultData = recentSignedData;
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
            }
            return result;
        }

        private bool Run()
        {
            bool result = false;
            try
            {
                LogSystem.Info("Begin EmrSignXmlBhytBehavior");

                bool valid = true;
                XmlDocument xmlDocument = null;
                string tagStoreSignatureValue = null;
                EmrSignCFG.HSMIntegrateOption signType = EmrSignCFG.HSMIntegrateOption.HSM_VNPT;
                valid = valid && IsNotNull(this.entity);
                valid = valid && ValidData(this.entity, ref xmlDocument, ref tagStoreSignatureValue, ref signType);
                if (valid)
                {
                    string delegatedSignerLoginname = GetDelegatedSignerLoginname(signType, tagStoreSignatureValue);

                    if (signType == EmrSignCFG.HSMIntegrateOption.HSM_VINHSM)
                    {
                        string secret = String.IsNullOrWhiteSpace(this.entity.ConfigData.SecretKey)
                                            ? this.entity.ConfigData.HsmSerialNumber
                                            : this.entity.ConfigData.SecretKey;

                        string xpathSign = string.IsNullOrWhiteSpace(tagStoreSignatureValue) ? "" : "//" + tagStoreSignatureValue;
                        var vinHsmSigner = new Inventec.Sign.VinHsmca.SignProcessor();
                        var rs = vinHsmSigner.SignXmlBhxh(
                            this.entity.XmlBase64,
                            this.entity.ConfigData.HsmUserCode,
                            secret,
                            Guid.NewGuid().ToString(),
                            "",
                            xpathSign);

                        //vCong 63027: VinHSM tra 2010 "Chu ky HMAC khong hop le" khi 2 luot ky gui trung luc (da sua goc trong Inventec.Sign.VinHsmca),
                        //van gui lai 1 lan de 1 hồ sơ trong lo xuat XML khong hong vi loi thoang qua
                        if (rs != null && !rs.Success && rs.Status == VINHSM_STATUS_HMAC_INVALID)
                        {
                            LogSystem.Warn("SignXmlBhxh: VinHSM tra " + VINHSM_STATUS_HMAC_INVALID + " (HMAC khong hop le), gui lai lan 2. appid=" + this.entity.ConfigData.HsmUserCode);
                            rs = vinHsmSigner.SignXmlBhxh(
                                this.entity.XmlBase64,
                                this.entity.ConfigData.HsmUserCode,
                                secret,
                                Guid.NewGuid().ToString(),
                                "",
                                xpathSign);
                        }

                        if (rs == null || !rs.Success || string.IsNullOrWhiteSpace(rs.ResponseData))
                        {
                            //vCong 63027: dien ly do VinHSM tra ve vao "Ky so that bai. {0}" de may tram hien duoc nguyen nhan
                            string reason = rs != null && !string.IsNullOrWhiteSpace(rs.ErrorMessage) ? rs.ErrorMessage : vinHsmSigner.LastErrorMessage;
                            if (string.IsNullOrWhiteSpace(reason) && rs != null) reason = rs.Message;
                            if (string.IsNullOrWhiteSpace(reason)) reason = "VinHSM không trả dữ liệu ký";
                            LogSystem.Error("SignXmlBhxh that bai: " + reason);
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KySoThatBai, reason);
                            return false;
                        }
                        recentSignedData = rs.ResponseData;
                        return true;
                    }

                    X509Certificate2 certificate = null;

                    SignHashData signHashData = new SignHashData();
                    signHashData.documents = new List<Document>() { new Document(1, "Ký XML") };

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

                    if (!String.IsNullOrWhiteSpace(delegatedSignerLoginname))
                    {
                        //ký hộ: đọc/ghi phiên theo người ký thật, chỉ dùng phiên đã lưu, không mở phiên mới
                        string signerLoginname = delegatedSignerLoginname;
                        dataProcess.IsUseSavedSessionOnly = true;
                        dataProcess.GetAuthenJson = hsmType => signerAuthProcessor.GetAuthenJson(hsmType, signerLoginname);
                        dataProcess.UpdateAuthen = (jsonAuthen, expiredTime, hsmType, isDelete) => signerAuthProcessor.UpdateAuthen(jsonAuthen, expiredTime, hsmType, isDelete, signerLoginname);
                    }
                    else
                    {
                        dataProcess.UpdateAuthen = signerAuthProcessor.UpdateAuthen;
                        dataProcess.GetAuthenJson = signerAuthProcessor.GetAuthenJson;
                    }
                    hsmServer = HSMServer.HSMFactory.GetProcessor(param, dataProcess, signType);
                    if (hsmServer == null)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.Common__KetNoiServerKyHSMThatBaiVuiLongLienHQuanTri);
                        throw new Exception("IsReadySign is false");
                    }

                    string certBase64 = null;
                    try
                    {
                        certBase64 = this.hsmServer.GetCertificate();
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(ex);
                        certBase64 = null;
                    }

                    if (String.IsNullOrWhiteSpace(certBase64))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.EmrSign__KhongLayDuocChuKySo);
                        throw new Exception("Khong lay duoc chu ky so. " + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => this.entity), this.entity));
                    }

                    try
                    {
                        certificate = new X509Certificate2(Convert.FromBase64String(certBase64));
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(ex);
                        LogSystem.Error("certBase64: " + certBase64);
                    }

                    // FIX "Ky sai" tren Cong giam dinh BHXH (ma loi 125):
                    // .NET SignedXml khi canonical-hoa SignedInfo KHONG bao gom cac namespace ke thua tu the cha
                    // (xmlns:xsd, xmlns:xsi do XmlSerializer tu them vao the goc GIAMDINHHS).
                    // Verifier chuan ben Cong BHXH (Java) thi CO bao gom => digest SignedInfo lech nhau => bao "Ky sai".
                    // 2 namespace nay khong duoc su dung o bat ky element nao trong file 4210 nen bo di hoan toan an toan,
                    // va phai bo TRUOC khi ky.
                    //RemoveUnusedRootNamespaces(xmlDocument);

                    bool SignResult = Inventec.Common.SignFile.SignData.SignHashXml130(xmlDocument, certificate, tagStoreSignatureValue, signData);
                    if (!SignResult)
                    {
                        throw new Exception(param.Messages.FirstOrDefault() ?? "Ký số thất bại");
                    }
                    using (StringWriter stringWriter = new StringWriter())
                    {
                        using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter))
                        {
                            xmlDocument.WriteTo(xmlWriter);
                            xmlWriter.Flush();
                            byte[] bytes = Encoding.UTF8.GetBytes(stringWriter.GetStringBuilder().ToString());

                            recentSignedData = Convert.ToBase64String(bytes);
                        }
                    }
                    result = true;
                }
                else
                {
                    result = false;
                    recentSignedData = null;
                }
                LogSystem.Info("End EmrSignXmlBhytBehavior");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
                recentSignedData = null;
            }
            return result;
        }

        private string signData(string hashData)
        {
            string encodeData = ConvertUtil.ByteArrayToHexString(Convert.FromBase64String(hashData));

            var response = this.hsmServer.SignHash(encodeData);
            if (string.IsNullOrEmpty(response))
            {
                //không trả null: SignHashXml130 không kiểm tra giá trị rỗng, sẽ chèn chữ ký có SignatureValue rỗng
                //mà vẫn báo thành công. Ném lỗi để SignHashXml130 trả false và API trả lỗi cho client.
                throw new Exception(param.Messages.FirstOrDefault() ?? "Ký số thất bại");
            }
            return response;
        }

        /// <summary>
        /// Xác định yêu cầu ký hộ (SignerLoginname khác tài khoản gọi API).
        /// - Không gửi SignerLoginname, trùng tài khoản gọi, hoặc HSM khác Viettel: trả null, ký như cũ.
        /// - HSM Viettel và SignerLoginname khác tài khoản gọi: trả SignerLoginname (người ký thật),
        ///   ký bằng phiên đã lưu của người này, và ghi log đối soát.
        /// </summary>
        private string GetDelegatedSignerLoginname(EmrSignCFG.HSMIntegrateOption signType, string tagStoreSignatureValue)
        {
            string requested = this.entity.SignerLoginname != null ? this.entity.SignerLoginname.Trim() : null;
            if (String.IsNullOrWhiteSpace(requested))
            {
                return null;
            }

            string caller = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
            if (String.Equals(requested, caller, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            if (signType != EmrSignCFG.HSMIntegrateOption.HSM_VIETELCA)
            {
                LogSystem.Info("SignXmlBhyt: bo qua SignerLoginname vi ky ho chi ho tro HSM Viettel. caller=" + caller
                    + ", signer=" + requested + ", HsmType=" + (long)signType);
                return null;
            }

            LogSystem.Info("SignXmlBhyt KY HO: caller=" + caller
                + ", signer=" + requested
                + ", HsmUserCode=" + this.entity.ConfigData.HsmUserCode
                + ", tag=" + tagStoreSignatureValue
                + ", xmlSha256=" + ShortSha256(this.entity.XmlBase64));
            return requested;
        }

        /// <summary>16 ký tự đầu SHA256 của chuỗi, dùng đối soát log client - server mà không ghi nội dung hồ sơ.</summary>
        private static string ShortSha256(string value)
        {
            try
            {
                if (String.IsNullOrEmpty(value)) return "";
                using (var sha = System.Security.Cryptography.SHA256.Create())
                {
                    byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(value));
                    return BitConverter.ToString(hash).Replace("-", "").Substring(0, 16).ToLower();
                }
            }
            catch
            {
                return "";
            }
        }

        private bool ValidData(SignXmlBhytSDO data, ref XmlDocument xmlDocument, ref string tagStoreSignatureValue, ref EmrSignCFG.HSMIntegrateOption signType)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentException("data");
                if (String.IsNullOrWhiteSpace(data.XmlBase64)) throw new ArgumentException("data.XmlBase64");
                if (data.ConfigData == null) throw new ArgumentException("data.ConfigData");
                if (data.ConfigData.HsmType <= 0) throw new ArgumentException("data.ConfigData.HsmType");

                string xmlContent = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(data.XmlBase64));

                //doc thanh XML. doc loi se exception
                xmlDocument = new XmlDocument();
                xmlDocument.PreserveWhitespace = false;
                xmlDocument.LoadXml(xmlContent);

                tagStoreSignatureValue = (data.TagStoreSignatureValue ?? "").Trim();

                //khong co the luu chu ky thi lay the ngoai cung
                if (String.IsNullOrWhiteSpace(tagStoreSignatureValue))
                {
                    tagStoreSignatureValue = GetRootTagName(xmlContent);
                }

                signType = (EmrSignCFG.HSMIntegrateOption)this.entity.ConfigData.HsmType;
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
        /// Bo cac khai bao namespace o the goc KHONG duoc su dung boi bat ky prefix nao trong tai lieu
        /// (dien hinh la xmlns:xsd, xmlns:xsi do XmlSerializer cua .NET tu sinh ra).
        /// Cac namespace ke thua thua nay la nguyen nhan lam .NET SignedXml va verifier chuan tinh
        /// digest SignedInfo khac nhau -> Cong BHXH bao "Ky sai".
        /// </summary>
        private void RemoveUnusedRootNamespaces(XmlDocument xmlDocument)
        {
            try
            {
                if (xmlDocument == null || xmlDocument.DocumentElement == null) return;
                XmlElement root = xmlDocument.DocumentElement;

                // Thu thap cac khai bao namespace (xmlns:prefix=...) dang dat tren the goc
                List<XmlAttribute> nsDecls = new List<XmlAttribute>();
                foreach (XmlAttribute attr in root.Attributes)
                {
                    // attr.Prefix == "xmlns" nghia la dang la khai bao namespace co prefix, vd xmlns:xsd
                    if (attr.Prefix == "xmlns")
                    {
                        nsDecls.Add(attr);
                    }
                }

                foreach (XmlAttribute attr in nsDecls)
                {
                    string prefix = attr.LocalName; // vd "xsd", "xsi"
                    if (!IsPrefixUsed(root, prefix))
                    {
                        root.Attributes.Remove(attr);
                    }
                }
            }
            catch (Exception ex)
            {
                // Khong duoc lam hong luong ky neu buoc don dep nay loi
                Inventec.Common.Logging.LogSystem.Warn("RemoveUnusedRootNamespaces loi: " + ex.Message);
            }
        }

        /// <summary>
        /// Kiem tra prefix namespace co thuc su duoc su dung boi element hoac attribute nao trong cay khong.
        /// </summary>
        private bool IsPrefixUsed(XmlNode node, string prefix)
        {
            if (node == null) return false;

            if (node.NodeType == XmlNodeType.Element || node.NodeType == XmlNodeType.Attribute)
            {
                if (node.Prefix == prefix) return true;
            }

            if (node.Attributes != null)
            {
                foreach (XmlAttribute attr in node.Attributes)
                {
                    // bo qua chinh cac khai bao namespace (xmlns / xmlns:xxx)
                    if (attr.Prefix == "xmlns" || attr.Name == "xmlns") continue;
                    if (attr.Prefix == prefix) return true;
                }
            }

            foreach (XmlNode child in node.ChildNodes)
            {
                if (IsPrefixUsed(child, prefix)) return true;
            }

            return false;
        }

        private string GetRootTagName(string xmlContent)
        {
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.PreserveWhitespace = false;
            xmlDocument.LoadXml(xmlContent);
            return xmlDocument.DocumentElement.Name;
        }

        void IExecute.Rollback()
        {

        }
    }
}
