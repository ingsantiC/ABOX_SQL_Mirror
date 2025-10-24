namespace Adapting.Common.Exceptions
{
    using System;
    using System.Globalization;
    using System.Runtime.Serialization;
    using Interfaces;

    /// <summary>
    /// Excepción para indicar que no se puede realizar una operación por falta de permisos.
    /// </summary>
    [Serializable]
    public sealed class OperationNotPossibleException : CommonException
    {
        private readonly object messageType;

        /// <summary>
        /// Obtiene/Establece el tipo que identifica la excepción.
        /// </summary>
        /// <value>
        /// Tipo de excepción.
        /// </value>
        public string Type{ get; set; }

        /// <summary>
        /// Tipo de mensaje que devuelve la excepción
        /// </summary>
        /// <value>Tipo de mensaje que devuelve la excepción</value>
        public object MessageType { get { return this.messageType; } }

        /// <summary>
        /// 
        /// </summary>
        public OperationNotPossibleException()
        {
        }

        /// <summary>
        /// Crea una nueva instancia de <see cref="OperationNotPossibleException" />.
        /// </summary>
        /// <param name="message">Mensaje a mostrar.</param>
        public OperationNotPossibleException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Crea una nueva instancia de <see cref="OperationNotPossibleException" />.
        /// </summary>
        /// <param name="message">Mensaje a mostrar.</param>
        /// <param name="messageType">Tipo de mensaje que se va a mostrar</param>
        public OperationNotPossibleException(string message, string messageType)
            : base(message)
        {
            this.messageType = messageType;
        }

        /// <summary>
        /// Crea una nueva instancia de <see cref="OperationNotPossibleException" />.
        /// </summary>
        /// <param name="message">Mensaje a mostrar.</param>
        /// <param name="messageType">Tipo de mensaje que se va a mostrar</param>
        /// <param name="type">Tipo que identifica la excepción.</param>
        public OperationNotPossibleException(string message, string messageType, string type)
            : base(message)
        {
            this.messageType = messageType;
            Type = type;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="inner"></param>
        public OperationNotPossibleException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Crea una nueva instancia de <see cref="OperationNotPossibleException" />.
        /// </summary>
        /// <param name="action">Acción que se intentaba realizar.</param>
        /// <param name="entity">Entidad sobre la que de intentaba realizar la acción.</param>
        public OperationNotPossibleException(string action, IEntity entity)
            : base(String.Format(CultureInfo.InvariantCulture, "No es posible realizar la operación {0} sobre {1}", action, entity))
        {
        }

        /// <summary>
        /// Crea una nueva instancia de <see cref="OperationNotPossibleException" />.
        /// </summary>
        /// <param name="action">Acción que se intentaba realizar.</param>
        /// <param name="entity">Entidad sobre la que de intentaba realizar la acción.</param>
        public OperationNotPossibleException(string action, IEntity<Guid> entity)
            : base(String.Format(CultureInfo.InvariantCulture, "No es posible realizar la operación {0} sobre {1}", action, entity))
        {
        }

        /// <summary>
        /// Crea una nueva instancia de <see cref="OperationNotPossibleException" />.
        /// </summary>
        /// <param name="action">Acción que se intentaba realizar.</param>
        /// <param name="entity">Entidad sobre la que de intentaba realizar la acción.</param>
        public OperationNotPossibleException(string action, ICultureStringEntity<Guid> entity)
            : base(String.Format(CultureInfo.InvariantCulture, "No es posible realizar la operación {0} sobre {1}", action, entity))
        {
        }

        private OperationNotPossibleException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
