using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetEmrSignFlowUserBO
{
    class TypeCollection
    {
        internal static readonly List<Type> EmrSignFlowUser = new List<Type>() { typeof(EMR_SIGN_FLOW_USER), typeof(List<EMR_SIGN_FLOW_USER>) };
    }
}
