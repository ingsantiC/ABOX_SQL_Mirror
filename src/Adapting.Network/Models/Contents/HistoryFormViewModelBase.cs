namespace Adapting.Network.Models.Contents
{
    using System;
    using System.Collections.Generic;
    using Common;
    using Core.Application;
    using Core.Web.Models;

    public class HistoryFormViewModelBase<T> : FormViewModel<T, Guid> where T : PersistentObjectWithTypedId<Guid>
    {
        public override bool IsNew()
        {
            return false;
        }

        public override void UpdateItem(T item)
        {
        }

        public IList<EventLog> Events { get; set; }

        /// <summary>
        /// Obtiene o establece el número de veces que el contenido ha sido visitado.
        /// </summary>
        /// <value>El número de visitas.</value>
        public int VisitsNumber { get; set; }

        /// <summary>
        /// Obtiene o establece el número de usuairos diferentes que han visitado el contenido
        /// </summary>
        /// <value>El número de usuarios.</value>
        public int UsersNumber { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la transición que ha intentado ejecutar el documento
        /// </summary>
        public string Transition { get; set; }

        /// <summary>
        /// Indica si se deben mostrar las estadísticas de acceso al documento
        /// </summary>
        public bool ShowStats { get; set; }

    }
}
