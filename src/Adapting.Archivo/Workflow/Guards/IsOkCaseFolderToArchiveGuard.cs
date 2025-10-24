using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Common.Util;
using Adapting.Core.Metadata;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Guards;
using Adapting.Document.Domain;
using Container = Adapting.Archivo.Domain.Container;

namespace Adapting.Archivo.Workflow.Guards
{
    [Export(typeof(IWorkflowGuard))]
    public class IsOkCaseFolderToArchiveGuard : IWorkflowGuard
    {
        public ICustomFieldService CustomFieldService { get; set; }
        public IArchivoService ArchivoService { get; set; }
        public IServiceService ServiceService { get; set; }


        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowGuardParam> guardParams)
        {
            var casefolder = context.Content as CaseFolder;

            if (casefolder != null)
            {
                //Lo primero es validar si el o uno de sus folders tiene al menos un documento que sea de papel, sino se deja pasar sin hacer ninguna validacion.
                bool sw = casefolder.Documents.Any(x => x.GetFieldValue("Sop.Defecto.El") != null && ( x.GetFieldValue("Sop.Defecto.El").Value == "false" || x.GetFieldValue("Sop.Defecto.El").Value == "0"));
                if (!sw)
                {
                    sw = casefolder.Folders.Any(
                            folder =>
                            folder.Documents.Any(
                                x =>
                                x.GetFieldValue("Sop.Defecto.El") != null && (
                                x.GetFieldValue("Sop.Defecto.El").Value == "false" ||
                                x.GetFieldValue("Sop.Defecto.El").Value == "0")));
                }

                if (!sw) return new WorkflowResult(true);  //Si no hay ningún documento con soporte electrónico en falso entonces deja pasarlo


                //sI NO EXISTEN LOS METADATOS SIMPLEMENTE NO SE LLENAN
                var containerCode = "";
                var tipoArchivo = "";
                var workflowActionParam = guardParams.FirstOrDefault();
                string parametro = "";
                if (workflowActionParam != null)
                {
                    parametro = workflowActionParam.Value;
                }
                var tipoAlmacenValues = ArchivoSettings.Current.TipoArchivo;
                if (tipoAlmacenValues != null)
                {
                    var values = tipoAlmacenValues.Split(',');
                    if (values.Count() > 3)
                    {
                        switch (parametro)
                        {
                            case "ArchivedOnAG":
                                {
                                    tipoArchivo = values[1];
                                    try
                                    {
                                        if (
                                            casefolder.Metadata.ContainsKey(
                                                CustomFieldService.GetField("Exp.UbicFisica.ContainerAG")))
                                        {
                                            containerCode =
                                                casefolder.GetFieldValue("Exp.UbicFisica.ContainerAG").Value;
                                        }
                                        else
                                        {
                                            containerCode =
                                                CustomFieldService.GetField("Exp.UbicFisica.ContainerAG").
                                                    DefaultValue.TrimEnd(',');
                                        }
                                        break;
                                    }
                                    catch (Exception)
                                    {
                                        string message = string.Format("El expediente \"{0}\" no tiene un valor correcto en el metadato Exp.UbicFisica.ContainerAG", casefolder.Title.ToString());
                                        return new WorkflowResult(false, message);
                                    }
                                }
                            case "ArchivedOnAC":
                                {
                                    tipoArchivo = values[2];
                                    try
                                    {
                                        if (
                                            casefolder.Metadata.ContainsKey(
                                                CustomFieldService.GetField("Exp.UbicFisica.ContainerAC")))
                                        {
                                            containerCode =
                                                casefolder.GetFieldValue("Exp.UbicFisica.ContainerAC").Value;
                                        }
                                        else
                                        {
                                            containerCode =
                                                CustomFieldService.GetField("Exp.UbicFisica.ContainerAC").
                                                    DefaultValue.TrimEnd(',');
                                        }
                                        break;
                                    }
                                    catch (Exception)
                                    {
                                        string message = string.Format("El expediente \"{0}\" no tiene un valor correcto en el metadato Exp.UbicFisica.ContainerAC", casefolder.Title.ToString());
                                        return new WorkflowResult(false, message);
                                    }
                                }
                            case "ArchivedOnAH":
                                {
                                    tipoArchivo = values[3];
                                    try
                                    {
                                        if (
                                            casefolder.Metadata.ContainsKey(
                                                CustomFieldService.GetField("Exp.UbicFisica.ContainerAH")))
                                        {
                                            containerCode =
                                                casefolder.GetFieldValue("Exp.UbicFisica.ContainerAH").Value;
                                        }
                                        else
                                        {
                                            containerCode =
                                                CustomFieldService.GetField("Exp.UbicFisica.ContainerAH").
                                                    DefaultValue.TrimEnd(',');
                                        }
                                        break;
                                    }
                                    catch (Exception)
                                    {
                                        string message = string.Format("El expediente \"{0}\" no tiene un valor correcto en el metadato Exp.UbicFisica.ContainerAH", casefolder.Title.ToString());
                                        return new WorkflowResult(false, message);
                                    }
                                }
                        }
                        var container = new Container();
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
                            if (casefolder.Metadata.ContainsKey(CustomFieldService.GetField("Exp.UbicFisica.Signatura")))
                            {
                                var signaturaTopografica = casefolder.GetFieldValue("Exp.UbicFisica.Signatura");
                                if (signaturaTopografica != null && signaturaTopografica.Value != null &&
                                    !signaturaTopografica.Value.Equals(string.Empty))
                                {
                                    container = ArchivoService.GetContainer(new Guid(signaturaTopografica.Value)).Parent;
                                }
                                else
                                {
                                    string message = containerCode.IsNullOrEmpty()
                                                         ? "Debe escoger una caja temporal."
                                                         : string.Format("No se encontró el contenedor con código: " +
                                                                         containerCode);
                                    return new WorkflowResult(false, message);
                                }
                            }
                            else
                            {
                                string message = containerCode.IsNullOrEmpty()
                                                     ? "Debe especificar un contenedor temporal, ya que tampoco existe el metadato de signatura topográfica."
                                                     : string.Format("No se encontró el contenedor con código: " +
                                                                     containerCode);
                                return new WorkflowResult(false, message);
                            }
                        }


                        var isBorrowed = ServiceService.IsContainerBorrowed(container);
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

                        var entitytype = (ContainerType)container.EntityType;
                        if (entitytype != null && entitytype.AllowsDocuments)
                        {
                            var almacenContainer = container.GetFieldValue("Cod.Archivo.Almacen");
                            if (almacenContainer != null &&
                                (almacenContainer.Value.Equals(tipoArchivo) || almacenContainer.Value.Equals(values[0])))
                            {
                                var validarOrganizacion = ArchivoSettings.Current.ValidateOrganizationInArchive;
                                if (validarOrganizacion)
                                {
                                    var organization = ArchivoService.GetOrganizationCaseFolder(casefolder, "respOrg"); 
                                    if (organization == null)
                                    {
                                        return new WorkflowResult(false, "El expediente no tiene una oficina productora válida (DatosRetDisp.OF.productora)");
                                    }

                                    if (container.Organizations != organization)
                                    {
                                        return new WorkflowResult(false, "La oficina productora del expediente (DatosRetDisp.OF.productora) no coincide con la del contenedor");
                                    }
                                }

                                int folios = casefolder.Documents.Sum(document => ArchivoService.GetFolioNumber(document));
                                var archive = ArchivoService.GetCapacityContainerToArchive(container, folios);
                                if (archive <= ((ContainerType)container.EntityType).CapacityDocument)
                                {
                                    return new WorkflowResult(true);
                                }
                                else
                                {
                                    string message = string.Format("El contenedor \"{0}\" no tiene capacidad suficiente para almacenar los documentos del expediente \"{1}\"", container.Name, casefolder.Title.ToString());
                                    return new WorkflowResult(false, message);
                                }
                            }
                            else
                            {
                                string message = string.Format("El almacen del contenedor \"{0}\" no coincide con el del expediente \"{1}\"", container.Name, casefolder.Title.ToString());
                                return new WorkflowResult(false, message);
                            }
                        }
                        else
                        {
                            string message = string.Format("El contenedor \"{0}\" no permite documentos.", container.Name);
                            return new WorkflowResult(false, message);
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
            return new WorkflowResult(true);
        }

        public WorkflowResult Validate(WorkflowGuard workflowGuard)
        {
            var workflowGuardParam = workflowGuard.WorkflowGuardParams;
            if (workflowGuardParam.Count == 0)
            {
                const string errorMessage = "La guarda \"IsCaseFolderOkToArchivedGuard\" debe tener el parámetro Almacén donde ubicar";
                return new WorkflowResult(false, errorMessage);
            }

            string parametro = "";
            var valorParametro = workflowGuardParam.FirstOrDefault();
            if (valorParametro != null)
                parametro = valorParametro.Value;

            if (parametro.Equals(""))
            {
                const string errorMessage = "La guarda \"IsCaseFolderOkToArchivedGuard\" debe tener un valor en el parámetro Almacén donde ubicar";
                return new WorkflowResult(false, errorMessage);
            }
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Verifica que tanto el expediente como el contenedor esten disponibles y sea compatibles para archivar.";
        }

        public string GetDisplayName()
        {
            return "Validar expediente para almacenar en contenedor";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
