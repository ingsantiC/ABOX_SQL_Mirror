namespace Adapting.News.Models
{
    using System;
    using System.Collections.Generic;
    using Core.Metadata;
    using Core.Web.Models;
    using Domain;

    public class EventViewModel : ViewModel<Event, Guid>
    {
        public Article Article { get; set; }

        ////public IList<File> Files { get; set; }

        public IList<FieldValue> CustomFieldValues { get; set; }

        public Dictionary<string, string> CustomFields { get; set; }

        /// <summary>
        /// Obtiene o establece el filtro para el listar los eventos por fecha 
        /// </summary>
        public DateTime SearchDate { get; set; }

        public DateTime SearchStartDate { get; set; }

        public DateTime SearchEndDate { get; set; }
    }
}
