using System.Configuration;
using System.IO;
using System.Text;
using System.Web;
using Adapting.Common.NH;
using Adapting.Core.Application;
using Adapting.Core.Interfaces;
using Newtonsoft.Json;

namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Common.Util;
    using Core.Workflow;
    using Models;
    using Domain;
    using Services;
    using Adapting.Core.Membership;
    using Syncfusion.Pdf.Parsing;
    using Syncfusion.Pdf;
    using Syncfusion.Pdf.Interactive;
    using Syncfusion.Pdf.Graphics;
    using Syncfusion.OCRProcessor;
    using Adapting.Document.Utils;
    using NHibernate;
    using MvcContrib.Pagination;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Common.Data;
    using NHibernate.Criterion;

    [ManagesEntity("Document")]
    [Area("Document")]
    public class DocumentAnnexesController : CommonController<File, Guid, DocumentAnnexListViewModel, DocumentAnnexFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IDocumentSettings DocumentSettings { get; set; }
        public IAuditService AuditService { get; set; }

        public IRepository<EventLog> EventLogRepository { get; set; }

        public DocumentAnnexesController()
        {
            SetEntityToValidatePermissions(x => x.Parent as StaticContent);
        }
        //cuando se meta el metadato a lab se puede quitar esto y usar los metodos del propio metadato
        private AnnexesInServerValue StringToObject(string text)
        {
            var jsonResult = new AnnexesInServerValue();
            if (string.IsNullOrEmpty(text)) return jsonResult;
            byte[] mybyte = Convert.FromBase64String(text);
            
            var value = Encoding.UTF8.GetString(mybyte);
            return JsonConvert.DeserializeObject<AnnexesInServerValue>(value);
        }

        protected HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                        new WebFormView(controllerContext, "View"),
                        new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }

        private List<AnnexesInServer> UpdateAnnexesInServer(Document doc)
        {
            var annexesInServerList = new List<AnnexesInServer>();
            var helper = GetNewHtmlHelper(ControllerContext);

            var schemas = CustomFieldService.FindAllSchemas(doc.EntityType);
            foreach (var schema in schemas)
            {
                foreach (var field in schema.Fields.Where(x => x.Type == "AnnexesInServer"))
                {
                    var fieldValue = doc.GetFieldValue(field.Code);
                    var value = StringToObject(fieldValue.Value);
                    var fieldViewValue = field.ViewValue(helper, fieldValue.Value, doc);
                    if (string.IsNullOrEmpty(fieldViewValue.ToString())) continue;
                    var annexesInServer = new AnnexesInServer()
                    {
                        Value = value,
                        FieldViewValue = fieldViewValue,
                        FieldName = field.Name.SingleString
                    };
                    annexesInServerList.Add(annexesInServer);
                }
            }

            return annexesInServerList;
        }

        protected override void OnList(DocumentAnnexListViewModel model)
        {
            model.ListInfo.SetDefaults("DateModified", false);

            model.Document = BindDocumentSource();

            // Compruebo si tengo permiso para ver el documento que contiene el listado de anexos

            bool hasAccess = AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), this.User, model.Document, out bool IsAuthor);

            if (!hasAccess && IsAuthor)
            {
                AuditService.RegisterAccessDenied(this.User, model.Document, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent_User"));
            }
            else if (!hasAccess)
            {
                AuditService.RegisterAccessDenied(this.User, model.Document, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }
            if (model.Document != null)
            {
                model.Items = model.Document.Files;

                //Find Field AnnexesInServer
                model.AnnexesInServerValues = UpdateAnnexesInServer(model.Document);

                model.CanEditDocument = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit" }) 
                    && AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User, model.Document);
            }

            // Si ha fallado la ejecuciï¿½n de una transiciï¿½n por no cumplir una guarda, muestro el mensaje
            var result = this.ValueProvider.GetValue("transition");

            if (DocumentSettings.HasDocumentWorkflow && result != null)
            {
                var workflowContext = new WorkflowContextBase
                {
                    User = HttpContext.User,
                    Content = model.Document
                };

                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Document, workflowContext);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }
        }

        [AcceptVerbs("POST", "GET")]
        [RequiresPermission("View")]
        public ActionResult ListAnnexs(DocumentAnnexListViewModel model, string page, string pageSize)
        {
            var _userService = ServiceLocator.Current.GetInstance<IUserService>();
            IQueryOver<File, File> Query = null;


            if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.Admin))
            {
                Query = ContentService.FindAllFilesQueryOver().Where(x => x.IsAnnexRemoved);
            }
            else
            {

                Query = ContentService.FindAllFilesQueryOver().Where(x => x.IsAnnexRemoved && x.AuthorName == HttpContext.User.Identity.Name);
                           
            }
            //model.Items = ContentService.FindAllFiles().Where(x=> x.IsAnnexRemoved);
            model.ListInfo = new ListInfo ();
            model.ListInfo.SetDefaults("DateCreated", true);

            if (string.IsNullOrEmpty(page) && string.IsNullOrEmpty(pageSize))
            {
                model.ListInfo.Page = 1;
                model.ListInfo.PageSize = GlobalSettings.Current.PageSize;
            }
            else
            {
                model.ListInfo.Page = int.Parse(page);
                model.ListInfo.PageSize = int.Parse(pageSize);
            }

            model.PagedItems = PaginationQueryOver(Query, model.ListInfo);

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            if ( authorizationService.CheckAccess(HttpContext.User, new[] { "Document_Delete_Secondary" }))
            {
                model.ButtonActions = GetButtonActions();
            }

            return View("ListAnnexes", model);
        }

        private IPagination<File> PaginationQueryOver(IQueryOver<File, File> items, ListInfo listInfo)
        {
            if (items != null)
            {
                var orderBy = this.ValueProvider.GetValue("OrderBy") != null ? this.ValueProvider.GetValue("OrderBy").AttemptedValue.Split(',') : null;
                if (orderBy != null && orderBy.Length == 2)
                {
                    listInfo.SortColumn = orderBy[0];
                    listInfo.SortAscending = orderBy[1].Equals("true");
                }
                items.OrderBy(listInfo.SortColumn, listInfo.SortAscending);
                return items.AsPagination(listInfo.Page, listInfo.PageSize);
            }

            return new List<File>().AsPagination(listInfo.Page);
        }

        /// <summary>
        /// Obtiene el documento origen
        /// </summary>
        /// <returns></returns>
        private Document BindDocumentSource()
        {
            var source = new Document();

            var resultDocumentId = this.ValueProvider.GetValue("itemId");

            if (resultDocumentId != null)
            {
                if (resultDocumentId.AttemptedValue.IsGuid())
                {
                    source = this.DocumentService.GetDocument(new Guid(resultDocumentId.AttemptedValue));
                }
                else
                {
                    var resultVersion = this.ValueProvider.GetValue("version");

                    source = resultVersion != null
                                 ? this.DocumentService.GetDocumentByCodeAndVersion(resultDocumentId.AttemptedValue, resultVersion.AttemptedValue)
                                 : this.DocumentService.GetActiveDocumentVersionByCode(resultDocumentId.AttemptedValue);
                }
            }

            return source;
        }

        protected override IViewFilter<File> BindFilter()
        {
            return null;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {                           
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            var listAction = new List<ListAction>();
            listAction.Add(new ListAction("DuplicateAnnexes", this.Resource("Document, DuplicateAnnexes"), this.Resource("Document, AlertDuplicateAnnexes"), new { Controller = "DocumentAnnexes", area = "Document" }));

            if (AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }))
            {
                if (ValidatePathOCR())//Valida que exista package OCR si existe agrega accion
                {
                    if (ValidateOcrConfig())
                    {
                        listAction.Add(new ListAction("OCRAnnexes", this.Resource("Document, OCRAnnexes"), this.Resource("Document, AlertOCRAnnexes"), new { Controller = "DocumentAnnexes", area = "Document" }));
                    }
                }
            }
                
            return listAction;
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(DocumentAnnexListViewModel model)
        {
            return DocumentsController.GetDocumentCommonOperations(this, model.Document, this.HttpContext.User.Identity.Name);
        }

        protected override File LoadItem(DocumentAnnexFormViewModel model)
        {
            return ContentService.GetFile(model.Id);
        }

        protected override void LoadFormModelData(DocumentAnnexFormViewModel model)
        {
            if (model.Document == null)
            {
                model.Document = BindDocumentSource();
            }

            if (DocumentSettings.SupportedDocumentExtensions != null)
            {
                foreach (var ext in DocumentSettings.SupportedDocumentExtensions)
                {
                    model.SupportedExtensions += ext + ", ";
                }
            }

            model.MaxFileSize = (GlobalSettings.Current.MaxFileSize / 1024) / 1024; // convertimos a MB

            // Idiomas disponibles
            var cultures = new List<CultureInfo>();

            foreach (string culture in GlobalSettings.Current.AvailableCultures)
            {
                cultures.Add(new CultureInfo(culture));
            }

            cultures.OrderBy(lc => lc.Name.Length).ThenBy(lc => lc.DisplayName);

            model.AvailableLanguages = new SelectList(cultures, "IetfLanguageTag", "DisplayName", model.Document.Language ?? CultureInfo.CurrentCulture.IetfLanguageTag);

            model.RigthTabsActions = this.GetFormRightTabs(model);
            model.LeftTabsActions = this.GetFormLeftTabs(model);
        }

        /// <summary>
        /// No heredamos de CommonControler por validar el permiso de ediciï¿½n del documento para dar de alta un anexo
        /// </summary>
        /// <returns></returns>
        [IsVisible]
        [AcceptVerbs("GET")]
        [RequiresPermission("View")]
        public override ActionResult New()
        {           
            var model = new DocumentAnnexFormViewModel { Item = new File() };

            this.LoadFormModelData(model);

            model.RigthTabsActions = this.GetFormRightTabs(model);
            model.LeftTabsActions = this.GetFormLeftTabs(model);
            model.PageInfo = this.GetPageInfo(model);
            model.RelatedActions = GetFormRelatedActions(model);

            // Si el documento no esta bloqueado, o el que lo ha bloqueado es el usuario actual Y tiene permiso para editar
            if ((!model.Document.IsLocked || model.Document.LockedBy == this.User.Identity.Name ||
                 (this.User.IsInRole(Role.Partner) || this.User.IsInRole(Role.SuperUser)))
                && AuthorizationService.CheckAccess(this.User, new[] {"Document_Edit"}) &&
                AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User,
                    model.Document)
                && (model.Document.Parent != null && model.Document.Parent as Folder != null &&
                    !(model.Document.Parent as Folder).IsClosed)) // No pertenece a un expediente o carpeta cerrada
            {
                model.ButtonActions = GetButtonActions();
            }

            model.DropDownActions = GetDropDownActions();
            

            model.CanEditDocument = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit" })
                   && AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User, model.Document);

            if (!AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), this.User, model.Document))
            {
                return new RedirectToRouteResult(
                                    new RouteValueDictionary(
                                        new { Controller = "Errors", Action = "Authorization", Area = "Network" }));
            }

            this.OnNew(model);           
            var Pos = 0;
            model.Items = model.Document.FileAnnexes.ToList();
            if (model.Document.FileAnnexes.Any(x => x.Position == 0))
            {
                foreach (var item in model.Document.FileAnnexes.OrderBy("DateCreated", false))
                {
                    Pos = Pos+1;
                    if (item.Position == 0)
                    {
                        item.Position = Pos;
                        ContentService.SaveContent(item);
                    }
                    
                }
                this.LoadFormModelData(model);
                model.Items = model.Document.FileAnnexes.ToList();

            }

            model.Items = GetListInfo(model.Items, model,0 ,0);
            

            if (model.Items != null)
            {
                model.PagedItems = model.Items.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize);
               
            }
            
            if (model.Document.IsRecord)
            {
                TempData[MessageType.Info] = this.Resource("Messages, NotCanEditAnnexesBecauseDocumentIsRecord");
            }

            model.AnnexesInServerValues = UpdateAnnexesInServer(model.Document);

            this.ShowGuardMessageIfRequired(model.Document);

            return View("Edit", model);
        }

        private void ShowGuardMessageIfRequired(IWorkflableContent content)
        {
            // Si el workflow esta habilitado             
            var result = ValueProvider.GetValue("transition");

            if (DocumentSettings.HasDocumentWorkflow && result != null)
            {
                // Si no permite cambiar de estado por no cumplir una guarda, muestro el mensaje de la guarda
                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, content, null);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }
        }

		[RequiresPermission("View")]
        public ActionResult ShowPopupAnnexForComents(DocumentAnnexListViewModel model, string docCode)
        {   
            var doc = DocumentService.GetDocument(docCode);
            model.Items = doc.FileAnnexes;
            return View("PopupAnnexForComents", model);
        }
		
        [RequiresPermission("Delete_Secondary")]
        public override ActionResult Delete(DocumentAnnexFormViewModel model)
        {
            var item = this.LoadItem(model);

            if (item == null)
            {
                throw new ResourceNotFoundException(typeof(Document), model.Id);
            }

            this.CheckPermission(item, ContentPermissionType.Delete);

            this.OnDelete(model, item);

            if (ViewData.ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(model.ActionToRedirect))
                {
                    return Redirect(model.ActionToRedirect);
                }
                TempData[MessageType.Success] = "La entidad ha sido borrada con éxito";
                return RedirectToAction("New", model.GetListRouteValues());
            }

            TempData[MessageType.Error] = "La entidad no se puede borrar";

            model.Item = item;

            return RedirectToAction("Show", model.GetFormRouteValues());
        }

        protected override void OnNew(DocumentAnnexFormViewModel model)
        {
            model.UploadFileForm = new UploadFileFormViewModel();
            model.CanChangeDocumentTypeOnHolder = DocumentSettings.ChangeDocTypeOnHolder;
            GetPageInfo(model);
        }       

        protected override void OnEdit(DocumentAnnexFormViewModel model)
        {
        }

        [RequiresPermission("Edit")]
        public override ActionResult Edit(DocumentAnnexFormViewModel model)
        {
            model.CanEditDocument = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit" })
                   && AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User, model.Document);
            return base.Edit(model);
        }

        
        protected override void OnSave(DocumentAnnexFormViewModel model, File item)
        {
            
            int numPages = 0;
            bool isNewFile = false;
            if (model.UploadFileForm != null && model.UploadFileForm.File != null)
            {
                isNewFile = true;

                if (!model.IsNew())
                {
                        numPages = DocumentService.GetNumPagesToFile(
                        RepositoryService.GetRepository(DocumentModule.DocumentRepository)
                            .GetFullPath(model.OldFilePath), model.OldMimeType);
                }
                    var stream = RepositoryService.GetRepository(FileRepository.TempRepository).GetContent(model.UploadFileForm.File.Path);

                if (item.RepositoryName == FileRepository.CustomFileRepository)
                    RepositoryService.GetRepository(FileRepository.CustomFileRepository).SaveContent(stream, item);
                else
                    RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(stream, item);
        
                item.MimeType = model.UploadFileForm.File.MimeType;
                item.Size = stream.Length;
                item.AuthorName = HttpContext.User.Identity.Name;

                if (string.IsNullOrEmpty(item.Name))
                    item.Name = model.UploadFileForm.File.Name;

                stream.Close();

                if (item.RepositoryName != FileRepository.CustomFileRepository)
                {
                    RepositoryService.GetRepository(DocumentModule.DocumentRepository).RemoveContent(model.UploadFileForm.File.Path);
                    model.UploadFileForm.File.Reason = this.Resource("Messages, DeleteAnnexSecondary", item.Name);
                //    ContentService.DeleteFile(model.UploadFileForm.File);
                }

                item.NumberOfPages = DocumentService.GetNumberOfPagesOfAnnex(item);
            }

            if (item != null)
            {
                item.NumberOfPages = isNewFile ? item.NumberOfPages : model.NumberOfPages;

                if(item.RepositoryName != FileRepository.CustomFileRepository)
                    item.RepositoryName = DocumentModule.DocumentRepository;

                if (model.IsNew())
                {
                    if (item.Position == 0)
                    {
                        var a = model.Document.FileAnnexes.OrderBy(x => x.Position).LastOrDefault();
                        if (a == null)
                        {
                            item.Position = 1;
                        }
                        else
                        {
                            item.Position = a.Position + 1;
                        }

                    }
                    // Asociamos el archivo al documento
                    model.Document.AddChildren(item);
                    item.Reason = this.Resource("Messages, CreateAnnexSecondary", item.Name);
                    ContentService.SaveFile(item,true);
                }
                else
                {
                    item.Reason = this.Resource("Messages, UpdateAnnexSecondary", item.Name);
                    ContentService.UpdateFile(item);
                }
                    
               
                model.Document.DateModified = DateTime.Now.ToUniversalTime();
                DocumentService.SaveDocument(model.Document,false);
                RepositoryService.GetRepository(FileRepository.TempRepository).RemoveContent(model.UploadFileForm.File.Path);
                //AuditService.RegisterEntityAction(EventAction.UploadFile, HttpContext.User, model.Document, model.Document.Id, string.Format("Anexo secundario cargado: {0}", item.Name));   
            }
            
            var route = new RouteValueDictionary {{"itemId", model.Document.Code}};

            if (!model.Document.IsActiveVersion)
                route.Add("version", model.Document.VersionLabel);
            if(Url != null)
                model.ActionToRedirect = Url.Action("New", "DocumentAnnexes", route);
        }

        protected override void OnDelete(DocumentAnnexFormViewModel model, File item)
        {
            model.Document.DateModified = DateTime.Now.ToUniversalTime();

            RepositoryService.GetRepository(DocumentModule.DocumentRepository).RemoveContent(item.Path);
            item.Reason = this.Resource("Messages, DeleteAnnexSecondary", item.Name);
            this.ContentService.DeleteFile(item);

            DocumentService.SaveDocument(model.Document, false);
        }

        protected override void OnShow(DocumentAnnexFormViewModel model)
        {
            var canEdit = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit" })
                    && AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User, model.Document);
            if(!canEdit || model.Document.IsLocked || model.Document.IsRecord)
                model.ButtonActions = new List<ListAction>();
        }

        protected override IList<ListAction> GetFormActions(DocumentAnnexFormViewModel model)
        {
            var route = model.Document.IsActiveVersion
                               ? new { Id = model.Item.Id, itemId = model.DocumentCode }
                               : (object)
                                 new
                                 {
                                     Id = model.Item.Id,
                                     itemId = model.DocumentCode,
                                     version = model.Document.VersionLabel
                                 };


            return new List<ListAction>
                       {
                           new ListAction("Edit", this.Resource("Core, Edit"), route),
                           new ListAction("Delete",
                                          this.Resource("Core, Delete"),
                                          this.Resource("Core, AlertDelete"),
                                          route)
                       };
        }

        protected override ListAction GetCancelAction(DocumentAnnexFormViewModel model)
        {
            var route = model.Document.IsActiveVersion
                               ? new { Id = model.Item.Id, itemId = model.DocumentCode }
                               : (object)
                                 new
                                     {
                                         Id = model.Item.Id,
                                         itemId = model.DocumentCode,
                                         version = model.Document.VersionLabel
                                     };

            return new ListAction("New", this.Resource("Core, Cancel"), route);
        }

        protected override IList<RelatedAction> GetListRightTabs(DocumentAnnexListViewModel model)
        {
            return DocumentsController.GetDocumentFormRightTabs(this,model.Document, DocumentTabs.Annexes);
        }

        protected override IList<RelatedAction> GetFormRightTabs(DocumentAnnexFormViewModel model)
        {
            return DocumentsController.GetDocumentFormRightTabs(this,model.Document, DocumentTabs.Annexes);
        }

        protected override IList<RelatedAction> GetListLeftTabs(DocumentAnnexListViewModel model)
        {
            var showTabMetadata = CustomFieldService.SomeSchemaAvailable(model.Document.EntityType);

            return DocumentsController.GetLeftTabs(this, model.Document, showTabMetadata);            
        }

        protected override IList<RelatedAction> GetFormLeftTabs(DocumentAnnexFormViewModel model)
        {
            var showTabMetadata = CustomFieldService.SomeSchemaAvailable(model.Document.EntityType);

            return DocumentsController.GetLeftTabs(this, model.Document, showTabMetadata);
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(DocumentAnnexFormViewModel model)
        {
            return DocumentsController.GetDocumentCommonOperations(this, model.Document, this.HttpContext.User.Identity.Name);
        }

        [RequiresPermission("Delete_Secondary")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var doc = BindDocumentSource();

            doc.DateModified = DateTime.Now.ToUniversalTime();

            var files = new List<File>();

            files.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.ContentService.GetFile(x), this);

            foreach (var file in files)
            {
                if (file != null)
                {
                    if (file.IsAnnexRemoved)
                    {
                        RepositoryService.GetRepository(DocumentModule.DocumentRepository).RemoveContent(file.Path);
                        Document document = DocumentService.GetDocument(file.Parent != null ? file.Parent.Id : Guid.Empty);
                        if (document == null)
                        {
                            AuthorizationService.DeletePermissionCacheInBD(file);
                            this.ContentService.DeleteFile(file);
                        }
                        else
                        {
                            AuditService.RegisterEntityAction(EventAction.RemoveFile, HttpContext.User, document, document.Id, string.Format("Anexo secundario eliminado: {0}", file.Name));
                            document.DateModified = DateTime.Now.ToUniversalTime();
                            document.RemoveChildren(file);
                            AuthorizationService.DeletePermissionCacheInBD(file);
                            this.ContentService.DeleteFile(file);
                            DocumentService.SaveDocument(document, false);
                        }
             

                    }
                    else
                    {
                        file.IsAnnexRemoved = true;
                        file.Reason = this.Resource("Messages, DeleteAnnexSecondary", file.Name);
                        this.ContentService.SaveContent(file);
                        DocumentService.SaveDocument(doc, false);
                    }
               
                }
            }

            if(!TempData.Any())TempData["success"] = this.Resource("Messages, AnnexesDeleted");
            var url = HttpContext.Request.UrlReferrer.ToString();
            if (url.ToLower().Contains("documentannexes/listannexs"))
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToAction("New", new { itemId = doc.Code });
        }

        protected override PageInfo GetListPageInfo(DocumentAnnexListViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("Document, Document") + ", " + this.Resource("Core, Show") + " " + model.Document.Title.SingleString,
                Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("Document, Documents"), "Explore",
                                                           new {Controller = "Browser",Id=model.Document.Parent.Id})
                                        }
            };
        }

        protected override PageInfo GetPageInfo(DocumentAnnexFormViewModel model)
        {
            return new PageInfo
                       {
                           Title = this.Resource("Document, Document") + "," + this.Resource("Core, Show") + model.Document.Title.SingleString,
                           Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("Document, Documents"), "Explore",
                                                           new {Controller = "Browser", Id = model.Document.Parent.Id})
                                        }
                       };
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult DuplicateAnnexes()
        {
            var doc = BindDocumentSource();

            doc.DateModified = DateTime.Now.ToUniversalTime();

            var files = new List<File>();

            files.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.ContentService.GetFile(x), this);

            var relatedDocuments = DocumentService.GetRelatedDocuments(doc);
            var hechas = 0;

            if (doc.HasRelations)
            {
                foreach (var file in files)
                {
                    if (file != null)
                    {
                        //RepositoryService.GetRepository(DocumentModule.DocumentRepository).RemoveContent(file.Path);

                        foreach (var relatedDocument in relatedDocuments)
                        {
                            if (!relatedDocument.AnnexesFileNames.Contains(file.Name))
                            {
                                var stream = RepositoryService.GetRepository(DocumentModule.DocumentRepository).GetContent(file.Path);
                                var newGuid = Guid.NewGuid();
                                var nameSplit = file.Path.Split('_');
                                var name = nameSplit.Length > 2 ? nameSplit[nameSplit.Length - 1] : file.Name;
                                var newFile = new File
                                                  {
                                                      Code = relatedDocument.Code + "_" + DateTime.Now.Ticks,
                                                      Name = file.Name,
                                                      Description = file.Description,
                                                      Path = relatedDocument.Id + "_" + newGuid + "_" + name,
                                                      MimeType = file.MimeType,
                                                      RepositoryName = file.RepositoryName,
                                                      Language = file.Language,
                                                      Parent = file.Parent,
                                                      Size = file.Size

                                                  };

                                RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(stream, newFile);

                                stream.Close();

                                relatedDocument.AddChildren(newFile);
                                ContentService.SaveFile(newFile, true);

                                relatedDocument.DateModified = DateTime.Now.ToUniversalTime();
                                DocumentService.SaveDocument(relatedDocument, false);
                                hechas++;
                            }
                        }
                        
                        
                    }
                    
                }
                var total = files.Count(x=>x!=null) * relatedDocuments.Count;
                if(hechas!= total)
                    TempData["warning"] = this.Resource("Messages, AnnexesIncompleteRelated", hechas, relatedDocuments.Count(), total-hechas);
                else
                    TempData["success"] = this.Resource("Messages, AnnexesRelated");
            }
            else
            {
                TempData["warning"] = this.Resource("Messages, NoDocumentsRelated"); 
            }
            return RedirectToAction("New", new { itemId = doc.Code });

        }
        
        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public static bool ValidatePathOCR()
            //Funcion que valida si existe los packages correspondiente a OCR en el sistema 
        {
            var pathLib = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Content\Syncfusion\OCRProcessor");
            if (!Directory.Exists(pathLib))
            {
                return false;
            }
            return true;

        }
        public static bool ValidateOcrConfig()
        {
            var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
            var ocrConfig = configurationService.GetConfigurationEntry("Network", "SupportedIndexedExtensions");
            if (!string.IsNullOrEmpty(ocrConfig.Value))
            {
                return true;
            }
            return false;
        }
        private string IsPFDA(File file)
        //Funcion que valida si un File ha sido pasador por OCR anteriormente
        {
            try
            {
                if (file.MimeType == "application/pdf")
                {
                    var pdfPath = string.Format("{0}\\{1}", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, file.Path);
                    //Initialize a PdfDocument object
                    if (!System.IO.File.Exists(pdfPath))
                    {
                        return "failed";
                    }
                    var pdfDoc = new Spire.Pdf.PdfDocument();
                    //Load the PDF file
                    pdfDoc.LoadFromFile(pdfPath);
                    var conformanceLevel = "";
                    conformanceLevel = pdfDoc.Conformance.ToString();
                    if (!conformanceLevel.IsNullOrEmpty() && conformanceLevel.ToLower() != "none")
                    {
                        return "true";
                    }
                    else
                    {
                        //Get the XMP MetaData of the file
                        var pdfXmpData = pdfDoc.XmpMetaData;
                        //Get the XMP MetaData in XML format
                        var pdfXmlData = pdfXmpData.XmlData;
                        var conformanceTag = pdfXmlData.GetElementsByTagName("pdfaid:conformance");
                        if (conformanceTag != null && conformanceTag.Count > 0)
                        {
                            return "true";
                        }
                        if (!conformanceLevel.IsNullOrEmpty() && conformanceLevel.ToLower() != "none")
                        {
                            return "true";
                        }
                    }
                    pdfDoc.Close();
                }
                return "false";
            }
            catch (Exception)
            {
                return "failed";
            }
            
        }
        //Imanol
        [RequiresPermission("Edit")]
        public ActionResult OCRAnnexes()
        {
            var doc = BindDocumentSource();
            string message = "";
            doc.DateModified = DateTime.Now.ToUniversalTime();
            DocumentsController documentsController = new DocumentsController();
            var files = new List<File>();
            files.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.ContentService.GetFile(x), this);
            var hechas = 0;
                foreach (var file in files)
                {
                    if (file != null)
                    {
                        try
                        {
                            bool Is_PDFA = bool.Parse(IsPFDA(file));
                            //bool.TryParse(IsPFDA(file), out bool IsPDFA);
                            if (!Is_PDFA)
                            {
                                var Filepath = string.Format("{0}\\{1}", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, file.Path);
                                if (!System.IO.File.Exists(Filepath))
                                {
                                    message += string.Format(this.Resource("Document, FailVerifyDocumentsOCR", file.Name.ToString())) + " <br/>";
                            }
                                var pathLib = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Content\Syncfusion\OCRProcessor");
                                switch (file.MimeType)
                                {
                                    case "application/pdf":
                                        //Create a new document with PDF/A standard.
                                        var lpdf = new PdfLoadedDocument(Filepath);
                                        Syncfusion.Pdf.PdfDocument pdfA = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);
                                        pdfA.Append(lpdf);
                                        if (lpdf.Form != null)
                                        {
                                            foreach (PdfField field in lpdf.Form.Fields)
                                            {
                                                var sign = field as PdfLoadedSignatureField;
                                                if (sign != null)
                                                {
                                                    pdfA.Form.Fields.Clear();
                                                }
                                            }
                                        }
                                        var pathPdf = string.Format("{0}\\{1}", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, file.Path);
                                        pdfA.Save(pathPdf);
                                        pdfA.Close();
                                        OcrProcess(pathLib, string.Format("{0}\\{1}",
                                                                    RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath,
                                                                    file.Path));
                                        var filepdf = CreateAndSaveFile(pathPdf, file.Code, file.Name);
                                        doc.AddChildren(filepdf);
                                        ContentService.SaveFile(filepdf, true);
                                        doc.DateModified = DateTime.Now.ToUniversalTime();
                                        DocumentService.SaveDocument(doc, false);
                                        hechas++;
                                        message += string.Format(this.Resource("Document, SuccessVerifyDocumentsOCR", file.Name.ToString())) + " <br/>";
                                    break;
                                    case "image/jpg":
                                    case "image/jpeg":
                                    case "image/png":
                                        var path = string.Format("{0}\\{1}",
                                                                    RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath,
                                                                    file.Path);
                                        if (!System.IO.File.Exists(path))
                                        {
                                                
                                            message += string.Format(this.Resource("Document, FailVerifyDocumentsOCR", file.Name.ToString())) + " <br/>";
                                    }
                                        Syncfusion.Pdf.PdfDocument pdfimg = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);
                                        PdfSection section = pdfimg.Sections.Add();
                                        Syncfusion.Pdf.PdfPage page = section.Pages.Add();
                                        PdfGraphics g = page.Graphics;
                                        Syncfusion.Pdf.Graphics.PdfImage image = new PdfBitmap(path);
                                        g.DrawImage(image, 0, 0, page.Graphics.ClientSize.Width, page.Graphics.ClientSize.Height);
                                        var nameWithoutExtPng = file.Name.Substring(0, file.Name.LastIndexOf("."));
                                        pathPdf = string.Format("{0}\\{1}", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, nameWithoutExtPng);
                                        pdfimg.Save(pathPdf);
                                        pdfimg.Close();
                                        OcrProcess(pathLib, pathPdf);
                                        var filepdf3 = CreateAndSaveFile(pathPdf, file.Code, file.Code + "-" + file.Name);
                                        doc.AddChildren(filepdf3);
                                        ContentService.SaveFile(filepdf3, true);
                                        doc.DateModified = DateTime.Now.ToUniversalTime();
                                        DocumentService.SaveDocument(doc, false);
                                        hechas++;
                                        message += string.Format(this.Resource("Document, SuccessVerifyDocumentsOCR", file.Name.ToString())) + " <br/>";
                                    break;
                                    case "image/tiff":
                                    case "image/x-tiff":
                                        var pathTif = string.Format("{0}\\{1}", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, file.Path);
                                        if (!System.IO.File.Exists(pathTif))
                                        {
                                                
                                            message += string.Format(this.Resource("Document, FailVerifyDocumentsOCR", file.Name.ToString())) + " <br/>";
                                        }
                                        Syncfusion.Pdf.PdfDocument docTif = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);
                                        PdfBitmap tiffImage = new PdfBitmap(pathTif);
                                        int frameCount = tiffImage.FrameCount;
                                        for (int i = 0; i < frameCount; i++)
                                        {
                                            PdfSection sectionTif = docTif.Sections.Add();
                                            Syncfusion.Pdf.PdfPage pageTif = sectionTif.Pages.Add();
                                            PdfGraphics gTif = pageTif.Graphics;
                                            sectionTif.PageSettings.Margins.All = 0;
                                            tiffImage.ActiveFrame = i;
                                            gTif.DrawImage(tiffImage, 0, 0, pageTif.Graphics.ClientSize.Width, pageTif.Graphics.ClientSize.Height);
                                        }
                                        var nameWithoutExt = file.Name.Substring(0, file.Name.LastIndexOf("."));
                                        var pathPdf2 = string.Format("{0}\\{1}", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, nameWithoutExt);
                                        docTif.Save(pathPdf2);
                                        docTif.Close();
                                        OcrProcess(pathLib, pathPdf2);
                                        filepdf = CreateAndSaveFile(pathPdf2, file.Code, nameWithoutExt);
                                        doc.AddChildren(filepdf);
                                        ContentService.SaveFile(filepdf, true);
                                        doc.DateModified = DateTime.Now.ToUniversalTime();
                                        DocumentService.SaveDocument(doc, false);
                                        hechas++;
                                        message += string.Format(this.Resource("Document, SuccessVerifyDocumentsOCR", file.Name.ToString())) + " <br/>";
                                    break;
                                default:
                                    message += string.Format(this.Resource("Document, WarningMimeTypeOCR", file.Name.ToString(),file.MimeType.ToString())) + " <br/>";
                                    break;
                            }
                            }
                            else
                            {
                                message += string.Format(this.Resource("Document, SuccessPreviouslyDocumentsOCR", file.Name.ToString())) + " <br/>";
                        }         
                        }
                        catch (FormatException)
                        {
                        message += string.Format(this.Resource("Document, ErrorVerifyDocumentsOCR", file.Name.ToString(), "No Existe un Anexo principal por favor verifique que exista el fichero")) + " <br/>";
                    }
                        catch (Exception a)
                        {
                        message += string.Format(this.Resource("Document, ErrorVerifyDocumentsOCR", file.Name.ToString(), a.Message)) + " <br/>";
                    }
                }
                }
            TempData[MessageType.Info] = message;
            return RedirectToAction("New", new { itemId = doc.Code });
        }
        public File CreateAndSaveFile(string pathPdf, string docCode, string nameFile)
        //Funcion que crea un nuevo fichero 
        {
            var fileInfo = new FileInfo(pathPdf);
            var name = Path.GetFileName(fileInfo.Name);
            var index = name.IndexOf("-", StringComparison.Ordinal);
            var file = new File
            {
                Code = docCode + "_" + DateTime.Now.Ticks,
                Size = fileInfo.Length,
                MimeType = "application/pdf",
                Name = nameFile,
                Path = nameFile+ ".pdf",
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                AuthorName= HttpContext.User.Identity.Name,
                Description = "Convertido a PDF/A y parseado por OCR con fecha " + DateTime.Now+" por: "+ HttpContext.User.Identity.Name
            };
            var stream = RepositoryService.GetRepository(FileRepository.TempRepository).GetContent(pathPdf);
            RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(stream, file);
            stream.Close();
            return file;
        }
        public void OcrProcess(string pathLib, string documetnPath)
        {
            //Funcion que parsea pdf, imagenes por OCR
            using (OCRProcessor processor = new OCRProcessor(pathLib))
            {
                if (!System.IO.File.Exists(documetnPath))
                {
                    return;
                }

                //Load the PDF document
                var s = string.Empty;
                var lDoc = new PdfLoadedDocument(documetnPath);
                foreach (PdfPageBase page in lDoc.Pages)
                {
                    s += page.ExtractText();
                }
                //var page = lDoc.Pages[0];


                if (string.IsNullOrEmpty(s))
                {
                    //Language to process the OCR
                    //mas adelante se pondra en configuracion/parametrizacion
                    processor.Settings.Language = "spa";
                    processor.PerformOCR(lDoc, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Content\Syncfusion\OCRProcessor\Tessdata\"));
                    lDoc.Save();
                }
                lDoc.Close(true);
            }
        }
        [RequiresPermission("Download")]
        [AcceptVerbs("GET")]
        public ActionResult GetFile(DocumentAnnexFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                return RedirectToAction("Show", new { itemId = model.Document.Code });
            }

            // Un documento bloqueado no se puede descargar
            //if (model.Document.IsLocked && !(AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Unlock" }) && (HttpContext.User.Identity.Name.ToLower() == model.Document.LockedBy.ToLower() || HttpContext.User.Identity.Name.ToLower() == model.Document.Author.ToLower() || HttpContext.User.IsInRole(Role.Admin))) && !HttpContext.User.IsInRole(Role.Partner) && !HttpContext.User.IsInRole(Role.SuperUser))
            //{
            //    TempData[MessageType.Error] = this.Resource("Document, ForbidenDownloadALockedDocument");

            //    return View("View", model);
            //}

            return RedirectToAction("GetFile", "File", new { Id = model.Item.Id, area = "Network", repository = model.Item.RepositoryName});
        }
        
        [AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        public JsonResult QuickSaveDragAndDropMultiple(DocumentAnnexFormViewModel model)
        {
            if(model.Document.IsLocked) return Json(new { error = true, reason = this.Resource("Document, LockedDocument") });

            if (model.Document.IsRecord) return Json(new { error = true, reason = this.Resource("Document, RecordDocument") });

            try
            {
                string errorsMessage = "Los siguientes anexos no se han podido crear:<br>";

                var item = (File) model.Item.Clone();


                var createdDocs = 0;
                var error = false;
                if (HttpContext.Request.Files.Count > 0)
                {
                    var count = 0;
                    foreach (string fileName in HttpContext.Request.Files)
                    {
                        count++;
                        HttpPostedFileBase requestFile = Request.Files[fileName];

                        try
                        {
                            model.Item = (File)item.Clone();

                            if (requestFile != null && requestFile.ContentLength > 0)
                            {
                                var aboxTempFile = ContentService.UploadFileToTempRepository(requestFile);
                                //Crear el UploadFileForm
                                model.UploadFileForm.File = aboxTempFile;
                                model.UploadFileForm.FileName = aboxTempFile.Name;
                                model.Item.Path = model.Document.Id + "_" + model.UploadFileForm.File.Path;
                                model.Item.Name = aboxTempFile.Name;
                                model.Item.Code = model.Document.Code + "_" + DateTime.Now.Ticks;
                            }

                            Save(model);
                            createdDocs++;
                            //anotamos la accion en el log
                            //AuditService.RegisterEntityAction(EventAction.UploadFile, HttpContext.User, model.Document, model.Document.Id, string.Format("Anexo secundario cargado: {0}", model.Item.Name));   
                        }catch (Exception e)
                        {
                            error = true;
                            errorsMessage += "<br><b>" + requestFile.FileName + ":</b> " + e.Message;
                        }
                        
                    }
                }
                var m = "";
                if (error)
                {
                    TempData.Clear();
                    TempData[MessageType.Warning] = string.Format("{0} Anexos creados. {1} ", createdDocs,
                        errorsMessage);
                    m = string.Format("{0} Anexos creados. {1} ", createdDocs, errorsMessage);
                }
                else
                {
                    TempData.Clear();
                    TempData[MessageType.Success] = string.Format("{0} Anexos creados.", createdDocs);
                    m = string.Format("{0} Anexos creados.", createdDocs);
                }
                return Json(new {error, reason = m});
            }
            catch (Exception e)
            {
                return Json(new { error = true, reason = e.Message });
            }
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public ActionResult CheckHash(string id)
        {
            File item = null;
            if (Guid.TryParse(id, out Guid _id))
                item = ContentService.GetFile(_id);
            else
                item = ContentService.GetFile(id);

            bool check = false;

            if (item != null)
            {
                check = Tools.CheckHash(item);
            }

            return Json(new { 
                State = check, 
                hashyes = this.Url.Content("~/Content/Images/hashyes.png"), 
                hashno = this.Url.Content("~/Content/Images/hashno.png"), 
                alt = string.Format("{0} ({1})", this.Resource("Document, VerifiedAnnex"), DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")) 
            });
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditDocument(DocumentAnnexFormViewModel model)
        {
            //Indica que visor se usa para un documento
            var documentViewer = ConfigurationManager.AppSettings["DocumentViewer"];
            if (!string.IsNullOrWhiteSpace(documentViewer) && documentViewer.ToLower() == "pdf")
            {
                return ViewAndEditPdf(model);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(documentViewer) && documentViewer.ToLower() == "google")
                {
                    model.CreatedByForm = false;
                }
                else
                {
                    model.CreatedByForm = true;
                }
            }

            model.Item = LoadItem(model);

            //contador para el paginador
            model.CountPager = string.Format("({0}/{1})", model.Document.Files.OrderByDescending(x => x.DateCreated).ToList().IndexOf(model.Item) + 1,
                                             model.Document.Files.Count);

            var mainFileType = DocumentService.ShowViewAndEditButton(model.Item);
            switch (mainFileType)
            {
                case DocumentMainFileType.Swf:
                    return ViewAndEditFlash(model);
                case DocumentMainFileType.Image:
                    return ViewAndEditImage(model);
                case DocumentMainFileType.Tif:
                case DocumentMainFileType.Mht:
                case DocumentMainFileType.Mail:
                case DocumentMainFileType.Pdf:
                    return ViewAndEditPdf(model);
                case DocumentMainFileType.Multimedia:
                    return ViewAndEditMultimedia(model);
                case DocumentMainFileType.Web:
                    return ViewAndEditWeb(model);
            }

            if (!model.Document.Folder.IsClosed && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }))
            {
                model.CanEditContent = true;
            }

            //Codigo para descargar el documento sin permisos
            var tokentime = (DateTime.UtcNow - new DateTime(1970, 1, 1));
            model.AuthorName = ((int)tokentime.TotalSeconds).ToString();

            LoadNextAndPreviousAnnex(model);

            return View("ViewDocumentAnnex", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditPdf(DocumentAnnexFormViewModel model)
        {
            model.Item = LoadItem(model);

            var mainFileType = DocumentService.ShowViewAndEditButton(model.Item);
            switch (mainFileType)
            {
                case DocumentMainFileType.Swf:
                    return ViewAndEditFlash(model);
                case DocumentMainFileType.Image:
                    return ViewAndEditImage(model);
                case DocumentMainFileType.PlainText:
                    return ViewAndEditPlainText(model);
                case DocumentMainFileType.Multimedia:
                    return ViewAndEditMultimedia(model);
                case DocumentMainFileType.Web:
                    return ViewAndEditWeb(model);
                default:
                    if (mainFileType == DocumentMainFileType.None)
                    {
                        return ViewAndEditImage(model);   
                    }
                    break;
            }

            //contador para el paginador
            model.CountPager = string.Format("({0}/{1})", model.Document.FileAnnexes.OrderByDescending(x => x.DateCreated).ToList().IndexOf(model.Item) + 1,
                                             model.Document.Files.Count);

            try
            {
                model.JsonSignInfo = DocumentService.GetSignInfoJson(model.Item.Id);
            }
            catch (Exception)
            {
                model.JsonSignInfo = "";
            }

            if (model.Item.MimeType == "application/pdf")
            {
                DetectPDFA(model);
            }

            if (!model.Document.Folder.IsClosed && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }))
            {
                model.CanEditContent = true;
            }
            LoadNextAndPreviousAnnex(model);
            return View("ViewPdfAnnex", model);
        }
        [RequiresPermission("View")]
        public ActionResult ViewAndEditWeb(DocumentAnnexFormViewModel model)
        {
            model.Item = LoadItem(model);
            var mainFileType = DocumentService.ShowViewAndEditButton(model.Item);
            switch (mainFileType)
            {
                case DocumentMainFileType.Swf:
                    return ViewAndEditFlash(model);
                case DocumentMainFileType.Image:
                    return ViewAndEditImage(model);
                case DocumentMainFileType.Tif:
                case DocumentMainFileType.Mht:
                case DocumentMainFileType.Mail:
                case DocumentMainFileType.Pdf:
                    return ViewAndEditPdf(model);
                //case DocumentMainFileType.Tif:
                //    return ViewAndEditTif(model);
                case DocumentMainFileType.Multimedia:
                    return ViewAndEditMultimedia(model);
                case DocumentMainFileType.Document:
                    return ViewAndEditDocument(model);
            }
            this.CheckPermission(model.Item, ContentPermissionType.View);

            LoadNextAndPreviousAnnex(model);

            LoadPlainTextData(model);
            return View("ViewWeb", model);
        }
        [RequiresPermission("View")]
        public ActionResult ViewAndEditFlash(DocumentAnnexFormViewModel model)
        {
            model.Item = LoadItem(model);

            var mainFileType = DocumentService.ShowViewAndEditButton(model.Item);
            switch (mainFileType)
            {
                case DocumentMainFileType.Image:
                    return ViewAndEditImage(model);
                case DocumentMainFileType.Tif:
                case DocumentMainFileType.Mht:
                case DocumentMainFileType.Mail:
                case DocumentMainFileType.Pdf:
                    return ViewAndEditPdf(model);
                case DocumentMainFileType.PlainText:
                    return ViewAndEditPlainText(model);
                case DocumentMainFileType.Multimedia:
                    return ViewAndEditMultimedia(model);
                case DocumentMainFileType.Document:
                    return ViewAndEditDocument(model);
                case DocumentMainFileType.Web:
                    return ViewAndEditWeb(model);
            }

            if (!model.Document.Folder.IsClosed && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }))
            {
                model.CanEditContent = true;
            }

            //contador para el paginador
            model.CountPager = string.Format("({0}/{1})", model.Document.FileAnnexes.OrderByDescending(x => x.DateCreated).ToList().IndexOf(model.Item) + 1,
                                             model.Document.Files.Count);

            LoadNextAndPreviousAnnex(model);

            return View("ViewFlashAnnex", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditImage(DocumentAnnexFormViewModel model)
        {
            model.Item = LoadItem(model);

            var mainFileType = DocumentService.ShowViewAndEditButton(model.Item);
            switch (mainFileType)
            {
                case DocumentMainFileType.Swf:
                    return ViewAndEditFlash(model);
                case DocumentMainFileType.Tif:
                case DocumentMainFileType.Mht:
                case DocumentMainFileType.Mail:
                case DocumentMainFileType.Pdf:
                    return ViewAndEditPdf(model);
                case DocumentMainFileType.PlainText:
                    return ViewAndEditPlainText(model);
                case DocumentMainFileType.Multimedia:
                    return ViewAndEditMultimedia(model);
                case DocumentMainFileType.Document:
                    return ViewAndEditDocument(model);
                case DocumentMainFileType.Web:
                    return ViewAndEditWeb(model);
            }

            if (!model.Document.Folder.IsClosed && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }))
            {
                model.CanEditContent = true;
            }

            //contador para el paginador
            model.CountPager = string.Format("({0}/{1})", model.Document.FileAnnexes.OrderByDescending(x => x.DateCreated).ToList().IndexOf(model.Item) + 1,
                                             model.Document.Files.Count);

            LoadNextAndPreviousAnnex(model);

            return View("ViewImageAnnex", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditMultimedia(DocumentAnnexFormViewModel model)
        {
            model.Item = LoadItem(model);

            var mainFileType = DocumentService.ShowViewAndEditButton(model.Item);
            switch (mainFileType)
            {
                case DocumentMainFileType.Swf:
                    return ViewAndEditFlash(model);
                case DocumentMainFileType.Image:
                    return ViewAndEditImage(model);
                case DocumentMainFileType.Tif:
                case DocumentMainFileType.Mht:
                case DocumentMainFileType.Mail:
                case DocumentMainFileType.Pdf:
                    return ViewAndEditPdf(model);
                case DocumentMainFileType.PlainText:
                    return ViewAndEditPlainText(model);
                case DocumentMainFileType.Document:
                    return ViewAndEditDocument(model);
                case DocumentMainFileType.Web:
                    return ViewAndEditWeb(model);
            }

            if (!model.Document.Folder.IsClosed && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }))
            {
                model.CanEditContent = true;
            }

            //contador para el paginador
            model.CountPager = string.Format("({0}/{1})", model.Document.FileAnnexes.OrderByDescending(x => x.DateCreated).ToList().IndexOf(model.Item) + 1,
                                             model.Document.Files.Count);

            LoadNextAndPreviousAnnex(model);

            return View("ViewMultimediaAnnex", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditPlainText(DocumentAnnexFormViewModel model)
        {
            model.Item = LoadItem(model);

            var mainFileType = DocumentService.ShowViewAndEditButton(model.Item);
            switch (mainFileType)
            {
                case DocumentMainFileType.Swf:
                    return ViewAndEditFlash(model);
                case DocumentMainFileType.Image:
                    return ViewAndEditImage(model);
                case DocumentMainFileType.Tif:
                case DocumentMainFileType.Mht:
                case DocumentMainFileType.Mail:
                case DocumentMainFileType.Pdf:
                    return ViewAndEditPdf(model);
                //case DocumentMainFileType.Tif:
                //    return ViewAndEditTif(model);
                case DocumentMainFileType.Multimedia:
                    return ViewAndEditMultimedia(model);
                case DocumentMainFileType.Document:
                    return ViewAndEditDocument(model);
                case DocumentMainFileType.Web:
                    return ViewAndEditWeb(model);
            }

            if (!model.Document.Folder.IsClosed && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }))
            {
                model.CanEditContent = true;
            }
            LoadPlainTextData(model);

            //contador para el paginador
            model.CountPager = string.Format("({0}/{1})", model.Document.FileAnnexes.OrderByDescending(x => x.DateCreated).ToList().IndexOf(model.Item) + 1,
                                             model.Document.Files.Count);

            LoadNextAndPreviousAnnex(model);

            return View("ViewPlainTextAnnex", model);
        }

        private void DetectPDFA(DocumentAnnexFormViewModel model)
        {
            try
            {
                var pdfPath = string.Format("{0}\\{1}", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, model.Item.Path);
                //Initialize a PdfDocument object
                var pdfDoc = new Spire.Pdf.PdfDocument();
                //Load the PDF file
                pdfDoc.LoadFromFile(pdfPath);

                var conformanceLevel = "";
                conformanceLevel = pdfDoc.Conformance.ToString();

                if (!conformanceLevel.IsNullOrEmpty() && conformanceLevel.ToLower() != "none")
                {
                    model.ConformanceInfo = conformanceLevel;
                }
                else
                {
                    //Get the XMP MetaData of the file
                    var pdfXmpData = pdfDoc.XmpMetaData;
                    //Get the XMP MetaData in XML format
                    var pdfXmlData = pdfXmpData.XmlData;
                    var conformanceTag = pdfXmlData.GetElementsByTagName("pdfaid:conformance");
                    if (conformanceTag != null && conformanceTag.Count > 0)
                    {
                        conformanceLevel = conformanceTag[0].InnerText;
                    }
                    if (!conformanceLevel.IsNullOrEmpty() && conformanceLevel.ToLower() != "none")
                    {
                        model.ConformanceInfo = conformanceLevel;
                    }
                }

                pdfDoc.Close();
            }
            catch (Exception)
            {
                model.ConformanceInfo = "";
            }
        }

        private void LoadNextAndPreviousAnnex(DocumentAnnexFormViewModel model)
        {
            var listAnnex = model.Document.FileAnnexes.OrderByDescending(x => x.DateCreated).ToList();
            var index = listAnnex.IndexOf(model.Item);
            if (listAnnex.ElementAtOrDefault(index + 1) != null)
            {
                model.NextAnnex = listAnnex[index + 1].Id;
            }

            if (listAnnex.ElementAtOrDefault(index - 1) != null)
            {
                model.PreviousAnnex = listAnnex[index - 1].Id;
            }
        }

        private void LoadPlainTextData(DocumentAnnexFormViewModel model)
        {
            var fileId = (model.Item != null) ? model.Item.Id : Guid.Empty;
            if (fileId != Guid.Empty)
            {
                var repository = RepositoryService.GetRepository("Document");
                if (repository != null)
                {
                    var file = ContentService.GetFile(fileId);
                    if (file.MimeType != null && file.MimeType.ToLower() == "text/plain" || file.MimeType.ToLower() == "text/xml" || file.MimeType.ToLower() == "application/xml" || file.MimeType.ToLower() == "text/html")
                    {
                        var content = repository.GetContent(file.Path);
                        if (content != null)
                        {
                            var reader = new StreamReader(content);
                            model.PlainTextViewAndEdit = reader.ReadToEnd();
                        }
                    }
                }

            }
        }
        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveUp(string id)
        {
            var model = new DocumentAnnexFormViewModel { Item = new File() };
            var arrayString = id.Split('/');

            string idFile = arrayString.First();
            int page = 0;
            int pageSize = 0;
            if (model.ListInfo == null)
            {
                string pagination = arrayString.Last();
                var arrayPagination = pagination.Split('-');
                int.TryParse(arrayPagination.First(), out page);
                int.TryParse(arrayPagination.Last(), out pageSize);
            }

            if (Guid.TryParse(idFile, out var dataId))
            {
                var item = ContentService.GetFile(dataId);
                var doc  = item.Parent as Document;
                var r = doc.FileAnnexes.FirstOrDefault(x => x.Position == item.Position - 1);
                var previus = r as File;

                if (previus == null)
                {
                    previus = doc.FileAnnexes.FirstOrDefault(x => x.Position <= item.Position) as File;
                }

                doc = DocumentService.GetDocument(doc.Id);
                model.Document = doc;

                if (previus != null)
                {
                    var pos = item.Position;
                    item.Position = previus.Position;
                    previus.Position = pos;
                    ContentService.SaveContent(item);
                    ContentService.SaveContent(previus);
                    CreateEventLog(doc, item, item.Position, pos);
                }
                else
                {
                    
                    item.Position = 1;
                    ContentService.SaveContent(item);
                    CreateEventLog(doc, item, item.Position, previus.Position);
                }

                model.Items = GetListInfo(doc.FileAnnexes, model, page, pageSize);
                //model.Items = doc.FileAnnexes.OrderBy("Position", false).ToList();
                if (model.Items != null)
                {
                    model.PagedItems = model.Items.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize);

                }

                TempData["success"] = this.Resource("Core, ModifiedOrder");
            }

            return View("Grid", model);
        }
        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveDown(string id)
        {
            var model = new DocumentAnnexFormViewModel { Item = new File() };
            var arrayString = id.Split('/');

            string idFile = arrayString.First();
            int page = 0;
            int pageSize = 0;
            if (model.ListInfo == null)
            {
                string pagination = arrayString.Last();
                var arrayPagination = pagination.Split('-');
                int.TryParse(arrayPagination.First(), out page);
                int.TryParse(arrayPagination.Last(), out pageSize);
            }

            if (Guid.TryParse(idFile, out var dataId))
            {
                var item = ContentService.GetFile(dataId);
                var doc = item.Parent as Document;
                var previus = doc.FileAnnexes.FirstOrDefault(x => x.Position == item.Position + 1) as File;
                if (previus == null)
                {
                    previus = doc.FileAnnexes.FirstOrDefault(x => x.Position > item.Position) as File;
                }

                if (previus != null)  
                {
                    var pos = item.Position;
                    item.Position = previus.Position ;
                    previus.Position = pos;
                    ContentService.SaveContent(item);
                    ContentService.SaveContent(previus);
                    CreateEventLog(doc, item, item.Position, pos);
                }
                else
                {

                    item.Position = 1;
                    ContentService.SaveContent(item);
                    CreateEventLog(doc, item, item.Position, previus.Position);
                }

                doc = DocumentService.GetDocument(doc.Id);
                model.Document = doc;
                model.Items = GetListInfo(doc.FileAnnexes, model, page, pageSize);
                // model.Items = doc.FileAnnexes.OrderBy("Position", false).ToList();
                if (model.Items != null)
                {
                    model.PagedItems = model.Items.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize);

                }

                TempData["success"] = this.Resource("Core, ModifiedOrder");
            }

            return View("Grid",model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveTop(string id)
        {
            var model = new DocumentAnnexFormViewModel { Item = new File() };
            var arrayString = id.Split('/');

            string idFile = arrayString.First();
            int page = 0;
            int pageSize = 0;
            if (model.ListInfo == null)
            {
                string pagination = arrayString.Last();
                var arrayPagination = pagination.Split('-');
                int.TryParse(arrayPagination.First(), out page);
                int.TryParse(arrayPagination.Last(), out pageSize);
            }

            if (Guid.TryParse(idFile, out var dataId))
            {
                var item = ContentService.GetFile(dataId);

                var oldPosition = item.Position;

                item.Position = 1;
                ContentService.SaveContent(item);
                var doc = item.Parent as Document;
                doc = DocumentService.GetDocument(doc.Id);
                // Actualizamos las posiciones de los campos de esa sección

                CreateEventLog(doc, item, item.Position, oldPosition);

                foreach (var data in doc.FileAnnexes)
                {
                    if (data != item && data.Position < oldPosition)
                    {
                        data.Position++;
                        ContentService.SaveContent(data);
                    }
                }

                model.Document = doc;
                model.Items = GetListInfo(doc.FileAnnexes, model, page, pageSize);
                //model.Items = doc.FileAnnexes.OrderBy("Position", false).ToList();
                if (model.Items != null)
                {
                    model.PagedItems = model.Items.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize);

                }

                TempData["success"] = this.Resource("Core, ModifiedOrder");
            }

            return View("Grid", model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult MoveBottom(string id)
        {
            var model = new DocumentAnnexFormViewModel { Item = new File() };
            var arrayString = id.Split('/');

            string idFile = arrayString.First();
            int page = 0;
            int pageSize = 0;
            if (model.ListInfo == null)
            {
                string pagination = arrayString.Last();
                var arrayPagination = pagination.Split('-');
                int.TryParse(arrayPagination.First(), out page);
                int.TryParse(arrayPagination.Last(), out pageSize);
            }

         
            if (Guid.TryParse(idFile, out var dataId))
            {
                var item = ContentService.GetFile(dataId);
                var doc = item.Parent as Document;
                doc = DocumentService.GetDocument(doc.Id);
                var lastItem = doc.FileAnnexes.OrderByDescending(x => x.Position).FirstOrDefault();
                var oldPosition = item.Position;
                item.Position = lastItem.Position;

                CreateEventLog(doc, item, lastItem.Position, oldPosition);
                // Actualizamos las posiciones de los campos de esa sección
                foreach (var data in doc.FileAnnexes.Where(x => x.Position > oldPosition))
                {
                    if (data != item)
                    {
                        data.Position--;
                        ContentService.SaveContent(data);
                    }
                }

                ContentService.SaveContent(item);

                model.Document = doc;
                model.Items = GetListInfo(doc.FileAnnexes, model, page, pageSize);
                //model.Items = doc.FileAnnexes.OrderBy("Position", false).ToList();
                if (model.Items != null)
                {
                    model.PagedItems = model.Items.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize);

                }

                TempData["success"] = this.Resource("Core, ModifiedOrder");
            }

            return View("Grid", model);
        }


        public IList<File> GetListInfo(IList<File> items, DocumentAnnexFormViewModel model, int page, int pageSize)
        {

            model.ListInfo = new ListInfo();
            int annexpage;
            var request = this.HttpContext.Request;
            model.ListInfo.Page = int.TryParse(request.QueryString["page"], out annexpage)
                                              ? annexpage
                                              : page == 0 ? 1 : page;
            model.ListInfo.PageSize = pageSize == 0 ? GlobalSettings.Current.PageSize : pageSize;
            model.ListInfo.SetDefaults("Position", false);
            var orderBy = this.ValueProvider.GetValue("OrderBy") != null ? this.ValueProvider.GetValue("OrderBy").AttemptedValue.Split(',') : null;
            if (orderBy != null && orderBy.Length == 2)
            {
                model.ListInfo.SortColumn = orderBy[0];
                model.ListInfo.SortAscending = orderBy[1].Equals("true");
            }
            return model.Items = items.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending).ToList();
        }

        public void CreateEventLog(Document doc, File file, int newPosition, int oldPosition)
        {
            string ip = "127.0.0.1";
            try
            {
                if (System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext != null)
                    ip = HttpContext.Request.UserHostAddress;
            }
            catch (Exception)
            {
                //Código para capturar excepción
            }

            string entityName = file.ToString();

            string username = "Web Service";
            if (HttpContext != null && HttpContext.User != null && !string.IsNullOrEmpty(HttpContext.User.Identity.Name))
            {
                username = HttpContext.User.Identity.Name;
            }

            var log = new EventLog
            {
                Action = EventAction.Update,
                Date = DateTime.Now.ToUniversalTime(),
                Ip = ip,
                Target = GetTargetByEntity(file),
                TargetName = entityName,
                TargetId = doc.Id,
                Module = "core",
                UserName = username,
                Description = GetReason(file),
                Parameters = new XmlData(string.Format("<data><item><name>Position</name><type>System.Int32</type><value>{0}</value><oldValue>{1}</oldValue><fieldId></fieldId></item></data>", newPosition, oldPosition))
                
            };

            EventLogRepository.SaveOrUpdate(log);
        }

        public static string GetTargetByEntity(object entity)
        {
            string assenblyQualifiedName = string.Empty;
            if (entity != null)
            {
                assenblyQualifiedName = GetTargetByType(entity.GetType());
            }
            return assenblyQualifiedName;
        }

        public static string GetTargetByType(Type type)
        {
            string assenblyQualifiedName = string.Empty;
            if (type != null)
            {
                assenblyQualifiedName = type.AssemblyQualifiedName;
                if (!string.IsNullOrEmpty(assenblyQualifiedName))
                {
                    string[] parts = assenblyQualifiedName.Split(',');
                    if (parts.Length > 1)
                    {
                        assenblyQualifiedName = string.Format("{0}, {1}", parts[0], parts[1]);
                    }
                }
            }
            return assenblyQualifiedName;
        }

        private static string GetReason(object entity)
        {
            IAuditable auditable = entity as IAuditable;
            if (entity is ContentPermission)
            {
                return "[Related role: " + ((ContentPermission)entity).Role.Id + "] " + (!string.IsNullOrEmpty(auditable.Reason) ? auditable.Reason : "");
            }

            if (entity is Adapting.Core.Contents.File)
            {
                Adapting.Core.Contents.File ent = (Adapting.Core.Contents.File)entity;
                return "[Size: " + ParseSize(ent.Size) + " - Path: " + (ent.Path.LastIndexOf("\\") > 0 ? ent.Path.Remove(ent.Path.LastIndexOf("\\")) : "") + "] " + (!string.IsNullOrEmpty(auditable.Reason) ? auditable.Reason : "");
            }

            if (auditable == null) return string.Empty;

            if (!string.IsNullOrWhiteSpace(auditable.Reason) && auditable.Reason.ToLower().StartsWith("w_"))
            {
                return auditable.Reason.Substring(2);
            }
            return auditable.Reason;
        }

        private static string ParseSize(long data)
        {
            if ((data > 1024) && (data < 1048576))
            {
                return (data / 1024) + " kB";
            }

            if ((data > 1048576) && (data < 1073741824))
            {
                return ((data / 1024) / 1024) + " MB";
            }

            if (data > 1073741824)
            {
                return (((data / 1024) / 1024) / 1024) + " Gb";
            }
            return data + " b";
        }
    }
}
