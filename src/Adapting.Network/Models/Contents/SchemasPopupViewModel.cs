namespace Adapting.Network.Models.Contents
{
    using Core.Metadata;
    using System.Collections.Generic;
    using Dialogs;
    using System;

    public class SchemasPopupViewModel : DialogViewModel<Schema>
    {
        /// <summary>
        /// Obtiene o establece los esquemas seleccionados propios
        /// </summary>
        public IList<Schema> SelectedSchemas { get; set; }

        /// <summary>
        /// Obtiene o establece los esquemas seleccionados que vienen heredados de tipos padres del actual
        /// </summary>
        public IList<Schema> InheritedSelectedSchemas { get; set; }

        public string Entity { get; set; }
        public IList<Schema> AllSchemas { get; set; }

        public String EntityTypeId { get; set; }

        public string SelectedIds { get; set; }

        public bool SinglePopup { get; set; }

    }
}
