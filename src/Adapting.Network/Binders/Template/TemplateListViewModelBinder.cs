namespace Adapting.Network.Binders.Template
{
    using System;
    using System.Web.Mvc;
    using Core.Template;
    using Core.Web.Binding;
    using Models.Template;

    public class TemplateListViewModelBinder : IFilteredModelBinder
    {
        public ITemplateService TemplateService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as TemplateListViewModel ?? new TemplateListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => TemplateService.GetTemplate(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(TemplateListViewModel));
        }
    }
}
