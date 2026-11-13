using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using EMR.EFMODEL.DataModels;

namespace EMR.BusinessManager.TreatmentBO
{
    partial class TypeCollection
    {
        internal static readonly List<Type> EmrTreatment = new List<Type>() { typeof(EMR_TREATMENT), typeof(List<EMR_TREATMENT>) };
        internal static readonly List<Type> EmrViewer = new List<Type>() { typeof(EMR_VIEWER), typeof(List<EMR_VIEWER>) };
    }
}
