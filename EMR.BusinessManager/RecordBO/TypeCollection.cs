using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using EMR.EFMODEL.DataModels;

namespace EMR.BusinessManager.RecordBO
{
    partial class TypeCollection
    {
        internal static readonly List<Type> EmrRecord = new List<Type>() { typeof(EMR_RECORD), typeof(List<EMR_RECORD>) };
        internal static readonly List<Type> EmrRecordData = new List<Type>() { typeof(EMR_RECORD_DATA), typeof(List<EMR_RECORD_DATA>) };
        internal static readonly List<Type> EmrRecordType = new List<Type>() { typeof(EMR_RECORD_TYPE), typeof(List<EMR_RECORD_TYPE>) };
    }
}
