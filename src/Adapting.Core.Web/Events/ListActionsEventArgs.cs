namespace Adapting.Core.Web.Events
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;

    using Models;

    ///<summary>
    /// Representa los argumentos para los eventos de acciones múltiples
    ///</summary>
    public class ListActionsEventArgs : EventArgs
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="FormActionsEventArgs"/>.
        /// </summary>
        public ListActionsEventArgs()
        {
            Actions = new List<ListAction>();
        }

        public IList<ListAction> Actions { get; set; }

        public Controller Controller { get; set; }
    }
}
