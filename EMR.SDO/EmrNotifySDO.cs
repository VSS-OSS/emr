using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.SDO
{
    public class EmrNotifySDO
    {
        public string DocumentId { get; set; }
        public string Username { get; set; }
        public string NotifyType { get; set; }
        public string DocumentTypeName { get; set; }
    }
}
