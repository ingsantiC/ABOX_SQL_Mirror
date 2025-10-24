namespace Adapting.Common.XML
{
    /// <summary>
    /// Contenedor de la respuesta de validación del XML de workflow
    /// </summary>
    public class XmlValidationResponse
    {
        /// <summary>
        /// Obtiene el resultado de la validación.
        /// </summary>
        /// <value>Resultado de la validación.</value>
        public XmlValidationResult Result { get; private set; }

        /// <summary>
        /// Obtiene el mensaje de validación si ha habido error.
        /// </summary>
        /// <value>Mensaje de validación.</value>
        public string Message { get; private set; }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="XmlValidationResponse"/>.
        /// </summary>
        /// <param name="result">El resultado de la validación.</param>
        public XmlValidationResponse(XmlValidationResult result)
        {
            this.Result = result;
            this.Message = string.Empty;
        }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="XmlValidationResponse"/>.
        /// </summary>
        /// <param name="result">El resultado de la validación.</param>
        /// <param name="message">El mensaje de error de la validación.</param>
        public XmlValidationResponse(XmlValidationResult result, string message)
        {
            this.Result = result;
            this.Message = message;
        }
    }
}
