namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Contents;
    using Adapting.Core.Web.Binding;
    using Adapting.News.Models;
    using Adapting.News.Services;

    public class WebPageRelationListViewModelBinder : IFilteredModelBinder
    {
        public IWebManagerService WebManagerService { get; set; }
        public IContentService ContentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as WebPageRelationListViewModel ?? new WebPageRelationListViewModel();

            model.Transition = helper.BindText("transition");

            model.Items = helper.BindIdList("Ids_Check", x => ContentService.GetContentRelation(x));

            model.Item = helper.BindEntityByGuidOrString("itemId", x => WebManagerService.GetWebPage(x), x => WebManagerService.GetWebPage(x));

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WebPageRelationListViewModel));
        }
    }
}
