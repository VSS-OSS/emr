
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrOfflineSignFilter : FilterBase
    {
        public long? TDL_DOCUMENT_ID { get; set; }
        public long? SIGN_ID { get; set; }
        public long? SIGN_STT_ID { get; set; }

        public List<long> TDL_DOCUMENT_IDs { get; set; }
        public List<long> SIGN_IDs { get; set; }
        public List<long> SIGN_STT_IDs { get; set; }

        public EmrOfflineSignFilter()
            : base()
        {
        }
    }
}
