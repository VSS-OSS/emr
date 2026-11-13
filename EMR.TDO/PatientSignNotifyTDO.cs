using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.TDO
{
    /// <summary>
    /// Dữ liệu EMR gửi sang hệ thống của bệnh viện khi tới lượt bệnh nhân/người nhà ký
    /// (khóa EMR.INTERGRATE.API_ADDRESS.NOTIFY_PATIENT_SIGN). Bệnh viện dùng để gửi thông báo cho bệnh nhân;
    /// bệnh nhân mở RefLink để vào luồng ký (EmrSign/SignPdfHsm với EmrDocumentId + EmrSignId).
    /// </summary>
    public class PatientSignNotifyTDO
    {
        public string PatientCode { get; set; }
        public string PatientName { get; set; }
        public string TreatmentCode { get; set; }
        public string DepartmentName { get; set; }

        public long DocumentId { get; set; }
        public string DocumentCode { get; set; }
        public string DocumentName { get; set; }
        public string DocumentTypeCode { get; set; }
        public string DocumentTypeName { get; set; }
        public string HisCode { get; set; }
        public long? DocumentTime { get; set; }
        public string RequestLoginname { get; set; }
        public string RequestUsername { get; set; }

        public long EmrSignId { get; set; }
        public long NumOrder { get; set; }
        public string SignDescription { get; set; }

        public string Content { get; set; }
        public string RefLink { get; set; }
        public long NotifyTime { get; set; }
    }
}
