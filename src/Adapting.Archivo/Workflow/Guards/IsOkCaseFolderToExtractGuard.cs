using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Metadata;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Guards;
using Adapting.Document.Domain;

namespace Adapting.Archivo.Workflow.Guards
{
    [Export(typeof(IWorkflowGuard))]
    public class IsOkCaseFolderToExtractGuard : IWorkflowGuard
    {
        public IArchivoService Archivoservice { get; set; }
        public IServiceService Serviceservice { get; set; }

        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowGuardParam> guardParams)
        {
            CaseFolder casefolder = context.Content as CaseFolder;
            Container container = new Container();
            if (casefolder != null)
            {
                bool sw = casefolder.Documents.Any(x => x.GetFieldValue("Sop.Defecto.El").Value == "false" || x.GetFieldValue("Sop.Defecto.El").Value == "0");
                if (!sw)
                {
                    sw = casefolder.Folders.Any(
                            folder =>
                            folder.Documents.Any(
                                x =>
                                x.GetFieldValue("Sop.Defecto.El").Value == "false" ||
                                x.GetFieldValue("Sop.Defecto.El").Value == "0"));
                }


                if (!sw) return new WorkflowResult(true);  //Si no hay ningún documento con soporte electrónico en falso entonces deja pasarlo

               //Si hay al menos un documentos que no sea electrónico, se pasa a verificar que no haya nada prestado.
                FieldValue signaturaTopografica = casefolder.GetFieldValue("Exp.UbicFisica.Signatura");
                if (signaturaTopografica!= null && signaturaTopografica.Value != null && !signaturaTopografica.Value.Equals(string.Empty))
                {
                    if (Serviceservice.IsBorrowing(casefolder))
                        return new WorkflowResult(false, "El folder asociado al expediente se encuentra prestado. Ver metadato de Signatura topográfica.");

                    string estadoprestamoValues = ArchivoSettings.Current.EstadoPrestamoDoc;
                    string[] values = estadoprestamoValues.Split(',');

                    sw = casefolder.Documents.Any(x => x.GetFieldValue("Doc.DatosUbicFisica.Estado") != null && x.GetFieldValue("Doc.DatosUbicFisica.Estado").Value == values[2]);
                    if (sw) return new WorkflowResult(false, string.Format("Un documento perteneciente al expediente {0} se encuentra prestado.", casefolder.Name));
                   
                    container = Archivoservice.GetContainer(new Guid(signaturaTopografica.Value));

                    foreach (Container folder in container.Children.Where(x=>x.IsArchived==false))
                    {
                        if (Serviceservice.IsContainerBorrowed(folder)) return new WorkflowResult(false, string.Format("El contenedor {0} perteneciente al folder asociado al expediente expediente {1} se encuentra prestado.", folder.Name, casefolder.Name));
                        if(folder.Documents.Any(x => x.GetFieldValue("Doc.DatosUbicFisica.Estado").Value == values[2]))
                            return new WorkflowResult(false, string.Format("Un documento perteneciente al folder {0} dentro del expediente {1} se encuentra prestado.", folder.Name, casefolder.Name)); 
                    }
                    return new WorkflowResult(true);
                }
                else
                {
                    return new WorkflowResult(true);
                }
            }

            return new WorkflowResult(false, "El expediente no puede ser nulo.");
        }

        public WorkflowResult Validate(WorkflowGuard workflowGuard)
        {
            if (workflowGuard.WorkflowGuardParams.Count != 0)
            {
                const string errorMessage = "La guarda \"IsOkCaseFolderToExtractGuard\" no debe tener parámetros.";
                return new WorkflowResult(false, errorMessage);
            }
            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Indica si todos los documentos y folders dentro del expediente se pueden sacar del contenedor al que esta relacionado.";
        }

        public string GetDisplayName()
        {
            return "Expediente disponible para extraer del contenedor.";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
