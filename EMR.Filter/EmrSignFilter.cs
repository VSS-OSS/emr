
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrSignFilter : FilterBase
    {
        public string LOGINNAME__EXACT { get; set; }
        public string DEPARTMENT_CODE__EXACT { get; set; }
        public string PATIENT_CODE__EXACT { get; set; }

        public long? DOCUMENT_ID { get; set; }
        public long? VERSION_ID { get; set; }
        public long? FLOW_ID { get; set; }
        public long? SIGN_STT_ID { get; set; }

        public List<long> DOCUMENT_IDs { get; set; }
        public List<long> VERSION_IDs { get; set; }
        public List<long> FLOW_IDs { get; set; }
        public List<long> SIGN_STT_IDs { get; set; }

        public long? SIGN_TIME_FROM { get; set; }
        public long? SIGN_TIME_TO { get; set; }

        public long? SIGN_DATE_FROM { get; set; }
        public long? SIGN_DATE_TO { get; set; }

        public long? REJECT_TIME_FROM { get; set; }
        public long? REJECT_TIME_TO { get; set; }

        public long? REJECT_DATE_FROM { get; set; }
        public long? REJECT_DATE_TO { get; set; }

        public bool? HAS_SIGN_TIME { get; set; }
        
        public EmrSignFilter()
            : base()
        {
        }
    }
}
