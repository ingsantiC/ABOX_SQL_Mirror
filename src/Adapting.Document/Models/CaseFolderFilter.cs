using Adapting.Core.Web.Settings;

namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Culture;
    using Common.Util;
    using Core.Web.Models;
    using Core.Workflow;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate;
    using NHibernate.Criterion;
    using Services;

    public class CaseFolderFilter : INhViewFilter<CaseFolder>
    {
        public string FilterString { get; set; }
        public string Author { get; set; }
        public bool? IsArchived { get; set; }
        public bool? IsClosed { get; set; }
        public bool? IsCompleted { get; set; }
        public Folder Parent { get; set; }
        public string CaseFolderState { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime? MinimumCreationDate { get; set; }
        public DateTime? MaximumCreationDate { get; set; }

        public DateTime? MinimumModificationDate { get; set; }
        public DateTime? MaximumModificationDate { get; set; }

        /// <summary>
        /// Indica si al filtrar por carpeta, también se buscará en subcarpetas
        /// </summary>
        public bool IncludeSubfolders { get; set; }

        /// <summary>
        /// Indica si al filtrar por expedientes eliminados
        /// </summary>
        public bool IncludeRemoved { get; set; }

        public IList<CaseFolderType> AllCaseFolderTypes
        {
            get
            {
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                if (documentService != null)
                {
                    return documentService.FindAllCaseFolderTypes().ToList();
                }

                return new List<CaseFolderType>();
            }
        }

        public CaseFolderType CaseFolderType { get; set; }

        public string CaseFolderTypeString { get; set; }

        public string CaseFolderTypeContain { get; set; }

        public int PageSize { get; set; }

        public string TrdVersionId { get; set; }
        public IList<Workflow> AllWorkflows
        {
            get
            {
                var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

                if (workflowService != null)
                {
                    return workflowService.FindAllWorkflowsAvailableWorkflowsByEntity(CaseFolder.EntityName).ToList();
                }

                return new List<Workflow>();
            }
        }

        public Workflow Workflow { get; set; }

        public IList<StateInfo> AllStates { get; set; }

        public IDictionary<string, StateInfo> AllTraslatedStates { get; set; }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString) && string.IsNullOrEmpty(CaseFolderTypeContain) && this.Parent == null && CaseFolderType == null && this.IsArchived == null && this.IsClosed == null && this.IsCompleted == null && string.IsNullOrEmpty(CaseFolderState) && string.IsNullOrEmpty(Author) && !IncludeRemoved && MaximumCreationDate==null && MinimumCreationDate==null && MaximumModificationDate == null && MinimumModificationDate == null && TrdVersionId == null); }
        }

        public bool ShowFullFilter
        {
            get {
                return ((IsArchived.HasValue && this.IsArchived == false)
              || !string.IsNullOrEmpty(this.CaseFolderState)
              || this.Parent != null
              || this.IsArchived != null
              || this.IsClosed != null
              || this.IsCompleted != null
              || !string.IsNullOrEmpty(this.CaseFolderState)
              || !string.IsNullOrEmpty(this.Author)
              || MinimumCreationDate != null || MaximumCreationDate != null
              || MinimumModificationDate != null || MaximumModificationDate != null || TrdVersionId != null);


            }
        }

        public void Validate()
        {
        }

        public IEnumerable<CaseFolder> Apply(IEnumerable<CaseFolder> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x != null && x.Title.SingleString.RemoveAccentsAndLowercase().Contains(this.FilterString.RemoveAccentsAndLowercase()) || x != null && x.Code.RemoveAccentsAndLowercase().Contains(this.FilterString.RemoveAccentsAndLowercase()));
            }

            if (!string.IsNullOrEmpty(Author))
            {
                collection = collection.Where(x => x.Author.Equals(Author));
            }

            if (MinimumCreationDate != null)
            {
                collection = collection.Where(x => x != null && x.DateCreated >= this.MinimumCreationDate.Value.ToUniversalTime());
            }

            if (MaximumCreationDate != null)
            {
                collection = collection.Where(x => x != null && x.DateCreated <= this.MaximumCreationDate.Value.ToUniversalTime());
            }

            if (MinimumModificationDate != null)
            {
                collection = collection.Where(x => x != null && x.DateModified >= this.MinimumModificationDate.Value.ToUniversalTime());
            }

            if (MaximumModificationDate != null)
            {
                collection = collection.Where(x => x != null && x.DateModified <= this.MaximumModificationDate.Value.ToUniversalTime());
            }

            if (!string.IsNullOrEmpty(CaseFolderTypeContain))
            {
                collection = collection.Where(x =>
                    x != null && x.EntityType.Code.RemoveAccentsAndLowercase()
                        .Contains(CaseFolderTypeContain.RemoveAccentsAndLowercase()));
            }

            if (this.CaseFolderType != null)
            {
                collection = collection.Where(x => x != null && x.EntityType.Code == this.CaseFolderType.Code);
            }

            if (this.Parent != null)
            {
                collection = collection.Where(x => x.Parent == this.Parent);
            }

            if (this.IsArchived != null)
            {
                collection = collection.Where(x => x.IsArchived == this.IsArchived);
            }

            if (this.IsClosed != null)
            {
                collection = collection.Where(x => x.IsClosed == this.IsClosed);
            }

            if (this.IsCompleted != null)
            {
                collection = collection.Where(x => x.IsCompleted == this.IsCompleted);
            }
           
            return collection;
        }
        public IQueryOver<CaseFolder, CaseFolder> Apply(IQueryOver<CaseFolder, CaseFolder> query)
        {
            if (!string.IsNullOrEmpty(Author))
            {

                query = query.Where(x => x.Author == Author);
            }

            if (MinimumCreationDate != null)
            {
                query = query.Where(x => x.DateCreated >= this.MinimumCreationDate.Value.ToUniversalTime().AddMilliseconds(000));
            }

            if (MaximumCreationDate != null)
            {
                query = query.Where(x => x.DateCreated <= this.MaximumCreationDate.Value.ToUniversalTime().AddMilliseconds(999));
            }

            if (MinimumModificationDate != null)
            {
                query = query.Where(x => x.DateModified >= this.MinimumModificationDate.Value.ToUniversalTime().AddMilliseconds(000));
            }

            if (MaximumModificationDate != null)
            {
                query = query.Where(x => x.DateModified <= this.MaximumModificationDate.Value.ToUniversalTime().AddMilliseconds(999));
            }


            if (this.CaseFolderType != null)
            {
                query = query.Where(x => x.EntityType == this.CaseFolderType);
            }

            if (!string.IsNullOrEmpty(CaseFolderTypeContain))
            {
                var queryClone = query.Clone();

                var querySummary = queryClone.Fetch(x => x.EntityType).Eager.List<dynamic>().Select(x => new { Name = x.EntityType.Name.SingleString, x.Id, x.EntityType.Code });

                var collectionSummaryFiltered = querySummary.Where(x => ((string)x.Name).RemoveAccents().ToLowerInvariant().Contains(CaseFolderTypeContain.RemoveAccentsAndLowercase())
                                                                       || ((string)x.Code).RemoveAccents().ToLowerInvariant().Contains(CaseFolderTypeContain.RemoveAccentsAndLowercase())).Select(x => x.Id);

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000. Ver tiquet #4951
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    query = query.Where(x => x.Id.IsIn(collectionSummaryFiltered.ToArray()));
                }
                else
                {                    
                    ErrorMessage = "Messages, ImpreciseFilter";
                    query = query.Where(x => x.Id.IsIn(collectionSummaryFiltered.Take(2000).ToArray()));
                }                
            }

            if (this.Parent != null)
            {
                query = this.IncludeSubfolders 
                    ? query.Where(x => x.Parent.Id.IsIn(this.GetAllChildrenFolders(this.Parent).ToArray())) 
                    : query.Where(x => x.Parent == this.Parent);
            }

            if (!string.IsNullOrEmpty(FilterString))
            {
                var queryClone = query.Clone();

                var querySummary = queryClone.Select(x => x.Title,
                    x => x.Id, x => x.Code).List<object[]>()
                    .Select(properties => new
                    {
                        TitleSingleString = ((CultureString)properties[0]).SingleString,
                        Id = (Guid)properties[1],
                        Code = (String)properties[2]
                    });

                var collectionSummaryFiltered = querySummary.Where(x => x.TitleSingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())
                    || x.Code.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())).Select(x => x.Id);

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000. Ver tiquet #4951
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    query = query.Where(x => x.Id.IsIn(collectionSummaryFiltered.ToArray()));
                }
                else
                {
                    ErrorMessage = "Messages, ImpreciseFilter";
                    query = query.Where(x => x.Id.IsIn(collectionSummaryFiltered.Take(2000).ToArray()));
                }
            }

            if (this.IsArchived != null)
            {
                query = query.Where(x => x.IsArchived == this.IsArchived);
            }

            if (this.IsClosed != null)
            {
                query = query.Where(x => x.IsClosed == this.IsClosed);
            }

            if (this.IsCompleted != null)
            {
                query = query.Where(x => x.IsCompleted == this.IsCompleted);
            }

            if (!string.IsNullOrEmpty(this.CaseFolderState))
            {
                var state = this.CaseFolderState.Split(',');
                
                query = query.Where(x => x.WorkflowState.IsIn(state));
                
            }

            if (GlobalSettings.Current.UseRecycleBin)
            {
                query = IncludeRemoved ? query.Where(x => x.IsRemoved) : query.Where(x => !x.IsRemoved);
                //Se coloca la imagen de la papelera en el logo de la entidad
                if (IncludeRemoved)
                {
                    PageInfo.SetPageValues(PageInfo.EntityLogoPageKey, "RecycleBin");
                    PageInfo.SetPageValuesWithResource(PageInfo.HeaderPageKey, new[] { "Core", "Core", "Document" }, new[] { "RecycleBin", "From", "CaseFolders" });
                }
            }

            if (!string.IsNullOrEmpty(TrdVersionId))
            {
                
                Guid.TryParse(TrdVersionId, out Guid trdIdGuid);
                query = query.Where(x => x.TrdVersionId == trdIdGuid);
            }

            return query;
        }

        /// <summary>
        /// Obtiene todas los ids de todas las carpetas hijas
        /// </summary>        
        private IEnumerable<Guid> GetAllChildrenFolders(Folder folder)
        {
            var childrenFolders = new List<Guid>() { folder.Id };          

            foreach (var child in folder.Children)
            {
                var children = child.Children;

                if (children != null && children.Count > 0)
                {
                    childrenFolders.AddRange(this.GetAllChildrenFolders(child));
                }
            }

            return childrenFolders.AsEnumerable();
        }

        //ESTE MÉTODO SOLO SE HIZO PARA PRUEBAS
        private IEnumerable<Folder> GetAllChildrenFoldersF(Folder folder)
        {
            var childrenFolders = new List<Folder>() { folder};

            foreach (var child in folder.Children)
            {
                var children = child.Children;

                if (children != null && children.Count > 0)
                {
                    childrenFolders.AddRange(this.GetAllChildrenFoldersF(child));
                }
            }

            return childrenFolders.AsEnumerable();
        }

        private HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }

    }
}
