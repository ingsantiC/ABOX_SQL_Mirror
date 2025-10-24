namespace Adapting.Network.Controllers
{
    using System;
   
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using System.Linq.Expressions;

    using Adapting.Core.Interfaces;
    using Adapting.Core.Web.Events;
    using Adapting.Core.Contents;
    using Adapting.Core.Workflow;
    using Adapting.Core.Application;

    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Membership;
    using Core.Tasks;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Models.Tasks;
    using Core.Web.Settings;

    using System.Globalization;
    using Adapting.Common.Culture;

    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Transform;
    using NHibernate.Criterion;
    using NHibernate;
    using Adapting.Common.Exceptions;
    using System.Threading;
    using Adapting.Core.Metadata;
    using System.Security.Principal;
    using Adapting.Network.Services;
    using MvcContrib.Pagination;
    using Adapting.Common.NH;
    using Adapting.Common.Data;

    [Area("Network")]
    [ManagesEntity("Task")]
    public class TasksController : CommonController<Task, Guid, TasksListViewModel, TaskFormViewModel>
    {
        public ITaskService TaskService { get; set; }
        public IUserService UserService { get; set; }
		public IKeywordNetworkService KeywordService { get; set; }														  
        public IContentService ContentService { get; set; }
        public IConfigurationService ConfigurationService { get; set; }

        public IAuthorizationService AuthorizationService { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        public IRepository<EventLog> EventLogRepository { get; set; }

        public TasksController(IUserService userService, ITaskService taskService, IContentService contentService)
        {
            this.UserService = userService;
            this.TaskService = taskService;
            this.ContentService = contentService;
        }

        /// <summary>
        /// Muestra las tareas para el usuario actual
        /// </summary>        
        /// <returns></returns>
        [RequiresPermission("")]
        public virtual ActionResult MyTasks(ListInfo listInfo)
        {
            var model = new TasksListViewModel
            {
                ListInfo = listInfo,
                Title = this.Resource("Core, MyTasks")
            };

            model.ListInfo.SetDefaults("DateCreated", true);

            var user = UserService.GetUser(HttpContext.User.Identity.Name);
            model.Items = TaskService.GetTasks(user).Where(x => !x.IsCompleted);

            this.OrderAndPaginationItems(model);

            model.Items = model.Items.Take(6);

            return View("Tasks", model);
        }

        public override void ApplyFilter(TasksListViewModel model)
        {
            model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
        }

        private IQueryOver<Task, Task> ApplyFilterToQueryOver(IViewFilter<Task> filter, IQueryOver<Task, Task> items)
        {

            var taskFilter = filter as INhViewFilter<Task>;

            if (taskFilter != null)
            {
                try
                {
                    return taskFilter.Apply(items);
                } catch (Exception ex)
                {
                    TempData[MessageType.Error] = this.Resource(ex.Message);
                }
            }

            return items;
        }

        protected override void OnList(TasksListViewModel model)
        {
            var valueKey = HttpContext.Request.RawUrl;
            if (!string.IsNullOrEmpty(valueKey) && (valueKey.ToLower().Contains("when") || valueKey.ToLower().Contains("host_name") || valueKey.ToLower().Contains("random") || valueKey.ToLower().Contains("select+")))
            {
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            model.ListInfo.SetDefaults("DateCreated", true);

            model.HasSupervisePermission = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Task_Supervise", "Task_SuperviseMyRoles" });

            model.CanEdit = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Task_Edit" });

            model.CanNew = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Task_New" });
            model.ListMetadataForTask = GlobalSettings.Current.ListMetadataForTask;

            if (HttpContext.User == null)
            {
                model.Items = new List<Task>();

                return;
            }

            var user = UserService.GetUser(HttpContext.User.Identity.Name);

            UpdateModel(model);

            // Si tiene permiso para editar tareas, las mostramos todas)
            if (model.ShowAll)
            {
                model.QueryItems = TaskService.FindAllTasksQO(true);
                return;
            }

            if (model.Supervise)
            {
                var hasSuperviseAllPermission = false;

                if (model.HasSupervisePermission)
                {
                    hasSuperviseAllPermission = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Task_Supervise" });
                }


                if (model.SkipCurrentUser)
                {
                    model.QueryItems = model.HasSupervisePermission ? hasSuperviseAllPermission ? TaskService.FindAllTasksWithoutOursQO(user, true, model.SkipCurrentUser) : TaskService.GetTasksToSuperviseQO(user, true, model.SkipCurrentUser) : TaskService.GetCreatedTasksQO(user, true);
                }
                else
                {
                    model.QueryItems = model.HasSupervisePermission ? hasSuperviseAllPermission ? TaskService.FindAllTasksWithoutOursQO(user, true) : TaskService.GetTasksToSuperviseQO(user, true) : TaskService.GetCreatedTasksQO(user, true);
                }
               
                //Esto sirve para que al listar las tareas supervisadas se diferencie con un icono las tareas propias de las de los otros usuarios, ya no tiene sentido porque al supervisar se quitan las tareas propias.
                model.OwnTasks = new List<Task>();


                model.IsSupervisor = true;
                model.DropDownActions = GetDropDownActions();

                return;
            }

            model.OwnTasks = new List<Task>();

            // Filtramos por las tareas del usuario autenticado

            model.QueryItems = TaskService.GetTasksQOO(user,true);
        }

        private List<Task> areEqualTasks1(IList<Task> tasks1, IList<Task> tasks2)
        {
            var result = new List<Task>();
            foreach (Task t in tasks1)
            {
                if (!tasks2.Contains(t))
                {
                    result.Add(t);
                }
            }

            foreach (Task t in tasks2)
            {
                if (!tasks1.Contains(t))
                {
                    result.Add(t);
                }
            }
            return result;
        }

        public override void OrderAndPaginationItems(TasksListViewModel model)
        {
            if (model.QueryItems != null)
            {
                var total = model.QueryItems.TotalCount();

                model.QueryItems = model.QueryItems.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);

                model.PagedItems = model.QueryItems.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize, total);

                
            }
        }

        protected override bool CheckCustomPermissions(Task item, ContentPermissionType permission)
        {
            // Si es supervisor
            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Task_Supervise", "Task_SuperviseMyRoles" }))
            {
                return true;
            }
            var user = HttpContext.User;

            if (user != null && !string.IsNullOrEmpty(user.Identity.Name) && user.Identity.Name == item.UserCreator) return true;

            return item.HasPermission(user);
        }

        /// <summary>
        /// Método para tener disponible el permiso de supervisor
        /// </summary>
        /// <returns></returns>
        [RequiresPermission("Supervise")]
        public virtual ActionResult Supervise()
        {
            return null;
        }

        /// <summary>
        /// Método para tener disponible el permiso de supervisar solo las tareas de las organizaciones y roles del usuario
        /// </summary>
        /// <returns></returns>
        [RequiresPermission("SuperviseMyRoles")]
        public virtual ActionResult SuperviseMyRoles()
        {
            return null;
        }

        protected override IViewFilter<Task> BindFilter()
        {
            var filter = new TaskFilter
            {
                States = new Dictionary<string, string>
                                              {
                                                  {"AllStates", this.Resource("Workflow, AllStates")},
                                                  {"Pending", this.Resource("Workflow, Pending")},
                                                  {"Completed", this.Resource("Workflow, Resolved")},
                                                  {"Archived", this.Resource("Workflow, Archived")},
                                                  {"PendingNotArchived",  this.Resource("Workflow, PendingNotArchived")},
                                                  {"PendingArchived",  this.Resource("Workflow, PendingArchived")},
                                                  {"CompletedNotArchived", this.Resource("Workflow, ResolvedNotArchived")},
                                                  {"CompletedArchived", this.Resource("Workflow, ResolvedArchived")}
                                              }
            };


            this.UpdateModel(filter);

            if (!HttpContext.User.IsInRole(Role.SuperUser) &&
                !HttpContext.User.IsInRole(Role.Partner) &&
                AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Task_SuperviseMyRoles" }))
            {
                var user = UserService.GetUser(HttpContext.User.Identity.Name);
                filter.Roles = user.Roles.Where(x => !x.Hidden).ToList();
            }
            else
            {
                filter.Roles = UserService.FindAllRoles(false).ToList();
            }



            filter.Users = UserService.FindAllUsers();

            filter.Categories = TaskService.FindAllCategories().ToList();

            if (filter.Categories.Count > 0)
                filter.Categories = filter.Categories.OrderBy(x => x.Name).ToList();

            return filter;
        }

        protected override ActionResult GetResetFilterResult(TasksListViewModel model)
        {
            var routeValues = model.GetListRouteValues();

            routeValues.Add("pageSize", model.Filter.PageSize);

            routeValues.Add("showAll", ((TaskFilter)model.Filter).ShowAll);

            routeValues.Add("supervise", ((TaskFilter)model.Filter).Supervise);

            return RedirectToAction("List", routeValues);
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            var actions = new List<ListAction>();

            //---------
            actions.Add(new ListAction("SetStateToCompleted", this.Resource("Core, SetToCompleted"), this.Resource("Core, AlertMarkTasksAsCompleted"), new { Controller = "Tasks" }));
			actions.Add(new ListAction("AssignKeyword", this.Resource("Core, AssignKeyword"), this.Resource("Core, AlertMarkTasksAsCompleted"), new { Controller = "Tasks" }));
            actions.Add(new ListAction("SetStateToCompletedArchived", this.Resource("Core, SetToCompletedArchived"), this.Resource("Core, AlertMarkTasksAsCompletedArchived"), new { Controller = "Tasks" }));
            if (AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Task_Edit" })) { actions.Add(new ListAction("SetStateToPending", this.Resource("Core, SetToPending"), this.Resource("Core, AlertMarkTasksAsPending"), new { Controller = "Tasks" })); }
            if (GlobalSettings.Current.ShowGoForwardOrBacKToState)
            {
                actions.Add(new ListAction("GoForwardOrBacKToState", this.Resource("Core, GoForwardState"), this.Resource("Core, AlertGoForwardState"), new { Controller = "Tasks", suffixOfTransition = Workflow.GoForwardState }));
                actions.Add(new ListAction("GoForwardOrBacKToState", this.Resource("Core, BackToState"), this.Resource("Core, AlertBackToState"), new { Controller = "Tasks", suffixOfTransition = Workflow.BackToState }));
            }

            if (AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Task_SuperviseMyRoles" }))
                actions.Add(new ListAction("ChooseForReassigning", this.Resource("Core, Reassign"), this.Resource("Core, AlertMarkTasksAsPending"), new { Controller = "Tasks" }));

            
            if (AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Task_SuperviseMyRoles" }) || AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Task_Supervise" }))
            {
                actions.Add(new ListAction("ChooseForReassigningSupervisor", this.Resource("Core, ReassignSupervisor"), this.Resource("Core, AlertMarkTasksAsPendingSupervisor"), new { Controller = "Tasks" }));
            }
            if (!string.IsNullOrEmpty(GlobalSettings.Current.TaskMassAction))
            {
                foreach(var (value, index) in GlobalSettings.Current.TaskMassAction.Split('|').Select((value, index) => (value, index)))
                {
                    if (AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Task_Edit" }) && !string.IsNullOrEmpty(value))
                    {

                        actions.Add(new ListAction("ChooseForReassigningAdvanced", this.Resource(string.Format("Core, TaskMass{0}", index)), this.Resource("Core, AlertMarkTasksAsPending"), new { Controller = "Tasks", IndexTaskMass = index.ToString() }));
                    }
                }
            }


            

            // Registro a evento para acciones personalizadas
            ContentService.BeforeShowListDropDownActionsEvent(typeof(Task), new ListActionsEventArgs() { Actions = actions, Controller = this });



            return actions;
        }


        protected override IList<RelatedAction> GetListRightTabs(TasksListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(TasksListViewModel model)
        {
            return new List<RelatedAction>();
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var tasks = new List<Task>();

            tasks.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.TaskService.GetTask(x), this);

            foreach (var task in tasks)
            {
                TaskService.DeleteTask(task);
            }

            TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToRoute("Tasks/List");
        }

        protected override PageInfo GetPageInfo(TaskFormViewModel model)
        {
            return new PageInfo
            {
                Title =
                               model.Item.Id == Guid.Empty
                                   ? string.Format("{0} : {1}", this.Resource("Core, Task"), this.Resource("Core, NewF"))
                                   : string.Format("{0},{1}", this.Resource("Core, Task"), model.Item.Name.SingleString)
            };
        }

        protected override Task LoadItem(TaskFormViewModel model)
        {
            return TaskService.GetTask(model.Id);
        }

        protected override void LoadFormModelData(TaskFormViewModel model)
        {
            model.Priorities = LoadSelectListPriorities(model.Item.Priority);

            model.Categories = TaskService.FindAllCategories().ToList();

            if (model.Categories.Count > 0)
                model.Categories = model.Categories.OrderBy(x => x.Name).ToList();


            if (model.Item.WorkflowId != null && model.Item.WorkflowId.Value != Guid.Empty)
            {
                model.WorkflowSource = WorkflowService.GetWorkflow(model.Item.WorkflowId.Value);
            }

            if (model.Item.Roles != null)
            {
                var hiddenRoles = model.Item.Roles.Where(x => x.Hidden);

                foreach (var hiddenRole in hiddenRoles)
                {
                    // Cargamos los usuarios representados por roles ocultos
                    if (hiddenRole.Code.StartsWith("u"))
                    {
                        Guid id;
                        Guid.TryParse(hiddenRole.Code.TrimStart('u'), out id);

                        var user = UserService.GetUser(id);

                        if (user != null && !model.Users.Contains(user))
                        {
                            model.Users.Add(user);
                        }
                    }

                    // Cargamos los usuarios representados por roles ocultos
                    if (hiddenRole.Code.StartsWith("o"))
                    {
                        Guid id;
                        Guid.TryParse(hiddenRole.Code.TrimStart('o'), out id);

                        var organization = UserService.GetOrganization(id);

                        if (organization != null && !model.Organizations.Contains(organization))
                        {
                            model.Organizations.Add(organization);
                        }
                    }
                }
            }
            if (!string.IsNullOrEmpty(model.Item.Supervisor))
            {
                if (model.Item.Supervisor.Split(',').Any())
                {
                    foreach (var user in model.Item.Supervisor.Split('~'))
                    {
                        var User = UserService.GetUsers().Where(x => x.UserName == user).ToList();
                        foreach (var UseDef in User)
                        {
                            model.UsersSupervisor.Add(UseDef);
                        }

                    }
                }
            }
            var assignTo = ValueProvider.GetValue("assign");

            if (assignTo != null)
            {
                switch (assignTo.AttemptedValue.ToLower())
                {
                    case "roles":
                        model.HideOrganizations = true;
                        model.HideUsers = true;
                        break;
                    case "users":
                        model.HideOrganizations = true;
                        model.HideRoles = true;
                        break;
                    case "organizations":
                        model.HideRoles = true;
                        model.HideUsers = true;
                        break;
                }
            }

            var progressValues = new[] { "0 %", "10 %", "20 %", "30 %", "40 %", "50 %", "60 %", "70 %", "80 %", "90 %", "100 %" };

            model.ProgressValues = new SelectList(progressValues, model.Item.Progress);

            model.IsSupervisor = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Task_Supervise", "Task_SuperviseMyRoles" });

            var current = HttpContext.User.Identity.Name;

            model.IsSupervisorOrIsCurrentTaskCreator = model.IsSupervisor || !string.IsNullOrEmpty(current) && current == model.Item.UserCreator;
        }

        protected override void OnNew(TaskFormViewModel model)
        {
            model.IsSupervisor = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Task_Supervise", "Task_SuperviseMyRoles" });

            UpdateModel(model);

            if (model.Categories == null)
            {
                model.Categories = TaskService.FindAllCategories().ToList();

                if (model.Categories.Count > 0)
                    model.Categories = model.Categories.OrderBy(x => x.Name).ToList();
            }

            model.Priorities = LoadSelectListPriorities(model.Item.Priority);

            if (model.Item.ExpirationDate == null)
            {
                var daysToExpire = GlobalSettings.Current.DaysToExpireTask == 0 ? 30 : GlobalSettings.Current.DaysToExpireTask;

                model.Item.ExpirationDate = DateTime.Now.AddDays(daysToExpire);
            }

            // Por defecto número de días que se mostrará la alarma antes de que caduque
            var alarmDays = GlobalSettings.Current.DaysToShowAlarmTask == 0 ? 3 : GlobalSettings.Current.DaysToShowAlarmTask;

            model.Item.AlarmDate = model.Item.ExpirationDate.Value.AddDays(alarmDays * -1);

            model.SelectListStates = this.LoadSelectListWorkflowStates(false, model.Item.SourceCode, string.Empty);
        }

        protected override void OnEdit(TaskFormViewModel model)
        {
            model.SelectListStates = this.LoadSelectListWorkflowStates(model.Item.IsArchived, model.Item.SourceCode, model.Item.SelfArchivedState);
        }

        private SelectList LoadSelectListWorkflowStates(bool isArchived, string sourceCode, string selectedState)
        {
            // Cargamos en el modelo los estados del workflow elemento origen
            if (!isArchived && !string.IsNullOrEmpty(sourceCode))
            {
                var itemWorkfable = ContentService.GetContentByCode(sourceCode) as IWorkflableContent;

                if (itemWorkfable != null && itemWorkfable.EntityType != null)
                {
                    var statesInfo = WorkflowService.GetAllStates(itemWorkfable.EntityType.AssociatedWorkflow).Where(x => x.StateName != Workflow.BeforeCreateState);

                    var traslatedStates = statesInfo.Where(x => x.StateName != Workflow.BeforeCreateState).ToDictionary(state => state.StateName, state => this.Resource(state.GetStateName()));

                    return new SelectList(traslatedStates, "key", "value", selectedState);
                }
            }

            return null;
        }

        private SelectList LoadSelectListPriorities(TaskPriority selectedPriority)
        {
            var priorities = new Dictionary<string, string>
                                 {
                                     {
                                         TaskPriority.Low.ToString(),
                                         this.Resource("Core, " + TaskPriority.Low + "Priority")
                                         },
                                     {
                                         TaskPriority.Normal.ToString(),
                                         this.Resource("Core, " + TaskPriority.Normal + "Priority")
                                         },
                                     {
                                         TaskPriority.High.ToString(),
                                         this.Resource("Core, " + TaskPriority.High + "Priority")
                                         }
                                 };

            return new SelectList(priorities, "key", "value", selectedPriority);
        }

        protected override void OnSave(TaskFormViewModel model, Task item)
        {
            StaticContent content = null;
            if (string.IsNullOrEmpty(item.SourceName) && item.SourceId != Guid.Empty)
            {
                // Obtenemos el nombre del contenido
                content = ContentService.GetContent(item.SourceId);

                if (content != null)
                {
                    item.SourceName = content.Name;

                    // Si el contenido tiene workflow, obtenemos el estado
                    var contentWorkfable = content as IHasWorkflow;

                    if (contentWorkfable != null)
                    {
                        item.SourceState = contentWorkfable.WorkflowState;
                    }
                }
            }

            var current = HttpContext.User.Identity.Name;

            var isSupervisor = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Task_Supervise", "Task_SuperviseMyRoles" });

            var isSupervisorOrIsCurrentTaskCreator = isSupervisor || !string.IsNullOrEmpty(current) && current == model.Item.UserCreator;

            if (!isSupervisorOrIsCurrentTaskCreator && item.Description != null && item.Description.SingleString != model.LoadedDescription)
            {
                model.LoadedDescription = item.Description.SingleString;
            }


            bool isDeleteDescription = false;
            if (item.Description != null)
            {
                if (string.IsNullOrEmpty(model.LoadedDescription) && string.IsNullOrEmpty(model.DescriptionToAdd) && !string.IsNullOrEmpty(item.Description.SingleString))
                {
                    isDeleteDescription = true;
                }
            }
            string allDescription;
            if (string.IsNullOrEmpty(model.DescriptionToAdd))
            {
                allDescription = model.LoadedDescription;
            }
            else
            {
                allDescription = (!string.IsNullOrEmpty(model.LoadedDescription)
                                      ? string.Format("{0}&lt;br&gt;{1} ~ {2}: {3}", model.LoadedDescription,
                                                      DateTime.Now.ToLocalTime(), current, model.DescriptionToAdd)
                                      : string.Format("{0} ~ {1}: {2}", DateTime.Now.ToLocalTime(), current,
                                                      model.DescriptionToAdd));
            }

            item.Description = new CultureString(CultureInfo.CurrentCulture.Name, allDescription);

            if (item.AudiTask != null && item.AudiTask != model.LoadAudiTask)
            {
                model.LoadAudiTask = item.AudiTask;
            }


            string allAuditask;
            if (string.IsNullOrEmpty(model.AudiTaskToAdd))
            {
                allAuditask = model.LoadAudiTask;
            }
            else
            {
                allAuditask = (!string.IsNullOrEmpty(model.LoadAudiTask)
                                      ? string.Format("{0}&lt;br&gt;{1} ~ {2}: {3}", model.LoadAudiTask,
                                                      DateTime.Now.ToLocalTime(), current, model.AudiTaskToAdd)
                                      : string.Format("{0} ~ {1}: {2}", DateTime.Now.ToLocalTime(), current,
                                                      model.AudiTaskToAdd));
            }

            if (isDeleteDescription)
            {
                allAuditask += (string.Format("&lt;br&gt;{0} El usuario: ~ {1}: {2}", DateTime.Now.ToLocalTime(), current, " elimino Observaciones de la tarea"));
            }

            item.AudiTask = allAuditask;

            // anotamos el usuario que da de alta la tarea
            if (model.IsNew() && HttpContext.User != null)
            {
                item.UserCreator = HttpContext.User.Identity.Name;
            }

            var UserSupervisor = string.Empty;
            if (model.UsersSupervisor.Any())
            {
                var UserLast = model.UsersSupervisor.Last();
                foreach (var User in model.UsersSupervisor)
                {
                    if (User == UserLast)
                    {
                        UserSupervisor += User.UserName;
                    }
                    else
                    {
                        UserSupervisor += User.UserName + "~";
                    }
                }
            }
            item.Supervisor = UserSupervisor;


            var users = new List<Role>(item.Roles.Where(x => x.RoleType.Name == "User"));
            if (HttpContext.Request["MultipleTasks"] == "true" && users.Count > 1)
            {
                users.Each(x => item.Roles.Remove(x));
                var j = 0;
                Task firstTask = new Task();
                foreach (var user in users)
                {
                    j++;
                    Task task = new Task();
                    List<Role> roles = new List<Role>(item.Roles);
                    task = new Task
                    {
                        DateCreated = DateTime.Now,
                        DateModified = DateTime.Now,
                        AlarmDate = item.AlarmDate,
                        ExpirationDate = item.ExpirationDate,
                        Name = new CultureString(Thread.CurrentThread.CurrentCulture.Name, string.Format("{0} [{1}/{2}]", item.Name.ToString(), j, users.Count())),
                        Category = item.Category,
                        Priority = item.Priority,
                        SourceCode = item.SourceCode,
                        SourceName = item.SourceName,
                        SourceState = item.SourceState,
                        SourceArea = item.SourceArea,
                        Roles = roles,
                        SourceId = item.SourceId,
                        SourceController =
                            item.SourceController,
                        WorkflowId = item.WorkflowId,
                        TransitionName = item.TransitionName,
                        UserCreator = item.UserCreator,
                        Link = item.Link,
                        Description = item.Description,
                        SelfArchivedState = item.SelfArchivedState,
                        Supervisor = UserSupervisor,
                        Keywords = item.Keywords
                    };

                    task.Roles.Add(user);
                    if (content != null)
                    {
                        var metadatosContact = GlobalSettings.Current.ListMetadataForTask;
                        if (!string.IsNullOrEmpty(metadatosContact))
                        {
                            var SplitMetadato = metadatosContact.Split(',');
                            var metadato1 = CustomFieldService.GetField(SplitMetadato[0]);
                            if (metadato1.Type == "ContactDataBaseLink")
                            {
                                item.ContactLink1 = content.GetFieldValue(SplitMetadato[0])?.Value;
                                item.ContactLinkTypes1 = metadato1.MinValue;
                            }
                            if (SplitMetadato.Length > 1)
                            {
                                var metadato2 = CustomFieldService.GetField(SplitMetadato[1]);
                                if (metadato2.Type == "ContactDataBaseLink")
                                {
                                    item.ContactLink2 = content.GetFieldValue(SplitMetadato[1])?.Value;
                                    item.ContactLinkTypes2 = metadato2.MinValue;
                                }
                            }
                        }
                        item.SourceDateCreate = content.DateCreated;
                    }
                    TaskService.SaveTask(task);
                    if (model.AssignPermission)
                    {
                        AddFieldsValues(task);
                    }


                    if (AuthorizationService.CheckAccess(this.User, new[] { "Task_Notify" }) && HttpContext.Request["NotifyRecipients"] == "true")
                    {
                        var message = this.Resource("Messages, SendAlarmTaskMessage");
                        NotifyTaskToThoseAssigned(message, task);
                    }

                    if (content != null)
                    {
                        if (AuthorizationService.CheckAccess(this.User, new[] { "Permission_Edit" }) || AuthorizationService.CheckAccess(this.User, new[] { "Permission_New" }))
                        {
                            assignPermissions(task, content);
                        }
                        else
                        {
                            TempData[MessageType.Warning] = this.Resource("Core, NotUpdatedUserPermissionsOnContentToViewTask");
                        }
                    }

                    if (j == 1) { firstTask = task; }
                }

                //Auditoria al origen de la tarea

                if (item.SourceId != Guid.Empty && item.Category?.Code == "default")
                {
                    if (content != null)
                    {
                        List<string> listRoles = new List<string>();
                        var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

                        var docTitle = content.ToString();
                        if (docTitle.Length > 255)
                        {
                            docTitle = docTitle.Substring(0, 255);
                        }

                        foreach (var role in users)
                        {
                            switch (role.RoleType.Name.ToLower())
                            {
                                case "role":
                                    listRoles.Add($"r_{role.Id}");
                                    break;
                                case "user":
                                    listRoles.Add($"u_{role.Id}");
                                    break;
                                case "organization":
                                    listRoles.Add($"o_{role.Id}");
                                    break;
                            }
                        }

                        string entityName = $"{docTitle} | {item.Name.SingleString}";

                        if (entityName.Length > 255)
                        {
                            entityName = entityName.Substring(0, 255);
                        }

                        // Guardamos manualmente el log de auditoría
                        var eventLog = new EventLog
                        {
                            Action = EventAction.Create,
                            Date = DateTime.Now.ToUniversalTime(),
                            Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext != null ? HttpContext.Request.UserHostAddress : "127.0.0.1",
                            Target = AuditListener.GetTargetByType(content.GetType()),
                            TargetName = entityName,
                            TargetId = content.Id,
                            Module = "Document",
                            UserName = userName,
                            Description = $"Creación de la tarea",
                            Parameters = new XmlData(string.Format("<data><item><name>{0}</name><type>Adapting.Document.Domain.Document</type><value>{1}</value><oldValue>{2}</oldValue></item></data>", this.Resource("Core, NewF") + " " + this.Resource("Core, Task"), string.Join(",", listRoles), string.Empty))
                        };

                        EventLogRepository.SaveOrUpdate(eventLog);
                    }
                }

                if (model.ActionToRedirect.IsNullOrEmpty())
                {
                    model.ActionToRedirect = Url.Action(validateException(firstTask) ? "EditException" : "Edit", "Tasks", new { id = firstTask.Id, showAll = true });
                }

                TempData[MessageType.Success] += this.Resource("Core, MultipleTasksSuccessful", users.Count());
            }
            else
            {
                if (content != null)
                {
                    var metadatosContact = GlobalSettings.Current.ListMetadataForTask;
                    if (!string.IsNullOrEmpty(metadatosContact))
                    {
                        var SplitMetadato = metadatosContact.Split(',');
                        var metadato1 = CustomFieldService.GetField(SplitMetadato[0]);
                        if (metadato1.Type == "ContactDataBaseLink")
                        {
                            var field = content.GetFieldValue(SplitMetadato[0]);
                            if (field != null)
                            {
                                item.ContactLink1 = content.GetFieldValue(SplitMetadato[0])?.Value;
                                item.ContactLinkTypes1 = metadato1.MinValue;
                            }

                        }
                        if (SplitMetadato.Length > 1)
                        {
                            var metadato2 = CustomFieldService.GetField(SplitMetadato[1]);
                            if (metadato2.Type == "ContactDataBaseLink")
                            {
                                var field2 = content.GetFieldValue(SplitMetadato[1]);
                                if (field2 != null)
                                {
                                    item.ContactLink2 = content.GetFieldValue(SplitMetadato[1])?.Value;
                                    item.ContactLinkTypes2 = metadato2.MinValue;
                                }
                            }
                        }
                    }
                    item.SourceDateCreate = content.DateCreated;

                }

                TaskService.SaveTask(item);

                //Auditoria al origen de la tarea

                if (item.SourceId != Guid.Empty && item.Category?.Code == "default")
                {
                    if (content != null)
                    {
                        List<string> listRoles = new List<string>();
                        var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

                        var docTitle = content.ToString();
                        if (docTitle.Length > 255)
                        {
                            docTitle = docTitle.Substring(0, 255);
                        }

                        foreach (var role in item.Roles)
                        {
                            switch (role.RoleType.Name.ToLower())
                            {
                                case "role":
                                    listRoles.Add($"r_{role.Id}");
                                    break;
                                case "user":
                                    listRoles.Add($"u_{role.Id}");
                                    break;
                                case "organization":
                                    listRoles.Add($"o_{role.Id}");
                                    break;
                            }
                        }
                        string entityName = $"{docTitle} | {item.Name.SingleString}";

                        if (entityName.Length > 255)
                        {
                            entityName = entityName.Substring(0, 255);
                        }
                   
                        // Guardamos manualmente el log de auditoría
                        var eventLog = new EventLog
                        {
                            Action = EventAction.Create,
                            Date = DateTime.Now.ToUniversalTime(),
                            Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext != null ? HttpContext.Request.UserHostAddress : "127.0.0.1",
                            Target = AuditListener.GetTargetByType(content.GetType()),
                            TargetName = entityName,
                            TargetId = content.Id,
                            Module = "Document",
                            UserName = userName,
                            Description = $"Creación de la tarea",
                            Parameters = new XmlData(string.Format("<data><item><name>{0}</name><type>Adapting.Document.Domain.Document</type><value>{1}</value><oldValue>{2}</oldValue></item></data>", this.Resource("Core, NewF") + " " + this.Resource("Core, Task"),  string.Join(",", listRoles), string.Empty))
                        };


                        EventLogRepository.SaveOrUpdate(eventLog);
                    }
                }


                if (model.AssignPermission)
                {
                    AddFieldsValues(item);
                }

                if (AuthorizationService.CheckAccess(this.User, new[] { "Task_Notify" }) && HttpContext.Request["NotifyRecipients"] == "true")
                {
                    var message = this.Resource("Messages, SendAlarmTaskMessage");
                    NotifyTaskToThoseAssigned(message, item);
                }

                if (content != null)
                {
                    if (AuthorizationService.CheckAccess(this.User, new[] { "Permission_Edit" }) || AuthorizationService.CheckAccess(this.User, new[] { "Permission_New" }))
                    {
                        assignPermissions(item, content);
                    }
                    else
                    {
                        TempData[MessageType.Warning] = this.Resource("Core, NotUpdatedUserPermissionsOnContentToViewTask");
                    }
                }
            }


            


        }

        protected override void OnDelete(TaskFormViewModel model, Task item)
        {
            if (!string.IsNullOrEmpty(model.ActionToRedirect))
            {
                model.ActionToRedirect = string.Format("{0}?showAll={1}", model.ActionToRedirect, model.ShowAll);
            }

            TaskService.DeleteTask(item);
        }

        private void assignPermissions(Task task, StaticContent content)
        {
            var assigned = false;
            var users = new List<Role>(task.Roles.Where(x => x.RoleType.Name == "User"));
            //Asigna permiso de ver
            foreach (var role in users)
            {
                var permission = AuthorizationService.GetContentPermissionLevel(role, content);
                if (permission == ContentPermissionLevel.Inherit)
                {
                    var permissionInherit = AuthorizationService.GetInheritedStaticPermissions(content, new string[] { role.Code });
                    if (permissionInherit.Any() && permissionInherit[0].View) continue;
                }
                else
                {
                    if (permission != ContentPermissionLevel.None) continue;
                }

                AuthorizationService.SetStaticPermission(true, false, false, content, role);

                var contentPermission = (ContentPermission)AuthorizationService.GetStaticPermissionByNodeAndRole(content, role);

                //Actualiza la cache del Content que estamos cambiando los permisos, para el rol que la estamos cambiando, y para sus hijos.
                AuthorizationService.RebuildPermissionCacheNode(contentPermission, false);
                assigned = true;
            }

            if (assigned) TempData[MessageType.Success] +=
                    TempData[MessageType.Success] != null && TempData[MessageType.Success].ToString().Contains(this.Resource("Core, UpdatedUserPermissionsOnContentToViewTask")) ?
                    "" : this.Resource("Core, UpdatedUserPermissionsOnContentToViewTask") + " ";
        }

        protected override void OnShow(TaskFormViewModel model)
        {
            if (model != null && model.Item != null)
            {
                if (!string.IsNullOrEmpty(model.Item.UserComplete))
                {
                    model.UserComplete = UserService.GetUser(model.Item.UserComplete);
                }
                if (!string.IsNullOrEmpty(model.Item.UserArchive))
                {
                    model.UserArchive = UserService.GetUser(model.Item.UserArchive);
                }
                if (!string.IsNullOrEmpty(model.Item.UserCreator))
                {
                    model.UserCreate = UserService.GetUser(model.Item.UserCreator);
                }
            }
        }

        protected override IList<ListAction> GetFormActions(TaskFormViewModel model)
        {
            var actions = new List<ListAction>();

            var isSupervisor = AuthorizationService.CheckAccess(this.User, new[] { "Task_Supervise", "Task_SuperviseMyRoles" });

            var canEditTask = AuthorizationService.CheckAccess(this.User, new[] { "Task_Edit" });

            var canDeleteTask = AuthorizationService.CheckAccess(this.User, new[] { "Task_Delete" });

            var hasPermissionToViewTask = TaskService.HasPermissionToViewTask(model.Item, this.User);

            var current = this.User.Identity.Name;

            var isCurrentTaskCreator = (!string.IsNullOrEmpty(current) && model.Item != null && current == model.Item.UserCreator);

            //verificar ya que en hasPermissionToViewTask se realiza tambien la validacion de usuario creador y usuario supervisor
            if (canEditTask && (isCurrentTaskCreator || hasPermissionToViewTask || isSupervisor))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id, showAll = model.ShowAll, comeFrom = model.ComeFrom }));
            }
            else
            {
                if (validateException(model.Item))
                    actions.Add(new ListAction("EditException", this.Resource("Core, Edit"), new { Id = model.Item.Id, showAll = model.ShowAll, comeFrom = model.ComeFrom }));
            }

            if (canDeleteTask && (hasPermissionToViewTask || isCurrentTaskCreator || isSupervisor))
            {
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id, showAll = model.ShowAll, comeFrom = model.ComeFrom }));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(TaskFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(TaskFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(TaskFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(TaskFormViewModel model)
        {
            var actions = new List<RelatedAction>
                             {
                                 new RelatedAction(this.Resource("Core, Print"), "javascript:print();", "print")
                             };

            var exception = validateException(model.Item);
            var category = model.Item.Category != null ? model.Item.Category.Code : string.Empty;
            var isCreator = model.Item.UserCreator == User.Identity.Name;

            if (AuthorizationService.CheckAccess(User, new[] { "Task_View" }) &&
                !model.Item.IsArchived &&
                isCreator &&
                category == "default")
            {
                actions.Add(new RelatedAction(this.Resource("Core, CancelTask_Error"), "#", new { onclick = "javaScript:ExecuteActionTaskForm('" + Url.Action("CancelTask", "Tasks", new { id = model.Item.Id }) + "')" }, "error"));
            }

            var hideButtom = category == "default" && isCreator && !model.Item.HasPermission(User);
            // Condiciones para que muestre "Marcar como resuelto y archivado"
            if ((TaskService.HasPermissionToViewTask(model.Item, User) || // Que el usuario tenga permiso
                exception) &&
                !model.Item.IsArchived && // Que no esté archivada
                !hideButtom)
            {
                actions.Add(new RelatedAction(this.Resource("Core, MarkAsResolvedAndArchive"), Url.Action("MarkAsResolvedAndArchive", "Tasks", new { id = model.Item.Id }), new { onclick = "AddObservation('" + string.Format(Url.Action("MarkAsResolvedAndArchive", "Tasks", new { id = model.Item.Id })) + "'); return false;" }, "Check-Verde"));
            }

            // Condiciones para que muestre "Marcar como resuelto"
            if ((TaskService.HasPermissionToViewTask(model.Item, User) || // Que el usuario tenga permiso
                exception) &&
                !model.Item.IsCompleted && // Que no esté completa
                !model.Item.IsArchived && // Que no esté archivada
                !hideButtom)
            {
                actions.Add(new RelatedAction(this.Resource("Core, MarkAsResolved"), Url.Action("MarkAsResolved", "Tasks", new { id = model.Item.Id }), new { onclick = "AddObservation('" + string.Format(Url.Action("MarkAsResolved", "Tasks", new { id = model.Item.Id })) + "'); return false;" }, "Check-Azul"));
            }
            else
            {
                if (model.Item.WorkflowId != null && model.Item.WorkflowId != Guid.Empty)
                {
                    model.ContentLinksRelatedActions = GetContentsLinksRelatedActions(model);
                }
            }

            if (AuthorizationService.CheckAccess(this.User, new[] { "Task_Notify" }))
            {
                actions.Add(
                    new RelatedAction(
                        this.Resource("Core, Notify"),
                        Url.Action("NotifyTask", "Tasks", new { id = model.Item.Id }),
                        new { onclick = "return confirm('" + this.Resource("Messages, NotificantionConfirmMessage") + "');" },
                        "notify"));
            }
            if (AuthorizationService.CheckAccess(this.User, new[] { "Task_Notify" }) && (model.Item.HasPermission(this.User) || AuthorizationService.CheckAccess(HttpContext.User, new[] { "Task_Supervise", "Task_SuperviseMyRoles" })))
            {
                actions.Add(
                    new RelatedAction(
                        this.Resource("Core, NotifyTo", this.Resource("Core, Author")),
                        Url.Action("NotifyTaskToCreator", "Tasks", new { id = model.Item.Id }),
                        new { onclick = "return confirm('" + this.Resource("Messages, NotificantionConfirmMessageToCreator") + "');" },
                        "notify"));
            }
            if (AuthorizationService.CheckAccess(this.User, new[] { "Task_Notify" }) && (model.Item.HasPermission(this.User) || AuthorizationService.CheckAccess(HttpContext.User, new[] { "Task_Supervise", "Task_SuperviseMyRoles" })))
            {
                actions.Add(
                    new RelatedAction(
                        this.Resource("Core, NotifyToSupervisor", this.Resource("Core, Author")),
                        Url.Action("NotifyTaskToSupervisor", "Tasks", new { id = model.Item.Id }),
                        new { onclick = "return confirm('" + this.Resource("Messages, NotificantionConfirmMessageToCreator") + "');" },
                        "notify"));
            }
            if (GlobalSettings.Current.ShowGoForwardOrBacKToState)
            {
                var content = ContentService.GetContent(model.Item.SourceId);
                if (content is IWorkflableContent && TaskService.HasPermissionToViewTask(model.Item, User))
                {
                    if (WorkflowService.GetForwardOrBacKTransitionInfos(content, Workflow.GoForwardState, this.User).Any())
                    {
                        actions.Add(new RelatedAction(this.Resource("Core, GoForwardState"),
                            Url.Action("GoForwardOrBacKToStateOneTask", "Tasks",
                                new
                                {
                                    Controller = "Tasks",
                                    suffixOfTransition = Workflow.GoForwardState,
                                    id = model.Item.Id
                                }),
                            "tasks"));
                    }
                    if (WorkflowService.GetForwardOrBacKTransitionInfos(content, Workflow.BackToState, this.User).Any())
                    {
                        actions.Add(new RelatedAction(this.Resource("Core, BackToState"),
                            Url.Action("GoForwardOrBacKToStateOneTask", "Tasks",
                                new
                                {
                                    Controller = "Tasks",
                                    suffixOfTransition = Workflow.BackToState,
                                    id = model.Item.Id
                                }),
                            "tasks"));
                    }
                }
            }

            // Punto de extensión para añadir nuevas acciones
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var eventArgs = new FormActionsEventArgs() { Actions = actions, Controller = this };

            contentService.BeforeShowFormRelatedActionsEvent(model.Item, eventArgs);

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        public void AddFieldsValues(Task task)
        {
            const string DependCopia_code = "Doc.DatosEntrega.DependCopia";
            const string DestinFinal_code = "Doc.DatosEntrega.DestinFinal";
                
            if (task != null && task.SourceId != Guid.Empty && task.Category != null && task.Category.Code == "default")
            {
                var content = ContentService.GetContent(task.SourceId);
                if (content.RiskLevelInformation.IsNullOrEmpty() || content.RiskLevelInformation=="100"|| content.RiskLevelInformation == "0")
                {

                    var users = new List<Role>(task.Roles.Where(x => x.RoleType.Name == "User"));
                    var orgs = new List<Role>(task.Roles.Where(x => x.RoleType.Name == "Organization"));

                    List<string> usersOrgs = new List<string>();
                    foreach (var rol in users)
                    {
                        var u = rol.Users.FirstOrDefault(x => x.Id.ToString() == rol.Code.Substring(1));
                        var fieldValue = u?.Content.GetFieldValue("Usu.CodBandOfi");
                        if (fieldValue != null &&
                            !string.IsNullOrEmpty(fieldValue.Value) &&
                            fieldValue.Field.Type == "Organization")
                            usersOrgs.Add("o_" + fieldValue.Value);
                    }
                    var DestinFinal_field = content.GetFieldValue(DestinFinal_code);
                    if (DestinFinal_field != null && users.Any())
                    {
                        switch (DestinFinal_field.Field.Type.ToLower())
                        {
                            case "rolelink":
                                var value = !string.IsNullOrEmpty(DestinFinal_field.Value) ? DestinFinal_field.Value + "," : string.Empty;
                                value += string.Join(",", users.Select(x => "u_" + x.Code.Substring(1)));
                                AssignValueToRoleLink(content, DestinFinal_field.Field, value);
                                break;

                        }
                    }
                    var DependCopia_field = content.GetFieldValue(DependCopia_code);
                    if (DependCopia_field != null && orgs.Any())
                    {
                        switch (DependCopia_field.Field.Type.ToLower())
                        {
                            case "rolelink":
                                var value = !string.IsNullOrEmpty(DependCopia_field.Value) ? DependCopia_field.Value + "," : string.Empty;
                                value += usersOrgs.Any() ? string.Join(",", usersOrgs) + "," : string.Empty;
                                value += string.Join(",", orgs.Select(x => "o_" + x.Code.Substring(1)));
                                AssignValueToRoleLink(content, DependCopia_field.Field, value);
                                break;

                        }
                    }
                }
            }            
        }

        private void AssignValueToRoleLink(StaticContent staticContent, Field field, string value)
        {
            try
            {
                var rolesArray = value.Split(',').Distinct();
                StringBuilder stringBuilder = new StringBuilder();

                foreach (var roleInArray in rolesArray)
                {
                    var trimRoleInArray = roleInArray.Trim();
                    string startWith = trimRoleInArray.Substring(0, 2);

                    switch (startWith)
                    {
                        case "r_":
                            string roleCode = trimRoleInArray.Substring(2, trimRoleInArray.Length - 2);
                            Role role = UserService.GetOrCreateAnyRol(roleCode);

                            if (role != null)
                                stringBuilder.Append(string.Format("r_{0},", role.Id));
                            break;

                        case "u_":
                            string userCode = trimRoleInArray.Substring(2, trimRoleInArray.Length - 2);
                            User user = UserService.GetUser(userCode);

                            if (user == null)
                            {
                                Guid guid;
                                if (Guid.TryParse(userCode, out guid))
                                {
                                    user = UserService.GetUser(guid);
                                }
                            }

                            Role userRole = null;
                            if (user != null)
                                userRole = UserService.GetOrCreateHiddenRoleForUser(user);

                            if (userRole != null)
                                stringBuilder.Append(string.Format("u_{0},", user.Id));
                            break;

                        case "o_":
                            //Solamente se guardarán las organizaciones pasadas en el metadato de origen
                            string orgCode = trimRoleInArray.Substring(2, trimRoleInArray.Length - 2);
                            Organization org = UserService.GetOrganization(orgCode);

                            if (org == null)
                            {
                                Guid guid;
                                if (Guid.TryParse(orgCode, out guid))
                                {
                                    org = UserService.GetOrganization(guid);
                                }
                            }

                            Role orgRole = null;
                            if (org != null)
                                orgRole = UserService.GetOrCreateHiddenRoleForOrganization(org);

                            if (orgRole != null)
                                stringBuilder.Append(string.Format("o_{0},", org.Id));
                            break;
                    }
                }

                if (stringBuilder.Length > 0)
                {
                    string rolesToSave = stringBuilder.ToString();
                    rolesToSave = rolesToSave.Substring(0, rolesToSave.Length - 1);
                    staticContent.SetFieldValue(field, rolesToSave);
                }
            }
            catch (Exception exception)
            {
                var err = exception.Message;
            }
        }

        public IList<RelatedActionsGroup> GetContentsLinksRelatedActions(TaskFormViewModel model)
        {
            var actions = new List<RelatedAction>
                             {
                                 new RelatedAction(this.Resource("Core, ViewContent"), Url.Action("Show", model.Item.SourceController, new { Area = model.Item.SourceArea, id = model.Item.SourceId }), "viewContent"),
                                 new RelatedAction(this.Resource("Core, EditContent"), Url.Action("Edit", model.Item.SourceController, new { Area = model.Item.SourceArea, id = model.Item.SourceId }), "editContent")
                             };

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, ContentLinks") } };
        }
        [RequiresPermission("Notify")]
        public ActionResult NotifyTaskToCreator(TaskFormViewModel model)
        {
            model.Item = LoadItem(model);
            var message = this.Resource("Messages, SendAlarmTaskMessageToCreator");

            NotifyTaskToThoseAssigned(message, model.Item, true, false);

            return RedirectToAction("Show", model);
        }

        [RequiresPermission("Notify")]
        public ActionResult NotifyTaskToSupervisor(TaskFormViewModel model)
        {
            model.Item = LoadItem(model);
            var message = this.Resource("Messages, SendAlarmTaskMessageToSupervisor");

            NotifyTaskToThoseAssigned(message, model.Item, false, true);

            return RedirectToAction("Show", model);
        }
        public void NotifyTaskToThoseAssigned(string message, Task task, bool toCreator = false, bool toSupervisor = false)
        {
            var result = new TaskNotificationsResult();
            if (toSupervisor)
            {
                var supervisor = task.Supervisor.Split('~');
                var User = new List<User>();
                if (supervisor.Any())
                {
                    foreach (var UserString in supervisor)
                    {
                        try
                        {
                            if (!string.IsNullOrEmpty(UserString))
                            {
                                User.Add(UserService.GetUser(UserString));
                            }
                            else
                            {
                                TempData[MessageType.Error] = string.Format("La tarea no tiene un supervisor asignado.") + " ";
                                return;
                            }

                        }
                        catch (Exception)
                        {
                            TempData[MessageType.Error] = string.Format("Se presento un problema al notificar al supervisor {0}.", UserString);
                        }

                    }
                    result = TaskService.SendTaskNotifications(message, task, User);
                }
                else
                {
                    TempData[MessageType.Error] = string.Format("La tarea no tiene un supervisor asignado.") + " ";
                    return;
                }
            }
            else
            {
                if (toCreator)
                {
                    var creator = UserService.GetUser(task.UserCreator);
                    result = TaskService.SendTaskNotifications(message, task, new List<User>() { creator });
                }
                else
                {
                    result = TaskService.SendTaskNotifications(message, (new List<Task>() { task }).AsQueryable());
                }
            }


            var failedNotifications = result.NotificationResults.Where(x => !x.IsSuccess);

            if (failedNotifications.Any())
            {
                var failedMessage = new StringBuilder();

                failedMessage.AppendFormat("Se han enviado {0} de {1} notificaciones. Ha fallado la notificación a los siguientes destinatarios: </ br>", result.SuccesNotifications, result.NotificationResults.Count);

                foreach (var taskNotificationResult in failedNotifications)
                {
                    failedMessage.AppendFormat("{0}, ", taskNotificationResult.Recipient);
                }
                TempData[MessageType.Warning] = failedMessage;
            }
            else
            {
                TempData[MessageType.Success] = string.Format("Se han enviado las notificaciones a los respectivos destinatarios.") + " ";
            }
        }

        [RequiresPermission("Notify")]
        public ActionResult NotifyTask(TaskFormViewModel model)
        {
            model.Item = LoadItem(model);
            var message = this.Resource("Messages, SendAlarmTaskMessage");
            NotifyTaskToThoseAssigned(message, model.Item);

            return RedirectToAction("Show", model);
        }

        protected override ActionResult GetListResult(TasksListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var properties = new Dictionary<string, string>
                                         {
                                            {"SourceCode", this.Resource("Core, Code")+" "+this.Resource("Core, SourceCode")},
                                            {"SourceName", this.Resource("Core, Name")+" "+this.Resource("Core, Content")},
                                            {"Category", this.Resource("Core, Category")},
                                            {"SourceState", this.Resource("Core, State")+" "+this.Resource("Core, Content")},
                                            {"Medatada", model.ListMetadataForTask},
                                            // Propiedades ordenadas para cvs, XML 
                                            {"Priority", this.Resource("Core, Priority")},
                                            {"Roles", this.Resource("Core, AssignedTo")},
                                            {"Supervisor", this.Resource("Core, SupervisorTo")},
                                            {"Name", this.Resource("Core, Name") +" "+ this.Resource("Core, Task")},
                                            {"State", this.Resource("Core, TaskState")},
                                            {"DateCreated", this.Resource("Core, DateCreated")},
                                            {"UserCreator", this.Resource("Core, Author")},
                                            {"DateModified", this.Resource("Core, DateModified")},
                                            {"ExpirationDate", this.Resource("Core, ExpirationDate")},
                                            {"AlarmDate", this.Resource("Core, AlarmDate")},
                                            {"IsCompleted", this.Resource("Core, Resolved")},
                                            {"Progress", this.Resource("Core, TaskProgress")},
                                            {"IsArchived", this.Resource("Document, Archived")},
                                            {"SelfArchivedState", this.Resource("Workflow, SelfArchivedState")},
                                            {"Description", this.Resource("Core, Observations")},
                                            {"VersionLabel", this.Resource("Document, VersionLabel")},
                                            {"UserArchive", this.Resource("Core, User") +" "+ this.Resource("Core, Archive")},
                                            {"UserComplete", this.Resource("Core, User") +" "+ this.Resource("Core, Resolved")},																				
                                            {"SourceId", "Id" +" "+ this.Resource("Core, Source")},
                                            //{"SourceArea", "Area" +" "+ this.Resource("Core, Source")},
                                            {"TransitionName", this.Resource("Workflow, Transition")},
                                            {"Link", this.Resource("Core, Link")},								   
                                            {"Id", "Id" +" "+ this.Resource("Core, Task")}
                                         };

                if (model.QueryItems == null) return new CsvResult(null, model.Items, new List<string>(), properties);
                var listadoTask = PaginationTaksQueryOver(model.QueryItems, model.ListInfo);

                return new CsvResult(null, listadoTask, new List<string>(), properties);

            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                if (model.QueryItems == null) return new XmlResult<Task>(model.Items);

                var listadoTask = PaginationTaksQueryOver(model.QueryItems, model.ListInfo);
                return  new XmlResult<Task>(listadoTask);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Priority", this.Resource("Core, Priority")},
                                             {"DateCreated", this.Resource("Core, DateCreated")},
                                             {"DateModified", this.Resource("Core, DateModified")},
                                             {"ExpirationDate", this.Resource("Core, ExpirationDate")},
                                             {"SourceCode", this.Resource("Core, SourceCode")},
                                             {"Roles", this.Resource("Core, Roles")},
                                             {"IsArchived", this.Resource("Core, IsArchived")}
                                         };

                if (model.QueryItems == null) return new PdfResult(model.Items, "Listado de tareas", properties);

                var listadoTask = PaginationTaksQueryOver(model.QueryItems, model.ListInfo);
                return new PdfResult(listadoTask, "Listado de tareas", properties);

            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                            {"Name", this.Resource("Core, Name")},
                                            {"Priority", this.Resource("Core, Priority")},
                                            {"DateCreated", this.Resource("Core, DateCreated")},
                                            {"DateModified", this.Resource("Core, DateModified")},
                                            {"ExpirationDate", this.Resource("Core, ExpirationDate")},
                                            {"SourceCode", this.Resource("Core, SourceCode")},
                                            {"Roles", this.Resource("Core, Roles")},
                                            {"IsArchived", this.Resource("Core, IsArchived")}
                                            };

                if (model.QueryItems == null) return new PrintPreviewResult(model.Items, this.Resource("Core, tasks"), printProperties);
                var listadoTask = PaginationTaksQueryOver(model.QueryItems, model.ListInfo);
                return new PrintPreviewResult(listadoTask, this.Resource("Core, tasks"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        private IPagination<Task> PaginationTaksQueryOver(IQueryOver<Task, Task> items, ListInfo listInfo)
        {
            if (items != null)
            {
                int pageSize = listInfo.PageSize - (listInfo.Page - 1);
                IEnumerable<Task> listado = items.Skip((listInfo.Page - 1)).Take(pageSize).Future<Task>();
                return new CustomPagination<Task>(listado, listInfo.Page, listInfo.PageSize, items.RowCount());
            }

            return new List<Task>().AsPagination(listInfo.Page);
        }

        [RequiresPermission("View")]
        public ActionResult CancelTask(TaskFormViewModel model)
        {
            var motive = HttpContext.Request["auditValue"];
            var current = HttpContext.User.Identity.Name;
            var task = TaskService.GetTask(model.Id);
            if (task != null)
            {
                if (!motive.IsNullOrEmpty())
                {
                    var allDescription = (!string.IsNullOrEmpty(task.Description.SingleString)
                                          ? string.Format("{0}&lt;br&gt;{1} ~ {2}: {3}", task.Description.SingleString,
                                                          DateTime.Now.ToLocalTime(), current, motive)
                                          : string.Format("{0} ~ {1}: {2}", DateTime.Now.ToLocalTime(), current,
                                                          motive));
                    task.Description = new CultureString(CultureInfo.CurrentCulture.Name, allDescription);
                }

                task.IsCompleted = true;
                task.UserComplete = current;
                task.CompletedTime = DateTime.Now.ToUniversalTime();

                task.IsArchived = true;
                task.UserArchive = current;
                task.ArchivedTime = DateTime.Now.ToUniversalTime();
                task.Progress = "100%";

                TaskService.SaveTask(task);

                TempData[MessageType.Success] = this.Resource("Core, SetStateToCompletedArchivedOk"); ;
            }
            return RedirectToAction("Show", model);
        }

        [AcceptVerbs("GET")]
        [RequiresPermission("View")] 
        public ActionResult MarkAsResolvedAndArchive(string id)
        {
            if (id.IsGuid())
            {
                var task = TaskService.GetTask(Guid.Parse(id));

                var category = task.Category != null ? task.Category.Code : string.Empty;
                var hasPermission = TaskService.HasPermissionToViewTask(task, this.User);
                var exception = validateException(task);
                if (hasPermission || category == "default")
                {
                    task.IsCompleted = true;
                    task.UserComplete = User.Identity.Name;
                    task.CompletedTime = DateTime.Now.ToUniversalTime();

                    task.IsArchived = true;
                    task.User = User.Identity.Name;
                    task.ArchivedTime = DateTime.Now.ToUniversalTime();
                    task.Progress = "100%";

                    TaskService.SaveTask(task);

                    TempData[MessageType.Success] = this.Resource("Core, SetStateToCompletedArchivedOk");

                    var content = ContentService.GetContent(task.SourceId);

                    if (content!=null)
                    {
                        if (AuthorizationService.CheckStaticAccess("View", HttpContext.User, content) && !string.IsNullOrEmpty(task.SourceArea) && !string.IsNullOrEmpty(task.SourceController))
                            return RedirectToAction("Show", task.SourceController, new { area = task.SourceArea, id = task.SourceId.ToString() });
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Core, HasNoPermissionToResolveTask");
                    return RedirectToAction("Show", "Tasks", new { id = id, area = "Network" });
                }
            }
            return RedirectToAction("List", "Tasks", new { state = "CompletedArchived" });
        }

        [AcceptVerbs("GET")]
        [RequiresPermission("View")]
        public ActionResult MarkAsResolved(string id)
        {
            if (id.IsGuid())
            {
                var task = TaskService.GetTask(Guid.Parse(id));

                var hasPermission = TaskService.HasPermissionToViewTask(task, this.User);
                var exception = validateException(task);
                if (hasPermission || exception)
                {
                    task.IsCompleted = true;
                    task.UserComplete = User.Identity.Name;
                    task.CompletedTime = DateTime.Now.ToUniversalTime();

                    TaskService.SaveTask(task);

                    TempData[MessageType.Success] = this.Resource("Core, TaskMarkAsResolved");
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Core, HasNoPermissionToResolveTask");
                }

                return RedirectToAction("Show", "Tasks", new { id = id, area = "Network" });
            }

            return RedirectToAction("List", "Tasks", null);
        }

        [RequiresPermission("View")]
        public ActionResult SetStateToCompleted(TasksListViewModel model)
        {
            var denyTasks = 0;
            var completedTasks = 0;
            //SI Marcar como realizada
            foreach (var task in model.Items)
            {
                var hasPermission = TaskService.HasPermissionToViewTask(task, this.User);
                var exception = validateException(task);
                if (hasPermission || exception)
                {
                    if (!task.IsCompleted)
                        task.UserComplete = User.Identity.Name;

                    if (task.CompletedTime == null)
                        task.CompletedTime = DateTime.Now.ToUniversalTime();

                    task.IsCompleted = true;


                    TaskService.SaveTask(task);
                    completedTasks++;
                }
                else
                {
                    denyTasks++;
                }
            }

            TempData[denyTasks > 0 ? MessageType.Warning : MessageType.Success] = string.Format(
                "*{0} {1}: {2} {3} {4}.<br>{5}", this.Resource("Core, Tasks"), this.Resource("Core, Completed"), completedTasks, this.Resource("Core, of"), completedTasks + denyTasks, denyTasks > 0 ? this.Resource("Core, AccessDenied") + " " + this.Resource("Core, For") + " " + this.Resource("Core, Tasks") + "." : "");

            if (HttpContext.Request.UrlReferrer != null) return Redirect(HttpContext.Request.UrlReferrer.ToString());
            return RedirectToAction("List", "Tasks");
        }

        [RequiresPermission("Edit")]
        public ActionResult SetStateToArchived(TasksListViewModel model)
        {
            //SI Marcar como archivada
            foreach (var task in model.Items)
            {
                var hasPermission = TaskService.HasPermissionToViewTask(task, this.User);

                if (hasPermission)
                {
                    if (!task.IsArchived)
                        task.UserArchive = User.Identity.Name;

                    if (task.ArchivedTime == null)
                        task.ArchivedTime = DateTime.Now.ToUniversalTime();

                    task.IsArchived = true;
                    task.Progress = "100%";

                    TaskService.SaveTask(task);
                }
            }

            TempData[MessageType.Success] = this.Resource("Core, SetStateToArchivedOk");

            if (HttpContext.Request.UrlReferrer != null) return Redirect(HttpContext.Request.UrlReferrer.ToString());
            return RedirectToAction("List", "Tasks");
        }

        [RequiresPermission("View")]
        public ActionResult SetStateToCompletedArchived(TasksListViewModel model)
        {
            var denyTasks = 0;
            var completedArchivedTasks = 0;
            //SI Marcar como completada y archivada
            foreach (var task in model.Items)
            {
                var hasPermission = TaskService.HasPermissionToViewTask(task, this.User);
                var exception = validateException(task);
                if (hasPermission || exception)
                {
                    //Marcar como completada
                    if (!task.IsCompleted)
                        task.UserComplete = User.Identity.Name;

                    if (task.CompletedTime == null)
                        task.CompletedTime = DateTime.Now.ToUniversalTime();

                    task.IsCompleted = true;


                    //Marcar como archivada
                    if (!task.IsArchived)
                        task.UserArchive = User.Identity.Name;

                    if (task.ArchivedTime == null)
                        task.ArchivedTime = DateTime.Now.ToUniversalTime();

                    task.IsArchived = true;
                    task.Progress = "100 %";

                    TaskService.SaveTask(task);
                    completedArchivedTasks++;
                }
                else
                {
                    denyTasks++;
                }
            }

            TempData[denyTasks > 0 ? MessageType.Warning : MessageType.Success] = string.Format(
                "*{0} {1} {2}: {3} {4} {5}.<br>{6}", this.Resource("Core, Tasks"), this.Resource("Core, Completed"), this.Resource("Core, IsArchived"), completedArchivedTasks, this.Resource("Core, of"), completedArchivedTasks + denyTasks, denyTasks > 0 ? this.Resource("Core, AccessDenied") + " " + this.Resource("Core, For") + " " + this.Resource("Core, Tasks") + "." : "");

            if (HttpContext.Request.UrlReferrer != null) return Redirect(HttpContext.Request.UrlReferrer.ToString());
            return RedirectToAction("List", "Tasks");
        }

        [RequiresPermission("Edit")]
        public ActionResult SetStateToPending(TasksListViewModel model)
        {
            //SI Marcar como pendiente
            foreach (var task in model.Items)
            {
                var hasPermission = TaskService.HasPermissionToViewTask(task, this.User);

                if (hasPermission)
                {
                    task.IsCompleted = false;
                    task.UserComplete = null;
                    task.CompletedTime = null;
                    task.Progress = "0 %";

                    task.IsArchived = false;
                    task.UserArchive = null;
                    task.ArchivedTime = null;

                    TaskService.SaveTask(task);
                }
            }

            TempData[MessageType.Success] = this.Resource("Core, SetStateToPendingOk");

            if (HttpContext.Request.UrlReferrer != null) return Redirect(HttpContext.Request.UrlReferrer.ToString());
            return RedirectToAction("List", "Tasks");
        }

        [RequiresPermission("View")]
        public ActionResult GoForwardOrBacKToState(TasksListViewModel model)
        {
            var guardsResultMessages = "";
            var transitionsFailsMessages = "";
            var updateStateMessages = "";
            var successResults = 0;
            var numfailedGuardsResults = 0;
            var numfailedTransitionsResults = 0;
            var numUpdateState = 0;
            var withOutTransitions = 0;
            foreach (var task in model.Items)
            {
                var hasPermission = TaskService.HasPermissionToViewTask(task, this.User);
                var exception = validateException(task);
                if (hasPermission || exception)
                {
                    var origen = ContentService.GetContent(task.SourceId);
                    if (origen != null)
                    {
                        var origenState = ((IWorkflableContent)origen).WorkflowState;
                        if (task.SourceState.Equals(origenState))
                        {
                            var result = WorkflowService.ExecuteGoForwardOrBacKToState(origen, model.SuffixOfTransition,
                                                                                       this.User);

                            if (!result.IsSuccess)
                            {
                                if (string.IsNullOrEmpty(result.Message))
                                    withOutTransitions++;
                                else
                                {
                                    numfailedGuardsResults++;
                                    guardsResultMessages += result.Message;
                                }
                            }
                            else
                            {
                                successResults++;
                                //Si fue exitoso se actualiza en la tarea el nuevo estado del origen.
                                if (result.Message.StartsWith("StateOrigen-"))
                                {
                                    var state = result.Message.Split('-')[1];
                                    if (!state.Equals(task.SourceState))
                                    {
                                        task.SourceState = state;
                                        TaskService.SaveTask(task);
                                    }
                                }
                                else
                                {
                                    transitionsFailsMessages += origen.Code + " - " +
                                                                result.Message.Replace("<br/><br/>", " ") + "</br>";
                                    numfailedTransitionsResults++;
                                }
                            }
                        }
                        else
                        {
                            updateStateMessages += string.Format("{0} - Cambiado {1} por {2} </br>", origen.Code, this.Resource("Workflow, " + task.SourceState), this.Resource("Workflow, " + origenState));
                            numUpdateState++;
                            task.SourceState = origenState;
                            TaskService.SaveTask(task);
                        }
                    }
                    else withOutTransitions++;
                }
            }

            var messageType = (withOutTransitions > 0 || numfailedGuardsResults > 0 || numfailedTransitionsResults > 0 || numUpdateState > 0) ?
                                MessageType.Warning : MessageType.Success;
            var tipoTran = model.SuffixOfTransition.Equals(Workflow.GoForwardState) ? "avance" : "retroceso";
            TempData[messageType] =
                string.Format(
                    "* Se han ejecutado correctamente {0} transiciones de {1} sobre {2} orígenes de tareas. </br>" +
                    "* Tareas sin origen o sin transiciones de {1}: {3} </br>" +
                    "* Guardas fallidas ({4}): </br> {5} " +
                    "* Transiciones ejecutadas con errores ({6}): </br> {7}" +
                    "* Transiciones no ejecutadas porque el estado del origen no estaba actualizado en la tarea ({8}): </br> {9}", successResults, tipoTran, model.Items.Count(),
                    withOutTransitions, numfailedGuardsResults, guardsResultMessages, numfailedTransitionsResults, transitionsFailsMessages, numUpdateState, updateStateMessages);

            if (HttpContext.Request.UrlReferrer != null) return Redirect(HttpContext.Request.UrlReferrer.ToString());
            return RedirectToAction("List", "Tasks");
        }

        [RequiresPermission("View")]
        public ActionResult GoForwardOrBacKToStateOneTask(TaskFormViewModel model)
        {
            var guardsResultMessages = "";
            var transitionsFailsMessages = "";
            var updateStateMessages = "";
            var successResults = 0;
            var numfailedGuardsResults = 0;
            var numfailedTransitionsResults = 0;
            var numUpdateState = 0;
            var withOutTransitions = 0;

            var task = LoadItem(model);

            var hasPermission = TaskService.HasPermissionToViewTask(task, this.User);
            var exception = validateException(task);
            if (hasPermission || exception)
            {
                var origen = ContentService.GetContent(task.SourceId);
                if (origen != null)
                {
                    var origenState = ((IWorkflableContent)origen).WorkflowState;
                    if (task.SourceState.Equals(origenState))
                    {
                        var result = WorkflowService.ExecuteGoForwardOrBacKToState(origen, model.SuffixOfTransition,
                                                                                   this.User);

                        if (!result.IsSuccess)
                        {
                            if (string.IsNullOrEmpty(result.Message))
                                withOutTransitions++;
                            else
                            {
                                numfailedGuardsResults++;
                                guardsResultMessages += result.Message;
                            }
                        }
                        else
                        {
                            successResults++;
                            //Si fue exitoso se actualiza en la tarea el nuevo estado del origen.
                            if (result.Message.StartsWith("StateOrigen-"))
                            {
                                var state = result.Message.Split('-')[1];
                                if (!state.Equals(task.SourceState))
                                {
                                    task.SourceState = state;
                                    TaskService.SaveTask(task);
                                }
                            }
                            else
                            {
                                transitionsFailsMessages += origen.Code + " - " +
                                                            result.Message.Replace("<br/><br/>", " ") + "</br>";
                                numfailedTransitionsResults++;
                            }
                        }
                    }
                    else
                    {
                        updateStateMessages += string.Format("{0} - Cambiado {1} por {2} </br>", origen.Code, this.Resource("Workflow, " + task.SourceState), this.Resource("Workflow, " + origenState));
                        numUpdateState++;
                        task.SourceState = origenState;
                        TaskService.SaveTask(task);
                    }
                }
                else withOutTransitions++;
            }

            var messageType = (withOutTransitions > 0 || numfailedGuardsResults > 0 || numfailedTransitionsResults > 0 || numUpdateState > 0) ?
                                MessageType.Warning : MessageType.Success;
            var tipoTran = model.SuffixOfTransition.Equals(Workflow.GoForwardState) ? "avance" : "retroceso";
            var message = string.Format("* Se han ejecutado correctamente {0} transiciones de {1} sobre el origen de la tarea </br>", successResults, tipoTran);

            if (withOutTransitions > 0)
                message = string.Format("{0}* Tarea sin origen o sin transiciones de {1} </br>", message, tipoTran);
            if (numfailedGuardsResults > 0)
                message = string.Format("{0}* Guardas fallidas ({1}): </br> {2} ", message, numfailedGuardsResults, guardsResultMessages);
            if (numfailedTransitionsResults > 0)
                message = string.Format("{0}* Transiciones ejecutadas con errores ({1}): </br> {2}", message, numfailedTransitionsResults, transitionsFailsMessages);
            if (numUpdateState > 0)
                message = string.Format("{0}* Transiciones no ejecutadas porque el estado del origen no estaba actualizado en la tarea ({1}): </br> {2}", message, numUpdateState, updateStateMessages);

            TempData[messageType] = message;

            if (HttpContext.Request.UrlReferrer != null) return Redirect(HttpContext.Request.UrlReferrer.ToString());

            return View("Show", model);
        }

        [RequiresPermission("SuperviseMyRoles")]
        public ActionResult ChooseForReassigning(TasksListViewModel model)
        {
            model.NotificationResults = new List<string>();
            return View("Reassign", model);
        }
        [RequiresPermission("")]
        public ActionResult ChooseForReassigningAdvanced(TasksListViewModel model)
        {
            model.NotificationResults = new List<string>();
            if (!string.IsNullOrEmpty(model.IndexTaskMass))
            {
                model.TaskAdvanced = GlobalSettings.Current.TaskMassAction.Split('|')[int.Parse(model.IndexTaskMass)];
                int Limit;
                try
                {
                    Limit = int.Parse(model.TaskAdvanced.Split(',')[2]);
                }
                catch (Exception)
                {
                    Limit = 20;
                }
                if (model.Items.ToList().Count > Limit)
                {
                    TempData[MessageType.Warning] = "Se supero el limite maximo permitido (" + Limit + ")";
                    return Redirect(HttpContext.Request.UrlReferrer.ToString());
                }
                if (!string.IsNullOrEmpty(model.TaskAdvanced.Split(',')[0]))
                {
                    return View("ReassignAdvanced", model);
                }
                else
                {
                    AssignTaskOrAssignarTaskAdvanced(model);
                    return Redirect(HttpContext.Request.UrlReferrer.ToString());
                }

            }
            else
            {
                TempData[MessageType.Error] = "Se presento un error con la accion consulte con el administrador";
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

        }
        [RequiresPermission("View")]
		public ActionResult AssignKeyword(TasksListViewModel model)
        {
            model.NotificationResults = new List<string>();
            return View("AssignKeyword", model);
        }

        [RequiresPermission("View")]
        public ActionResult AssignForKeyword(TasksListViewModel model, FormCollection form)
        {
            string messagesGeneral = string.Empty;
            model.NotificationResults = new List<string>();
            if (model.Keywords.Any())
            {
                List<KeywordNetwork> OldKeywords = new List<KeywordNetwork>();
                var newDescription = string.Empty;
                foreach (var Task in model.Items)
                {
                    if (model.Keywords != null && model.Keywords.Any())
                    {
                        Task.Keywords.Clear();
                        Task.Keywords = model.Keywords;

                    }

                    messagesGeneral += string.Format("<img src='" + GetPath() + "Content/Images/approve.png'> Se han asignado las palabras claves correctamente, Tarea: {0} <br>", Task.Name.SingleString);
                    Task.Description = new CultureString(CultureInfo.CurrentCulture.Name, newDescription);

                    TaskService.SaveTask(Task);
                    if (model.Notify)
                    {
                        var message = this.Resource("Messages, SendAlarmTaskMessage");
                        var result = TaskService.SendTaskNotifications(message, (new List<Task>() { Task }).AsQueryable());

                        var failedNotifications = result.NotificationResults.Where(x => !x.IsSuccess);

                        if (failedNotifications.Any())
                        {
                            var failedMessage = new StringBuilder();


                            failedMessage.AppendFormat(
                            "Se han enviado {0} de {1} notificaciones. Ha fallado la notificación a los siguientes destinatarios: </ br>",
                            result.SuccesNotifications, result.NotificationResults.Count);

                            foreach (var taskNotificationResult in failedNotifications)
                            {
                                failedMessage.AppendFormat("{0}, ", taskNotificationResult.Recipient);
                            }

                            model.NotificationResults.Add(string.Format("{0} ({1}): {2}", Task.Name.SingleString, Task.SourceCode, failedMessage));
                            TempData[MessageType.Success] = string.Format("{0} ({1}): {2}", Task.Name.SingleString, Task.SourceCode, failedMessage);

                        }
                        else
                        {
                            model.NotificationResults.Add(string.Format("{0} ({1}): Se han enviado {2} notificaciones", Task.Name.SingleString, Task.SourceCode, result.SuccesNotifications));
                            TempData[MessageType.Success] = string.Format("{0} ({1}): Se han enviado {2} notificaciones", Task.Name.SingleString, Task.SourceCode, result.SuccesNotifications);
                        }
                    }
                    

                }

                TempData[MessageType.Info] = string.Format("{0}", messagesGeneral);
            }
            else
            {
                if (model.DeleteKeywordsTask)
                {
                    var newDescription = string.Empty;
                    foreach (var Task in model.Items)
                    {
                        Task.Keywords.Clear();
                        Task.Description = new CultureString(CultureInfo.CurrentCulture.Name, newDescription);

                        messagesGeneral += string.Format("<img src='" + GetPath() + "Content/Images/approve.png'> Se han eliminado las palabras claves correctamente, Tarea: {0} <br>", Task.Name.SingleString);
                        TaskService.SaveTask(Task);
                        if (model.Notify)
                        {
                            var message = this.Resource("Messages, SendAlarmTaskMessage");
                            var result = TaskService.SendTaskNotifications(message, (new List<Task>() { Task }).AsQueryable());

                            var failedNotifications = result.NotificationResults.Where(x => !x.IsSuccess);

                            if (failedNotifications.Any())
                            {

                                var failedMessage = new StringBuilder();

                                failedMessage.AppendFormat(
                                    "Se han enviado {0} de {1} notificaciones. Ha fallado la notificación a los siguientes destinatarios: </ br>",
                                    result.SuccesNotifications, result.NotificationResults.Count);

                                foreach (var taskNotificationResult in failedNotifications)
                                {
                                    failedMessage.AppendFormat("{0}, ", taskNotificationResult.Recipient);
                                }

                                model.NotificationResults.Add(string.Format("{0} ({1}): {2}", Task.Name.SingleString, Task.SourceCode, failedMessage));
                                TempData[MessageType.Success] = string.Format("{0} ({1}): {2}", Task.Name.SingleString, Task.SourceCode, failedMessage);

                            }
                            else
                            {
                                model.NotificationResults.Add(string.Format("{0} ({1}): Se han enviado {2} notificaciones", Task.Name.SingleString, Task.SourceCode, result.SuccesNotifications));
                                TempData[MessageType.Success] = string.Format("{0} ({1}): Se han enviado {2} notificaciones", Task.Name.SingleString, Task.SourceCode, result.SuccesNotifications);
                            }
                        }
                        

                    }
                    TempData[MessageType.Info] = string.Format("{0}", messagesGeneral);
                }
            }
            var stringUrl = form["UrlBack"];

            return Redirect(string.Format("{0}", stringUrl));
        }

        [RequiresPermission("View")]														   
        public ActionResult ChooseForReassigningSupervisor(TasksListViewModel model)
        {
            model.NotificationResults = new List<string>();
            return View("ReassignSupervisor", model);
        }
        [RequiresPermission("SuperviseMyRoles")]
        public ActionResult ReassignForSupervisor(TasksListViewModel model)
        {
            model.NotificationResults = new List<string>();
            if (model.SelectedUsers.Any())
            {
                List<User> OldSupervisor = new List<User>();
                var newUser = model.SelectedUsers.Aggregate("", (current, users) => current + (", " + users.UserName));
                var newDescription = string.Empty;
                foreach (var Task in model.Items)
                {
                    if(!string.IsNullOrEmpty(Task.Supervisor) && Task.Supervisor.Split('~').Any())
                    {
                        
                        foreach (var user in Task.Supervisor.Split('~'))
                        {
                            User supervisor = UserService.GetUser(user);
                            if (supervisor != null) OldSupervisor.Add(supervisor);

                        }
                        var oldRoles = OldSupervisor.Aggregate("", (current, rol) => current + (", " + rol.UserName));
                        newDescription = string.Format("{0}&lt;br&gt;{1} ~ {2}: La tarea fue reasignada al supervisor/es [{3}] que anteriormente fueron asignadas a [{4}] .",
                                       Task.Description.SingleString, DateTime.Now.ToLocalTime(), HttpContext.User.Identity.Name, newUser.Substring(2), oldRoles.Substring(2));
                       
                    }
                    else
                    {
                        var oldRoles = OldSupervisor.Aggregate("", (current, rol) => current + (", " + rol.UserName));
                        newDescription = string.Format("{0}&lt;br&gt;{1} ~ {2}: La tarea fue reasignada al supervisor/es [{3}].",
                                       Task.Description.SingleString, DateTime.Now.ToLocalTime(), HttpContext.User.Identity.Name, newUser.Substring(2));
                        
                    }
                    Task.Description = new CultureString(CultureInfo.CurrentCulture.Name, newDescription);
                    Task.Supervisor = model.SelectedUsers.Aggregate("", (current, users) => current + ("~" + users.UserName));
                    
                    TaskService.SaveTask(Task);
                    var message = this.Resource("Messages, SendAlarmTaskMessage");
                    var result = TaskService.SendTaskNotifications(message, (new List<Task>() { Task }).AsQueryable());

                    var failedNotifications = result.NotificationResults.Where(x => !x.IsSuccess);

                    if (failedNotifications.Any())
                    {
                        var failedMessage = new StringBuilder();

                        failedMessage.AppendFormat(
                            "Se han enviado {0} de {1} notificaciones. Ha fallado la notificación a los siguientes destinatarios: </ br>",
                            result.SuccesNotifications, result.NotificationResults.Count);

                        foreach (var taskNotificationResult in failedNotifications)
                        {
                            failedMessage.AppendFormat("{0}, ", taskNotificationResult.Recipient);
                        }

                        model.NotificationResults.Add(string.Format("{0} ({1}): {2}", Task.Name.SingleString, Task.SourceCode, failedMessage));
                        TempData[MessageType.Success] = string.Format("{0} ({1}): {2}", Task.Name.SingleString, Task.SourceCode, failedMessage);
                    }
                    else
                    {
                        model.NotificationResults.Add(string.Format("{0} ({1}): Se han enviado {2} notificaciones", Task.Name.SingleString, Task.SourceCode, result.SuccesNotifications));
                        TempData[MessageType.Success] = string.Format("{0} ({1}): Se han enviado {2} notificaciones", Task.Name.SingleString, Task.SourceCode, result.SuccesNotifications);
                    }

                }
            }
            else
            {
                TempData[MessageType.Warning] = "Debe seleccionar al menos un usuario";
            }
            return View("ReassignSupervisor", model);
        }


        [RequiresPermission("SuperviseMyRoles")]
        public ActionResult Reassign(TasksListViewModel model)
        {
           
            model.NotificationResults = new List<string>();
            model=AssignTaskOrAssignarTaskAdvanced(model);

            return View("Reassign", model);
        }
        [RequiresPermission("")]
        public ActionResult ReassignAdvanced(TasksListViewModel model)
        {

            model.NotificationResults = new List<string>();
            model.TaskAdvanced = GlobalSettings.Current.TaskMassAction.Split('|')[int.Parse(model.IndexTaskMass)];
            model = AssignTaskOrAssignarTaskAdvanced(model);
            return View("ReassignAdvanced", model);
              
        }
        public TasksListViewModel AssignTaskOrAssignarTaskAdvanced(TasksListViewModel model)
        {

            var newRoles = new List<Role>();
            var messages = string.Empty;
            var messagesGeneral = string.Empty;
            var messageformetadata = string.Empty;
            var messagefortransition = string.Empty;
           
            foreach (var organization in model.SelectedOrganizations)
            {
                var role = UserService.GetOrCreateHiddenRoleForOrganization(organization);
                newRoles.Add(role);
            }

            // Añadimos roles ocultos de los usuarios
            foreach (var user in model.SelectedUsers)
            {
                var role = UserService.GetOrCreateHiddenRoleForUser(user);
                newRoles.Add(role);
            }
            foreach (var rol in model.SelectedRoles)
            {
                newRoles.Add(rol);
            }
            var message = this.Resource("Messages, SendAlarmTaskMessage");

            foreach (var task in model.Items)
            {
                if (!string.IsNullOrEmpty(model.TaskAdvanced))
                {
                    try
                    {
                        var newAuditoria = string.Empty;
                        var RoleLinkMetada = model.TaskAdvanced.Split(',')[0];
                        var Transition = model.TaskAdvanced.Split(',')[1];
                        var Content = ContentService.GetContent(task.SourceId);
                        if (!string.IsNullOrEmpty(RoleLinkMetada))
                        {
                            try
                            {
                                if (newRoles.Any())
                                {
                                    var Field = CustomFieldService.GetField(RoleLinkMetada);
                                    if (Field.Type == FieldType.RoleLink)
                                    {
                                        var value = string.Empty;
                                        foreach (var user in model.SelectedUsers)
                                        {
                                            value = string.Concat(value, "u_" + user.Id + ",");
                                        }
                                        foreach (var rol in model.SelectedRoles)
                                        {
                                            value = string.Concat(value, "r_" + rol.Id + ",");
                                        }
                                        foreach (var org in model.SelectedOrganizations)
                                        {
                                            value = string.Concat(value, "o_" + org.Id + ",");
                                        }
                                        value = value.Trim(',');
                                        
                                        Content.SetFieldValue(Field, value);
                                        messageformetadata += string.Format("<img src='" + GetPath() + "Content/Images/approve.png'>{2}: Se ha realizado la modificacion correctamente para el contenido {0}--{1} ,Tarea: {3}<br>", Content.Code, Content.Name, RoleLinkMetada, task.Name.SingleString);
                                        newAuditoria += $"&lt;br&gt;{DateTime.Now.ToLocalTime()} ~ {HttpContext.User.Identity.Name}: Se ha realizado la modificacion correctamente para el contenido {Content.Code} ---- {Content.Name}, Tarea: {task.Name.SingleString}";
                                        
                                    }
                                    else
                                    {
                                        messageformetadata += string.Format("<img src='" + GetPath() + "Content/Images/error.png'>{0} :No corresponde  a un RoleLinkMetadata <br>", RoleLinkMetada);
                                    }
                                }
                                else
                                {
                                    TempData[MessageType.Warning] = "Debe seleccionar al menos un rol/usuario/organización";
                                }
                            }
                            catch (Exception e)
                            {
                                messageformetadata += string.Format("<img src='" + GetPath() + "Content/Images/error.png'>{3}: Se ha presentado un problema al modificar en {0}--{1}: {2}, Tarea: {4}<br>", Content.Code, Content.Name, e.Message, RoleLinkMetada, task.Name.SingleString);
                            }
                            //messages+=
                        }
                        if (!string.IsNullOrEmpty(Transition))
                        {
                            try
                            {

                                IPrincipal partner = new UserPrincipal(UserService.GetUser("partner"));
                                var result = WorkflowService.ExecuteGoForwardOrBacKToStateMasive(Content, Transition, partner, HttpContext.User.Identity.Name);
                                if (result.IsSuccess)
                                {
                                    messagefortransition += string.Format("<img src='" + GetPath() + "Content/Images/approve.png'>{2}: Se ha ejecutado correctamente para: {0}--{1}, Tarea: {3} <br>", Content.Code, Content.Name, Transition, task.Name.SingleString);
                                    newAuditoria += $"&lt;br&gt;{DateTime.Now.ToLocalTime()} ~ {HttpContext.User.Identity.Name}: Se ejecutará {Transition} para: {Content.Code}--{Content.Name}, Tarea: {task.Name.SingleString}";
                                }
                                else
                                {
                                    messagefortransition += string.Format("<img src='" + GetPath() + "Content/Images/error.png'>{2}: No se pudo ejecutar para: {0}--{1}, Tarea: {3} <br>", Content.Code, Content.Name, Transition, task.Name.SingleString);
                                    newAuditoria += $"&lt;br&gt;{DateTime.Now.ToLocalTime()} ~ {HttpContext.User.Identity.Name}: NO se pudo ejecutar {Transition} para: {Content.Code}--{Content.Name}, Tarea: {task.Name.SingleString}";
                                }
                            }
                            catch (Exception e)
                            {
                                messagefortransition += string.Format("<img src='" + GetPath() + "Content/Images/error.png'>{3}: Se ha presentado un problema al Ejecutar {0}--{1}: {2}, Tarea: {4} <br>", Content.Code, Content.Name, e.Message, Transition, task.Name.SingleString);
                            }
                        }

                        string auditorianEnd = task.AudiTask + newAuditoria;
                        task.AudiTask = auditorianEnd;
                        TaskService.SaveTask(task);
                    }
                    catch (Exception e)
                    {
                        messages += "Error en la reasignacion avanzada se presento el siguiente problema en la tarea " + task.Name.SingleString + ": " + e.Message + "<br>";
                    }
                }
                else
                {
                    try
                    {
                        if (newRoles.Any())
                        {
                            var oldRoles = task.Roles.Aggregate("", (current, rol) => current + (", " + rol.Name));
                            var newAuditoria = string.Format("{0}&lt;br&gt;{1} ~ {2}: La tarea fue reasignada desde los roles [{3}] al nuevo rol.",
                                                    task.AudiTask, DateTime.Now.ToLocalTime(), HttpContext.User.Identity.Name, (!string.IsNullOrEmpty(oldRoles)) ? oldRoles.Substring(2) : "");
                            task.AudiTask = newAuditoria;
                            task.Roles = newRoles.ToList();
                            TaskService.SaveTask(task);
                            messagesGeneral += string.Format("<img src='" + GetPath() + "Content/Images/approve.png'> Se ha reasignado correctamente, Tarea: {0} <br>", task.Name.SingleString);
                            if (model.Notify)
                            {
                                var result = TaskService.SendTaskNotifications(message, (new List<Task>() { task }).AsQueryable());
                                var failedNotifications = result.NotificationResults.Where(x => !x.IsSuccess);
                                if (failedNotifications.Any())
                                {
                                    var failedMessage = new StringBuilder();

                                    failedMessage.AppendFormat(
                                        "Se han enviado {0} de {1} notificaciones. Ha fallado la notificación a los siguientes destinatarios: </ br>",
                                        result.SuccesNotifications, result.NotificationResults.Count);

                                    foreach (var taskNotificationResult in failedNotifications)
                                    {
                                        failedMessage.AppendFormat("{0}, ", taskNotificationResult.Recipient);
                                    }
                                    model.NotificationResults.Add(string.Format("{0} ({1}): {2}", task.Name.SingleString, task.SourceCode, failedMessage));
                                }
                                else
                                {
                                    model.NotificationResults.Add(string.Format("{0} ({1}): Se han enviado {2} notificaciones", task.Name.SingleString, task.SourceCode, result.SuccesNotifications));
                                }
                            }
                        }
                        else
                        {
                            TempData[MessageType.Warning] = "Debe seleccionar al menos un rol/usuario/organización";
                        }
                    }
                    catch (Exception e)
                    {
                        messagesGeneral += string.Format("<img src='" + GetPath() + "Content/Images/error.png'>Error en la reasignacion se presento el siguiente problema en la tarea {0}:{1} <br>", task.Name.SingleString, e.Message);
                    }

                }

            }
            TempData[MessageType.Info] = (!string.IsNullOrEmpty(messageformetadata) ? "<b>Metadatos:</b><br>" + messageformetadata : messageformetadata) + (!string.IsNullOrEmpty(messagefortransition) ? "<b>Transiciones:</b><br>" + messagefortransition : messagefortransition) + messagesGeneral;
            return model;
        }
        [RequiresPermission("View")]
        public ActionResult Schedule(TasksListViewModel model)
        {
            //Se quita el bind para hacerlo manual y no cargar roles (Ya que no es necesario, si se necesitan estos filtros se activan)

            var filter = new TaskFilter
            {
                States = new Dictionary<string, string>
                {
                    {"AllStates", this.Resource("Workflow, AllStates")},
                    {"Pending", this.Resource("Workflow, Pending")},
                    {"Completed", this.Resource("Workflow, Resolved")},
                    {"Archived", this.Resource("Workflow, Archived")},
                    {"PendingNotArchived", this.Resource("Workflow, PendingNotArchived")},
                    {"PendingArchived", this.Resource("Workflow, PendingArchived")},
                    {"CompletedNotArchived", this.Resource("Workflow, ResolvedNotArchived")},
                    {"CompletedArchived", this.Resource("Workflow, ResolvedArchived")}
                },
                Categories = TaskService.FindAllCategories().ToList()
            };
            if (filter.Categories.Count > 0)
                filter.Categories = filter.Categories.OrderBy(x => x.Name).ToList();
            model.Filter = filter;

            model.PageInfo = new PageInfo
            {
                Title = this.Resource("Core, MySchedule"),
                Crumbs = new List<ListAction>
                {
                    new ListAction(this.Resource("Core, MySchedule"), "Schedule",
                                    new {Controller = "Tasks"})
                }
            };

            var categoriesForFilter = GetCategoriesForFilter(model.Filter);
            var joinCategoriesForFilter = string.Join(",", categoriesForFilter.ToArray());
            joinCategoriesForFilter = string.IsNullOrEmpty(joinCategoriesForFilter) ? string.Empty : "{ \"categories\": [ " + joinCategoriesForFilter + " ] }";
            model.CategoriesForFilter = joinCategoriesForFilter;

            return View("Schedule", model);
        }

        private List<string> GetCategoriesForFilter(IViewFilter<Task> filter)
        {
            var categoriesForFilter = new List<string>();
            foreach (var category in ((TaskFilter)filter).Categories)
            {
                categoriesForFilter.Add("{ \"code\": \"" + "cbcategory-" + category.Code.ToLowerInvariant() + "\", \"name\": \"" + category.Name.SingleString + "\" }");
            }
            categoriesForFilter.Add("{ \"code\": \"" + "cbcategory-_empty_" + "\", \"name\": \"" + this.Resource("Core, CategoryNotAsigned") + "\" }");

            return categoriesForFilter;
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public JsonResult ScheduleJson(string startDate, string endDate, string state)
        {
            var startDateTime = Convert.ToDateTime(startDate);
            var endDateTime = Convert.ToDateTime(endDate);

            if (startDateTime == endDateTime)
            {
                startDateTime = startDateTime.AddDays(-1);
                endDateTime = endDateTime.AddDays(1);
            }


            if (HttpContext.User == null)
            {
                return Json("");
            }

            Expression<Func<Task,bool>> filter = x => true;

            if (!string.IsNullOrWhiteSpace(state))
            {
                if (state.Contains("pending") || state.Contains("completed") || state.Contains("archived"))
                {
                    if (state.Contains("completed") && state.Contains("archived"))
                    {
                        if (state.Contains("pending"))
                        {
                            filter = x => x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime;
                        }
                        else
                        {
                            filter = x => x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime && (x.IsCompleted || x.IsArchived);
                        }
                    }
                    else
                    {
                        if (state.Contains("completed") /*not archived*/)
                        {
                            if (state.Contains("pending"))
                            {
                                filter = x => x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime && !x.IsArchived;
                            }
                            else
                            {
                                filter = x => x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime && x.IsCompleted;
                            }
                        }
                        else
                        {
                            if (state.Contains("archived") /*not completed*/)
                            {
                                if (state.Contains("pending"))
                                {
                                    filter = x => x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime && !x.IsCompleted;
                                }
                                else
                                {
                                    filter = x => x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime && x.IsArchived;
                                }
                            }
                            else
                            {
                                filter =
                                    x =>
                                        x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime &&
                                        (!x.IsCompleted && !x.IsArchived);
                            }
                        }
                    }
                }
            }
            else
            {
                filter = null;
            }

            var resultstring = "";
            if (filter != null)
            {
                IQueryOver<Task, Task> allTasks = null;
                if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
                {
                    allTasks =
                        TaskService.FindAllTasksQO()
                            .Where(filter);
                }
                else
                {
                    var user = UserService.GetUser(HttpContext.User.Identity.Name);
                    allTasks = TaskService.GetTasksQO(user).Where(filter);
                }

                int count = 0;

                int day = startDateTime.Day;

                var taskList = allTasks.List().OrderBy(x => x.ExpirationDate);
                if (allTasks != null)
                    foreach (var task in taskList)
                    {
                        if(count >= 4 && (task.ExpirationDate != null && task.ExpirationDate.Value != null) && task.ExpirationDate.Value.Day == day) 
                        {
                            continue;
                        }
                        else if (task.ExpirationDate.Value.Day == day)
                        {
                            count++;
                        }
                        else
                        {
                            day = task.ExpirationDate.Value.Day;
                            count = 0;
                            count++;
                        }

                        var icons = "";

                        //Iconos de alertas:
                        /*Expiration Img*/
                        if (task.ExpirationDate.HasValue && task.ExpirationDate < DateTime.Now)
                        {
                            icons = "<img title=\\\"" + this.Resource("Core, TaskExpired") + "\\\" src=\\\"" +
                                    Url.Content("~/Content/Images/alert.png") + "\\\" alt=\\\"" +
                                    this.Resource("Core, TaskExpired") +
                                    "\\\" height=\\\"8\\\" width=\\\"10\\\">";

                        }

                        if (task.ExpirationDate.HasValue && task.AlarmDate <= DateTime.Now &&
                            task.AlarmDate <= task.ExpirationDate)
                        {
                            if (!string.IsNullOrEmpty(icons))

                                icons += "<img title=\\\"" +
                                         this.Resource("Core, TaskExpirationAlarm",
                                             task.ExpirationDate.Value.ToLocalTime()) + "\\\" src=\\\"" +
                                         Url.Content("~/Content/Images/alarms.png") + "\\\" alt=\\\"" +
                                         this.Resource("Core, TaskExpirationAlarm",
                                             task.ExpirationDate.Value.ToLocalTime()) +
                                         "\\\" height=\\\"8\\\" width=\\\"10\\\">";
                        }

                        resultstring += "{" +
                                        string.Format(
                                            "\"id\": \"{0}\", \"title\": \"{1}\", {9}\"start\": \"{2}\", \"url\": \"{3}\", \"color\": \"{4}\", \"moreinfo\": \"{5}\", \"filter-priority\": \"{6}\", \"filter-category\": \"{7}\", \"filter-state\": \"{8}\"",
                                            task.Id, EscapeForJson(task.Name.SingleString + "~" + task.SourceName),
                                            (task.ExpirationDate != null && task.ExpirationDate.Value != null)
                                                ? task.ExpirationDate.Value.ToLocalTime().ToString("s")
                                                : "00:00:00", Url.Action("Show", "Tasks", new {Id = task.Id}),
                                            (task.IsCompleted)
                                                ? "rgb(26,201,26)"
                                                : (task.Priority == TaskPriority.High)
                                                    ? "rgb(255,119,51)"
                                                    : (task.Priority == TaskPriority.Normal)
                                                        ? /*"rgb(255,102,102)"*/"rgb(255, 255, 102)"
                                                        : "rgb(240,240,240)",
                                            TaskDataSheet(task), task.Priority.ToString().ToLowerInvariant(),
                                            (task.Category != null ? task.Category.Code.ToLowerInvariant() : ""),
                                            task.IsArchived ? "archived" : task.IsCompleted ? "completed" : "pending",
                                            !string.IsNullOrEmpty(icons) ? "\"icons\": \"" + icons + "\", " : "") + "},";
                    }
            }
            resultstring = "[" + (resultstring.Length > 0 ? resultstring.Substring(0, resultstring.Length - 1) : resultstring) + "]";

            return new JsonResult
            {
                MaxJsonLength = int.MaxValue,
                Data = resultstring
            };
        }

        [RequiresPermission("")]
        public ActionResult VewTaskByDay(string date, string state)
        {
            var dateTime = Convert.ToDateTime(date);

            DateTime startDateTime = dateTime;

            DateTime endDateTime = dateTime.AddHours(23).AddMinutes(59).AddSeconds(59);

            Expression<Func<Task, bool>> filter = x => true;

            if (!string.IsNullOrWhiteSpace(state))
            {
                if (state.Contains("pending") || state.Contains("completed") || state.Contains("archived"))
                {
                    if (state.Contains("completed") && state.Contains("archived"))
                    {
                        if (state.Contains("pending"))
                        {
                            filter = x => x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime;
                        }
                        else
                        {
                            filter = x => x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime && (x.IsCompleted || x.IsArchived);
                        }
                    }
                    else
                    {
                        if (state.Contains("completed") /*not archived*/)
                        {
                            if (state.Contains("pending"))
                            {
                                filter = x => x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime && !x.IsArchived;
                            }
                            else
                            {
                                filter = x => x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime && x.IsCompleted;
                            }
                        }
                        else
                        {
                            if (state.Contains("archived") /*not completed*/)
                            {
                                if (state.Contains("pending"))
                                {
                                    filter = x => x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime && !x.IsCompleted;
                                }
                                else
                                {
                                    filter = x => x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime && x.IsArchived;
                                }
                            }
                            else
                            {
                                filter =
                                    x =>
                                        x.ExpirationDate > startDateTime && x.ExpirationDate < endDateTime &&
                                        (!x.IsCompleted && !x.IsArchived);
                            }
                        }
                    }
                }
            }
            else
            {
                filter = null;
            }

            TasksListViewModel model = new TasksListViewModel();
            model.Items = new List<Task>();

            IList<Task> allTasks = new List<Task>();

            if (filter != null)
            {

                if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
                {
                    allTasks = TaskService.FindAllTasksQO().Where(filter).List();
                }
                else
                {
                    var user = UserService.GetUser(HttpContext.User.Identity.Name);
                    allTasks = TaskService.GetTasksQO(user).Where(filter).List();
                }
            }

            if (allTasks.Any())
            {
                model.Items = allTasks;
            }

            return View("VewTaskByDay", model);

        }

        private static string EscapeForJson(string s)
        {
            string quoted = System.Web.Helpers.Json.Encode(s);
            return quoted.Substring(1, quoted.Length - 2);
        }

        private string TaskDataSheet(Task task)
        {
            /*Source Link*/
            var sLink = this.Resource("Core, Unassigned");
            if (!string.IsNullOrEmpty(task.SourceCode))
            {
                var formatedName = string.Format("{0} ({1}{2})", EscapeForJson(task.SourceName), task.SourceCode, (!string.IsNullOrEmpty(task.VersionLabel) ? " v." + task.VersionLabel : ""));
                var area = (!string.IsNullOrEmpty(task.SourceArea)) ? task.SourceArea : "Document";
                sLink = "<a href=\\\"" + Url.Action("Show", task.SourceController, new { area, id = task.SourceId }) + "\\\">" + formatedName +
                        "</a>";
            }
            
            /*Expiration Img*/
            var expImg = "";
            if (task.ExpirationDate.HasValue && task.ExpirationDate < DateTime.Now)
            {
                expImg = "<img title=\\\"" + this.Resource("Core, TaskExpired") + "\\\" src=\\\"" + Url.Content("~/Content/Images/alert.png") + "\\\" alt=\\\"" + this.Resource("Core, TaskExpired") +
                         "\\\" height=\\\"6\\\" width=\\\"10\\\">";
            }

            /*Assigned roles*/
            var assignedRoles = "";
            if (task.Roles != null)
            {
                assignedRoles = task.Roles.Aggregate("<ul>", (current, role) => current + ("<li>" + role.Name + "</li>"));
                assignedRoles += "</ul>";
            }

            /*Resolved Task*/
            var resTask = this.Resource("Core, No");
            if (task.IsCompleted)
            {
                resTask = this.Resource("Core, Yes");
                if (task.CompletedTime.HasValue)
                {
                    resTask += " (" + task.CompletedTime.Value.ToLocalTime().ToString("g") + ")";
                }

                if (task.UserComplete != null)
                {
                    resTask += " " + task.UserComplete;
                }
            }

            /*Archived Task*/
            var archTask = this.Resource("Core, No");
            if (task.IsArchived)
            {
                archTask = this.Resource("Core, Yes");
                if (task.ArchivedTime.HasValue)
                {
                    archTask += " (" + task.ArchivedTime.Value.ToLocalTime().ToString("g") + ")";
                }

                if (task.UserArchive != null)
                {
                    archTask += " " + task.UserArchive;
                }
            }

            /*SelfArchived*/
            var selfArch = "";
            if (task.SelfArchivedState == TaskSelfArchive.Never)
            {
                selfArch = this.Resource("Workflow, Never");
            }
            else if(task.SelfArchivedState == TaskSelfArchive.OnChangeState || string.IsNullOrEmpty(task.SelfArchivedState))
            {
                selfArch = this.Resource("Workflow, OnChangeState");
            }
            else
            {
                selfArch = string.Format("{0}... {1}", this.Resource("Workflow, OnSpecificState"), this.Resource("Workflow, " + task.SelfArchivedState));
            }

            return string.Format("<table>" +
                    taskDataSheetTr(this.Resource("Core, Name"), EscapeForJson(task.Name.SingleString)) +
                    taskDataSheetTr(this.Resource("Core, Category"), (task.Category != null ? task.Category.Name.SingleString : this.Resource("Core, CategoryNotAsigned"))) +
                    taskDataSheetTr(this.Resource("Core, Priority"), this.Resource(string.Format("Core, {0}Priority", task.Priority))) +
                    taskDataSheetTr(this.Resource("Core, TaskExpirationDate"), task.ExpirationDate.Value.ToLocalTime() + expImg) +
                    taskDataSheetTr(this.Resource("Document, Source"), sLink) +
                    taskDataSheetTr(this.Resource("Core, AssignedTo"), assignedRoles) +
                    taskDataSheetTr(this.Resource("Core, DateCreated"), task.DateCreated.ToLocalTime().ToString("g")) +
                    taskDataSheetTr(this.Resource("Core, Resolved"), resTask) +
                    taskDataSheetTr(this.Resource("Workflow, Archived"), archTask) +
                    taskDataSheetTr(this.Resource("Workflow, SelfArchivedState"), selfArch) +
                    taskDataSheetTr(this.Resource("Core, TaskProgress"), task.IsArchived ? "100 %" : task.Progress) +
                    //taskDataSheetTr(this.Resource("Core, Observations"), task.Description.SingleString) +
                                 "</table>");
        }

        private string taskDataSheetTr(string column1, string column2)
        {
            return "<tr><td style=\\\"width:100px;\\\" class=\\\"tcolumna1\\\"><strong>" + column1 + ":</strong></td><td class=\\\"tcolumna2\\\"><strong>" + column2 + "</strong></td></tr>";
        }
        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetTaskRolesInfo(String id)
        {
            Guid guid;
            Guid.TryParse(id, out guid);
            var task = TaskService.GetTask(guid);
            var userList = new List<User>();
            var roleList = task.Roles.Where(x => !x.Hidden);
            var organizationList = new List<Organization>();

            if (task.Roles != null)
            {
                var hiddenRoles = task.Roles.Where(x => x.Hidden);

                foreach (var hiddenRole in hiddenRoles)
                {
                    // Cargamos los usuarios representados por roles ocultos
                    if (hiddenRole.Code.StartsWith("u"))
                    {
                        Guid idu;
                        Guid.TryParse(hiddenRole.Code.TrimStart('u'), out idu);

                        var user = UserService.GetUser(idu);

                        if (user != null && !userList.Contains(user))
                        {
                            userList.Add(user);
                        }
                    }

                    // Cargamos los usuarios representados por roles ocultos
                    if (hiddenRole.Code.StartsWith("o"))
                    {
                        Guid ido;
                        Guid.TryParse(hiddenRole.Code.TrimStart('o'), out ido);

                        var organization = UserService.GetOrganization(ido);

                        if (organization != null && !organizationList.Contains(organization))
                        {
                            organizationList.Add(organization);
                        }
                    }
                }
            }

            var result = "";
            if (task != null)
            {
                result = "<table><tbody>";
                const string formatdivs = "<tr><td style=\"heigth:100px;\" class=\"tcolumna1\"><strong>{0}</strong></td><td class=\"tcolumna2\"><strong>{1}</strong></td></tr>";
                if (roleList.Any())
                {
                    result += string.Format(formatdivs, this.Resource("core, Role") + ":", string.Join(",", roleList.Select(r => r.Name)));
                }

                if (userList.Where(x => !x.Hidden).Any())
                {
                    result += string.Format(formatdivs, this.Resource("core, Users") + ":", string.Join(",", userList.Select(u => u.Name)));
                }

                if (organizationList.Any())
                {
                    result += string.Format(formatdivs, this.Resource("core, Organizations") + ":", string.Join(",", organizationList.Select(o => o.Name)));
                }

                result += "</tbody></table>";
            }
            return Json(new { error = false, reason = result });
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ValidateTask(TaskFormViewModel model)
        {
            List<Role> rolesList = model.Item.IsCreatedTask(model.Id);
            bool isCreated = rolesList.Any();
            var message = rolesList.Any(x => x.RoleType.Name == "User") ? this.Resource("Messages, ItIsCreatedTaskByUsers", string.Join("; ", rolesList.Select(x => x.Name))) : this.Resource("Messages, ItIsCreatedTask");
            return Json(new { error = isCreated, reason = message });
        }

        /// <summary>
        /// Método para validar si el usuario (sin permiso de editar) es autor o destinatario de la tarea y la tarea tiene categoria "default".
        /// </summary>
        public bool validateException(Task item)
        {
            var canEditTask = AuthorizationService.CheckAccess(this.User, new[] { "Task_Edit" });

            var current = this.User.Identity.Name;

            var isCurrentTaskCreator = (!string.IsNullOrEmpty(current) && item != null && current == item.UserCreator);

            var isCurrentTaskRecipient = item.HasPermission(this.User); 



            var taskWithDefaultCategory = item.Category != null && item.Category.Code == "default";

            return !canEditTask && (isCurrentTaskCreator || isCurrentTaskRecipient) && taskWithDefaultCategory;
        }

        [RequiresPermission("View")]
        [AcceptVerbs("GET")]
        public ActionResult EditException(TaskFormViewModel model)
        {
            model.Item = this.LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Task), !string.IsNullOrEmpty(model.Code) ? model.Code : model.Id.ToString());
            }

            if (!validateException(model.Item))
            {
                TempData[MessageType.Error] = this.Resource("Messages, DeniedPermission");
                return this.RedirectToAction("Authorization", "Errors", new { area = string.Empty });
            }
            this.RouteData.Values["Exception"] = "true";

            this.ValidateRecycleBin(model.Item);

            this.CheckPermission(model.Item, ContentPermissionType.Edit);

            this.LoadFormModelData(model);

            model.RigthTabsActions = this.GetFormRightTabs(model);
            model.LeftTabsActions = this.GetFormLeftTabs(model);

            this.OnEdit(model);

            model.PageInfo = this.GetPageInfo(model);

            return View("Edit", model);
        }
        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult SaveException(TaskFormViewModel model)
        {
            Task item;

            if (model.IsNew())
            {
                TempData[MessageType.Error] = this.Resource("Messages, DeniedPermission");
                return this.RedirectToAction("Authorization", "Errors", new { area = string.Empty });
            }
            else
            {
                item = this.LoadItem(model);
                if (!validateException(item))
                {
                    TempData[MessageType.Error] = this.Resource("Messages, DeniedPermission");
                    return this.RedirectToAction("Authorization", "Errors", new { area = string.Empty });
                }

                var result = this.ValidateLastUpdate(model, item);

                if (!result)
                {
                    TempData[MessageType.Error] = this.Resource("Messages, WasModified");

                    model.Item = item;
                    return EditException(model);

                }
            }

            model.Validate(this);

            var friendlyItem = item as IHasFriendlyUrl;

            if (friendlyItem != null)
            {
                model.ValidateFriendlyUrl(this, item);
            }

            var errormessage = "";

            if (ModelState.IsValid)
            {
                try
                {
                    model.UpdateItem(item);

                    this.OnSave(model, item);

                    if (!TempData.Any())
                    {
                        TempData[MessageType.Success] = model.IsNew()
                                              ? this.Resource("Messages, NewOK")
                                              : this.Resource("Messages, EditOK");
                    }

                    model.Item = item;

                    if (!string.IsNullOrEmpty(model.ActionToRedirect))
                    {
                        return Redirect(model.ActionToRedirect);
                    }

                    return RedirectToAction("Edit", model.GetFormRouteValues());
                }
                catch (InvalidContentCodeGenerationException e)
                {
                    errormessage = e.Message;
                }
            }

            //agregamos los errores de la lista
            if (this.ModelState.Any())
            {
                foreach (var state in this.ModelState.Where(x => x.Value.Errors.Any()))
                {
                    foreach (var error in state.Value.Errors)
                    {
                        errormessage = errormessage + "<br>" + error.ErrorMessage;
                    }
                }
            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas") + (string.IsNullOrWhiteSpace(errormessage) ? "" : " : " + errormessage);

            this.LoadFormModelData(model);

            model.PageInfo = this.GetPageInfo(model);
            model.RigthTabsActions = this.GetFormRightTabs(model);
            model.LeftTabsActions = this.GetFormLeftTabs(model);

            return View("Edit", model);
        }
        public string GetPath()
        {
            var url = HttpContext.Request.Url.AbsoluteUri.Split('/')[3];
            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? "/": string.Format("/{0}/", url);

            return showPath;
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult PopupAddObservation(TaskFormViewModel model)
        {
            model.Item = this.LoadItem(model);

            if(model.ActionToRedirect.ToLower().Contains("archive"))
            {
                model.NextState = "IsArchived";
            }
            else
            {
                model.NextState = "Pending";
            }

            return View("PopupAddObservation", model);
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult AddObservation(Guid id, string observation ,string redirect)
        {
            var task = TaskService.GetTask(id);

            string allDescription;

            if (string.IsNullOrEmpty(observation))
            {
                allDescription = task.Description.SingleString.ToString();
            }
            else
            {
                allDescription = (!string.IsNullOrEmpty(task.Description.SingleString)
                                      ? string.Format("{0}&lt;br&gt;{1} ~ {2}: {3}", task.Description.SingleString,
                                                      DateTime.Now.ToLocalTime(), HttpContext.User.Identity.Name, observation)

                                      : string.Format("{0} ~ {1}: {2}", DateTime.Now.ToLocalTime(), HttpContext.User.Identity.Name,
                                                      observation));
            }

            task.Description = new CultureString(CultureInfo.CurrentCulture.Name, allDescription);

            TaskService.SaveTask(task);

            return this.Redirect(redirect);
        }

        public static List<SelectListItem> KeywordsList()
        {
            List<SelectListItem> keyword = new List<SelectListItem>();

            keyword.Add(new SelectListItem { Value = "0", Text = "Todos" });
            keyword.Add(new SelectListItem { Value = "1", Text = "Alguno" });

            return keyword;

        }
    }
}
