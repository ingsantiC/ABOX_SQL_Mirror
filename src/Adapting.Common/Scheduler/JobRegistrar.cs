namespace Adapting.Common.Scheduler
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Web;
    using Attributes;
    using Configuration;
    using Quartz;
    using Quartz.Impl;

    /// <summary>
    /// Registra trabajo en Quartz.Net para que sean ejecutados periódicamente según la periodicidad
    /// indicada en el atributo <see cref="JobAttribute" />.
    /// </summary>
    [Registrar]
    public class JobRegistrar : IRegistrar
    {
        /// <summary>
        /// Trabajos a realizar importados por MEF
        /// </summary>
        [ImportMany]
        public IEnumerable<Lazy<IJob, IJobMetadata>> Jobs { get; set; }

        /// <summary>
        /// Registra los IJobs
        /// </summary>
        public void Register()
        {
            ISchedulerFactory factory = new StdSchedulerFactory();

            var sched = factory.GetScheduler();

            foreach (var job in Jobs)
            {
                var jobName = job.Value.GetType().Name;

                var jobDetail = new JobDetail(jobName, null, job.Value.GetType()) {Durable = true};


                var trigger = MakeTrigger(jobName + "_trigger", job.Metadata);

                sched.ScheduleJob(jobDetail, trigger);
            }

            sched.Start();

            HttpContext.Current.Application["Scheduler"] = sched;
        }

        private Trigger MakeTrigger(string triggerName, IJobMetadata metadata)
        {
            Trigger trigger;

            // Añadimos 2 minutos de espera para asegurar que está incializada la aplicación y no
            // empezar a hacer cosas antes de tiempo.
            var minStartTime = DateTime.Now.AddMinutes(2);

            switch (metadata.Frequency)
            {
                case JobFrequency.Secondly:
                    trigger = TriggerUtils.MakeSecondlyTrigger(metadata.Interval);
                    trigger.StartTimeUtc = TriggerUtils.GetEvenSecondDate(minStartTime).ToUniversalTime();
                    break;
                case JobFrequency.Minutely:
                    trigger = TriggerUtils.MakeMinutelyTrigger(metadata.Interval);
                    trigger.StartTimeUtc = TriggerUtils.GetEvenMinuteDate(minStartTime).ToUniversalTime();
                    break;
                case JobFrequency.Hourly:
                    trigger = TriggerUtils.MakeHourlyTrigger(metadata.Interval);
                    trigger.StartTimeUtc = TriggerUtils.GetEvenHourDate(minStartTime).ToUniversalTime();
                    break;
                case JobFrequency.Daily:
                    trigger = TriggerUtils.MakeDailyTrigger(metadata.Hour, metadata.Minute);
                    trigger.StartTimeUtc = TriggerUtils.GetEvenHourDate(minStartTime).ToUniversalTime();
                    break;
                case JobFrequency.Weekly:
                    trigger = TriggerUtils.MakeWeeklyTrigger(metadata.DayOfWeek, metadata.Hour, metadata.Minute);
                    trigger.StartTimeUtc = TriggerUtils.GetEvenHourDate(minStartTime).ToUniversalTime();
                    break;
                case JobFrequency.Monthly:
                    trigger = TriggerUtils.MakeMonthlyTrigger(metadata.DayOfMonth, metadata.Hour, metadata.Minute);
                    trigger.StartTimeUtc = TriggerUtils.GetEvenHourDate(minStartTime).ToUniversalTime();
                    break;
                default:
                    throw new ArgumentNullException(nameof(metadata), "La frecuencia especificada no es válida.");
            }

            trigger.Name = triggerName;

            return trigger;
        }
    }
}
