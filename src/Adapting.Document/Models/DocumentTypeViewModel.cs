namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Web.Models;
    using Domain;

    [Obsolete("Utilizar DocumentTypeFormViewModel y DocumentTypeListViewModel")]
    public class DocumentTypeViewModel : ViewModel<DocumentType, Guid>
    {
        public IList<DocumentType> RootDocumentTypes { get; set; }

        public SelectList ParentsTypes { get; set; }

    }
}
