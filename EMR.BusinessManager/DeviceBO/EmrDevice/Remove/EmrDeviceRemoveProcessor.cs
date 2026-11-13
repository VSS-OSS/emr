using EMR.ConfigManager;
using EMR.EFMODEL.DataModels;
using EMR.GetManager.GetDeviceBO;
using EMR.GetManager.GetDeviceBO.EmrDevice.Ev;
using EMR.UTILITY;
using Inventec.Common.Logging;
using Inventec.Core;
using SDA.EFMODEL.DataModels;
using SDA.Filter;
using SDA.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.BusinessManager.DeviceBO.EmrDevice.Remove
{
    public class EmrDeviceRemoveProcessor
    {
        public static void Run()
        {
            try
            {
                EmrDeviceFilterQuery filter = new EmrDeviceFilterQuery();
                filter.VIR_LAST_REGISTER_DATE_TO = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Today.AddDays(-90));
                List<EMR_DEVICE> listData = new GetDeviceBusiness().Get<List<EMR_DEVICE>>(filter);

                if (listData != null && listData.Count > 0 && new DeviceBusinessObject().Truncate<List<EMR_DEVICE>>(listData, listData))
                {
                    LogSystem.Info("Xoa thong tin dang ky thiet bi thanh cong");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

    }
}
