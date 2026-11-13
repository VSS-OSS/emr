using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class DocumentMergeSDO
    {
        public string MergeCode { get; set; }
        public string DocumentName { get; set; }
        public List<long> DocumentIds { get; set; }
    }
}
