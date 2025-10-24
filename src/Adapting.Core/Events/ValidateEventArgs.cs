namespace Adapting.Core.Events
{
    using System.ComponentModel;
    using System.Web.Mvc;

    public class ValidateEventArgs : CancelEventArgs
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="ValidateEventArgs"/>.
        /// </summary>
        public ValidateEventArgs(Controller controller)
        {
            this.Controller = controller;
            this.Message = string.Empty;
        }

        /// <summary>
        /// Obtiene o establece el mensaje por el cual no se realiza el borrado
        /// </summary>
        /// <value>El mensaje.</value>
        public Controller Controller { get; set; }
        /// <summary>
        /// Obtiene o establece el mensaje por el cual no se realiza el borrado
        /// </summary>
        /// <value>El mensaje.</value>
        public string Message { get; set; }
    }
}