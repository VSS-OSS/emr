using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetTreatmentBO
{
    class TypeCollection
    {
        internal static readonly List<Type> EmrTreatment = new List<Type>() { typeof(EMR_TREATMENT), typeof(List<EMR_TREATMENT>) };
        internal static readonly List<Type> EmrTreatmentView = new List<Type>() { typeof(V_EMR_TREATMENT), typeof(List<V_EMR_TREATMENT>) };
        internal static readonly List<Type> EmrViewer = new List<Type>() { typeof(EMR_VIEWER), typeof(List<EMR_VIEWER>) };
        internal static readonly List<Type> EmrViewerView = new List<Type>() { typeof(V_EMR_VIEWER), typeof(List<V_EMR_VIEWER>) };

    }
}
