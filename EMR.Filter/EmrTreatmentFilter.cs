
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrTreatmentFilter : FilterBase
    {
        public string TREATMENT_CODE__EXACT { get; set; }
        public string PATIENT_CODE__EXACT { get; set; }
        public string GENDER_CODE__EXACT { get; set; }
        public string CARD_CODE__EXACT { get; set; }
        public string HEIN_CARD_NUMBER__EXACT { get; set; }
        public string PATIENT_TYPE_CODE__EXACT { get; set; }
        public string TREATMENT_TYPE_CODE__EXACT { get; set; }
        public string HEIN_TREATMENT_TYPE_CODE__EXACT { get; set; }
        public string BRANCH_CODE__EXACT { get; set; }
        public string ICD_CODE__EXACT { get; set; }
        public string IN_CODE__EXACT { get; set; }
        public string END_CODE__EXACT { get; set; }
        public string OUT_CODE__EXACT { get; set; }
        public string TREATMENT_RESULT_CODE__EXACT { get; set; }
        public string TREATMENT_END_TYPE_CODE__EXACT { get; set; }
        public string STORE_CODE__EXACT { get; set; }
        public string DATA_STORE_CODE__EXACT { get; set; }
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

        public long? STORE_TIME_FROM { get; set; }
        public long? STORE_TIME_TO { get; set; }

        public long? STORE_DATE_FROM { get; set; }
        public long? STORE_DATE_TO { get; set; }

        public List<string> TREATMENT_CODEs { get; set; }

        public short? APPROVAL_SIGN_STATUS { get; set; }

        public EmrTreatmentFilter()
            : base()
        {
        }
    }
}
