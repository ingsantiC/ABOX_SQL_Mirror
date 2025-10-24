namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using Core.Web.Models;
    using Adapting.Document.Domain;

    public class VersionListViewModel : BaseViewModel
    {
        public bool CanChangeDocumentTypeOnHolder { get; set; }

        public Document Document { get; set; }

        public ListInfo ListInfo { get; set; }

        public IList<Document> Versions { get; set; }

        /// <summary>
        /// Indica si el usuario actual tiene permiso para versionar documentos
        /// </summary>
        public bool CanVersionDocuments { get; set; }
    }
}
