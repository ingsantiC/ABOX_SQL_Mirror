namespace Adapting.Common.Exceptions
{
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Excepción lanzada cuando se intenta acceder a un contenido no autorizado
    /// </summary>
    [Serializable]
    public class UnauthorizedContentException : CommonException
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="UnauthorizedContentException"/>.
        /// </summary>
        public UnauthorizedContentException()
        {
        }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="UnauthorizedContentException"/>.
        /// </summary>
        /// <param name="message">Mensaje a mostrar.</param>
        public UnauthorizedContentException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="inner"></param>
        public UnauthorizedContentException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected UnauthorizedContentException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
