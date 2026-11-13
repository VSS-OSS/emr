
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrAttachmentFilter : FilterBase
    {
        public long? DOCUMENT_ID { get; set; }
        public List<long> DOCUMENT_IDs { get; set; }

        public EmrAttachmentFilter()
            : base()
        {
        }
    }
}
