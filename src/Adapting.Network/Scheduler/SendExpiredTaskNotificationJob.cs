namespace Adapting.Network.Scheduler
{
    using System;    
    using System.Linq;
    using System.Text;
    using System.Web;

    using Common.Interfaces;    
    using Common.NH;
    using Common.Scheduler;    
    using Core.Application;    
    using Core.Tasks;
    using Microsoft.Practices.ServiceLocation;
    using Quartz;

    /// <summary>
    /// Envia un email por cada tarea que ya ha expirado, si todavía está pendiente y no está archivada
    /// </summary>
    [Job(JobFrequency.Daily, Interval = 1, Hour = 6)]
    public class SendExpiredTaskNotificationJob : IJob
    {
        private IDbSession dbSession;
        public IDbSession DbSession
        {
            get { return dbSession ?? (dbSession = new BurrowDbSession()); }
            set { this.dbSession = value; }
        }

        public void Execute(JobExecutionContext context)
        {
            DbSession.OpenDbSession();

            var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();

            var isEnableEntry = configurationService.GetConfigurationEntry("Network", "SendNotificationWhenATaskExpires");

            if (isEnableEntry.Value == "0" || isEnableEntry.Value.ToLower() == "false")
            {
                DbSession.CloseDbSession();
                return;                
            }            

            // Obtenemos todas las tareas
            var taskService = ServiceLocator.Current.GetInstance<ITaskService>();

            // Tareas no completadas ni archivadas que ya han vencido
            var tasksToNotify = taskService.FindAllTasks().Where(x => x.ExpirationDate < DateTime.Today && !x.IsCompleted && !x.IsArchived);

            var message = HttpContext.GetGlobalResourceObject("Messages", "ExpiredTaskNotificationMessage");

            taskService.SendTaskNotifications(message != null ? message.ToString() : string.Empty, tasksToNotify);

            DbSession.CloseDbSession();
        }
    }
}
