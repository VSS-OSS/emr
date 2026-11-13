using Inventec.Common.Logging;
using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;

namespace EMR.BusinessManager.DocumentBO.EmrSign.SignXml09Bh
{
    /// <summary>
    /// Ký XML hồ sơ điều chỉnh mẫu 09/BH bằng HSM, tạo ra ĐÚNG profile mà cổng giám định BHXH
    /// đã tiếp nhận. Đây là bản port của FE
    /// (HIS.Desktop.Plugins.HisImportXmlAdjust\Sign\Xml09BHSigner.cs - đường USB Token),
    /// giữ nguyên từng chi tiết cấu trúc:
    ///
    ///   Signature Id = "CHUKYDONVI-&lt;tagId&gt;"          (tagId = attribute Id của thẻ TT_HOSO)
    ///   CanonicalizationMethod = c14n 20010315
    ///   SignatureMethod        = rsa-sha256
    ///   Reference[0] URI="#Object-CHUKYDONVI-&lt;tagId&gt;"  KHÔNG Transform  (chứa SigningTime)
    ///   Reference[1] URI="#&lt;tagId&gt;"                     KHÔNG Transform  (trỏ vào TT_HOSO)
    ///   KeyInfo/X509Data = X509SubjectName + X509Certificate
    ///   Object Id="Object-CHUKYDONVI-&lt;tagId&gt;" chứa SignatureProperties/SignatureProperty/SigningTime
    ///           (các thẻ này nằm NGOÀI namespace xmldsig -> serialize ra xmlns="")
    ///
    /// KHÁC bản USB duy nhất ở NGUỒN KHÓA:
    ///   - USB: có private key cục bộ (cert.GetRSAPrivateKey()) nên gọi thẳng ComputeSignature().
    ///   - HSM: KHÔNG có private key cục bộ. SignedXml.ComputeSignature() bắt buộc phải có
    ///     SigningKey là khóa cục bộ nên không dùng được. Thay vào đó phải làm đúng 4 bước mà
    ///     ComputeSignature() làm bên trong:
    ///       1) BuildDigestedReferences()      -> tính DigestValue cho từng Reference
    ///       2) GetC14NDigest(SHA256)          -> lấy hash của SignedInfo đã canonical hóa
    ///       3) gửi hash cho HSM               -> nhận chữ ký RSA thô
    ///       4) gán vào Signature.SignatureValue
    ///
    /// Vì sao dùng reflection: hai method trên là private nhưng chính là thứ ComputeSignature()
    /// gọi bên trong, nên kết quả GIỐNG BYTE với đường ký thông thường. Đã kiểm chứng trên
    /// .NET Framework 4.8: SignatureValue trùng khớp hoàn toàn với ComputeSignature() và
    /// SignedXml.CheckSignature() trả về true.
    ///
    /// TUYỆT ĐỐI KHÔNG tự canonical hóa SignedInfo.GetXml() bằng XmlDsigC14NTransform:
    /// khi load lại qua OuterXml sang document mới, canonical form MẤT các khai báo namespace
    /// kế thừa từ thẻ gốc (ví dụ xmlns:xsd, xmlns:xsi do XmlSerializer sinh ra trên GIAMDINHHS)
    /// -> hash lệch -> chữ ký sai. Đã kiểm chứng: cách tự canonical hóa cho CheckSignature = false,
    /// trong khi GetC14NDigest cho true.
    /// </summary>
    internal static class Xml09BHHsmSigner
    {
        internal const string TAG_CHUKYDONVI = "CHUKYDONVI";
        internal const string TAG_TT_HOSO = "TT_HOSO";

        private const string DIGEST_SHA256 = "http://www.w3.org/2001/04/xmlenc#sha256";
        private const string SIGNATURE_RSA_SHA256 = "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256";

