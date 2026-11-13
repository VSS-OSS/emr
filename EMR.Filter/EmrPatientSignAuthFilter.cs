using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.Filter
{
    public class EmrPatientSignAuthFilter : FilterBase
    {
        public string TREATMENT_CODE__EXACT { get; set; }
        public string PERSON_CODE__EXACT { get; set; }
        public string HIS_CODE__EXACT { get; set; }
    }
}
