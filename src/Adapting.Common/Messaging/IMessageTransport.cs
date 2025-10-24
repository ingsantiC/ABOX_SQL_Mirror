using System.Collections.Generic;

namespace Adapting.Common.Messaging
{
    /// <summary>
    /// Interfaz que deben cumplir todos los mecanismos de transporte de mensajes.
    /// </summary>
    public interface IMessageTransport
    {
        /// <summary>
        /// Obtiene el nombre descriptivo del transporte.
        /// </summary>
        /// <value>Nombre del transporte.</value>
        string Name { get; }

        /// <summary>
        /// Envia un mensaje del remitente especificado al destinatario.
        /// </summary>
        /// <param name="sender">El remitente.</param>
        /// <param name="recipient">El receptor o destinatario.</param>
        /// <param name="message">El mensaje a enviar.</param>
        /// <returns>Devuelve true si el mensaje se ha enviado correctamente a través del canal.</returns>
        TransportSendResult Send(ISingleAddress sender, ISingleAddress recipient, IMessageData message);

        /// <summary>
        /// Envia un mensaje del remitente especificado al destinatario.
        /// </summary>
        /// <param name="sender">El remitente.</param>
        /// <param name="recipient">El receptor o destinatario.</param>
        /// <param name="message">El mensaje a enviar.</param>
        /// <param name="fileCode">Codigo del fichero adjunto para modificar propiedades a los office</param>
        /// /// <param name="Emails">Codigo del fichero adjunto para modificar propiedades a los office</param>
        /// <returns>Devuelve true si el mensaje se ha enviado correctamente a través del canal.</returns>
        TransportSendResult Send(ISingleAddress sender, ISingleAddress recipient, IMessageData message, string fileCode, IDictionary<string, List<string>> Emails=null);

        /// <summary>
        /// Envia un mensaje del remitente especificado al destinatario, usando la configuracion MailOutService.
        /// </summary>
        /// <param name="sender">El remitente.</param>
        /// <param name="recipient">El receptor o destinatario.</param>
        /// <param name="message">El mensaje a enviar.</param>
        /// <param name="fileCode">Codigo del fichero adjunto para modificar propiedades a los office</param>
        /// /// <param name="Emails">Codigo del fichero adjunto para modificar propiedades a los office</param>
        /// <returns>Devuelve true si el mensaje se ha enviado correctamente a través del canal.</returns>
        TransportSendResult SendMailOut(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, string fileCode, IDictionary<string, List<string>> Emails, bool isMailOut = false);

        /// <summary>
        /// Inicializa los mecanismos de transporte de mensajes.
        /// </summary>
        void ResetConfiguration();
    }
}
