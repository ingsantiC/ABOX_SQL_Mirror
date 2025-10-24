namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Models.Contents;

    public class MasterListElementFormViewModelBinder : IFilteredModelBinder
    {
        public ICustomFieldService CustomFieldService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as MasterListElementFormViewModel ?? new MasterListElementFormViewModel();

            model.Id = helper.BindInt("id");

            model.MasterListId = helper.BindText("masterListId");

            model.Cultures = GlobalSettings.Current.AvailableCultures;

            model.Item= new MasterListElement();

            model.Item.Value = helper.BindCultureString("value");

            model.Item.Description = helper.BindCultureString("description");

            model.Item.Code = helper.BindText("code");

            model.Item.ChildList = helper.BindEntityByGuid("asociatedList", x => CustomFieldService.GetMasterList(x));

            model.Item.MasterList = helper.BindEntityByGuid("masterListId", x => CustomFieldService.GetMasterList(x));

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            model.Item.IsInactive = helper.BindBool("isInactive");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MasterListElementFormViewModel));
        }
    }
}
