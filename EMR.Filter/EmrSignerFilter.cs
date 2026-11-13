
using System.Collections.Generic;
namespace EMR.Filter
{
    public class EmrSignerFilter : FilterBase
    {
        public string LOGINNAME__EXACT { get; set; }
        public string DEPARTMENT_CODE__EXACT { get; set; }

        public List<string> LOGINNAMEs { get; set; }

        public EmrSignerFilter()
            : base()
        {
        }
    }
}
