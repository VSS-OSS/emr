using EMR.BusinessManager.DeviceBO.EmrDevice.Remove;
using EMR.ConfigManager;
using Inventec.Core;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.QuartzScheduler.EmrDevice
{
    class EmrDeviceRemoveJob : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                Inventec.Common.Logging.LogSystem.Info("EmrDeviceRemoveJob bắt đầu.");
                EmrDeviceRemoveProcessor.Run();
                EmrDeviceCFG.Reset();
                Inventec.Common.Logging.LogSystem.Info("EmrDeviceRemoveJob kết thúc.");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
