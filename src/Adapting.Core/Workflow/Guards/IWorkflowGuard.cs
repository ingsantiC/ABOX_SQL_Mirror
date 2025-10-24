namespace Adapting.Core.Workflow.Guards
{
    using System.Collections.Generic;
    using Core.Workflow;

    /// <summary>
    /// Interfaz a implementar por todas las clases que representan una guarda de workflow (precondición para ejecutar un cambio de estado)    
    /// </summary>
    public interface IWorkflowGuard
    {               
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context">Contiene información de contexto para la comprobación de la guadra</param>
        /// <param name="guardParams">Información específica para la comprobación de la guarda</param>
        /// <returns>Booleano indicando si se ha cumplido la guarda o no</returns>
        WorkflowResult Execute(WorkflowContextBase context, IList<WorkflowGuardParam> guardParams);

        /// <summary>
        /// Valida que la guarda esta bien definida en el xml
        /// </summary>
        /// <param name="workflowGuard">Guarda a validar.</param>
        /// <returns>Devuelve una instancia de <see cref="WorkflowResult" /> con los datos de validación.</returns>
        WorkflowResult Validate(WorkflowGuard workflowGuard);

        /// <summary>
        /// Obtiene una descripción de la lógica de la guarda
        /// </summary>
        /// <returns>Texto explicativo</returns>
        string GetDescription();

        /// <summary>
        /// Obtiene el nombre de la guarda a mostrar (por ejemplo el que se mostrará en el HotEditor)
        /// </summary>
        /// <returns></returns>
        string GetDisplayName();

        /// <summary>
        /// Obtiene los argumentos que se le pueden pasar a la guarda
        /// </summary>
        /// <returns></returns>
        IList<WorkflowArgumentInfo> GetArgumentsInfo();
    }
}
