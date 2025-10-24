using System.IO;
using Adapting.Common.Providers;
using Adapting.Core.Messaging;
using Castle.Core.Internal;

namespace Adapting.Network.Services
{
    using System.Globalization;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Web;

    using Common.Attributes;
    using Common.Data;
    using Common.Events;
    using Common.Exceptions;
    using Common.Messaging;
    using Common.Validation;
    using Core.Application;
    using Core.Membership;
    using Core.Tasks;
    using Core.Contents;
    using Core.Template;
    using Core.Web.Messaging;
    using Core.Web.Settings;
    using CodeGenerators.Context;
    using Domain.Messaging;
    using Core.Workflow;

    using NHibernate;
    using NHibernate.Criterion;
    using NHibernate.Transform;
    using FluentNHibernate.Mapping;

    [Service]
    public class TaskService : ITaskService
    {
        public IRepository<Task> TaskRepository { get; set; }
        public IRepository<TaskCategory> CategoryRepository { get; set; }
        public StaticContentCodeGenerator ContentCodeGenerator { get; set; }

        public IAuthorizationService AuthorizationService { get; set; }

        public IMessagingService MessagingService { get; set; }
        public IConfigurationService ConfigurationService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public ITemplateService TemplateService { get; set; }
        public IUserService UserService { get; set; }
        public IWorkflowService WorkflowService { get; set; }

        public TaskService(IRepository<Task> taskRepository, IRepository<TaskCategory> categoryRepository, StaticContentCodeGenerator contentCodeGenerator)
        {
            this.TaskRepository = taskRepository;
            this.CategoryRepository = categoryRepository;
            this.ContentCodeGenerator = contentCodeGenerator;
            
        }

        public void Initialize() { }

        public Task GetTask(Guid id)
        {
            return TaskRepository.Get(id);
        }

        public IQueryable<Task> FindAllTasks()
        {
            return TaskRepository.FindAll();
        }

        public IQueryOver<Task, Task> FindAllTasksQO()
        {
            return this.TaskRepository.FindAllQueryOver();
        }
        public IQueryOver<Task, Task> FindAllTasksQO(bool IsReadUncommit=false)
        {
            return this.TaskRepository.FindAllQueryOver(IsReadUncommit);
        }
        public IQueryable<Task> FindAllTasksByRole(Role rol)
        {
            return TaskRepository.FindAll().Where(x => x.Roles.Contains(rol));
        }

        /// <summary>
        /// Obtiene todas las tareas asociadas al usuario (a cualquier de sus roles u organizaciones)
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public IQueryable<Task> GetTasks(User user)
        {
            var tasks = new List<Task>();

            if (user == null) return tasks.AsQueryable();

            var rolConsultados = new List<String>();

            // TODO :: ¿No sería más fácil filtrar la lista de tareas por rol?
            // Obtenemos tareas asociadas a los roles del usuario
            foreach (var role in user.Roles)
            {
                if (rolConsultados.All(x => x != role.Code))
                {
                    rolConsultados.Add(role.Code);
                    foreach (var task in role.Tasks)
                    {
                        if (!tasks.Contains(task))
                        {
                            tasks.Add(task);
                        }
                    }
                }
            }

            // Obtenemos tareas asociadas a alguna organización del usuario
            foreach (var organization in user.Organizations)
            {
                if (rolConsultados.All(x => x != "o" + organization.Id))
                {
                    rolConsultados.Add("o" + organization.Id);

                    var organizationRole = organization.Roles.FirstOrDefault(x => x.Code == "o" + organization.Id);

                    if (organizationRole != null)
                    {
                        foreach (var task in organizationRole.Tasks)
                        {
                            if (!tasks.Contains(task))
                            {
                                tasks.Add(task);
                            }
                        }
                    }
                }
            }

            //Obtenemos las tareas asignadas al rol usuario en caso que no haya sido añadido a user.Roles
            var userRol = UserService.GetOrCreateHiddenRoleForUser(user);
            if (rolConsultados.All(x => x != userRol.Code))
            {
                rolConsultados.Add(userRol.Code);
                foreach (var task in userRol.Tasks)
                {
                    if (!tasks.Contains(task))
                    {
                        tasks.Add(task);
                    }
                }
            }
            return tasks.AsQueryable();
        }

        /// <summary>
        /// Obtiene todas las tareas asociadas al usuario (a cualquier de sus roles u organizaciones)
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public IQueryOver<Task, Task> GetTasksQO(User user)
        {
            return GetTasksQO(user, false, null, false);
        }
        public IQueryOver<Task, Task> GetTasksQOO(User user,bool IsReadUnCommit=false)
        {
            return GetTasksQO(user, false, null, false,IsReadUnCommit);
        }
        /// <summary>
        /// Obtiene todas las tareas asociadas al usuario (a cualquier de sus roles u organizaciones)
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public IQueryOver<Task, Task> GetTasksQO(User user, bool withCreated)
        {
            return GetTasksQO(user, withCreated, null, false,false);
        }
        public IQueryOver<Task, Task> GetTasksQO(User user, bool withCreated,bool IsReadCommit=false)
        {
            return GetTasksQO(user, withCreated, null, false,IsReadCommit);
        }

