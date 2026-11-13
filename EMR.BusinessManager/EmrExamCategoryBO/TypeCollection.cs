using EMR.EFMODEL.DataModels;
using EMR.SDO;
using System;
using System.Collections.Generic;

namespace EMR.BusinessManager.EmrExamCategoryBO
{
    partial class TypeCollection
    {
        internal static readonly List<Type> EmrExamCategory = new List<Type>() { typeof(EMR_EXAM_CATEGORY), typeof(List<EMR_EXAM_CATEGORY>) };
        internal static readonly List<Type> EmrExamCategorySaveAll = new List<Type>() { typeof(EmrExamCategorySaveAllSDO) };
    }
}
