namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Web.Models;
    using Domain;

    public class FolderViewModel : ViewModel<Folder, Guid>
    {
        public IList<StaticContent> RootFolders { get; set; }

        public List<StaticContent> RootClasses { get; set; }
    }
}
