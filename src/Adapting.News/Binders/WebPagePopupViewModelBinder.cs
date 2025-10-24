namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class WebPagePopupViewModelBinder : IFilteredModelBinder
    {
        public IWebManagerService WebManagerService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as WebPagePopupViewModel ?? new WebPagePopupViewModel();

            model.SelectedIds = helper.BindText("selectedIds");
            model.WebPage = helper.BindEntityByGuid("selectedWebPage", x=>WebManagerService.GetWebPage(x));


            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WebPagePopupViewModel));
        }
    }
}
