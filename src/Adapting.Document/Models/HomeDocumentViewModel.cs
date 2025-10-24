using Adapting.Core.Tasks;

namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Core.Membership;
    using Core.Metadata;
    using Core.Search;
    using Core.Web.Models;
    using Domain;

    using MvcContrib.Pagination;

    using NHibernate;

    public class HomeDocumentViewModel : BaseViewModel
    {
        public virtual Folder RootFolder { get; set; }

        public virtual EntityTypeBase RootType { get; set; }

        public IList<Folder> RootFolders { get; set; }
        
        public IList<Folder> Roots { get; set; }

        public virtual IQueryOver<Task, Task> UserTasksCreate { get; set; }

        public IPagination<Task> UserTasksCreatePaged { get; set; }

        public int UserTaskCreateCount { get; set; }

        public virtual IQueryOver<Task, Task> UserTasksPending { get; set; }

        public IPagination<Task> UserTasksPendingPaged { get; set; }

        public int UserTaskPendingCount { get; set; }

        public virtual IQueryOver<Task, Task> UserTasksSupervise { get; set; }

        public IPagination<Task> UserTasksSupervisePaged { get; set; }

        public int UserTasksSuperviseCount { get; set; }

        public virtual IQueryOver<Document, Document> UserDocuments { get; set; }


        public IPagination<Document> UserDocumentsPaged { get; set; }
        public int UserDocumentsPagedCount { get; set; }


        public int UserDocumentCount { get; set; }

        public virtual IQueryOver<Document, Document> UserDocumentNovelties { get; set; }

        public IPagination<Document> UserDocumentNoveltiesPaged { get; set; }
        public int UserDocumentNoveltiesPagedCount { get; set; }

        public int UserDocumentNoveltiesCount { get; set; }

        public virtual IQueryOver<CaseFolder, CaseFolder> UserCaseFolders { get; set; }

        public IPagination<CaseFolder> UserCaseFoldersPaged { get; set; }
        public int UserCaseFoldersPagedCount { get; set; }
        public IPagination<CaseFolder> UserCaseFoldersLastPaged { get; set; }
        public int UserCaseFoldersLastPagedCount { get; set; }

        public int UserCaseFoldersCount { get; set; }

        public virtual IList<SavedSearch> UserSearchs { get; set; }  
        public int UserSearchsCount { get; set; }

        public IList<Folder> SelectedPathFolders { get; set; }

        public Func<Folder, bool> ExcludeFolders { get; set; }

        public ListInfo ListInfo { get; set; }

        public string ThemeName { get; set; }

        public MySpaceSelector Selected { get; set; }
        
        public MySpaceTaskSelector SelectedTask { get; set; }

        public string[] Cultures { get; set; }

        public string NextCode { get; set; }

        public bool HasPermissionNewDocument { get; set; }

        public bool IsTaskManager { get; set; }

        public DocumentFormViewModel DocumentFormViewModel { get; set; }

        public ListInfo InnovationsListInfo { get; set; }
        public ListInfo DocumentsListInfo { get; set; }
        public ListInfo CaseFoldersListInfo { get; set; }
        public ListInfo SearchListInfo { get; set; }
        public ListInfo TaskCreateListInfo { get; set; }
        public ListInfo TaskPendingListInfo { get; set; }
        public ListInfo TaskSuperviseListInfo { get; set; }
        public String UserInfo { get; set; }
        public string UserPhoto { get; set; }

        public IPagination<CaseFolder> UserLastCaseFolders { get; set; }
        public IPagination<Document> UserDocumentsPagedIn { get; set; }
        public int UserDocumentsPagedInCount { get; set; }

        public IPagination<Document> UserDocumentsPagedOut { get; set; }
        public int UserDocumentsPagedOutCount { get; set; }

        public IPagination<Document> UserDocumentsPagedNormal { get; set; }
        public int UserDocumentsPagedNormalCount { get; set; }


        public IPagination<Document> UserDocumentNoveltiesPagedIn { get; set; }
        public int UserDocumentNoveltiesPagedInCount { get; set; }


        public IPagination<Document> UserDocumentNoveltiesPagedOut { get; set; }
        public int UserDocumentNoveltiesPagedOutCount { get; set; }


        public IPagination<Document> UserDocumentNoveltiesPagedNormal { get; set; }
        public int UserDocumentNoveltiesPagedNormalCount { get; set; }


        public ListInfo CaseFoldersLastListInfo { get; set; }
        public ListInfo InnovationsInListInfo { get; set; }
        public ListInfo InnovationsOutListInfo { get; set; }
        public ListInfo InnovationsNormalListInfo { get; set; }

        public ListInfo DocumentsInListInfo { get; set; }
        public ListInfo DocumentsOutListInfo { get; set; }
        public ListInfo DocumentsListNormalInfo { get; set; }

        /// <summary>
        /// Indica si hay que ocultar el explorador para el usuario actual
        /// </summary>
        public bool HideBrowser { get; set; }

        public string DefaultSearch { get; set; }

        /// <summary>
        /// Indica cuando se recalcula las entidades
        /// </summary>
        public bool ReCalculate { get; set; }
    }
}
