using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrDocumentFileSDO
    {
        public long? DocumentId { get; set; }
        public string DocumentCode { get; set; }
        public string DocumentName { get; set; }
        public string TreatmentCode { get; set; }
        public string Base64Data { get; set; } //Dữ liệu của file dạng base64
        public string Extension { get; set; }
    }
}
