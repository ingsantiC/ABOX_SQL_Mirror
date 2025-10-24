namespace Adapting.News.Models
{
    using System.Collections.Generic;
    using Adapting.Core.Application;
    using Adapting.Core.Web.Models;
    using Adapting.News.Domain;
    using System;
    using Adapting.Core.Workflow;

    public class WebPageWorkflowFormViewModel : FormViewModel<WebPage, Guid>
    {
        public override bool IsNew()
        {
            return false;
        }

        public override void UpdateItem(WebPage item)
        {

        }

        public string WebPageCode { get; set; }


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
