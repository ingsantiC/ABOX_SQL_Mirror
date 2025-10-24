namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Tasks;
    using Core.Web.Binding;
    using Models;

    public class TaskCategoriesFormViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as TaskCategoriesFormViewModel ?? new TaskCategoriesFormViewModel();

            model.Item = new TaskCategory();

            model.Id = helper.BindGuid("id");

            model.Item.Name = helper.BindCultureString("name");

            model.Item.Code = helper.BindText("code");

            model.Item.Description = helper.BindCultureString("description");

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (TaskCategoriesFormViewModel));
        }
    }
}
