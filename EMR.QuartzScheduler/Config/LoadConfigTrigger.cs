using Quartz;
using Quartz.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.QuartzScheduler.Config
{
    class LoadConfigTrigger
    {
        internal static void AddJob()
        {
            try
            {
                int configTime = 1200000;
                if (LoadConfig(ref configTime))
                {
                    TimeSpan repeatTime = TimeSpan.FromMilliseconds(configTime);

                    ISchedulerFactory schedFact = new StdSchedulerFactory();

                    IScheduler sched = schedFact.GetScheduler();
                    sched.Start();

                    IJobDetail job = JobBuilder.Create<LoadConfigJob>().WithIdentity("LoadConfigJob", "LoadConfig").Build();

                    ITrigger trigger = TriggerBuilder.Create()
                      .WithIdentity("LoadConfigTrigger", "LoadConfig").StartNow().WithSimpleSchedule(x => x.WithInterval(repeatTime).RepeatForever()).Build();
                    sched.ScheduleJob(job, trigger);
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Info("Khong cau hinh repeatTime tien trinh => khong khoi dong tien trinh LoadConfigJob");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private static bool LoadConfig(ref int configTime)
        {
            configTime = 1200000;
            try
            {
                string configValue = System.Configuration.ConfigurationSettings.AppSettings["EMR.API.Scheduler.LoadConfigJob"];
                if (!int.TryParse(configValue, out configTime) || configTime < 10000)
                {
                    configTime = 1200000;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return true;
        }
    }
}
