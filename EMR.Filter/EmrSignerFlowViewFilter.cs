
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrSignerFlowViewFilter : FilterBase
    {
        public string FLOW_CODE__EXACT { get; set; }
        public string BUSINESS_CODE__EXACT { get; set; }
        public string LOGINNAME__EXACT { get; set; }
        public string ROOM_CODE__EXACT { get; set; }
        public string ROOM_TYPE_CODE__EXACT { get; set; }

        public long? SIGNER_ID { get; set; }
        public long? FLOW_ID { get; set; }

        public List<long >SIGNER_IDs { get; set; }
        public List<long> FLOW_IDs { get; set; }

        public EmrSignerFlowViewFilter()
            : base()
        {
        }
    }
}
