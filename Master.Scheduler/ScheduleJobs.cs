using Quartz;
using Quartz.Impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Quartz.Logging.OperationName;

namespace Master.Scheduler
{
    public static class ScheduleJobs
    {
        public static async Task Schedule()
        {
            ISchedulerFactory schedulerFactory = new StdSchedulerFactory();
            IScheduler scheduler = await schedulerFactory.GetScheduler();

            IJobDetail job = JobBuilder.Create<FilesMaintenance>()
             .WithIdentity("myJob", "group1")
             .Build();
            
            ITrigger trigger = TriggerBuilder.Create()
              .WithIdentity("myTrigger", "group1")
              .StartNow()
              .WithSimpleSchedule(x => x
               .WithIntervalInSeconds(120)
               .RepeatForever())
              .Build();

            

            await scheduler.Start();
            await scheduler.ScheduleJob(job, trigger);
        }
    }
}
