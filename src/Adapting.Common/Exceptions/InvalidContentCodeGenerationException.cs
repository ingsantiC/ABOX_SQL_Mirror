namespace Adapting.Common.Exceptions
{
    using System;
    using System.Globalization;
    using System.Runtime.Serialization;

    /// <summary>
    /// Excepción que se debe lanzar cuando un generador de códigos de contenidos no encuentra un código valido.
    /// </summary>
    public sealed class InvalidContentCodeGenerationException : CommonException
    {
        private readonly Type codeGeneratorType;
        private readonly int times;
        private readonly Type contentType;

        /// <summary>
        /// Tipo del generador de códigos utilizado
        /// </summary>
        public Type CodeGeneratorType
        {
            get { return this.codeGeneratorType; }
        }

        /// <summary>
        /// Tipo del contenido del que se quiere generar el código
        /// </summary>
        public Type ContentType
        {
            get { return this.contentType; }
        }

        /// <summary>
        /// Numero de veces que se intentó generar el código
        /// </summary>
        public int Times
        {
            get { return this.times; }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidContentCodeGenerationException"/> class.
        /// </summary>
        /// <param name="contentType"></param>
        /// <param name="codeGeneratorTye"></param>
        /// <param name="times"></param>
        public InvalidContentCodeGenerationException(Type contentType, Type codeGeneratorTye, int times) :
            base(string.Format(CultureInfo.InvariantCulture, "Se ha intentado generar el código para {0} con el generador {1} y no genera un código valido.", contentType.Name, codeGeneratorTye.Name, times))
        {
            this.contentType = contentType;
            this.codeGeneratorType = codeGeneratorTye;
            this.times = times;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public InvalidContentCodeGenerationException(string message) : base(message) { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public InvalidContentCodeGenerationException(string message, Exception innerException) : base(message, innerException) { }

        private InvalidContentCodeGenerationException(SerializationInfo info, StreamingContext context) : base(info, context) { }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);

            info.AddValue("contentType", this.contentType);
            info.AddValue("times", this.times);
            info.AddValue("codeGeneratorType", this.codeGeneratorType);
        }
    }
}
