namespace Adapting.News.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class ArticleWorkflowFormViewModelBinder : IFilteredModelBinder
    {
        public INewsService NewsService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ArticleWorkflowFormViewModel ?? new ArticleWorkflowFormViewModel();

            model.Id = helper.BindGuid("id");

            if (model.Id==Guid.Empty)
            {
                model.ArticleCode = helper.BindText("id");
            }

            model.Transition = helper.BindText("transition");

            model.Item = helper.BindEntityByGuidOrString("itemId", x => NewsService.GetArticle(x), x => NewsService.GetArticle(x));

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ArticleWorkflowFormViewModel));
        }
    }
}
