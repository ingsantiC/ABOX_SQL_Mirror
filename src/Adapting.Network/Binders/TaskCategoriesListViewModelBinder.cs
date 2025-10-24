namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Tasks;
    using Adapting.Core.Web.Binding;
    using Adapting.Network.Models;

    public class TaskCategoriesListViewModelBinder : IFilteredModelBinder
    {
        public ITaskService TaskService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as TaskCategoriesListViewModel ?? new TaskCategoriesListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => TaskService.GetCategory(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(TaskCategoriesListViewModel));
        }
    }
}
