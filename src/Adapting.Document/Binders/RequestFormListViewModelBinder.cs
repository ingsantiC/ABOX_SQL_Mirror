namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class RequestFormListViewModelBinder : IFilteredModelBinder
    {

        public IRequestFormService RequestFormService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(RequestFormListViewModel));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as RequestFormListViewModel ?? new RequestFormListViewModel();

            model.Items = helper.BindGuidList("ids_check", x => RequestFormService.GetRequestForm(x));

            return model;
        }
    }
}
