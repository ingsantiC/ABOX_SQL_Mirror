

using FluentNHibernate.Conventions;
using FluentNHibernate.Utils;
using Lucene.Net.Documents;
using Lucene.Net.Search.Function;
using NHibernate.Linq;
using NHibernate.Util;
using Adapting.Network.Controllers;

namespace Adapting.Document.Controllers
{
    using Adapting.Document.Domain.Compress;
    using Adapting.Network.Services;
    using Adapting.Network.Web.Models;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Adapting.Common.Attributes;
    using Adapting.Common.Exceptions;
    using Adapting.Common.Interfaces;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.ActionFilters;
    using Adapting.Core.Web.Controllers;
    using Adapting.Core.Web.Models;
    using Adapting.Document;
    using Adapting.Document.Domain;
    using Adapting.Document.Services;
    using Microsoft.Practices.ServiceLocation;
    using System.Drawing;
    using Adapting.Common.Util;
    using System.Web;
    using Adapting.Document.Models;
    using Adapting.Network.Web.Helpers;
    using Adapting.Core.Web.Settings;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Application;
    using Adapting.Common.Providers;
    using Lucene.Net.Search;
    using Lucene.Net.Analysis.Standard;
    using Lucene.Net.QueryParsers;
    using System.Diagnostics; 
    using MvcContrib.Pagination;
    using System.Security.Principal;
    using Adapting.Common;
    using System.Web.Mvc.Html;
    using Adapting.Core.Web.Metadata;
    using NHibernate.Criterion;
    using NHibernate;
    using System.Text.RegularExpressions;
    using Ionic.Zip;
    using System.Xml.Serialization;
    using Adapting.Document.Serializers;
    using System.Xml;
    using Adapting.Document.Helpers;
    using System.Configuration;
    using Network.Controllers;
    using Adapting.Network.Helpers.Parsers;
    using iTextSharp.text.pdf;
    using System.Collections;
    using System.Reflection;
    using Adapting.Core.Search;
    using Adapting.Core.Web.Helpers;
    using Adapting.Network.Models;
    using Adapting.Core.Data;
    using Microsoft.AspNet.SignalR;
    using Adapting.Common.Serializers;
    using Adapting.Document.Utils;
    using System.Threading.Tasks;
    using Adapting.Core.Workflow;
    using Adapting.Common.Data;

    [Area("Document")]
    [ManagesEntity("Compress")]
    public class CompressController : CommonController<CaseFolder, Guid, CompressListViewModel, CompressFormViewModel>
    {
        private IUserService _UserService;

