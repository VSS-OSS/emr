using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EMR.EFMODEL.Decorator
{
    public partial class DummyDecorator
    {
        private static void LoadEmrDocumentGroup()
        {
            List<PropertyInfo> pies = new List<PropertyInfo>();
            pies.Add(typeof(EMR_DOCUMENT_GROUP).GetProperty("VIR_PATH"));
            properties[typeof(EMR_DOCUMENT_GROUP)] = pies;
        }
    }
}
