namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Network.Services;
    using Core.Membership;
    using Core.Tasks;
    using Core.Web.Binding;
    using Core.Web.Models.Tasks;

    public class TaskFormViewModelBinder : IFilteredModelBinder
    {
        public ITaskService TaskService { get; set; }
        public IKeywordNetworkService keywordNetworkService { get; set; }
        public IUserService UserService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as TaskFormViewModel ?? new TaskFormViewModel();

            model.Item = new Task();

            model.Id = helper.BindGuid("id");

            model.Item.Name = helper.BindCultureString("name");

            TaskPriority priority;

            try
            {
                priority = (TaskPriority)Enum.Parse(typeof(TaskPriority), helper.BindText("priority"));
            }
            catch (Exception)
            {
                priority = TaskPriority.Normal;
            }

            model.ComeFrom = helper.BindText("comeFrom");

            model.Item.Priority = priority;
            model.Item.ExpirationDate = helper.BindNullableDateTime("expirationDate");
            model.Item.AlarmDate = helper.BindNullableDateTime("alarmDate");
            model.Item.SourceCode = helper.BindText("sourceCode");
            model.Item.SourceId = helper.BindGuid("sourceId");
            model.Item.WorkflowId = helper.BindGuid("workflowId");
            model.Item.SourceController = helper.BindText("sourceController");
            model.Item.SourceArea = helper.BindText("sourceArea");
            model.Item.Roles = helper.BindGuidList("roles", x => UserService.GetRole(x));
            model.Item.IsArchived = helper.BindBool("isArchived");
            model.Item.IsCompleted = helper.BindBool("isCompleted");
            model.Item.Progress = helper.BindText("progress");
            model.Item.VersionLabel = helper.BindText("versionLabel");
            model.Item.Keywords = helper.BindGuidList("keywords", x => keywordNetworkService.GetKeyword(x));


            model.Item.Link = helper.BindText("link");

            model.Item.SelfArchivedState = helper.BindText("selfArchivedOption");

            if (model.Item.SelfArchivedState != TaskSelfArchive.Never && model.Item.SelfArchivedState != TaskSelfArchive.OnChangeState)
            {
                model.Item.SelfArchivedState = helper.BindText("selfArchivedStates");
            }            

            model.Item.Category = helper.BindEntityByGuid("category", x => TaskService.GetCategory(x));

            IValueProvider valueProvider = controllerContext.Controller.ValueProvider;
            ValueProviderResult descriptionValueProviderResult = valueProvider.GetValue("description");

            if (descriptionValueProviderResult == null || string.IsNullOrEmpty(descriptionValueProviderResult.AttemptedValue))
            {
                model.DescriptionToAdd = string.Empty;
            }
            else
            {
                model.DescriptionToAdd = descriptionValueProviderResult.AttemptedValue.Replace("\r\n", "<br>");
            }

            ValueProviderResult readOnlyDescriptionValueProviderResult = valueProvider.GetValue("readOnlyDescription");

            if (readOnlyDescriptionValueProviderResult == null || string.IsNullOrEmpty(readOnlyDescriptionValueProviderResult.AttemptedValue))
            {
                model.LoadedDescription = string.Empty;
            }
            else
            {
                model.LoadedDescription = readOnlyDescriptionValueProviderResult.AttemptedValue.Replace("\r\n", "<br>");
            }

            model.Organizations = helper.BindGuidList("hOrganizations", x => UserService.GetOrganization(x));

            // Añadimos roles ocultos de las organizaciones
            foreach (var organization in model.Organizations)
            {
                var role = UserService.GetOrCreateHiddenRoleForOrganization(organization);

                model.Item.Roles.Add(role);
            }

            model.Users = helper.BindGuidList("hUsers", x => UserService.GetUser(x));
            model.UsersSupervisor = helper.BindGuidList("hUsersp", x => UserService.GetUser(x));
            // Añadimos roles ocultos de los usuarios
            foreach (var user in model.Users)
            {
                var role = UserService.GetOrCreateHiddenRoleForUser(user);

                model.Item.Roles.Add(role);
            }

            model.ShowAll = helper.BindBool("showAll");
            model.ActionToRedirect = helper.BindHtmlText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            model.SuffixOfTransition = helper.BindText("suffixOfTransition");

            model.AssignPermission = helper.BindBool("assignPermission");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(TaskFormViewModel));
        }
    }
}
