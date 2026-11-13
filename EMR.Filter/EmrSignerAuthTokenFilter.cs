using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace EMR.Filter
{
    public class EmrSignerAuthTokenFilter : FilterBase
    {
        public string LOGINNAME { get; set; }

        public long? HSM_TYPE { get; set; }
        public long? EXPIRED_TIME_FROM { get; set; }
        public long? EXPIRED_TIME_TO { get; set; }

        public EmrSignerAuthTokenFilter()
            : base()
        {
        }
    }
}
