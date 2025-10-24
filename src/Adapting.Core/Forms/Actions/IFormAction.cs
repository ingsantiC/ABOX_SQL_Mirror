namespace Adapting.Core.Forms.Actions
{
    using System.Collections.Generic;
    using Common.BaseResults;
    using Workflow;

    public interface IFormAction
    {
        /// <summary>
        /// Ejecuta la acción
        /// </summary>
        /// <param name="context">Contiene información de contexto para la ejecución de la acción</param>    
        /// <param name="actionParams">Contiene información específica para la ejecución de la acción</param>
        /// <returns>Una instancia de <see cref="WorkflowResult" /> con los detalles de la ejecución.</returns>
        BaseResult Execute(FormActionContextBase context, IList<FormActionParam> actionParams);

        /// <summary>
        /// Valida que la acción del workflow esta bien definida
        /// </summary>
        /// <param name="formAction">Acción a ejecutar.</param>
        /// <returns>Una instancia de <see cref="WorkflowResult" /> con los detalles de la validación.</returns>
        BaseResult Validate(FormAction formAction);

        /// <summary>
        /// Obtiene una descripción de la funcionlidad de la acción
        /// </summary>
        /// <returns>Texto explicativo</returns>
        string GetDescription();
    }
}
