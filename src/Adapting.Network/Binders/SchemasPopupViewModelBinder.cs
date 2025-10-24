namespace Adapting.Network.Binders
{
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Core.Web.Binding;
    using System;
    using Adapting.Network.Models.Contents;
    using Common.Util;
    using Core.Metadata;

    public class SchemasPopupViewModelBinder : IFilteredModelBinder
    {
        public ICustomFieldService CustomFieldService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (SchemasPopupViewModel));
        }
  
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as SchemasPopupViewModel ?? new SchemasPopupViewModel();

            model.SelectedSchemas = helper.BindIdList("selectedIds", x => CustomFieldService.GetSchema(x));
            model.Entity = helper.BindText("entity");
            model.AllSchemas = CustomFieldService.FindSchemasByEntityName(model.Entity);
            model.EntityTypeId = helper.BindText("entityTypeId");
            model.SelectedIds = helper.BindText("selectedIds");
            model.SinglePopup = helper.BindBool("singlePopup");

            return model;
        }
    }
}
