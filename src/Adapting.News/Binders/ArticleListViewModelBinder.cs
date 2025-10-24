namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class ArticleListViewModelBinder : IFilteredModelBinder
    {
        public INewsService NewsService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ArticleListViewModel ?? new ArticleListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => NewsService.GetArticle(x));

            model.Render = helper.BindBool("render");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ArticleListViewModel));
        }
    }
}
