
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrFlowViewFilter : FilterBase
    {
        public string FLOW_CODE__EXACT { get; set; }
        public string ROOM_CODE__EXACT { get; set; }
        public string ROOM_TYPE_CODE__EXACT { get; set; }
        public string BUSINESS_CODE__EXACT { get; set; }


        public long? BUSINESS_ID { get; set; }
        public List<long> BUSINESS_IDs { get; set; }
        public long? IS_TEMP { get; set; }

        public EmrFlowViewFilter()
            : base()
        {
        }
    }
}
