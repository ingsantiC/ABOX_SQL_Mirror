namespace Adapting.Core.Tasks
{
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Representa el resultado de la notificación de una tarea
    /// </summary>
    public class TaskNotificationsResult
    {
        public IList<TaskNotificationResult> NotificationResults { get; set; }

        /// <summary>
        /// Mensaje informativo o de error
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Número de notificaciones enviadas correctamente
        /// </summary>
        public int SuccesNotifications
        {
            get 
            {
                return NotificationResults != null ? NotificationResults.Where(x => x.IsSuccess).Count() : 0;
            }
        }

        /// <summary>
        /// Número de notificaciones fallidas
        /// </summary>
        public int FailedNotifications 
        {
            get
            {
                return NotificationResults != null ? NotificationResults.Where(x => !x.IsSuccess).Count() : 0;
            }
        }
    }

    public class TaskNotificationResult
    {
        /// <summary>
        /// Indica si la notificación se ha enviado correctamente
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Si ha fallado, contendrá el error del fallo
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Receptor de la notificación
        /// </summary>
        public string Recipient { get; set; }
    }
}
