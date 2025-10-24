using System.Linq;
using Adapting.Common.Util;
using FluentNHibernate.Utils;

namespace Adapting.Network.Scheduler
{
    using System.Web;
    using Core.Application;
    using Common.Interfaces;
    using Common.NH;
    using Common.Scheduler;
    using Core.Tasks;
    using Microsoft.Practices.ServiceLocation;
    using Quartz;
    using System.Collections.Generic;
    using Adapting.Core.Membership;

    /// <summary>
    /// Envia un email por cada tarea cuya fecha de alarma es la fecha actual
    /// </summary>
    [Job(JobFrequency.Daily, Interval = 1, Hour = 6)]    
    public class SendAlarmTaskJob : IJob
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

            var isEnableEntry = configurationService.GetConfigurationEntry("Network", "SendAlarmTaskNotification");

            if (isEnableEntry.Value.IsNullOrEmpty())
            {
                DbSession.CloseDbSession();
                return;
            }

            var categories = isEnableEntry.Value.Split(',');

            // Obtenemos todas las tareas
            var taskService = ServiceLocator.Current.GetInstance<ITaskService>();            

            // Tareas no completadas ni archivadas cuya fecha de alarma es hoy
            var tasksToNotify = taskService.GetTasksWithAlarmForToday();
            List<Task> tasksInCategory = new List<Task>();
            List<Task> tasksForRoles = new List<Task>();
            List<string> mails = new  List<string>();

            //Filtramos las tareas por categoría y obtenemos los roles que tienen  asignadas las tareas.
            foreach (var taskToNotify in tasksToNotify)
            {
                if (taskToNotify.Category != null && categories != null)
                {
                    foreach (var category in categories)
                    {
                        if (taskToNotify.Category.Code == category)
                        {
                            tasksInCategory.Add(taskToNotify);
                            //Obtemos los emails de los usuarios a notificar
                            foreach (var user in taskToNotify.Roles.SelectMany(role =>role.Users.Where(user => user.AllowMailing && !mails.Contains(user.Email))))
                            {
                                mails.Add(user.Email);
                            }
                            break;
                        }
                    }
                }
            }
          
            tasksToNotify = tasksInCategory.AsQueryable();

            var message = HttpContext.GetGlobalResourceObject("Messages", "SendAlarmTaskMessage");

            taskService.SendTaskNotifications(message != null ? message.ToString() : string.Empty, tasksToNotify, mails);          

            DbSession.CloseDbSession();
        }        
    }
}
