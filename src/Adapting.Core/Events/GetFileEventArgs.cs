namespace Adapting.Core.Events
{
    using System.ComponentModel;
    using System.Security.Principal;
    using Contents;

    public class GetFileEventArgs : CancelEventArgs
    {

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="GetFileEventArgs"/>.
        /// </summary>
        public GetFileEventArgs()
        {
            this.Message = string.Empty;
        }

        /// <summary>
        /// Obtiene o establece el mensaje por el cual no se realiza el borrado
        /// </summary>
        /// <value>El mensaje.</value>
        public string Message { get; set; }

        /// <summary>
        /// Obtiene el usuario que está registrado en abox en el momento de descargar el fichero
        /// </summary>
        public IPrincipal User { get; set; }


        /// <summary>
        /// Optiene o establece el fichero que se esta descargando.
        /// </summary>
        public StaticContent Content { get; set; }


    }
}
