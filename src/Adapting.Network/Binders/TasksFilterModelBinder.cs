namespace Adapting.Network.Binders
{
    using System;
    using System.IO;
    using System.Web;
    using System.Web.Mvc;
    using Adapting.Common.Exceptions;
    using Adapting.Core.Web.Extensions;
    using Core.Membership;
    using Core.Portal;
    using Core.Tasks;
    using Core.Web.Binding;
    using Core.Web.Models.Tasks;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;

    public class TasksFilterModelBinder : IFilteredModelBinder
    {
        public IUserService UserService { get; set; }

        public ITaskService TaskService { get; set; }

        public ISiteService SiteService { get; set; }
        public IKeywordNetworkService KeywordNetworkService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(TaskFilter));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(TaskFilter).Name;

            var filter = bindingContext.Model as TaskFilter ?? new TaskFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<TaskFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;                
                filter.Role = sessionFilter.Role;
                filter.Organization = sessionFilter.Organization;
                filter.User = sessionFilter.User;
                filter.Author = sessionFilter.Author;
                filter.Supervisor = sessionFilter.Supervisor;
                filter.ShowAll = sessionFilter.ShowAll;
                filter.Supervise = sessionFilter.Supervise;
                filter.CurrentCategory = sessionFilter.CurrentCategory;
                filter.CurrentState = sessionFilter.CurrentState;
                filter.SelectedRoleType = sessionFilter.SelectedRoleType;
                filter.SourceFilterString = sessionFilter.SourceFilterString;
                filter.FolderSourceFilterString = sessionFilter.FolderSourceFilterString;
                filter.SourceId = sessionFilter.SourceId;
                filter.IncludeUsers = sessionFilter.IncludeUsers;
                filter.MaximumCreationDate = sessionFilter.MaximumCreationDate;
                filter.MinimumCreationDate = sessionFilter.MinimumCreationDate;
                filter.KeywordSearchTask = sessionFilter.KeywordSearchTask;
                filter.Keywords = sessionFilter.Keywords;
                filter.SkipCurrentUser = sessionFilter.SkipCurrentUser;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            
            filter.IsExpired = helper.BindBool("isExpired");

            filter.Role = helper.BindEntityByGuid("role", x => UserService.GetRole(x));

            filter.Organization = helper.BindEntityByGuid("organization", x => UserService.GetOrganization(x));

            filter.User = helper.BindEntityByGuid("hUsers", x => UserService.GetUser(x));

            var rawAuthor = helper.BindText("author");
            if(!string.IsNullOrEmpty(rawAuthor))
            {
                Guid guid;
                filter.Author = Guid.TryParse(rawAuthor, out guid) ? UserService.GetUser(guid) : UserService.GetUser(rawAuthor);
            }
            var rawsupervisor = helper.BindText("supervisor");
            if (!string.IsNullOrEmpty(rawsupervisor))
            {
                Guid guid;
                filter.Supervisor = Guid.TryParse(rawsupervisor, out guid) ? UserService.GetUser(guid) : UserService.GetUser(rawsupervisor);
            }
            filter.CurrentCategory = helper.BindEntityByGuidOrString("category", x => TaskService.GetCategory(x), x => TaskService.GetCategory(x));

            filter.SelectedRoleType = helper.BindEnum<SelectedRoleType>("selectedRoleType");

            TaskState state;

            try
            {
                var stateTask = helper.BindText("state");
                if (stateTask.Contains("when") || stateTask.Contains("+") || stateTask.Contains("end") || stateTask.Contains("random"))
                {
                    var helperResource = GetNewHtmlHelper(controllerContext);
                    throw new UnauthorizedContentException(helperResource.Resource("Messages, UnauthorizedContent"));
                }

                state = (TaskState)Enum.Parse(typeof(TaskState), helper.BindText("state"));
            }
            catch (Exception)
            {
                state = TaskState.Pending;
            }

            filter.CurrentState = state;

            filter.ShowAll = helper.BindBool("showAll");

            filter.Supervise = helper.BindBool("supervise");

            filter.SourceFilterString = helper.BindText("sourceFilterString");

            filter.FolderSourceFilterString = helper.BindText("folderSourceFilterString");

            filter.SourceId = helper.BindGuid("sourceId");

            filter.IncludeUsers = helper.BindBool("includeUsers");

            filter.MinimumCreationDate = helper.BindNullableDateTime("minimumCreationDate");
            filter.MaximumCreationDate = helper.BindNullableDateTime("maximumCreationDate");
            filter.KeywordSearchTask = helper.BindText("KeywordsList");
            filter.Keywords = helper.BindGuidList("keywords", x => KeywordNetworkService.GetKeyword(x));
            filter.SkipCurrentUser = helper.BindBool("SkipCurrentUser");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        private HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }
    }
}
