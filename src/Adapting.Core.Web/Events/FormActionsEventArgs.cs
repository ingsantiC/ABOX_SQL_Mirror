namespace Adapting.Core.Web.Events
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;

    using Adapting.Core.Web.Models;

    /// <summary>
    /// Representa los argumentos para los eventos de acciones relacionadas
    /// </summary>
    public class FormActionsEventArgs : EventArgs
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="FormActionsEventArgs"/>.
        /// </summary>
        public FormActionsEventArgs()
        {
            Actions = new List<RelatedAction>();
        }

        public IList<RelatedAction> Actions { get; set; }

        public Controller Controller { get; set; }
    }
}
