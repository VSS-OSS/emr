
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrSignOrderViewFilter : FilterBase
    {

        public long? SIGN_TEMP_ID { get; set; }
        public long? SIGNER_ID { get; set; }

        public List<long> SIGN_TEMP_IDs { get; set; }
        public List<long> SIGNER_IDs { get; set; }

        public bool? IS_PATIENT_SIGN { get; set; }


        public EmrSignOrderViewFilter()
            : base()
        {
        }
    }
}