        /// <summary>
        /// Obtiene todas las tareas asociadas al usuario (a cualquier de sus roles u organizaciones)
        /// </summary>
        /// <param name="user">Usuario</param>
        /// <param name="withCreated">Adicionar las tareas creadas por el usuario</param>
        /// <param name="moreIds">Lista de ids de roles que tambien se traeran las tareas</param>
        /// <param name="withoutOur">Solo las tareas de moreIds excluyendo las del usuario</param>
        /// <returns></returns>
        private IQueryOver<Task, Task> GetTasksQO(User user, bool withCreated, List<Guid> moreIds, bool withoutOur)
        {
            List<Guid> ids;
            if (moreIds != null)
            {
                ids = moreIds;
            }
            else
            {
                ids = new List<Guid>();
            }

            if (user == null) return null;

            var oursIdsRoles = UserService.GetIdsRolesFromUser(user);

            if (!withoutOur)
            {
                ids.AddRange(oursIdsRoles);
            }
            else
            {
                foreach (Guid idRole in oursIdsRoles)
                {
                    if (ids.Contains(idRole))
                        ids.Remove(idRole);
                }
            }

            ids = ids.Distinct().ToList();

            Role role1 = new Role();
            role1 = null;
            if (!withCreated && !withoutOur)
                return TaskRepository.FindAllQueryOver().JoinAlias(x => x.Roles, () => role1).WhereRestrictionOn(() => role1.Id).IsIn(ids).TransformUsing(Transformers.DistinctRootEntity);

            if (withoutOur)
            {
                var notin = QueryOver.Of<Task>().JoinAlias(x => x.Roles, () => role1).WhereRestrictionOn(() => role1.Id).IsIn(oursIdsRoles).Select(Projections.Distinct(Projections.Property<Task>(t => t.Id)));

                return TaskRepository.FindAllQueryOver().JoinAlias(x => x.Roles, () => role1).WhereRestrictionOn(() => role1.Id).IsIn(ids).WithSubquery.WhereProperty(t => t.Id).NotIn(notin).TransformUsing(Transformers.DistinctRootEntity);
            }
              

            if(ids.Count() > 0)
                return TaskRepository.FindAllQueryOver().JoinAlias(x => x.Roles, () => role1).Where(Restrictions.On(() => role1.Id).IsIn(ids) || Restrictions.On<Task>(x => x.UserCreator).IsLike(user.Name)).TransformUsing(Transformers.DistinctRootEntity);

            return TaskRepository.FindAllQueryOver().WhereRestrictionOn(x => x.UserCreator).IsLike(user.Name).TransformUsing(Transformers.DistinctRootEntity);
        }
        private IQueryOver<Task, Task> GetTasksQO(User user, bool withCreated, List<Guid> moreIds, bool withoutOur,bool IsReadCommit=false)
        {
            List<Guid> ids;
            if (moreIds != null)
            {
                ids = moreIds;
            }
            else
            {
                ids = new List<Guid>();
            }

            if (user == null) return null;

            var oursIdsRoles = UserService.GetIdsRolesFromUser(user);

            if (!withoutOur)
            {
                ids.AddRange(oursIdsRoles);
            }
            else
            {
                foreach (Guid idRole in oursIdsRoles)
                {
                    if (ids.Contains(idRole))
                        ids.Remove(idRole);
                }
            }

            ids = ids.Distinct().ToList();

            Role role1 = new Role();
            role1 = null;
            if (!withCreated && !withoutOur)
            {
                var subQuery = QueryOver.Of<TasksRoles>().WhereRestrictionOn(x => x.RoleId).IsIn(ids).TransformUsing(Transformers.DistinctRootEntity)
                                                          .Select(Projections.SqlProjection("TaskId", new[] { "TaskId" }, new NHibernate.Type.IType[] { NHibernateUtil.Guid }));
                
                return TaskRepository.FindAllQueryOver(IsReadCommit).WithSubquery.WhereProperty(x => x.Id).In(subQuery);
            }
                
            if (withoutOur)
            {
                var notin = QueryOver.Of<Task>().JoinAlias(x => x.Roles, () => role1).WhereRestrictionOn(() => role1.Id).IsIn(oursIdsRoles).Select(Projections.Distinct(Projections.Property<Task>(t => t.Id)));

                return TaskRepository.FindAllQueryOver(IsReadCommit).JoinAlias(x => x.Roles, () => role1).WhereRestrictionOn(() => role1.Id).IsIn(ids).WithSubquery.WhereProperty(t => t.Id).NotIn(notin).TransformUsing(Transformers.DistinctRootEntity);
            }


            if (ids.Count() > 0)
                return TaskRepository.FindAllQueryOver(IsReadCommit).JoinAlias(x => x.Roles, () => role1).Where(Restrictions.On(() => role1.Id).IsIn(ids) || Restrictions.On<Task>(x => x.UserCreator).IsLike(user.Name)).TransformUsing(Transformers.DistinctRootEntity);

            return TaskRepository.FindAllQueryOver(IsReadCommit).WhereRestrictionOn(x => x.UserCreator).IsLike(user.Name).TransformUsing(Transformers.DistinctRootEntity);
        }
        public IQueryOver<Task, Task> FindAllTasksWithoutOursQO(User user)
        {
            var oursIdsRoles = UserService.GetIdsRolesFromUser(user);
            Role role1 = new Role();
            role1 = null;
            var notin = QueryOver.Of<Task>().JoinAlias(x => x.Roles, () => role1).WhereRestrictionOn(() => role1.Id).IsIn(oursIdsRoles).Select(Projections.Distinct(Projections.Property<Task>(t => t.Id)));

            return TaskRepository.FindAllQueryOver().WithSubquery.WhereProperty(t => t.Id).NotIn(notin).TransformUsing(Transformers.DistinctRootEntity);
        }
        public IQueryOver<Task, Task> FindAllTasksWithoutOursQO(User user, bool IsReadUncommit = false, bool SkipCurrentUser = false)
        {
            if (SkipCurrentUser)
            {
                return TaskRepository.FindAllQueryOver(IsReadUncommit);
            }

            var oursIdsRoles = UserService.GetIdsRolesFromUser(user);
            Role role1 = new Role();
            role1 = null;
            var notin = QueryOver.Of<Task>().JoinAlias(x => x.Roles, () => role1).WhereRestrictionOn(() => role1.Id).IsIn(oursIdsRoles).Select(Projections.Distinct(Projections.Property<Task>(t => t.Id)));

            return TaskRepository.FindAllQueryOver(IsReadUncommit).WithSubquery.WhereProperty(t => t.Id).NotIn(notin).TransformUsing(Transformers.DistinctRootEntity);

        }
        /// <summary>
        /// Obtiene todas las tareas asociadas a los usuarios de las organizaciones y Roles del supervisor (Sin incluir las organizaciones y roles de dichos usuarios)
        /// </summary>
        /// <param name="user">Supervisor</param>
        /// <returns></returns>
        public IQueryable<Task> GetTasksToSupervise(User user)
        {
            var users = new List<User>();
            var tasks = new List<Task>();

            if (user == null) return tasks.AsQueryable();

            //Primero se añaden las tareas del supervisor (incluyendo rol y organización)
            users.Add(user);
            tasks.AddRange(GetTasks(user));

            //Se omite las lineas de arriba porque user.Roles trae el rol_organizacion
            foreach (var rol in user.Roles.Where(x => x.Hidden))
            {
                foreach (var userRol in UserService.FindUsersByRole(rol))
                {
                    if (!users.Contains(userRol))
                    {
                        users.Add(userRol);
                        var roleUser = UserService.GetOrCreateHiddenRoleForUser(userRol);
                        foreach (var task in roleUser.Tasks)
                        {
                            if (!tasks.Contains(task))
                            {
                                tasks.Add(task);
                            }
                        }
                    }
                }
            }

            return tasks.AsQueryable();
        }

