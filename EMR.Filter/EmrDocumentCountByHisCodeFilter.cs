using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.Filter
{
    public class EmrDocumentCountByHisCodeFilter
    {
        public string TreatmentCodeExact { get; set; }
        public string HisCode { get; set; }
        public bool? HasSigner { get; set; }
        public bool? NotReject { get; set; }
        public bool? IsFinish { get; set; }
    }
}