        /// <summary>
        /// Ký tài liệu XML tại chỗ (chèn thẻ Signature vào trong thẻ chữ ký).
        /// </summary>
        /// <param name="doc">Tài liệu đã load với PreserveWhitespace = true.</param>
        /// <param name="certificate">Chứng thư lấy từ HSM (chỉ cần phần public để dựng KeyInfo).</param>
        /// <param name="signatureTagName">Thẻ chứa chữ ký, mặc định CHUKYDONVI.</param>
        /// <param name="referenceTagName">Thẻ mà Reference thứ hai trỏ tới, mặc định TT_HOSO.</param>
        /// <param name="signHash">Hàm ký: nhận hash SHA-256 thô (32 byte), trả chữ ký RSA thô.</param>
        /// <param name="errorMessage">Thông điệp lỗi để caller đưa lên người dùng.</param>
        internal static bool Sign(XmlDocument doc, X509Certificate2 certificate, string signatureTagName,
            string referenceTagName, Func<byte[], byte[]> signHash, ref string errorMessage)
        {
            try
            {
                if (doc == null)
                {
                    errorMessage = "Khong co tai lieu XML can ky.";
                    return false;
                }
                if (certificate == null)
                {
                    errorMessage = "Khong co chung thu so de dung KeyInfo.";
                    return false;
                }
                if (signHash == null)
                {
                    errorMessage = "Khong co ham ky hash.";
                    return false;
                }

                string tagSignature = String.IsNullOrWhiteSpace(signatureTagName) ? TAG_CHUKYDONVI : signatureTagName.Trim();
                string tagReference = String.IsNullOrWhiteSpace(referenceTagName) ? TAG_TT_HOSO : referenceTagName.Trim();

                XmlElement referenceElement = FirstElement(doc, tagReference);
                if (referenceElement == null)
                {
                    errorMessage = "File XML khong co the " + tagReference + ".";
                    return false;
                }

                string tagId = referenceElement.GetAttribute("Id");
                if (String.IsNullOrEmpty(tagId))
                {
                    tagId = "Id-" + Guid.NewGuid().ToString("N");
                    referenceElement.SetAttribute("Id", tagId);
                }

                XmlElement signatureHolder = FirstElement(doc, tagSignature);
                if (signatureHolder == null)
                {
                    errorMessage = "File XML khong co the " + tagSignature + ".";
                    return false;
                }
                signatureHolder.IsEmpty = false;
                signatureHolder.RemoveAll(); 

                string signatureId = tagSignature + "-" + tagId;
                string objectId = "Object-" + signatureId;

                SignedXml signedXml = new SignedXml(doc);
                signedXml.Signature.Id = signatureId;
                signedXml.SignedInfo.CanonicalizationMethod = SignedXml.XmlDsigC14NTransformUrl;
                signedXml.SignedInfo.SignatureMethod = SIGNATURE_RSA_SHA256;

                DataObject dataObject = new DataObject();
                dataObject.Id = objectId;
                dataObject.Data = BuildSignatureProperties(doc, signatureId);
                signedXml.AddObject(dataObject);

                Reference refObject = new Reference("#" + objectId);
                refObject.DigestMethod = DIGEST_SHA256;
                signedXml.AddReference(refObject);

                Reference refTag = new Reference("#" + tagId);
                refTag.DigestMethod = DIGEST_SHA256;
                signedXml.AddReference(refTag);

                KeyInfo keyInfo = new KeyInfo();
                KeyInfoX509Data x509Data = new KeyInfoX509Data(certificate);
                x509Data.AddSubjectName(certificate.Subject);
                keyInfo.AddClause(x509Data);
                signedXml.KeyInfo = keyInfo;
                byte[] signedInfoHash = ComputeSignedInfoHash(signedXml, ref errorMessage);
                if (signedInfoHash == null)
                {
                    return false;
                }

                byte[] signatureValue = signHash(signedInfoHash);
                if (signatureValue == null || signatureValue.Length <= 0)
                {
                    if (String.IsNullOrWhiteSpace(errorMessage))
                    {
                        errorMessage = "HSM khong tra ve chu ky.";
                    }
                    return false;
                }
                if (!VerifySignatureLength(certificate, signatureValue, ref errorMessage))
                {
                    return false;
                }

                signedXml.Signature.SignatureValue = signatureValue;

                signatureHolder.AppendChild(doc.ImportNode(signedXml.GetXml(), true));

                LogSystem.Info(String.Format(
                    "[KY_09BH_HSM] Da ky | tagSignature={0} | tagId={1} | serial={2} | subject={3} | sigLen={4}",
                    tagSignature, tagId, certificate.SerialNumber, certificate.Subject, signatureValue.Length));
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Tính DigestValue cho từng Reference rồi lấy hash của SignedInfo đã canonical hóa,
        /// bằng chính hai method nội bộ mà SignedXml.ComputeSignature() dùng.
        /// Nhờ vậy hash thu được giống byte với đường ký thông thường.
        /// </summary>
        private static byte[] ComputeSignedInfoHash(SignedXml signedXml, ref string errorMessage)
        {
            MethodInfo buildDigestedReferences = typeof(SignedXml).GetMethod("BuildDigestedReferences",
                BindingFlags.Instance | BindingFlags.NonPublic);
            MethodInfo getC14NDigest = typeof(SignedXml).GetMethod("GetC14NDigest",
                BindingFlags.Instance | BindingFlags.NonPublic);

            if (buildDigestedReferences == null || getC14NDigest == null)
            {
                errorMessage = "Runtime .NET nay khong co SignedXml.BuildDigestedReferences/GetC14NDigest "
                    + "nen khong ky HSM duoc theo profile 09/BH. Lien he quan tri he thong.";
                LogSystem.Error("Thieu method noi bo SignedXml: BuildDigestedReferences="
                    + (buildDigestedReferences != null) + ", GetC14NDigest=" + (getC14NDigest != null));
                return null;
            }

            try
            {
                buildDigestedReferences.Invoke(signedXml, null);
            }
            catch (Exception ex)
            {
                Exception real = ex.InnerException ?? ex;
                errorMessage = "Khong tinh duoc digest cua cac Reference: " + real.Message;
                LogSystem.Error(real);
                return null;
            }

            try
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] hash = (byte[])getC14NDigest.Invoke(signedXml, new object[] { sha256 });
                    if (hash == null || hash.Length <= 0)
                    {
                        errorMessage = "Khong tinh duoc hash cua SignedInfo.";
                        return null;
                    }
                    return hash;
                }
            }
            catch (Exception ex)
            {
                Exception real = ex.InnerException ?? ex;
                errorMessage = "Khong canonical hoa duoc SignedInfo: " + real.Message;
                LogSystem.Error(real);
                return null;
            }
        }

