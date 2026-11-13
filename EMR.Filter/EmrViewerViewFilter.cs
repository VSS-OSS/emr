
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrViewerViewFilter : FilterBase
    {
        public string REQUEST_LOGINNAME__EXACT { get; set; }
        public string DEPARTMENT_CODE__EXACT { get; set; }
        public string APPROVAL_LOGINNAME__EXACT { get; set; }
        public string DATA_STORE_CODE__EXACT { get; set; }
        public string TREATMENT_CODE__EXACT { get; set; }

        public long? TREATMENT_ID { get; set; }
        public List<long> TREATMENT_IDs { get; set; }

        public long? REQUEST_FINISH_TIME_FROM { get; set; }
        public long? REQUEST_FINISH_TIME_TO { get; set; }

        public long? FINISH_TIME_FROM { get; set; }
        public long? FINISH_TIME_TO { get; set; }

        public long? APPROVAL_TIME_FROM { get; set; }
        public long? APPROVAL_TIME_TO { get; set; }

        public bool? IS_REQUEST { get; set; }
        public bool? IS_APPROVAL { get; set; }
        public bool? IS_DIS_APPROVAL { get; set; }

        public EmrViewerViewFilter()
            : base()
        {
        }
    }
}
