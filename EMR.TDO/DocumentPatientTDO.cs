using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.TDO
{
    public class DocumentPatientTDO
    {
        public string TreatmentCode { get; set; }
        public string DocumentCode { get; set; }
        public string DocumentName { get; set; }
        public string DocumentTypeCode { get; set; }
        public string DocumentTypeName { get; set; }
        public long? TreatmentInTime { get; set; }
        public long? TreatmentOutTime { get; set; }
        public string FileUrl { get; set; }
        public long? CreateTime { get; set; }
        public long? SignTime { get; set; }
    }
}
