namespace Adapting.News.Binders
{
    using System;
    using System.Web;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Binding;
    using Core.Workflow;
    using Models;
    using Services;
    using Workflow;

    public class ArticleAnnexListViewModelBinder : IFilteredModelBinder
    {
        public INewsService NewsService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public INewsSettings NewsSettings { get; set; }
        public IContentService ContentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ArticleAnnexListViewModel ?? new ArticleAnnexListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x=> ContentService.GetAnnex(x));

            model.Article = helper.BindEntityByGuidOrString("itemId", x => NewsService.GetArticle(x),
                                                         x => NewsService.GetArticle(x));

            // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
            var result = helper.BindText("transition");

            if (NewsSettings.HasArticleWorkflow && result != null)
            {
                var workflowContext = new NewsWorkflowContext(model.Article, HttpContext.Current.User);

                model.TransitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result, model.Article, workflowContext);
            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ArticleAnnexListViewModel));
        }

    }
}