        /// <summary>
        /// Obtiene todas las tareas asociadas a los usuarios de las organizaciones y Roles del supervisor (Sin incluir las organizaciones y roles de dichos usuarios)
        /// </summary>
        /// <param name="user">Supervisor</param>
        /// <returns></returns>
        public IQueryOver<Task, Task> GetTasksToSuperviseQO(User user)
        {
            var users = new List<User>();

            if (user == null) return null;

            var newIds = new List<Guid>();

            //Se omite las lineas de arriba porque user.Roles trae el rol_organizacion
            foreach (var rol in user.Roles.Where(x => x.Hidden))
            {
                if (rol.RoleType.Name.ToLower().Contains("organization"))
                {
                    Guid orgId;
                    var orgChildCount = 1;
                    if (Guid.TryParse(rol.Code, out orgId))
                    {
                        orgChildCount = UserService.FindAllQueryOrganizations().Where(x => x.Parent.Id == orgId).RowCount();
                    }
                    else
                    {
                        if (Guid.TryParse(rol.Code.TrimStart('o'), out orgId))
                        {
                            orgChildCount = UserService.FindAllQueryOrganizations().Where(x => x.Parent.Id == orgId).RowCount();
                        }
                    }

                    if (orgChildCount > 0)
                    {
                        continue;
                    }
                }

                foreach (var userRol in UserService.FindUsersByRole(rol))
                {
                    if (!users.Contains(userRol))
                    {
                        users.Add(userRol);
                        var roleUser = UserService.GetOrCreateHiddenRoleForUser(userRol);
                        newIds.Add(roleUser.Id);
                    }
                }
            }
            if(newIds.Count > 0)
                return GetTasksQO(user, false, newIds, true);
            return GetTasksQO(user, false);
        }
        public IQueryOver<Task, Task> GetTasksToSuperviseQO(User user,bool IsReadCommit=false, bool skipCurrentUser=false)
        {
            var users = new List<User>();

            if (user == null) return null;

            var newIds = new List<Guid>();

            //Se omite las lineas de arriba porque user.Roles trae el rol_organizacion
            foreach (var rol in user.Roles.Where(x => x.Hidden))
            {
                if (rol.RoleType.Name.ToLower().Contains("organization"))
                {
                    Guid orgId;
                    var orgChildCount = 1;
                    if (Guid.TryParse(rol.Code, out orgId))
                    {
                        orgChildCount = UserService.FindAllQueryOrganizations(IsReadCommit).Where(x => x.Parent.Id == orgId).RowCount();
                    }
                    else
                    {
                        if (Guid.TryParse(rol.Code.TrimStart('o'), out orgId))
                        {
                            orgChildCount = UserService.FindAllQueryOrganizations(IsReadCommit).Where(x => x.Parent.Id == orgId).RowCount();
                        }
                    }

                    if (orgChildCount > 0)
                    {
                        continue;
                    }
                }

                // Se optimiza la obtencion de tarea #5557
                var userslist = UserService.FindUsersByRole(rol).Select(x => "u" + x.Id);
                var roles = UserService.FindAllQueryRoles().Where(x => x.Code.IsIn(userslist.ToArray()));
                var id = roles.List().Select(x => x.Id);
                newIds.AddRange(id);
            }

            if (skipCurrentUser)
            {
                if (newIds.Count > 0)
                    return GetTasksQO(user, false, newIds, false, true);
                return GetTasksQO(user, false, true);
            }
            else
            {
                if (newIds.Count > 0)
                    return GetTasksQO(user, false, newIds, true, true);
                return GetTasksQO(user, false, true);
            }
           
        }
        public IQueryable<Task> GetAssignedAndCreatedTasks(User user)
        {
            var assingedTasks=GetTasks(user);
            var createdTasks=FindAllTasks().Where(x => x.UserCreator == user.Name);
            return assingedTasks.Union(createdTasks);
        }

        public IQueryOver<Task, Task> GetCreatedTasksQO(User user)
        {
            return TaskRepository.FindAllQueryOver().WhereRestrictionOn(x => x.UserCreator).IsLike(user.Name);
        }
        public IQueryOver<Task, Task> GetCreatedTasksQO(User user,bool IsReadCommit=false)
        {
            return TaskRepository.FindAllQueryOver(IsReadCommit).WhereRestrictionOn(x => x.UserCreator).IsLike(user.Name);
        }
        /// <summary>
        /// obtiene las tareas creadas por el usuario <paramref name="user"/>.
        /// </summary>
        /// <param name="user">Usuario referencia</param>
        /// <returns></returns>
        public IQueryable<Task> GetCreatedTasksByUser(User user)
        {  
            return  FindAllTasks().Where(x => x.UserCreator == user.Name);
        }

        public TaskCategory GetCategory(Guid id)
        {
            return CategoryRepository.Get(id);
        }

        public TaskCategory GetCategory(string code)
        {
            return CategoryRepository.FindOne(x => x.Code == code);
        }

