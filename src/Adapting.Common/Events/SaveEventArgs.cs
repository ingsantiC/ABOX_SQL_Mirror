namespace Adapting.Common.Events
{
    /// <summary>
    /// Argumentos para los eventos de guardado de entidades.
    /// </summary>
    public class SaveEventArgs : System.ComponentModel.CancelEventArgs
    {
        /// <summary>
        /// Obtiene o establece si es la primera vez que se guarda;
        /// </summary>
        public bool IsNew { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="SaveEventArgs"/>.
        /// </summary>
        public SaveEventArgs()
        {
            this.Message = string.Empty;
        }

        /// <summary>
        /// Obtiene o establece el mensaje por el cual no se puede realizar el guardado de una entidad.
        /// </summary>
        /// <value>El mensaje.</value>
        public string Message { get; set; }
    }
}
