using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrDocumentCountSDO
    {
        public long WaitingSignCount { get; set; }
        public long SignedCount { get; set; }
        public long CreatorCount { get; set; }
        public long RejectedCount { get; set; }
        public long DocumentCancelCount { get; set; }
    }
}
