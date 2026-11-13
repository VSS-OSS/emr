using EMR.EFMODEL.DataModels;
using System.Collections.Generic;
using System.Reflection;

namespace EMR.EFMODEL.Decorator
{
    public partial class DummyDecorator
    {
        private static void LoadEmrRecord()
        {
            List<PropertyInfo> pies = new List<PropertyInfo>();
            pies.Add(typeof(EMR_RECORD).GetProperty("RECORD_CODE"));
            properties[typeof(EMR_RECORD)] = pies;
        }
    }
}
