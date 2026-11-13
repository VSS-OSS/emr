using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    /// <summary>
    /// Input cho API SignXml09Bh: ký HSM file XML hồ sơ điều chỉnh mẫu 09/BH.
    /// Sinh ra ĐÚNG profile chữ ký mà cổng giám định BHXH đã tiếp nhận - giống hệt bản ký bằng
    /// USB Token ở FE (HIS.Desktop.Plugins.HisImportXmlAdjust\Sign\Xml09BHSigner.cs),
    /// chỉ khác nguồn khóa là HSM.
    ///
    /// Dùng lại XmlConfigDataSDO của luồng SignXmlBhyt để FE không phải dựng thêm kiểu dữ liệu mới.
    /// </summary>
    public class SignXml09BhSDO
    {
        /// <summary>File XML 09/BH chưa ký, dạng base64 của nội dung UTF-8.</summary>
        public string XmlBase64 { get; set; }

        /// <summary>Thông tin chứng thư/HSM do client gửi lên (serial, user code, password, secret key...).</summary>
        public XmlConfigDataSDO ConfigData { get; set; }

        /// <summary>
        /// Tên thẻ chứa chữ ký. Bỏ trống thì dùng CHUKYDONVI (mặc định của mẫu 09/BH).
        /// </summary>
        public string SignatureTagName { get; set; }

        /// <summary>
        /// Tên thẻ mà Reference thứ hai trỏ tới. Bỏ trống thì dùng TT_HOSO (mặc định của mẫu 09/BH).
        /// Thẻ này phải có attribute Id; nếu chưa có thì server tự sinh.
        /// </summary>
        public string ReferenceTagName { get; set; }
    }
}
