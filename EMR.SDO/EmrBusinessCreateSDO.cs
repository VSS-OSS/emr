using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrBusinessCreateSDO
    {
        public string BusinessCode { get; set; }
        public string BusinessName { get; set; }
        public List<EmrFlowCreateSDO> EmrFlows { get; set; }
    }
}
