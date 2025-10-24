namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Web.Binding;
    using Models.Contents;
    using Common.Util;

    public class SchemaFormViewModelBinder : IFilteredModelBinder
    {
        public ICustomFieldService CustomFieldService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as SchemaFormViewModel ?? new SchemaFormViewModel();

            model.Item = new Schema();

            model.Id = helper.BindInt("id");
            
            model.ActionToRedirect = helper.BindText("actionToRedirect");
            
            model.Item.Name = helper.BindCultureString("name");

            model.Item.Code = helper.BindText("code").SanitizeUrlParam();
            
            model.Item.Description = helper.BindText("description");

            model.Item.Hidden = helper.BindBool("hidden");
            model.Item.ShowInForm = helper.BindBool("showInForm");

            model.Item.Entity = helper.BindText("hEntity");

            model.EntityName = helper.BindText("entity");

            model.Item.IsProtected = helper.BindBool("isProtected");

            model.Item.NumbersColumns = helper.BindText("NumbersColumns");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(SchemaFormViewModel));
        }
    }
}
