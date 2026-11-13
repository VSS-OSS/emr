using EMR.EFMODEL.DataModels;
using System.Collections.Generic;
using System.Reflection;

namespace EMR.EFMODEL.Decorator
{
    public partial class DummyDecorator
    {
        private static void LoadEmrDocument()
        {
            List<PropertyInfo> pies = new List<PropertyInfo>();
            pies.Add(typeof(EMR_DOCUMENT).GetProperty("DOCUMENT_CODE"));
            properties[typeof(EMR_DOCUMENT)] = pies;
        }
    }
}
