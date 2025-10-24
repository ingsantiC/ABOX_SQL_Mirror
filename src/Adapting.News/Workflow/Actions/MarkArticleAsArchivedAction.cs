namespace Adapting.News.Workflow.Actions
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    /// <summary>
    /// Marca una noticia como archivada
    /// </summary>
    [Export(typeof(IWorkflowAction))]
    public class MarkArticleAsArchivedAction : IWorkflowAction
    {
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> methodParams)
        {
            var newsContext = context is NewsWorkflowContext ? context as NewsWorkflowContext : context;

            if (newsContext != null)
            {
                var newsService = ServiceLocator.Current.GetInstance<INewsService>();

                var article = newsContext.Content as Article;

                if (article != null)
                {
                    article.IsArchived = true;

                    newsService.SaveArticle(article,false);

                    return new WorkflowResult(true);
                }
            }

            return new WorkflowResult(false, "La noticia especificada no es válida.");
        }

        /// <summary>
        /// Valida que la acción del xml esta bien definida
        /// Estructura:
        /// <code>
        ///     <action type="MarkDocumentAsArchived" />
        /// </code>
        /// </summary>
        /// <returns></returns>
        public WorkflowResult Validate(WorkflowAction action)
        {
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Marca una noticia como archivada";
        }

        public string GetDisplayName()
        {
            return "Archivar noticia";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
