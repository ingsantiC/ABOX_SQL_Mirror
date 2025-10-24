namespace Adapting.Core.Tasks
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;

    using Common.Interfaces;
    using Membership;

    using NHibernate;

    /// <summary>
    /// Funcionalidades básicas para la gestión de tareas
    /// </summary>
    public interface ITaskService : IService
    {        
        /// <summary>
        /// Obtiene una tarea con el id especificado.
        /// </summary>
        /// <param name="id">Id de la tarea.</param>
        /// <returns>La tarea o null si no se encuentra ninguna.</returns>
        Task GetTask(Guid id);

        /// <summary>
        /// Devuelve un listado de todas las tareas.
        /// </summary>
        /// <returns>Queryable con todas las tareas.</returns>
        IQueryable<Task> FindAllTasks();

        /// <summary>
        /// Devuelve un listado de todas las tareas.
        /// </summary>
        /// <returns>Queryable con todas las tareas.</returns>
        IQueryOver<Task, Task> FindAllTasksQO();
        IQueryOver<Task, Task> FindAllTasksQO(bool IsReadUncommit = false);
        /// <summary>
        /// Devuelve un listado de todas las tareas.
        /// </summary>
        /// <returns>Queryable con todas las tareas.</returns>
        IQueryOver<Task, Task> FindAllTasksWithoutOursQO(User user);
        IQueryOver<Task, Task> FindAllTasksWithoutOursQO(User user, bool IsReadUncommit = false, bool skipCurrentUser = false);
        /// <summary>
        /// Devuelve un listado de todas las tareas asociadas a un rol.
        /// </summary>
        /// <returns>Queryable con todas las tareas.</returns>
        IQueryable<Task> FindAllTasksByRole(Role rol);

        /// <summary>
        /// Guarda o actualiza una tarea.
        /// </summary>
        /// <param name="task">Tarea a guardar.</param>
        /// <returns>La tarea guardada.</returns>
        Task SaveTask(Task task);

        /// <summary>
        /// Borra la tarea especificada.
        /// </summary>
        /// <param name="task">Tarea a eliminar.</param>
        void DeleteTask(Task task);

        /// <summary>
        /// Otiene una lista de las tareas del usuario
        /// </summary>
        /// <param name="user">Usuario responsable de las tareas.</param>
        /// <returns>Las tareas del usuario en una lista.</returns>
        IQueryable<Task> GetTasks(User user);

        /// <summary>
        /// Otiene una lista de las tareas del usuario
        /// </summary>
        /// <param name="user">Usuario responsable de las tareas.</param>
        /// <returns>Las tareas del usuario en una lista.</returns>
        IQueryOver<Task, Task> GetTasksQO(User user);
        IQueryOver<Task, Task> GetTasksQOO(User user, bool IsReadUnCommit = false);

        /// <summary>
        /// Obtiene todas las tareas asociadas a los usuarios de las organizaciones y Roles del supervisor (Incluyendo las de los usuarios dentro )
        /// </summary>
        /// <param name="user">Supervisor</param>
        /// <returns></returns>
        IQueryable<Task> GetTasksToSupervise(User user);

        /// <summary>
        /// Obtiene todas las tareas asociadas a los usuarios de las organizaciones y Roles del supervisor (Incluyendo las de los usuarios dentro )
        /// </summary>
        /// <param name="user">Supervisor</param>
        /// <returns></returns>
        IQueryOver<Task, Task> GetTasksToSuperviseQO(User user);

        IQueryOver<Task, Task> GetTasksToSuperviseQO(User user,bool IsReadUncommit=false, bool skipCurrentUser=false);
        /// <summary>
        /// Otiene una lista de las tareas asignadas al usuario unida con las creadas por él.
        /// </summary>
        /// <param name="user">Usuario responsable de las tareas.</param>
        /// <returns>Las tareas asignadas al usuario unida con las creadas por él.</returns>
        IQueryable<Task> GetAssignedAndCreatedTasks(User user);

        /// <summary>
        /// Otiene una lista de las tareas asignadas al usuario unida con las creadas por él.
        /// </summary>
        /// <param name="user">Usuario responsable de las tareas.</param>
        /// <returns>Las tareas asignadas al usuario unida con las creadas por él.</returns>
        IQueryOver<Task, Task> GetCreatedTasksQO(User user);

        IQueryOver<Task, Task> GetCreatedTasksQO(User user, bool IsReadCommit = false);
        /// <summary>
        /// obtiene las tareas creadas por el usuario <paramref name="user"/>.
        /// </summary>
        /// <param name="user">Usuario referencia</param>
        /// <returns></returns>
        IQueryable<Task> GetCreatedTasksByUser(User user);

        /// <summary>
        /// Obtiene una categoria a partir del id
        /// </summary>
        TaskCategory GetCategory(Guid id);

        /// <summary>
        /// Obtiene una categoria a partir del código
        /// </summary>
        TaskCategory GetCategory(string code);
        
        /// <summary>
        /// Devuelve un listado de todas las categorias
        /// </summary>        
        IQueryable<TaskCategory> FindAllCategories();

        /// <summary>
        /// Guarda o actualiza una categoria
        /// </summary>
        TaskCategory SaveCategory(TaskCategory taskCategory);
        
        /// <summary>
        /// Borra la categoría especificada
        /// </summary>
        /// <param name="taskCategory"></param>
        void DeleteCategory(TaskCategory taskCategory);

        /// <summary>
        /// Generador de códigos de categorías de tareas
        /// </summary>
        string GenerateTaskCategoryCode();

        /// <summary>
        /// Obtiene todas las tareas que no estan completadas ni archivadas cuya fecha de alarma es la fecha actual
        /// </summary>
        /// <returns></returns>
        IQueryable<Task> GetTasksWithAlarmForToday();

        /// <summary>
        /// Envia una notificación por cada tarea
        /// <param name="message">Puede contener la palabra clave [taskLink] que se sustituirá por el nombre de la tarea con un enlace a la misma. 
        /// Además del texto que se proporciene en este parámetro, la función mostrará los textos del recurso Messages, TaskNotificationSourceMessage en el cuerpo 
        /// y Messages, TaskNotificationSubject en el asunto de la notificación.
        /// </param>
        /// <param name="tasks">Tareas. Cada tarea se notificará a los usuarios que tienen asignada la tarea</param>
        /// </summary>        
        TaskNotificationsResult SendTaskNotifications(string message, IQueryable<Task> tasks);

        /// <summary>
        /// Envia correos a una lista de usuarios informando sobre una tarea en especifico
        /// </summary>
        /// <param name="messageBody">Contenido del correo se recomienda usar el recurso this.Resource("Messages, SendAlarmTaskMessage")</param>
        /// <param name="taskToNotify">Tarea sobre la cual se va a notificar</param>
        /// <param name="users">Lista de usuarios a notificar</param>
        /// <param name="sendICS">Se enviara un ICS para el calendario del email</param>
        /// <returns>Resultado del envio de la notificacion de tareas</returns>
        TaskNotificationsResult SendTaskNotifications(string messageBody, Task taskToNotify, List<User> users, bool sendICS);

        /// <summary>
        /// Envia correos a una lista de usuarios informando sobre una tarea en especifico
        /// </summary>
        /// <param name="messageBody">Contenido del correo se recomienda usar el recurso this.Resource("Messages, SendAlarmTaskMessage")</param>
        /// <param name="taskToNotify">Tarea sobre la cual se va a notificar</param>
        /// <param name="users">Lista de usuarios a notificar</param>
        /// <param name="siteUrlDomain">URL base para enlaces</param>
        /// <param name="sendICS">Se enviara un ICS para el calendario del email</param>
        /// <returns>Resultado del envio de la notificacion de tareas</returns>
        TaskNotificationsResult SendTaskNotifications(string messageBody, Task taskToNotify, List<User> users, string siteUrlDomain, bool sendICS);
        /// <summary>
        /// Envia correos a una lista de usuarios informando sobre una tarea en especifico
        /// </summary>
        /// <param name="messageBody">Contenido del correo se recomienda usar el recurso this.Resource("Messages, SendAlarmTaskMessage")</param>
        /// <param name="taskToNotify">Tarea sobre la cual se va a notificar</param>
        /// <param name="users">Lista de usuarios a notificar</param>
        /// <param name="siteUrlDomain">URL base para enlaces</param>
        /// <returns></returns>
        TaskNotificationsResult SendTaskNotifications(string messageBody, Task taskToNotify, List<User> users, string siteUrlDomain);

        /// <summary>
        /// Envia correos a una lista de usuarios informando sobre una tarea en especifico
        /// </summary>
        /// <param name="messageBody">Contenido del correo se recomienda usar el recurso this.Resource("Messages, SendAlarmTaskMessage")</param>
        /// <param name="taskToNotify">Tarea sobre la cual se va a notificar</param>
        /// <param name="users">Lista de usuarios a notificar</param>
        /// <returns>Resultado del envio de la notificacion de tareas</returns>
        TaskNotificationsResult SendTaskNotifications(string messageBody, Task taskToNotify, List<User> users);

        /// <summary>
        /// Envia una notificación por cada correo de usuario, informando sobre todas sus tareas asignadas.
        /// </summary>
        /// <param name="messageBody">Contenido del correo se recomienda usar el recurso this.Resource("Messages, SendAlarmTaskMessage")</param>
        /// <param name="taskToNotify">Tarea sobre la cual se va a notificar</param>
        /// <param name="emails">Lista de correos a notificar</param>
        /// <returns>Resultado del envio de la notificacion de tareas</returns>
        TaskNotificationsResult SendTaskNotifications(string messageBody, IQueryable<Task> tasksToNotify, List<string> emails);

        /// <summary>
        /// Valida que tenga permisos para ver la tarea (pertenece a algún rol autorizado)
        /// Este método no será necesario cuando las tareas sean StaticContents
        /// </summary>       
        bool HasPermissionToViewTask(Task task, IPrincipal user);

        /// <summary>
        /// Consultar estado de la tarea (semaforo)
        /// </summary>
        /// <param name="task">tarea a consultar</param>
        /// <returns></returns>
        TaskAlertState StateExpirationDate(Task task);
    }
}
