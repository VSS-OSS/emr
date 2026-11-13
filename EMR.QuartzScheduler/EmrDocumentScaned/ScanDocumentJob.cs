using EMR.BusinessManager.EmrDocumentScanedBO.EmrDocumentScaned.Scan;
using Inventec.Common.Logging;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.QuartzScheduler.EmrDocumentScaned
{
    class ScanDocumentJob : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                LogSystem.Info("Begin ScanJob.");
                EmrDocumentScanedProcessor.Run();
                LogSystem.Info("End ScanJob.");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
