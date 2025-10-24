using Adapting.Core.Membership;

namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Tasks;
    using Core.Web.Binding;
    using Core.Web.Models.Tasks;

    public class TaskListViewModelBinder : IFilteredModelBinder
    {
        public ITaskService TaskService { get; set; }
        public IUserService UserService { get; set; }

        public IKeywordNetworkService KeywordNetworkService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(TasksListViewModel));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as TasksListViewModel ?? new TasksListViewModel();

            

            var tareas = helper.BindText("ids_check");
            if (!string.IsNullOrEmpty(tareas))
            {
                model.Items = helper.BindGuidList("ids_check", x => TaskService.GetTask(x));
                model.SelectedTaskCodes = tareas;
            }
            else
            {
                model.SelectedTaskCodes = helper.BindText("SelectedTaskCodes");
                model.Items = helper.BindGuidList("SelectedTaskCodes", x => TaskService.GetTask(x));
            }

            model.SelectedUsers = helper.BindGuidList("hUsers", x => UserService.GetUser(x));

            model.SelectedRoles = helper.BindGuidList("hRoles", x => UserService.GetRole(x));

            model.SelectedOrganizations = helper.BindGuidList("hOrganizations", x => UserService.GetOrganization(x));

            model.Notify = helper.BindBool("notify");

            model.ShowAll = helper.BindBool("showAll");

            model.Supervise = helper.BindBool("supervise");

            model.State = helper.BindText("state");

            model.SuffixOfTransition = helper.BindText("suffixOfTransition");
            model.IndexTaskMass = helper.BindText("IndexTaskMass");

            model.CaptureUrl = helper.BindBool("CaptureUrl");

            model.SkipCurrentUser = helper.BindBool("SkipCurrentUser");

            model.UrlBack = helper.BindText("UrlBack");

            model.Keywords = helper.BindGuidList("keywords", x => KeywordNetworkService.GetKeyword(x));

            model.DeleteKeywordsTask = helper.BindBool("DeleteKeywordsTask");

            if (!model.CaptureUrl)
            {
                var url = controllerContext?.HttpContext?.Request?.UrlReferrer != null ? controllerContext?.HttpContext?.Request?.UrlReferrer.ToString() : "";
                if (url != null)
                {
                    model.UrlBack = url;
                    model.CaptureUrl = true;
                }
                
            }
            


            return model;
        }        
    }
}
