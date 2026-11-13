using EMR.BusinessManager.Scheduler.OfflineSign;
using Inventec.Common.Logging;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.QuartzScheduler.Resign
{
    class ResignDocumentJob : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                LogSystem.Info("Begin ResignDocumentJob.");
                new ReSignOfflineProcessor().Run();
                LogSystem.Info("End ResignDocumentJob.");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
