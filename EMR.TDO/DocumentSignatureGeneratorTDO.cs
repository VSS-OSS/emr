using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.TDO
{
    public class DocumentSignatureGeneratorTDO
    {
        public long EmrSignId { get; set; }
        public string Base64Certificate { get; set; }
        public string HashData { get; set; }
        public string Base64SignedData { get; set; }
        public string Base64FileHashed { get; set; }
        public string FieldSignName { get; set; }
        public string Base64HashRawData { get; set; }
        public long SignTime { get; set; }
        public PointSignTDO PointSign { get; set; }//Nguoi ky bang HSM
    }
}
