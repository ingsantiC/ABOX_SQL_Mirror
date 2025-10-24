namespace Adapting.Common.Exceptions
{
    using System;
    using System.Globalization;
    using System.Runtime.Serialization;

    ///<summary>
    /// Se utiliza cuando no se encuentra un serializador de una entidad registardo
    ///</summary>
    [Serializable]
    public class SerializerNotFoundException : CommonException
    {
        private readonly Type entityType;
        
        /// <summary>
        /// Tipo de la entidad que se está intentando serializar.
        /// </summary>
        /// <value>El tipo de la entidad.</value>
        public Type EntityType { get { return this.entityType; } }


         /// <summary>
        /// Initializes a new instance of the <see cref="SerializerNotFoundException"/> class.
        /// </summary>
        public SerializerNotFoundException() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceNotFoundException"/> class.
        /// </summary>
        /// <param name="entityType">El tipo de la entidad</param>
        public SerializerNotFoundException(Type entityType) :
            base(string.Format(CultureInfo.InvariantCulture, "No ha sido posible encontrar un serializador para la entidad {0}", entityType.Name))
        {
            this.entityType = entityType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceNotFoundException"/> class.
        /// </summary>
        /// <param name="message"></param>
        public SerializerNotFoundException(string message) : base(message) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceNotFoundException"/> class.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public SerializerNotFoundException(string message, Exception innerException) : base(message, innerException) { }

        private SerializerNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context) { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);

            info.AddValue("entityType", this.entityType);
        }
    }
}
