namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Web.Models;
    using Domain;
    using Helpers;

    public class CaseFolderRelationListViewModel : ListViewModel<ContentRelation>
    {
        public CaseFolder Item { get; set; }

        public IList<CaseFolder> RelatedCaseFolders { get; set; }
        public IList<CaseFolderRelationGridItem> GridItems { get; set; }

    }
}
