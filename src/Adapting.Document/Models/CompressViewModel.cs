namespace Adapting.Document.Models
{
    using Adapting.Document.Domain.Compress;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Web.Mvc;
    using Adapting.Core.Metadata;
    using Adapting.Document.Services;
    using Core.Web.Models;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate;
    using Adapting.Core.Membership;
    using Adapting.Document.Helpers;
    using Adapting.Core.Web.Extensions;
    using System.Linq;
    using MvcContrib.Pagination;

    public class CompressViewModel : ListViewModel<CompressViewerEntity>
    {
        public  string Entity { get; set; }
        public string MessageDocCompress { get; set; }
        public string MessageFolderCompress { get; set; }
        public int cfVolumeSize { get; set; }
        public UrlHelper Url { get; set; }
        public IPagination<FolderCompressed> PageFolderCompress { get; set; }
        public  IPagination  <Document> PageItemsDoc { get; set; }
        public IPagination<DocumentCompressed > PageItemsCompres { get; set; }
        public List  <CompressViewerEntity> Listado { get; set; }
        public CaseFolder  Casefolder { get; set; }
        public FolderCompressed folderCompressed { get; set; }
        public bool ExistsRiskLevelCheckCompressed { get; set; }
        public List<CompressViewerFolder> Folders { get; set; }
        public IAuthorizationService _authorizationService;
        
        public DateTime? DateContra = null;
        public string TitleVisor {get;set;}
        public string FolderCode { get; set; }
        public Guid FolderId { get; set; }
        public bool HasAboxIdFolder { get; set; }
        public string FolderType { get; set; }
        public MasterList DocTypesList { get; set; }
        public int pageSize { get; set; }
        public IList<MvcHtmlString> htmlFields { get; set; }
        public CompressSearchViewModel searchModel { get; set; }
        public bool showFolderColumn { get; set; }
        public bool showGridRelations { get; set; }
        public SelectList TrdVersions { get; set; }
        public IList<Trd> RootsTrd { get; set; }
        public bool ShowTrdTree { get; set; }
        public string SelectedTrdVersion { get; set; }
        public TrdVersion TrdVersion { get; set; }
        public string SelectedEntitySubserie { get; set; }
        public bool HideSearchForm { get; set; }
        public bool ExistsTrdSelected { get; set; }
        public IAuthorizationService AuthorizationService
        {
            get
            {
                return _authorizationService ??
                    (_authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>());
            }
        }
        public int TotalIntems
        {
            get
            {
                int total = 0;
                if (PageItemsDoc != null)
                {
                    total = PageItemsDoc.TotalItems;
                }
                if (PageItemsCompres != null)
                {
                    total = total + PageItemsCompres.TotalItems;
                }
                return total;
            }
        }
        private ICompressService CompressService
        {
            get
            {
                return ServiceLocator.Current.GetInstance<ICompressService>();
            }
        }


        public MvcHtmlString Breadcrumb(string id)
        {
            StringBuilder result = new StringBuilder();

            if (Guid.TryParse(id, out Guid _id)) {
                var trdService = ServiceLocator.Current.GetInstance<ITrdService>();

                var entity = trdService.GetTrd(_id);

                if (entity != null)
                {
                    result.AppendLine("<nav aria-label=\"breadcrumb\">");
                    result.AppendLine("<ol id=\"subserie\" class=\"breadcrumb\">");
                    LoadParents(entity, result);
                    result.AppendLine(string.Format("<li class=\"breadcrumb-item active\" aria-current=\"page\">[{0}] {1}</li>", entity.Code, entity.Name));
                }
            }

            return new MvcHtmlString(result.ToString());
        }

        private void LoadParents(Trd entity, StringBuilder result)
        {
            if (entity != null && entity.Parent != null)
            {
                LoadParents(entity.Parent, result);

                result.AppendLine(string.Format("<li class=\"breadcrumb-item\" aria-current=\"page\">[{0}] {1}</li>", entity.Parent.Code, entity.Parent.Name));
            }
        }

    

    }
}
