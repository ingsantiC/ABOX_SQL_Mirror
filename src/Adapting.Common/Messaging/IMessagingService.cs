namespace Adapting.Common.Messaging
{
    using System;
    using System.Collections.Generic;
    using Interfaces;

    /// <summary>
    /// Interfaz de servicio de envío de mensajes genérico
    /// </summary>
    public interface IMessagingService : IService
    {
        /// <summary>
        /// Envía un mensaje a un destinatatio.
        /// </summary>
        /// <param name="sender">Dirección del remitente.</param>
        /// <param name="recipient">Dirección del destinatario.</param>
        /// <param name="messageData">Datos del mensaje.</param>
        /// <returns>Devuelve true si se ha enviado correctamente.</returns>
        [Obsolete("Obsoleto porque devuelve poca información de errores de envio.")]
        bool Send(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData);

        /// <summary>
        /// Envía un mensaje a varios destinatarios.
        /// </summary>
        /// <param name="sender">Dirección del remitente.</param>
        /// <param name="recipients">Direcciones de los destinatarios.</param>
        /// <param name="messageData">Datos del mensaje.</param>
        /// <returns>Devuelve true si se ha enviado correctamente.</returns>
         [Obsolete("Obsoleto porque devuelve poca información de errores de envio.")]
        bool Send(ISingleAddress sender, IMultipleAddress recipients, IMessageData messageData);

        /// <summary>
        /// Envía un mensaje a varios destinatarios
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="recipients"></param>
        /// <param name="messageData"></param>
        /// <param name="success"></param>
        /// <returns>Los errores, si los hay, del envió de los correos se guarda en la variable Error del resultado</returns>
        TransportSendResult Send(ISingleAddress sender, IMultipleAddress recipients, IMessageData messageData, out bool success);

        /// <summary>
        /// Envía un mensaje a varios destinatarios
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="recipients"></param>
        /// <param name="messageData"></param>
        /// <param name="success"></param>
        /// <param name="fileCode"></param>
        /// <returns>Los errores, si los hay, del envió de los correos se guarda en la variable Error del resultado</returns>
        TransportSendResult Send(ISingleAddress sender, IMultipleAddress recipients, IMessageData messageData, out bool success, string fileCode);

        /// <summary>
        /// Envía un mensaje a un destinatario
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="recipient"></param>
        /// <param name="messageData"></param>
        /// <param name="success"></param>
        /// <returns>Los errores, si los hay, del envió de los correos se guarda en la variable Error del resultado</returns>
        TransportSendResult Send(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, out bool success);

        /// <summary>
        /// Envía un mensaje a un destinatario
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="recipient"></param>
        /// <param name="messageData"></param>
        /// <param name="success"></param>
        /// <param name="Emails"></param>
        /// /// <param name="contents"></param>
        /// <returns>Los errores, si los hay, del envió de los correos se guarda en la variable Error del resultado</returns>
        TransportSendResult Send(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, IDictionary<string, List<string>> Emails,IEnumerable<Guid> contents, out bool success);

        /// <summary>
        /// Envía un mensaje a un destinatario, usando la configuracion MailOutService.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="recipient"></param>
        /// <param name="messageData"></param>
        /// <param name="success"></param>
        /// <param name="Emails"></param>
        /// /// <param name="contents"></param>
        /// <returns>Los errores, si los hay, del envió de los correos se guarda en la variable Error del resultado</returns>
        TransportSendResult SendMailOut(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, IDictionary<string, List<string>> Emails, IEnumerable<Guid> contents, out bool success);

        /// Recarga la configuración del servicio de mensajeria.
        /// </summary>
        void ResetConfiguration();
        //Guarda MessageLogEntry 
        string SaveMessagingService(ISingleAddress sender, string recipient, IMessageData messageData, TransportSendResult result,Guid idContent);
        string SaveMessagingService(ISingleAddress sender, string recipient, IMessageData messageData, TransportSendResult result);
    }
}
