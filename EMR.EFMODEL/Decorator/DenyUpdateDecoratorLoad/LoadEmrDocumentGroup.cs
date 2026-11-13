using EMR.EFMODEL.DataModels;
using System.Collections.Generic;
using System.Reflection;

namespace EMR.EFMODEL.Decorator
{
    public partial class DenyUpdateDecorator
    {
        private static void LoadEmrDocumentGroup()
        {
            List<string> pies = new List<string>();
            pies.Add("CREATOR");
            pies.Add("APP_CREATOR");
            pies.Add("CREATE_TIME");
            pies.Add("VIR_PATH");

            properties[typeof(EMR_DOCUMENT_GROUP)] = pies;
        }
    }
}
