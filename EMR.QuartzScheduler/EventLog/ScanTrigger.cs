using Inventec.Common.Logging;
using Quartz;
using Quartz.Impl;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.QuartzScheduler.EventLog
{
    internal class ScanTrigger
    {
        internal static void AddJob()
        {
            try
            {
                int configTime = 0;
                if (GetRepetitionIntervalTime(ref configTime))
                {
                    TimeSpan repeatTime = TimeSpan.FromMilliseconds(configTime);

                    ISchedulerFactory schedFact = new StdSchedulerFactory();

                    IScheduler sched = schedFact.GetScheduler();
                    sched.Start();

                    IJobDetail job = JobBuilder.Create<ScanJob>().WithIdentity("ScanEventLogJob", "ScanEventLog").Build();

                    ITrigger trigger = TriggerBuilder.Create()
                      .WithIdentity("ScanEventLogTrigger", "ScanEventLog").StartNow().WithSimpleSchedule(x => x.WithInterval(repeatTime).RepeatForever()).Build();
                    sched.ScheduleJob(job, trigger);
                }
                else
                {
                    LogSystem.Info("Khong cau hinh repeatTime tien trinh => khong khoi dong tien trinh ScanEventLog");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        public static bool GetRepetitionIntervalTime(ref int repeatTime)
        {
            repeatTime = 300000;
            try
            {
                string time = ConfigurationManager.AppSettings["EMR.API.Scheduler.ScanEventLogJob"];
                if (!int.TryParse(time, out repeatTime))
                {
                    repeatTime = 300000;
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
