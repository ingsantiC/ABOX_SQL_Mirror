namespace Adapting.Common.Exceptions
{
    using System;
    using System.Globalization;
    using System.Runtime.Serialization;

    /// <summary>
    /// Sacado de http://richarddingwall.name/2008/08/17/strategies-for-resource-based-404-errors-in-aspnet-mvc/
    /// 
    /// Se usa cuando se quiere lanzar una excepción de que no se encuentra un elemento requerido (p.ej. un usuario)
    /// </summary>
    [Serializable]
    public sealed class ResourceNotFoundException : CommonException
    {
        private readonly Type resourceType;
        private readonly object resourceId;

        /// <summary>
        /// Tipo del recurso que se está intentando obtener.
        /// </summary>
        /// <value>El tipo del recurso.</value>
        public Type ResourceType { get { return this.resourceType; } }

        /// <summary>
        /// Id del recurso que se intenta obtener.
        /// </summary>
        /// <value>El id del recurso.</value>
        public object ResourceId { get { return this.resourceId; } }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceNotFoundException"/> class.
        /// </summary>
        public ResourceNotFoundException() { }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceNotFoundException"/> class.
        /// </summary>
        /// <param name="resourceType">El tipo del recurso.</param>
        /// <param name="resourceId">El id del recurso.</param>
        public ResourceNotFoundException(Type resourceType, object resourceId) :
            base(string.Format(CultureInfo.InvariantCulture, "No se puede encontrar la entidad \"{0}\" de tipo \"{1}\". Compruebe que todavía existe realmente en Abox.", resourceId, resourceType.Name))
        {
            this.resourceType = resourceType;
            this.resourceId = resourceId;
        }       

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public ResourceNotFoundException(string message) : base(message) { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public ResourceNotFoundException(string message, Exception innerException) : base(message, innerException) { }

        private ResourceNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context) { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);

            info.AddValue("resourceType", this.resourceType);
            info.AddValue("resourceId", this.resourceId);
        }
    }
}
