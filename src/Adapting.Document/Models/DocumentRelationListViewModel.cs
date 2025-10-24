namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Web.Models;
    using Domain;
    using Helpers;

    public class DocumentRelationListViewModel : ListViewModel<ContentRelation>
    {
        public bool CanChangeDocumentTypeOnHolder { get; set; }

        public Document Item { get; set; }

        public IList<Document> RelatedDocuments { get; set; }
        public IList<DocumentRelationGridItem> GridItems { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la transición que ha intentado ejecutar el documento
        /// </summary>
        public string Transition { get; set; }
    }
}
