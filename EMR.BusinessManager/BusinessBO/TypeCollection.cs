using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using EMR.EFMODEL.DataModels;
using EMR.SDO;

namespace EMR.BusinessManager.BusinessBO
{
    partial class TypeCollection
    {
        internal static readonly List<Type> EmrBusiness = new List<Type>() { typeof(EMR_BUSINESS), typeof(List<EMR_BUSINESS>) };
        internal static readonly List<Type> EmrFlow = new List<Type>() { typeof(EMR_FLOW), typeof(List<EMR_FLOW>) };
        internal static readonly List<Type> EmrSignerFlow = new List<Type>() { typeof(EMR_SIGNER_FLOW), typeof(List<EMR_SIGNER_FLOW>) };
    }
}
