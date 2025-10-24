namespace Adapting.Common.Events
{
    /// <summary>
    /// Argumentos para los eventos de guardado de contenidos estáticos.
    /// </summary>
    public class SaveContentEventArgs : System.ComponentModel.CancelEventArgs
    {
        /// <summary>
        /// Obtiene o establece si es la primera vez que se guarda;
        /// </summary>
        public bool IsNew { get; set; }

        /// <summary>
        /// Obtiene o establece si hay que reconstruir la jerarquía
        /// </summary>
        public bool RebuildHierachie { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="SaveEventArgs"/>.
        /// </summary>
        public SaveContentEventArgs()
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
