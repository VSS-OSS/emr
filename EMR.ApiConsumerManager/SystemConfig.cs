using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.ApiConsumerManager
{
    public class SystemConfig
    {
        internal const string APP_CODE = "EMR";


        internal static string SDA__BASE_URI = ConfigurationManager.AppSettings["MANAGER.Base.ApiConsumerStore.Sda"];
        internal static string ACS__BASE_URI = ConfigurationManager.AppSettings["MANAGER.Base.ApiConsumerStore.Acs"];


        internal static string LOGINNAME = ConfigurationManager.AppSettings["MANAGER.Base.ApiConsumerStore.Loginname"];
        internal static string PASSWORD = ConfigurationManager.AppSettings["MANAGER.Base.ApiConsumerStore.Password"];
    }
}
