using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    /// <summary>
    /// Input cho API PatientAddAndSignPdf: bệnh nhân/người nhà ký + đóng dấu server-side
    /// lên file gốc (OriginalVersion) do client gửi lên dưới dạng base64.
    /// Kế thừa EmrSignHsmSDO để tái dùng toàn bộ nghiệp vụ kiểm tra/ký của luồng HSM.
    /// </summary>
    public class EmrSignPatientPdfSDO : EmrSignHsmSDO
    {
        /// <summary>File gốc (PDF) base64 để đóng dấu chữ ký.</summary>
        public string OriginalBase64Data { get; set; }

        /// <summary>File gốc JSON base64 (tùy chọn).</summary>
        public string OriginalBase64DataJson { get; set; }

        /// <summary>File gốc XML base64 (tùy chọn).</summary>
        public string OriginalBase64DataXml { get; set; }
    }
}
