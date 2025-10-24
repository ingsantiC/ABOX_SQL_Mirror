namespace Adapting.Common.Scheduler
{
    using System;
    using log4net;
    using Quartz;

    /// <summary>
    /// Tarea periódica que publica un mensaje informativo en el log cinco minuto.
    /// </summary>
    //[Job(JobFrequency.Minutely, Interval = 5)]
    public class PingJob : IJob
    {
        /// <summary>
        /// Código que se ejecuta al ejecutar la tarea
        /// </summary>
        /// <param name="context"></param>
        public void Execute(JobExecutionContext context)
        {
            var logger = LogManager.GetLogger(typeof(PingJob));

            logger.InfoFormat("Ping @ {0}", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
        }
    }
}