        private IUserService UserService
        {
            get { return _UserService ?? (_UserService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }
        private IAuthorizationService _authorizationService;
        private IAuthorizationService authorizationService
        {
            get { return _authorizationService  ?? (_authorizationService  = ServiceLocator.Current.GetInstance<IAuthorizationService >()); }
        }
        private IRepositoryService _RepositoryService;

        private IRepositoryService repositoryService
        {
            get { return _RepositoryService ?? (_RepositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>()); }
        }

        private IDocumentService _DocumentService;

        private IDocumentService DocumentService
        {
            get { return _DocumentService ?? (_DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>()); }
        }

        private ICustomFieldService _FieldService;

        private ICustomFieldService FieldService
        {
            get { return _FieldService ?? (_FieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); }
        }

        private ICompressService _CompressService;

        private ICompressService CompressService
        {
            get { return _CompressService ?? (_CompressService = ServiceLocator.Current.GetInstance<ICompressService>()); }
        }

        private ICompressService _FolderServiceCompressed;

        private ICompressService FolderServiceCompressed
        {
            get { return _FolderServiceCompressed ?? (_FolderServiceCompressed = ServiceLocator.Current.GetInstance<ICompressService>()); }
        }

        private IFolderService _FolderService;

        private IFolderService FolderService
        {
            get { return _FolderService ?? (_FolderService = ServiceLocator.Current.GetInstance<IFolderService>()); }
        }

        private IConfigurationService _ConfigurationService;
        private IConfigurationService ConfigurationService
        {
            get { return _ConfigurationService ?? (_ConfigurationService = ServiceLocator.Current.GetInstance<IConfigurationService>()); }
        }

        private ITrdVersionService _trdVersionService;

        private ITrdVersionService TrdVersionService
        {
            get
            {
                return _trdVersionService ??
                    (_trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
            }
        }

        private ITrdService _trdService;

        private ITrdService TrdService
        {
            get
            {
                return _trdService ??
                    (_trdService = ServiceLocator.Current.GetInstance<ITrdService>());
            }
        }

        private IContentRepository<Document> _DocumentRepository;
        private IContentRepository<Document> DocumentRepository
        {
            get { return this._DocumentRepository ?? (this._DocumentRepository = ServiceLocator.Current.GetInstance<IContentRepository<Document>>()); }
        }

        private IWorkflowService _WorkflowService;
        private IWorkflowService WorkflowService
        {
            get { return this._WorkflowService ?? (this._WorkflowService = ServiceLocator.Current.GetInstance<IWorkflowService>()); }
        }

        private IDbSession dbSession;
        public IDbSession DbSession
        {
            get { return dbSession ?? (dbSession = new Common.NH.BurrowDbSession()); }
            set { this.dbSession = value; }
        }

        private static IContentService _contentService;
        private static IContentService ContentService
        {
            get
            {
                return _contentService ??
                       (_contentService = ServiceLocator.Current.GetInstance<IContentService>());
            }
        }

        protected override void OnList(CompressListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IViewFilter<CaseFolder> BindFilter()
        {
            return null;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListRightTabs(CompressListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListLeftTabs(CompressListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override CaseFolder LoadItem(CompressFormViewModel model)
        {
            return null;
        }

        public List<string> listTypeDoc = new List<string>();
        public List<string> listTypeDocDate = new List<string>();
        List<string> listTypesDocWSDateFilter = new List<string>();
        List<string> listTypesDocWS = new List<string>();

        protected override void LoadFormModelData(CompressFormViewModel model)
        {
            var code = model.codeCaseFolder;
        }

        protected override void OnNew(CompressFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnEdit(CompressFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnSave(CompressFormViewModel model, CaseFolder item)
        {
            throw new NotImplementedException();
        }

        protected override void OnDelete(CompressFormViewModel model, CaseFolder item)
        {
            throw new NotImplementedException();
        }

        protected override void OnShow(CompressFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(CompressFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(CompressFormViewModel model)
        {
            return new ListAction("List", "Cancel");
        }

        protected override IList<RelatedAction> GetFormRightTabs(CompressFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(CompressFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(CompressFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        [HttpPost]
        [IsVisible]
        [RequiresPermission("View")]
        [ValidateInput(true)]
        public ActionResult SearchCompress(FormCollection formData)
        {
            var searchModel = new CompressSearchViewModel();
            
            GetFormOrQueryData(searchModel, formData);

            searchModel.MetadataCriterias = new List<MetadataCriteria>();

            foreach (var key in formData.AllKeys.Where(x=> x.StartsWith("fieldValue_")))
            {
                int fieldId;
                if (int.TryParse(key.Replace("fieldValue_", String.Empty), out fieldId))
                {
                    searchModel.MetadataCriterias.Add(new MetadataCriteria(fieldId, formData[key], "", ""));
                }
            }

            foreach (var key in formData.AllKeys.Where(x => x.StartsWith("specialFValue_")))
            {
                dynamic elementSelected = JsonConvert.DeserializeObject(formData[key]);
                if (elementSelected != null)
                {
                    int fieldId;
                    var id = elementSelected.id.Value;
                    var code = elementSelected.code.Value;
                    if (int.TryParse(key.Replace("specialFValue_", String.Empty), out fieldId))
                    {
                        searchModel.MetadataCriterias.Add(new MetadataCriteria(fieldId, formData[key], id, code));
                    }
                }
            }

            if (!searchModel.CFCode.IsNullOrEmpty())
            {
                return ViewCompress(searchModel);
            }

            return ViewWithoutParent(searchModel);

        }

        [HttpPost]
        [IsVisible]
        [RequiresPermission("View")]
        [ValidateInput(true)]
        public ActionResult SearchCompressFolder(FormCollection formData)
        {
            var searchModel = new CompressSearchViewModel();

            GetFormOrQueryData(searchModel, formData);

            searchModel.MetadataCriterias = new List<MetadataCriteria>();

            return ViewCompressFolder(searchModel);
        }

        [HttpPost]
        [IsVisible]
        [RequiresPermission("View")]
        [ValidateInput(true)]
        public ActionResult SearchRelatedDocuments(FormCollection formData)
        {
            var documentCode = formData["docRelationCode"];
            var relations = formData["relatedDocs"];
            string[] relatedIdDoc;

            var model = new CompressViewModel();
            model.Listado = new List<CompressViewerEntity>();
            model.searchModel = new CompressSearchViewModel();

            model.showFolderColumn = true;
            var docTypesList = CustomFieldService.GetMasterList("SearchTypesCompress");
            model.DocTypesList = docTypesList;
            model.htmlFields = new List<MvcHtmlString>();
            var document = CompressService.GetDocumentCompressed(documentCode);

            if (document != null)
            {
                List<DocumentCompressed> documentsRelated = new List<DocumentCompressed>();
                relatedIdDoc = relations.Split('|');
                model.showGridRelations = true;
                if (relatedIdDoc.Length > 0)
                {
                    //Obtener documentos relacionados
                    foreach (var docId in relatedIdDoc)
                    {
                        if (!String.IsNullOrWhiteSpace(docId))
                        {
                            DocumentCompressed docRelated = null;
                            try
                            {
                                var id = new Guid(docId);
                                docRelated = CompressService.GetDocumentCompressed(id);
                            }
                            catch 
                            {
                                docRelated = CompressService.GetDocumentCompressed(docId);
                            }
                            if (docRelated != null)
                            {
                                documentsRelated.Add(docRelated);
                            }
                        }
                    }
                }
                if (!documentsRelated.Any())
                {
                    model.searchModel.ResultMsgRelations = this.Resource("Messages, NotFoundRelatedDocuments");
                }
                //agregamos el documento que contiene las relaciones a la lista
                documentsRelated.Add(document);
                //rutas base de los documentos comprimidos
                var compressRootPath = CompressService.GetRootPath();
                var compressAnnexesPath = CompressService.GetAnnexesRootPath();

                var resultDocumentsC = documentsRelated.ToList().Select(x => new CompressViewerEntity()
                {
                    Id = x.Id,
                    Code = x.Code,
                    Title = x.Name,
                    VersionLabel = x.VersionLabel,
                    Author = x.Author,
                    FilePath = !x.DocumentFilePath.IsNullOrEmpty() ? x.DocumentFilePath : string.Empty,
                    NameType = x.DocumentTypeCompressed != null ? x.DocumentTypeCompressed.Name : x.TrdId != Guid.Empty ? x.Trd.Name : string.Empty,
                    DocumentTypeCode = x.DocumentTypeCompressed != null ? x.DocumentTypeCompressed.Code : x.TrdId != Guid.Empty ? x.Trd.Code : string.Empty,
                    MimeType = !x.MimeType.IsNullOrEmpty() ? x.MimeType : !x.DocumentFilePath.IsNullOrEmpty() ? MimeHelper.MimeType(x.DocumentFilePath) : string.Empty,
                    DateRad = x.DateCreated,
                    FileRootPath = compressRootPath,
                    DownloadLink = CompressedSearchModule.GetDownloadLink(x, Url, compressRootPath),
                    DownloadLinkAnnexes = CompressedSearchModule.GetDownloadLinkAnnexes(x, Url, compressAnnexesPath),
                    AnnexesFilePath = CompressedSearchModule.GetAnnexesFilePath(x, Url, compressAnnexesPath),
                    DocumentRelations = !x.DocumentRelations.IsNullOrEmpty() ? x.DocumentRelations : string.Empty,
                    ExistZipRoutes = !x.DocumentFilePath.IsNullOrEmpty() || !x.AnnexesZipFilePath.IsNullOrEmpty() || !x.VersionsZipFilePath.IsNullOrEmpty()
                            || !x.MetadataFilePath.IsNullOrEmpty() || !x.AnnexesFilePath.IsNullOrEmpty(),
                    FolderId = x.FolderCompressed != null ? x.FolderCompressed.Id : Guid.Empty,
                    FolderCode = x.FolderCompressed != null ? x.FolderCompressed.Code : string.Empty,
                    FolderTitle = x.FolderCompressed != null ? x.FolderCompressed.Name : string.Empty,
                    FolderType = x.FolderCompressed != null && x.FolderCompressed.FolderTypeCompressed != null ?
                            x.FolderCompressed.FolderTypeCompressed.Entity :
                            x.FolderCompressed != null && x.FolderCompressed.TrdId != Guid.Empty ? x.FolderCompressed.Trd.EntityTypeRef.Entity : "casefolder",
                    ExistFolder = x.FolderCompressed != null && DocumentService.GetFolder(x.FolderCompressed.AboxId) != null,
                    RelationsSource = x.Code == document.Code,
                    Descent = "abox-compressed"
                });

                if (resultDocumentsC != null)
                {
                    model.Listado.AddRange(resultDocumentsC);
                }
            }

            return View("ViewCompress", model);
        }
        bool ExistsRiskLevelCheckCompressed(string  type,string Author, string  LevelRiskCode)
        { 
            bool exists = false;
            var sesion = User.Identity.Name;
            if (sesion.ToLower() != Author.ToLower())
            {
                if (sesion.ToLower() == "partner" || sesion.ToLower() == "super")
                {
                    return exists ;
                }
                var usuario = UserService.FindUserByUserName(Author);
                if (usuario == null)
                {
                    exists = CompressService.ExistsRiskLevelCheckCompressed(type, LevelRiskCode, Author, null, null);                
                }
                else
                {
                    var roles = usuario?.Roles.Select(x => new Role
                    {
                        Code = x.Code
                    }).ToArray();
                    var organizations = UserService.GetOrganizationsByRolList(usuario.Roles.ToList()).ToList().Select(x => new Organization
                    {
                        Code = x.Code
                    }).ToArray();
                    exists = CompressService.ExistsRiskLevelCheckCompressed(type, LevelRiskCode, usuario.UserName, roles, organizations);                  
                }                
            }
            return exists;
        }

        [HttpGet]
        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult SearchFromCasefolder(string code, string type)
        {
           
           

            var searchModel = new CompressSearchViewModel();
            
            GetFormOrQueryData(searchModel, null);

            searchModel.MetadataCriterias = new List<MetadataCriteria>();
            searchModel.CFCode = code;
            searchModel.DocType = type;

            return ViewCompress(searchModel);
        }

        [HttpGet]
        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult SearchFromDocType(string code, string daysback)
        {
            var searchModel = new CompressSearchViewModel();
            
            GetFormOrQueryData(searchModel, null);

            searchModel.SearchFromDocType = true;
            int numDaysBack;
            int.TryParse(daysback, out numDaysBack);
            searchModel.DaysBack = numDaysBack;
            searchModel.MetadataCriterias = new List<MetadataCriteria>();

            if (!searchModel.ShowTrdTree)
            {
                var docTypesList = CustomFieldService.GetMasterList("SearchTypesCompress");
                MasterListElement docType = null;

                if (docTypesList != null)
                {
                    docType = docTypesList.ListElements.Where(x => x.Code == code).FirstOrDefault();
                }
                if (docType != null)
                {
                    searchModel.DocType = code;
                }
            }
            else
            {
                var trdEntity = GetTrdEntity(searchModel.SelectedTrdVersion, code);

                if (trdEntity != null)
                {
                    searchModel.DocType = trdEntity.Code;
                }
            }

            return EmptyViewCompress(searchModel, "");
        }

        [RequiresPermission("View")]
        public ActionResult ViewCompressFolder(CompressSearchViewModel searchModel)
        {
            var model = new CompressViewModel();

            model.ShowTrdTree = searchModel.ShowTrdTree;
            model.SelectedEntitySubserie = searchModel.SelectedEntitySubserie;
            model.SelectedTrdVersion = searchModel.SelectedTrdVersion;
            TrdVersion trdVersion = null;

            model.showFolderColumn = true;

            bool isLast = false;
            bool isMiddle = false;
            bool isCurrent = false;

            var helper = GetHtmlHelper(this);

            var trdVersions = TrdVersionService.TrdVersions.Where(x => (x.IsTVD || x.IsValid) && !x.IsHidden).Select(x => new
            {
                Value = x.Id.ToString(),
                Text = string.Format("{0} (v {1}){2}", x.Name, x.VersionLabel, x.IsValid && x.IsActive ? "-" + helper.Resource("Core, Active") : string.Empty)
            }); 

            if (string.IsNullOrEmpty(searchModel.SelectedTrdVersion))
            {
                searchModel.SelectedTrdVersion = trdVersions.FirstOrDefault()?.Value;
            }

            trdVersion = GetTrdVersion(searchModel.SelectedTrdVersion);

            model.TrdVersions = new SelectList(trdVersions, "Value", "Text", searchModel.SelectedTrdVersion);

            isLast = trdVersion.IsTVD && !trdVersion.IsValid;
            isMiddle = trdVersion.IsTVD && trdVersion.IsValid;
            isCurrent = !trdVersion.IsTVD && trdVersion.IsValid;
            
            model.Folders = new List<CompressViewerFolder>();

            var serieTypeToSearch = "";
            var serieTypeSearch = false;
            const bool metadataSearch = false;
            DateTime? minDateTime = null;
            DateTime? maxDateTime = null;
            Trd trdEntity = null;

            if (!string.IsNullOrEmpty(searchModel.MinDate) && DateTime.TryParse(searchModel.MinDate, out var minimunDate))
            {
                minDateTime = minimunDate;
            }

            if (!string.IsNullOrEmpty(searchModel.MaxDate) && DateTime.TryParse(searchModel.MaxDate, out var maximumDate))
            {
                maxDateTime = maximumDate;
            }

            // si la showTrdTree == true, mirar con la version donde debe buscar el tipo
            if (!string.IsNullOrEmpty(searchModel.SelectedEntitySubserie))
            {
                serieTypeToSearch = searchModel.SelectedEntitySubserie;
                serieTypeSearch = true;

                trdEntity = GetTrdEntity(searchModel.SelectedTrdVersion, serieTypeToSearch);
            }

            if (serieTypeSearch || metadataSearch || minDateTime != null || maxDateTime != null || !string.IsNullOrWhiteSpace(searchModel.Author) ||!string .IsNullOrEmpty (searchModel .Name )|| !string.IsNullOrWhiteSpace(searchModel.CFCode))
            {
                             
                int.TryParse(ConfigurationService.GetConfigurationEntry("Network", "CaseFolderVolumeSize").Value, out int cfVolumeSize);
                cfVolumeSize = cfVolumeSize * 4;
                IPagination foldersModel = null;

                if (isCurrent || isMiddle)
                {
                    foldersModel = GetFoldersModelTrd(2000, serieTypeSearch, serieTypeToSearch, searchModel, trdVersion);
                }

                // rutas base de los documentos
                var compressRootPath = CompressService.GetRootPath();
                var compressAnnexesPath = CompressService.GetAnnexesRootPath();
                var documentRootPath = repositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath;

                #region llenar visor datos de abox
                if (foldersModel != null)
                {
                    if (foldersModel.TotalItems >= 2000)
                    {
                        searchModel.ResultMsgDocs = this.Resource("Messages, UnspecificSearch");
                    }

                    foreach (Folder folder in foldersModel)
                    {
                        model.Folders.Add(new CompressViewerFolder()
                        {
                            Id = folder.Id,
                            Code = folder.Code,
                            
                            Title = folder.Title.ToString(),
                            Author = folder.Author,
                            NameType = folder.EntityType.Name.ToString(),
                            FolderTypeCode = folder.EntityType.Code,
                            DateCreated = folder.DateCreated,
                            ParentId = folder.Parent != null ? folder.Parent.Id : Guid.Empty,
                            ParentEntity = folder.Parent?.EntityType?.Entity,
                            ParentCode = folder.Parent?.Code,
                            Entity = folder.EntityType?.Entity,
                            ParentTitle = folder.Parent?.Title.ToString(),
                            Descent = "abox"
                        });
                    }
                }
                #endregion

                #region llenar visor con datos compactados de abox

               IQueryOver<FolderCompressed> compressedFolders = null;
                model.searchModel = searchModel;

                if (isLast || isMiddle)
                {
                    compressedFolders = GetFoldersCompressModelTrd(cfVolumeSize, serieTypeSearch, serieTypeToSearch, metadataSearch, searchModel, trdVersion);
                }
                var FolderCount = compressedFolders != null ? compressedFolders.RowCount() : 0;
                if (FolderCount > 0 && FolderCount <= cfVolumeSize)// compressedFolders != null)
                {

                    var resultFoldersC = compressedFolders.List().Select(x => new CompressViewerFolder()
                    {
                        Id = x.Id,
                        LevelRisk = authorizationService.GetLevelRiskAssign("Folder", x.LevelRisk),
                        ColorRisk = authorizationService.GetAssignPermissionsColor(x.LevelRisk, "Folder"),
                        ExistsRiskLevelCheckCompressed = ExistsRiskLevelCheckCompressed("CaseFolder", x.Author, x.LevelRisk),
                        Code = x.Code,
                        Title = x.Name,
                        Author = x.Author,
                        NameType = x.FolderTypeCompressed != null ? x.FolderTypeCompressed.Name : x.TrdId != Guid.Empty ? x.Trd.Name : string.Empty,
                        FolderTypeCode = x.FolderTypeCompressed != null ? x.FolderTypeCompressed.Code : x.TrdId != Guid.Empty ? x.Trd.Code : string.Empty,
                        DateCreated = x.DateCreated,
                        ParentCode = x.ParentCompressed != null ? x.ParentCompressed.Code : string.Empty,
                        ParentId = x.ParentCompressed != null ? x.ParentCompressed.Id : Guid.Empty,
                        ParentEntity = x.ParentCompressed != null && x.ParentCompressed.FolderTypeCompressed != null ?
                       x.ParentCompressed.FolderTypeCompressed.Entity : x.ParentCompressed != null && x.TrdId != Guid.Empty ? x.Trd.EntityTypeRef.Entity : "casefolder",
                        Entity = x.FolderTypeCompressed != null ? x.FolderTypeCompressed.Entity : x.TrdId != Guid.Empty ? x.Trd.EntityTypeRef.Entity : "casefolder",
                        ParentTitle = x.ParentCompressed != null ? x.ParentCompressed.Name : string.Empty,
                        Descent = "abox-compressed"
                    });
                    model.Folders.AddRange(resultFoldersC);
                }
                else if (FolderCount == 0)
                {
                    if (model.Folders.Count == 0)
                    {
                        model.searchModel.ResultMsgDocs = this.Resource("Messages, NotFoundDocumentsWithCriteria");
                    }
                }
                else
                { 
                    searchModel.ResultMsgDocs = this.Resource("Messages, UnspecificSearch");                  
                }
            }
            #endregion

            if (searchModel.BuildCsv)
            {
                BuildCsv(model);
            }

            return View("CompressFoldersResults", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewCompress(CompressSearchViewModel searchModel)
        {
            var DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            DateTime? minDate = null;
            DateTime? maxDate = null;

            if (!string.IsNullOrEmpty(searchModel.MinDate) && DateTime.TryParse(searchModel.MinDate, out var minimunDate))
            {
                minDate = minimunDate;
            }

            if (!string.IsNullOrEmpty(searchModel.MaxDate) && DateTime.TryParse(searchModel.MaxDate, out var maximumDate))
            {
                maxDate = maximumDate;
            }

            var model = new CompressViewModel();

            GetFormOrQueryData(searchModel, null);

           var  FolderCompressed = CompressService.GetFolderCompressed(searchModel .CFCode);
            LoadFolderInModel(model, FolderCompressed);
            
            model.folderCompressed = FolderCompressed;
            model . Casefolder = DocumentService.GetCaseFolder(searchModel .CFCode );
            model.ShowTrdTree = searchModel.ShowTrdTree;
            model.SelectedEntitySubserie = searchModel.SelectedEntitySubserie;
            model.SelectedTrdVersion = searchModel.SelectedTrdVersion;
            model.HideSearchForm = searchModel.HideSearchForm;
            string levelrisk =FolderCompressed !=null? FolderCompressed .LevelRisk:"";
            string Author = FolderCompressed != null ? FolderCompressed .Author:"";
            model.ExistsRiskLevelCheckCompressed = ExistsRiskLevelCheckCompressed("CaseFolder", Author, levelrisk);
            TrdVersion trdVersion = null;

            bool isLast = false;
            bool isMiddle = false;
            bool isCurrent = false;

            if (searchModel.HideSearchForm)
            {
                model.TrdVersion = GetTrdVersion(searchModel.SelectedTrdVersion);
            }

            if (!model.ShowTrdTree)
            {
                var docTypesList = CustomFieldService.GetMasterList("SearchTypesCompress");
                model.DocTypesList = docTypesList;
            }
            else
            {
                var helper = GetHtmlHelper(this);

                var trdVersions = TrdVersionService.TrdVersions.Where(x => (x.IsTVD || x.IsValid) && !x.IsHidden).Select(x => new
                {
                    Value = x.Id.ToString(),
                    Text = string.Format("{0} (v {1}){2}", x.Name, x.VersionLabel, x.IsValid && x.IsActive ? "-" + helper.Resource("Core, Active") : string.Empty)
                }); ;

                if (string.IsNullOrEmpty(searchModel.SelectedTrdVersion))
                {
                    searchModel.SelectedTrdVersion = trdVersions.FirstOrDefault()?.Value;
                }

                trdVersion = GetTrdVersion(searchModel.SelectedTrdVersion);
                model.TrdVersion = trdVersion;

                model.TrdVersions = new SelectList(trdVersions, "Value", "Text", searchModel.SelectedTrdVersion);

                isLast = trdVersion.IsTVD && !trdVersion.IsValid;
                isMiddle = trdVersion.IsTVD && trdVersion.IsValid;
                isCurrent = !trdVersion.IsTVD && trdVersion.IsValid;
            }

            bool haveDocs = false;
            var docTypeSearch = false;


            var docTypeToSearch = "";
            var typeStartsWith = false;
            Guid[] listTypesId = null;
            Guid? docTypeId = null;

            if (!searchModel.DocType.IsNullOrEmpty())
            {
                if (searchModel.DocType.Substring(0, 1) == "@")
                {
                    docTypeToSearch = searchModel.DocType.Substring(1);
                }
                else
                {
                    if (searchModel.DocType.Substring(searchModel.DocType.Length - 1) == "*")
                    {
                        docTypeToSearch = searchModel.DocType.Substring(0, searchModel.DocType.Length - 1);
                        typeStartsWith = true;
                        docTypeSearch = true;
                        listTypesId = DocumentService.FindAllDocumentTypes().Where(x => x.Code.StartsWith(docTypeToSearch)).Select(x => x.Id).ToArray();
                    }
                    else
                    {
                        docTypeToSearch = searchModel.DocType;
                        docTypeSearch = true;
                        var documentType = DocumentService.GetDocumentType(docTypeToSearch);
                        if (documentType != null)
                        {
                            docTypeId = documentType.Id;
                        }
                    }
                }
            }

            model.htmlFields = GetInputsMetadataView(docTypeToSearch, searchModel);

            if (searchModel.OnlyShowFields)
            {
                model.searchModel = searchModel;
                return View("ViewCompress", model);
            }
            model.Listado = new List<CompressViewerEntity>();
            var currentUser = UserService.GetUser(HttpContext.User.Identity.Name);

            if (currentUser != null)
            {
                int.TryParse(ConfigurationService.GetConfigurationEntry("Network", "CaseFolderVolumeSize").Value, out int cfVolumeSize);
                cfVolumeSize = cfVolumeSize * 4;

                //rutas base de los documentos
                var compressRootPath = CompressService.GetRootPath();
                var compressAnnexesPath = CompressService.GetAnnexesRootPath();
                var documentRootPath = repositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath;

                //llenar lista para visor ABOX
                #region llenar visor datos de abox

                IPagination docsModel = null;
                //buscamos el expediente dentro de abox
                var folder = DocumentService.GetFolder(searchModel.CFCode ?? string.Empty);

                if (folder != null)
                {
                    bool hasAccess = AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), this.User, folder, out bool IsAuthor);

                    if (!hasAccess && IsAuthor)
                    {
                        AuditService.RegisterAccessDenied(this.User, folder, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                        throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent_User"));
                    }
                    else if (!hasAccess)
                    {
                        AuditService.RegisterAccessDenied(this.User, folder, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                        throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
                    }
                    LoadFolderInModel(model, folder);

                    if (!searchModel.ShowTrdTree)
                    {
                        docsModel = GetDocumentsModel(2000, docTypeSearch, docTypeToSearch, folder.Id.ToString(), searchModel, typeStartsWith);
                    }
                    else if (isCurrent || isMiddle)
                    {
                        docsModel = GetDocumentsModelTrd(2000, docTypeSearch, docTypeToSearch, folder.Id.ToString(), searchModel, trdVersion);
                    }

                    model.ExistsTrdSelected = searchModel.ExistsTrdSelected;
                }

                if (docsModel != null)
                {
                    if (docsModel.TotalItems >= 2000)
                    {
                        searchModel.ResultMsgDocs = this.Resource("Messages, UnspecificSearch");
                    }

                    foreach (Document document in docsModel)
                    {
                        haveDocs = true;
                        var fileSize = "";
                        var mimeType = "";
                        var filePath = "";
                        var downloadLink = "";
                        var fileId = "";

                        if (document.MainFile != null)
                        {
                            fileId = document.MainFile.Id.ToString();
                            filePath = document.MainFile.Path;
                            if (!document.MainFile.MimeType.IsNullOrEmpty())
                            {
                                mimeType = document.MainFile.MimeType;
                            }
                            fileSize = document.MainFile.Size.ParseFileSize();
                            downloadLink = Url.Action("GetFile", "Documents", new { area = "Document", id = document.Code });
                        }

                        Folder parent = (Folder)(document.Parent ?? null);

                        model.Listado.Add(new CompressViewerEntity()
                        {
                            Id = document.Id,
                            Code = document.Code,
                            Title = document.Title.ToString(),
                            VersionLabel = document.VersionLabel,
                            Author = document.Author,
                            NameType = document.EntityType.Name.ToString(),
                            MimeType = mimeType,
                            DocumentTypeCode = document.EntityType.Code,
                            DateRad = document.DateCreated,
                            FileRootPath = documentRootPath,
                            DownloadLink = downloadLink,
                            FilePath = filePath,
                            FileSize = fileSize,
                            MainFileId = fileId,
                            FolderCode = parent?.Code,
                            FolderTitle = parent?.Name,
                            Descent = "abox"
                        });
                    }
                }
                #endregion

                #region llenar visor con datos compactados de abox

                //Consulta de documentos en las tablas compactadas 
                IQueryable<DocumentCompressed> compressedDocuments = null;

                if (FolderCompressed != null)
                {

                    if (!searchModel.ShowTrdTree)
                    {
                        compressedDocuments = CompressService.FindAllDocumentsCompressed().Where(x => x.FolderCompressed == FolderCompressed);

                        // Types
                        if (docTypeSearch)
                        {
                            if (typeStartsWith)
                            {
                                if (listTypesId != null && listTypesId.Any())
                                {
                                    compressedDocuments = compressedDocuments.Where(x => listTypesId.Contains(x.DocumentTypeCompressed.AboxId));
                                }
                            }
                            else
                            {
                                if (docTypeId != null)
                                {
                                    compressedDocuments = compressedDocuments.Where(x => x.DocumentTypeCompressed.AboxId == docTypeId);
                                }
                            }
                        }
                        if (!searchModel.MetadataCriterias.Any())
                        {
                            if((!string.IsNullOrEmpty(searchModel.DocCode) || !string.IsNullOrEmpty(searchModel.Author) || !string.IsNullOrEmpty(searchModel.Name)))
                                compressedDocuments = compressedDocuments.Where(x =>( x.Code.ToLower().Contains(string .IsNullOrEmpty ( searchModel.DocCode ) ?null: searchModel.DocCode.ToLower()  ) ||
                                                                                  x.Author.ToLower().Contains(string .IsNullOrEmpty ( searchModel.Author ) ? null: searchModel.Author.ToLower()) ||
                                                                                  x.Name.ToLower().Contains(string .IsNullOrEmpty ( searchModel.Name)  ?null: searchModel.Name.ToLower())) ||
                                                                                  (x.DateCreated >= minDate && x.DateCreated <= maxDate));
                        }
                        else 
                        {
                            foreach (var metadataCriteria in searchModel.MetadataCriterias)
                            {
                                if (!metadataCriteria.Value.IsNullOrEmpty())
                                {
                                    var field = FieldService.GetField(metadataCriteria.Id);
                                    if (field.Type == FieldType.String || field.Type == FieldType.Memo)
                                    {
                                        compressedDocuments = compressedDocuments.Where(d => d.DocumentFieldValuesCompressed.Any(
                                            fv =>
                                                fv.FieldCompressed.AboxId == metadataCriteria.Id &&
                                                fv.RawValue.Contains(metadataCriteria.Value)));

                                    }
                                    else
                                    {
                                        if (field.Type == FieldType.List || field.Type == FieldType.MasterList || field.Type.ToLower().Contains("organizationdatabaselink") || field.Type == FieldType.Organization)
                                        {
                                            compressedDocuments = compressedDocuments.Where(d => d.DocumentFieldValuesCompressed.Any(
                                                fv =>
                                                    fv.FieldCompressed.AboxId == metadataCriteria.Id && (metadataCriteria.SelectedId.Equals(fv.RawValue) || metadataCriteria.SelectedCode.Equals(fv.RawValue))));
                                        }
                                        else
                                        {
                                            compressedDocuments = compressedDocuments.Where(d => d.DocumentFieldValuesCompressed.Any(
                                                fv =>
                                                    fv.FieldCompressed.AboxId == metadataCriteria.Id && metadataCriteria.Value.Equals(fv.RawValue) || fv.FieldCompressed.AboxId == metadataCriteria.Id));
                                        }
                                    }
                                }
                            }
                        }
                        compressedDocuments = compressedDocuments.Take(cfVolumeSize);
                    }
                    else if (isLast || isMiddle)
                    {
                        compressedDocuments = GetDocumentsCompressModelTrd(cfVolumeSize, docTypeSearch, searchModel.MetadataCriterias.Any(), searchModel, trdVersion);
                    }
                }

                if (compressedDocuments != null)
                {
                    if (compressedDocuments.Count() >= cfVolumeSize)
                    {
                        searchModel.ResultMsgDocs = this.Resource("Messages, UnspecificSearch");
                    }

                    var resultDocumentsC = compressedDocuments.ToList().Select(x => new CompressViewerEntity()
                    {
                        Id = x.Id,
                        Code = x.Code,
                        Title = x.Name,
                        VersionLabel = x.VersionLabel,
                        Author = x.Author,
                        FilePath = !x.DocumentFilePath.IsNullOrEmpty() ? x.DocumentFilePath : string.Empty,
                        NameType = x.DocumentTypeCompressed != null ? x.DocumentTypeCompressed.Name : x.TrdId != Guid.Empty ? x.Trd.Name : string.Empty,
                        DocumentTypeCode = x.DocumentTypeCompressed != null ? x.DocumentTypeCompressed.Code : x.TrdId != Guid.Empty ? x.Trd.Code : string.Empty,
                        MimeType = !x.MimeType.IsNullOrEmpty() ? x.MimeType : !x.DocumentFilePath.IsNullOrEmpty() ? MimeHelper.MimeType(x.DocumentFilePath) : string.Empty,
                        DateRad = x.DateCreated,
                        LevelRisk =authorizationService .GetLevelRiskAssign("Document", x.LevelRisk ),
                        ColorRisk =authorizationService .GetAssignPermissionsColor(x.LevelRisk ,"Document"),

                        FileRootPath = compressRootPath,
                        DownloadLink = CompressedSearchModule.GetDownloadLink(x, Url, compressRootPath),
                        DownloadLinkAnnexes = CompressedSearchModule.GetDownloadLinkAnnexes(x, Url, compressAnnexesPath),
                        AnnexesFilePath = CompressedSearchModule.GetAnnexesFilePath(x, Url, compressAnnexesPath),
                        DocumentRelations = !x.DocumentRelations.IsNullOrEmpty() ? x.DocumentRelations : string.Empty,
                        ExistZipRoutes = !x.DocumentFilePath.IsNullOrEmpty() || !x.AnnexesZipFilePath.IsNullOrEmpty() || !x.VersionsZipFilePath.IsNullOrEmpty()
                            || !x.MetadataFilePath.IsNullOrEmpty() || !x.AnnexesFilePath.IsNullOrEmpty(),
                        FolderCode = FolderCompressed.Code,
                        FolderTitle = FolderCompressed.Name,
                        Descent = "abox-compressed"
                    });


                    if (resultDocumentsC != null)
                    {
                        model.Listado.AddRange(resultDocumentsC);
                    }

                    if (model.Listado.Any())
                    {
                        haveDocs = true;
                    }
                }

                #endregion

                if (!haveDocs)
                {
                    searchModel.ResultMsgDocs = this.Resource("Messages, NotFoundDocumentsInFolder");
                }
                else
                {
                    if (!model.Listado.Any())
                    {
                        searchModel.ResultMsgDocs = this.Resource("Messages, NotFoundDocumentsWithCriteria");
                    }
                }
            }
            else
            {
                searchModel.ResultMsgDocs = this.Resource("Messages, NotFoundTheFolder");
            }

            model.searchModel = searchModel;

            if (searchModel.BuildCsv)
            {
                BuildCsv(model);
            }

            return View("ViewCompress", model);
        }

        private void LoadFolderInModel(CompressViewModel model, Folder folder)
        {
            if (folder != null)
            {
                model.FolderCode = folder.Code;
                model.FolderType = folder.EntityType.Entity;
                model.TitleVisor = folder.Name;
                model.HasAboxIdFolder = true;
            }
        }

        private void LoadFolderInModel(CompressViewModel model, FolderCompressed folder)
        {
            if (folder != null)
            {
                model.FolderCode = folder.Code;
                model.FolderType = folder.FolderTypeCompressed?.Entity;
                model.TitleVisor = folder.Name;
                model.HasAboxIdFolder = folder.AboxId != Guid.Empty;
                model.FolderId = folder.Id;

                model.FolderType = string.IsNullOrEmpty(model.FolderType) && folder.TrdId != Guid.Empty ?
                    folder.Trd.EntityTypeRef.Entity :
                    string.IsNullOrEmpty(model.FolderType) ? "casefolder" : model.FolderType;
            }
        }

        [RequiresPermission("View")]
        public ActionResult ViewWithoutParent(CompressSearchViewModel searchModel)
        {
            var model = new CompressViewModel();

            model.ShowTrdTree = searchModel.ShowTrdTree;
            model.SelectedEntitySubserie = searchModel.SelectedEntitySubserie;
            model.SelectedTrdVersion = searchModel.SelectedTrdVersion;
            TrdVersion trdVersion = null;

            model.showFolderColumn = true;

            bool isLast = false;
            bool isMiddle = false;
            bool isCurrent = false;

            if (searchModel.HideSearchForm)
            {
                model.TrdVersion = GetTrdVersion(searchModel.SelectedTrdVersion);
            }

            if (!model.ShowTrdTree)
            {
                var docTypesList = CustomFieldService.GetMasterList("SearchTypesCompress");
                 model.DocTypesList = docTypesList;
            }
            else
            {
                var helper = GetHtmlHelper(this);

                var trdVersions = TrdVersionService.TrdVersions.Where(x => (x.IsTVD || x.IsValid) && !x.IsHidden).Select(x => new
                {
                    Value = x.Id.ToString(),
                    Text = string.Format("{0} (v {1}){2}", x.Name, x.VersionLabel, x.IsValid && x.IsActive ? "-" + helper.Resource("Core, Active") : string.Empty)
                }); ;

                if (string.IsNullOrEmpty(searchModel.SelectedTrdVersion))
                {
                    searchModel.SelectedTrdVersion = trdVersions.FirstOrDefault()?.Value;
                }

                trdVersion = GetTrdVersion(searchModel.SelectedTrdVersion);
                model.TrdVersion = trdVersion;

                model.TrdVersions = new SelectList(trdVersions, "Value", "Text", searchModel.SelectedTrdVersion);

                isLast = trdVersion.IsTVD && !trdVersion.IsValid;
                isMiddle = trdVersion.IsTVD && trdVersion.IsValid;
                isCurrent = !trdVersion.IsTVD && trdVersion.IsValid;
            }

            model.Listado = new List<CompressViewerEntity>();

            var docTypeToSearch = "";
            var docTypeSearch = false;
            var metadataSearch = false;
            DateTime? minDateTime = null;
            DateTime? maxDateTime = null;
            var typeStartsWith = false;
            Guid[] listTypesId = null;
            Guid? docTypeId = null;
            Trd trdEntity = null;

            if (!string.IsNullOrEmpty(searchModel.MinDate) && DateTime.TryParse(searchModel.MinDate, out var minimunDate))
            {
                minDateTime = minimunDate;
            }

            if (!string.IsNullOrEmpty(searchModel.MaxDate) && DateTime.TryParse(searchModel.MaxDate, out var maximumDate))
            {
                maxDateTime = maximumDate;
            }

           

            // si la showTrdTree == true, mirar con la version donde debe buscar el tipo
            if (!searchModel.DocType.IsNullOrEmpty())
            {
                if (!searchModel.ShowTrdTree)
                {
                    if (searchModel.DocType.Substring(0, 1) == "@")
                    {
                        docTypeToSearch = searchModel.DocType.Substring(1);
                    }
                    else
                    {
                        if (searchModel.DocType.Substring(searchModel.DocType.Length - 1) == "*")
                        {
                            docTypeToSearch = searchModel.DocType.Substring(0, searchModel.DocType.Length - 1);
                            typeStartsWith = true;
                            docTypeSearch = true;
                            listTypesId = DocumentService.FindAllDocumentTypes().Where(x => x.Code.StartsWith(docTypeToSearch)).Select(x => x.Id).ToArray();
                        }
                        else
                        {
                            docTypeToSearch = searchModel.DocType;
                            docTypeSearch = true;
                            var documentType = DocumentService.GetDocumentType(docTypeToSearch);
                            if (documentType != null)
                            {
                                docTypeId = documentType.Id;
                            }
                        }
                    }
                }
                else
                {
                    docTypeToSearch = searchModel.DocType;
                    docTypeSearch = true;

                    trdEntity = GetTrdEntity(searchModel.SelectedTrdVersion, docTypeToSearch);
                }
            }

            model.htmlFields = GetInputsMetadataView(docTypeToSearch, searchModel);

            if (searchModel.OnlyShowFields)
            {
                model.searchModel = searchModel;
                return View("ViewCompress", model);
            }

            if (searchModel.MetadataCriterias.Any())
            {
                foreach (var metadataCriteria in searchModel.MetadataCriterias)
                {
                    if (!metadataCriteria.Value.IsNullOrEmpty())
                    {
                        metadataSearch = true;
                        break;
                    }
                }
            }

            if (docTypeSearch || metadataSearch || minDateTime != null || maxDateTime != null || !string.IsNullOrWhiteSpace(searchModel.Author) || !string.IsNullOrWhiteSpace(searchModel.Name ) || 
                !string.IsNullOrWhiteSpace(searchModel.DocCode)||!string .IsNullOrEmpty ( searchModel .SelectedEntitySubserie ))
            {
                var configCfVolume = ConfigurationService.GetConfigurationEntry("Network", "CaseFolderVolumeSize").Value;
                int.TryParse (configCfVolume ,out int cfVolumeSize);
                cfVolumeSize = cfVolumeSize * 4;
                
                IPagination docsModel = null;

                if (!searchModel.ShowTrdTree)
                {
                    docsModel = GetDocumentsModel(2000, docTypeSearch, docTypeToSearch, "", searchModel, typeStartsWith);
                }
                else if (isCurrent || isMiddle)
                {
                    docsModel = GetDocumentsModelTrd(2000, docTypeSearch, docTypeToSearch, "", searchModel, trdVersion);
                }

                model.ExistsTrdSelected = searchModel.ExistsTrdSelected;

                // rutas base de los documentos
                var compressRootPath = CompressService.GetRootPath();
                var compressAnnexesPath = CompressService.GetAnnexesRootPath();
                var documentRootPath = repositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath;

                #region llenar visor datos de abox
                if (docsModel != null)
                {
                    if (docsModel.TotalItems >= 2000)
                    {
                        searchModel.ResultMsgDocs = this.Resource("Messages, UnspecificSearch");
                    }

                    foreach (Document document in docsModel)
                    {

                        var fileSize = "";
                        var mimeType = "";
                        var filePath = "";
                        var downloadLink = "";
                        var fileId = "";

                        if (document.MainFile != null)
                        {
                            fileId = document.MainFile.Id.ToString();
                            filePath = document.MainFile.Path;
                            if (!document.MainFile.MimeType.IsNullOrEmpty())
                            {
                                mimeType = document.MainFile.MimeType;
                            }
                            fileSize = document.MainFile.Size.ParseFileSize();
                            downloadLink = Url.Action("GetFile", "Documents", new { area = "Document", id = document.Code });
                        }

                        model.Listado.Add(new CompressViewerEntity()
                        {
                            Id = document.Id,
                            Code = document.Code,
                            Title = document.Title.ToString(),
                            VersionLabel = document.VersionLabel,
                            Author = document.Author,
                            NameType = document.EntityType.Name.ToString(),
                            MimeType = mimeType,
                            DocumentTypeCode = document.EntityType.Code,
                            DateRad = document.DateCreated,
                            FileRootPath = documentRootPath,
                            DownloadLink = downloadLink,
                            FilePath = filePath,
                            FileSize = fileSize,
                            MainFileId = fileId,
                            FolderId = document.Folder.Id,
                            FolderCode = document.Folder.Code,
                            FolderType = document.Folder.EntityType.Entity,
                            FolderTitle = document.Folder.Title.ToString(),
                            Descent = "abox"
                        });
                    }
                }
                #endregion

                #region llenar visor con datos compactados de abox
                IQueryable<DocumentCompressed> compressedDocuments = null;

                if (!searchModel.ShowTrdTree)
                {
                    //Types
                    if (docTypeSearch)
                    {
                        var searchByType = string.IsNullOrWhiteSpace(searchModel.Author) && string.IsNullOrEmpty(searchModel.Name) &&
                            string.IsNullOrWhiteSpace(searchModel.DocCode) && !metadataSearch && minDateTime == null && maxDateTime == null;

                        if (typeStartsWith)
                        {
                            if (listTypesId != null && listTypesId.Any())
                            {
                                if (searchByType)
                                    compressedDocuments = CompressService.FindAllDocumentsCompressed().Where(x => listTypesId.Contains(x.DocumentTypeCompressed.AboxId)).Take(cfVolumeSize);
                                else
                                    compressedDocuments = CompressService.FindAllDocumentsCompressed().Where(x => listTypesId.Contains(x.DocumentTypeCompressed.AboxId));
                            }
                        }
                        else
                        {
                            if (docTypeId != null)
                            {
                                if (searchByType)
                                    compressedDocuments = CompressService.FindAllDocumentsCompressed().Where(x => x.DocumentTypeCompressed.AboxId == docTypeId).Take(cfVolumeSize);
                                else
                                    compressedDocuments = CompressService.FindAllDocumentsCompressed().Where(x => x.DocumentTypeCompressed.AboxId == docTypeId);
                            }
                        }
                    }
                    if (!metadataSearch)
                    {
                       
                        if (compressedDocuments != null)
                        {
                            compressedDocuments = compressedDocuments.Where(x => (x.Code.ToLower().Contains(string .IsNullOrEmpty ( searchModel.DocCode) ? null: searchModel.DocCode.ToLower ()) ||
                                                                                  x.Author.ToLower().Contains(string .IsNullOrEmpty ( searchModel.Author)?null : searchModel.Author.ToLower() ) ||
                                                                                  x.Name.ToLower().Contains(string .IsNullOrEmpty ( searchModel.Name) ?null: searchModel.Name .ToLower ())) ||
                                                                                  (x.DateCreated >= minDateTime && x.DateCreated <= maxDateTime)).Take(cfVolumeSize);
                        }
                        else
                        {

                            compressedDocuments = CompressService .FindAllDocumentsCompressed ().Where(x=> (x.Code.ToLower().Contains(string.IsNullOrEmpty(searchModel.DocCode) ? null : searchModel.DocCode.ToLower()) ||
                                                                                  x.Author.ToLower().Contains(string.IsNullOrEmpty(searchModel.Author) ? null : searchModel.Author.ToLower()) ||
                                                                                  x.Name.ToLower().Contains(string.IsNullOrEmpty(searchModel.Name) ? null : searchModel.Name.ToLower())) ||
                                                                                  (x.DateCreated >= minDateTime && x.DateCreated <= maxDateTime)).Take(cfVolumeSize);
                        }
                       
                    }
                    else
                    {
                        foreach (var metadataCriteria in searchModel.MetadataCriterias)
                        {
                            if (!metadataCriteria.Value.IsNullOrEmpty())
                            {
                                if (compressedDocuments == null)
                                {
                                    var field = FieldService.GetField(metadataCriteria.Id);
                                    if (field.Type == FieldType.String || field.Type == FieldType.Memo)
                                    {
                                        compressedDocuments = CompressService.FindAllDocumentsCompressed().Where(d => d.DocumentFieldValuesCompressed.Any(
                                            fv =>
                                                fv.FieldCompressed.AboxId == metadataCriteria.Id &&
                                                fv.RawValue.Contains(metadataCriteria.Value)));

                                    }
                                    else
                                    {
                                        if (field.Type == FieldType.List || field.Type == FieldType.MasterList || field.Type.ToLower().Contains("organizationdatabaselink") || field.Type == FieldType.Organization)
                                        {
                                            compressedDocuments = CompressService.FindAllDocumentsCompressed().Where(d => d.DocumentFieldValuesCompressed.Any(
                                                fv =>
                                                    fv.FieldCompressed.AboxId == metadataCriteria.Id && (metadataCriteria.SelectedId.Equals(fv.RawValue) || metadataCriteria.SelectedCode.Equals(fv.RawValue))));
                                        }
                                        else
                                        {
                                            compressedDocuments = CompressService.FindAllDocumentsCompressed().Where(d => d.DocumentFieldValuesCompressed.Any(
                                                fv =>
                                                    fv.FieldCompressed.AboxId == metadataCriteria.Id &&
                                                    metadataCriteria.Value.Equals(fv.RawValue)));
                                        }
                                    }
                                }
                                else
                                {
                                    var field = FieldService.GetField(metadataCriteria.Id);
                                    if (field.Type == FieldType.String || field.Type == FieldType.Memo)
                                    {
                                        compressedDocuments = compressedDocuments.Where(d => d.DocumentFieldValuesCompressed.Any(
                                            fv =>
                                                fv.FieldCompressed.AboxId == metadataCriteria.Id &&
                                                fv.RawValue.Contains(metadataCriteria.Value)));

                                    }
                                    else
                                    {
                                        if (field.Type == FieldType.List || field.Type == FieldType.MasterList || field.Type.ToLower().Contains("organizationdatabaselink") || field.Type == FieldType.Organization)
                                        {
                                            compressedDocuments = compressedDocuments.Where(d => d.DocumentFieldValuesCompressed.Any(
                                                fv =>
                                                    fv.FieldCompressed.AboxId == metadataCriteria.Id && (metadataCriteria.SelectedId.Equals(fv.RawValue) || metadataCriteria.SelectedCode.Equals(fv.RawValue))));
                                        }
                                        else
                                        {
                                            compressedDocuments = compressedDocuments.Where(d => d.DocumentFieldValuesCompressed.Any(
                                                fv =>
                                                    fv.FieldCompressed.AboxId == metadataCriteria.Id &&
                                                    metadataCriteria.Value.Equals(fv.RawValue)));
                                        }
                                    }
                                }
                            }
                        }

                        if (compressedDocuments != null)
                        {
                            compressedDocuments = compressedDocuments.Where(x => x.DateCreated >= minDateTime && x.DateCreated <= maxDateTime).Take(cfVolumeSize);
                        }

                    }
                }
                else if (isLast || isMiddle)
                {
                    compressedDocuments = GetDocumentsCompressModelTrd(cfVolumeSize, docTypeSearch, metadataSearch, searchModel, trdVersion);
                }

                if (compressedDocuments != null)
                {
                    if (compressedDocuments.Count() >= cfVolumeSize)
                    {
                        searchModel.ResultMsgDocs = this.Resource("Messages, UnspecificSearch");
                    }

                    var resultDocumentsC = compressedDocuments.ToList().Select(x => new CompressViewerEntity()
                    {
                        Id = x.Id,
                        Code = x.Code,
                        Title = x.Name,
                        LevelRisk=authorizationService.GetLevelRiskAssign("Document", x.LevelRisk),
                        ColorRisk=authorizationService .GetAssignPermissionsColor( x.LevelRisk,"Document") ,
                        VersionLabel = x.VersionLabel,
                        Author = x.Author,
                        FilePath = !x.DocumentFilePath.IsNullOrEmpty() ? x.DocumentFilePath : string.Empty,
                        NameType = x.DocumentTypeCompressed != null ? x.DocumentTypeCompressed.Name : x.TrdId != Guid.Empty ? x.Trd.Name : string.Empty,
                        DocumentTypeCode = x.DocumentTypeCompressed != null ? x.DocumentTypeCompressed.Code : x.TrdId != Guid.Empty ? x.Trd.Code : string.Empty,
                        MimeType = !x.MimeType.IsNullOrEmpty() ? x.MimeType : !x.DocumentFilePath.IsNullOrEmpty() ? MimeHelper.MimeType(x.DocumentFilePath) : string.Empty,
                        DateRad = x.DateCreated,
                        FileRootPath = compressRootPath,
                        DownloadLink = CompressedSearchModule.GetDownloadLink(x, Url, compressRootPath),
                        DownloadLinkAnnexes = CompressedSearchModule.GetDownloadLinkAnnexes(x, Url, compressAnnexesPath),
                        AnnexesFilePath = CompressedSearchModule.GetAnnexesFilePath(x, Url, compressAnnexesPath),
                        DocumentRelations = !x.DocumentRelations.IsNullOrEmpty() ? x.DocumentRelations : string.Empty,
                        ExistZipRoutes = !x.DocumentFilePath.IsNullOrEmpty() || !x.AnnexesZipFilePath.IsNullOrEmpty() || !x.VersionsZipFilePath.IsNullOrEmpty()
                            || !x.MetadataFilePath.IsNullOrEmpty() || !x.AnnexesFilePath.IsNullOrEmpty(),
                        FolderId = x.FolderCompressed != null ? x.FolderCompressed.Id : Guid.Empty,
                        FolderCode = x.FolderCompressed != null ? x.FolderCompressed.Code : string.Empty,
                        FolderTitle = x.FolderCompressed != null ? x.FolderCompressed.Name : string.Empty,
                        FolderType = x.FolderCompressed != null && x.FolderCompressed.FolderTypeCompressed != null ?
                            x.FolderCompressed.FolderTypeCompressed.Entity :
                            x.FolderCompressed != null && x.FolderCompressed.TrdId != Guid.Empty ? x.FolderCompressed.Trd.EntityTypeRef.Entity : "casefolder",
                        ExistFolder = x.FolderCompressed != null && DocumentService.GetFolder(x.FolderCompressed.AboxId) != null,
                        Descent = "abox-compressed"
                    });

                    if (resultDocumentsC != null)
                    {
                        model.Listado.AddRange(resultDocumentsC);
                    }
                }
            }
            #endregion

            model.searchModel = searchModel;
            if (!model.Listado.Any())
            {
                model.searchModel.ResultMsgDocs = this.Resource("Messages, NotFoundDocumentsWithCriteria");
            }

            if (searchModel.BuildCsv)
            {
                BuildCsv(model);
            }

            return View("ViewCompress", model);
        }
        //Vista sin código del expediente padre
        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult EmptyViewCompress(CompressSearchViewModel searchModel, string code)
         {
            var model = new CompressViewModel();

            GetFormOrQueryData(searchModel, null);
            
            model.ShowTrdTree = searchModel.ShowTrdTree;
            model.SelectedEntitySubserie = searchModel.SelectedEntitySubserie;
            model.SelectedTrdVersion = searchModel.SelectedTrdVersion;
            model.HideSearchForm = searchModel.HideSearchForm;

            if (!searchModel.ShowTrdTree)
            {
                var docTypesList = CustomFieldService.GetMasterList("SearchTypesCompress");
                model.DocTypesList = docTypesList;
            }
            else
            {
                var helper = GetHtmlHelper(this);

                var trdVersions = TrdVersionService.TrdVersions.Where(x => (x.IsTVD || x.IsValid) && !x.IsHidden).Select(x => new
                {
                    Value = x.Id.ToString(),
                    Text = string.Format("{0} (v {1}){2}", x.Name, x.VersionLabel, x.IsValid && x.IsActive ? "-"+helper.Resource("Core, Active") : string.Empty)
                }); 

                if (string.IsNullOrEmpty(searchModel.SelectedTrdVersion))
                {
                    searchModel.SelectedTrdVersion = trdVersions.FirstOrDefault()?.Value;
                }

                model.TrdVersions = new SelectList(trdVersions, "Value", "Text", searchModel.SelectedTrdVersion);
            }

            string valor = Request.QueryString["notFound"];
            model.TitleVisor = valor;

            var docTypeToSearch = "";
            if (!searchModel.DocType.IsNullOrEmpty())
            {
                if (searchModel.DocType.Substring(0, 1) == "@")
                {
                    docTypeToSearch = searchModel.DocType.Substring(1);
                }
                else
                {
                    docTypeToSearch = searchModel.DocType;
                }
            }

            model.htmlFields = GetInputsMetadataView(docTypeToSearch, searchModel);
            model.searchModel = searchModel;

            if (model.searchModel.CFCode.IsNullOrEmpty())
            {
                model.searchModel.CFCode = code;
            }

            return View("EmptyViewCompress", model);
        }

        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult EmptyViewFolderCompress(CompressSearchViewModel searchModel)
        {
            var model = new CompressViewModel();

            GetFormOrQueryData(searchModel, null);

            model.SelectedEntitySubserie = searchModel.SelectedEntitySubserie;
            model.SelectedTrdVersion = searchModel.SelectedTrdVersion;

           
            var helper = GetHtmlHelper(this);

            var trdVersions = TrdVersionService.TrdVersions.Where(x => (x.IsTVD || x.IsValid) && !x.IsHidden).Select(x => new
            {
                Value = x.Id.ToString(),
                Text = string.Format("{0} (v {1}){2}", x.Name, x.VersionLabel, x.IsValid && x.IsActive ? "-" + helper.Resource("Core, Active") : string.Empty)
            }); ;

            if (string.IsNullOrEmpty(searchModel.SelectedTrdVersion))
            {
                searchModel.SelectedTrdVersion = trdVersions.FirstOrDefault()?.Value;
            }

            model.TrdVersions = new SelectList(trdVersions, "Value", "Text", searchModel.SelectedTrdVersion);
            
            string valor = Request.QueryString["notFound"];
            model.TitleVisor = valor;

            var docTypeToSearch = searchModel.DocType;
   
            model.searchModel = searchModel;


            return View("EmptyViewCompressFolder", model);
        }

        private void GetFormOrQueryData(CompressSearchViewModel searchModel, FormCollection formData)
        {
            if (searchModel != null)
            {
                var showTrdTree = Request.QueryString["ShowTrdTree"];
                var selectTrdVersion = Request.QueryString["SelectedTrdVersion"];
                var selectEntitySubserie = Request.QueryString["SelectedEntitySubserie"];
                var hideSearchForm = Request.QueryString["HideSearchForm"];

                if (bool.TryParse(hideSearchForm, out bool _hideSearchForm))
                {
                    searchModel.HideSearchForm = _hideSearchForm;
                }

                if (!string.IsNullOrEmpty(showTrdTree))
                {
                    searchModel.ShowTrdTree = bool.TryParse(showTrdTree, out bool _showTrdTree) ? _showTrdTree : false;
                }

                searchModel.SelectedTrdVersion = string.IsNullOrEmpty(selectTrdVersion) ? searchModel.SelectedTrdVersion : selectTrdVersion;
                searchModel.SelectedEntitySubserie = string.IsNullOrEmpty(selectEntitySubserie) ? searchModel.SelectedEntitySubserie : selectEntitySubserie;
            }

            if (formData != null)
            {
                searchModel.CFCode = formData["cfCode"];
                searchModel.MinDate = formData["minDate"];
                searchModel.MaxDate = formData["maxDate"];
                searchModel.DocType = formData["docType"];
                searchModel.DocCode = formData["docCode"];
                searchModel.Author = formData["author"];
                searchModel.Name = formData["subject"];

                var showTrdTree = formData["ShowTrdTree"];
                var selectTrdVersion = formData["SelectedTrdVersion"];
                var selectEntitySubserie = formData["SelectedEntitySubserie"];

                searchModel.SelectedTrdVersion = string.IsNullOrEmpty(selectTrdVersion) ? searchModel.SelectedTrdVersion : selectTrdVersion;
                searchModel.SelectedEntitySubserie = string.IsNullOrEmpty(selectEntitySubserie) ? searchModel.SelectedEntitySubserie : selectEntitySubserie;

                if (!string.IsNullOrEmpty(showTrdTree))
                {
                    searchModel.ShowTrdTree = bool.TryParse(showTrdTree, out bool _showTrdTree) ? _showTrdTree : false;
                }

                searchModel.DocTypeTextFormat = GetDocTypeTextFormat(searchModel.DocType, searchModel.SelectedTrdVersion);

                if (formData["showFields"] == "true")
                {
                    searchModel.OnlyShowFields = true;
                }
                if (formData["showMore"] == "true")
                {
                    searchModel.ShowMoreFields = true;
                }
                if (formData["searchFromDocType"] == "true")
                {
                    searchModel.SearchFromDocType = true;
                }
                if (formData["buildCsv"] == "true")
                {
                    searchModel.BuildCsv = true;
                }
            }
        }

        private TrdVersion GetTrdVersion(string trdVersionId)
        {
            if (Guid.TryParse(trdVersionId, out Guid versionId))
            {
                return TrdVersionService.GetTrdVersion(versionId);
            }

            return null;
        }

        private Trd GetTrdEntity(string trdVersionId, string trdEntityCode)
        {
            if (Guid.TryParse(trdVersionId, out Guid versionId))
            {
                Trd trdEntity = null;

                if (Guid.TryParse(trdEntityCode, out Guid trdEntityId))
                {
                    trdEntity = TrdService.FindAllTrdByTrdVersion(versionId).FirstOrDefault(x => x.Id == trdEntityId);
                }
                else
                {
                   trdEntity = TrdService.FindAllTrdByTrdVersion(versionId).FirstOrDefault(x => x.Code == trdEntityCode);
                }
                 
                return trdEntity;
            }

            return null;
        }

        [IsVisible]
        [RequiresPermission("")]
        public ActionResult GetTypesBryTrd(Guid versionId, Guid subserie, string query, string filter)
        {
            var result = new List<object>();
            var trdVersion = TrdVersionService.GetTrdVersion(versionId);
            if (trdVersion != null)
            {
                var trds = TrdService.FindAllTrdByTrdVersion(versionId).Where(x => x.Parent?.Id == subserie);
                if (!string.IsNullOrEmpty(query))
                {
                    trds = trds.Where(x => x.Name.RemoveAccentsAndLowercase().Contains(query.RemoveAccentsAndLowercase()) || x.Code.RemoveAccentsAndLowercase().Contains(query.RemoveAccentsAndLowercase()));
                }
                if (!string.IsNullOrEmpty(filter))
                {
                    Regex reg = new Regex(filter);
                    result = trds.Where(x => reg.IsMatch(x.Code)).OrderBy(x => x.Code).Select(x => new
                    {
                        id = x.Id.ToString(),
                        value = x.Name,
                        code = x.Code
                    }).ToList<object  >();
                }
                else
                {
                    result = trds.OrderBy(x => x.Code).Select(x => new
                    {
                        id = x.Id.ToString(),
                        value = x.Name,
                        code = x.Code
                    }).ToList<object>();
                }
            }
            return Json(result);
        }

        private void BuildCsv(CompressViewModel model)
        {
            
                StringBuilder sb = new StringBuilder();
                sb.Append("Código;Título;Código Tipo Documental;Nombre Tipo Documental;Versión;Autor;Fecha de alta;Código Carpeta Padre;Nombre Carpeta Padre");
                sb.AppendLine();
                foreach (var document in model.Listado.OrderBy(x => x.DocumentTypeCode).ThenBy((p => p.DateRad)))
                {
                    
                    if (!document.Code.IsNullOrEmpty()) { sb.Append(document.Code + ";"); } else { sb.Append(";"); }

                    if (!document.Title.IsNullOrEmpty()) { sb.Append(document.Title + ";"); } else { sb.Append(";"); }

                    if (!document.DocumentTypeCode.IsNullOrEmpty()) { sb.Append(document.DocumentTypeCode + ";"); } else { sb.Append(";"); }

                    if (!document.NameType.IsNullOrEmpty()) { sb.Append(document.NameType + ";"); } else { sb.Append(";"); }

                    if (!document.VersionLabel.IsNullOrEmpty()) { sb.Append(document.VersionLabel + ";"); } else { sb.Append(";"); }

                    if (!document.Author.IsNullOrEmpty()) { sb.Append(document.Author + ";"); } else { sb.Append(";"); }

                    if (document.DateRad != null) { sb.Append(document.DateRad + ";"); } else { sb.Append(";"); }

                    if (document.FolderCode != null) { sb.Append(document.FolderCode + ";"); } else { sb.Append(";"); }

                    if (document.FolderTitle != null) { sb.Append(document.FolderTitle + ";"); } else { sb.Append(";"); }

                    sb.AppendLine();
                }

                string tempFile = Path.Combine(Path.GetTempPath(), "resultDocuments.csv");
                using (StreamWriter swCsv = new StreamWriter(tempFile, false, Encoding.UTF8))
                {
                    swCsv.Write(sb.ToString());
                }
            
           
        }

        [RequiresPermission("View")]
        public ActionResult DownloadCsv()
        {
            return File(Path.Combine(Path.GetTempPath(), "resultDocuments.csv"), "text/csv", "resultDocuments.csv");
        }

        private IPagination GetDocumentsModel(int pageSize, bool docTypeSearch, string docTypeToSearch, string folderId, CompressSearchViewModel searchModel, bool typeStartsWith)
        {

            //Obtiene el método genérico de búsqueda para el tipo de dato indicado
            var type = EntityRegistry.GetType("document");
            DateTime? minDateTime = null;
            DateTime? maxDateTime = null;

            if (!string.IsNullOrEmpty(searchModel.MinDate) && DateTime.TryParse(searchModel.MinDate, out var minimunDate))
            {
                minDateTime = minimunDate;
            }

            if (!string.IsNullOrEmpty(searchModel.MaxDate) && DateTime.TryParse(searchModel.MaxDate, out var maximumDate))
            {
                maxDateTime = maximumDate;
            }

            
            var init = new DateTime(1900, 1, 1);
            var end = new DateTime(2999, 1, 1);
            bool isValid = false;
            var docTypeQuery = "";
            var analyzer = new StandardAnalyzer(Lucene.Net.Util.Version.LUCENE_20);
            var parser = new QueryParser(Lucene.Net.Util.Version.LUCENE_20, "", analyzer);
            parser.SetAllowLeadingWildcard(true);

            Query docsQuery = null;
            var consulta = "";
            //code
            if (!string.IsNullOrWhiteSpace(searchModel.DocCode))
            {
                consulta = string.Format("+{0}*{1}*", "Code:", searchModel.DocCode);
                docsQuery = parser.Parse(consulta );
                consulta = "";
            }
            //folder
            if (!folderId.IsNullOrEmpty())
            {
                consulta = string.Format("+{0}{1}", "Folder:", folderId);
                if (docsQuery != null)
                {
                    var fullQuery = string.Format("{0} {1}", docsQuery, consulta );
                    docsQuery = parser.Parse(fullQuery);
                }
                else
                {
                    docsQuery = parser.Parse(consulta );
                }
                consulta = "";
            }
            //subject
            if (!string.IsNullOrWhiteSpace(searchModel.Name))
            {
                consulta = string.Format("+(+{0}{1})", "Title:", searchModel.Name);
                if (docsQuery != null)
                {
                    var fullQuery = string.Format("{0} {1}", docsQuery, consulta);
                    docsQuery = parser.Parse(fullQuery );

                }
                else
                {
                    docsQuery = parser.Parse(consulta);
                }
                consulta = "";
            }

            //autor
            if (!string.IsNullOrWhiteSpace(searchModel.Author))
            {
                consulta  = string.Format("+(+{0}{1})", "Author:", searchModel.Author);
                if (docsQuery != null)
                {
                    var fullQuery = string.Format("{0} {1}", docsQuery, consulta );
                    docsQuery = parser.Parse(fullQuery);
                }
                else
                {
                    docsQuery = parser.Parse(consulta );
                }
            }

            if (docTypeSearch && !docTypeToSearch.IsNullOrEmpty())
            {
                if (typeStartsWith)
                {
                    docTypeQuery = string.Format("+{0}{1}*", "EntityType:", docTypeToSearch);
                }
                else
                {
                    docTypeQuery = string.Format("+{0}{1}", "EntityType:", docTypeToSearch);
                }
                if (docsQuery != null)
                {
                    var fullQuery = string.Format("{0} {1}", docsQuery, docTypeQuery);
                    docsQuery = parser.Parse(fullQuery);
                }
                else
                {
                    docsQuery = parser.Parse(docTypeQuery);
                }
            }

            if (minDateTime.HasValue)
            {
                init = minDateTime.Value;
                isValid = true;
            }
            if (maxDateTime.HasValue)
            {
                end = maxDateTime.Value;
                isValid = true;
            }
          
            if (isValid)
            {
                var lowerTerm = init.ToUniversalTime().ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                var upperTerm = end.ToUniversalTime().ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                var range = string.Format("DateCreated:{2}{0} TO {1}{3}", lowerTerm, upperTerm, "{", "}");

                if (docsQuery != null)
                {
                    var fullQuery = string.Format("{0} +{1}", docsQuery, range);
                    docsQuery = parser.Parse(fullQuery);
                }
                else
                {
                    docsQuery = parser.Parse(range);
                }
            }

            if (searchModel.MetadataCriterias.Any())
            {
                var fieldQuery = "";
                var criteriasHasValue = false;
                foreach (var metadataCriteria in searchModel.MetadataCriterias)
                {
                    if (!metadataCriteria.Value.IsNullOrEmpty())
                    {
                        criteriasHasValue = true;
                        var fieldCriteria = FieldService.GetField(metadataCriteria.Id);
                        if (fieldCriteria.Type == FieldType.Date)
                        {
                            DateTime? date = DateTime.Parse(metadataCriteria.Value);
                            if (date.HasValue)
                            {
                                init = date.Value;
                                var dateTerm = init.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                                var dateRange = string.Format("[{0} TO {0}]", dateTerm);
                                fieldQuery += string.Format("+{0}.{1}: {2} ", fieldCriteria.Schema.Code, fieldCriteria.Code, dateRange);
                            }
                        }
                        else if (fieldCriteria.Type == FieldType.AdvancedDate)
                        {
                            DateTime? advDate = DateTime.Parse(metadataCriteria.Value);
                            if (advDate.HasValue)
                            {
                                init = advDate.Value;
                                var advDateTerm = init.ToUniversalTime().ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                                var advDateRange = string.Format("[{0} TO {0}]", advDateTerm);
                                fieldQuery += string.Format("+{0}.{1}: {2} ", fieldCriteria.Schema.Code, fieldCriteria.Code, advDateRange);
                            }
                        }
                        else if (fieldCriteria.Type == FieldType.Int)
                        {
                            int number;
                            if (int.TryParse(metadataCriteria.Value, out number))
                            {
                                string intTerm = string.Format(number < 0 ? "n{0}" : "p{0}",
                                    number < 0
                                        ? InvertNegativeString(number.ToString("0000000000"))
                                        : number.ToString("0000000000"));
                                var intRange = string.Format("[{0} TO {0}]", intTerm);
                                fieldQuery += string.Format("+{0}.{1}: {2} ", fieldCriteria.Schema.Code, fieldCriteria.Code, intRange);
                            }
                        }
                        else if (fieldCriteria.Type == FieldType.Currency || fieldCriteria.Type == FieldType.Decimal)
                        {
                            decimal decNumber;
                            if (decimal.TryParse(metadataCriteria.Value, out decNumber))
                            {
                                string decimalTerm = string.Format(decNumber < 0 ? "n{0}" : "p{0}",
                                    decNumber < 0
                                        ? InvertNegativeString(
                                            decNumber.ToString("00000000000000000000000000000.0000")).Replace(
                                            ",", "d")
                                        : decNumber.ToString("00000000000000000000000000000.0000").Replace(",",
                                            "d"));
                                var decimalRange = string.Format("[{0} TO {0}]", decimalTerm);
                                fieldQuery += string.Format("+{0}.{1}: {2} ", fieldCriteria.Schema.Code, fieldCriteria.Code, decimalRange);
                            }
                        }
                        else if (fieldCriteria.Type == FieldType.String || fieldCriteria.Type == FieldType.Memo)
                        {
                            fieldQuery += string.Format("+({0}.{1}: *{2}*) ", fieldCriteria.Schema.Code, fieldCriteria.Code, metadataCriteria.Value);
                        }
                        else if (fieldCriteria.Type == FieldType.List || fieldCriteria.Type == FieldType.MasterList)
                        {
                            fieldQuery += string.Format("+({0}.{1}: *{2}*) ", fieldCriteria.Schema.Code, fieldCriteria.Code, metadataCriteria.SelectedId);
                        }
                        else if (fieldCriteria.Type.ToLower().Contains("organizationdatabaselink"))
                        {
                            fieldQuery += string.Format("+({0}.{1}: *{2}*) ", fieldCriteria.Schema.Code, fieldCriteria.Code, metadataCriteria.SelectedId);
                        }
                        else if (fieldCriteria.Type == FieldType.Organization)
                        {
                            fieldQuery += string.Format("+({0}.{1}: *{2}*) ", fieldCriteria.Schema.Code, fieldCriteria.Code, metadataCriteria.SelectedId);
                        }
                        else
                        {
                            fieldQuery += string.Format("+{0}.{1}: {2} ", fieldCriteria.Schema.Code, fieldCriteria.Code, metadataCriteria.Value);
                        }
                    }
                }
                if (docsQuery != null)
                {
                    if (!fieldQuery.IsNullOrEmpty())
                    {
                        var fullQuery = string.Format("{0} {1}", docsQuery, fieldQuery);
                        docsQuery = parser.Parse(fullQuery);
                    }
                }
                else
                {
                    if (criteriasHasValue && fieldQuery != "")
                    {
                        docsQuery = parser.Parse(fieldQuery); 
                    }
                    else
                    {
                        return null;
                    }
                }
            } 

            var results = GetResultModelCompress(type, docsQuery, pageSize);
            return results;
        }

        private IPagination GetDocumentsModelTrd(int pageSize, bool docTypeSearch, string docTypeToSearch, string folderId, CompressSearchViewModel searchModel, TrdVersion trdVersion)
        {

            //Obtiene el método genérico de búsqueda para el tipo de dato indicado
            var type = EntityRegistry.GetType("document");
            DateTime? minDateTime = null;
            DateTime? maxDateTime = null;

            if (!string.IsNullOrEmpty(searchModel.MinDate) && DateTime.TryParse(searchModel.MinDate, out var minimunDate))
            {
                minDateTime = minimunDate;
            }

            if (!string.IsNullOrEmpty(searchModel.MaxDate) && DateTime.TryParse(searchModel.MaxDate, out var maximumDate))
            {
                maxDateTime = maximumDate;
            }

            var init = new DateTime(1900, 1, 1);
            var end = new DateTime(2999, 1, 1);

            bool isValid = false;

            var trdSubQuery = QueryOver.Of<Trd>()
                            .Where(x => x.TrdVersionId == trdVersion.Id).Select(
                                Projections.SqlProjection("EntityRefId", new[] { "EntityRefId" },
                                new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                            );

            EntityTypeBase entityTypeBase = null;
            var documents = DocumentService.FindAllDocumentsQueryOver().Inner.JoinAlias(x => x.EntityType, () => entityTypeBase)
                .WithSubquery.WhereProperty(() => entityTypeBase.Id).In(trdSubQuery);

            if (!folderId.IsNullOrEmpty())
            {
                if (Guid.TryParse(folderId, out Guid _folderId))
                {
                    var folder = DocumentService.GetFolder(_folderId);
                    documents = documents.Where(x => x.Parent == folder);
                }
            }

            if (!string.IsNullOrWhiteSpace(searchModel.DocCode))
            {
                documents = documents.WhereRestrictionOn(x => x.Code).IsInsensitiveLike("%"+ searchModel.DocCode +"%");
            }
            if(!string .IsNullOrEmpty (searchModel .Name ))
            {
                documents = documents.WhereRestrictionOn(x => x.Name ).IsInsensitiveLike("%" + searchModel.Name  + "%");
            }
            if (!string.IsNullOrWhiteSpace(searchModel.Author))
            {
                documents = documents.WhereRestrictionOn(x => x.Author).IsInsensitiveLike("%"+ searchModel.Author + "%");
            }

            if (docTypeSearch && !docTypeToSearch.IsNullOrEmpty())
            {
                documents = documents.Where(() => entityTypeBase.Code == docTypeToSearch);
            }

            if (!docTypeSearch && docTypeToSearch.IsNullOrEmpty() && !string.IsNullOrEmpty(searchModel.SelectedEntitySubserie))
            {
                Trd _trd = null;
                if (Guid.TryParse(searchModel.SelectedEntitySubserie, out Guid _subserieId))
                {
                    _trd = TrdService.GetTrd(_subserieId);
                }

                searchModel.ExistsTrdSelected = false;

                if (_trd != null)
                {
                    var trdsId = new List<Guid>();
                    var trdEntity = GetTrdEntity(searchModel.SelectedTrdVersion, _trd.Code);

                    if (trdEntity != null)
                    {
                        var result = FindAllIdEntityChildren(trdEntity);

                        trdsId = result;

                        var id = trdEntity.EntityRefId;

                        if (id != Guid.Empty)
                        {
                            trdsId.Add(id);
                        }
                    }

                    documents = documents.WhereRestrictionOn(() => entityTypeBase.Id).IsIn(trdsId);
                    searchModel.ExistsTrdSelected = true;
                }
            }

            if (minDateTime.HasValue)
            {
                init = minDateTime.Value;
                isValid = true;
            }
            if (maxDateTime.HasValue)
            {
                end = maxDateTime.Value;
                isValid = true;
            }

            if (isValid)
            {
                var lowerTerm = init.ToUniversalTime();
                var upperTerm = end.ToUniversalTime();

                documents = documents.WhereRestrictionOn(x => x.DateCreated).IsBetween(lowerTerm).And(upperTerm);
            }

            if (searchModel.MetadataCriterias.Any())
            {
                foreach (var metadataCriteria in searchModel.MetadataCriterias)
                {
                    var field = CustomFieldService.GetField(metadataCriteria.Id);
                    if (field != null)
                    {
                        if (!metadataCriteria.Value.IsNullOrEmpty())
                        {
                            var topicSubQuery = QueryOver.Of<FieldValue>()
                                .Where(x => x.Field.Id == field.Id && x.RawValue == metadataCriteria.Value).Select(
                                    Projections.SqlProjection("contentId", new[] { "contentId" },
                                    new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                                );

                            documents = documents.WithSubquery.WhereProperty(x => x.Id).In(topicSubQuery);
                        }
                    }
                }

            }

            var results = GetResultModelCompress(type, documents, pageSize);
            return results;
        }

        private IQueryable<DocumentCompressed> GetDocumentsCompressModelTrd(int cfVolumeSize, bool docTypeSearch, bool metadataSearch, CompressSearchViewModel searchModel, TrdVersion trdVersion)
        {
            //Obtiene el método genérico de búsqueda para el tipo de dato indicado
            var type = EntityRegistry.GetType("document");
            DateTime? minDateTime = null;
            DateTime? maxDateTime = null;

            if (!string.IsNullOrEmpty(searchModel.MinDate) && DateTime.TryParse(searchModel.MinDate, out var minimunDate))
            {
                minDateTime = minimunDate;
            }

            if (!string.IsNullOrEmpty(searchModel.MaxDate) && DateTime.TryParse(searchModel.MaxDate, out var maximumDate))
            {
                maxDateTime = maximumDate;
            }

            var init = new DateTime(1900, 1, 1);
            var end = new DateTime(2999, 1, 1);

            var trdSubQuery = QueryOver.Of<Trd>()
                            .Where(x => x.TrdVersionId == trdVersion.Id).Select(
                                Projections.SqlProjection("EntityCompressRefId", new[] { "EntityCompressRefId" },
                                new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                            );
           

             var trdSubQueryById = QueryOver.Of<Trd>()
                            .Where(x => x.TrdVersionId == trdVersion.Id).Select(
                                Projections.SqlProjection("Id", new[] { "Id" },
                                new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                            );
            var folder = CompressService.GetFolderCompressed(!string.IsNullOrEmpty(searchModel.CFCode) ? searchModel.CFCode : "");

            var documentsCompress = CompressService.FindAllDocumentsCompressedQueryOver()
               .Where(Restrictions.Disjunction ()
                   .Add(Subqueries.WhereProperty<DocumentCompressed>(x => x.TrdId).In(trdSubQueryById))                  
                   .Add(Restrictions.Where<DocumentCompressed>(x => x.TrdVersionId == trdVersion.Id))
                   .Add (Restrictions .Where<DocumentCompressed >(x=>x.FolderCompressed==folder ))
                   );


            if (metadataSearch)
            {
                foreach (var metadataCriteria in searchModel.MetadataCriterias)
                {
                    var field = CompressService.GetDocumentFieldCompressed(metadataCriteria.SelectedCode);

                    if (field != null)
                    {
                        if (!metadataCriteria.Value.IsNullOrEmpty())
                        {
                            var topicSubQuery = QueryOver.Of<DocumentFieldValueCompressed>()
                                .Where(x => x.FieldCompressed == field && x.RawValue == metadataCriteria.Value).Select(
                                    Projections.SqlProjection("contentId", new[] { "contentId" },
                                    new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                                );

                            documentsCompress = documentsCompress.WithSubquery.WhereProperty(x => x.Id).In(topicSubQuery);
                        }
                    }
                }
            }
            else
            {
                var singleSubjet = string.IsNullOrEmpty (searchModel.Author) && string.IsNullOrEmpty (searchModel.DocCode) && !string .IsNullOrEmpty (searchModel .Name );
                var singleCode = string .IsNullOrEmpty(searchModel .Name )  && string.IsNullOrWhiteSpace(searchModel.Author)&&!string.IsNullOrEmpty (searchModel .DocCode );
                var singleAuthor = !string.IsNullOrEmpty(searchModel.Author) && string.IsNullOrEmpty(searchModel.DocCode) && string.IsNullOrEmpty(searchModel.Name);
                var dates = minDateTime != null && maxDateTime != null;
                var isminDate = minDateTime != null && maxDateTime == null;
                var ismaxDate = minDateTime == null && maxDateTime != null;
                if (docTypeSearch && !string.IsNullOrEmpty(searchModel.DocType))
                {
                    var trd = TrdService.FindAllTrdByTrdVersion(trdVersion.Id).FirstOrDefault(x => x.Code == searchModel.DocType);
                    Guid trdId = Guid.Empty;
                    Guid entityCompressId = Guid.Empty;

                    if (trd != null)
                    {
                        trdId = trd.Id;
                        entityCompressId = trd.EntityCompressRefId;
                    }

                    documentsCompress = documentsCompress.Where(Restrictions.Or(
                        Restrictions.Eq(Projections.Property<DocumentCompressed>(x => x.TrdId), trdId),
                        Restrictions.Eq(Projections.Property<DocumentCompressed>(x => x.DocumentTypeCompressedId), entityCompressId)));
                }

                if (!docTypeSearch && string.IsNullOrEmpty(searchModel.DocType) && !string.IsNullOrEmpty(searchModel.SelectedEntitySubserie))
                {
                    Trd _trd = null;
                    if (Guid.TryParse(searchModel.SelectedEntitySubserie, out Guid _subserieId))
                    {
                        _trd = TrdService.GetTrd(_subserieId);
                    }

                    if (_trd != null)
                    {
                        var trdsId = new List<Guid>();
                        var trdEntity = GetTrdEntity(searchModel.SelectedTrdVersion, _trd.Code);

                        if (trdEntity != null)
                        {
                            var result = FindAllIdEntityChildren(trdEntity, false);

                            trdsId = result;

                            var id = trdEntity.EntityCompressRefId;

                            if (id != Guid.Empty)
                            {
                                trdsId.Add(id);
                            }
                        }

                        documentsCompress = documentsCompress.WhereRestrictionOn(x => x.TrdId).IsIn(trdsId);
                        searchModel.ExistsTrdSelected = true;
                    }
                }
                
                if(singleAuthor )
                    documentsCompress = documentsCompress.Where(x => x.Author.IsLike(searchModel .Author.Trim() , MatchMode.Anywhere));

                if (singleCode )
                    documentsCompress = documentsCompress.Where(x => x.Code .IsLike(searchModel.DocCode.Trim () , MatchMode.Anywhere));
                if (singleSubjet )
                    documentsCompress = documentsCompress.Where(x => x.Name .IsLike(searchModel.Name.Trim () , MatchMode.Anywhere));
                if(!string .IsNullOrEmpty ( searchModel .Author )&& !string .IsNullOrEmpty ( searchModel .Name) )
                    documentsCompress = documentsCompress.Where(x => x.Name.IsLike(searchModel.Name.Trim (), MatchMode.Anywhere)||x.Author .IsLike (searchModel .Author.Trim () ,MatchMode .Anywhere )) ;
                if (dates )                
                    documentsCompress = documentsCompress.Where(Restrictions.Disjunction()
                           .Add(Restrictions.Where<DocumentCompressed>(x => x.DateCreated.IsBetween(minDateTime).And(maxDateTime))));

                
                if(isminDate)
                    documentsCompress = documentsCompress.Where(Restrictions.Disjunction()
                           .Add(Restrictions.Where<DocumentCompressed>(x => x.DateCreated.IsBetween(minDateTime).And(DateTime.MaxValue ))));

                if (ismaxDate)
                    documentsCompress = documentsCompress.Where(Restrictions.Disjunction()
                           .Add(Restrictions.Where<DocumentCompressed>(x => x.DateCreated.IsBetween(DateTime.MinValue ).And(maxDateTime ))));



            }
            return documentsCompress.Take(cfVolumeSize).List().AsQueryable();        

        }

        private IPagination GetFoldersModelTrd(int pageSize, bool serieTypeSearch, string serieTypeToSearch, CompressSearchViewModel searchModel, TrdVersion trdVersion)
        {

            //Obtiene el método genérico de búsqueda para el tipo de dato indicado
            var type = EntityRegistry.GetType("casefolder");
            DateTime? minDateTime = null;
            DateTime? maxDateTime = null;

            if (!string.IsNullOrEmpty(searchModel.MinDate) && DateTime.TryParse(searchModel.MinDate, out var minimunDate))
            {
                minDateTime = minimunDate;
            }

            if (!string.IsNullOrEmpty(searchModel.MaxDate) && DateTime.TryParse(searchModel.MaxDate, out var maximumDate))
            {
                maxDateTime = maximumDate;
            }

            var init = new DateTime(1900, 1, 1);
            var end = new DateTime(2999, 1, 1);

            bool isValid = false;

            var trdsSubQuery = QueryOver.Of<Trd>()
                            .Where(x => x.TrdVersionId == trdVersion.Id).Select(
                                Projections.SqlProjection("EntityRefId", new[] { "EntityRefId" },
                                new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                            );

            var folders = FolderService.FindAllFolderQueryOver().WithSubquery.WhereProperty(x => x.EntityType.Id).In(trdsSubQuery);

            if (!string.IsNullOrEmpty (searchModel.CFCode))
            {
                folders = folders.WhereRestrictionOn(x => x.Code).IsInsensitiveLike( searchModel.CFCode.Trim(),MatchMode.Anywhere );
            }
            if (!string.IsNullOrEmpty (searchModel.Name ))
            {
                folders = folders.WhereRestrictionOn(x => x.Name ).IsInsensitiveLike(searchModel.Name .Trim(),MatchMode.Anywhere );
            }


            if (!string.IsNullOrWhiteSpace(searchModel.Author))
            {
                folders = folders.WhereRestrictionOn(x => x.Author).IsInsensitiveLike( searchModel.Author.Trim(),MatchMode .Anywhere  );
            }

            if (serieTypeSearch && !serieTypeToSearch.IsNullOrEmpty())
            {
                var trdsId = new List<Guid>();
                var trdEntity = GetTrdEntity(searchModel.SelectedTrdVersion, serieTypeToSearch);

                if (trdEntity != null)
                {
                    var result = FindAllIdEntityChildren(trdEntity);

                    trdsId = result;

                    var id = trdEntity.EntityRefId;

                    if (id!= Guid.Empty)
                    {
                        trdsId.Add(id);
                    }
                }

                var topicSubQueryByEntityTypeCode = QueryOver.Of<EntityTypeBase>()
                .WhereRestrictionOn(x => x.Id).IsIn(trdsId).Select(
                    Projections.SqlProjection("id", new[] { "id" },
                    new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                );

                folders = folders.WithSubquery.WhereProperty(x => x.EntityType.Id).In(topicSubQueryByEntityTypeCode);
            }

            if (minDateTime.HasValue)
            {
                init = minDateTime.Value;
                isValid = true;
            }
            if (maxDateTime.HasValue)
            {
                end = maxDateTime.Value;
                isValid = true;
            }

            if (isValid)
            {
                var lowerTerm = init.ToUniversalTime();
                var upperTerm = end.ToUniversalTime();
                folders = folders.WhereRestrictionOn(x => x.DateCreated).IsBetween(lowerTerm).And(upperTerm);
            }

            var results = GetResultModelCompress(type, folders, pageSize);
            return results;
        }

        private List<Guid> FindAllIdEntityChildren(Trd entity, bool isCompress = false)
        {
            List<Guid> result = new List<Guid>();

            var children = TrdService.FindAllTrdByParent(entity);

            return children.Select(x => !isCompress && x.EntityRefId != Guid.Empty ? x.EntityRefId : x.EntityCompressRefId != Guid.Empty ? x.EntityCompressRefId : x.Id).ToList();
        }

        private IQueryOver <FolderCompressed> GetFoldersCompressModelTrd(int cfVolumeSize, bool serieTypeSearch, string serieTypeToSearch, bool metadataSearch, CompressSearchViewModel searchModel, TrdVersion trdVersion)
        {
            //Obtiene el método genérico de búsqueda para el tipo de dato indicado
            var type = EntityRegistry.GetType("document");
            DateTime? minDateTime = null;
            DateTime? maxDateTime = null;

            if (!string.IsNullOrEmpty(searchModel.MinDate) && DateTime.TryParse(searchModel.MinDate, out var minimunDate))
            {
                minDateTime = minimunDate;
            }

            if (!string.IsNullOrEmpty(searchModel.MaxDate) && DateTime.TryParse(searchModel.MaxDate, out var maximumDate))
            {
                maxDateTime = maximumDate;
            }

            var init = new DateTime(1900, 1, 1);
            var end = new DateTime(2999, 1, 1);

            var trdSubQuery = QueryOver.Of<Trd>()
                            .Where(x => x.TrdVersionId == trdVersion.Id).Select(
                                Projections.SqlProjection("EntityCompressRefId", new[] { "EntityCompressRefId" },
                                new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                            );

            var trdSubQueryById = QueryOver.Of<Trd>()
                            .Where(x => x.TrdVersionId == trdVersion.Id).Select(
                                Projections.SqlProjection("Id", new[] { "Id" },
                                new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                            );

            var foldersCompress = CompressService.FindAllFoldersCompressedQueryOver()
               .Where(Restrictions.Disjunction()
                   .Add(Subqueries.WhereProperty<FolderCompressed>(x => x.FolderTypeCompressedId).In(trdSubQuery))
                   .Add(Subqueries.WhereProperty<FolderCompressed>(x => x.TrdId).In(trdSubQueryById))
                   .Add(Restrictions.Where<FolderCompressed>(x => x.TrdVersionId == trdVersion.Id)));
            if (serieTypeSearch && !serieTypeToSearch.IsNullOrEmpty())
            {
                var trdsId = new List<Guid>();
                var trdEntity = GetTrdEntity(searchModel.SelectedTrdVersion, serieTypeToSearch);

                if (trdEntity != null)
                {
                    var result = FindAllIdEntityChildren(trdEntity, true);

                    trdsId = result;

                    var id = trdEntity.EntityCompressRefId;

                    if (id != Guid.Empty)
                    {
                        trdsId.Add(id);
                    }
                    else
                    {
                        trdsId.Add(trdEntity.Id);
                    }
                }

                foldersCompress = foldersCompress.Where(Restrictions.Or(
                        Restrictions.In(Projections.Property<FolderCompressed>(x => x.TrdId), trdsId),
                        Restrictions.In(Projections.Property<FolderCompressed>(x => x.FolderTypeCompressedId), trdsId))
                    );
            }

            if (minDateTime != null && maxDateTime != null)
            {
                foldersCompress = foldersCompress.WhereRestrictionOn(x => x.DateCreated).IsBetween(minDateTime).And(maxDateTime);
            }
            else
            {
                if (minDateTime != null)
                {
                    foldersCompress = foldersCompress.Where(x => x.DateCreated >= minDateTime);
                }

                if (maxDateTime != null)
                {
                    foldersCompress = foldersCompress.Where(x => x.DateCreated <=maxDateTime );
                }
            }

            var singleType = string.IsNullOrWhiteSpace(searchModel.Author) && string.IsNullOrWhiteSpace(searchModel.CFCode) && !metadataSearch && minDateTime == null && maxDateTime == null;
            var singleCode = !metadataSearch && minDateTime == null && maxDateTime == null && string.IsNullOrWhiteSpace(searchModel.Author);
            var singleAuthor = !metadataSearch && minDateTime == null && maxDateTime == null;

            if (!string.IsNullOrWhiteSpace(searchModel.CFCode))
            {
                foldersCompress = foldersCompress.WhereRestrictionOn(x => x.Code).IsInsensitiveLike("%" + searchModel.CFCode + "%");
            }

            if (!string.IsNullOrWhiteSpace(searchModel.Author))
            {
                foldersCompress = foldersCompress.WhereRestrictionOn(x => x.Author).IsInsensitiveLike("%" + searchModel.Author + "%");

            }
            if(!string .IsNullOrEmpty (searchModel .Name ))
            {
                foldersCompress = foldersCompress.WhereRestrictionOn(x => x.Name).IsInsensitiveLike("%" + searchModel.Name  + "%");
            }
            return foldersCompress.Take(cfVolumeSize);
        }

        private IPagination GetResultModelCompress(Type entity, Query query, int size)
        {
            var searchService = ServiceLocator.Current.GetInstance<ISearchService>();
            var model = CreateResultModel(entity);
            var timer = Stopwatch.StartNew();
            var searchMethod = searchService.GetType().GetMethod("SearchPaginated", new[] { typeof(Query), typeof(IPrincipal), typeof(int), typeof(int) }).MakeGenericMethod(entity);
            var results = searchMethod.Invoke(searchService, new object[] { query, User, 1, size }) as IPagination;
            
            return results;
        }

        private IPagination GetResultModelCompress(Type entity, IQueryOver<Document, Document> query, int size)
        {

            return new CustomPagination<Document>(query.Take(size).List(), 1, size, query.RowCount());
        }

        private IPagination GetResultModelCompress(Type entity, IQueryOver<Folder, Folder> query, int size)
        {

            return new CustomPagination<Folder>(query.Take(size).List(), 1, size, query.RowCount());
        }

        private string GetDocTypeTextFormat(string docType, string trdVersionId)
        {
            if (Guid.TryParse(trdVersionId, out Guid versionId))
            {
                var trdEntity = TrdService.FindAllTrdByTrdVersion(versionId).FirstOrDefault(x => x.Code == docType);

                if (trdEntity != null)
                {
                    return string.Format("{0} [{1}]", trdEntity.Name, trdEntity.Code);
                }
            }

            return string.Empty;
        }

        private static SearchResultsModel CreateResultModel(Type entity)
        {
            var constructor = entity.IsSubclassOf(typeof(PersistentObjectWithTypedId<Guid>))
                ? typeof(SearchResultsModel<,>).MakeGenericType(new[] { entity, typeof(Guid) }).
                    GetConstructor(new Type[] { })
                : typeof(SearchResultsModel<>).MakeGenericType(new[] { entity }).GetConstructor(
                    new Type[] { });

            var model = constructor.Invoke(new object[] { }) as SearchResultsModel;

            if (model == null)
            {
                throw new NullReferenceException("El SearchResultModel es nulo, revise el nombre de la entidad.");
            }

            return model;
        }
        [RequiresPermission("View")]
        [IsVisible]

        public ActionResult SearchCompress(string search,string entityselect)
        {
            string[] vecEntity;
            var helper = GetNewHtmlHelper(this.ControllerContext);

            int.TryParse(ConfigurationService.GetConfigurationEntry("Network", "CaseFolderVolumeSize").Value, out int cfVolumeSize);
            cfVolumeSize = cfVolumeSize * 4;
            var model = new CompressViewModel();
            var CompressFolderQuery = CompressService.FindAllFoldersCompressedQueryOver().Where(x => x.Code.IsLike( search + "%"));
            var totalFolder = CompressFolderQuery.TotalCount();
            string messageDocCompress = "";
            string messageFolderCompress = "";

            if (totalFolder <=cfVolumeSize )
            {
                model.PageFolderCompress = CompressFolderQuery.AsPagination(1, totalFolder );
            }
            var CompressDocumentQuery = CompressService.FindAllDocumentsCompressedQueryOver().Where(x => x.Code.IsLike( search + "%"));
            var totalDocCompress = CompressDocumentQuery.TotalCount();

            if(totalDocCompress <=cfVolumeSize )
            {
                model.PageItemsCompres = CompressDocumentQuery.AsPagination(1, totalDocCompress);
            }            
            if (entityselect.Contains(";"))
            {
                vecEntity = entityselect.Split(';');
                
                for (int i = 0; i <= vecEntity.Length - 2; i++)
                {
                    if (vecEntity [i].ToLower(). Contains("document"))
                    {                 
                        if (model .PageItemsCompres !=null && model.PageItemsCompres .TotalItems  == 1)
                        {
                            var doc = model.PageItemsCompres.FirstOrDefault();
                            return ShowCompress(doc.Id.ToString());
                        }
                        model.Entity = vecEntity[i] + ";";
                     
                        messageDocCompress =totalDocCompress >cfVolumeSize ? helper.Resource("Messages, UnspecificSearch"): string.Format("Se han encontrado {0} Documentos para {1}", totalDocCompress , search);
                    }
                    else if(vecEntity [i].ToLower (). Contains ("folder"))
                    {
                        if (model.PageFolderCompress !=null && model.PageFolderCompress .TotalItems  == 1)
                        {
                            var folder = model.PageFolderCompress .FirstOrDefault();
                            return ShowFolderCompress(folder.Id.ToString());
                        }
                        messageFolderCompress =totalFolder >cfVolumeSize ? helper.Resource("Messages, UnspecificSearch") : string.Format("Se han encontrado {0} expedientes para {1}", totalFolder , search);
                        model.Entity = model .Entity + vecEntity[i] ;
                    }
                }
            }
           

            model .MessageDocCompress   =messageDocCompress ;
            model.MessageFolderCompress = messageFolderCompress;
            return View("SearchCompress",model );
        }

        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult ShowCompress(string id)
        {
            Guid.TryParse(id, out Guid guid);
            DocumentCompressed document = guid == Guid.Empty ? CompressService.GetDocumentCompressed(id) : CompressService.GetDocumentCompressed(guid);
            CompressDocumentViewModel model = new  CompressDocumentViewModel();
            if (document == null)
            {
                return View("ViewDocumentCompress", model);
            }
            model.Item = document;
            var showReactive = false;
            if(!string .IsNullOrEmpty (ConfigurationManager.AppSettings["ShowReactive"] ))
            {
                bool.TryParse(ConfigurationManager.AppSettings["ShowReactive"], out showReactive);
            }
            model.ShowReactive = showReactive;            
            var compressRootPath = CompressService.GetRootPath();
            var compressAnnexesPath = CompressService.GetAnnexesRootPath();
            var filePath = "";           
            model.SelectedTab = Request.QueryString["SelectedTab"];
            if (string.IsNullOrEmpty(model.SelectedTab))
            {
                model.SelectedTab = "BasicData";
            }
            var folderActive = DocumentService.GetFolder(document.FolderCompressed.AboxId);
            DocumentType docActive = document.DocumentTypeCompressed != null ? DocumentService.GetDocumentType(document.DocumentTypeCompressed.AboxId) : null;
            if (docActive != null)
            {
                model.ExistDocumentType = true;
                model.DocumentTypeActive = docActive;
            }
            if (folderActive != null)
            {
                model.ExistFolder = true;
                model.FolderActive = folderActive;
            }
            var fileName = "";

            if (!document.DocumentFilePath.IsNullOrEmpty())
            {
                fileName = Path.GetFileName(document.DocumentFilePath);                
                //Validar si el anexo principal existe en el data
                filePath = document.DocumentFilePath;
                if (document.DocumentFilePath.StartsWith("\\"))
                {
                    filePath = filePath.Remove(0, 1);
                }
                var rep = new FileRepository("", compressRootPath);
                model.ExistMainFile = rep.ExistFile(filePath );
              
            }            
            model.Item.MimeType = string.IsNullOrEmpty(model.Item.MimeType) ? MimeHelper.MimeType(filePath) : model.Item.MimeType;
            model.MainFileName = fileName;
            model.RootDataPath = compressRootPath;
            model.RootAnnexesDataPath = compressAnnexesPath;
            model.ColorRisk = authorizationService.GetAssignPermissionsColor(document.LevelRisk, "Document");
            model.levelRisk = authorizationService.GetLevelRiskAssign("Document", document.LevelRisk);
            model.RigthTabsActions = GetFormRightTabs(model);
       
            if (!string.IsNullOrEmpty(model.Item.MetadataFilePath))
            {
                var rep = new FileRepository("", compressRootPath);
               var MetadataFilePath = model.Item.MetadataFilePath;
                model.DocumentSerializer = SerializeXmlDocument(rep, MetadataFilePath);               
            }

            if (model.SelectedTab == DocumentTabs.Annexes)
            {
                model.Annexeds = CompressService.GetAnnexedsByDocument(document.Code).OrderBy("DateCreated",false).AsQueryable();
                return View("ListCompressedAnnex", model);
            }

            if (model.SelectedTab == DocumentTabs.Relations)
            {
                var relations = CompressService.GetDocumentRelations(document);
                model.Relations = relations.Select(x => GetDocumentsRelations(x));

                return View("ListCompressedDocumentRelations", model);
            }

            return View("ViewDocumentCompress", model);
        }
        XmlCompressDocumentSerializer.SerializableDocument SerializeXmlDocument(FileRepository rep, string filePath)
        {
            var stream = rep.GetContent(filePath );
            var serializer = new XmlSerializer(typeof(XmlCompressDocumentSerializer.SerializableDocument));
            XmlReader reader;
            XmlCompressDocumentSerializer.SerializableDocument docSerialicer = null;
            if (stream != null)
            {
                reader = XmlReader.Create(stream);
                try
                {
                    docSerialicer = serializer.Deserialize(reader) as XmlCompressDocumentSerializer.SerializableDocument;
                }
                catch 
                {
                    docSerialicer = null;
                }
            }
            return docSerialicer;
        }
        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult ShowFolderCompress(string id)

        {
            Guid guid;
            Guid.TryParse(id, out guid);
           
            FolderCompressed folder = guid == Guid.Empty ? CompressService.GetFolderCompressed(id) : CompressService.GetFolderCompressed(guid);
                var model = new CompressDocumentViewModel();
            model.ExistsRiskLevelCheckCompressed = ExistsRiskLevelCheckCompressed("CaseFolder", folder.Author, folder.LevelRisk);

            model.SelectedTab = Request.QueryString["SelectedTab"];

            if (string.IsNullOrEmpty(model.SelectedTab))
            {
                model.SelectedTab = "BasicData";
            }

            CaseFolderType docActive = folder.FolderTypeCompressed != null ? DocumentService.GetCaseFolderType(folder.FolderTypeCompressed.AboxId) : null;
            var folderActive = DocumentService.GetFolder(folder.AboxId);

            if (docActive != null)
            {
                model.ExistFolderType = true;
                model.FolderTypeActive = docActive;
                
            }
            if (folderActive != null)
            {
                model.ExistFolder = true;
                model.FolderActive = folderActive;
                
            }
            model.ColorRisk = authorizationService.GetAssignPermissionsColor(folder.LevelRisk, "Folder");
            model.levelRisk = authorizationService.GetLevelRiskAssign("Folder", folder .LevelRisk);

            model.ItemFolder = folder;
            model.ItemFolder.ParentCompressed = folder.ParentCompressed;

            model.RigthTabsActions = GetFormRightTabs(model);

            LoadContainerAndSevice(model);

            if (model.SelectedTab == DocumentTabs.Relations)
            {
                var relations = CompressService.GetFolderRelations(folder);
                model.Relations = relations.Select(x => GetFoldersRelations(x));

                return View("ListCompressedFolderRelations", model);
            }
            
            return View("ViewFolderCompress", model);
        }

        private void LoadContainerAndSevice(CompressDocumentViewModel model)
        {
            if (model.ItemFolder != null)
            {
                var container = CompressService.GetContainerByFolder(model.ItemFolder.Id);
                var service = DocumentService.GetServiceByCaseFolder(model.ItemFolder.Id);

                model.ContainerId = container != null ? container.ContainerId : Guid.Empty;
                model.ServiceId = service != null ? service.ServiceId : Guid.Empty;
                model.StateService = service != null ? service.State : string.Empty;
                model.ServiceStateId = service != null ? service.Id : Guid.Empty;
            }
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        [IsVisible]
        public ActionResult SaveValuesTrd(Guid id, int? ag, int? ac, bool? ct, bool? e, bool? s, bool? md, bool? f, bool? el,bool ?o, bool isFolder)
        {
            if (isFolder)
            {
                var folder = CompressService.GetFolderCompressed(id);
                if (folder != null)
                {
                    folder.AG = ag;
                    folder.AC = ac;
                    folder.CT = ct;
                    folder.E = e;
                    folder.S = s;
                    folder.MD = md;
                    CompressService.SaveOrUpdateFolderCompressed(folder);
                    return Json(new { state = true, message = this.Resource("Messages, EditOK") });
                }
            }
            else
            {
                var document = CompressService.GetDocumentCompressed(id);
                if (document != null)
                {
                    document.F = f!=null? f : false;
                    document.EL = el != null ? el : false;
                    document.O = o != null ? o : false;
                    document.FieldFormat = "";
                    if ( f==true  )
                        document.FieldFormat =  "paper";
                    if( el==true )
                        document.FieldFormat = "electronic";
                    if( o==true )
                         document.FieldFormat = "object";
                    
                    CompressService.SaveOrUpdateDocumentCompressed(document);
                    return Json(new { state = true, message = this.Resource("Messages, EditOK") });
                }
            }
            return Json(new { state = false, message = this.Resource("Core, NotFoundContent") });
        }

        private CompressRelationsViewModel GetDocumentsRelations(CompressedDocumentRelation documentCompress)
        {
            var relation = new CompressRelationsViewModel();
            DocumentCompressed doc = null;

            doc = documentCompress.Target;

            if (doc == null)
            {
                if (Guid.TryParse(documentCompress.Code, out Guid _id))
                {
                    doc = CompressService.GetDocumentCompressed(_id);
                }
                else
                {
                    doc = CompressService.GetDocumentCompressed(documentCompress.Code);
                }
            }

            if (doc != null)
            {
                relation.Title = doc.Name;

                relation.NameType = doc.DocumentTypeCompressed != null ? string.Format("{0} [{1}]", doc.DocumentTypeCompressed.Name, doc.DocumentTypeCompressed.Code) :
                    doc.TrdId != Guid.Empty ? string.Format("{0} [{1}]", doc.Trd.Name, doc.Trd.Code) : string.Empty;

                relation.Author = doc.Author;
                relation.DateCreated = doc.DateCreated;
                relation.TargetId = doc.Id;
            }
            relation.RelationType = documentCompress.RelationType;
            relation.Code = documentCompress.Code;

            return relation;
        }

        private CompressRelationsViewModel GetFoldersRelations(CompressedFolderRelation folderCompressed)
        {
            var relation = new CompressRelationsViewModel();
            FolderCompressed folder = null;

            folder = folderCompressed.Target;

            if (folder == null)
            {
                if (Guid.TryParse(folderCompressed.Code, out Guid _id))
                {
                    folder = CompressService.GetFolderCompressed(_id);
                }
                else
                {
                    folder = CompressService.GetFolderCompressed(folderCompressed.Code);
                }
            }

            if (folder != null)
            {
                relation.Title = folder.Name;

                relation.NameType = folder.FolderTypeCompressed != null ? string.Format("{0} [{1}]", folder.FolderTypeCompressed.Name, folder.FolderTypeCompressed.Code) :
                    folder.TrdId != Guid.Empty ? string.Format("{0} [{1}]", folder.Trd.Name, folder.Trd.Code) : string.Empty;

                relation.Author = folder.Author;
                relation.DateCreated = folder.DateCreated;
                relation.TargetId = folder.Id;
            }

            relation.Code = folderCompressed.Code;

            return relation;
        }
        private IList<RelatedAction> GetFormRightTabs(CompressDocumentViewModel model)
        {
            if (model.ItemFolder != null)
            {
                return GetFolderFormRightTabs(this, model.ItemFolder, model.SelectedTab);
            }

            return GetDocumentFormRightTabs(this, model.Item, model.SelectedTab);
        }

        private IList<RelatedAction> GetDocumentFormRightTabs(Controller controller, DocumentCompressed document, string selectedTab)
        {
            var relatedActions = new List<RelatedAction>();
            var routeValues = new RouteValueDictionary { { "itemId", document.Code } };

            var annexeds = CompressService.GetAnnexedsByDocument(document.Code);
            var hasAnnexeds = annexeds.Any();

            if (hasAnnexeds)
            {
                var annexesTabName = String.Format("{0} ({1})", controller.Resource("Document, Annexes"), annexeds.Count());
                relatedActions.Add(
                    new RelatedAction(annexesTabName, 
                    controller.Url.Action("ShowCompress", "Compress", new { Id = document.Id, SelectedTab = DocumentTabs.Annexes }), 
                    new { Class = selectedTab == DocumentTabs.Annexes ? "selected" : string.Empty }, string.Empty)
                );
            }

            var relations = CompressService.GetDocumentRelations(document);
            var hasRelations = relations.Any();

            if (hasRelations)
            {
                var relationsTabName = String.Format("{0} ({1})", controller.Resource("Document, Relations"), relations.Count());
                relatedActions.Add(
                    new RelatedAction(relationsTabName,
                    controller.Url.Action("ShowCompress", "Compress", new { Id = document.Id, SelectedTab = DocumentTabs.Relations }),
                    new { Class = selectedTab == DocumentTabs.Relations ? "selected" : string.Empty }, string.Empty)
                );
            }

            return relatedActions;
        }

        private IList<RelatedAction> GetFolderFormRightTabs(Controller controller, FolderCompressed folder, string selectedTab)
        {
            var relatedActions = new List<RelatedAction>();

            var relations = CompressService.GetFolderRelations(folder);
            var hasRelations = relations.Any();

            if (hasRelations)
            {
                var relationsTabName = String.Format("{0} ({1})", controller.Resource("Document, Relations"), relations.Count());
                relatedActions.Add(
                    new RelatedAction(relationsTabName,
                    controller.Url.Action("ShowFolderCompress", "Compress", new { Id = folder.Id, SelectedTab = DocumentTabs.Relations }),
                    new { Class = selectedTab == DocumentTabs.Relations ? "selected" : string.Empty }, string.Empty)
                );
            }

            return relatedActions;
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMinDocumentTypeCompressedInfo(string Id)
        {
            Guid guid;
            Guid.TryParse(Id, out guid);
            var docType = CompressService.GetDocumentTypeCompressed(guid);

            var result = "";
            if (docType != null)
            {
                result = "<table><tbody><caption style=\"background: none;border: none;\">" + this.Resource("Document, DocumentType") + " "+ this.Resource("Document, Inactive") + "</caption>";
                const string formatdivs = "<tr><td class=\"tcolumna1\"><strong>{0}</strong></td><td class=\"tcolumna2\"><strong>{1}</strong></td></tr>";
                result += string.Format(formatdivs, this.Resource("Document, Code") + ":", docType.Code);
                result += string.Format(formatdivs, this.Resource("Core, Name") + ":", HttpUtility.HtmlEncode(docType.Name));
                result += string.Format(formatdivs, this.Resource("Document, Description") + ":", docType.Description);
                result += "</tbody></table>";
            }

            return Json(new { error = false, reason = result });
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMinTrdInfo(string Id)
        {
            Guid guid;
            Guid.TryParse(Id, out guid);
            var trd = TrdService.GetTrd(guid);

            var result = "";
            if (trd != null)
            {
                result = "<table><tbody><caption style=\"background: none;border: none;\">" + this.Resource("Document, DocumentType") + " " + this.Resource("Document, Inactive") + "(TVD)</caption>";
                const string formatdivs = "<tr><td class=\"tcolumna1\"><strong>{0}</strong></td><td class=\"tcolumna2\"><strong>{1}</strong></td></tr>";
                result += string.Format(formatdivs, this.Resource("Document, Code") + ":", trd.Code);
                result += string.Format(formatdivs, this.Resource("Core, Name") + ":", HttpUtility.HtmlEncode(trd.Name));
                result += string.Format(formatdivs, this.Resource("Document, Description") + ":", trd.Description);
                result += "</tbody></table>";
            }

            return Json(new { error = false, reason = result });
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMinFieldCompressedInfo(string fieldCode, string docCode)
        {
            var field = CompressService.GetDocumentFieldValueCompressed(fieldCode,docCode);
            
            var result = "";
            if (field != null)
            {
                var fieldAbox = CustomFieldService.GetField(field.FieldCompressed.AboxId);

                result = "<table><tbody>";
                const string formatdivs = "<tr><td class=\"tcolumna1\"><strong>{0}</strong></td><td class=\"tcolumna2\"><strong>{1}</strong></td></tr>";
                result += string.Format(formatdivs, this.Resource("Document, Code") + ":", fieldAbox != null ? $"<a href=\"/Core/Fields/Show/{fieldAbox.Id}?entity=Document\" target=\"_blank\">{field.FieldCompressed.Code}</a>" : field.FieldCompressed.Code);
                result += "<br>";
                result += string.Format(formatdivs, this.Resource("Core, Value") + ":", field.Value+$" ({field.RawValue})");
                result += string.Format(formatdivs, this.Resource("Core, Type") + ":", field.FieldCompressed.Type);
                result += string.Format(formatdivs, this.Resource("Core, Description") + ":", field.FieldCompressed.Description);
                if (!string.IsNullOrEmpty(field.FieldCompressed.ImportId))
                    result += string.Format(formatdivs, this.Resource("Document, ImportId") + ":", field.FieldCompressed.ImportId);
                result += "</tbody></table>";
            }

            return Json(new { error = false, reason = result });
        }


        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMinFieldXmlCompressedInfo(string fieldCode, string typeField, string val, string stringValue, string description)
        {
            var field = CustomFieldService.GetField(fieldCode);

            var result = "";
            if (!string.IsNullOrEmpty(fieldCode))
            {
                result = "<table><tbody>";
                const string formatdivs = "<tr><td class=\"tcolumna1\"><strong>{0}</strong></td><td class=\"tcolumna2\"><strong>{1}</strong></td></tr>";
                result += string.Format(formatdivs, this.Resource("Document, Code") + ":", field != null ? $"<a href=\"/Core/Fields/Show/{field.Id}?entity=Document\" target=\"_blank\">{fieldCode}</a>" : fieldCode);
                result += "<br>";
                result += string.Format(formatdivs, this.Resource("Core, Value") + ":", stringValue + $" ({val})");
                result += string.Format(formatdivs, this.Resource("Core, Type") + ":", typeField);
                result += string.Format(formatdivs, this.Resource("Core, Description") + ":", description);
                result += "</tbody></table>";
            }

            return Json(new { error = false, reason = result });
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMinFolderCompressedInfo(string Id)
        {
            Guid guid;
            Guid.TryParse(Id, out guid);
            var folder = CompressService.GetFolderCompressed(guid);

            var result = "";
            if (folder != null)
            {
                result = "<table><tbody><caption style=\"background: none;border: none;\">" + this.Resource("Document, Folder") + " (Inactivo)</caption>";
                const string formatdivs = "<tr><td class=\"tcolumna1\"><strong>{0}</strong></td><td class=\"tcolumna2\"><strong>{1}</strong></td></tr>";
                result += string.Format(formatdivs, this.Resource("Document, Code") + ":", folder.Code);
                result += string.Format(formatdivs, this.Resource("Core, Name") + ":", HttpUtility.HtmlEncode(folder.Name));
                result += string.Format(formatdivs, this.Resource("Document, Description") + ":", folder.Description);
                result += "</tbody></table>";
            }

            return Json(new { error = false, reason = result });
        }

        [RequiresPermission("")]
        public JsonResult GetMasterListElementsJson(string masterListId, string query, string filter)
        {
            List<object> result = new List<object>();

            if (!string.IsNullOrEmpty(masterListId))
            {
                var masterList = CustomFieldService.GetMasterList(masterListId);

                var listElements = masterList.ListElements;

                if (!string.IsNullOrEmpty(query))
                {
                    listElements = listElements.Where(x => x.Value.SingleString.RemoveAccentsAndLowercase().Contains(query.RemoveAccentsAndLowercase()) || x.Code.RemoveAccentsAndLowercase().Contains(query.RemoveAccentsAndLowercase())).ToList();
                }
                if (!string.IsNullOrEmpty(filter))
                {
                    Regex reg = new Regex(filter);
                    foreach (var listElement in listElements.Where(x => reg.IsMatch(x.Code)).OrderBy(x => x.Value))
                    {
                        result.Add(new { id = listElement.Id.ToString(), nameMasterList = listElement.ChildList != null ? listElement.ChildList.Name : string.Empty, codeMasterList = listElement.ChildList != null ? listElement.ChildList.Code : string.Empty, value = listElement.Value.SingleString, hasChild = listElement.ChildList != null, code = listElement.Code });
                    }
                }
                else
                {
                    foreach (var listElement in listElements.OrderBy(x => x.Value))
                    {
                        result.Add(new { id = listElement.Id.ToString(), nameMasterList = listElement.ChildList != null ? listElement.ChildList.Name : string.Empty, codeMasterList = listElement.ChildList != null ? listElement.ChildList.Code : string.Empty, value = listElement.Value.SingleString, hasChild = listElement.ChildList != null, code = listElement.Code });
                    }
                }
            }

            return Json(result);
        }
        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ReactiveDocumentCompress(string Id)
        {
            Guid.TryParse(Id, out Guid index);
            DocumentCompressed documentCompressed = CompressService.GetDocumentCompressed(index);
            var session = new NHibernate.Burrow.BurrowFramework().GetSession(typeof(DocumentCompressed));

            if (documentCompressed == null)
            {
                ReactiveCompressmodule msg = new ReactiveCompressmodule { Error = $"No se encontro documentos inactivos con el id: {Id}" };
                return Json(JsonConvert.SerializeObject(msg), JsonRequestBehavior.AllowGet);
            }

            try
            {
                if (DocumentService.FindAllDocumentsQueryOver().Where((x) => x.Code == documentCompressed.Code).RowCount() > 0)
                {
                    ReactiveCompressmodule msg = new ReactiveCompressmodule { Error = $"Ya existe un documento en el activo con ese código: {documentCompressed.Code}" };
                    return Json(JsonConvert.SerializeObject(msg), JsonRequestBehavior.AllowGet);
                }

                if (CompressService.FindAllDocumentsCompressedQueryOver().Where((x) => x.Code == documentCompressed.Code && x.IsRemove).RowCount() > 0)
                {
                    ReactiveCompressmodule msg = new ReactiveCompressmodule { Error = $"Una version de este documento inactivo, ya a sido activada previamente. Código de la version activa: {documentCompressed.Code}" };
                    return Json(JsonConvert.SerializeObject(msg), JsonRequestBehavior.AllowGet);
                }


                string InactiveFileRootPath = CompressService.GetRootPath();
                string AnnexesRootPath = CompressService.GetAnnexesRootPath();
                string ActvieFileRootPath = repositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath;

                var anexxes = CompressService.GetAnnexedsByDocumentQueryOver(documentCompressed.Code).List();
                var relations = CompressService.GetDocumentRelations(documentCompressed).ToList();
                string message = "";
                var fieldvalues = documentCompressed.DocumentFieldValuesCompressed;
                var doc = DocumentService.ConvertToActiveCcompressDocument(documentCompressed, InactiveFileRootPath, AnnexesRootPath,
                                 ActvieFileRootPath, fieldvalues, anexxes, relations, this, ref message);

                if (doc == null)
                {
                    ReactiveCompressmodule reactiveCompressError = new ReactiveCompressmodule { Error = message };
                    var jsonCompressError = JsonConvert.SerializeObject(reactiveCompressError);
                    return Json(jsonCompressError, JsonRequestBehavior.AllowGet);
                }

                doc.DateCreated = documentCompressed.DateCreated;
                DocumentRepository.SaveOrUpdateContent(doc, false);
               

                var documentInactiveList = CompressService.FindAllDocumentsCompressedQueryOver().Where(x => x.Code == documentCompressed.Code);

                if (documentInactiveList != null && documentInactiveList.TotalCount() >= 1)
                {
                    using (var trans = session.BeginTransaction())
                    {
                        var result = session.CreateSQLQuery($"UPDATE DocumentsCompressed SET isRemove = 1 WHERE Code = '{documentCompressed.Code}'").UniqueResult();
                        trans.Commit();
                    }
                }

                ReactiveCompressmodule reactiveCompressmodule = new ReactiveCompressmodule { Document = doc, Messages = message };
                string json = "";
                json = JsonConvert.SerializeObject(reactiveCompressmodule);
                return Json(json, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                try
                {

                    Document document = DocumentService.GetDocument(documentCompressed.Code);
                    if (document != null)
                    {
                        document.DateCreated = documentCompressed.DateCreated;
                        document.IsRemoved = false;
                        DocumentRepository.SaveOrUpdateContent(document, false);
                    }
                   

                    documentCompressed.IsRemove = false;

                    CompressService.SaveOrUpdateDocumentCompressed(documentCompressed);

                }
                catch (Exception e)
                {
                    ReactiveCompressmodule reactiveCompressError = new ReactiveCompressmodule { Error = e.Message };
                    var jsonCompressError = JsonConvert.SerializeObject(reactiveCompressError);
                    return Json(jsonCompressError, JsonRequestBehavior.AllowGet);
                }

                ReactiveCompressmodule reactiveCompressmodule = new ReactiveCompressmodule { Error = ex.Message };
                var json = JsonConvert.SerializeObject(reactiveCompressmodule);
                return Json(json, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        [RequiresPermission("View")]
        public PartialViewResult GetViewCompress(string Code, string path, string fileRootPath, string descent = "", string mainFileId = "")
        {
            DocumentCompressed documentCompressed = CompressService.GetDocumentCompressed(Code);
            var doc = DocumentService.GetDocument(Code);
            if(descent.ToLower () .Contains ("compressed"))
            {
                path = string.IsNullOrEmpty(path)? !documentCompressed.DocumentFilePath.IsNullOrEmpty() ? documentCompressed.DocumentFilePath : string.Empty:path;
                fileRootPath = string.IsNullOrEmpty(fileRootPath)? CompressService.GetRootPath():fileRootPath ;
                mainFileId = "";
            }
            else if(descent .ToLower().Contains ("abox"))
            {
                fileRootPath  = string.IsNullOrEmpty(fileRootPath)? repositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath:fileRootPath ;
                path = string.IsNullOrEmpty(path)? doc.MainFile != null ? doc.MainFile.Path.ToString() : "":path;
                mainFileId = string.IsNullOrEmpty(mainFileId) ? doc.MainFile != null ? doc.MainFile.Id.ToString() : "" : mainFileId;
            }            
            string levelrisk = documentCompressed != null ? documentCompressed.LevelRisk : "";
            string  Author = documentCompressed != null ? documentCompressed .Author :"";
            if(ExistsRiskLevelCheckCompressed ("Document",Author,levelrisk))
            {
                return PartialView("~/Areas/Document/Views/Compress/ExtensionsViews/AcessDenied.cshtml");
            }           
            if (!string.IsNullOrEmpty(path) && path.StartsWith("\\"))
                path = path.Remove(0, 1);
            else if(path==null)
                path = "";
            var fullPath = Path.Combine(fileRootPath, path);
            if (!System.IO.File.Exists(fullPath)) { return PartialView("~/Areas/Document/Views/Compress/ExtensionsViews/ViewNotFound.cshtml"); } //Se comprueba que exista el anexo
            var fileLink = "";
            DocumentMainFileType mainFileType = CompressService.GetMainFileTypeCompressed(path, fileRootPath);
            if (descent == "abox")
            {
                switch (mainFileType)
                {                            
                    case DocumentMainFileType.Mht:
                    case DocumentMainFileType.Pdf:
                        fileLink = Url.Action("GetPdf", "File", new RouteValueDictionary(new { id = mainFileId, area = "Network" }));
                        break;
                    case DocumentMainFileType.Tif:
                    case DocumentMainFileType.Image:
                        fileLink = Url.Action("GetImg", "Compress", new RouteValueDictionary(new { src = path, repository = fileRootPath }));
                        break;
                    case DocumentMainFileType.PlainText:
                        fileLink = fullPath;
                        break;
                    case DocumentMainFileType.Mail:
                    case DocumentMainFileType.Document:
                        fileLink = Url.Action("GetCompressPdf", "File", new RouteValueDictionary(new { src = path, repository = fileRootPath, area = "Network" }));
                        break;
                    case DocumentMainFileType.Web:
                        fileLink = Url.Action("GetCompressHtml", "File", new RouteValueDictionary(new { src = path, repository = fileRootPath, area = "Network" }));
                        break;
                    default:
                        fileLink = fullPath;
                        break;
                }
            }
            else if (descent == "abox-compressed")
            {
                switch (mainFileType)
                {                    
                    case DocumentMainFileType.Mht:
                    case DocumentMainFileType.Mail:
                    case DocumentMainFileType.Pdf:
                    case DocumentMainFileType.Document:
                        fileLink = Url.Action("GetCompressPdf", "File", new RouteValueDictionary(new { src = path, repository = fileRootPath, area = "Network" }));
                        break;
                    case DocumentMainFileType.Tif:
                    case DocumentMainFileType.Image:
                        fileLink = Url.Action("GetImg", "Compress", new RouteValueDictionary(new { src = path, repository = fileRootPath }));
                        break;
                    case DocumentMainFileType.Web:
                        fileLink = Url.Action("GetCompressHtml", "File", new RouteValueDictionary(new { src = path, repository = fileRootPath, area = "Network" }));
                       break;
                    case DocumentMainFileType.PlainText:
                        fileLink = fullPath;
                        break;
                    default:
                        fileLink = fullPath;
                        break;
                }
            }
            var model = new CompressExtensionsViewModel
            {
                src = fileLink,
                docId = mainFileId
            };
            switch (mainFileType)
            {
                case DocumentMainFileType.Document:
                case DocumentMainFileType.Mht:
                case DocumentMainFileType.Mail:
                case DocumentMainFileType.Pdf:
                case DocumentMainFileType.PlainText:
                    {
                        if (mainFileType == DocumentMainFileType.PlainText)
                            model.plainTextData = CompressService.LoadPlainTextData(fileLink);
                        return PartialView("~/Areas/Document/Views/Compress/ExtensionsViews/ViewPdf.cshtml", model);
                    }
                case DocumentMainFileType.Tif:
                case DocumentMainFileType.Image:
                    return PartialView("~/Areas/Document/Views/Compress/ExtensionsViews/ViewImage.cshtml", model);
                case DocumentMainFileType.Web:
                    return PartialView("~/Areas/Document/Views/Compress/ExtensionsViews/ViewPdf.cshtml", model);
                default:
                    return PartialView("~/Areas/Document/Views/Compress/ExtensionsViews/ViewNotSupported.cshtml");
            }            
        }

        [RequiresPermission("Download")]
        public void CreateDocumentCompressedZip(Guid id)
        {
            var document = CompressService.GetDocumentCompressed(id);
            if (document != null)
            {
                using (var zip = new ZipFile())
                {
                    var rep = new FileRepository("", CompressService.GetRootPath());
                    if (!document.DocumentFilePath.IsNullOrEmpty())
                    {
                        var stream = rep.GetContent(document.DocumentFilePath);
                        if (stream != null) zip.AddEntry(Path.GetFileName(document.DocumentFilePath), stream);
                    }

                    if (!document.AnnexesZipFilePath.IsNullOrEmpty())
                    {
                        var stream = rep.GetContent(document.AnnexesZipFilePath);
                        if (stream != null) zip.AddEntry(Path.GetFileName(document.AnnexesZipFilePath), stream);
                    }

                    if (!document.VersionsZipFilePath.IsNullOrEmpty())
                    {
                        var stream = rep.GetContent(document.VersionsZipFilePath);
                        if (stream != null) zip.AddEntry(Path.GetFileName(document.VersionsZipFilePath), stream);
                    }

                    if (!document.MetadataFilePath.IsNullOrEmpty())
                    {
                        var stream = rep.GetContent(document.MetadataFilePath);
                        if (stream != null) zip.AddEntry(Path.GetFileName(document.MetadataFilePath), stream);
                    }

                    if (!document.AnnexesFilePath.IsNullOrEmpty())
                    {

                        //Crear zip para anexos migrados
                        var annexesPaths = document.AnnexesFilePath.Split('|');
                        var repAnnexes = new FileRepository("", CompressService.GetAnnexesRootPath());
                        var hasFiles = false;
                        using (var annexesZip = new ZipFile())
                        {
                            foreach (var annexPath in annexesPaths)
                            {
                                if (!string.IsNullOrWhiteSpace(annexPath))
                                {
                                    var stream = repAnnexes.GetContent(annexPath);
                                    if (stream != null)
                                    {
                                        annexesZip.AddEntry(Path.GetFileName(annexPath), stream);
                                        hasFiles = true;
                                    }
                                }
                            }
                            MemoryStream ms = new MemoryStream();
                            annexesZip.Save(ms);
                            ms.Position = 0;
                            if (hasFiles)
                            {
                                zip.AddEntry(string.Format("MigratedAnnexes_{0}.zip", ReplaceIllegalCharactersFileName(document.Name)), ms);
                            }
                        }
                    }
                    var zipName = string.Format("{0}.zip", document.Code);
                    Response.Clear();
                    Response.ContentType = "application/zip";
                    Response.AppendHeader("content-disposition", "attachment; filename=" + zipName);
                    zip.Save(Response.OutputStream);
                }

                Response.Flush();
                Response.Close();
            }
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult CheckZipFiles(string id)
        {
            
            var existFiles = false;
            try
            {
                Guid guid;
                Guid.TryParse(id, out guid);
                var document = CompressService.GetDocumentCompressed(guid);
                if (document != null)
                {
                    var rep = CompressService.GetRootPath();
                    if (!document.DocumentFilePath.IsNullOrEmpty())
                    {
                        var path = Path.Combine(rep, document.DocumentFilePath);
                        if (System.IO.File.Exists(path))
                        {
                            return Json(new { exist = true });
                        }
                    }
                    if (!document.AnnexesZipFilePath.IsNullOrEmpty())
                    {
                        var path = Path.Combine(rep, document.AnnexesZipFilePath);
                        if (System.IO.File.Exists(path))
                        {
                            return Json(new { exist = true });
                        }
                    }
                    if (!document.VersionsZipFilePath.IsNullOrEmpty())
                    {
                        var path = Path.Combine(rep, document.VersionsZipFilePath);
                        if (System.IO.File.Exists(path))
                        {
                            return Json(new { exist = true });
                        }
                    }

                    if (!document.MetadataFilePath.IsNullOrEmpty())
                    {
                        var path = Path.Combine(rep, document.MetadataFilePath);
                        if (System.IO.File.Exists(path))
                        {
                            return Json(new { exist = true });
                        }
                    }

                    if (!document.AnnexesFilePath.IsNullOrEmpty())
                    {
                        var annexesPaths = document.AnnexesFilePath.Split('|');
                        var repAnnexes = CompressService.GetAnnexesRootPath();
                        using (var annexesZip = new ZipFile())
                        {
                            foreach (var annexPath in annexesPaths)
                            {
                                if (!string.IsNullOrWhiteSpace(annexPath))
                                {
                                    var path = Path.Combine(repAnnexes, annexPath);
                                    if (System.IO.File.Exists(path))
                                    {
                                        existFiles = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
                return Json(new { exist = existFiles });
            }
            catch (Exception e)
            {
                return Json(new { exist = existFiles, error = e });
            }
        }

        private string ReplaceIllegalCharactersFileName(string fileName)
        {
            string regexSearch = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
            Regex r = new Regex(string.Format("[{0}]", Regex.Escape(regexSearch)));
            return r.Replace(fileName, "");
        }


        [RequiresPermission("Download")]
        [AcceptVerbs("GET")]
        public ActionResult GetFileCompressed(string filePath, string mimeType = "", string repository = "") //Descargar anexo principal del documento compactado.
        {
            var fileName = "";
            var fileMime = "";

            if (!mimeType.IsNullOrEmpty())
            {
                fileMime = mimeType;
            }
            else
            {
                fileMime = MimeHelper.MimeType(filePath);
            }
            if (filePath.StartsWith("\\")) filePath = filePath.Remove(0, 1);
            fileName = Path.GetFileName(filePath);

            var rep = new FileRepository("", repository);
            var content = rep.GetContent(filePath);           
       
            if (content == null)
            {
                return Content($"<script type=\"text/javascript\"> alert(\"{this.Resource("Core, NotFoundFile")}\") </script>");
            }

            return File(content, fileMime, fileName);

        }

        [RequiresPermission("View")]
        [AcceptVerbs("GET")]
        public ActionResult GetImg(string src, string repository = "")
        {
            if (src.StartsWith("\\")) src = src.Remove(0, 1);
            var path = Path.Combine(repository, src);
            if (!System.IO.File.Exists(path))
            {
                return null;
            }
            using (Image img = Image.FromFile(path))
            {
                using (var streak = new MemoryStream())
                {
                    img.Save(streak, System.Drawing.Imaging.ImageFormat.Png);
                    return File(streak.ToArray(), "image/png");
                }
            }            
        }

        [HttpGet]
        [RequiresPermission("View")]
        private IList<MvcHtmlString> GetInputsMetadataView(string docType, CompressSearchViewModel searchModel)
        {
            IList<MvcHtmlString> fieldsHtml = new List<MvcHtmlString>();
            var numField = 0;
            bool haveCriterias = false;

            if (!docType.IsNullOrEmpty())
            {
                var docTypeSelected = DocumentService.GetDocumentType(docType);
                if (docTypeSelected != null)
                {
                    var schemas = FieldService.FindAllSchemas(docTypeSelected);
                    if (schemas.Any())
                    {
                        if (searchModel.MetadataCriterias.Any())
                        {
                            haveCriterias = true;
                        }

                        foreach (var schema in schemas.OrderBy(x=> x.Position))
                        {
                            if (schema.Fields.Any())
                            {
                                foreach (var field in schema.Fields.Where(x => x.Compressible && x.Searchable).OrderBy(x=> x.Position))
                                {
                                    string searchedValue = "";
                                    string idSelected = "";
                                    if (haveCriterias)
                                    {
                                        searchedValue = searchModel.MetadataCriterias.Where(x => x.Id == field.Id).Select(x => x.Value).FirstOrDefault();
                                        foreach (var criteria in searchModel.MetadataCriterias)
                                        {
                                            if (field.Id == criteria.Id)
                                            {
                                                if (field.Type == FieldType.MasterList || field.Type == FieldType.List || field.Type.ToLower().Contains("organizationdatabaselink") || field.Type == FieldType.Organization)
                                                {
                                                    searchedValue = criteria.Value;
                                                    idSelected = criteria.SelectedId;
                                                }
                                                else
                                                {
                                                    searchedValue = criteria.Value;
                                                }
                                            }
                                        }
                                        if (searchedValue == null)
                                        {
                                            searchedValue = "";
                                        }
                                    }
                                    MvcHtmlString fieldHtml = null;
                                    if (field.Type == FieldType.Boolean)
                                    {
                                        fieldHtml = GetBooleanFieldHtml(GetHtmlHelper(this), field, numField, searchedValue);
                                    }
                                    else if (field.Type == FieldType.Date)
                                    {
                                        fieldHtml = GetDateFieldHtml(GetHtmlHelper(this), field, numField, searchedValue);
                                    }
                                    else if (field.Type == FieldType.AdvancedDate)
                                    {
                                        fieldHtml = GetDateFieldHtml(GetHtmlHelper(this), field, numField, searchedValue);
                                    }
                                    else if (field.Type == FieldType.List)
                                    {
                                        fieldHtml = GetListFieldHtml(GetHtmlHelper(this), field, numField, searchedValue, idSelected);
                                    }
                                    else if (field.Type == FieldType.MasterList)
                                    {
                                        fieldHtml = GetMasterListHtml(GetHtmlHelper(this), field, numField, searchedValue, idSelected);
                                    }
                                    else if (field.Type == FieldType.Organization)
                                    {
                                        fieldHtml = GetOrganizationFieldtHtml(GetHtmlHelper(this), field, numField, searchedValue, idSelected);
                                    }
                                    else if (field.Type.ToLower().Contains("organizationdatabaselink"))
                                    {
                                        fieldHtml = GetOrgDatabaseLinkFieldHtml(GetHtmlHelper(this), field, numField, searchedValue, idSelected);
                                    }
                                    else
                                    {
                                        fieldHtml = GetFieldHtml(GetHtmlHelper(this), field, numField, searchedValue);
                                    }

                                    if (fieldHtml != null)
                                    {
                                        fieldsHtml.Add(fieldHtml);
                                    }

                                    numField++;
                                }
                            }
                        }
                    }
                }

            }

            return fieldsHtml;
        }
       
        //Metodos para dibujar Html de los metadatos para busqueda en el visor combinado.
        private MvcHtmlString GetDateFieldHtml(HtmlHelper helper, Field field, int numField, string searchedValue)
        {
            var sb = new StringBuilder();
            sb.Append(helper.Label(string.Format("{0}: ", field.Name.ToString()), new { @class = "labelField" }));
            sb.Append(helper.DateTimePicker("field_" + numField.ToString(), searchedValue, new { @class = "field_criteria" }));
            sb.Append(helper.Hidden("fieldValue_" + field.Id, "", new{ @class="field_value"}));
            return MvcHtmlString.Create(sb.ToString());
        }
        private MvcHtmlString GetBooleanFieldHtml(HtmlHelper helper, Field field, int numField, string searchedValue)
        {
            var sb = new StringBuilder();
            sb.Append(helper.Label(string.Format("{0}: ", field.Name.ToString()), new { @class = "labelField" }));
            var values = new Dictionary<string, string>() { { "true", helper.Resource("Core, Yes") }, { "false", helper.Resource("Core, No") } };
            sb.Append(helper.DropDownList("field_" + numField.ToString(), new SelectList(values, "key", "value", searchedValue), "Seleccione", new { @class = "field_criteria" }));
            sb.Append(helper.Hidden("fieldValue_" + field.Id, "", new { @class = "field_value" }));

            return MvcHtmlString.Create(sb.ToString());
        }

        //currency, decimal, int, text
        private MvcHtmlString GetFieldHtml(HtmlHelper helper, Field field, int numField, string searchedValue)
        {
            var sb = new StringBuilder();

            sb.Append("<label class='labelField'>" + string.Format("{0}: ", field.Name.ToString()) + "</label>");
            if (field.Type == FieldType.Int || field.Type == FieldType.Decimal)
            {
                sb.Append(helper.TextBox("field_" + numField.ToString(), searchedValue, new { placeholder = field.Name.ToString(), @class = "field_criteria numberField" }));
            }
            else
            {
                sb.Append(helper.TextBox("field_" + numField.ToString(), searchedValue, new { placeholder = field.Name.ToString(), @class = "field_criteria" }));
            }
            sb.Append(helper.Hidden("fieldValue_" + field.Id, "", new { @class = "field_value" }));

            return MvcHtmlString.Create(sb.ToString());
        }

        private MvcHtmlString GetListFieldHtml(HtmlHelper helper, Field field, int numField, string searchedValue, string searchedId)
        {
            var sb = new StringBuilder();
            sb.Append(helper.Label(string.Format("{0}: ", field.Name.ToString()), new { @class = "labelField" }));
            var listField = field as ListField;

            if (listField != null)
            {
                List<SelectListItem> items = new List<SelectListItem>();
                foreach (var element in listField.ListElements)
                {
                    var selected = false;
                    if (element.Id.ToString() == searchedId)
                    {
                        selected = true;
                    }
                    items.Add(new SelectListItem() { Value = "{'id': '" + element.Id + "','code': '" + element.Code + "'}", Text = element.Value.SingleString, Selected = selected});
                }

                sb.Append(helper.DropDownList("field_" + numField.ToString(), items, helper.Resource("Core, SelectEntity", helper.Resource("Core, Value").ToLower()), new { @class = "field_criteria" }));
                sb.Append(helper.Hidden("specialFValue_" + field.Id, "", new { @class = "field_value" }));
                
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        private MvcHtmlString GetMasterListHtml(HtmlHelper helper, Field field, int numField, string searchedValue, string idSearched)
        {
            
            var sb = new StringBuilder();
            sb.Append(helper.Label(string.Format("{0}: ", field.Name.ToString()), new { @class = "labelField" }));
            var sbFunctions = new StringBuilder();
            var masterListField = field as MasterListField;
            

            if (masterListField != null && masterListField.MasterList != null)
            {


                var listlevel = 1;
                var currentList = masterListField.MasterList;

                var rootReference = string.Empty;

                var scriptContainer = new ScriptContainer(helper.ViewContext.HttpContext);
                var urlHelper = new UrlHelper(System.Web.HttpContext.Current.Request.RequestContext);


                const string regFilterAllList = "";

                sbFunctions.Append("<script src=\"" + urlHelper.Content("~/Content/Javascript/adapting.common.js") + "\"> </script>");
                sbFunctions.Append("<script src=\"" + urlHelper.Content("~/Content/Javascript/adapting.extensions.fields.masterListForCompress.js") + "\"> </script>");

                sbFunctions.Append("<script type=\"text/javascript\"> var masterList = adapting.extensions.fields.masterList;");

                var url = GetMasterListPath("GetMasterListElementsJson");

                var fieldNameBinder = $"field{field.Id}_{field.Schema.Id}";
                var idForCompress = string.Format("field{0}_{1}_{2}", field.Id, field.Schema.Id, listlevel);
                sb.Append(helper.Hidden("specialFValue_" + field.Id, searchedValue, new{ id = "f" + idForCompress + "_ForCompress" }));
                sb.Append(helper.Hidden(fieldNameBinder, idSearched));
                sbFunctions.Append("$(document).ready(function() {");
                var hasChild = true;
                var splitValues = idSearched.Split(',');
                do
                {
                    var reference = "";

                    if (listlevel <= splitValues.Length)
                    {
                        reference = splitValues[listlevel - 1];
                    }

                    if (listlevel == 1)
                    {
                        var fieldName = string.Format("field{0}_{1}_{2}", field.Id, field.Schema.Id, listlevel);

                        var currentListElement = currentList.ListElements.SingleOrDefault(x => x.Id.ToString() == reference);

                        sbFunctions.Append($"masterList.createAutocomplete(\"f{fieldName}\",\"{url}\",\"{regFilterAllList}\",\"{currentList.Code}\",\"{field.ShowChildLists}\");");
                        if (currentListElement == null) hasChild = false;
                        if (currentListElement != null && currentListElement.ChildList == null) hasChild = false;

                        sb.Append(helper.TextBox("f" + fieldName, currentListElement != null ? currentListElement.Value.SingleString : string.Empty, new { @class = "field_criteria", placeholder = currentListElement != null ? currentListElement.MasterList.Name : field.MasterList.Name}));
                        sb.Append(helper.Hidden("f" + fieldName + "_Value", currentListElement != null ? currentListElement.Id.ToString() : string.Empty));
                    }
                    else
                    {
                        var result =
                            currentList.ListElements.SingleOrDefault(x => x.Id.ToString() == rootReference && x.ChildList != null);

                        if (result != null)
                        {
                            var fieldName = string.Format("field{0}_{1}_{2}", field.Id, field.Schema.Id, listlevel);

                            currentList = result.ChildList;

                            var defaultValue = currentList.ListElements.FirstOrDefault(x => x.Id.ToString() == reference);

                            sbFunctions.Append($"masterList.createAutocomplete(\"f{fieldName}\",\"{url}\",\"{regFilterAllList}\",\"{currentList.Code}\",\"{field.ShowChildLists}\");");
                            sb.Append(helper.TextBox("f" + fieldName, defaultValue != null ? defaultValue.Value.SingleString : string.Empty, new { placeholder = defaultValue != null ? defaultValue.MasterList.Name : result.MasterList.Name }));
                            sb.Append(helper.Hidden("f" + fieldName + "_Value", defaultValue != null ? defaultValue.Id.ToString() : string.Empty));

                        }
                        else
                        {
                            hasChild = false;
                        }
                    }

                    rootReference = reference;

                    listlevel++;
                    if (!field.ShowChildLists)
                    {
                        hasChild = false;
                    }

                } while (hasChild);
                
                sbFunctions.Append("});");

            }

            return MvcHtmlString.Create(sbFunctions + "</script>" + sb);
          
        }
        private static string GetMasterListPath(string nameMethod)
        {
            var uri = System.Web.HttpContext.Current.Request.Url;
            var url = uri.AbsoluteUri;

            string protocol = url.Split('/')[0];
            string host = url.Split('/')[2];
            string path = url.Split('/')[3];

            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? $"/Core/MasterListElements/{nameMethod}" : $"/{path}/Core/MasterListElements/{nameMethod}";

            return string.Format("{0}//{1}{2}", protocol, host, showPath);
        }

        private MvcHtmlString GetOrganizationFieldtHtml(HtmlHelper helper, Field field, int numField, string searchedValue, string idSearched)
        {
            Organization selectedOrganization = null;
            var popupName = "forCompress_" + numField.ToString();

            if (!string.IsNullOrEmpty(searchedValue))
            {
                Guid organizationId;
                if (Guid.TryParse(idSearched, out organizationId))
                {
                    selectedOrganization = UserService.GetOrganization(organizationId);
                }
            }

            var urlhelper = new UrlHelper(System.Web.HttpContext.Current.Request.RequestContext);
            var script = helper.AddScript(urlhelper.Content("~/Content/Javascript/ListFunctions.js"));
            var popup = CreateHtmlPopup(popupName, helper, urlhelper, null, selectedOrganization);
            var sb = new StringBuilder();
            sb.Append(helper.Label(string.Format("{0}: ", field.Name.ToString()), new { @class = "labelField" }));
            sb.Append(helper.Hidden("specialFValue_" + field.Id, searchedValue, new {id = "field_" + popupName}));
            sb.AppendFormat("{0} {1}", script, popup.ToHtmlString());
            return MvcHtmlString.Create(sb.ToString());
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetOrganizationCode(string id)
        {
            var result = "";
            Guid guid;
            Guid.TryParse(id, out guid);
            var org = UserService.GetOrganization(guid);
            if (org != null)
            {
                result = org.Code;
            }
            return Json(new { code = result });
        }

        private MvcHtmlString GetOrgDatabaseLinkFieldHtml(HtmlHelper helper, Field field, int numField, string searchedValue, string idSearched)
        {
            var sb = new StringBuilder();
            sb.Append(helper.Label(string.Format("{0}: ", field.Name.ToString()), new { @class = "labelField" }));
            var scripts = string.Empty;
            var urlhelper = new UrlHelper(System.Web.HttpContext.Current.Request.RequestContext);

            var hiddenName = "specialFValue_" + field.Id;
            var fieldName = "field" + field.Id;

            // Incluir css, scripts, etc
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.common.js"));
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.extensions.fields.organizationDataBaseLinkForCompress.js"));

            string completePath = GetPathOrgDataBaseLink();

            scripts += "<script type=\"text/javascript\">" +
                           "var organizationDataBaseLinkFieldForCompress = organizationDataBaseLinkFieldForCompress || adapting.extensions.fields.organizationDataBaseLinkForCompress;" +
                           "$(document).ready(function () {" +
                                "organizationDataBaseLinkFieldForCompress.onReady('" + fieldName + "','" + hiddenName + "', '" + completePath + "', '" + field.MinValue + "', '" + field.MaxValue + "');" +
                           "});" +
                       "</script>";

            // Cración del metadato

            if (string.IsNullOrEmpty(searchedValue))
            {
                sb.Append(helper.TextBox("visible" + fieldName));
                sb.Append(helper.Hidden(hiddenName));
            }
            else
            {
                var orgName = string.Empty;

                Guid guid;
                if (Guid.TryParse(idSearched, out guid))
                {
                    var userService = ServiceLocator.Current.GetInstance<IUserService>();
                    Organization organization = userService.GetOrganization(guid);

                    if (organization != null)
                    {
                        orgName = organization.Name;
                    }
                }

                sb.Append(helper.TextBox("visible" + fieldName, orgName));
                sb.Append(helper.Hidden(hiddenName, searchedValue));
            }

            return MvcHtmlString.Create(scripts + sb);
        }
        private static string GetPathOrgDataBaseLink()
        {
            var uri = System.Web.HttpContext.Current.Request.Url;
            var url = uri.AbsoluteUri;

            string protocol = url.Split('/')[0];
            string host = url.Split('/')[2];
            string path = url.Split('/')[3];

            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? "/Core/OrganizationDataBaseLink/GetOrganizations" : string.Format("/{0}/Core/OrganizationDataBaseLink/GetOrganizations", path);

            return string.Format("{0}//{1}{2}", protocol, host, showPath);
        }
        private static MvcHtmlString CreateHtmlPopup(string name, HtmlHelper helper, UrlHelper urlhelper, OrganizationType organizationType, Organization selectedOrganization)
        {
            //Crea la ruta que va abrir el popup de organizaciones, en el caso que tengamos seleccionado un tipo de organización se debe pasar ese parametro
            //como al filtro del popup "organizationType".
            var urlPopup = urlhelper.Action("ShowPopupOrganizations", "Organizations",
                new
                {
                    area = "Network",
                    singleResult = true,
                    organizationType =
                        organizationType != null ? organizationType.Id : Guid.Empty,
                    labelName = name
                });
            var popup = helper.ModalPopup<Organization, Guid>(name,
                urlPopup,
                helper.Resource("Core, organizations"),
                selectedOrganization != null
                    ? new List<Organization> { selectedOrganization }
                    : new List<Organization>());

            return popup;
        }

        public static HtmlHelper GetHtmlHelper(Controller controller)
        {
            var viewContext = new ViewContext(controller.ControllerContext, new FakeView(), controller.ViewData, controller.TempData, TextWriter.Null);
            return new HtmlHelper(viewContext, new ViewPage());
        }

        public class FakeView : IView
        {
            public void Render(ViewContext viewContext, TextWriter writer)
            {
                throw new NotSupportedException();
            }
        }
        public static string InvertNegativeString(string negstring)
        {
            var sb = new StringBuilder();


            for (int i = 0; i < negstring.Length; i++)
            {
                var digit = negstring[i];

                if (digit >= '0' && digit <= '9')
                {
                    var x = '9' - digit;

                    sb.Append(x);
                }
                else
                {
                    sb.Append(digit);
                }

            }

            return sb.ToString();
        }

        #region IMPORTADOR

        private const string VALIDATING = "VALIDATING";
        private const string IMPORTING = "IMPORTING";

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        [IsVisible]
        public ActionResult ReactivationOfMultipleDocuments(ImportCompressViewModel model)
        {
            model.Token = $"reactivation-{Guid.NewGuid()}";

            return View("ReactivationOfMultipleDocuments", model);
        }

        #region ValidateReactivation

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        public JsonResult ValidateReactivation(ImportCompressViewModel model)
        {
            if (model.Xml == null)
            {
                return Json(new GenericRequestResponse(false, "XML de importacion no encontrado"), JsonRequestBehavior.AllowGet);
            }

            if (string.IsNullOrEmpty(model.Token))
            {
                return Json(new GenericRequestResponse(false, "TokenCliente no encontrado"), JsonRequestBehavior.AllowGet);
            }

            Task.Factory.StartNew(() =>
            {
                ValidateReactivation(model.Token, model.Xml, model.batchSizeImport);
            });

            return Json(new GenericRequestResponse(true), JsonRequestBehavior.AllowGet);
        }
        private void ValidateReactivation(string tokenClient, Stream xml, int batchSize)
        {
            #region Validacion XML
            var serializer = new XmlSerializer(typeof(XmlCodeDocumentsSerializer));

            var reader = XmlReader.Create(xml);

            XmlCodeDocumentsSerializer documentsSerialized = null;
            try
            {
                documentsSerialized = serializer.Deserialize(reader) as XmlCodeDocumentsSerializer;
            }
            catch (FormatException ex)
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, $"Error en el formato de los datos: {ex.Message}"));
                return;
            }
            catch (XmlException ex)
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message)));
                return;
            }
            catch (InvalidOperationException ex)
            {
                var innerExceptionMessage = ex.InnerException.Message;

                if (innerExceptionMessage.StartsWith("Carácter no válido"))
                {
                    innerExceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                }

                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, innerExceptionMessage)));
                return;
            }
            finally
            {
                reader.Close();
            }
            if (documentsSerialized == null || documentsSerialized.CodeDocuments == null || !documentsSerialized.CodeDocuments.Any())
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, "No se encontró Elementos validos en el XML"));
                return;
            }
            #endregion

            DbSession.OpenDbSession();
            RegisteredClient(tokenClient);

            var totalElements = documentsSerialized.CodeDocuments.Count;
            if (int.TryParse(ConfigurationManager.AppSettings["MaximumNumberOfItemsForImportCompressed"], out int maximumNumber) &&
                (maximumNumber < totalElements)
                )
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, $"El número de elementos a superado lo permitido ({maximumNumber})"));
                return;
            }

            if (batchSize > totalElements)
                batchSize = totalElements;
            var currentItemNumber = 1;
            var currentItemNumberView = 1;
            var stringLogs = new List<string>();
            bool _IsSuccess = true;
            foreach (var item in documentsSerialized.CodeDocuments)
            {
                bool _IsSuccessItem = true;
                try
                {
                    if (string.IsNullOrEmpty(item))
                    {
                        _IsSuccessItem = false;
                        stringLogs.Add($"{currentItemNumberView}/{totalElements}) Documento inactivo sin código");
                        goto SaltarValidacion;
                    }

                    stringLogs.Add($"<br/>{currentItemNumberView}/{totalElements}) Validando documento inactivo <b>{item}</b>:");

                    stringLogs.AddPropertyValidationLog("Code");
                    var documentCompressed = CompressService.GetDocumentCompressed(item);
                    if ((documentCompressed == null) ||(documentCompressed != null && documentCompressed.IsRemove))
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"No existe documento inactivo con el código {item}");
                        goto SaltarValidacion;
                    }

                    var doc = DocumentService.GetDocument(item);
                    if (doc != null && doc.IsRemoved == false)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"Ya existe documentos en el activo con el código {item}");
                        goto SaltarValidacion;
                    }

                    stringLogs.AddPropertyValidationLog("FolderCompressed");
                    if (documentCompressed.FolderCompressed == null)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"El documento inactivo no tiene folder");
                    }
                    else
                    {
                        var cf = DocumentService.GetCaseFolder(documentCompressed.FolderCompressed.Code);
                        var folder = DocumentService.GetFolder(documentCompressed.FolderCompressed.Code);
                        
                        if (folder == null && cf == null)
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"El documento inactivo no tiene folder o expediente, para asignar en el activo");
                        }
                    }

                    stringLogs.AddPropertyValidationLog("DocumentTypeCompresse");
                    if (documentCompressed.DocumentTypeCompressedId == null || documentCompressed.DocumentTypeCompressedId == Guid.Empty)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"El documento inactivo no tiene tipo documental");
                    }
                    else
                    {
                        var td = DocumentService.GetDocumentType(documentCompressed.DocumentTypeCompressed.AboxId);
                        if (td == null)
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"El documento inactivo no tiene tipo documental en el activo");
                        }
                        else
                        {
                            stringLogs.AddPropertyValidationLog("WorkflowState");
                            if (!string.IsNullOrEmpty(documentCompressed.WorkflowState))
                            {
                                var ListStateInfo = WorkflowService.GetAllStates(td.Workflow);
                                if (ListStateInfo == null || !ListStateInfo.Any())
                                {
                                    _IsSuccessItem = false;
                                    stringLogs.AddMessage($"Estado {documentCompressed.WorkflowState} no encontrado");
                                }
                                else if (!ListStateInfo.Any(x => x.StateName == documentCompressed.WorkflowState))
                                {
                                    _IsSuccessItem = false;
                                    stringLogs.AddMessage($"Estado {documentCompressed.WorkflowState} no encontrado");
                                }
                            }
                            else
                            {
                                _IsSuccessItem = false;
                                stringLogs.AddMessage($"Documento inactivo no tiene estado");
                            }
                        }
                    }

                    stringLogs.AddPropertyValidationLog("DocumentFilePath");
                    if (string.IsNullOrEmpty(documentCompressed.DocumentFilePath))
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"El documento inactivo no tiene fichero principal");
                    }
                    else
                    {
                        var UNCcompressDataPath = ConfigurationManager.AppSettings["UNCcompressDataPath"];
                        if (!string.IsNullOrEmpty(UNCcompressDataPath))
                        {
                            string path = Path.Combine(UNCcompressDataPath, documentCompressed.DocumentFilePath);
                            if (!System.IO.File.Exists(path))
                            {
                                _IsSuccessItem = false;
                                stringLogs.AddMessage($"No se encontró fichero con la ruta {documentCompressed.DocumentFilePath}");
                            }
                        }
                        else
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"La llave de configuración UNCcompressDataPath no está configurada");
                        }
                    }

                    if (!string.IsNullOrEmpty(documentCompressed.AnnexesFilePath))
                    {
                        var UNCcompressDataPath = ConfigurationManager.AppSettings["UNCcompressDataPath"];
                        if (!string.IsNullOrEmpty(UNCcompressDataPath))
                        {
                            string path = Path.Combine(UNCcompressDataPath, documentCompressed.AnnexesFilePath);
                            if (!System.IO.File.Exists(path))
                            {
                                _IsSuccessItem = false;
                                stringLogs.AddMessage($"No se encontró fichero con la ruta {documentCompressed.AnnexesFilePath}");
                            }
                        }
                        else
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"La llave de configuración UNCcompressDataPath no está configurada");
                        }
                    }


                }
                catch (Exception e)
                {
                    _IsSuccessItem = false;
                    stringLogs.Add($"Error validando el documento: {e.Message}");
                }

                SaltarValidacion:

                if (!_IsSuccessItem)
                {
                    _IsSuccess = false;
                }

                #region Respond to Customer
                currentItemNumberView++;
                if (currentItemNumber == batchSize)
                {
                    currentItemNumber = 0;
                    ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(_IsSuccess, string.Join("<br/>", stringLogs)));
                    stringLogs.Clear();
                    if (!ActiveClientReview(tokenClient))
                        return;
                }
                else
                {
                    currentItemNumber++;
                }
                #endregion

            }

            if (stringLogs.Any())
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(_IsSuccess, string.Join("<br/>", stringLogs)));
            }

            ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(_IsSuccess, true, "<br/> <br/> Fin de la validacion.."));

            DbSession.CloseDbSession();
        }

        #endregion

        #region ExecuteReactivation

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        public JsonResult ExecuteReactivation(ImportCompressViewModel model)
        {
            if (model.Xml == null)
            {
                return Json(new GenericRequestResponse(false, "XML de importacion no encontrado"), JsonRequestBehavior.AllowGet);
            }

            if (string.IsNullOrEmpty(model.Token))
            {
                return Json(new GenericRequestResponse(false, "TokenCliente no encontrado"), JsonRequestBehavior.AllowGet);
            }

            Task.Factory.StartNew(() =>
            {
                ExecuteReactivation(model.Token, model.Xml, model.batchSizeImport);
            });

            return Json(new GenericRequestResponse(true), JsonRequestBehavior.AllowGet);
        }
        private void ExecuteReactivation(string tokenClient, Stream xml, int batchSize)
        {
            #region Validacion XML
            var serializer = new XmlSerializer(typeof(XmlCodeDocumentsSerializer));

            var reader = XmlReader.Create(xml);

            XmlCodeDocumentsSerializer documentsSerialized = null;
            try
            {
                documentsSerialized = serializer.Deserialize(reader) as XmlCodeDocumentsSerializer;
            }
            catch (FormatException ex)
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, $"Error en el formato de los datos: {ex.Message}"));
                return;
            }
            catch (XmlException ex)
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message)));
                return;
            }
            catch (InvalidOperationException ex)
            {
                var innerExceptionMessage = ex.InnerException.Message;

                if (innerExceptionMessage.StartsWith("Carácter no válido"))
                {
                    innerExceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                }

                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, innerExceptionMessage)));
                return;
            }
            finally
            {
                reader.Close();
            }
            if (documentsSerialized == null || documentsSerialized.CodeDocuments == null)
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, "XML de importación no se pudo analizar"));
                return;
            }
            #endregion

            DbSession.OpenDbSession();
            RegisteredClient(tokenClient);

            var totalElements = documentsSerialized.CodeDocuments.Count;
            if (int.TryParse(ConfigurationManager.AppSettings["MaximumNumberOfItemsForImportCompressed"], out int maximumNumber) &&
                (maximumNumber < totalElements)
                )
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, $"El número de elementos a superado lo permitido ({maximumNumber})"));
                return;
            }

            if (batchSize > totalElements)
                batchSize = totalElements;
            var currentItemNumber = 1;
            var currentItemNumberView = 1;
            var stringLogs = new List<string>();
            bool _IsSuccess = true;
            foreach (var item in documentsSerialized.CodeDocuments)
            {
                bool _IsSuccessItem = true;
                try
                {
                    if (string.IsNullOrEmpty(item))
                    {
                        _IsSuccessItem = false;
                        stringLogs.Add($"{currentItemNumberView}/{totalElements}) Documento inactivo sin código");
                        goto SaltarValidacion;
                    }

                    stringLogs.Add($"<br/>{currentItemNumberView}/{totalElements}) Reactivando documento inactivo <b>{item}</b>:");

                    stringLogs.AddPropertyValidationLog("Code");
                    var documentCompressed = CompressService.GetDocumentCompressed(item);
                    if ((documentCompressed == null) || (documentCompressed != null && documentCompressed.IsRemove))
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"No existe documento inactivo con el código {item}");
                        goto SaltarValidacion;
                    }

                    var document = DocumentService.GetDocument(item);
                    if (document != null && document.IsRemoved == false)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"Ya existe documentos en el activo con el código {item}");
                        goto SaltarValidacion;
                    }

                    string InactiveFileRootPath = ConfigurationManager.AppSettings["UNCcompressDataPath"];
                    string AnnexesRootPath = CompressService.GetAnnexesRootPath();
                    string ActvieFileRootPath = repositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath;
                    var anexxes = CompressService.GetAnnexedsByDocumentQueryOver(documentCompressed.Code).List();
                    var relations = CompressService.GetDocumentRelations(documentCompressed).ToList();
                    string message = "";
                    var fieldvalues = documentCompressed.DocumentFieldValuesCompressed;
                    var doc = DocumentService.ConvertToActiveCcompressDocument(documentCompressed, InactiveFileRootPath, AnnexesRootPath,
                                     ActvieFileRootPath, fieldvalues, anexxes, relations, this, ref message);
                    
                    if (!string.IsNullOrEmpty(message))
                    {
                        stringLogs.AddMessage(message);
                    }
                    
                    doc.DateCreated = documentCompressed.DateCreated;
                    doc.IsRemoved = false;
                    DocumentService.SetCaptureValues(doc, "MultipleReactivation", "MultipleReactivation");
                    DocumentService.SetRegistryCaptureValues(doc, "MultipleReactivation", doc.Code);
                    DocumentRepository.SaveOrUpdateContent(doc, false);
                    stringLogs.AddMessage("Documento creado en el activo...");

                    var documentInactiveList = CompressService.FindAllDocumentsCompressedQueryOver().Where(x => x.Code == documentCompressed.Code);

                    if (documentInactiveList != null && documentInactiveList.RowCount() > 1)
                    {
                        var session = new NHibernate.Burrow.BurrowFramework().GetSession(typeof(DocumentCompressed));
                        using (var trans = session.BeginTransaction())
                        {
                            var result = session.CreateSQLQuery($"UPDATE DocumentsCompressed SET isRemove = 1 WHERE Code = '{documentCompressed.Code}'").UniqueResult();
                            trans.Commit();
                        }
                    }

                    documentCompressed.IsRemove = true;
                    CompressService.SaveOrUpdateDocumentCompressed(documentCompressed);

                    if (!string.IsNullOrEmpty(documentCompressed.AnnexesFilePath))
                    {
                        stringLogs.Add("Agregando anexo secundario a el documento...");

                        var UNCcompressDataPath = ConfigurationManager.AppSettings["UNCcompressDataPath"];
                        if (!string.IsNullOrEmpty(UNCcompressDataPath))
                        {
                            string path = Path.Combine(UNCcompressDataPath, documentCompressed.AnnexesFilePath);
                            if (System.IO.File.Exists(path))
                            {
                                var activepath = DateTime.Now.Year + "\\" + DateTime.Now.Month + "\\" + DateTime.Now.Day;
                                var fileName = Path.GetFileName(path);
                                var FullActivePath = Path.Combine(ActvieFileRootPath, activepath);
                                var dir = FullActivePath;
                                if (!System.IO.Directory.Exists(dir))
                                {
                                    System.IO.Directory.CreateDirectory(dir);
                                }
                                activepath = activepath + "\\" + $"{doc.Code}_{fileName}";
                                FullActivePath = FullActivePath + "\\" + $"{doc.Code}_{fileName}";
                                System.IO.File.Copy(path, FullActivePath, true);
                                var info = new System.IO.FileInfo(FullActivePath);
                                var file = new Core.Contents.File
                                {
                                    MimeType = MimeHelper.MimeType(FullActivePath),
                                    Name = info.Name,
                                    Size = info.Length,
                                    Code = info.Name,
                                    RepositoryName = DocumentModule.DocumentRepository,
                                    AuthorName = documentCompressed.Author,
                                    Path = activepath,
                                    DateCreated = DateTime.Now,
                                    Parent = doc
                                };
                                file = ContentService.SaveFile(file);
                                doc.AddChildren(file);
                            }
                            else
                            {
                                _IsSuccessItem = false;
                                stringLogs.AddMessage($"No se encontró fichero con la ruta {documentCompressed.AnnexesFilePath}");
                            }
                        }
                        else
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"La llave de configuración UNCcompressDataPath no está configurada");
                        }
                    }

                    DocumentService.SaveDocument(doc, false);

                    string uri = $"{GetPath()}Document/Documents/show/{doc.Code}";
                    stringLogs.Add($"Documento reactivado con éxito <a target=\"_blank\" href=\"{uri}\">Ver documento</a>");

                }
                catch (Exception e)
                {
                    _IsSuccessItem = false;
                    stringLogs.Add($"Error reactivando el documento: {e.Message}");
                }

                SaltarValidacion:

                if (!_IsSuccessItem)
                {
                    _IsSuccess = false;
                }

                #region Respond to Customer
                currentItemNumberView++;
                if (currentItemNumber == batchSize)
                {
                    currentItemNumber = 0;
                    ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(_IsSuccess, string.Join("<br/>", stringLogs)));
                    stringLogs.Clear();
                    if (!ActiveClientReview(tokenClient))
                        return;
                }
                else
                {
                    currentItemNumber++;
                }
                #endregion

            }

            if (stringLogs.Any())
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(_IsSuccess, string.Join("<br/>", stringLogs)));
            }

            ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(_IsSuccess, true, "<br/> <br/> Fin de la reactivación.."));

            DbSession.CloseDbSession();
        }

        #endregion

        
        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        [IsVisible]
        public ActionResult ImportCompress(ImportCompressViewModel model, string entity)
        {
            model.Entities = LoadEntities(KnowTypes.ImportableTypes);

            if (!string.IsNullOrEmpty(entity))
            {
                try
                {
                    model.Entity = EntityRegistry.GetType(KnowTypes.ImportableTypes, entity);
                }
                catch (Exception e)
                {
                    TempData[MessageType.Error] = e.Message;
                    model.Entity = null;
                }
                
            }

            model.Token = $"compress-{Guid.NewGuid()}";

            return View("Import", model);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        public JsonResult ValidateImport(ImportCompressViewModel model)
        {
            if (model.Entity == null)
            {
                return Json(new GenericRequestResponse(false, "Entidad seleccionada no encontrada"), JsonRequestBehavior.AllowGet);
            }
            string selectedEntity = model.Entity.Name.ToLower();

            if (model.Xml == null)
            {
                return Json(new GenericRequestResponse(false, "XML de importacion no encontrado"), JsonRequestBehavior.AllowGet);
            }

            if (string.IsNullOrEmpty(model.Token))
            {
                return Json(new GenericRequestResponse(false, "TokenCliente no encontrado"), JsonRequestBehavior.AllowGet);
            }

            if (selectedEntity == "documentcompressed")
            {
                Task.Factory.StartNew(() =>
                {
                    ValidateImportForDocumentCompressed(model.Token, model.Xml, model.overwrite, model.initImport, model.batchSizeImport);
                });
                
            }
            else if(selectedEntity == "foldercompressed")
            {
                Task.Factory.StartNew(() =>
                {
                    ValidateImportForFolderCompressed(model.Token, model.Xml, model.overwrite, model.initImport, model.batchSizeImport);
                });
            }
            else
            {
                return Json(new GenericRequestResponse(false, $"Entidad {selectedEntity} no soportada"), JsonRequestBehavior.AllowGet);
            }

            return Json(new GenericRequestResponse(true), JsonRequestBehavior.AllowGet);
        }

        #region ValidateImportForDocumentCompressed
        private void ValidateImportForDocumentCompressed(string tokenClient, Stream xml, bool isOverWrite, int startItem, int batchSize)
        {
            #region Validacion XML
            var serializer = new XmlSerializer(typeof(XmlDocumentsCompressSerializer));

            var reader = XmlReader.Create(xml);

            XmlDocumentsCompressSerializer documentsSerialized = null;
            try
            {
                documentsSerialized = serializer.Deserialize(reader) as XmlDocumentsCompressSerializer;
            }
            catch (FormatException ex)
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, $"Error en el formato de los datos: {ex.Message}"));
                return;
            }
            catch (XmlException ex)
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message)));
                return;
            }
            catch (InvalidOperationException ex)
            {
                var innerExceptionMessage = ex.InnerException.Message;

                if (innerExceptionMessage.StartsWith("Carácter no válido"))
                {
                    innerExceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                }

                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, innerExceptionMessage)));
                return;
            }
            finally
            {
                reader.Close();
            }
            if (documentsSerialized == null || documentsSerialized.Documents == null || !documentsSerialized.Documents.Any())
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, "No se encontró Elementos validos en el XML"));
                return;
            }
            #endregion

            DbSession.OpenDbSession();
            RegisteredClient(tokenClient);
            
            var totalElements = documentsSerialized.Documents.Count;
            if (int.TryParse(ConfigurationManager.AppSettings["MaximumNumberOfItemsForImportCompressed"], out int maximumNumber) &&
                (maximumNumber < totalElements)
                )
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, $"El número de elementos a superado lo permitido ({maximumNumber})"));
                return;
            }
            
            if(batchSize > totalElements)
                batchSize = totalElements;
            var currentItemNumber = 1;
            var currentItemNumberView = 1;
            var stringLogs = new List<string>();
            bool _IsSuccess = true;
            foreach (var item in documentsSerialized.Documents)
            {
                bool _IsSuccessItem = true;
                try
                {
                    if (string.IsNullOrEmpty(item.Code))
                    {
                        _IsSuccessItem = false;
                        stringLogs.Add($"{currentItemNumberView}/{totalElements}) Documento inactivo sin código");
                        goto SaltarValidacion;
                    }

                    stringLogs.Add($"<br/>{currentItemNumberView}/{totalElements}) Validando documento inactivo <b>{item.Code}</b>:");

                    stringLogs.AddPropertyValidationLog("Code");
                    var doc = CompressService.GetDocumentCompressed(item.Code);
                    if(doc != null && doc.IsRemove == false && isOverWrite == false)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"Ya existe documento inactivo con el código {item.Code}");
                    }

                    bool isNew = ((doc == null) || (doc != null && doc.IsRemove));

                    var document = DocumentService.GetDocument(item.Code);
                    if (document != null && document.IsRemoved == false)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"Ya existe documento activo con el código {item.Code}");
                    }

                    const int maximumNumberCode = 50;
                    if (item.Code.Length > maximumNumberCode && isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"Superó el número máximo ({maximumNumberCode}) de caracteres en el código {item.Code}");
                    }

                    stringLogs.AddPropertyValidationLog("Author");
                    if (string.IsNullOrEmpty(item.Author) && isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage("El parametro autor no puede estar vacío");
                    }
                    else
                    {
                        var user = UserService.GetUser(item.Author);
                        if (user == null)
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"No existe usuario con {item.Author}");
                        }
                    }

                    stringLogs.AddPropertyValidationLog("DateCreated");
                    if (DateTime.TryParseExact(item.DateCreated, "dd/MM/yyyy HH:mm", null, DateTimeStyles.None, out var fecha) && isNew)
                    {
                        if(fecha > DateTime.Now)
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"La fecha {item.DateCreated} no puede ser mayor a la fecha actual");
                        }
                    }
                    else if(isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"Formato de la fecha {item.DateCreated} incorrecta, se espera el formato dd/MM/yyyy HH:mm");
                    }

                    stringLogs.AddPropertyValidationLog("Title");
                    if (!string.IsNullOrEmpty(item.Title))
                    {
                        foreach (char caracter in Path.GetInvalidFileNameChars())
                        {
                            if (item.Title.Contains(caracter))
                            {
                                _IsSuccessItem = false;
                                stringLogs.AddMessage($"El título no puede contener caracteres especiales, como {caracter}");
                            }
                        }
                    }
                    else if (isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"El título no puede ser vacio");
                    }

                    stringLogs.AddPropertyValidationLog("DocumentType");
                    DocumentType dt = null;
                    if (!string.IsNullOrEmpty(item.DocumentType))
                    {
                        dt = DocumentService.GetDocumentType(item.DocumentType);
                        if (dt == null)
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"No se encontró tipo documental con {item.DocumentType}");
                        }
                        else
                        {
                            if (dt.IsLocked)
                            {
                                _IsSuccessItem = false;
                                stringLogs.AddMessage($"El tipo documental {item.DocumentType} no está habilitado");
                            }
                            var dtCompress = CompressService.GetOrCompressDocumentType(dt);
                            if (dtCompress == null)
                            {
                                _IsSuccessItem = false;
                                stringLogs.AddMessage($"No se encontró tipo documental inactivo con {item.DocumentType}");
                            }
                        }
                    }
                    else if (isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"El tipo documental no puede ser vacío");
                    }

                    stringLogs.AddPropertyValidationLog("WorkflowState");
                    if (!string.IsNullOrEmpty(item.WorkflowState) && dt != null)
                    {
                        var ListStateInfo = WorkflowService.GetAllStates(dt.Workflow);
                        if(ListStateInfo == null || !ListStateInfo.Any())
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"Estado {item.WorkflowState} no encontrado");
                        }
                        else if(!ListStateInfo.Any(x => x.StateName == item.WorkflowState))
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"Estado {item.WorkflowState} no encontrado");
                        }
                    }
                    else if (isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"No se puede validar el estado para el documento, revise sí está enviando valor");
                    }

                    stringLogs.AddPropertyValidationLog("Mode");
                    if (!string.IsNullOrEmpty(item.Mode))
                    {
                        string modo = item.Mode.ToLower();
                        if (modo != "in" && modo != "out" && modo != "normal")
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"El modo {item.Mode} no existe en abox");
                        }
                    }

                    stringLogs.AddPropertyValidationLog("MainFile");
                    if (!string.IsNullOrEmpty(item.MainFile))
                    {
                        var UNCcompressDataPath = ConfigurationManager.AppSettings["UNCcompressDataPath"];
                        if (!string.IsNullOrEmpty(UNCcompressDataPath))
                        {
                            string path = Path.Combine(UNCcompressDataPath, item.MainFile);
                            if (!System.IO.File.Exists(path))
                            {
                                _IsSuccessItem = false;
                                stringLogs.AddMessage($"No se encontró fichero con la ruta {item.MainFile}");
                            }
                        }
                        else
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"La llave de configuración UNCcompressDataPath no está configurada");
                        }

                    }
                    else if (isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"Este parámetro no puede estar vacío");
                    }

                    stringLogs.AddPropertyValidationLog("AnnexFile");
                    if (!string.IsNullOrEmpty(item.AnnexFile))
                    {
                        var UNCcompressDataPath = ConfigurationManager.AppSettings["UNCcompressAnnexesPath"];
                        if (!string.IsNullOrEmpty(UNCcompressDataPath))
                        {
                            string path = Path.Combine(UNCcompressDataPath, item.MainFile);
                            if (!System.IO.File.Exists(path))
                            {
                                _IsSuccessItem = false;
                                stringLogs.AddMessage($"No se encontró fichero con la ruta {item.MainFile}");
                            }
                        }
                        else
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"La llave de configuración UNCcompressAnnexesPath no está configurada");
                        }

                    }

                    stringLogs.AddPropertyValidationLog("Description");
                    if (!string.IsNullOrEmpty(item.Description) && item.Description.Length > 255)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"El valor debe ser máximo 255 caracteres");
                    }

                    stringLogs.AddPropertyValidationLog("Folder");
                    if (!string.IsNullOrEmpty(item.Folder))
                    {
                        var folderCompressed = CompressService.GetFolderCompressed(item.Folder);
                        if (folderCompressed == null)
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"No existe elemento inactivo con el código {item.Folder}");
                        }
                        else
                        {
                            var parent = ContentService.GetContentByCode(item.Folder);
                            if (parent == null)
                            {
                                _IsSuccessItem = false;
                                stringLogs.AddMessage($"No existe elemento en el activo con el código {item.Folder}");
                            }
                            else if ( !(parent is CaseFolder) && !(parent is Folder))
                            {
                                _IsSuccessItem = false;
                                stringLogs.AddMessage($"El elemento {item.Folder} encontrado en el activo, no es expediente y tampoco no es carpeta");
                            }
                        }

                    }
                    else if (isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"No puede estar vacía esta propiedad");
                    }

                }
                catch (Exception e)
                {
                    _IsSuccessItem = false;
                    stringLogs.Add($"Error validando el documento: {e.Message}");
                }

                SaltarValidacion:

                if (!_IsSuccessItem)
                {
                    _IsSuccess = false;
                }

                #region Respond to Customer
                currentItemNumberView++;
                if (currentItemNumber == batchSize)
                {
                    currentItemNumber = 0;
                    ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(_IsSuccess, string.Join("<br/>", stringLogs)));
                    stringLogs.Clear();
                    if (!ActiveClientReview(tokenClient))
                        return;
                }
                else
                {
                    currentItemNumber++;
                }
                #endregion

            }

            if (stringLogs.Any())
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(_IsSuccess, string.Join("<br/>", stringLogs)));
            }

            ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(_IsSuccess, true, "<br/> <br/> Fin de la validacion.."));

            DbSession.CloseDbSession();
        }

        #endregion

        #region ValidateImportForFolderCompressed
        private void ValidateImportForFolderCompressed(string tokenClient, Stream xml, bool isOverWrite, int startItem, int batchSize)
        {
            #region Validacion XML
            var serializer = new XmlSerializer(typeof(XmlFoldersCompressedSerializer));

            var reader = XmlReader.Create(xml);

            XmlFoldersCompressedSerializer folderSerialized = null;
            try
            {
                folderSerialized = serializer.Deserialize(reader) as XmlFoldersCompressedSerializer;
            }
            catch (FormatException ex)
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, $"Error en el formato de los datos: {ex.Message}"));
                return;
            }
            catch (XmlException ex)
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message)));
                return;
            }
            catch (InvalidOperationException ex)
            {
                var innerExceptionMessage = ex.InnerException.Message;

                if (innerExceptionMessage.StartsWith("Carácter no válido"))
                {
                    innerExceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                }

                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, innerExceptionMessage)));
                return;
            }
            finally
            {
                reader.Close();
            }
            if (folderSerialized == null || folderSerialized.Folders == null || !folderSerialized.Folders.Any())
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, "No se encontró Elementos validos en el XML"));
                return;
            }
            #endregion

            DbSession.OpenDbSession();
            RegisteredClient(tokenClient);

            var totalElements = folderSerialized.Folders.Count;
            if (int.TryParse(ConfigurationManager.AppSettings["MaximumNumberOfItemsForImportCompressed"], out int maximumNumber) &&
                (maximumNumber < totalElements)
                )
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(false, true, $"El número de elementos a superado lo permitido ({maximumNumber})"));
                return;
            }

            if (batchSize > totalElements)
                batchSize = totalElements;
            var currentItemNumber = 1;
            var currentItemNumberView = 1;
            var stringLogs = new List<string>();
            bool _IsSuccess = true;

            foreach (var item in folderSerialized.Folders)
            {
                bool _IsSuccessItem = true;
                try
                {
                    if (string.IsNullOrEmpty(item.Code))
                    {
                        _IsSuccessItem = false;
                        stringLogs.Add($"{currentItemNumberView}/{totalElements}) Expediente inactivo sin código");
                        goto SaltarValidacion;
                    }

                    stringLogs.Add($"<br/>{currentItemNumberView}/{totalElements}) Validando Expediente inactivo <b>{item.Code}</b>:");

                    stringLogs.AddPropertyValidationLog("Code");
                    var folderCompress = CompressService.GetFolderCompressed(item.Code);
                    if (folderCompress != null && isOverWrite == false)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"Ya existe Expediente inactivo con el código {item.Code}");
                    }

                    bool isNew = (folderCompress == null);

                    const int maximumNumberCode = 50;
                    if (item.Code.Length > maximumNumberCode && isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"Superó el número máximo ({maximumNumberCode}) de caracteres en el código {item.Code}");
                    }

                    /*var CaseFolder = DocumentService.GetCaseFolder(item.Code);
                    if (CaseFolder != null && CaseFolder.IsRemoved == false)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"Ya existe Expediente con el código {item.Code}");
                    }*/

                    stringLogs.AddPropertyValidationLog("AboxId");
                    if (!string.IsNullOrEmpty(item.AboxId))
                    {
                        CaseFolder caseFolder = null;
                        if (Guid.TryParse(item.AboxId, out Guid _aboxId))
                            caseFolder = DocumentService.GetCaseFolder(_aboxId);
                        else
                            caseFolder = DocumentService.GetCaseFolder(item.AboxId);

                        if (caseFolder == null)
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"El AboxId: {item.AboxId} no corresponde a un expediente.");
                        }
                    }
                    else if(isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"El AboxId no puede estar vacío");
                    }

                    stringLogs.AddPropertyValidationLog("Author");
                    if (string.IsNullOrEmpty(item.Author) && isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage("El parametro autor no puede estar vacío");
                    }
                    else
                    {
                        var user = UserService.GetUser(item.Author);
                        if (user == null)
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"No existe usuario con {item.Author}");
                        }
                    }

                    stringLogs.AddPropertyValidationLog("Title");
                    if (!string.IsNullOrEmpty(item.Name))
                    {
                        foreach (char caracter in Path.GetInvalidFileNameChars())
                        {
                            if (item.Name.Contains(caracter))
                            {
                                _IsSuccessItem = false;
                                stringLogs.AddMessage($"El título no puede contener caracteres especiales, como {caracter}");
                            }
                        }
                    }
                    else if (isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"El título no puede ser vacio");
                    }

                    stringLogs.AddPropertyValidationLog("Description");
                    if (!string.IsNullOrEmpty(item.Description) && item.Description.Length > 255)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"El valor debe ser máximo 255 caracteres");
                    }


                    stringLogs.AddPropertyValidationLog("DateCreated");
                    if (DateTime.TryParseExact(item.DateCreated, "dd/MM/yyyy HH:mm", null, DateTimeStyles.None, out var fecha) && isNew)
                    {
                        if (fecha > DateTime.Now)
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"La fecha {item.DateCreated} no puede ser mayor a la fecha actual");
                        }
                    }
                    else if (isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"Formato de la fecha {item.DateCreated} incorrecta, se espera el formato dd/MM/yyyy HH:mm");
                    }

                    stringLogs.AddPropertyValidationLog("FolderTypeCompressed");
                    if (!string.IsNullOrEmpty(item.FolderTypeCompressed))
                    {
                        if (DocumentService.GetCaseFolderType(item.FolderTypeCompressed) == null)
                        {
                            if (CompressService.GetFolderTypeCompressed(item.FolderTypeCompressed) == null)
                            {
                                _IsSuccessItem = false;
                                stringLogs.AddMessage($"No existe serie documental con el código {item.FolderTypeCompressed}");
                            }
                        }
                    }
                    else if (isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"La serie documental no puede ser vacío");
                    }

                    stringLogs.AddPropertyValidationLog("VersionCode");
                    if (!string.IsNullOrEmpty(item.VersionCode))
                    {
                        if (TrdVersionService.GetTrdVersion(item.VersionCode) == null)
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"No existe la version {item.VersionCode}");
                        }
                    }

                    stringLogs.AddPropertyValidationLog("ParentFolder");
                    if (!string.IsNullOrEmpty(item.ParentFolder))
                    {
                        if (CompressService.GetFolderCompressed(item.ParentFolder) == null)
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"No existe carpeta con el código {item.ParentFolder}");
                        }
                        else if(item.ParentFolder.ToLower() == item.Code.ToLower())
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"La carpeta padre no puede ser el mismo elemento");
                        }
                        
                    }
                    else if (isNew)
                    {
                        _IsSuccessItem = false;
                        stringLogs.AddMessage($"La carpeta padre no puede ser vacío");
                    }

                    stringLogs.AddPropertyValidationLog("AC");
                    if (!string.IsNullOrEmpty(item.AC))
                    {
                        if (!int.TryParse(item.AC, out int _ac))
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"El campo AC debe ser un numero");
                        }
                    }

                    stringLogs.AddPropertyValidationLog("AG");
                    if (!string.IsNullOrEmpty(item.AG))
                    {
                        if (!int.TryParse(item.AG, out int _ag))
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"El campo AG debe ser un numero");
                        }
                    }

                    stringLogs.AddPropertyValidationLog("CT");
                    if (!string.IsNullOrEmpty(item.CT))
                    {
                        if (!IsBoolean(item.CT, out bool? val))
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"El campo CT debe ser booleano");
                        }
                    }

                    stringLogs.AddPropertyValidationLog("E");
                    if (!string.IsNullOrEmpty(item.E))
                    {
                        if (!IsBoolean(item.E, out bool? val))
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"El campo E debe ser booleano");
                        }
                    }

                    stringLogs.AddPropertyValidationLog("S");
                    if (!string.IsNullOrEmpty(item.S))
                    {
                        if (!IsBoolean(item.S, out bool? val))
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"El campo S debe ser booleano");
                        }
                    }

                    stringLogs.AddPropertyValidationLog("MD");
                    if (!string.IsNullOrEmpty(item.MD))
                    {
                        if(!IsBoolean(item.MD, out bool? val))
                        {
                            _IsSuccessItem = false;
                            stringLogs.AddMessage($"El campo MD debe ser booleano");
                        }
                    }


                }
                catch (Exception e)
                {
                    _IsSuccessItem = false;
                    stringLogs.Add($"Error validando el folder: {e.Message}");
                }

                SaltarValidacion:

                if (!_IsSuccessItem)
                {
                    _IsSuccess = false;
                }

                #region Respond to Customer
                currentItemNumberView++;
                if (currentItemNumber == batchSize)
                {
                    currentItemNumber = 0;
                    ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(_IsSuccess, string.Join("<br/>", stringLogs)));
                    stringLogs.Clear();
                    if (!ActiveClientReview(tokenClient))
                        return;
                }
                else
                {
                    currentItemNumber++;
                }
                #endregion
            }

            if (stringLogs.Any())
            {
                ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(_IsSuccess, string.Join("<br/>", stringLogs)));
            }

            ClientResponse(tokenClient, VALIDATING, new GenericRequestResponse(_IsSuccess, true, "<br/> <br/> Fin de la validacion.."));

            DbSession.CloseDbSession();

        }

        #endregion

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        public JsonResult ExecuteImport(ImportCompressViewModel model)
        {
            if (model.Entity == null)
            {
                return Json(new GenericRequestResponse(false, "Entidad seleccionada no encontrada"), JsonRequestBehavior.AllowGet);
            }
            string selectedEntity = model.Entity.Name.ToLower();

            if (model.Xml == null)
            {
                return Json(new GenericRequestResponse(false, "XML de importacion no encontrado"), JsonRequestBehavior.AllowGet);
            }

            if (string.IsNullOrEmpty(model.Token))
            {
                return Json(new GenericRequestResponse(false, "TokenCliente no encontrado"), JsonRequestBehavior.AllowGet);
            }

            if (selectedEntity == "documentcompressed")
            {
                Task.Factory.StartNew(() =>
                {
                    ImportForDocumentCompressed(model.Token, model.Xml, model.overwrite, model.initImport, model.batchSizeImport);
                });
            }
            else if (selectedEntity == "foldercompressed")
            {
                Task.Factory.StartNew(() =>
                {
                    ImportForFolderCompressed(model.Token, model.Xml, model.overwrite, model.initImport, model.batchSizeImport);
                });
            }
            else
            {
                return Json(new GenericRequestResponse(false, $"Entidad {selectedEntity} no soportada"), JsonRequestBehavior.AllowGet);
            }

            return Json(new GenericRequestResponse(true), JsonRequestBehavior.AllowGet);

        }

        #region ImportForDocumentCompressed
        public void ImportForDocumentCompressed(string tokenClient, Stream xml, bool isOverWrite, int startItem, int batchSize)
        {
            #region Validacion XML
            var serializer = new XmlSerializer(typeof(XmlDocumentsCompressSerializer));

            var reader = XmlReader.Create(xml);

            XmlDocumentsCompressSerializer documentsSerialized = null;
            try
            {
                documentsSerialized = serializer.Deserialize(reader) as XmlDocumentsCompressSerializer;
            }
            catch (FormatException ex)
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, $"Error en el formato de los datos: {ex.Message}"));
                return;
            }
            catch (XmlException ex)
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message)));
                return;
            }
            catch (InvalidOperationException ex)
            {
                var innerExceptionMessage = ex.InnerException.Message;

                if (innerExceptionMessage.StartsWith("Carácter no válido"))
                {
                    innerExceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                }

                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, innerExceptionMessage)));
                return;
            }
            finally
            {
                reader.Close();
            }
            if (documentsSerialized == null || documentsSerialized.Documents == null)
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, "XML de importación no se pudo analizar"));
                return;
            }
            #endregion

            DbSession.OpenDbSession();
            RegisteredClient(tokenClient);

            var totalElements = documentsSerialized.Documents.Count;
            if (int.TryParse(ConfigurationManager.AppSettings["MaximumNumberOfItemsForImportCompressed"], out int maximumNumber) &&
                (maximumNumber < totalElements)
                )
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, $"El número de elementos a superado lo permitido ({maximumNumber})"));
                return;
            }

            if (batchSize > totalElements)
                batchSize = totalElements;
            var currentItemNumber = 1;
            var currentItemNumberView = 1;
            var stringLogs = new List<string>();
            bool _IsSuccess = true;
            foreach (var item in documentsSerialized.Documents)
            {
                // NO SE HACEN MUCHAS VALIDACIONES PORQUE SE CREE QUE LOS DATOS YA FUERON VALIDADOS
                try
                {
                    stringLogs.Add($"<br/>{currentItemNumberView}/{totalElements}) Creando documento inactivo <b>{item.Code}</b>...");

                    var documentCompressed = CompressService.GetDocumentCompressed(item.Code);
                    if (documentCompressed != null && documentCompressed.IsRemove == false && isOverWrite == false)
                    {
                        stringLogs.AddMessage($"Ya existe documento inactivo con el código {item.Code}");
                        goto SaltarDocumento;
                    }

                    var document = DocumentService.GetDocument(item.Code);
                    if (document != null && document.IsRemoved == false)
                    {
                        stringLogs.AddMessage($"Ya existe documento con el código {item.Code}");
                        goto SaltarDocumento;
                    }

                    bool isNew = ((documentCompressed == null) || (documentCompressed != null && documentCompressed.IsRemove));

                    documentCompressed = isNew ? new DocumentCompressed() : documentCompressed;

                    documentCompressed.Code = item.Code;

                    if (!string.IsNullOrEmpty(item.Title))
                        documentCompressed.Name = item.Title;

                    if (!string.IsNullOrEmpty(item.DocumentType))
                    {
                        documentCompressed.DocumentTypeCompressed = CompressService.GetDocumentTypeCompressed(item.DocumentType);
                        documentCompressed.DocumentTypeCompressedId = documentCompressed.DocumentTypeCompressed.Id;
                    }
                    
                    if (!string.IsNullOrEmpty(item.Author))
                        documentCompressed.Author = item.Author;

                    if (!string.IsNullOrEmpty(item.Mode))
                    {
                        documentCompressed.Mode = item.Mode;
                    }
                    else if(string.IsNullOrEmpty(documentCompressed.Mode))
                    {
                        documentCompressed.Mode = "normal";
                    }

                    if (!string.IsNullOrEmpty(item.Class))
                    {
                        documentCompressed.ModeClass = item.Class;
                    }

                    if (!string.IsNullOrEmpty(item.LevelRisk))
                    {
                        documentCompressed.LevelRisk = item.LevelRisk;
                    }

                    if (DateTime.TryParseExact(item.DateCreated, "dd/MM/yyyy HH:mm", null, DateTimeStyles.None, out var dateCreated))
                    {
                        documentCompressed.DateCreated = dateCreated.ToUniversalTime();
                    }
                    else if(isNew)
                    {
                        documentCompressed.DateCreated = DateTime.Now.ToUniversalTime();
                    }
                    

                    documentCompressed.DateModified = DateTime.Now.ToUniversalTime();

                    if (isNew)
                    {
                        documentCompressed.OfficialDate = DateTime.Now.ToUniversalTime();
                        documentCompressed.DateCompressed = DateTime.Now.ToUniversalTime();
                    }

                    if (!string.IsNullOrEmpty(item.Folder))
                        documentCompressed.FolderCompressed = CompressService.GetFolderCompressed(item.Folder);

                    if (!string.IsNullOrEmpty(item.Description))
                        documentCompressed.Description = item.Description;

                    if (!string.IsNullOrEmpty(item.VersionLabel))
                        documentCompressed.VersionLabel = item.VersionLabel;

                    if (!string.IsNullOrEmpty(item.WorkflowState))
                        documentCompressed.WorkflowState = item.WorkflowState;

                    if(DateTime.TryParseExact(item.WorkflowStateDate, "dd/MM/yyyy HH:mm", null, DateTimeStyles.None, out var workflowStateDate))
                        documentCompressed.WorkflowStateDate = workflowStateDate;

                    if (DateTime.TryParseExact(item.RecordDateCreated, "dd/MM/yyyy HH:mm", null, DateTimeStyles.None, out var recordDateCreated))
                        documentCompressed.RecordDateCreated = recordDateCreated;

                    if (DateTime.TryParseExact(item.RecordLastDateVerified, "dd/MM/yyyy HH:mm", null, DateTimeStyles.None, out var recordLastDateVerified))
                        documentCompressed.RecordLastDateVerified = recordLastDateVerified;

                    if (!string.IsNullOrEmpty(item.CaseFolderElementCode))
                    {
                        var folder = DocumentService.GetFolder(item.Folder);
                        if (folder != null && folder is CaseFolder)
                        {
                            var cfe = DocumentService.GetCaseFolderElement(item.CaseFolderElementCode);
                            if (cfe != null)
                            {
                                documentCompressed.HolderName = cfe.Name;
                                documentCompressed.HolderCode = cfe.Code;
                            }
                        }
                    }
                    

                    documentCompressed.DataSourceCompress = CompressService.GetDataSourceCompress();

                    var entityTypeRefService = ServiceLocator.Current.GetInstance<IEntityTypeRefService>();
                    var entityTypeRef = entityTypeRefService.GetEntityTypeRef("documenttype");
                    if (entityTypeRef != null)
                    {
                        Guid idEntityTypeRef = entityTypeRef.Id;
                        Trd trd = ServiceLocator.Current.GetInstance<IRepository<Trd>>().FindAll().Where(x => x.EntityTypeRefId == idEntityTypeRef).FirstOrDefault();
                        if (trd != null)
                        {
                            documentCompressed.Trd = trd;
                            documentCompressed.TrdId = trd.Id;
                            documentCompressed.TrdVersionId = trd.TrdVersionId;
                        }
                    }

                    CompressService.SaveOrUpdateDocumentCompressed(documentCompressed);
                    stringLogs.AddMessage($"Documento inactivo guardado");

                    #region Metadato

                    stringLogs.AddMessage($"Añadiendo metadato");
                    if (item.Metadata != null && item.Metadata.Any())
                    {
                        documentCompressed.DocumentFieldValuesCompressed = documentCompressed.DocumentFieldValuesCompressed ?? new List<DocumentFieldValueCompressed>();
                        foreach (var metadata in item.Metadata)
                        {
                            try
                            {
                                var fieldValueCompressed = CompressService.GetDocumentFieldValueCompressed(metadata.Key, documentCompressed.Code);
                                var currentMetadata = metadata;

                                var field = CustomFieldService.GetField(currentMetadata.Key);
                                if (field == null)
                                {
                                    continue;
                                }
                                var fieldCompressed = CompressService.GetOrCompressField(field);

                                if (fieldCompressed != null)
                                {
                                    fieldCompressed = fieldValueCompressed == null ? fieldCompressed : fieldValueCompressed.FieldCompressed;

                                    if (fieldCompressed != null)
                                    {
                                        var metadataValue = metadata.Value;

                                        if (field.Type.Equals("Folder") || field.Type.Equals("Organization"))
                                        {
                                            metadataValue = field.FormatValue(null, metadata.Value);
                                        }

                                        var fieldValue = new FieldValue();
                                        fieldValue.Field = field;
                                        fieldValue.Value = metadataValue;
                                        fieldValue.RawValue = metadataValue;

                                        CompressService.CompressAndAddFieldValue(fieldValue, documentCompressed);
                                    }
                                }
                            }
                            catch (Exception e)
                            {
                                stringLogs.AddMessage($"Error al añadir el metadato {metadata.Key} al documento. {e.Message}");
                            }
                            
                        }
                    }

                    #endregion

                    #region AddFiles

                    AddFilesToDocument(item, documentCompressed, stringLogs);

                    #endregion

                    CompressService.SaveOrUpdateDocumentCompressed(documentCompressed);
                    stringLogs.AddMessage($"Documento inactivo {documentCompressed.Code} creado");
                }
                catch (Exception e)
                {
                    stringLogs.AddMessage($"Error creando el documento: {e.Message}");
                }

                SaltarDocumento:

                #region Respond to Customer
                currentItemNumberView++;
                if (currentItemNumber == batchSize)
                {
                    currentItemNumber = 0;
                    ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(string.Join("<br/>", stringLogs)));
                    stringLogs.Clear();
                    if (!ActiveClientReview(tokenClient))
                        return;
                }
                else
                {
                    currentItemNumber++;
                }
                #endregion

            }

            if (stringLogs.Any())
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(_IsSuccess, string.Join("<br/>", stringLogs)));
            }

            ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(_IsSuccess, true, "<br/> <br/> Fin de la importación..."));

            DbSession.CloseDbSession();
        }

        #endregion


        #region ImportForFolderCompressed
        public void ImportForFolderCompressed(string tokenClient, Stream xml, bool isOverWrite, int startItem, int batchSize)
        {
            #region Validacion XML
            var serializer = new XmlSerializer(typeof(XmlFoldersCompressedSerializer));

            var reader = XmlReader.Create(xml);

            XmlFoldersCompressedSerializer folderSerialized = null;
            try
            {
                folderSerialized = serializer.Deserialize(reader) as XmlFoldersCompressedSerializer;
            }
            catch (FormatException ex)
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, $"Error en el formato de los datos: {ex.Message}"));
                return;
            }
            catch (XmlException ex)
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, ex.InnerException.Message)));
                return;
            }
            catch (InvalidOperationException ex)
            {
                var innerExceptionMessage = ex.InnerException.Message;

                if (innerExceptionMessage.StartsWith("Carácter no válido"))
                {
                    innerExceptionMessage += " Asegúrese que el xml está codificado como UTF-8 y no ANSI.";
                }

                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, string.Format("Error procesando el fichero xml: {0} {1}", ex.Message, innerExceptionMessage)));
                return;
            }
            finally
            {
                reader.Close();
            }
            if (folderSerialized == null || folderSerialized.Folders == null)
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, "XML de importación no se pudo analizar"));
                return;
            }
            #endregion

            DbSession.OpenDbSession();
            RegisteredClient(tokenClient);

            var totalElements = folderSerialized.Folders.Count;
            if (int.TryParse(ConfigurationManager.AppSettings["MaximumNumberOfItemsForImportCompressed"], out int maximumNumber) &&
                (maximumNumber < totalElements)
                )
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(false, true, $"El número de elementos a superado lo permitido ({maximumNumber})"));
                return;
            }

            if (batchSize > totalElements)
                batchSize = totalElements;
            var currentItemNumber = 1;
            var currentItemNumberView = 1;
            var stringLogs = new List<string>();
            bool _IsSuccess = true;

            foreach (var item in folderSerialized.Folders)
            {
                // NO SE HACEN MUCHAS VALIDACIONES PORQUE SE CREE QUE LOS DATOS YA FUERON VALIDADOS
                try
                {
                    stringLogs.Add($"<br/>{currentItemNumberView}/{totalElements}) Creando expediente inactivo <b>{item.Code}</b>...");

                    var folderCompressed = CompressService.GetFolderCompressed(item.Code);
                    if (folderCompressed != null && isOverWrite == false)
                    {
                        stringLogs.AddMessage($"Ya existe expediente inactivo con el código {item.Code}");
                        goto SaltarElemento;
                    }

                    bool isNew = (folderCompressed == null);

                    folderCompressed = isNew ? new FolderCompressed() : folderCompressed;

                    if (isNew)
                        folderCompressed.Code = item.Code;

                    if (!string.IsNullOrEmpty(item.Name))
                        folderCompressed.Name = item.Name;

                    if (!string.IsNullOrEmpty(item.Author))
                        folderCompressed.Author = item.Author;

                    if (DateTime.TryParseExact(item.DateCreated, "dd/MM/yyyy HH:mm", null, DateTimeStyles.None, out var dateCreated))
                    {
                        folderCompressed.DateCreated = dateCreated;
                    }
                    else if (isNew)
                    {
                        folderCompressed.DateCreated = DateTime.Now;
                    }

                    folderCompressed.DateModified = DateTime.Now;

                    if (isNew)
                    {
                        folderCompressed.OfficialDate = DateTime.Now;
                        folderCompressed.DateCompressed = DateTime.Now;
                    }

                    folderCompressed.DataSourceCompress = CompressService.GetDataSourceCompress();

                    if (!string.IsNullOrEmpty(item.ParentFolder))
                    {
                        folderCompressed.ParentCompressed = CompressService.GetFolderCompressed(item.ParentFolder);
                    }
                    else if(isNew)
                    {
                        folderCompressed.ParentCompressed = CompressService.GetFolderCompressed("rootDefault");
                    }

                    folderCompressed.TrdId = Guid.Empty;

                    if (!string.IsNullOrEmpty(item.FolderTypeCompressed))
                    {
                        var typeActive = DocumentService.GetCaseFolderType(item.FolderTypeCompressed);
                        if (typeActive != null)
                        {
                            var currentTypeInactive = CompressService.GetOrCompressFolderType(typeActive);
                            folderCompressed.FolderTypeCompressed = currentTypeInactive;
                            folderCompressed.FolderTypeCompressedId = currentTypeInactive.Id;
                            folderCompressed.TrdId = Guid.Empty;
                        }
                        else
                        {
                            var typeInactive = CompressService.GetFolderTypeCompressed(item.FolderTypeCompressed);
                            if(typeInactive != null)
                            {
                                folderCompressed.FolderTypeCompressed = typeInactive;
                                folderCompressed.FolderTypeCompressedId = typeInactive.Id;
                            }
                            else
                            {
                                folderCompressed.FolderTypeCompressed = folderCompressed.ParentCompressed.FolderTypeCompressed;
                                folderCompressed.FolderTypeCompressedId = folderCompressed.FolderTypeCompressed.Id;
                            }
                        }
                    }
                    else if(isNew)
                    {
                        folderCompressed.FolderTypeCompressed = folderCompressed.ParentCompressed.FolderTypeCompressed;
                        folderCompressed.FolderTypeCompressedId = folderCompressed.FolderTypeCompressed.Id;
                    }

                    if (!string.IsNullOrEmpty(item.Description))
                        folderCompressed.Description = item.Description;

                    folderCompressed.DocumentsCompressed = folderCompressed.DocumentsCompressed ?? new List<DocumentCompressed>();

                    #region TRD

                    var entityTypeRefService = ServiceLocator.Current.GetInstance<IEntityTypeRefService>();
                    var entityTypeRef = entityTypeRefService.GetEntityTypeRef("serie");
                    if (entityTypeRef != null)
                    {
                        Guid idEntityTypeRef = entityTypeRef.Id;
                        Trd trd = ServiceLocator.Current.GetInstance<IRepository<Trd>>().FindAll().Where(x => x.EntityTypeRefId == idEntityTypeRef).FirstOrDefault();
                        if (trd != null)
                        {
                            folderCompressed.Trd = trd;
                            folderCompressed.TrdId = trd.Id;
                            folderCompressed.TrdVersionId = trd.TrdVersionId;
                        }
                    }

                    #endregion

                    #region Registro

                    if (int.TryParse(item.AC, out int _ac))
                        folderCompressed.AC = _ac;

                    if (int.TryParse(item.AG, out int _ag))
                        folderCompressed.AG = _ag;

                    if (IsBoolean(item.CT, out bool? _CT))
                        folderCompressed.CT = _CT;

                    if (IsBoolean(item.E, out bool? _E))
                        folderCompressed.E = _E;

                    if (IsBoolean(item.S, out bool? _S))
                        folderCompressed.S = _S;

                    if (IsBoolean(item.MD, out bool? _MD))
                        folderCompressed.MD = _MD;

                    #endregion

                    CompressService.SaveOrUpdateFolderCompressed(folderCompressed);
                    stringLogs.AddMessage($"Expediente inactivo guardado");

                    #region Metadato
                    stringLogs.AddMessage($"Añadiendo metadato");
                    if (item.Metadata != null)
                    {
                        foreach (var metadata in item.Metadata)
                        {
                            var fieldValueCompressed = CompressService.GetFolderFieldValueCompressed(metadata.Key, item.Code);
                            var currentMetadata = metadata;

                            var field = CustomFieldService.GetField(currentMetadata.Key);
                            if (field == null)
                            {
                                continue;
                            }
                            var fieldCompressed = CompressService.GetOrCompressFolderField(field);

                            if (fieldCompressed != null)
                            {
                                fieldCompressed = fieldValueCompressed == null ? fieldCompressed : fieldValueCompressed.FieldCompressed;

                                if (fieldCompressed != null)
                                {
                                    var metadataValue = metadata.Value;

                                    if (field.Type.Equals("Folder") || field.Type.Equals("Organization"))
                                    {
                                        metadataValue = field.FormatValue(null, metadata.Value);
                                    }

                                    var fieldValue = new FieldValue();
                                    fieldValue.Field = field;
                                    fieldValue.Value = metadataValue;
                                    fieldValue.RawValue = metadataValue;

                                    CompressService.CompressAndAddFolderFieldValue(fieldValue, folderCompressed);

                                }
                            }
                        }
                    }

                    #endregion

                    CompressService.SaveOrUpdateFolderCompressed(folderCompressed);
                    stringLogs.AddMessage($"Expediente inactivo guardado con éxito");
                }
                catch (Exception e)
                {
                    _IsSuccess = false;
                    stringLogs.AddMessage($"Error creando el Expediente: {e.Message}");
                }

                SaltarElemento:

                #region Respond to Customer
                currentItemNumberView++;
                if (currentItemNumber == batchSize)
                {
                    currentItemNumber = 0;
                    ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(string.Join("<br/>", stringLogs)));
                    stringLogs.Clear();
                    if (!ActiveClientReview(tokenClient))
                        return;
                }
                else
                {
                    currentItemNumber++;
                }
                #endregion
            }

            if (stringLogs.Any())
            {
                ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(_IsSuccess, string.Join("<br/>", stringLogs)));
            }

            ClientResponse(tokenClient, IMPORTING, new GenericRequestResponse(_IsSuccess, true, "<br/> <br/> Fin de la importación..."));

            DbSession.CloseDbSession();
        }

        #endregion

        #region Helper

        public string GetPath()
        {
            var url = HttpContext.Request.Url.AbsoluteUri.Split('/')[3];
            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? "/" : string.Format("/{0}/", url);

            return showPath;
        }

        private bool IsBoolean(string value, out bool? resultValue)
        {
            switch (value.ToLower())
            {
                case "1":
                case "si":
                case "sí":
                case "true":
                    resultValue = true;
                    break;
                case "0":
                case "no":
                case "false":
                    resultValue = false;
                    break;
                default:
                    resultValue = null;
                    return false;
            }

            return true;
        }

        private void AddFilesToDocument(XmlDocumentCompressSerializer item, DocumentCompressed documentCompressed, List<string> stringLogs)
        {
            stringLogs.AddMessage($"Añadiendo ficheros al documento");
            var UNCcompressDataPath = ConfigurationManager.AppSettings["UNCcompressDataPath"];
            
            try
            {
                if (!string.IsNullOrEmpty(item.MainFile))
                {
                    string path = Path.Combine(UNCcompressDataPath, item.MainFile);
                    using (var fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        var fileName = Path.GetFileName(path);
                        documentCompressed.DocumentFilePath = item.MainFile;
                        documentCompressed.MimeType = MimeHelper.MimeType(fileName);
                    }
                }
            }
            catch (Exception e)
            {
                stringLogs.AddMessage($"Error añadiendo el fichero principal {e.Message}");
            }

            try
            {
                if (string.IsNullOrEmpty(item.AnnexFile))
                    goto SaltarFichero;

                if(item.AnnexFile.ToLower() == item.MainFile.ToLower())
                {
                    stringLogs.AddMessage($"El fichero principal no puede ser el mismo quel fichero secundario");
                    goto SaltarFichero;
                }
                
                string path = Path.Combine(UNCcompressDataPath, item.AnnexFile);
                if (System.IO.File.Exists(path))
                {
                    stringLogs.AddMessage($"Añadiendo fichero secundario al documento");
                    documentCompressed.AnnexesFilePath = item.AnnexFile;
                }
            }
            catch (Exception e)
            {
                stringLogs.AddMessage($"Error añadiendo el fichero secundario {e.Message}");
            }

            SaltarFichero:

            return;
        }

        private void ClientResponse(string tokenClient, string modo, GenericRequestResponse response)
        {
            var context = GlobalHost.ConnectionManager.GetHubContext<HubSerializer>();
            context.Clients.All.CustomerNotification(tokenClient, modo, response);
        }

        private const string ACTIVECLIENTE = "ACTIVECLIENTE";
        private const string REGISTEREDCLIENT = "REGISTEREDCLIENT";

        private void RegisteredClient(string tokenClient)
        {
            CacheDataForImportCompress.Instance.AddData(tokenClient, REGISTEREDCLIENT);
        }
        private bool ActiveClientReview(string tokenClient)
        {
            int numberOfAttemps = 0;
            while ((numberOfAttemps < 10))
            {
                numberOfAttemps++;
                System.Threading.Thread.Sleep(1000);
                var state = CacheDataForImportCompress.Instance.GetData(tokenClient);
                if (state.ToString() == ACTIVECLIENTE)
                {
                    CacheDataForImportCompress.Instance.AddData(tokenClient, REGISTEREDCLIENT);
                    return true;
                }
            }
            
            return false;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public ActionResult ConfirmActivity(string tokenClient)
        {
            if (string.IsNullOrEmpty(tokenClient))
                return Json(false, JsonRequestBehavior.AllowGet);

            CacheDataForImportCompress.Instance.AddData(tokenClient, ACTIVECLIENTE);

            return Json(true, JsonRequestBehavior.AllowGet);
        }


        [NonAction]
        private IDictionary<string, string> LoadEntities(KnowTypes types)
        {
            var result = new Dictionary<string, string>();
            List<string> AcceptedEntities = new List<string> 
            { "documentcompressed", "foldercompressed" };

            foreach (var key in EntityRegistry.GetKeys(types))
            {
                if (!AcceptedEntities.Contains(key.ToLower()))
                    continue;

                var moduleName = EntityRegistry.GetModuleName(types, key);

                if (moduleName == "Network")
                {
                    moduleName = "Core";
                }
                result.Add(key, this.Resource(string.Format("{0}, {1}", moduleName, key)));
            }
            return result;
        }

        #endregion

        #endregion

    }

}

