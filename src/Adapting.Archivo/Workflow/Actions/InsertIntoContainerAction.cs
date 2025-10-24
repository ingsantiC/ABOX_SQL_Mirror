using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Actions;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Workflow.Actions
{
    [Export(typeof(IWorkflowAction))]
    public class InsertIntoContainerAction : IWorkflowAction
    {
        public IUserService UserService { get; set; }
        public IArchivoService Archivoservice { get; set; }
        public IDocumentService DocumentService { get; set; }


        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {

            var CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            string containerCode = "";
            var container = new Container();

            var document = context.Content as Document.Domain.Document;

            if (document != null)
            {
                var tipoAlmacenValues = ArchivoSettings.Current.TipoArchivo;
                if (tipoAlmacenValues != null)
                {
                    var values = tipoAlmacenValues.Split(',');
                    if (values.Count() > 3)
                    {
                        var tipoArchivo = "";
                        switch (context.FinalState)
                        {
                            case "ArchivedOnAG":
                                {
                                    tipoArchivo = values[1];
                                    if (document.Metadata.ContainsKey(CustomFieldService.GetField("Doc.DatosUbicFisica.ContenedorAG_TransWF")))
                                    {
                                        containerCode = document.GetFieldValue("Doc.DatosUbicFisica.ContenedorAG_TransWF").Value;
                                    }
                                    else
                                    {
                                        containerCode = CustomFieldService.GetField("Doc.DatosUbicFisica.ContenedorAG_TransWF").DefaultValue.TrimEnd(',');
                                    }
                                    break;
                                }


                            case "ArchivedOnAC":
                                {
                                    tipoArchivo = values[2];
                                    if (document.Metadata.ContainsKey(CustomFieldService.GetField("Doc.DatosUbicFisica.ContenedorAC_TransWF")))
                                    {
                                        containerCode = document.GetFieldValue("Doc.DatosUbicFisica.ContenedorAC_TransWF").Value;
                                    }
                                    else
                                    {
                                        containerCode = CustomFieldService.GetField("Doc.DatosUbicFisica.ContenedorAC_TransWF").DefaultValue.TrimEnd(',');
                                    }
                                    break;
                                }
                            case "ConservedInAH":
                                {
                                    tipoArchivo = values[3];
                                    if (document.Metadata.ContainsKey(CustomFieldService.GetField("Doc.DatosUbicFisica.ContenedorAH_TransWF")))
                                    {
                                        containerCode = document.GetFieldValue("Doc.DatosUbicFisica.ContenedorAH_TransWF").Value;
                                    }
                                    else
                                    {
                                        containerCode = CustomFieldService.GetField("Doc.DatosUbicFisica.ContenedorAH_TransWF").DefaultValue.TrimEnd(',');
                                    }
                                    break;
                                }
                        }

                        if (containerCode != "")
                        {
                            if (Guid.TryParse(containerCode, out Guid guid))
                            {
                                container = Archivoservice.GetContainer(guid);
                            }
                            else
                            {
                                container = Archivoservice.GetContainer(containerCode);
                            }

                            var entitytype = (ContainerType)container.EntityType;
                            if (entitytype != null && entitytype.AllowsDocuments)
                            {
                                var almacenContainer = container.GetFieldValue("Cod.Archivo.Almacen");
                                if (almacenContainer != null && (almacenContainer.Value.Equals(tipoArchivo) || almacenContainer.Value.Equals(values[0])))
                                //(almacenContainer.Value.Equals(tipoArchivo) || almacenContainer.Value.Equals("140")))
                                //ALEMSYS -   (almacenContainer.Value.Equals(tipoArchivo) || almacenContainer.Value.Equals("11")))
                                {

                                    var organizationField = Archivoservice.GetOrganization(document).Id;
                                    var organization = UserService.GetOrganization(organizationField);
                                    if (container.Organizations == organization && organization != null)
                                    {
                                        var folios = Archivoservice.GetFolioNumber((Document.Domain.Document)document);
                                        var archive = Archivoservice.GetCapacityContainerToArchive(container, folios);
                                        if (archive <= ((ContainerType)container.EntityType).CapacityDocument)
                                        {
                                            var doc = DocumentService.SaveDocument(Archivoservice.SetDocumentArchivo(document, container, almacenContainer.Value), true);
                                            var currentContainer = Archivoservice.GetContainer(doc);
                                            if (currentContainer != null)
                                            {
                                               currentContainer = Archivoservice.DeleteRelationsContainer(currentContainer, new List<Document.Domain.Document> { document }, false);
                                               Archivoservice.SaveContainer(currentContainer, false);

                                            }
                                            container.Documents.Add(doc);
                                            container.PorcetajeUso = container.PorcetajeUso + folios;
                                            Archivoservice.SumarJerarquia(container, 1, folios, 0, 0);
                                            return new WorkflowResult(true);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        string message = string.Format("Verifique que el parámetro de configuración \"{0}\" tenga valores válidos.", "TipoArchivo");
                        return new WorkflowResult(false, message);
                    }
                }
                else
                {
                    string message = string.Format("Verifique que el parámetro de configuración \"{0}\" tenga valores válidos.", "TipoArchivo");
                    return new WorkflowResult(false, message);
                }
            }
            return new WorkflowResult(false);
        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Inserta un documento en el contenedor";
        }

        public string GetDisplayName()
        {
            return "Archivar documentos";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
