namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class ArticleRelationListViewModelBinder : IFilteredModelBinder
    {
        public INewsService NewsService { get; set; }
        public IContentService ContentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ArticleRelationListViewModel ?? new ArticleRelationListViewModel();
            
            model.Transition = helper.BindText("transition");

            model.Items = helper.BindIdList("Ids_Check", x => ContentService.GetContentRelation(x));

            model.Item = helper.BindEntityByGuidOrString("itemId", x => NewsService.GetArticle(x), x => NewsService.GetArticle(x));

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ArticleRelationListViewModel));
        }
    }
}