        public IQueryable<TaskCategory> FindAllCategories()
        {
            return CategoryRepository.FindAll();
        }

        public TaskCategory SaveCategory(TaskCategory taskCategory)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingCategory(taskCategory, e);

            if (!e.Cancel)
            {
                var savedTask = CategoryRepository.SaveOrUpdate(taskCategory);

                OnAfterSavingCategory(taskCategory, e);

                return savedTask;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public void DeleteCategory(TaskCategory taskCategory)
        {
            var e = new DeleteEventArgs();

            OnDeletingCategoryValidation(taskCategory, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingCategory(taskCategory, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            CategoryRepository.Delete(taskCategory);
       }

        public Task SaveTask(Task task)
        {
            var e = new SaveEventArgs();

            if (task != null)
            {
                e.IsNew = task.Id == Guid.Empty;
            }

            OnBeforeSavingTask(task, e);

            if (!e.Cancel)
            {
                var savedTask = TaskRepository.SaveOrUpdate(task);

                OnAfterSavingTask(task, e);

                return savedTask;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public void DeleteTask(Task task)
        {
            var e = new DeleteEventArgs();

            OnDeletingTaskValidation(task, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingTask(task, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            TaskRepository.Delete(task);
        }

        public string GenerateTaskCategoryCode()
        {
            var context = new TaskCategoryGeneratorContext(this);
            return this.ContentCodeGenerator.Generate(typeof(TaskCategory), GlobalSettings.Current.TaskCategoriesCodeGenerator, context, false);
        }

        public IQueryable<Task> GetTasksWithAlarmForToday()
        {
            var allTasks = TaskRepository.FindAll();
            var tasks = allTasks.Where(
                x =>
                !x.IsCompleted && !x.IsArchived && x.AlarmDate.HasValue &&
                x.AlarmDate.Value.Date == DateTime.Today.Date);

            return tasks;
        }

        /// <summary>
        /// Valida que tenga permisos para marcar como resuelta la tarea
        /// </summary>       
        public bool HasPermissionToViewTask(Task task, IPrincipal user)
        {
            if (task == null)
            {
                return false;
            }

            // o (el usuario es super o partner) 
            if (user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner))
            {
                return true;
            }

            if (!AuthorizationService.CheckAccess(user, new[] { "Task_Edit" }))
            {
                return false;
            }

            // Si la tarea tiene el rol Todos 
            if (task.Roles.Any(x => x.Code == Role.All))
            {
                return true;
            }

            // o (Registrados y el usuario actual esta registrado) 
            if (task.Roles.Any(x => x.Code == Role.Registered) && user.Identity.IsAuthenticated)
            {
                return true;
            }

            // o algún rol del usuario 
            if (task.Roles.Any(role => user.IsInRole(role.Code)))
            {
                return true;
            }

            // o (el usuario es supervisor de tareas)
            if (AuthorizationService.CheckAccess(user, new[] { "Task_Supervise", "Task_SuperviseMyRoles" }))
            {
                return true;
            }

            var current = user.Identity.Name;

            if (!string.IsNullOrEmpty(current) && current == task.UserCreator)
            {
                return true;
            }

            return false;
        }

        public TaskNotificationsResult SendTaskNotifications(string messageBody, Task taskToNotify, List<User> users)
        {
            return SendTaskNotifications(messageBody, taskToNotify, users, GlobalSettings.Current.SendIcsByMailFromTaskNotification);
        }

        public TaskNotificationsResult SendTaskNotifications(string messageBody, Task taskToNotify, List<User> users, bool sendICS)
        {
            return SendTaskNotifications(messageBody, taskToNotify, users, string.Empty, sendICS);
        }

        public TaskNotificationsResult SendTaskNotifications(string messageBody, Task taskToNotify, List<User> users,
            string siteUrlDomain)
        {
            return SendTaskNotifications(messageBody, taskToNotify, users, siteUrlDomain, GlobalSettings.Current.SendIcsByMailFromTaskNotification);
        }

        public TaskNotificationsResult SendTaskNotifications(string messageBody,Task taskToNotify, List<User> users, string siteUrlDomain, bool sendICS)
        {
            var result = new TaskNotificationsResult
            {
                NotificationResults = new List<TaskNotificationResult>()
            };

            var fromMailEntry = ConfigurationService.GetConfigurationEntry("MailService", "MailMailing");

            var fromEmail = fromMailEntry.Value;

            if (taskToNotify == null)
            {
                result.Message = "No hay tarea a noticar";

                return result;
            }

            if (!ValidationHelpers.IsEmail(fromEmail))
            {
                result.Message = "El email del emisor no es valido: " + fromEmail;

                return result;
            }

            var mailSender = new MailAddress(string.Empty, fromEmail);

            if (string.IsNullOrEmpty(siteUrlDomain))
            {
                var urlEntry = ConfigurationService.GetConfigurationEntry("Network", "SiteUrlForJobs");
                siteUrlDomain = urlEntry != null ? urlEntry.Value.TrimEnd('/') : string.Empty;
            }

            var clientNameEntry = ConfigurationService.GetConfigurationEntry("Network", "Client");
            var contactMailEntry = ConfigurationService.GetConfigurationEntry("MailService", "MailContact");

            var baseValues = new List<TemplateFieldValue>
                                     {
                                         new TemplateFieldValue(TemplateFieldType.Text, "ClientName", clientNameEntry != null ? clientNameEntry.Value : string.Empty),
                                         new TemplateFieldValue(TemplateFieldType.Text, "ClientMail", contactMailEntry != null ? contactMailEntry.Value : string.Empty),
                                         new TemplateFieldValue(TemplateFieldType.Date, "SendDate", DateTime.Now.ToLocalTime().ToString(CultureInfo.InvariantCulture)),
                                         new TemplateFieldValue(TemplateFieldType.Text, "Url", siteUrlDomain)
                                     };

            var repository = RepositoryService.GetRepository(NetworkModule.TemplateRepository);

            var notifyTemplate = TemplateService.GetDefaultTemplateByEntity(TemplateEntity.Notify);

            // Obtenemos correos a los que enviar la alarma de esta tarea
            var mails = new List<string>();
            

            Attachment ics = null;

            var resultList = ApplyKeywork(taskToNotify, messageBody, siteUrlDomain, ics, sendICS);
            messageBody = resultList["message"].ToString();
            ics = (Attachment)resultList["ics"];

            var attachmentList = new List<Attachment>();

            if (ics != null)
            {
                attachmentList.Add(ics);
            }

            var bodyTemplate = new TemplateFieldValue(TemplateFieldType.Text, "Body", messageBody);


            baseValues.Add(bodyTemplate);


            var subject = string.Format("Notificación de tarea pendiente: {0}", taskToNotify.Name.SingleString);

            var subjectMessage = HttpContext.GetGlobalResourceObject("Messages", "TaskNotificationSubject");

            if (subjectMessage != null)
            {
                subject = ApplyKeywork(taskToNotify, subjectMessage.ToString(), siteUrlDomain, ics, false)["message"].ToString();
            }
            foreach (var user in users.Where(user => user.AllowMailing && !mails.Contains(user.Email)))
            {
                mails.Add(user.Email);
            }
            Dictionary<string, List<string>> emails = new Dictionary<string, List<string>>()
            {
                { "TO",mails}
            };
            var htmlBody = MailNotificationFactory.GetMailBody(baseValues, repository, notifyTemplate, string.Empty);

            // Enviamos correos   
            var message = new MailMessageWithAttachments(subject, htmlBody, attachmentList);

            if (mails.Any())
            {
                var mailRecipient = new MailAddress(string.Empty, mails[0]);

                bool isSuccess;
                List<Guid> content = new List<Guid>()
                {
                    taskToNotify.SourceId
                };
                var sendResult = MessagingService.Send(mailSender, mailRecipient, message, emails, content, out isSuccess);

                result.NotificationResults.Add(new TaskNotificationResult
                {
                    IsSuccess = sendResult.IsSuccess,
                    Message = sendResult.Error,
                    Recipient = mailRecipient.Address
                });
            }

            return result;
        }

        public TaskNotificationsResult SendTaskNotifications(string messageBody, IQueryable<Task> tasksToNotify)
        {
            var result = new TaskNotificationsResult
                             {
                                 NotificationResults = new List<TaskNotificationResult>()
                             };                                        

            var fromMailEntry = ConfigurationService.GetConfigurationEntry("MailService", "MailMailing");

            var fromEmail = fromMailEntry.Value;

            if (tasksToNotify.Count() == 0)
            {
                result.Message = "No hay tareas a noticar";

                return result;
            }

            if (!ValidationHelpers.IsEmail(fromEmail))
            {
                result.Message = "El email del emisor no es valido: " + fromEmail;

                return result;
            }

            var mailSender = new MailAddress(string.Empty, fromEmail);
          

            var urlEntry = ConfigurationService.GetConfigurationEntry("Network", "SiteUrlForJobs");

            var siteUrlDomain = urlEntry != null ? urlEntry.Value.TrimEnd('/') : string.Empty;

            var clientNameEntry = ConfigurationService.GetConfigurationEntry("Network", "Client");
            var contactMailEntry = ConfigurationService.GetConfigurationEntry("MailService", "MailContact");

            var baseValues = new List<TemplateFieldValue>
                                     {                                         
                                         new TemplateFieldValue(TemplateFieldType.Text, "ClientName", clientNameEntry != null ? clientNameEntry.Value : string.Empty),
                                         new TemplateFieldValue(TemplateFieldType.Text, "ClientMail", contactMailEntry != null ? contactMailEntry.Value : string.Empty),
                                         new TemplateFieldValue(TemplateFieldType.Date, "SendDate", DateTime.Now.ToLocalTime().ToString(CultureInfo.InvariantCulture)),
                                         new TemplateFieldValue(TemplateFieldType.Text, "Url", siteUrlDomain)
                                     };            

            var repository = RepositoryService.GetRepository(NetworkModule.TemplateRepository);
           
            var notifyTemplate = TemplateService.GetDefaultTemplateByEntity(TemplateEntity.Notify);

            foreach (var task in tasksToNotify)
            {
                // Obtenemos correos a los que enviar la alarma de esta tarea
                var mails = new List<string>();

                if (task.Roles == null) continue;

                Attachment ics = null;

                var resultList = ApplyKeywork(task, messageBody, siteUrlDomain, ics, GlobalSettings.Current.SendIcsByMailFromTaskNotification);
                messageBody = resultList["message"].ToString();
                ics = (Attachment)resultList["ics"];

                var attachmentList = new List<Attachment>();

                if (ics != null)
                {
                    attachmentList.Add(ics);
                }

                var bodyTemplate = new TemplateFieldValue(TemplateFieldType.Text, "Body", messageBody);


                baseValues.Add(bodyTemplate);
               

                var subject = string.Format("Notificación de tarea pendiente: {0}", task.Name.SingleString);

                var subjectMessage = HttpContext.GetGlobalResourceObject("Messages", "TaskNotificationSubject");

                if (subjectMessage != null)
                {
                    subject = ApplyKeywork(task, subjectMessage.ToString(), siteUrlDomain, ics, false)["message"].ToString(); ;
                }
                foreach (var user in task.Roles.SelectMany(role => role.Users.Where(user => user.AllowMailing && !mails.Contains(user.Email))))
                {                    
                    mails.Add(user.Email);
                }
                Dictionary<string, List<string>> emails = new Dictionary<string, List<string>>()
                    {
                        { "TO", mails}
                    };
                var htmlBody = MailNotificationFactory.GetMailBody(baseValues, repository, notifyTemplate, string.Empty);

                // Enviamos correos   
                var message = new MailMessageWithAttachments(subject, htmlBody, attachmentList);
                if (mails.Any())
                {
                    var mailRecipient = new MailAddress(string.Empty, mails[0]);
                    List<Guid> content = new List<Guid>()
                    {
                        task.SourceId
                    };
                    bool isSuccess;
                    var sendResult = MessagingService.Send(mailSender, mailRecipient, message, emails, content, out isSuccess);

                    result.NotificationResults.Add(new TaskNotificationResult
                    {
                        IsSuccess = sendResult.IsSuccess,
                        Message = sendResult.Error,
                        Recipient = mailRecipient.Address
                    });
                }
                
                // Lo quitamos para que no de conflictos en la próxima iteración
                baseValues.Remove(bodyTemplate);
            }

            return result;
        }

        public TaskNotificationsResult SendTaskNotifications(string messageBody, IQueryable<Task> tasksToNotify, List<string> emails)
        {
            var result = new TaskNotificationsResult
            {
                NotificationResults = new List<TaskNotificationResult>()
            };

            var fromMailEntry = ConfigurationService.GetConfigurationEntry("MailService", "MailMailing");

            var fromEmail = fromMailEntry.Value;

            if (tasksToNotify.Count() == 0)
            {
                result.Message = "No hay tareas a noticar";

                return result;
            }

            if (!ValidationHelpers.IsEmail(fromEmail))
            {
                result.Message = "El email del emisor no es valido: " + fromEmail;

                return result;
            }

            var mailSender = new MailAddress(string.Empty, fromEmail);


            var urlEntry = ConfigurationService.GetConfigurationEntry("Network", "SiteUrlForJobs");

            var siteUrlDomain = urlEntry != null ? urlEntry.Value.TrimEnd('/') : string.Empty;

            var clientNameEntry = ConfigurationService.GetConfigurationEntry("Network", "Client");
            var contactMailEntry = ConfigurationService.GetConfigurationEntry("MailService", "MailContact");

            var baseValues = new List<TemplateFieldValue>
                                     {
                                         new TemplateFieldValue(TemplateFieldType.Text, "ClientName", clientNameEntry != null ? clientNameEntry.Value : string.Empty),
                                         new TemplateFieldValue(TemplateFieldType.Text, "ClientMail", contactMailEntry != null ? contactMailEntry.Value : string.Empty),
                                         new TemplateFieldValue(TemplateFieldType.Date, "SendDate", DateTime.Now.ToLocalTime().ToString(CultureInfo.InvariantCulture)),
                                         new TemplateFieldValue(TemplateFieldType.Text, "Url", siteUrlDomain)
                                     };

            var repository = RepositoryService.GetRepository(NetworkModule.TemplateRepository);

            var notifyTemplate = TemplateService.GetDefaultTemplateByEntity(TemplateEntity.Notify);
            
            foreach (var email in emails)
            {

                var htmlBody = string.Empty;
                var attachmentList = new List<Attachment>();
                var tasksCount = 0;

                foreach (var task in tasksToNotify)
                {

                    // Obtenemos correos a los que enviar la alarma de esta tarea
                    var mails = new List<string>();

                    if (task.Roles == null) continue;

                    Attachment ics = null;
                    var messageTask = messageBody;
                    var resultList = ApplyKeywork(task, messageTask, siteUrlDomain, ics, GlobalSettings.Current.SendIcsByMailFromTaskNotification);
                    messageTask = resultList["message"].ToString();
                    ics = (Attachment)resultList["ics"];

                    if (ics != null)
                    {
                        attachmentList.Add(ics);
                    }

                    var bodyTemplate = new TemplateFieldValue(TemplateFieldType.Text, "Body", messageTask);

                    baseValues.Add(bodyTemplate);

                    foreach (var user in task.Roles.SelectMany(role => role.Users.Where(user => user.AllowMailing && !mails.Contains(user.Email) && user.Email == email)))
                    {
                        mails.Add(user.Email);
                        htmlBody += MailNotificationFactory.GetMailBody(baseValues, repository, notifyTemplate, user.DefaultLanguage);
                        tasksCount++;
                    }
                    // Lo quitamos para que no de conflictos en la próxima iteración
                    baseValues.Remove(bodyTemplate);
                }

                // Enviamos correos 
              
                var subject = string.Format("Notificación de tareas pendientes: ({0})", tasksCount.ToString());

                var subjectMessage = HttpContext.GetGlobalResourceObject("Messages", "TaskMultipleNotificationSubject");

                if (subjectMessage != null)
                {
                    subject = subjectMessage.ToString().Replace("[taskCount]", tasksCount.ToString());
                }

                var message = new MailMessageWithAttachments(subject, htmlBody, attachmentList);

                var mailRecipient = new MailAddress(string.Empty, email);

                bool isSuccess;
                var sendResult = MessagingService.Send(mailSender, mailRecipient, message, out isSuccess);

                result.NotificationResults.Add(new TaskNotificationResult
                {
                    IsSuccess = sendResult.IsSuccess,
                    Message = sendResult.Error,
                    Recipient = mailRecipient.Address
                });
            }

            return result;
        }

        private IDictionary<string,object> ApplyKeywork(Task task,string message, string siteUrlDomain, Attachment ics, Boolean sendICS)
        {
            var result = new Dictionary<string, object>();

            //lista de keywords
            //ESTO SERIA LO IDEAL Resource(string.Format("Core, {0}Priority", task.Priority)))
            //pero no se tiene acceso al archivo de recurso desde el servicio
            var priority = "";
            switch (task.Priority)
            {
                case TaskPriority.Low:
                    priority = "Baja";
                    break;
                case TaskPriority.Normal:
                    priority = "Normal";
                    break;
                case TaskPriority.High:
                    priority = "Alta";
                    break;
            }
            
            var source = task.GetSource();
            Guid id = Guid.Empty;
            if (task.WorkflowId.HasValue) id = task.WorkflowId.Value;
            var workflow = WorkflowService.GetWorkflow(id);

            message = message.Replace("[taskName]", string.IsNullOrEmpty(task.SourceName) ? task.Name.SingleString : task.SourceName);
            message = message.Replace("[taskPriority]", priority);
            message = message.Replace("[taskCategory]", string.IsNullOrEmpty(task.Category != null ? task.Category.Name.SingleString : string.Empty) ? string.Empty : task.Category.Name.SingleString);
            message = message.Replace("[EntityName]", source == null || string.IsNullOrEmpty(source.Name) ? string.Empty : source.Name );
            message = message.Replace("[EntityCode]", source == null || string.IsNullOrEmpty(source.Code) ? string.Empty : source.Code);
            message = message.Replace("[FolderName]", source == null || string.IsNullOrEmpty(source.Parent != null ? source.Parent.Name : string.Empty) ? string.Empty : source.Parent.Name);
            message = message.Replace("[FolderCode]", source == null || string.IsNullOrEmpty(source.Parent != null ? ((StaticContent)source.Parent).Code : string.Empty) ? string.Empty : ((StaticContent)source.Parent).Code);
            message = message.Replace("[taskCreateDate]", string.IsNullOrEmpty(task.DateCreated.ToLocalTime().ToString()) ? string.Empty : task.DateCreated.ToLocalTime().ToString());
            message = message.Replace("[taskExpirationDate]", string.IsNullOrEmpty(task.ExpirationDate.HasValue ? task.ExpirationDate.Value.ToLocalTime().ToString() : string.Empty) ? string.Empty : task.ExpirationDate.Value.ToLocalTime().ToString());
            message = message.Replace("[taskWorkflowName]", workflow != null ? workflow.Name.SingleString : string.Empty);
            message = message.Replace("[Comments]", !string.IsNullOrEmpty(task.Description.SingleString) ? task.Description.SingleString : string.Empty);

            // Texto con link a la tarea
            var taskLink = string.Format(" <a href=\"{0}/Core/Tasks/Show/{1}\"><b>{2}</b></a>", siteUrlDomain.TrimEnd('/'), task.Id, task.Name.SingleString);
            message = message.Replace("[taskLink]", taskLink);
                        
            var sourceLink = string.Empty;

            if (!string.IsNullOrEmpty(task.SourceController) && !string.IsNullOrEmpty(task.SourceCode) && !string.IsNullOrEmpty(task.SourceName))
            {
                if (string.IsNullOrEmpty(task.VersionLabel))
                {
                    sourceLink = string.Format(
                        " <a href=\"{0}/Document/{1}/Show/{2}\"><b>{3}</b></a>",
                        siteUrlDomain.TrimEnd('/'),
                        task.SourceController,
                        task.SourceCode,
                        task.SourceName);
                }
                else
                {
                    sourceLink = string.Format(
                        " <a href=\"{0}/Document/{1}/Show/{2}?Version={3}\"><b>{4}</b></a>",
                        siteUrlDomain.TrimEnd('/'),
                        task.SourceController,
                        task.SourceCode,
                        task.VersionLabel,
                        task.SourceName);
                }


                var getFileLink = string.Format(
                        " <a href=\"{0}/Document/{1}/GetFile/{2}\"><img title=\"{3}\" src=\"{0}/Content/Images/downloadv.png\" alt=\"{3}\"></a>",
                        siteUrlDomain.TrimEnd('/'),
                        task.SourceController,
                        task.SourceCode,
                        task.SourceName);
                
                message = message.Replace("[getFileLink]", getFileLink);
                message = message.Replace("[sourceLink]", sourceLink);
            }

            if (sendICS)
            {
                ics = CreateICSFromTask(task, sourceLink, taskLink, string.Format("{0}/Core/Tasks/Show/{1}", siteUrlDomain.TrimEnd('/'), task.Id));
            }

            result.Add("message", message);
            result.Add("ics", ics);
            return result;
        }

        private Attachment CreateICSFromTask(Task task, string sourceDocument, string sourceTask, string linkTask)
        {
            if (task != null && task.AlarmDate != null && task.ExpirationDate != null)
            {
                const string schLocation = "Abox";
                string schSubject = task.Name.SingleString;
                string schDescription = sourceDocument.IsNullOrEmpty() ? "" : sourceDocument;
                DateTime schBeginDate = task.ExpirationDate.Value;
                DateTime schEndDate = task.ExpirationDate.Value;
                string priority = "3";

                switch (task.Priority)
                {
                    case TaskPriority.High:
                        priority = "1";
                        break;
                    case TaskPriority.Normal:
                        priority = "2";
                        break;
                    case TaskPriority.Low:
                        priority = "3";
                        break;
                }


                //PUTTING THE MEETING DETAILS INTO AN ARRAY OF STRING

                String[] contents =
                {
                    "BEGIN:VCALENDAR",
                    "PRODID:-//Flo Inc.//FloSoft//EN",
                    "BEGIN:VEVENT",
                    "DTSTART:" + schBeginDate.ToString("yyyyMMdd\\THHmmss\\Z"),
                    "DTEND:" + schEndDate.ToString("yyyyMMdd\\THHmmss\\Z"),
                    "LOCATION:" + schLocation,
                    "DESCRIPTION:" + task.Description.SingleString,
                    "URL:" + linkTask,
                    //"DESCRIPTION;ENCODING=QUOTED-PRINTABLE:" + schDescription,
                    string.Format("X-ALT-DESC;FMTTYPE=text/html:<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 3.2//EN\">\\n<HTML>\\n<HEAD>\\n<META NAME=\"Generator\" CONTENT=\"MS Exchange Server version rmj.rmm.rup.rpr\">\\n<TITLE></TITLE>\\n</HEAD>\\n<body bgcolor=\"#ffffff\" style=\"font-size: 12px; font-family: Arial, Helvetica, sans-serif;\"><table width=\"730\" border=\"0\" align=\"center\" cellpadding=\"0\" cellspacing=\"0\" bgcolor=\"#ffffff\"style=\"font: 12px Arial, Helvetica, sans-serif; color: #000000;\" summary=\"boletin\"><tr><td><table summary=\"cuerpo\" width=\"100%\" border=\"0\" align=\"center\" cellpadding=\"0\" cellspacing=\"0\"><tr><td><table width=\"95%\" border=\"0\" align=\"center\" cellpadding=\"5\" cellspacing=\"0\" summary=\"textoboletin\"><tr><td style=\"padding-top: 10px; font-size: 12px; text-align: justify; color: #747474\">Tiene una tarea asignada pendiente de resolver. Puede acceder directamente desde este enlace:<br /><br /> {0}{1}</td></tr></table><br /></td></tr></table></td></tr></table></body>\\n</HTML>",sourceTask/*string.Format("<a href=\"{0}\"><b>{1}</b></a>")*/,"<br /><br /><br /><br />Esta tarea está asociada a " + sourceDocument/*string.Format("<a href=\"{0}\"><b>{1}</b></a>")*/),
                    "SUMMARY:" + schSubject,
                    "PRIORITY:" + priority,
                    "BEGIN:VALARM",
                        //"TRIGGER:-P3DT0H0M0S",
                        "TRIGGER:-PT72H",
                        //"REPEAT:1",
                        //"DURATION:PT15M",
                        "ACTION:DISPLAY",
                        "DESCRIPTION:Reminder",
                    "END:VALARM",
                    "END:VEVENT",
                    "END:VCALENDAR"
                };

                var folderpath = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"),"Temp");
                if (!System.IO.Directory.Exists(folderpath))
                {
                    System.IO.Directory.CreateDirectory(folderpath);
                }

                /*THE METHOD 'WriteAllLines' CREATES A FILE IN THE SPECIFIED PATH WITH 
           THE SPECIFIED NAME,WRITES THE ARRAY OF CONTENTS INTO THE FILE AND CLOSES THE
            FILE.SUPPOSE THE FILE ALREADY EXISTS IN THE SPECIFIED LOCATION,THE CONTENTS 
           IN THE FILE ARE OVERWRITTEN*/
                var fullpath = Path.Combine(folderpath, "Task.ics");
                if (!System.IO.File.Exists(fullpath))
                {
                    System.IO.File.WriteAllLines(fullpath, contents);
                }
                

                return new Attachment {Path = fullpath, Name = task.Name.SingleString, Extension = "ics"};
            }
            return null;
        }

        public TaskAlertState StateExpirationDate(Task task)
        {
            var result = TaskAlertState.AlertLvl0;

            if (task.ExpirationDate.HasValue && !task.IsArchived)
            {
                if (!task.IsCompleted && task.ExpirationDate.Value.ToLocalTime() < DateTime.Now.ToLocalTime())
                {
                    result = TaskAlertState.AlertLvl3;
                }

                if (result == TaskAlertState.AlertLvl0)
                {
                    DateTime yesterdayExpiration = task.ExpirationDate.Value.ToLocalTime().AddDays(-1);
                    while (yesterdayExpiration.DayOfWeek == DayOfWeek.Sunday || yesterdayExpiration.DayOfWeek == DayOfWeek.Saturday)
                    {
                        yesterdayExpiration = yesterdayExpiration.AddDays(-1);
                    }

                    var dateToCompare = DateTime.Now.ToLocalTime();
                    while (dateToCompare.DayOfWeek == DayOfWeek.Sunday || dateToCompare.DayOfWeek == DayOfWeek.Saturday)
                    {
                        dateToCompare = dateToCompare.AddDays(-1);
                    }

                    if (yesterdayExpiration.Date.Equals(dateToCompare.Date) || task.ExpirationDate.Value
                            .ToLocalTime().Date.Equals(dateToCompare.Date))
                    {
                        result = TaskAlertState.AlertLvl2;
                    }

                    if (TaskAlertState.AlertLvl0 == result && task.AlarmDate.HasValue)
                    {
                        if (task.AlarmDate.Value.ToLocalTime() < DateTime.Now.ToLocalTime() && yesterdayExpiration.ToLocalTime() > dateToCompare)
                        {
                            result = TaskAlertState.AlertLvl1;
                        }
                    }
                }

            }
            return result;
        }

        #region "Eventos"

        public static event EventHandler<SaveEventArgs> BeforeSavingCategory;

        public void OnBeforeSavingCategory(TaskCategory taskCategory, SaveEventArgs e)
        {
            if (BeforeSavingCategory != null)
            {
                BeforeSavingCategory(taskCategory, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingCategory;

        public void OnAfterSavingCategory(TaskCategory taskCategory, SaveEventArgs e)
        {
            if (AfterSavingCategory != null)
            {
                AfterSavingCategory(taskCategory, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingCategoryValidation;

        public void OnDeletingCategoryValidation(TaskCategory taskCategory, DeleteEventArgs e)
        {
            if (DeletingCategoryValidation != null)
            {
                DeletingCategoryValidation(taskCategory, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingCategory;

        public void OnBeforeDeletingCategory(TaskCategory taskCategory, DeleteEventArgs e)
        {
            if (BeforeDeletingCategory != null)
            {
                BeforeDeletingCategory(taskCategory, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeSavingTask;

        public void OnBeforeSavingTask(Task task, SaveEventArgs e)
        {
            if (BeforeSavingTask != null)
            {
                BeforeSavingTask(task, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingTask;

        public void OnAfterSavingTask(Task task, SaveEventArgs e)
        {
            if (AfterSavingTask != null)
            {
                AfterSavingTask(task, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingTaskValidation;

        public void OnDeletingTaskValidation(Task task, DeleteEventArgs e)
        {
            if (DeletingTaskValidation != null)
            {
                DeletingTaskValidation(task, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingTask;

        public void OnBeforeDeletingTask(Task task, DeleteEventArgs e)
        {
            if (BeforeDeletingTask != null)
            {
                BeforeDeletingTask(task, e);
            }
        }

        #endregion
    }

    public class TasksRoles
    {
        public virtual Guid TaskId { get; set; }
        public virtual Guid RoleId { get; set; }
    }

    public class TasksRolesMap : ClassMap<TasksRoles>
    {
        public TasksRolesMap()
        {
            Table("TasksRoles");

            Id(x => x.TaskId);
            Id(x => x.RoleId);
        }
    }

}