        private static bool VerifySignatureLength(X509Certificate2 certificate, byte[] signatureValue, ref string errorMessage)
        {
            try
            {
                RSACryptoServiceProvider publicKey = certificate.PublicKey != null
                    ? certificate.PublicKey.Key as RSACryptoServiceProvider
                    : null;
                if (publicKey == null)
                {
                    // Khong doi chieu duoc thi cho di tiep, chi ghi log.
                    LogSystem.Warn("Khong lay duoc RSA public key tu chung thu de doi chieu do dai chu ky.");
                    return true;
                }

                int expected = publicKey.KeySize / 8;
                if (signatureValue.Length != expected)
                {
                    errorMessage = String.Format(
                        "Chu ky HSM tra ve dai {0} byte, trong khi chu ky RSA cua chung thu {1} bit phai dai {2} byte. "
                        + "Rat co the HSM tra ve PKCS#7/CMS chu khong phai chu ky tho, khong dung duoc cho SignatureValue cua XMLDSig.",
                        signatureValue.Length, publicKey.KeySize, expected);
                    LogSystem.Error(errorMessage);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return true;
            }
        }

        /// <summary>
        /// Dựng &lt;SignatureProperties&gt;&lt;SignatureProperty&gt;&lt;SigningTime&gt; nằm ngoài namespace xmldsig.
        /// Trả về XmlNodeList để gán vào DataObject.Data.
        /// </summary>
        private static XmlNodeList BuildSignatureProperties(XmlDocument doc, string signatureId)
        {
            XmlElement holder = doc.CreateElement("holder");
            XmlElement properties = doc.CreateElement("SignatureProperties");
            XmlElement property = doc.CreateElement("SignatureProperty");
            property.SetAttribute("Target", "#" + signatureId);
            property.SetAttribute("Id", "SignatureProperty-" + signatureId);
            XmlElement signingTime = doc.CreateElement("SigningTime");
            signingTime.InnerText = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
            property.AppendChild(signingTime);
            properties.AppendChild(property);
            holder.AppendChild(properties);
            return holder.ChildNodes;
        }

        private static XmlElement FirstElement(XmlDocument doc, string name)
        {
            XmlNodeList nodes = doc.GetElementsByTagName(name);
            return (nodes != null && nodes.Count > 0) ? nodes[0] as XmlElement : null;
        }

        /// <summary>
        /// Ghi tài liệu ra byte: UTF-8 KHÔNG BOM, không indent (thêm khoảng trắng là hỏng digest),
        /// giữ khai báo XML. Giống hệt cách FE ghi file sau khi ký.
        /// Lưu ý: luồng SignXmlBhyt cũ ghi bằng XmlWriter.Create(StringWriter) nên khai báo XML
        /// thành encoding="utf-16" dù byte lại là UTF-8 - đây là lỗi, không lặp lại ở đây.
        /// </summary>
        internal static byte[] SaveWithoutBom(XmlDocument doc)
        {
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = false;
            settings.OmitXmlDeclaration = false;
            settings.Encoding = new UTF8Encoding(false);

            using (MemoryStream ms = new MemoryStream())
            {
                using (XmlWriter writer = XmlWriter.Create(ms, settings))
                {
                    doc.Save(writer);
                }
                return ms.ToArray();
            }
        }
    }
}
