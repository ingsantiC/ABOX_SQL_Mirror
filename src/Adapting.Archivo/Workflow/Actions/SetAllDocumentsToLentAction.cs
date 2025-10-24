using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Metadata;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Actions;
using Adapting.Document.Services;

namespace Adapting.Archivo.Workflow.Actions
{
    [Export(typeof(IWorkflowAction))]
    public class SetAllDocumentsToLentAction : IWorkflowAction
    {
        public IServiceService ServiceService { get; set; }
        public IDocumentService DocumentService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }

        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            Service service = context.Content as Service;
            
            if (service == null) return new WorkflowResult(false);
            
            var serviceDocumentsState = service.ServiceDocumentStates;
            var estadoPrestamoDoc = ArchivoSettings.Current.EstadoPrestamoDoc;
            var values = estadoPrestamoDoc != null ? estadoPrestamoDoc.Split(',') : null;
            foreach (var serviceDocument in serviceDocumentsState)
            {
                if (serviceDocument.State.Equals("Solicitado"))
                {
                    var isAvalible = ServiceService.IsAvalibleToBorrowing((Adapting.Document.Domain.Document)serviceDocument.Document, null);
                    if (isAvalible)
                    {
                        serviceDocument.State = "Realizado";
                        if(values!=null && values.Count() > 2)
                        serviceDocument.Document.SetFieldValue(CustomFieldService.GetField("Doc.DatosUbicFisica.Estado"), values[2]);
                        serviceDocument.Document.SetFieldValue(CustomFieldService.GetField("Doc.DatosUbicFisica.FechaUltPrestamo"), DateTime.Now.ToString());
                        DocumentService.SaveDocument((Adapting.Document.Domain.Document)serviceDocument.Document, false);

                        ServiceService.SetStateBorrowing(serviceDocument.Document, service);
                    }
                    else
                    {
                        serviceDocument.State = "Rechazado";
                    }
                    ServiceService.SaveServiceDocumentState(serviceDocument);
                }
            }
            return new WorkflowResult(true);
        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
            if (workflowAction.WorkflowParams.Count != 0)
            {
                const string errorMessage = "La acción \"SetAllDocumentsToLent\" no debe tener parámetros.";
                return new WorkflowResult(false, errorMessage);
            }
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Cada documento del servicio que se encuentre solicitado, pasa a ser realizado, y su estado cambia a prestado.";
        }

        public string GetDisplayName()
        {
            return "Marcar documentos como prestados";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
