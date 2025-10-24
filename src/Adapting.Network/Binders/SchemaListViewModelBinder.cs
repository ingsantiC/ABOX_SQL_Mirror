using Adapting.Core.Metadata;

namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models.Contents;

    public class SchemaListViewModelBinder: IFilteredModelBinder 
    {
        public ICustomFieldService CustomFieldService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as SchemaListViewModel ?? new SchemaListViewModel();

            model.EntityName = helper.BindText("entity");
            model.Id = helper.BindInt("id");

            model.Items = helper.BindIdList("Ids_Check", x => CustomFieldService.GetSchema(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(SchemaListViewModel));

        }
    }
}
