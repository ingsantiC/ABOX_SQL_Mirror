namespace Adapting.News.Models
{
    using System;
    using System.Collections.Generic;
    using Core.Application;
    using Core.Web.Models;
    using Domain;
    using Adapting.Core.Workflow;

    public class ArticleWorkflowFormViewModel : FormViewModel<Article, Guid>
    {
        public override bool IsNew()
        {
            return false;
        }

        public override void UpdateItem(Article item)
        {
            
        }

        public string ArticleCode { get; set; }

    
        /// <summary>
        /// Obtiene o establece los estados por los que ha pasado el item
        /// </summary>
        public IList<WorkflowLog> WorkflowLogs { get; set; }

        /// <summary>
        /// Obtiene o estable las transiciones disponibles a partir del estado actual de la noticia
        /// </summary>
        public IList<RelatedAction> AvailableWorkflowActions { get; set; }

        /// <summary>
        /// Nombre del workflow actual que aplica a la noticia (propio o heredado)
        /// </summary>
        public string WorkflowName { get; set; }

        public Workflow Workflow { get; set; }


        /// <summary>
        /// Nombre de la transición
        /// </summary>
        public string Transition { get; set; }
    }
    
}
