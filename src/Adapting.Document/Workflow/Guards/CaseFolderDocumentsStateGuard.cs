namespace Adapting.Document.Workflow.Guards
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using Core.Workflow;
    using Core.Workflow.Guards;

    /// <summary>
    /// Guarda para comprobar que todos los documentos de un expediente estan en un estado determinado
    /// </summary>
    [Export(typeof(IWorkflowGuard))]
    public class CaseFolderDocumentsStateGuard : IWorkflowGuard
    {
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowGuardParam> guardParams)
        {
            if (context == null)
            {
                return new WorkflowResult(false, "El contexto al ejecutar \"CaseFolderDocumentsStateGuard\" no puede ser nulo.");
            }

            if (context.Content == null)
            {
                return new WorkflowResult(false, "El contenido no puede ser nulo.");
            }

            var casefolder = context.Content as Domain.CaseFolder;

            if (casefolder == null)
            {
                return new WorkflowResult(false, "El contenido no puede convertir a un expediente.");
            }


            var stateName = string.Empty;

            foreach (var p in guardParams)
            {
                switch (p.Name.ToLower())
                {
                    case "statename":
                        stateName = p.Value;
                        break;
                }
            }

            bool hasTheSameState = true;

            foreach (var document in casefolder.Documents)
            {
                if (document.WorkflowState != stateName)
                {
                    hasTheSameState = false;
                    break;
                }
            }

            if (hasTheSameState)
            {
                return new WorkflowResult(true);
            }

            string message = string.Format(
                "No puede se ha podido {0} el expediente hasta que todos sus documentos estén {1}",
                context.Transition, stateName);


            return new WorkflowResult(false, message);
        }

        /// <summary>
        /// Valida que la guarda esta bien definida en el xml
        /// Estructura:
        /// <code>
        ///     <guard type="CaseFolderDocumentsState">
        ///          <param name="stateName">Approved</param>		          
        ///	    </guard>
        /// </code>
        /// </summary>
        public WorkflowResult Validate(WorkflowGuard workflowGuard)
        {
            if (workflowGuard.WorkflowGuardParams == null ||
                workflowGuard.WorkflowGuardParams.Count != 1 ||
                workflowGuard.WorkflowGuardParams[0].Name.ToLower() != "statename")
            {
                return new WorkflowResult(false, "La guarda \"CaseFolderDocumentsState\" requiere un parámetro \"stateName\".");
            }

            if (string.IsNullOrEmpty(workflowGuard.WorkflowGuardParams[0].Value))
            {
                return new WorkflowResult(false, "Debe indicar el estado en el parámetro \"stateName\" de la guarda \"CaseFolderDocumentsState\"");
            }

            return new WorkflowResult(true);
        }

        public string GetDescription()
        {
            return "Valida que los documentos de un expediente estén en un determinado estado";
        }

        public string GetDisplayName()
        {
            return "Comprueba estados en expediente";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>()
                       {
                           new WorkflowArgumentInfo()
                               {
                                   Name = "stateName",
                                   DisplayName = "Estado",
                                   Description = "Nombre del estado en el que deben estar los documentos",
                                   IsRequired = true
                               }
                       };
        }
    }
}
