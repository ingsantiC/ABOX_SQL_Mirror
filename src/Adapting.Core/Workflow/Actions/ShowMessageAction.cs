namespace Adapting.Core.Workflow.Actions
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using Core.Workflow;
    using Metadata;

    /// <summary>
    /// Muestra un mensaje de texto al ejecutar la acción del workflow
    /// </summary>
    [Export(typeof(IWorkflowAction))]    
    public class ShowMessageAction : IWorkflowAction
    {
        public WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams)
        {
            foreach (var workflowActionParam in actionParams)
            {
                if (workflowActionParam.Name == "message")
                {
                    var message = workflowActionParam.Value.Replace("\\n", "<br>");

                    return new WorkflowResult(true, message);
                }
            }

            return new WorkflowResult(false);
        }

        /// <summary>
        /// Valida que la acción del xml esta bien definida
        /// Estructura:
        ///     <action type="ShowMessage">
		///			<param name="message">texto mensaje</param>
		///		</action>
        /// </summary>
        /// <param name="workflowAction">Acción de workflow a validar.</param>
        /// <returns>Devuelve true si se valida la acción.</returns>
        public WorkflowResult Validate(WorkflowAction workflowAction)
        {
            if (workflowAction.WorkflowParams == null || workflowAction.WorkflowParams.Count == 0 )
            {
                return new WorkflowResult(false, "La acción ShowMessage requiere un parámetro \"message\".");
            }

            foreach (var actionParam in workflowAction.WorkflowParams)
            {
                if (actionParam.Name == "message")
                {
                    if (string.IsNullOrEmpty(actionParam.Value))
                    {
                        return new WorkflowResult(false, "No se ha especificado ningún mensaje en la acción \"ShowMessage\"");
                    }

                    return new WorkflowResult(true);
                }
            }

            return new WorkflowResult(false, "La acción ShowMessage requiere un parámetro \"message\".");
        }

        public string GetDescription()
        {
            return "Muestra un mensaje de texto al ejecutar la acción del workflow";
        }

        public string GetDisplayName()
        {
            return "Mostrar mensaje";
        }

        public IList<WorkflowArgumentInfo> GetArgumentsInfo()
        {
            return new List<WorkflowArgumentInfo>()
                       {
                           new WorkflowArgumentInfo("message", "Mensaje", "Contiene el texto del mensaje", 1, 1, FieldType.String)                           
                       };
        }
    }
}
