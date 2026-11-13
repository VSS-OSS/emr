using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetBusinessBO
{
    class TypeCollection
    {
        internal static readonly List<Type> EmrBusiness = new List<Type>() { typeof(EMR_BUSINESS), typeof(List<EMR_BUSINESS>) };
        internal static readonly List<Type> EmrFlow = new List<Type>() { typeof(EMR_FLOW), typeof(List<EMR_FLOW>) };
        internal static readonly List<Type> EmrSignerFlow = new List<Type>() { typeof(EMR_SIGNER_FLOW), typeof(List<EMR_SIGNER_FLOW>) };
        internal static readonly List<Type> EmrFlowView = new List<Type>() { typeof(V_EMR_FLOW), typeof(List<V_EMR_FLOW>) };
        internal static readonly List<Type> EmrSignerFlowView = new List<Type>() { typeof(V_EMR_SIGNER_FLOW), typeof(List<V_EMR_SIGNER_FLOW>) };
    }
}
