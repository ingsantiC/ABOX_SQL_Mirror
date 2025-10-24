namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using Adapting.Core.Web.Models;
    using Adapting.Document.Domain;

    public class FolderTypeListViewModel : ListViewModel<FolderType>
    {
        public bool IsNewFolderTypeEnabled { get; set; }
        public IList<FolderType> RootParents { get; internal set; }
    }
}
