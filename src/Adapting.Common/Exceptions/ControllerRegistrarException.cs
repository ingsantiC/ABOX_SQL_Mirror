namespace Adapting.Common.Exceptions
{
    using System;
    using System.Globalization;
    using System.Runtime.Serialization;

    /// <summary>
    /// Captura la excepción de un controlador que no está registrado
    /// </summary>
    public class ControllerRegistrarException : CommonException
    {
         private  object controllerName;

        /// <summary>
        /// Path que ha provocado el fallo
        /// </summary>
        /// <value>Path que ha provocado el fallo</value>
        public object ControllerName
        {
            get { return this.controllerName; }
            set { controllerName = value; }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PathTooLongException"/> class.
        /// </summary>
        public ControllerRegistrarException() { }

        /// <summary>
        /// Excepcion al registrar un controlador
        /// </summary>
        /// <param name="message">Mesaje</param>
        public ControllerRegistrarException(string message) : base(string.Format(CultureInfo.InvariantCulture, "Error al registrar {0}. No se pueden registrar dos controladores con el mismo nombre.", message)) { }

        /// <summary>
        /// Excepcion al registrar un controlador
        /// </summary>
        /// <param name="message">Mensaje</param>
        /// <param name="innerException">Error</param>
        public ControllerRegistrarException(string message, Exception innerException) : base(message, innerException) { }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);

            info.AddValue("controllerName", this.controllerName);
        }
    }
}
