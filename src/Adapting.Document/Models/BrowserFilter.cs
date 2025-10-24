namespace Adapting.Document.Models
{
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Document.Domain;

    public class BrowserFilter
    {
        public bool CanViewArchived { get; set; }

        public bool IsActive
        {
            get
            {
                return (!string.IsNullOrEmpty(FilterString) ||
                       this.DocumentFilter.ShowFullFilter ||
                       this.FolderFilter.ShowFullFilter
                       );
            }
        }

        public SelectList Entities { get; set; }

        public string SearchIn { get; set; }

        public string FilterString { get; set; }

        public FolderFilter FolderFilter { get; set; }

        public DocumentFilter DocumentFilter { get; set; }

        public CaseFolderFilter CaseFolderFilter { get; set; }

        public bool? IsLocked { get; set; }
        
        public bool? IsArchived { get; set; }
        
        public bool? IsRecord { get; set; }

        public SelectList States { get; set; }

        public string DocumentState { get; set; }

        public string Author { get; set; }

        public DateTime? MinimumCreationDate { get; set; }

        public DateTime? MaximumCreationDate { get; set; }


        public void Validate()
        {
            
        }

        public Folder Apply(Folder folder)
        {
            var folders = folder.Folders;
            var caseFolders = folder.CaseFolders;
            var documents = folder.Documents;
            folder.Contents.Clear();

            switch (SearchIn)
            {
                case "folders":

                    this.FolderFilter.FilterString = FilterString;
                    this.CaseFolderFilter.FilterString = FilterString;

                    this.FolderFilter.MaximumCreationDate = MaximumCreationDate;
                    this.FolderFilter.MinimumCreationDate = MinimumCreationDate;

                    foreach (var folder1 in FolderFilter.Apply(folders))
                    {
                        folder.AddChildren(folder1);
                    }

                    foreach (var casefolder in CaseFolderFilter.Apply(caseFolders))
                    {
                        folder.AddChildren(casefolder);
                    }

                    if (documents != null)
                    {
                        foreach (var document in documents.Where(x => x.IsActive))
                        {
                            folder.AddChildren(document);
                        }
                    }
                    break;

                default: // documents

                    this.DocumentFilter.FilterString = FilterString;
                    this.DocumentFilter.IsArchived = IsArchived;
                    this.DocumentFilter.DocumentState = DocumentState;
                    this.DocumentFilter.IsLocked = IsLocked;
                    this.DocumentFilter.IsRecord = IsRecord;
                    this.DocumentFilter.MinimumCreationDate = MinimumCreationDate;
                    this.DocumentFilter.MaximumCreationDate = MaximumCreationDate;
                    this.DocumentFilter.Author = Author;

                    foreach (var document in DocumentFilter.Apply(documents))
                    {
                        folder.AddChildren(document);
                    }

                    if (caseFolders != null)
                    {
                        foreach (var casefolder in caseFolders)
                        {
                            folder.AddChildren(casefolder);
                        }
                    }

                    if (folders != null)
                    {
                        foreach (var folder1 in folders)
                        {
                            folder.AddChildren(folder1);
                        }
                    }

                    break;
            }

            return folder;
        }

    }
}
