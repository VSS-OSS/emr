
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrDocumentFilter : FilterBase
    {
        public string DOCUMENT_CODE__EXACT { get; set; }
        public string TREATMENT_CODE__EXACT { get; set; }
        public string MERGE_CODE__EXACT { get; set; }
        public string HIS_CODE { get; set; }

        public long? TREATMENT_ID { get; set; }
        public long? DOCUMENT_TYPE_ID { get; set; }
        public long? DOCUMENT_GROUP_ID { get; set; }

        public List<long> TREATMENT_IDs { get; set; }
        public List<long> DOCUMENT_TYPE_IDs { get; set; }
        public List<long> DOCUMENT_GROUP_IDs { get; set; }

        public bool? HAS_HEADER_URL { get; set; }
        public bool? IS_OUTSIDE_TREATMENT { get; set; }

        public EmrDocumentFilter()
            : base()
        {
        }
    }
}
