namespace Adapting.Common.Messaging
{
    /// <summary>
    /// Interfaz que representa los datos de un mensaje genérico.
    /// </summary>
    public interface IMessageData
    {
        /// <summary>
        /// Asunto del mensaje.
        /// </summary>
        string Subject { get; }

        /// <summary>
        /// Cuerpo del mensaje.
        /// </summary>
        string Body { get; }
    }
}
