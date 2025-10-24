namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class ArticleTypeListViewModelBinder : IFilteredModelBinder
    {
        public INewsService NewsService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ArticleTypeListViewModel ?? new ArticleTypeListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => NewsService.GetArticleType(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ArticleTypeListViewModel));
        }
    }
}
