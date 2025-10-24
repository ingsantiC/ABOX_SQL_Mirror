namespace Adapting.News.Binders
{
    using System.Web;
    using System.Web.Mvc;
    using Adapting.Core.Contents;
    using Adapting.Core.Web.Binding;
    using Adapting.Core.Workflow;
    using Adapting.News.Models;
    using Adapting.News.Services;
    using Adapting.News.Workflow;
    using System;

    public class WebPageAnnexListViewModelBinder: IFilteredModelBinder
    {
        public IWebManagerService WebManagerService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public INewsSettings NewsSettings { get; set; }
        public IContentService ContentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as WebPageAnnexListViewModel ?? new WebPageAnnexListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => ContentService.GetAnnex(x));

            model.WebPage = helper.BindEntityByGuidOrString("itemId", x => WebManagerService.GetWebPage(x), x => WebManagerService.GetWebPage(x));

            // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
            var result = helper.BindText("transition");

            if (NewsSettings.HasArticleWorkflow && result != null)
            {
                var workflowContext = new WebPageWorkflowContext(model.WebPage, HttpContext.Current.User);

                model.TransitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result, model.WebPage, workflowContext);
            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WebPageAnnexListViewModel));
        }
    }
}
