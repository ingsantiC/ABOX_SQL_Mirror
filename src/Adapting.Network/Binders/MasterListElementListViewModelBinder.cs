namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Web.Binding;
    using Models.Contents;

    public class MasterListElementListViewModelBinder : IFilteredModelBinder
    {
        public ICustomFieldService CustomFieldService { get; set; }

        public  object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as MasterListElementListViewModel ?? new MasterListElementListViewModel();

            model.MasterList = helper.BindEntityByGuidOrString("masterListId", x => CustomFieldService.GetMasterList(x), x => CustomFieldService.GetMasterList(x));
            model.id = helper.BindInt("id");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(MasterListElementListViewModel));
        }
    }
}
