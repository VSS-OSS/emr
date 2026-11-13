using Quartz;
using Quartz.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMR.QuartzScheduler.EmrDevice
{
    class EmrDeviceRemoveTrigger
    {
        internal static void AddJob()
        {
            try
            {
                int hour = 0;
                int minute = 0;
                if (LoadConfig(ref hour))
                {
                    ISchedulerFactory schedFact = new StdSchedulerFactory();
                    IScheduler sched = schedFact.GetScheduler();
                    sched.Start();
                    IJobDetail job = JobBuilder.Create<EmrDeviceRemoveJob>().WithIdentity("EmrDeviceRemoveJob", "EmrDeviceRemove").Build();
                    ITrigger trigger = TriggerBuilder.Create()
                    .WithSchedule(CronScheduleBuilder.AtHourAndMinuteOnGivenDaysOfWeek(hour, minute, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday)).Build();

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

        public static bool LoadConfig(ref int hour)
        {
            bool result = false;
            try
            {
                string configValue = System.Configuration.ConfigurationSettings.AppSettings["EMR.API.Scheduler.CheckRemoveDeviceJob.Time"];
                if (!String.IsNullOrWhiteSpace(configValue))
                {
                    int gio = Convert.ToInt32(configValue);
                    if (gio >= 0 && gio <= 23)
                    {
                        result = true;
                        hour = gio;
                    }
                }
                if (!result)
                {
                    Inventec.Common.Logging.LogSystem.Info("Khong cau hinh Cho phép cấu hình thời gian chạy job (1h sáng, 21h tối, ….)");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
            return result;
        }
    }
}
