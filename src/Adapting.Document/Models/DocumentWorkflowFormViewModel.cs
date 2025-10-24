namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using Core.Application;
    using Domain;
    using Core.Web.Models;
    using Adapting.Core.Workflow;

    public class DocumentWorkflowFormViewModel : FormViewModel<Document, Guid>
    {
        public override bool IsNew()
        {
            return false;
        }

        public override void UpdateItem(Document item)
        {
            
        }

        public bool CanChangeDocumentTypeOnHolder { get; set; }

        public string DocumentCode { get; set; }

        public string DocumentVersion { get; set; }

        public CaseFolder CaseFolder { get; set; }

        /// <summary>
        /// Obtiene o establece los estados por los que ha pasado el item
        /// </summary>
        public IList<WorkflowLog> WorkflowLogs { get; set; }

        /// <summary>
        /// Obtiene o estable las transiciones disponibles a partir del estado actual del documento
        /// </summary>
        public IList<RelatedAction> AvailableWorkflowActions { get; set; }

        /// <summary>
        /// Nombre del workflow actual que aplica al documento (propio o heredado)
        /// </summary>
        public string WorkflowName { get; set; }


        public Workflow Workflow { get; set; }
    }
}
