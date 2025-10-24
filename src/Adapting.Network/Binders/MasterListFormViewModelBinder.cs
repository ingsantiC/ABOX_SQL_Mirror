namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Web.Binding;
    using Models.Contents;

    public class MasterListFormViewModelBinder : IFilteredModelBinder
    {
        public ICustomFieldService CustomFieldService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as MasterListFormViewModel ?? new MasterListFormViewModel();

            model.Item = new MasterList();

            model.Id = helper.BindGuid("id");

            model.Item.Name = helper.BindText("name");
            model.Item.Code = helper.BindText("code");

            model.Item.IsProtected = helper.BindBool("isProtected");

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MasterListFormViewModel));
        }
    }
}
