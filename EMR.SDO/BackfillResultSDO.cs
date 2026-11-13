using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class BackfillRequestSDO
    {
        public string GroupCode { get; set; }
        public int BatchSize { get; set; }
    }

    public class BackfillResultSDO
    {
        public long TotalProcessed { get; set; }
        public long TotalUpdated { get; set; }
        public long TotalSkipped { get; set; }
        public long TotalError { get; set; }
    }
}
