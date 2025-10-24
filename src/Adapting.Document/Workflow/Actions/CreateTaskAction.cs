namespace Adapting.Document.Workflow.Actions
{
    using System.Globalization;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Web;
    using Core.Portal;
    using Core.Contents;
    using Core.Metadata;
    using Core.Template;
    using Core.Web.Helpers;
    using Core.Web.Messaging;
    using Network;
    using Common.Messaging;
    using System.Threading;
    using Common.Culture;
    using Common.Util;
    using Common.Domain;
    using Core.Membership;
    using Core.Tasks;
    using Core.Web.Extensions;
    using Core.Web.Settings;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Microsoft.Practices.ServiceLocation;
    using Network.Domain.Messaging;
    using System.Text.RegularExpressions;
    using Domain;

    /// <summary>
    /// Asigna una tarea a los roles indicados para que acutlice el estado de la entidad del workflow
    /// </summary>
    [Export(typeof(IWorkflowAction))]
    public class CreateTaskAction : IWorkflowAction
    {
        /// <summary>
        /// Ejecuta la acción del workflow que asigna una tarea
        /// </summary>
        /// <param name="context"></param>
        /// <param name="methodParams"></param>
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> methodParams)
        {
            if (context == null)
            {
                return new WorkflowResult(false, "No se ha especificado un contexto válido.");
            }

            var roles = new List<Role>();

            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var taskService = ServiceLocator.Current.GetInstance<ITaskService>();

            var taskName = string.Empty;
            TaskCategory taskCategory = null;
            Task task = null;
            var priority = TaskPriority.Normal;

            var daysToExpire = GlobalSettings.Current.DaysToExpireTask == 0
                                   ? 30
                                   : GlobalSettings.Current.DaysToExpireTask;

            // Por defecto número de días que se mostrará la alarma antes de que caduque
            var alarmDays = GlobalSettings.Current.DaysToShowAlarmTask == 0
                                ? 3
                                : GlobalSettings.Current.DaysToShowAlarmTask;

            bool notify = false;

            SiteView siteView = null;

            var selfArchivedState = string.Empty;

            foreach (var workflowMethodParam in methodParams)
            {
                switch (workflowMethodParam.Name)
                {
                    case CreateTaskActionArguments.Role:

                        if (!string.IsNullOrEmpty(workflowMethodParam.Value))
                        {
                            var role = userService.GetRole(workflowMethodParam.Value);
                            if (role != null)
                            {
                                roles.Add(role);
                            }
                        }
                        break;

                    case CreateTaskActionArguments.User:

                        if (string.IsNullOrEmpty(workflowMethodParam.Value))
                        {
                            continue;
                        }

                        var user = userService.GetUser(workflowMethodParam.Value);

                        if (user == null)
                        {
                            continue;
                        }

                        var userRole = userService.GetOrCreateHiddenRoleForUser(user);

                        roles.Add(userRole);

                        break;

                    case CreateTaskActionArguments.Orgnization:

                        if (string.IsNullOrEmpty(workflowMethodParam.Value))
                        {
                            continue;
                        }

                        var organization = userService.GetOrganization(workflowMethodParam.Value);

                        if (organization == null)
                        {
                            continue;
                        }

                        var organizationRole = userService.GetOrCreateHiddenRoleForOrganization(organization);

                        roles.Add(organizationRole);

                        break;

                    case CreateTaskActionArguments.Category:

                        if (string.IsNullOrEmpty(workflowMethodParam.Value))
                        {
                            continue;
                        }

                        taskCategory = taskService.GetCategory(workflowMethodParam.Value);

                        break;

                    case CreateTaskActionArguments.TaskName:
                        taskName = workflowMethodParam.Value;
                        break;

                    case CreateTaskActionArguments.DaysToExpire:
                        int.TryParse(workflowMethodParam.Value, out daysToExpire);
                        break;

                    case CreateTaskActionArguments.AlarmDays:
                        int.TryParse(workflowMethodParam.Value, out alarmDays);
                        break;

                    case CreateTaskActionArguments.Priority:
                        try
                        {
                            priority = (TaskPriority)Enum.Parse(typeof(TaskPriority), workflowMethodParam.Value);
                        }
                        catch (Exception)
                        {
                            priority = TaskPriority.Normal;
                        }
                        break;

                    case CreateTaskActionArguments.Notify:

                        bool.TryParse(workflowMethodParam.Value, out notify);

                        break;

                    case CreateTaskActionArguments.NotifyOn:

                        var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

                        siteView = siteService.GetSiteViewByDomain(workflowMethodParam.Value);
                        break;

                    case CreateTaskActionArguments.SelfArchivedState:

                        selfArchivedState = workflowMethodParam.Value;

                        break;
                }
            }

            if (roles.Count > 0)
            {
                var workflowId = Guid.Empty;
                if (context.Content.EntityType != null && context.Content.EntityType.AssociatedWorkflow != null)
                {
                    workflowId = context.Content.EntityType.AssociatedWorkflow.Id;
                }
                var workflowName = context.Content.EntityType != null && context.Content.EntityType.AssociatedWorkflow != null ? context.Content.EntityType.AssociatedWorkflow.Name.SingleString : string.Empty;

                task = new Task
                {
                    DateCreated = DateTime.Now,
                    DateModified = DateTime.Now,
                    Name = new CultureString(Thread.CurrentThread.CurrentCulture.Name, taskName),
                    Category = taskCategory,
                    ExpirationDate = DateTime.Now.AddDays(daysToExpire),
                    AlarmDate = DateTime.Now.AddDays(daysToExpire).AddDays(alarmDays * -1),
                    Priority = priority,
                    SourceCode = context.Content.Code,
                    SourceName = context.Content.Name,
                    SourceState = context.FinalState, // no puedo utilizar documentContext.Document.WorkflowState xq todavía tiene el estado inicial (no ha hecho flush hibernate)
                    SourceArea = GetAreaByEntity((BaseObject) context.Content),
                    Roles = roles,
                    SourceId = context.Content.Id,
                    SourceController = context.Content.EntityType != null ? Inflector.Pluralize(context.Content.EntityType.Entity) : "Documents",
                    WorkflowId = workflowId,
                    TransitionName = context.Transition,
                    UserCreator = context.User.Identity.Name,
                    Link = string.Empty,
                    Description = new CultureString(Thread.CurrentThread.CurrentCulture.Name, string.Format("Tarea creada por el workflow {0}", workflowName)),
                    SelfArchivedState = selfArchivedState
                };

                var doc = context.Content as Document;

                if(doc != null && !string.IsNullOrEmpty(doc.VersionLabel))
                {
                    task.VersionLabel = doc.VersionLabel;
                }

                task = taskService.SaveTask(task);                
            }

            if (notify && task != null)
            {
                // Enviamos una notificación a los usuarios que se les asigna la tarea
                var users = new List<User>();

                foreach (var user in roles.SelectMany(role => role.Users.Where(user => !users.Contains(user))))
                {
                    users.Add(user);
                }

                var messagingService = ServiceLocator.Current.GetInstance<IMessagingService>();

                var sender = new MailAddress(GlobalSettings.Current.Client, MailSettings.Current.MailingMail);

                var recipients = new UserListAddress(users);

                if (recipients.Addresses.Count() > 0)
                {
                    var url = GetUrl(siteView);

                    if (siteView == null)
                    {
                        siteView = SiteViewHelpers.GetSiteViewFromUrl(new HttpContextWrapper(HttpContext.Current));
                    }

                    //Si existe algún usuario al que se le tenga q notificar.
                    var urlDocument = string.Format("<a href=\"{0}Document/{1}/Show/{2}\"><b>{3}</b></a>",
                                                    url,
                                                    context.Content.EntityType != null
                                                        ? Inflector.Pluralize(context.Content.EntityType.Entity)
                                                        : "Documents",
                                                    context.Content.Code,
                                                    context.Content.Name);

                    var urlTask = string.Format("<a href=\"{0}Core/Tasks/Show/{1}\"><b>{2}</b></a>",
                                                url,
                                                task.Id,
                                                task.Name.SingleString);


                    var body = HttpContext.Current.Resource("Document, TaskNotificationMailText", urlTask, urlDocument);

                    // Campos a sustituir en la plantilla
                    var values = new List<TemplateFieldValue>
                                     {
                                         new TemplateFieldValue(TemplateFieldType.Text, "Body", body),
                                         new TemplateFieldValue(TemplateFieldType.Text, "ClientName",
                                                                GlobalSettings.Current.Client),
                                         new TemplateFieldValue(TemplateFieldType.Text, "ClientMail",
                                                                MailSettings.Current.ContactMail),
                                         new TemplateFieldValue(TemplateFieldType.Date, "SendDate",
                                                                DateTime.Now.ToLocalTime().ToString(CultureInfo.InvariantCulture)),
                                         new TemplateFieldValue(TemplateFieldType.Text, "Url", url)
                                     };


                    var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();


                    var repository = repositoryService.GetRepository(NetworkModule.TemplateRepository);
                    

                    var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();

                    var notifyTemplate = templateService.GetDefaultTemplateByEntity(TemplateEntity.Notify);

                    var htmlBody = MailNotificationFactory.GetMailBody(values, repository, notifyTemplate, siteView.DefaultLanguage);

                    var subject = HttpContext.Current.Resource("Document, TaskNotificationMailSubject");

                    var message = new MailMessageData(subject, htmlBody);

                    bool isSuccess;
                    messagingService.Send(sender, recipients, message, out isSuccess);
                }
            }            

            return new WorkflowResult(task != null);
        }

        private string GetUrl(SiteView siteView)
        {
            if (siteView == null)
            {
                string siteUrlForJobs = GlobalSettings.Current.SiteUrlForJobs;

                if (!string.IsNullOrEmpty(siteUrlForJobs))
                {
                    return siteUrlForJobs;
                }
            }

            var url = SiteViewHelpers.GetSiteViewUrl(new HttpContextWrapper(HttpContext.Current), siteView.Domain);
            return url;
        }

        public static string GetAreaByEntity(BaseObject entity)
        {
            if(entity!=null)
            {
                var nameSpace = entity.GetType().Namespace;
                if (nameSpace != null)
                {
                    const string pattern1 = "^Adapting\\.";
                    const string pattern2 = "\\.Domain(.*)$";
                    var rgx1 = new Regex(pattern1);
                    var rgx2 = new Regex(pattern2);
                    var outputStr1 = rgx1.Replace(nameSpace, "");
                    var outputStr2 = rgx2.Replace(outputStr1, "");
                    return outputStr2;
                }
            }
            return "Document";
        }

        /// <summary>
        /// Valida que la acción del xml esta bien definida
        /// Estructura:
        /// <code>
        ///     <action type="CreateTask">
        ///			<param name="taskName">Aprobar</param>
        ///			<param name="role">__SUP__</param>
        ///			<param name="role">__ADM__</param>
        ///         <param name="daysToExpire">60</param>
        ///         <param name="alarmDays">7</param>
        ///         <param name="priority">Low</param>
        ///		</action>
        /// </code>
        /// </summary>
        /// <returns></returns>
        public WorkflowResult Validate(WorkflowAction action)
        {
            if (action.WorkflowParams == null || action.WorkflowParams.Count == 0)
            {
                return new WorkflowResult(false, "La acción \"CreateTask\" requiere parámetros obligatorios: \"taskName\" y \"role\".");
            }

            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var taskService = ServiceLocator.Current.GetInstance<ITaskService>();

            var taskNameIsNotEmpty = false;
            var roleIsNotEmpty = false;

            int daysToExpire = 0;
            int alarmDays = 0;

            foreach (var actionParam in action.WorkflowParams)
            {
                switch (actionParam.Name)
                {
                    case CreateTaskActionArguments.TaskName:
                        if (string.IsNullOrEmpty(actionParam.Value))
                        {
                            return new WorkflowResult(false,
                                                             "No se ha indicado un nombre a la tarea en la acción \"CreateTask\".");
                        }
                        taskNameIsNotEmpty = true;
                        break;
                    case CreateTaskActionArguments.Role:
                        if (string.IsNullOrEmpty(actionParam.Value))
                        {
                            return new WorkflowResult(false,
                                                             "No se ha indicado un código de rol en el parámetro \"role\" de la acción \"CreateTask\".");
                        }

                        if (userService.GetRole(actionParam.Value) == null)
                        {
                            return new WorkflowResult(false,
                                                             string.Format(
                                                                 "En la acción \"CreateTask\" se ha indicado un rol con código {0} que no existe en el sistema.",
                                                                 actionParam.Value));
                        }

                        roleIsNotEmpty = true;
                        break;

                    case CreateTaskActionArguments.User:
                        if (string.IsNullOrEmpty(actionParam.Value))
                        {
                            return new WorkflowResult(false,
                                                             "No se ha indicado un código de usuario en el parámetro \"user\" de la acción \"CreateTask\".");
                        }

                        var user = userService.GetUser(actionParam.Value);

                        if (user == null)
                        {
                            return new WorkflowResult(false,
                                                             string.Format(
                                                                 "En la acción \"CreateTask\" se ha indicado un usuario con código {0} que no existe en el sistema.",
                                                                 actionParam.Value));
                        }

                        roleIsNotEmpty = true;
                        break;

                    case CreateTaskActionArguments.Orgnization:
                        if (string.IsNullOrEmpty(actionParam.Value))
                        {
                            return new WorkflowResult(false,
                                                             "No se ha indicado un código de organización en el parámetro \"organization\" de la acción \"CreateTask\".");
                        }

                        var organization = userService.GetOrganization(actionParam.Value);

                        if (organization == null)
                        {
                            return new WorkflowResult(false,
                                                             string.Format(
                                                                 "En la acción \"CreateTask\" se ha indicado una organización con código {0} que no existe en el sistema.",
                                                                 actionParam.Value));
                        }

                        roleIsNotEmpty = true;
                        break;
                    case CreateTaskActionArguments.Priority:

                        try
                        {
                            var priority = (TaskPriority)Enum.Parse(typeof(TaskPriority), actionParam.Value);
                        }
                        catch (Exception)
                        {
                            return new WorkflowResult(false,
                                                             "El valor del parámetro \"priority\" de la acción \"CreateTask\" no es válido. Valores válidos: Low, Normal, High.");
                        }

                        break;
                    case CreateTaskActionArguments.Category:

                        var category = taskService.GetCategory(actionParam.Value);

                        if (category == null)
                        {
                            return new WorkflowResult(false, string.Format("En la acción \"CreateTask\" se ha indicado una categoría con código {0} que no existe en el sistema.", actionParam.Value));
                        }

                        break;
                    case CreateTaskActionArguments.DaysToExpire:
                        if (!int.TryParse(actionParam.Value, out daysToExpire))
                        {
                            return new WorkflowResult(false,
                                                             "Introduzca un valor entero en el parámetro \"daysToExpire\" de la acción  \"CreateTask\".");
                        }
                        break;

                    case CreateTaskActionArguments.AlarmDays:
                        if (!int.TryParse(actionParam.Value, out alarmDays))
                        {
                            return new WorkflowResult(false,
                                                             "Introduzca un valor entero en el parámetro \"alarmDays\" de la acción  \"CreateTask\".");
                        }
                        break;
                    case CreateTaskActionArguments.Notify:

                        bool notify;

                        if (!bool.TryParse(actionParam.Value, out notify))
                        {
                            return new WorkflowResult(false,
                                                             "Los valores posible para el parámetro \"nofity\" de por la acción \"CreateTask\" son \"true, false, 1 o 0\".");
                        }

                        break;
                    case CreateTaskActionArguments.NotifyOn:

                        var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

                        var siteView = siteService.GetSiteViewByDomain(actionParam.Value);
                        if (siteView == null)
                        {
                            return new WorkflowResult(false, "No existe un sitio web {0} para validar el parametro \"NotifyOn\"  la acción \"CreateTask\"");
                        }

                        break;

                    case CreateTaskActionArguments.SelfArchivedState:
                        
                        // Parámetro opcional
                        
                        break;

                    default:
                        return new WorkflowResult(false,
                                                         string.Format(
                                                             "El parámetro {0} no es reconocido por la acción \"CreateTask\".",
                                                             actionParam.Name));
                }
            }

            if (!taskNameIsNotEmpty)
            {
                return new WorkflowResult(false,
                                                 "Falta el parámetro obligatorio \"taskName\" en la acción \"CreateTask\"");
            }

            if (!roleIsNotEmpty)
            {
                return new WorkflowResult(false,
                                                 "Se debe indicar al menos un destinatario en la acción \"CreateTask\", parámetros \"role\", \"organization\" o \"user\"");
            }

            // Si se indica una alarma también se debe indicar la fecha de caducidad para saber que día lanzar la alarma
            if (alarmDays != 0 && daysToExpire == 0)
            {
                return new WorkflowResult(false,
                                                 "En la acción \"CreateTask\" si indica un valor para el parámetro \"alarmDays\" también debe indicar un valor en el parámetro \"daysToExpire\".");
            }

            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Asigna una tarea sobre el contenido actual asignada a los roles indicados";
        }

        public string GetDisplayName()
        {
            return "Crear tarea";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            var arguments = new List<WorkflowArgumentInfo>
                                {
                                    new WorkflowArgumentInfo(CreateTaskActionArguments.TaskName, "Nombre", "Nombre de la tarea", 1, 1, FieldType.String),
                                    new WorkflowArgumentInfo(CreateTaskActionArguments.Role, "Rol", "Código del rol al que se le asigna la tarea", 0, 1, FieldType.String),                                       
                                    new WorkflowArgumentInfo(CreateTaskActionArguments.User, "Usuario", "Código del usuario al que se le asigna la tarea (este parámetro se puede repetir n veces)", 0, 1, FieldType.String),
                                    new WorkflowArgumentInfo(CreateTaskActionArguments.Orgnization, "Organización", "Código de la organización a la que se le asigna la tarea (este parámetro se puede repetir n veces)", 0, 1, FieldType.String),
                                    new WorkflowArgumentInfo(CreateTaskActionArguments.AlarmDays, "Días para lanzar alarma", "Número de días que se mostrará una alarma antes de que caduque la tarea, por defecto 3 días", 0, 1, FieldType.Int),
                                    new WorkflowArgumentInfo(CreateTaskActionArguments.DaysToExpire, "Días de validez", "Número de días en que caducará la tarea, por defecto 30 días", 0, 1, FieldType.Int),
                                    new WorkflowArgumentInfo(CreateTaskActionArguments.Priority, "Prioridad", "Posibles valores: low, normal (por defecto), high", 0, 1, FieldType.String),
                                    new WorkflowArgumentInfo(CreateTaskActionArguments.Notify, "Notificación", "Indica si se envía una notificación por mail a los usuarios que se les ha asignado la tarea (opcional). Posibles valores: 1, 0, true o false.", 0, 1, FieldType.Boolean),
                                    new WorkflowArgumentInfo(CreateTaskActionArguments.NotifyOn, "Sitio de Notificación", "Sitio web donde se envia la notificación (opcional).", 0, 1, FieldType.String),
                                    new WorkflowArgumentInfo(CreateTaskActionArguments.Category, "Categoría", "Código de la categoría a la que pertenece la tarea (opcional).", 0, 1, FieldType.String),
                                    new WorkflowArgumentInfo(CreateTaskActionArguments.Category, "Categoría", "Código de la categoría a la que pertenece la tarea (opcional).", 0, 1, FieldType.String),
                                    new WorkflowArgumentInfo(CreateTaskActionArguments.SelfArchivedState, "Auto-archivado", "Estado de workflow que indica cuando la tarea se archivará. Este parámetro permite las palabras clave \"[Never]\" que indica que nunca se archivará y \"[OnChangeState]\" que indica que se archivará en el siguiente cambio de estado (esta última es la opción por defecto).", 0, 1, FieldType.String)
                                };
            return arguments;
        }

        internal class CreateTaskActionArguments
        {
            public const string TaskName = "taskName";
            public const string Role = "role";
            public const string User = "user";
            public const string Orgnization = "organization";
            public const string AlarmDays = "alarmDays";
            public const string DaysToExpire = "daysToExpire";
            public const string Priority = "priority";
            public const string Notify = "notify";
            public const string Category = "category";
            public const string NotifyOn = "notifyOn";
            public const string SelfArchivedState = "selfArchivedState";
        }
    }
}
