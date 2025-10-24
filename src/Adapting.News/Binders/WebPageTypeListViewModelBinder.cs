namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Web.Binding;
    using Adapting.News.Models;
    using Adapting.News.Services;

    public class WebPageTypeListViewModelBinder : IFilteredModelBinder
    {
        public IWebManagerService WebManagerService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as WebPageTypeListViewModel ?? new WebPageTypeListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => WebManagerService.GetWebPageType(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WebPageTypeListViewModel));
        }
    }
}
