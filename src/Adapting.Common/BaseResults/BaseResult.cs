namespace Adapting.Common.BaseResults
{
    using System;

    /// <summary>
    /// Representa el conjunto de datos de retorno al ejecutar una acción 
    /// </summary>
    public class BaseResult
    {
        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="BaseResult" />.
        /// </summary>
        public BaseResult() : this(false)
        {
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="BaseResult" />.
        /// </summary>
        /// <param name="isSuccess">True si la operación ha tenido éxito.</param>
        public BaseResult(bool isSuccess) : this(isSuccess, string.Empty)
        {
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="BaseResult" />.
        /// </summary>
        /// <param name="isSuccess">True si la operación ha tenido éxito.</param>
        /// <param name="message">Mensaje descriptivo del resultado de la operación.</param>
        public BaseResult(bool isSuccess, string message)
        {
            this.IsSuccess = isSuccess;
            this.Message = message;
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="BaseResult" />.
        /// </summary>
        /// <param name="isSuccess">True si la operación ha tenido éxito.</param>
        /// <param name="message">Mensaje descriptivo del resultado de la operación.</param>
        /// <param name="actionToRedirect"></param>
        public BaseResult(bool isSuccess, string message, string actionToRedirect)
        {
            this.IsSuccess = isSuccess;
            this.Message = message;
            this.ActionToRedirect = actionToRedirect;
        }

        /// <summary>
        /// Determina si la acción se ha ejecutado correctamente
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Obtiene o establece el mensaje de retorno tras la ejecución de la acción
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Indica si se ha lanzado una excepción en la ejecución de alguna acción o guarda
        /// </summary>
        public bool IsExceptionThrown { get; set; }

        /// <summary>
        /// Contiene la excepción lanzada en caso de producirse
        /// </summary>
        public Exception Exception { get; set; }

        /// <summary>
        /// Indica a que acción quieres redirigirte tras el envio del formulario
        /// </summary>
        public string ActionToRedirect { get; set; }
    }
}
