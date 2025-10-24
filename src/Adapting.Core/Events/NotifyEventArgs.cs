namespace Adapting.Core.Events
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using Membership;

    public class NotifyEventArgs : CancelEventArgs
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="NotifyEventArgs"/>.
        /// </summary>
        public NotifyEventArgs()
        {
            this.Message = string.Empty;
            this.Recipients = new List<User>();
        }

        /// <summary>
        /// Obtiene o establece el mensaje por el cual no se realiza el borrado
        /// </summary>
        /// <value>El mensaje.</value>
        public string Message { get; set; }


        /// <summary>
        /// Obtiene o establece el listado de usuarios a los que se les ha enviado la notificación
        /// </summary>
        public IList<User> Recipients { get; set; }


        /// <summary>
        /// Obtiene o establece el usuario que ha enviado la notificación
        /// </summary>
        public User Sender { get; set; }
    }
    
}
