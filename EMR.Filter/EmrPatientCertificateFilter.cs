
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrPatientCertificateFilter : FilterBase
    {
        public string PATIENT_CODE { get; set; }
        public string CCCD_NUMBER__EXACT { get; set; }

        public EmrPatientCertificateFilter()
            : base()
        {
        }
    }
}
