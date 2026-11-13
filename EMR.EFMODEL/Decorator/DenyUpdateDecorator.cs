using EMR.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace EMR.EFMODEL.Decorator
{
    public partial class DenyUpdateDecorator
    {
        private static Dictionary<Type, List<string>> properties = new Dictionary<Type, List<string>>();
        private static bool isLoaded = false;
        private static void Load()
        {
            try
            {
                if (!isLoaded)
                {
                    LoadEmrDocument();
                    LoadEmrDocumentType();
                    LoadEmrSign();
                    LoadEmrSigner();
                    LoadEmrTreatment();
                    LoadEmrVersion();
                    LoadEmrViewer();
                    LoadEmrBusiness();
                    LoadEmrFlow();
                    LoadEmrRecord();
                    LoadEmrRecordData();
                    LoadEmrRecordType();
                    LoadEmrSignerFlow();
                    LoadEmrRelation();
                    LoadEmrConfig();
                    LoadEmrDevice();
                    LoadEmrDocumentGroup();
                    LoadEmrDocumentContent();
                    LoadEmrSignTemp();
                    LoadEmrSignOrder();
                    LoadEmrPatientCertificate();
                    LoadEmrMediaDocType();
                    LoadEmrSignerAuthToken();
                    LoadEmrDocumentScaned();
                    LoadEmrSignFlowUser();
                    LoadEmrDocumentPairRule();
                    LoadEmrExamCategory();
                    isLoaded = true;
                }
            }
            catch (Exception)
            {

            }
        }

        public static List<string> Get<RAW>()
        {
            try
            {
                Load();
                if (properties.ContainsKey(typeof(RAW)))
                {
                    return properties[typeof(RAW)];
                }
            }
            catch (Exception)
            {

            }
            return null;
        }
    }
}
