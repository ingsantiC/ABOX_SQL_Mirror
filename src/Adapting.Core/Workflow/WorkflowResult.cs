namespace Adapting.Core.Workflow
{
    using System;
    using Common.BaseResults;

    /// <summary>
    /// Representa el conjunto de datos de retorno al ejecutar una acción del workflow    
    /// </summary>
    public class WorkflowResult : BaseResult
    {
        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="WorkflowResult" />.
        /// </summary>
        public WorkflowResult() : this(false)
        {
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="WorkflowResult" />.
        /// </summary>
        /// <param name="isSuccess">True si la operación ha tenido éxito.</param>
        public WorkflowResult(bool isSuccess) : this(isSuccess, string.Empty)
        {
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="WorkflowResult" />.
        /// </summary>
        /// <param name="isSuccess">True si la operación ha tenido éxito.</param>
        /// <param name="message">Mensaje descriptivo del resultado de la operación.</param>
        public WorkflowResult(bool isSuccess, string message)
        {
            this.IsSuccess = isSuccess;
            this.Message = message;
        }
    }
}
