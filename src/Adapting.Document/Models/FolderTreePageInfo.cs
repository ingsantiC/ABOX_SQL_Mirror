namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using Domain;

    public class FolderTreeFilter
    {
        public IList<FolderTreePageInfo> FoldersInfo { get; set; }
    }

    public class FolderTreePageInfo
    {
        public Guid Id { get; set; }
        public Folder Folder { get; set; }
        public int Page { get; set; }
    }
}
