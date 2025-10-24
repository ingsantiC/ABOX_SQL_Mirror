namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class WebPageListViewModelBinder : IFilteredModelBinder
    {
        public IWebManagerService WebManagerService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as WebPageListViewModel ?? new WebPageListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => WebManagerService.GetWebPage(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WebPageListViewModel));
        }
    }
}
