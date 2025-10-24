using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Common.Util;
using Adapting.Core.Metadata;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Actions;
using Adapting.Document.Domain;

namespace Adapting.Archivo.Workflow.Actions
{
    [Export(typeof(IWorkflowAction))]
    public class InsertCaseFolderIntoContainerAction : IWorkflowAction
    {
        public IArchivoService Archivoservice { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }

        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            string containerCode = "";
            var container = new Container();

            var casefolder = context.Content as CaseFolder;
            if (casefolder != null)
            {
                //Lo primero es validar si él o uno de sus folders tiene al menos un documento que sea de papel, sino la acción termina sin hacer nada.
                bool sw = false;
                foreach (var document in casefolder.Documents)
                {
                   if (document.Metadata.ContainsKey(CustomFieldService.GetField("Sop.Defecto.El")))
                    {
                        if (document.GetFieldValue("Sop.Defecto.El") != null && (document.GetFieldValue("Sop.Defecto.El").Value == null || (document.GetFieldValue("Sop.Defecto.El").Value != null && document.GetFieldValue("Sop.Defecto.El").Value.Equals("false"))))
                        {
                            sw = true;
                            break;
                        }

                    }

                }
                foreach (var folder in casefolder.Folders)
                {
                    foreach (var document in folder.Documents)
                    {
                        if (document.Metadata.ContainsKey(CustomFieldService.GetField("Sop.Defecto.El")))
                        {
                            if (document.GetFieldValue("Sop.Defecto.El") != null && (document.GetFieldValue("Sop.Defecto.El").Value == null || (document.GetFieldValue("Sop.Defecto.El").Value != null && document.GetFieldValue("Sop.Defecto.El").Value.Equals("false"))))
                            {
                                sw = true;
                                break;
                            }

                        }

                    }
                }
                if (!sw) return new WorkflowResult(true);  //Si no hay ningún documento con soporte electrónico en falso entonces deja pasarlo

                var workflowActionParam = actionParams.FirstOrDefault();
                string parametro = "";
                if (workflowActionParam != null)
                {
                    parametro = workflowActionParam.Value;
                }
                var tipoAlmacenValues = ArchivoSettings.Current.TipoAlmacenExp;
                if (tipoAlmacenValues != null)
                {
                    var values = tipoAlmacenValues.Split(',');
                    if (values.Count() > 3)
                    {
                        var tipoAlmacen = "";
                        switch (parametro)
                        {
                            case "ArchivedOnAG":
                                {
                                    try
                                    {
                                        tipoAlmacen = values[1];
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
                                    try
                                    {
                                        tipoAlmacen = values[2];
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
                                    try
                                    {
                                        tipoAlmacen = values[3];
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
                            default:
                                tipoAlmacen = values[0];
                                break;
                        }

                        if (Guid.TryParse(containerCode, out Guid guid))
                        {
                            container = Archivoservice.GetContainer(guid);
                        }
                        else
                        {
                            container = Archivoservice.GetContainer(containerCode);
                        }


                        var signaturaTopografica = casefolder.GetFieldValue("Exp.UbicFisica.Signatura");
                        if (signaturaTopografica != null)
                        {
                            if (container == null)
                            {
                                if (signaturaTopografica.Value != null && !signaturaTopografica.Value.Equals(string.Empty))
                                {
                                    container = Archivoservice.GetContainer(new Guid(signaturaTopografica.Value)).Parent;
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

                            if (Archivoservice.CreateCasefolderArchive(signaturaTopografica, casefolder, container, tipoAlmacen))
                                return new WorkflowResult(true);


                            return new WorkflowResult(false, "El expediente no tiene una oficina productora válida (DatosRetDisp.OfiProd)");
                        }

                        if (container == null)
                        {
                            if (casefolder.Metadata.ContainsKey(CustomFieldService.GetField("Exp.UbicFisica.Signatura")))
                            {
                                signaturaTopografica = casefolder.GetFieldValue("Exp.UbicFisica.Signatura");
                                if (signaturaTopografica != null && signaturaTopografica.Value != null &&
                                    !signaturaTopografica.Value.Equals(string.Empty))
                                {
                                    container = Archivoservice.GetContainer(new Guid(signaturaTopografica.Value)).Parent;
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
                        if (Archivoservice.CreateCasefolderArchive(signaturaTopografica, casefolder, container, tipoAlmacen))
                            return new WorkflowResult(true);


                        return new WorkflowResult(false, "El expediente no tiene el metadato de Signatura topográfica (Exp.UbicFisica.Signatura)");


                    }
                    else
                    {
                        string message = string.Format("Verifique que el parámetro de configuración \"{0}\" tenga valores válidos.", "TipoAlmacenExp");
                        return new WorkflowResult(false, message);
                    }
                }
                else
                {
                    string message = string.Format("Verifique que el parámetro de configuración \"{0}\" tenga valores válidos.", "TipoAlmacenExp");
                    return new WorkflowResult(false, message);
                }
            }
            return new WorkflowResult(false);
        }



        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }

        public string GetDescription()
        {
            return "Inserta los documentos del expediente en el contenedor especificado en un metadato.";
        }

        public string GetDisplayName()
        {
            return "Almacenar expediente con documentos físicos en contenedor.";
        }

        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
            //ESTA VALIDACION NO VA A SER NECESARIA PUESTO QUE ESTA ACCION SIEMPRE ENVÍA A AG
            string errorMessage;
            // Valida si la guarda tiene parametros.
            if (workflowAction.WorkflowParams == null || workflowAction.WorkflowParams.Count == 0)
            {
                errorMessage = "La acción \"InsertCasefolderIntoContainer\" debe tener el parámetro con nombre \"Almacen\".";
                return new WorkflowResult(false, errorMessage);
            }

            // selecciona los parametros de la guarda que tiene como nombre "almacen".
            var parameters = from guardParam in workflowAction.WorkflowParams
                             where guardParam.Name.ToLower() == "almacen"
                             select guardParam;

            // Valida si tiene mas de un parametro.
            if (parameters.Count() != 1)
            {
                errorMessage = string.Format("La acción \"InsertCasefolderIntoContainer\" necesita un solo parámetro con nombre \"Almacen\".");
                return new WorkflowResult(false, errorMessage);
            }

            // Obtiene el parametro.
            var parameter = parameters.FirstOrDefault();

            if (string.IsNullOrEmpty(parameter.Value))
            {
                errorMessage = string.Format("El parámetro \"Almacen\" de la acción \"InsertCasefolderIntoContainer\" no puede estar vacío.");
                return new WorkflowResult(false, errorMessage);
            }

            if (parameter.Value != "ArchivedOnAG" && parameter.Value != "ArchivedOnAC" && parameter.Value != "ArchivedOnAH")
            {
                errorMessage = string.Format("El valor del parámetro \"Almacen\" de la acción \"InsertCasefolderIntoContainer\" deber ser \"Almacén AG\", \"Almacén AC\" o \"Almacén AH\".");
                return new WorkflowResult(false, errorMessage);
            }

            return new WorkflowResult(true);
        }
    }
}
