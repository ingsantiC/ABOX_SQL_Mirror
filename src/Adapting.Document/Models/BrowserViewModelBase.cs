namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Web.Models;
    using Domain;
    using MvcContrib.Pagination;
    using Network.Web.Models;
    using NHibernate.Validator.Engine;

    public class BrowserViewModelBase : BaseViewModel, IViewModel
    {
        public virtual Guid Id { get; set; }

        public virtual IList<Folder> RootFolders { get; set; }

        public IList<Folder> Roots { get; set; }

        public IList<Folder> SelectedPathFolders { get; set; }

        public Func<Folder, bool> ExcludeFolders { get; set; }

        public IEnumerable<Folder> SubFolders { get; set; }

        public ListInfo DocumentsListInfo { get; set; }

        public ListInfo SubFoldersListInfo { get; set; }

        public ListInfo ExpectedDocsListInfo { get; set; }

        public IList<ListAction> SubfolderButtonActions { get; set; }

        public IList<ListAction> SubfolderDropDownActions { get; set; }

        public ListInfo ListInfo { get; set; }

        public string FormAction { get; set; }

        public string[] Cultures { get; set; }

        public IPagination<Folder> SubFoldersPaged { get; set; }

        public IPagination<CaseFolder> SubCaseFoldersPaged { get; set; }

        public InvalidValue[] Validate()
        {
            return new InvalidValue[] {};
        }

        public void Validate(Controller controller)
        {
            return;
        }

        /// <summary>
        /// Indica si el listado es seleccionable
        /// </summary>
        public bool IsSelectable = true;
    }
}
