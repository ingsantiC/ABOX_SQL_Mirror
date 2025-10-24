using Adapting.Core.Web.Settings;

namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Culture;
    using Core.Metadata;
    using Core.Web.Models;
    using Domain;
    using Common.Util;
    using Core.Workflow;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate;
    using NHibernate.Criterion;
    using Services;
    using System.Web.Mvc;
    using System.IO;
    using Adapting.Core.Web.Extensions;

    public class DocumentFilter : INhViewFilter<Document>
    {
        public string FilterString { get; set; }

        public int PageSize { get; set; }

        public bool? IsLocked { get; set; }

        public bool? IsArchived { get; set; }

        public bool? IsRecord { get; set; }

        public string DocumentState { get; set; }
        
        public string Mode { get; set; }
        
        public IDictionary<string, string> ModeAll { get; set; }
        public DateTime? MinimumCreationDate { get; set; }

        public DateTime? MaximumCreationDate { get; set; }

        public DateTime? MinimumModificationDate { get; set; }

        public DateTime? MaximumModificationDate { get; set; }

        public DocumentType DocumentType { get; set; }

        public IDictionary<string, string> States { get; set; }

        public string Author { get; set; }

        public bool? IsNovelty { get; set; }

        public string ImportId { get; set; }

        public Folder Parent { get; set; }

        public bool IncludeSubfolders { get; set; }
        
        public bool IncludeRemoved { get; set; }

        public string ErrorMessage { get; set; }
        public string FilterDocumentType { get; set; }

        public Guid TrdVersionSelected { get; set; }
        public IList<Workflow> AllWorkflows
        {
            get
            {
                var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

                if (workflowService != null)
                {
                    return workflowService.FindAllWorkflowsAvailableWorkflowsByEntity("Document").ToList();
                }

                return new List<Workflow>();
            }
        }

        public Workflow Workflow { get; set; }

        public IList<StateInfo> AllStates { get; set; }

        public IDictionary<string, StateInfo> AllTraslatedStates { get; set; }

        public StateInfo State { get; set; }

        public IList<DocumentType> AllDocumentTypes
        {
            get
            {
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                if (documentService != null)
                {
                    return documentService.FindAllDocumentTypes().ToList();
                }

                return new List<DocumentType>();
            }
        }

        /// <summary>
        /// Indica si el filtro esta activo
        /// </summary>
        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString) && !ShowFullFilter && !IncludeRemoved); }
        }

        public bool ShowFullFilter
        {
            get
            {
                return (!(string.IsNullOrEmpty(this.DocumentState) || this.DocumentState == "all") || this.IsArchived == true || this.State != null || this.DocumentType != null || this.Workflow != null || !string.IsNullOrEmpty(this.Author)
                    || Parent != null
                    || MinimumCreationDate != null || MaximumCreationDate != null
                    || MinimumModificationDate != null || MinimumModificationDate != null
                    || (IsNovelty.HasValue && IsNovelty.Value) || !(string.IsNullOrEmpty(Mode))
                    || !string.IsNullOrEmpty(ImportId))
                    || TrdVersionSelected != null;
            }
        }

        public void Validate()
        {
        }

        public IQueryOver<Document, Document> Apply(IQueryOver<Document, Document> collection)
        {
            if (!string.IsNullOrEmpty(Author))
            {
                //Con el código comentado arriba se puede buscar el autor removiendo mayusculas y acéntos
                collection = collection.Where(x => x.Author == Author);
            }

            if (MinimumCreationDate != null)
            {
                collection = collection.Where(x => x.DateCreated >= this.MinimumCreationDate.Value.ToUniversalTime().AddMilliseconds(000));
            }

            if (MaximumCreationDate != null)
            {
                collection = collection.Where(x => x.DateCreated <= this.MaximumCreationDate.Value.ToUniversalTime().AddMilliseconds(999));
            }

            if (MinimumModificationDate != null)
            {
                collection = collection.Where(x => x.DateModified >= this.MinimumModificationDate.Value.ToUniversalTime().AddMilliseconds(000));
            }

            if (MaximumModificationDate != null)
            {
                collection = collection.Where(x => x.DateModified <= this.MaximumModificationDate.Value.ToUniversalTime().AddMilliseconds(999));
            }

            if (!string.IsNullOrEmpty(DocumentState))
            {
                switch (DocumentState)
                {
                    case "documents":
                        collection = collection.Where(x => (x.MainFile != null) && (x.IsArchived == false) && (x.IsRecord == false));
                        break;
                    case "draft":
                        collection = collection.Where(x => x.MainFile == null);
                        break;
                    case "record":
                        collection = collection.Where(x => (x.MainFile != null) && x.IsRecord && (x.IsArchived == false));
                        break;
                    case "archived":
                        collection = collection.Where(x => x.IsArchived);
                        break;
                }
            }

            if (!string.IsNullOrEmpty(FilterDocumentType))
            {

                var queryClone = collection.Clone();

                var querySummary = queryClone.Fetch(x => x.EntityType).Eager.List<dynamic>().Select(x => new { Name = x.EntityType.Name.SingleString, x.Id, x.EntityType.Code });

                var collectionSummaryFiltered = querySummary.Where(x => ((string)x.Name).RemoveAccents().ToLowerInvariant().Contains(FilterDocumentType.RemoveAccentsAndLowercase())
                                                                       || ((string)x.Code).RemoveAccents().ToLowerInvariant().Contains(FilterDocumentType.RemoveAccentsAndLowercase())).Select(x => x.Id);

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000. Ver tiquet #4951
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    collection = collection.Where(x => x.Id.IsIn(collectionSummaryFiltered.ToArray()));
                }
                else
                {
                    ErrorMessage = "Messages, ImpreciseFilter";
                    collection = collection.Where(x => x.Id.IsIn(collectionSummaryFiltered.Take(2000).ToArray()));
                }

            }

            if (this.DocumentType != null)
            {
                collection = collection.Where(x => x.EntityType == this.DocumentType);
            }

           

            if (this.State != null)
            {
                collection = collection.Where(x => x.WorkflowState == this.State.StateName);
            }

            if (IsNovelty.HasValue && IsNovelty.Value)
            {
                collection = collection.Where(x => x.DateCreated > DateTime.Now.AddMonths(-1) && x.DateCreated < DateTime.Now);
            }

            if (!string.IsNullOrEmpty(ImportId))
            {
                var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                var field = customFieldService.GetField("ImportId");

                var importedDocuments = documentService.FindAllDocumentsByFieldAndValue(field,ImportId);

                var collectionSummary = importedDocuments.Select(x => x.Title,
                   x => x.Id).List<object[]>()
                   .Select(properties => new
                   {
                       TitleSingleString = ((CultureString)properties[0]).SingleString,
                       Id = (Guid)properties[1],
                   });

                var collectionSummaryFiltered = collectionSummary.Select(x => x.Id);

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000. Ver tiquet #4951
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                }
                else
                {
                    ErrorMessage = "Messages, ImpreciseFilter";
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.Take(2000).ToArray());
                }

            }

            if (Parent != null)
            {
                collection = IncludeSubfolders
                    ? collection.Where(x => x.Parent.Id.IsIn(GetAllChildrenFolders(Parent).ToArray()))
                    : collection.Where(x => x.Parent == Parent);
            }
            if (!string.IsNullOrEmpty(Mode))
            {
                if (Mode=="In")
                {
                    collection = collection.Where(x => x.Mode == DocumentRegistryMode.In);
                }
                else if(Mode=="Out")
                {
                    collection = collection.Where(x => x.Mode == DocumentRegistryMode.Out);
                }
                else
                {
                    collection = collection.Where(x => x.Mode == DocumentRegistryMode.Normal);
                }
            } 

            if (!string.IsNullOrEmpty(FilterString))
            {
                var collectionClone = collection.Clone();

                var collectionSummary = collectionClone.Select(x => x.Title,
                    x => x.Id, x => x.Code).List<object[]>()
                    .Select(properties => new
                    {
                        TitleSingleString = ((CultureString)properties[0]).SingleString,
                        Id = (Guid)properties[1],
                        Code = (String)properties[2]
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.TitleSingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())
                   || x.Code.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())).Select(x => x.Id);

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000. Ver tiquet #4951
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                }
                else
                {
                    ErrorMessage = "Messages, ImpreciseFilter";
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.Take(2000).ToArray());                    
                }

            }

            if (TrdVersionSelected != Guid.Empty)
            {
                collection = collection.Where(x => x.TrdVersionId == TrdVersionSelected);
            }

            if (GlobalSettings.Current.UseRecycleBin)
            {
                collection = IncludeRemoved ? collection.Where(x => x.IsRemoved) : collection.Where(x => !x.IsRemoved);
                //Se coloca la imagen de la papelera en el logo de la entidad
                if (IncludeRemoved)
                {
                    PageInfo.SetPageValues(PageInfo.EntityLogoPageKey, "RecycleBin");
                    PageInfo.SetPageValuesWithResource(PageInfo.HeaderPageKey, new[] { "Core", "Core", "Document" }, new[] { "RecycleBin", "From", "Documents" });
                }
            }

            return collection;
        }

        public IEnumerable<Document> Apply(IEnumerable<Document> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x != null && x.Title.SingleString.RemoveAccentsAndLowercase().Contains(this.FilterString.RemoveAccentsAndLowercase()) || x != null && x.Code.RemoveAccentsAndLowercase().Contains(this.FilterString.RemoveAccentsAndLowercase()));
            }

            if (!string.IsNullOrEmpty(Author))
            {
                collection = collection.Where(x => x != null && x.Author.RemoveAccentsAndLowercase().Contains(this.Author.RemoveAccentsAndLowercase()));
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

            if (!string.IsNullOrEmpty(DocumentState))
            {
                switch (DocumentState)
                {
                    case "documents":
                        collection = collection.Where(x => (!x.IsDraft) && (!x.IsArchived) && (!x.IsRecord));
                        break;
                    case "draft":
                        collection = collection.Where(x => x.IsDraft);
                        break;
                    case "record":
                        collection = collection.Where(x => x.IsRecord);
                        break;
                }
            }

            if (this.IsArchived == false)
            {
                collection = collection.Where(x => !x.IsArchived);
            }

            if (this.DocumentType != null)
            {
                collection = collection.Where(x => x.EntityType == this.DocumentType);
            }

            if (this.State != null)
            {
                collection = collection.Where(x => x.WorkflowState == this.State.StateName);
            }

            if (IsNovelty.HasValue && IsNovelty.Value)
            {
                collection = collection.Where(x => x.DateCreated > DateTime.Now.AddMonths(-1) && x.DateCreated < DateTime.Now);
            }

            if (!string.IsNullOrEmpty(ImportId))
            {
                collection = collection.Where(x => x.GetFieldValue("ImportId") != null && x.GetFieldValue("ImportId").Value == ImportId);
            }

            return collection;
        }

        /// <summary>
        /// Obtiene todas los ids de todas las carpetas hijas
        /// </summary>        
        private IEnumerable<Guid> GetAllChildrenFolders(Folder folder)
        {
            var childrenFolders = new List<Guid>() { folder.Id };

            foreach (var child in folder.Children)
            {
                childrenFolders.Add(child.Id);

                if (folder.Children != null)
                {
                    childrenFolders.AddRange(this.GetAllChildrenFolders(child));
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