using Adapting.Archivo.Services;
using Adapting.Core.Membership;
using Adapting.Document.Services;

namespace Adapting.Archivo.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Culture;
    using Core.Web.Models;
    using Adapting.Document.Domain;
    using Common.Util;
    using Core.Workflow;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate;
    using NHibernate.Criterion;
    

    public class PendingDocumentFilter : INhViewFilter<Document>
    {
        public string FilterString { get; set; }
        public ListInfo DocumentPageInfo { get; set; }
        public int PageSize { get; set; }
        public bool? IsLocked { get; set; }
        public bool? Archivados { get; set; }
        public bool? IsAlmacenado { get; set; }
        public bool? IsRecord { get; set; }
        public string DocumentState { get; set; }
        public DateTime? MinimumCreationDate { get; set; }
        public Organization EntidadProductora { get; set; }
        public IList<Organization> Organizations { get; set; }
        public DateTime? MaximumCreationDate { get; set; }
        public DateTime? MinimumModificationDate { get; set; }
        public DateTime? MaximumModificationDate { get; set; }
        public DocumentType DocumentType { get; set; }
        public IDictionary<string, string> States { get; set; }
        public IDictionary<string, string> Archived { get; set; }
        public string ListarAlmacenados { get; set; }
        public bool ArchivoGestion { get; set; }
        public bool ArchivoHistorico { get; set; }
        public bool ArchivoCentral { get; set; }
        public string Author { get; set; }
        public bool? IsNovelty { get; set; }
        public string ImportId { get; set; }

        public IList<Workflow> AllWorkflows
        {
            get
            {
                var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
                if (workflowService != null)
                {
                    return workflowService.FindAllWorkflows().ToList();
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
            get { return !(string.IsNullOrEmpty(FilterString) && !ShowFullFilter); }
        }

        public bool ShowFullFilter
        {
            get
            {
                return (!(string.IsNullOrEmpty(this.DocumentState) || this.DocumentState == "all") || this.IsAlmacenado == true || this.State != null || this.DocumentType != null || this.Workflow != null || !string.IsNullOrEmpty(this.Author)
                    || MinimumCreationDate != null || MaximumCreationDate != null
                    || MinimumModificationDate != null || MinimumModificationDate != null
                    || (IsNovelty.HasValue && IsNovelty.Value)
                    || !string.IsNullOrEmpty(ImportId));
            }
        }

        public void Validate()
        {
        }

        public IQueryOver<Document, Document> Apply(IQueryOver<Document, Document> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                var collectionClone = collection.Clone();
                var collectionSummary = collectionClone.Select(x => x.Title,
                    x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        TitleSingleString = ((CultureString)properties[0]).SingleString,
                        Id = (Guid)properties[1],
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.TitleSingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())).Select(x => x.Id);
                collection = collection.Where(x => x.Id.IsIn(collectionSummaryFiltered.ToArray()));
            }

            if (!string.IsNullOrEmpty(Author))
            {
                var collectionClone = collection.Clone();
                var collectionSummary = collectionClone.Select(x => x.Author,
                    x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        Author = ((string)properties[0]),
                        Id = (Guid)properties[1],
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.Author.RemoveAccentsAndLowercase().Contains(this.Author.RemoveAccentsAndLowercase())).Select(x => x.Id);
                collection = collection.Where(x => x.Id.IsIn(collectionSummaryFiltered.ToArray()));
            }

            if (MinimumCreationDate != null)
            {
                collection = collection.Where(x => x.DateCreated > this.MinimumCreationDate.Value.ToUniversalTime());
            }

            if (MaximumCreationDate != null)
            {
                collection = collection.Where(x => x.DateCreated < this.MaximumCreationDate.Value.ToUniversalTime());
            }

            if (MinimumModificationDate != null)
            {
                collection = collection.Where(x => x.DateModified > this.MinimumModificationDate.Value.ToUniversalTime());
            }

            if (MaximumModificationDate != null)
            {
                collection = collection.Where(x => x.DateModified < this.MaximumModificationDate.Value.ToUniversalTime());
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
                        collection = collection.Where(x => x.IsRecord);
                        break;
                    case "archived":
                        collection = collection.Where(x => x.IsArchived);
                        break;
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

            if(IsAlmacenado==true)
            {
                collection = collection.Where(x => x.IsArchived);
            }
            return collection;
        }

        public IEnumerable<Document> Apply(IEnumerable<Document> collection)
        {   var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            collection = documentService.FindAllDocuments();

            if (EntidadProductora != null)
            {
                collection = archivoService.GetDocumentsToArchive(collection, EntidadProductora);
            }
            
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
                collection = collection.Where(x => x != null && x.DateCreated > this.MinimumCreationDate.Value.ToUniversalTime());
            }

            if (MaximumCreationDate != null)
            {
                collection = collection.Where(x => x != null && x.DateCreated < this.MaximumCreationDate.Value.ToUniversalTime());
            }

            if (MinimumModificationDate != null)
            {
                collection = collection.Where(x => x != null && x.DateModified > this.MinimumModificationDate.Value.ToUniversalTime());
            }

            if (MaximumModificationDate != null)
            {
                collection = collection.Where(x => x != null && x.DateModified < this.MaximumModificationDate.Value.ToUniversalTime());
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

            if(Archivados==false)
            {
                collection = collection.Where(x => !x.IsArchived);
            }

            if (ArchivoCentral)
            {
              
                collection = archivoService.GetDocuments(collection, "Doc.DatosUbicFisica.AlmacenAC");
            }
            if (ArchivoHistorico)
            {
                collection = archivoService.GetDocuments(collection, "Doc.DatosUbicFisica.AlmacenAH");
            }
            if (ArchivoGestion)
            {
                
                collection = archivoService.GetDocuments(collection, "Doc.DatosUbicFisica.AlmacenAG");
            }

            if (!string.IsNullOrEmpty(ListarAlmacenados))
            {
                switch (ListarAlmacenados)
                {
                    case "NoArchived":
                        collection = archivoService.FindDocumentArchived(collection.ToList(), false);
                        break;
                    case "archived":
                        collection = archivoService.FindDocumentArchived(collection.ToList(), true);
                        break;                 
                }
            }
            collection = archivoService.GetDocumentToArchive(collection.ToList());
            return collection;
        }
    }
}