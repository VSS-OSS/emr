using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class SignXmlBhytSDO
    {
        public string XmlBase64 { get; set; }
        public string TagStoreSignatureValue { get; set; }
        public XmlConfigDataSDO ConfigData { get; set; }

        /// <summary>
        /// Tài khoản sở hữu phiên ký (người ký thật), dùng khi một tài khoản khác ký hộ.
        /// Bỏ trống: ký như cũ theo phiên của tài khoản gọi API.
        /// Có giá trị và khác tài khoản gọi API (chỉ hỗ trợ HSM Viettel): chỉ ký bằng phiên đã lưu
        /// của tài khoản này, không mở phiên mới.
        /// </summary>
        public string SignerLoginname { get; set; }
    }

    public class XmlConfigDataSDO
    {
        public long HsmType { get; set; }
        public string HsmUserCode { get; set; }
        public string Password { get; set; }
        public string SecretKey { get; set; }
        public string IdentityNumber { get; set; }
        public string HsmSerialNumber { get; set; }
    }
}
