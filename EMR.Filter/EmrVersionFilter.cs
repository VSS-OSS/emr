
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrVersionFilter : FilterBase
    {
        public long? DOCUMENT_ID { get; set; }
        public List<long> DOCUMENT_IDs { get; set; }

        public EmrVersionFilter()
            : base()
        {
        }
    }
}
