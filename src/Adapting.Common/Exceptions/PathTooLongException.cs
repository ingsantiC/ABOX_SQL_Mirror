namespace Adapting.Common.Exceptions
{
    using System;
    using System.Globalization;
    using System.Runtime.Serialization;

    /// <summary>
    /// Registra la excepción que la longitud de un path sea mayor que la permitida en windows
    /// </summary>
    public sealed class PathTooLongException : CommonException
    {
        private readonly object path;

        /// <summary>
        /// Path que ha provocado el fallo
        /// </summary>
        /// <value>Path que ha provocado el fallo</value>
        public object Path { get { return this.path; } }

        /// <summary>
        /// Initializes a new instance of the <see cref="PathTooLongException"/> class.
        /// </summary>
        public PathTooLongException(object path)
        {
            this.path = path;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="path"></param>
        public PathTooLongException(string message, object path) : base(string.Format(CultureInfo.InvariantCulture, "Error al copiar {0}. Ruta demasiado larga. Haga zip de una carpeta más profunda en la jerarquía de carpetas", message))
        {
            this.path = path;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        /// <param name="path"></param>
        public PathTooLongException(string message, Exception innerException, object path) : base(message, innerException)
        {
            this.path = path;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);

            info.AddValue("path", this.path);
        }
    }
}
