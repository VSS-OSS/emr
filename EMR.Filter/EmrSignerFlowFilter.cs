
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrSignerFlowFilter : FilterBase
    {
        public long? SIGNER_ID { get; set; }
        public long? FLOW_ID { get; set; }

        public List<long> SIGNER_IDs { get; set; }
        public List<long> FLOW_IDs { get; set; }

        public EmrSignerFlowFilter()
            : base()
        {
        }
    }
}
