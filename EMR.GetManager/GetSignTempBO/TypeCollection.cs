using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetSignTempBO
{
    class TypeCollection
    {
        internal static readonly List<Type> EmrSignTemp = new List<Type>() { typeof(EMR_SIGN_TEMP), typeof(List<EMR_SIGN_TEMP>) };
        internal static readonly List<Type> EmrSignOrder = new List<Type>() { typeof(EMR_SIGN_ORDER), typeof(List<EMR_SIGN_ORDER>) };
        internal static readonly List<Type> EmrSignOrderView = new List<Type>() { typeof(V_EMR_SIGN_ORDER), typeof(List<V_EMR_SIGN_ORDER>) };
    }
}
