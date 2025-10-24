namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Web.Models;
    using Domain;

    public class FolderListViewModel : ListViewModel<Folder>
    {
        public IList<INode> RootFolders { get; set; }

        public StaticContent DestinationFolder { get; set; }
        public StaticContent CurrentFolder { get; set; }
    }
}
