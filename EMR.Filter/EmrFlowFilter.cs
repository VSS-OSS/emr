
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrFlowFilter : FilterBase
    {
        public string FLOW_CODE__EXACT { get; set; }

        public long? BUSINESS_ID { get; set; }
        public List<long> BUSINESS_IDs { get; set; }

        public string ROOM_CODE__EXACT { get; set; }
        public string ROOM_TYPE_CODE__EXACT { get; set; }

        public long? NUM_ORDER__EQUAL { get; set; }
        public long? ID__NOT_EQUAL { get; set; }

        public EmrFlowFilter()
            : base()
        {
        }
    }
}
