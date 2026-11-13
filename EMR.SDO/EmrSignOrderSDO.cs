using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrSignOrderSDO
    {
        public long? SignerId { get; set; }
        public long NumOrder { get; set; }
        public bool IsPatientSign { get; set; }
    }
}
