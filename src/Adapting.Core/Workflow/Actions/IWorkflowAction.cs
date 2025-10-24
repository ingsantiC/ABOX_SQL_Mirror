namespace Adapting.Core.Workflow.Actions
{
    using System.Collections.Generic;
    using Core.Workflow;    

    /// <summary>
    /// Interfaz a implementar por todas las clases que representan un método de workflow
    /// (acción ejecutable en el cambio de estado)
    /// </summary>
    public interface IWorkflowAction
    {
        /// <summary>
        /// Ejecuta la acción
        /// </summary>
        /// <param name="context">Contiene información de contexto para la ejecución de la acción</param>    
        /// <param name="actionParams">Contiene información específica para la ejecución de la acción</param>
        /// <returns>Una instancia de <see cref="WorkflowResult" /> con los detalles de la ejecución.</returns>
        WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowActionParam> actionParams);

        /// <summary>
        /// Valida que la acción del workflow esta bien definida
        /// </summary>
        /// <param name="workflowAction">Acción a ejecutar.</param>
        /// <returns>Una instancia de <see cref="WorkflowResult" /> con los detalles de la validación.</returns>
        WorkflowResult Validate(WorkflowAction workflowAction);

        /// <summary>
        /// Obtiene una descripción de la funcionlidad de la acción
        /// </summary>
        /// <returns>Texto explicativo</returns>
        string GetDescription();

        /// <summary>
        /// Obtiene el nombre de la acción a mostrar (por ejemplo el que se mostrará en el HotEditor)
        /// </summary>
        /// <returns></returns>
        string GetDisplayName();

        /// <summary>
        /// Obtiene los argumentos que se le pueden pasar a la acción
        /// </summary>
        /// <returns></returns>
        IList<WorkflowArgumentInfo> GetArgumentsInfo();

    }
}
