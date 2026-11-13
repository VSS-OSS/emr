using EMR.CheckBusiness.License;
using Inventec.Common.Logging;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.QuartzScheduler.License
{
    class LicenseJob : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                LogSystem.Info("LicenseJob bắt đầu.");
                LicenseProcessor.CheckLicense();
                LogSystem.Info("LicenseJob kết thúc.");
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
