using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class SignCancelSDO
    {
        public long? SignId { get; set; }
        public string CancelReason { get; set; }
    }
}
