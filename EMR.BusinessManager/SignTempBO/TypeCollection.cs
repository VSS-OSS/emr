using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using EMR.EFMODEL.DataModels;
using EMR.SDO;

namespace EMR.BusinessManager.SignTempBO
{
    partial class TypeCollection
    {
        internal static readonly List<Type> EmrSignTemp = new List<Type>() { typeof(EMR_SIGN_TEMP), typeof(List<EMR_SIGN_TEMP>), typeof(EmrSignTempSDO) };
        internal static readonly List<Type> EmrSignOrder = new List<Type>() { typeof(EMR_SIGN_ORDER), typeof(List<EMR_SIGN_ORDER>) };
    }
}
