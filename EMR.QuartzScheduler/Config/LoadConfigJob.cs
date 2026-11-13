using EMR.ConfigManager;
using Inventec.Core;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.QuartzScheduler.Config
{
    class LoadConfigJob : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                Inventec.Common.Logging.LogSystem.Info("LoadConfigJob bắt đầu.");
                ConfigReset mng = new ConfigReset();
                mng.ResetAll();
                Inventec.Common.Logging.LogSystem.Info("LoadConfigJob kết thúc.");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
