namespace Adapting.Common.Events
{
    using System.ComponentModel;
    using System.Security.Principal;
    using Util;

    /// <summary>
    /// Argumentos para los eventos de borrado de entidades.
    /// </summary>
    public class DeleteEventArgs : CancelEventArgs
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="DeleteEventArgs"/>.
        /// </summary>
        public DeleteEventArgs()
        {
            this.Message = string.Empty;
        }

        /// <summary>
        /// Obtiene o establece el mensaje por el cual no se realiza el borrado
        /// </summary>
        /// <value>El mensaje.</value>
        public string Message { get; set; }


        /// <summary>
        /// Obtiene o establece el tipo de mensaje que se va a mostrar cuando se realiza el borrado
        /// </summary>
        public string MessageType { get; set; }

        /// <summary>
        /// Obtiene el usuario que está registrado en abox en el momento de borrar
        /// </summary>
        public IPrincipal User { get; set; }
    }
}
