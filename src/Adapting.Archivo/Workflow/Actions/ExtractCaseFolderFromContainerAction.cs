using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Membership;
using Adapting.Core.Workflow;
using Adapting.Core.Workflow.Actions;
using Adapting.Document.Domain;

namespace Adapting.Archivo.Workflow.Actions
{
    [Export(typeof(IWorkflowAction))]
    public class ExtractCaseFolderFromContainerAction : IWorkflowAction
    {
        public IArchivoService Archivoservice { get; set; }


        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            var casefolder = context.Content as CaseFolder;
            var container = new Container();
            if (casefolder != null)
            {
                var signaturaTopografica = casefolder.GetFieldValue("Exp.UbicFisica.Signatura");

                if (signaturaTopografica.Value != null && !signaturaTopografica.Value.Equals(string.Empty))
                {
                    container = Archivoservice.GetContainer(new Guid(signaturaTopografica.Value));
                    if(container!=null)
                    {
                        var emptyContainer = Archivoservice.DeleteRelationsContainer(container, container.Documents.Intersect(casefolder.Documents).ToList(), true);
                        Archivoservice.SaveContainer(emptyContainer, true);
                        
                        foreach (var folder in casefolder.Folders)
                        {
                            foreach (var document in folder.Documents)
                            {
                                var containerDoc = Archivoservice.GetContainer(document);
                                if(containerDoc!=null)
                                {
                                    Archivoservice.DeleteRelationsContainer(document, true);
                                    Archivoservice.SaveContainer(emptyContainer, true);
                                }
                            }
                            
                            signaturaTopografica = folder.GetFieldValue("Exp.UbicFisica.Signatura");

                            if (signaturaTopografica.Value != null && !signaturaTopografica.Value.Equals(string.Empty))
                            {
                                var containerFolder = Archivoservice.GetContainer(new Guid(signaturaTopografica.Value));
                                if (containerFolder != null)
                                {
                                    emptyContainer = Archivoservice.DeleteRelationsContainer(containerFolder,
                                                                                             containerFolder.Documents.
                                                                                                 Intersect(
                                                                                                     folder.
                                                                                                         Documents).
                                                                                                 ToList(),
                                                                                             true);
                                    Archivoservice.SaveContainer(emptyContainer, true);
                                }
                                Archivoservice.DeleteRelationsContainer(casefolder);
                            }
                        }
                        Archivoservice.DeleteRelationsContainer(casefolder);
                        return new WorkflowResult(true);
                    }
                    else
                    {
                        string message = string.Format("El expediente no tiene un valor correcto en el metadato Signatura topográfica: " + signaturaTopografica.Value);
                        return new WorkflowResult(false, message);
                    }
                }
                else
                {
                    return new WorkflowResult(true);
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
            return "Extrae los documentos del expediente del contenedor especificado en un metadato";
        }

        public string GetDisplayName()
        {
            return "Extraer expediente con documentos físicos del contenedor";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>();
        }
    }
}
