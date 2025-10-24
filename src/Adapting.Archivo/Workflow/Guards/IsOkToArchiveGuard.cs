using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Guards;

namespace Adapting.Archivo.Workflow.Guards
{
    [Export(typeof(IWorkflowGuard))]
    public class IsOkToArchiveGuard : IWorkflowGuard
    {
        public IUserService UserService { get; set; }
        public IArchivoService ArchivoService { get; set; }
        public IServiceService ServiceService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }


        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowGuardParam> guardParams)
        {
            string containerCode = "";

            Document.Domain.Document document = context.Content as Document.Domain.Document;

            if (document != null)
            {
                if (document.GetFieldValue("Sop.Defecto.El").Value.Equals("true"))
                {
                    return new WorkflowResult(true);
                }
                string tipoAlmacenValues = ArchivoSettings.Current.TipoArchivo;
                string tipoArchivo = "";
                if (tipoAlmacenValues != null)
                {
                    var values = tipoAlmacenValues.Split(',');
                    if (values.Count() > 3)
                    {
                        switch (context.InitialState)
                        {
                            case "Archived":
                                {
                                    tipoArchivo = values[1];
                                    try
                                    {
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
                                    catch (Exception)
                                    {
                                        string message =
                                            string.Format(
                                                "El documento \"{0}\" no tiene un valor correcto en el metadato Doc.DatosUbicFisica.ContenedorAG_TransWF",
                                                document.Title.ToString());
                                        return new WorkflowResult(false, message);
                                    }
                                }


                            case "ArchivedOnAG":
                                {
                                    tipoArchivo = values[2];
                                    try
                                    {
                                        if (document.Metadata.ContainsKey(CustomFieldService.GetField("Doc.DatosUbicFisica.ContenedorAC_TransWF")))
                                        {
                                            containerCode = document.GetFieldValue("Doc.DatosUbicFisica.ContenedorAC_TransWF").Value;
                                        }
                                        else
                                        {
                                            containerCode = CustomFieldService.GetField("Doc.DatosUbicFisica.ContenedorAC_TransWF"). DefaultValue.TrimEnd(',');
                                        }
                                        break;
                                    }
                                    catch (Exception)
                                    {
                                        string message =
                                            string.Format(
                                                "El documento \"{0}\" no tiene un valor correcto en el metadato Doc.DatosUbicFisica.ContenedorAC_TransWF",
                                                document.Title.ToString());
                                        return new WorkflowResult(false, message);
                                    }
                                }
                            case "PendingToConservateAH":
                                {
                                    tipoArchivo = values[3];
                                    try
                                    {
                                        if (document.Metadata.ContainsKey(CustomFieldService.GetField("Doc.DatosUbicFisica.ContenedorAH_TransWF")))
                                        {
                                            containerCode =document.GetFieldValue("Doc.DatosUbicFisica.ContenedorAH_TransWF").Value;
                                        }
                                        else
                                        {
                                            containerCode = CustomFieldService.GetField("Doc.DatosUbicFisica.ContenedorAH_TransWF").DefaultValue.TrimEnd(',');
                                        }
                                        break;
                                    }
                                    catch (Exception)
                                    {

                                        string message =
                                            string.Format(
                                                "El documento \"{0}\" no tiene un valor correcto en el metadato Doc.DatosUbicFisica.ContenedorAH_TransWF",
                                                document.Title.ToString());
                                        return new WorkflowResult(false, message);
                                    }
                                }
                        }
                        if (containerCode != "")
                        {
                            Container container;
                            if (Guid.TryParse(containerCode, out Guid guid))
                            {
                                container = ArchivoService.GetContainer(guid);
                            }
                            else
                            {
                                container = ArchivoService.GetContainer(containerCode);
                            }

                            if (container == null)
                            {
                                string message = string.Format("No se encontró el contenedor con código: " + containerCode);
                                return new WorkflowResult(false, message);
                            }

                            bool isBorrowed = ServiceService.IsContainerBorrowed(container);
                            if (isBorrowed)
                            {
                                string message = string.Format("El contenedor \"{0}\" se encuentra prestado", container.Name);
                                return new WorkflowResult(false, message);
                            }

                            if (container.IsClosed)
                            {
                                string message = string.Format("El contenedor \"{0}\" se encuentra cerrado", container.Name);
                                return new WorkflowResult(false, message);
                            }

                            ContainerType entitytype = (ContainerType)container.EntityType;
                            if (entitytype != null && entitytype.AllowsDocuments)
                            {
                                var almacenContainer = container.GetFieldValue("Cod.Archivo.Almacen");
                                if (almacenContainer != null &&
                                   (almacenContainer.Value.Equals(tipoArchivo) || almacenContainer.Value.Equals(values[0])))
                                {
                                    var organizationField = ArchivoService.GetOrganization(document);
                                    if (organizationField != null && organizationField.Id != Guid.Empty && Guid.TryParse(organizationField.Id + "", out Guid organizationGuid))
                                    {
                                        var organization = UserService.GetOrganization(organizationField.Id);
                                        if (container.Organizations == organization && organization != null)
                                        {
                                            int folios = ArchivoService.GetFolioNumber(document);
                                            double archive = ArchivoService.GetCapacityContainerToArchive(container, folios);
                                            if (archive <= ((ContainerType)container.EntityType).CapacityDocument)
                                            {
                                                return new WorkflowResult(true);
                                            }
                                            else
                                            {
                                                string message = string.Format("El contenedor \"{0}\" no tiene capacidad suficiente para almacenar el documento \"{1}\"", container.Name, document.Title.ToString());
                                                return new WorkflowResult(false, message);
                                            }
                                        }
                                        else
                                        {
                                            string message = string.Format("El contenedor \"{0}\" no pertenece a la misma oficina productora que el documento \"{1}\"", container.Name, document.Title.ToString());
                                            return new WorkflowResult(false, message);
                                        }
                                    }
                                    else
                                    {
                                        string message = string.Format("El documento \"{0}\" no tiene una oficina productora válida.", document.Title.ToString());
                                        return new WorkflowResult(false, message);
                                    }
                                }
                                else
                                {
                                    string message = string.Format("El almacen del contenedor \"{0}\" no coincide con el del documento \"{1}\"", container.Name, document.Title.ToString());
                                    return new WorkflowResult(false, message);
                                }
                            }
                            else
                            {
                                string message = string.Format("El contenedor \"{0}\" no permite documentos.", container.Name);
                                return new WorkflowResult(false, message);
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

        public WorkflowResult Validate(WorkflowGuard workflowGuard)
        {
            if (workflowGuard.WorkflowGuardParams.Count != 0)
            {
                const string errorMessage = "La guarda \"IsOkToArchiveGuard\" no debe tener parámetros.";
                return new WorkflowResult(false, errorMessage);
            }
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Verifica que tanto el documento como el contenedor esten disponibles y sea compatibles para archivar.";
        }

        public string GetDisplayName()
        {
            return "Validar documento para almacenar en contenedor";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
