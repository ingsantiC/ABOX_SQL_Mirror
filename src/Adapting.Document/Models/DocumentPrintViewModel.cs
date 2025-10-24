namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using Core.Metadata;
    using Core.Web.Models;
    using Network.Models.Portal;
    using Network.Web.Models.Contents;

    public class DocumentPrintViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        public DocumentFormViewModel DocumentFormViewModel { get; set; }

        public DocumentAnnexListViewModel DocumentAnnexListViewModel { get; set; }

        public DocumentRelationListViewModel DocumentRelationListViewModel { get; set; }

        public VersionListViewModel DocumentVersionListViewModel { get; set; }

        public StaticPermissionsViewModel PermissionsViewModel { get; set; }

        public EventLogListViewModel EventLogListViewModel { get; set; }

        public DocumentWorkflowFormViewModel DocumentWorkflowFormViewModel { get; set; }

        public IList<Schema> Schemas { get; set; }

    }
}
