using Inventec.Common.Logging;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.QuartzScheduler.SyncCloud
{
    class SyncCloudJob : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                LogSystem.Info("Begin SyncCloudJob.");
                //new ReSignOfflineProcessor().Run();
                LogSystem.Info("End SyncCloudJob.");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
