namespace Adapting.Network.Binders.Search
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Core.Search;
    using Models.Search;

    public class SavedSearchCategoriesFormViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as SavedSearchCategoriesFormViewModel ?? new SavedSearchCategoriesFormViewModel();

            model.Item = new SavedSearchCategory();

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
            return modelType.IsAssignableFrom(typeof (SavedSearchCategoriesFormViewModel));
        }
    }
}
