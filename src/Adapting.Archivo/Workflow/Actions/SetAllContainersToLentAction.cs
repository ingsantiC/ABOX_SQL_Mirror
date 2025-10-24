using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Helpers;
using Adapting.Archivo.Services;
using Adapting.Core.Metadata;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Actions;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Workflow.Actions
{
    [Export(typeof(IWorkflowAction))]
    public class SetAllContainersToLentAction : IWorkflowAction
    {
        public IArchivoService ArchivoService { get; set; }
        public IServiceService ServiceService { get; set; }
        public IDocumentService DocumentService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }

        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            Service service = context.Content as Service;

            if (service == null) return new WorkflowResult(false);

            var serviceContainersState = service.ServiceContainerStates;

            foreach (var serviceContainer in serviceContainersState)
            {
                if (serviceContainer.State.Equals("Solicitado"))
                {
                    if (serviceContainer.Container != null)
                    {
                        var isAvalible = ServiceService.IsContainerAvailableToBorrow(serviceContainer.Container, service);
                        if (isAvalible)
                        {
                            serviceContainer.State = "Realizado";
                            CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

                            serviceContainer.Container.SetFieldValue(CustomFieldService.GetField("Cod.Almacen.Prestamo"), "true");
                            ArchivoService.SaveContainer(serviceContainer.Container, false);
                            var docsInContainer = serviceContainer.Container.Documents.ToList();
                            var estadoPrestamoDoc = ArchivoSettings.Current.EstadoPrestamoDoc;
                            var values = estadoPrestamoDoc != null ? estadoPrestamoDoc.Split(',') : null;

                            foreach (var documento in docsInContainer)
                            {
                                var serviceDocument = ServiceService.GetServiceDocumentState(service, documento.Id);
                                if (serviceDocument == null)
                                {
                                    serviceDocument = new ServiceDocumentState
                                    {
                                        Service = service,
                                        Document = documento,
                                        State = "Realizado",
                                        Code = service.Code,
                                        Name = "Doc. " + documento.Name
                                    };
                                }

                                if (values != null && values.Count() > 2)
                                {
                                    serviceDocument.Document.SetFieldValue(
                                        CustomFieldService.GetField("Doc.DatosUbicFisica.Estado"), values[2]);
                                }
                                serviceDocument.Document.SetFieldValue( CustomFieldService.GetField("Doc.DatosUbicFisica.FechaUltPrestamo"),DateTime.Now.ToString());
                                DocumentService.SaveDocument(serviceDocument.Document, false);
                                ServiceService.SetStateBorrowing(serviceDocument.Document, service);
                                service.ServiceDocumentStates.Add(serviceDocument);
                                ServiceService.SaveServiceDocumentState(serviceDocument);
                            }
                            ServiceService.SetStateBorrowing(serviceContainer.Container, service);
                        }
                        else
                        {
                            serviceContainer.State = "Rechazado";
                        }
                    }
                    else
                    {
                        bool isAvalible = ServiceService.IsCaseFolderAvailableToBorrow(serviceContainer.FolderId, service);
                        if (isAvalible)
                        {
                            serviceContainer.State = "Realizado";
                            CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                            var folder = CaseFolderHelper.GetCaseFolder(serviceContainer.FolderId);
                            if (folder != null)
                            {
                                if (!folder.IsInactive)
                                {
                                    var caseFolder = DocumentService.GetCaseFolder(folder.Id);
                                    if (caseFolder != null)
                                    {
                                        var estadoValuesExpediente = ArchivoSettings.Current.EstadoPrestamoExp;
                                        if (estadoValuesExpediente != null)
                                        {
                                            var estadoExpediente = estadoValuesExpediente.Split(',');
                                            if (estadoExpediente.Count() > 2)
                                            {
                                                caseFolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.EstadoPrest"), estadoExpediente[2]);
                                                caseFolder.SetFieldValue(CustomFieldService.GetField("Exp.UbicFisica.FechaUltAlmac"), DateTime.Now.ToString());
                                                DocumentService.UpdateFolder(caseFolder);
                                            }
                                        }
                                    }
                                }
                                ServiceService.SetStateBorrowing(folder.Id, service);
                            }
                        }
                        else
                        {
                            serviceContainer.State = "Rechazado";
                        }
                    }
                    ServiceService.SaveServiceContainerState(serviceContainer);
                }
            }
            return new WorkflowResult(true);

        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
            if (workflowAction.WorkflowParams.Count != 0)
            {
                const string errorMessage = "La acción \"SetAllContainersToLent\" no debe tener parámetros.";
                return new WorkflowResult(false, errorMessage);
            }
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Cambia el estado de los contenedores a prestado";
        }

        public string GetDisplayName()
        {
            return "Marcar contenedores como prestados";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
