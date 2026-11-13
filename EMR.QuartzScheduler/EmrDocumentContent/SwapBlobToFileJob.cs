using EMR.BusinessManager.Scheduler;
using Inventec.Common.Logging;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.QuartzScheduler.EmrDocumentContent
{
    class SwapBlobToFileJob : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                LogSystem.Info("Begin SwapBlobToFileJob.");
                new SwapBlobToFileProcessor().Run();
                LogSystem.Info("End SwapBlobToFileJob.");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
