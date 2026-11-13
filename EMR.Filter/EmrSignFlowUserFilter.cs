
using System.Collections.Generic;

namespace EMR.Filter
{
    public class EmrSignFlowUserFilter : FilterBase
    {
        public List<long> SIGN_IDs { get; set; }
        public EmrSignFlowUserFilter()
            : base()
        {
        }
    }
}
