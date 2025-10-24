namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Web.Binding;
    using Adapting.News.Models;
    using Adapting.News.Services;

    public class WebPageWorkflowFormViewModelBinder : IFilteredModelBinder
    {
        public IWebManagerService WebManagerService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as WebPageWorkflowFormViewModel ?? new WebPageWorkflowFormViewModel();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.WebPageCode = helper.BindText("id");
            }

            model.Transition = helper.BindText("transition");

            model.Item = helper.BindEntityByGuidOrString("itemId", x => WebManagerService.GetWebPage(x), x => WebManagerService.GetWebPage(x));

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WebPageWorkflowFormViewModel));
        }
    }
}
