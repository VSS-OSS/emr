using Inventec.Common.WebApiClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.ApiConsumerManager
{
    public class ApiConsumerWrapperStore
    {
        private static ApiConsumerWrapper sdaConsumerWrapper;
        public static ApiConsumerWrapper SdaConsumerWrapper
        {
            get
            {
                if (sdaConsumerWrapper == null)
                {
                    sdaConsumerWrapper = new ApiConsumerWrapper(
                        true,
                        SystemConfig.APP_CODE,
                        SystemConfig.SDA__BASE_URI,
                        SystemConfig.ACS__BASE_URI,
                        SystemConfig.LOGINNAME,
                        SystemConfig.PASSWORD);
                }
                sdaConsumerWrapper.UseRegistry(false);
                return sdaConsumerWrapper;
            }
        }

        private static ApiConsumer sdaConsumerLicense;
        public static ApiConsumer SdaConsumerLicense
        {
            get
            {
                if (sdaConsumerLicense == null)
                {
                    sdaConsumerLicense = new ApiConsumer(
                        SystemConfig.SDA__BASE_URI,
                        SystemConfig.APP_CODE);
                }

                return sdaConsumerLicense;
            }
        }

        private static ApiConsumerWrapper emrConsumerWrapper;
        public static ApiConsumerWrapper EmrConsumerWrapper
        {
            get
            {
                if (emrConsumerWrapper == null)
                {
                    emrConsumerWrapper = new ApiConsumerWrapper(
                        true,
                        SystemConfig.APP_CODE,
                        EMR.ConfigManager.CommonCFG.EMR_CLOUD_CONNECTION_INFO.EMR,
                        EMR.ConfigManager.CommonCFG.EMR_CLOUD_CONNECTION_INFO.ACS,
                        EMR.ConfigManager.CommonCFG.EMR_CLOUD_CONNECTION_INFO.USER,
                        EMR.ConfigManager.CommonCFG.EMR_CLOUD_CONNECTION_INFO.PASS);
                }
                sdaConsumerWrapper.UseRegistry(false);
                return emrConsumerWrapper;
            }
        }
    }
}
