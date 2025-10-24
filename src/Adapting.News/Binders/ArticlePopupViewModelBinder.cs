namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class ArticlePopupViewModelBinder : IFilteredModelBinder
    {
        public INewsService NewsService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as ArticlePopupViewModel ?? new ArticlePopupViewModel();

            model.SelectedIds = helper.BindText("selectedIds");

            model.CurrentArticle = helper.BindEntityByGuid("selectedArticle", x => NewsService.GetArticle(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ArticlePopupViewModel));
        }
    }
}
