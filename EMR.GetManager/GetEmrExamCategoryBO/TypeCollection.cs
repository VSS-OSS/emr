using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EMR.EFMODEL.DataModels;

namespace EMR.GetManager.GetEmrExamCategoryBO
{
    class TypeCollection
    {
        internal static readonly List<Type> EmrExamCategory = new List<Type>() { typeof(EMR_EXAM_CATEGORY), typeof(List<EMR_EXAM_CATEGORY>) };
    }
}
