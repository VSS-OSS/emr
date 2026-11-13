using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.Filter
{
    public class EmrTreatmentViewFilter: FilterBase
    {
        public string TREATMENT_CODE__EXACT { get; set; }
        public string PATIENT_CODE__EXACT { get; set; }
        public string BRANCH_CODE__EXACT { get; set; }
        public string CURRENT_DEPARTMENT_CODE__EXACT { get; set; }


        public long? IN_TIME_FROM { get; set; }
        public long? IN_TIME_TO { get; set; }

        public long? IN_DATE_FROM { get; set; }
        public long? IN_DATE_TO { get; set; }

        public long? CLINICAL_IN_TIME_FROM { get; set; }
        public long? CLINICAL_IN_TIME_TO { get; set; }

        public long? OUT_TIME_FROM { get; set; }
        public long? OUT_TIME_TO { get; set; }

        public long? OUT_DATE_FROM { get; set; }
        public long? OUT_DATE_TO { get; set; }

        public short? APPROVAL_SIGN_STATUS { get; set; }

        public bool? HAS_OUT_TIME { get; set; }
        public bool? HAS_COUNT_NEXT_SIGN { get; set; }

        public EmrTreatmentViewFilter()
            : base()
        {
        }
    }
}
