using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDeviceBO.EmrDevice.Ev;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.ConfigManager
{
    public class EmrDeviceCFG
    {
        private static List<EMR_DEVICE> data;
        public static List<EMR_DEVICE> DATA
        {
            get
            {
                if (data == null)
                {
                    data = new GetManager.GetDeviceBO.GetDeviceBusiness().Get<List<EMR_DEVICE>>(new EmrDeviceFilterQuery());
                }
                return data;
            }
        }

        public static void Reload()
        {
            var tmp = new GetManager.GetDeviceBO.GetDeviceBusiness().Get<List<EMR_DEVICE>>(new EmrDeviceFilterQuery());
            data = tmp;
        }

        public static void Reset()
        {
            try
            {
                data = null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
