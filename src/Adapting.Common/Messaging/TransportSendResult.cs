namespace Adapting.Common.Messaging
{
    /// <summary>
    /// Contiene el resultado del envío de mensajes a través de un transporte
    /// </summary>
    public class TransportSendResult
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="TransportSendResult"/>.
        /// </summary>
        /// <param name="transportName">Nombre del transporte.</param>
        public TransportSendResult(string transportName)
        {
            this.TransportName = transportName;
            this.IsSuccess = true;
            this.Error = string.Empty;
        }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="TransportSendResult"/>.
        /// </summary>
        /// <param name="transportName">Name of the transport.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="recipient">The recipient.</param>
        public TransportSendResult(string transportName, string sender, string recipient) : this(transportName)
        {
            this.Sender = sender;
            this.Recipient = recipient;
        }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="TransportSendResult"/>.
        /// </summary>
        /// <param name="transportName">Name of the transport.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="recipient">The recipient.</param>
        /// <param name="error">The error.</param>
        public TransportSendResult(string transportName, string sender, string recipient, string error)
        {
            this.TransportName = transportName;
            this.Sender = sender;
            this.Recipient = recipient;
            this.Error = error;
            this.IsSuccess = string.IsNullOrEmpty(error);
        }

        /// <summary>
        /// Obtiene o establece el nombre del transporte.
        /// </summary>
        /// <value>El nombre del transporte.</value>
        public string TransportName { get; set; }

        /// <summary>
        /// Obtiene o establece el valor que indica si el envío se ha realizado con éxito.
        /// </summary>
        /// <value>
        /// 	<c>true</c> si el envío se ha realizado con éxito; en otro caso, <c>false</c>.
        /// </value>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Obtiene o establece el remitente.
        /// </summary>
        /// <value>El remitente.</value>
        public string Sender { get; set; }

        /// <summary>
        /// Obtiene o establece el destinatario.
        /// </summary>
        /// <value>El destinatario.</value>
        public string Recipient { get; set; }

        /// <summary>
        /// Obtiene o establece el mensaje de error.
        /// </summary>
        /// <value>Mensaje de error.</value>
        public string Error { get; set; }
    }
}
