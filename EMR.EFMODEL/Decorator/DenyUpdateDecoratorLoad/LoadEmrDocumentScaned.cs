using EMR.EFMODEL.DataModels;
using System.Collections.Generic;
using System.Reflection;

namespace EMR.EFMODEL.Decorator
{
    public partial class DenyUpdateDecorator
    {
        private static void LoadEmrDocumentScaned()
        {
            List<string> pies = new List<string>();
            pies.Add("CREATOR");
            pies.Add("APP_CREATOR");
            pies.Add("CREATE_TIME");

            properties[typeof(EMR_DOCUMENT_SCANED)] = pies;
        }
    }
}
