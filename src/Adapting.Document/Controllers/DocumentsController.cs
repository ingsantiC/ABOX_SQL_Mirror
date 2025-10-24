using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using System.Web;
using Adapting.Common.NH;
using Adapting.Document.Utils;
using Adapting.Network.Utils;
using Adapting.Network.Web.Helpers;
using FluentNHibernate.Conventions;
using FluentNHibernate.Utils;
using iTextSharp.text.pdf;
using NHibernate.Criterion;
using Org.BouncyCastle.Crypto.Engines;
using ServiceStack;

namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Interfaces;
    using Core.Portal;
    using Core.Web.Events;
    using Common.Util;
    using Common.Attributes;
    using Common.Culture;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Messaging;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Tasks;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Attributes;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Core.Workflow;
    using Domain;
    using Helpers;
    using Models;
    using MvcContrib.Pagination;
    using NHibernate;
    using Network;
    using Network.Controllers;
    using Network.Domain.Messaging;
    using Microsoft.Practices.ServiceLocation;
    using Network.Models.Portal;
    using Network.Services.PdfGenerators;
    using Network.Web.Models.Contents;
    using Services;
    using Services.PdfGenerators;
    using File = Core.Contents.File;
    using Adapting.Core.Metadata;
    using Syncfusion.Pdf;
    using Syncfusion.Pdf.Parsing;
    using Syncfusion.Pdf.Graphics;
    using Spire.Pdf.Fields;
    using Syncfusion.OCRProcessor;
    using Adapting.Document.Metadata;
    using Adapting.Common.Data;
    using NHibernate.Burrow;
    using Adapting.Common.Providers;
    using Adapting.Core.Data;

    [Area("Document")]
    [ManagesEntity("Document")]
    public class DocumentsController : CommonController<Document, Guid, DocumentListViewModel, DocumentFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }

        public IContentService ContentService { get; set; }

        public IUserService UserService { get; set; }

        public IAuditService AuditService { get; set; }

        public ISiteService SiteService { get; set; }

        public IRepositoryService RepositoryService { get; set; }

        public IContentService ContentsService { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        public IDocumentSettings DocumentSettings { get; set; }

        public IMessagingService MessagingService { get; set; }

        public IConfigurationService ConfigurationService { get; set; }

        public ISessionContainer SessionContainer { get; set; }

        public IPersistentUtil PersistentUtil { get; set; }

        public IFolderService FolderService { get; set; }

        public ITrdVersionService TrdVersionService { get; set; }

        private IContentRepository<Document> _DocumentRepository;
        private IContentRepository<Document> DocumentRepository
        {
            get { return this._DocumentRepository ?? (this._DocumentRepository = ServiceLocator.Current.GetInstance<IContentRepository<Document>>()); }
        }

        [RequiresPermission("ViewArchived")]
        public virtual ActionResult ViewArchived()
        {
            return null;
        }

        [RequiresPermission("View")]
        [CheckRequiresPermissionAttribute]
        [IsVisible]
        [AcceptVerbs("GET", "POST")]
        public ActionResult RenderList(ListInfo listInfo)
        {
            var model = new RenderListViewModel<Document>
            {
                ListInfo = listInfo,
                QueryItems = this.DocumentService.FindAllAllowedDocuments(this.User, "View"),
                Filter = this.BindFilter(),
                BaseUrl = BaseUrlHelper.GetBaseUrl(HttpContext),
                User = HttpContext.User,
                PageInfo = new PageInfo { Title = this.Resource("Core, Documents") }
            };


            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            model.ListInfo.SetDefaults("DateCreated", true);

            model.PagedItems = OrderAndPaginationQueryOver(model.QueryItems, model.ListInfo);

            model.List = DocumentService.RenderListDocument(model, this);

            return View("RenderList", model);
        }

        [RequiresPermission("View")]
        [CheckRequiresPermissionAttribute]
        [IsVisible]
        public ActionResult Render(RenderViewModel model)
        {
            model.RenderedItem = model.Id == Guid.Empty ? this.DocumentService.GetDocument(model.Code) : this.DocumentService.GetDocument(model.Id);

            if (model.RenderedItem == null)
            {
                throw new ResourceNotFoundException(typeof(Document), model.Id);
            }

            var document = model.RenderedItem as Document;

            this.CheckPermission(document, ContentPermissionType.View);

            model.Body = DocumentService.RenderDocument(document, BaseUrlHelper.GetBaseUrl(HttpContext), this, this.User);

            model.PageInfo = new PageInfo { Title = document.Title.SingleString };

            // Actualizamos estadï¿½sticas
            AuditService.SaveOrUpdateStaticContentStatistic(model.RenderedItem,
                                                            HttpContext.User.Identity.IsAuthenticated
                                                                ? this.User.Identity.Name
                                                                : "Anonymous");


            return View("Render", model);
        }

        [RequiresPermission("")]
        public ActionResult RenderAnonymus(RenderViewModel model)
        {
            model.RenderedItem = model.Id == Guid.Empty ? this.DocumentService.GetDocument(model.Code) : this.DocumentService.GetDocument(model.Id);

            if (model.RenderedItem == null)
            {
                throw new ResourceNotFoundException(typeof(Document), model.Id);
            }

            var document = model.RenderedItem as Document;

            model.Body = DocumentService.RenderDocument(document, BaseUrlHelper.GetBaseUrl(HttpContext), this);

            model.PageInfo = new PageInfo { Title = document.Title.SingleString };

            // Actualizamos estadï¿½sticas
            AuditService.SaveOrUpdateStaticContentStatistic(model.RenderedItem,
                                                            HttpContext.User.Identity.IsAuthenticated
                                                                ? this.User.Identity.Name
                                                                : "Anonymous");
            return View("RenderWithoutUser", model);
        }

        [IsVisible]
        [AcceptVerbs("GET")]
        [RequiresPermission("New")]
        public virtual ActionResult New_Step1()
        {
            var model = new DocumentFormViewModel { Item = new Document() };

            LoadUploadFileFormModel(model);

            LoadBasicModelData(model);

            // Comprobamos paremiso para crear documento dentro del contenido padre (tengo que poder editar el padre)
            if (model.Item.Parent != null &&
                (!AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, model.Item.Parent)
                || !AuthorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.User, model.Item.Parent)))
            {
                throw new AuthorizationException(this.Resource("Core, ParentTotalControlPermissionRequired"));
            }

            var holder = ValueProvider.GetValue("holder");

            if (holder != null)
            {
                var b = false;
                if (bool.TryParse(holder.AttemptedValue, out b))
                {
                    model.Holder = b;

                    if (b)
                    {
                        model.CaseFolderId = Guid.Parse(ValueProvider.GetValue("caseFolderId").AttemptedValue);
                        model.CaseFolderElementId = int.Parse(ValueProvider.GetValue("caseFolderHolderId").AttemptedValue);
                    }
                }
            }

            var documentType = ValueProvider.GetValue("type");
            var type = string.Empty;

            if (documentType != null)
            {
                type = documentType.AttemptedValue;
            }

            var formNew = ValueProvider.GetValue("formNew");

            if (formNew != null)
            {
                bool isFormNew;
                bool.TryParse(formNew.AttemptedValue, out isFormNew);
                model.IsFormNew = isFormNew;
            }

            var itemId = ValueProvider.GetValue("itemId");
            var documentId = itemId != null ? itemId.AttemptedValue : string.Empty;

            model.SiteViews = PreviewActionExtensions.GetAllowSiteViews(this.HttpContext.User.Identity.Name, "News", "WebPages", model.Item);

            model.PageInfo = GetPageInfo(model);

            if (!string.IsNullOrEmpty(type))
            {
                model.FileTempId = new Guid(documentId);

                var file = ContentService.GetFile(model.FileTempId);

                if (file != null)
                {


                    model.Item.MainFile = file;


                    model.UploadFileForm = new UploadFileFormViewModel
                    {
                        FileTempId = model.FileTempId,
                        File = file,
                        FileName = file.Name
                    };
                }

                if (model.IsNew())
                {
                    model.InitialStates = GetInitialDocumentStates(model.Item);
                }

                model.Cultures = GlobalSettings.Current.AvailableCultures;

                model.RigthTabsActions = GetFormRightTabs(model);

                model.Item.Code = DocumentService.GenerateDocumentCode(model.Item.EntityType, model.Item.Folder);

                model.Item.Author = HttpContext.User.Identity.Name;

                model.IsCodeEditable = DocumentService.IsCodeEditable();

                return View("Edit", model);
            }

            //Info para subir el archivo
            model.UploadFileForm = model.UploadFileForm ?? new UploadFileFormViewModel();
            model.UploadFileForm.MaxFileSize = GlobalSettings.Current.MaxFileSize;
            model.UploadFileForm.SupportedExtensions = DocumentSettings.SupportedDocumentExtensions.Select(x => "." + x).ToString(",");

            return View("New_Step1", model);
        }

        private void LoadBasicModelData(DocumentFormViewModel model)
        {
            model.FolderHierarchy = (model.Item.Parent).CalculateAllParents().Reverse().ToList().ToStringList(x => x.Name, "/");

            var documentTypeId = this.ValueProvider.GetValue("hDocumentTypeId");

            // Cargamos tipo
            if (documentTypeId != null)
            {
                model.Item.EntityType = documentTypeId.AttemptedValue.IsGuid() ? this.DocumentService.GetDocumentType(new Guid(documentTypeId.AttemptedValue)) : this.DocumentService.GetDocumentType(documentTypeId.AttemptedValue);
            }
            else
            {
                model.Item.EntityType = DocumentService.GetDocumentType(DocumentType.RootCode);
            }

            if (model.Item.EntityType == null)
            {
                model.Item.EntityType = DocumentService.GetDocumentType(DocumentType.RootCode);
            }

            //isDocumentTypeFixed
            var isDocumentTypeFixedRaw = ValueProvider.GetValue("isDocumentTypeFixed");

            if (isDocumentTypeFixedRaw != null)
            {
                bool isDocumentTypeFixed;
                bool.TryParse(isDocumentTypeFixedRaw.AttemptedValue, out isDocumentTypeFixed);
                model.IsDocumentTypeFixed = isDocumentTypeFixed;
            }

            var folderId = ValueProvider.GetValue("folder");

            // Cargamos carpeta
            if (folderId != null && folderId.AttemptedValue.IsGuid())
            {
                model.Item.Folder = DocumentService.GetFolder(new Guid(folderId.AttemptedValue));
                model.CustomFolder = true;
            }
            else
            {
                if (model.Item.EntityType != null && ((DocumentType)model.Item.EntityType).DefaultFolder != null)
                {
                    model.Item.Folder = ((DocumentType)model.Item.EntityType).DefaultFolder;
                }
                else
                {
                    model.Item.Folder = DocumentService.GetFolder(Folder.RootCode);
                }
            }
        }

        private void LoadUploadFileFormModel(DocumentFormViewModel model)
        {
            model.UploadFileForm = new UploadFileFormViewModel();

            if (model.Item != null)
            {
                model.UploadFileForm.File = model.Item.MainFile;
            }

            if (DocumentSettings.SupportedDocumentExtensions != null)
            {
                model.UploadFileForm.SupportedExtensions = String.Join(", ", DocumentSettings.SupportedDocumentExtensions);
            }

            if (!string.IsNullOrEmpty(model.FileTempName))
            {
                if (model.FileTempName.IndexOf(".") > 0)
                {
                    model.UploadFileForm.FileName = model.FileTempName.Substring(0, model.FileTempName.IndexOf("."));
                }

            }

            model.UploadFileForm.MaxFileSize = GlobalSettings.Current.MaxFileSize;

        }

        [RequiresPermission("View")]
        public ActionResult GetSimpleDocument(string code)
        {
            object result = "";
            Document document;
            if (!string.IsNullOrEmpty(code))
            {
                document = DocumentService.GetDocument(code);
                if (document != null)
                {
                    result = new { id = document.Id, code = document.Code, name = document.Name };
                }
            }

            return Json(result);
        }

        [RequiresPermission("")]
        public JsonResult GetDocumentsForPopup(string nameCodeDoc, string folderCode)
        {
            var result = new List<object>();
            if (!string.IsNullOrEmpty(folderCode))
            {
                Folder folder = null;
                Guid guid;
                if (Guid.TryParse(folderCode, out guid))
                {
                    folder = DocumentService.GetFolder(guid);
                }
                if (folder != null)
                {
                    List<Document> listDocuments = folder.AllChildren.OfType<Document>().ToList();
                    if (listDocuments.Any())
                    {
                        foreach (var document in listDocuments.Where(x => RemoveDiacritics(x.Code.ToLower()).Contains(RemoveDiacritics(nameCodeDoc.ToLower())) ||
                            RemoveDiacritics(x.Name.ToLower()).Contains(RemoveDiacritics(nameCodeDoc.ToLower()))))
                        {
                            if (AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), HttpContext.User, document))
                            {
                                result.Add(new { id = document.Id, code = document.Code, name = document.Name });
                            }
                        }
                    }
                }

            }
            if (!result.Any())
            {
                var doc = DocumentService.GetDocument(nameCodeDoc);
                if (doc != null)
                {
                    if (AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), HttpContext.User, doc))
                    {
                        result.Add(new { id = doc.Id, code = doc.Code, name = doc.Name });
                    }
                }
            }

            return Json(result);
        }


        static string RemoveDiacritics(string text)
        {
            string formD = text.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();

            foreach (char ch in formD)
            {
                UnicodeCategory uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(ch);
                }
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        [RequiresPermission("Edit")]
        public ActionResult ChangeCode(Guid folderId, Guid entityTypeId)
        {
            var folder = DocumentService.GetFolder(folderId);

            var entityType = DocumentService.GetDocumentType(entityTypeId);

            var code = DocumentService.GenerateDocumentCode(entityType, folder);
       

            return Json(code);
        }
        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult GetCode(string folderCode, string entityTypeCode, string classCode, string Mode = null)
        {
            var folder = DocumentService.GetFolder(folderCode);
            var entities = DocumentService.GetDocumentType(entityTypeCode);
            var clase = Guid.TryParse(classCode, out Guid CodeClass) ? DocumentService.GetClass(CodeClass) : DocumentService.GetClass(entities.Class?.Code);
            
            if (clase == null)
            {
                if(!string.IsNullOrEmpty(Mode))
                {
                    DocumentRegistryMode mode;
                    switch (Mode.ToLower())
                    {
                        case "normal":
                            mode = DocumentRegistryMode.Normal;
                            break;
                        case "in":
                            mode = DocumentRegistryMode.In;
                            break;
                        case "out":
                            mode = DocumentRegistryMode.Out;
                            break;
                        default:
                            mode = DocumentRegistryMode.Normal;
                            break;
                    }

                    var code = DocumentService.GenerateDocumentCode(entities, folder, mode);
                    return Json(code);

                }
                else
                {
                    var code = DocumentService.GenerateDocumentCode(entities, folder);
                    return Json(code);
                }
                
            }
            else
            {
                DocumentRegistryMode mode;
                switch (clase.Mode.ToLower())
                {
                    case "normal":
                        mode = DocumentRegistryMode.Normal;
                        break;
                    case "in":
                        mode = DocumentRegistryMode.In;
                        break;
                    case "out":
                        mode = DocumentRegistryMode.Out;
                        break;
                    default:
                        mode = DocumentRegistryMode.Normal;
                        break;
                }
                var code = DocumentService.GenerateDocumentCode(entities, folder, mode, false, false, clase);
                return Json(code);
            }
        }


        [RequiresPermission("View")]
        public ActionResult ExistDocument(string documentCode)
        {
            if (!String.IsNullOrWhiteSpace(documentCode))
            {
                return Json(DocumentService.ExistDocument(documentCode));
            }
            return Json(false);
        }

        [RequiresPermission("New")]
        [ActionName("New_Step1"), AcceptVerbs("POST")]
        public virtual ActionResult New_Step1(FormCollection form)
        {
            Form = form;

            var model = new DocumentFormViewModel();

            model = BindModelStep1(model);

            ValidateDocumentStep1(model);

            if (ModelState.IsValid)
            {
                model.FolderHierarchy = (model.Item.Parent).CalculateAllParents().Reverse().ToList().ToStringList(x => x.Name, "/");

                model.Item.Code = DocumentService.GenerateDocumentCode(model.Item.EntityType, model.Item.Folder);

                model.Item.Author = HttpContext.User.Identity.Name;

                model.PageInfo = new PageInfo
                {
                    Title = this.Resource("Core, Step", "2", "2")
                    //Header = "HomeDocument"
                };

                model.InitialStates = GetInitialDocumentStates(model.Item);

                model.Cultures = GlobalSettings.Current.AvailableCultures;

                model.AvailableLanguages = GetAvailableLanguages(model.Item.Language);

                model.IsCodeEditable = DocumentService.IsCodeEditable();

                model.SiteViews = PreviewActionExtensions.GetAllowSiteViews(this.HttpContext.User.Identity.Name, "News", "WebPages", model.Item);

                if (model.SiteView != null && model.Item != null)
                {
                    model.SiteViewUrl = PreviewActionExtensions.GetRenderUrlFromSite(model.SiteView,
                                                                                     this.HttpContext.User.Identity.Name,
                                                                                     model.Item, "Document", "Documents", false);
                }

                return View("Edit", model);
            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");

            LoadUploadFileFormModel(model);

            model.PageInfo = new PageInfo { Title = this.Resource("Core, Step", "1", "2") };

            return View("New_Step1", model);
        }

        [IsVisible]
        [AcceptVerbs("GET", "POST")]
        [RequiresPermission("New")]
        public virtual ActionResult QuickNew(DocumentFormViewModel model)
        { 
            model.PageInfo = new PageInfo
            {
                Title = this.Resource("Document, QuickNew")
            };

            var result = ValueProvider.GetValue("hDocumentTypeId");

            // Cargamos tipo)
            if (result != null)
            {
                model.Item.EntityType = result.AttemptedValue.IsGuid() ? DocumentService.GetDocumentType(new Guid(result.AttemptedValue)) : DocumentService.GetDocumentType(result.AttemptedValue);
            }
            else
            {
                model.Item.EntityType = DocumentService.GetDocumentType(DocumentType.RootCode);
            }

            if (model.Item.EntityType == null)
            {
                model.Item.EntityType = DocumentService.GetDocumentType(DocumentType.RootCode);
            }

            var hFolderId = ValueProvider.GetValue("hFolderId");

            if (hFolderId != null)
            {
                model.Item.Folder = hFolderId.AttemptedValue.IsGuid()
                                        ? DocumentService.GetFolder(new Guid(hFolderId.AttemptedValue))
                                        : DocumentService.GetFolder(hFolderId.AttemptedValue);
                model.IsFolderDefined = true;
            }

            //isDocumentTypeFixed
            var isDocumentTypeFixedRaw = ValueProvider.GetValue("isDocumentTypeFixed");

            if (isDocumentTypeFixedRaw != null)
            {
                bool isDocumentTypeFixed;
                bool.TryParse(isDocumentTypeFixedRaw.AttemptedValue, out isDocumentTypeFixed);
                model.IsDocumentTypeFixed = isDocumentTypeFixed;
            }
            model.Item.Title = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, DocumentSettings.SuggestTittle ? model.Item.EntityType.Name.ToString() : (model.Item.Title != null ? model.Item.Title.SingleString : string.Empty));
            
            model.IsCodeEditable = DocumentService.IsCodeEditable();
            
            if(model.IsCodeEditable)
            {
                model.Item.Code = DocumentService.GenerateDocumentCode(model.Item.EntityType, model.Item.Folder, model.Item.Mode, false, false);
            }
            else
            {
                model.Item.Code = this.Resource("Messages, PendingToAssign");
            }

            //Info para subir el archivo
            model.UploadFileForm = model.UploadFileForm ?? new UploadFileFormViewModel();
            model.UploadFileForm.MaxFileSize = GlobalSettings.Current.MaxFileSize;
            model.UploadFileForm.SupportedExtensions = DocumentSettings.SupportedDocumentExtensions.Select(x => "." + x).ToString(",");

            return View("QuickNew", model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("New")]
        public virtual ActionResult QuickSave(DocumentFormViewModel model)
        {
            //SaveTempFile(model);

            if (model?.Item?.MainFile != null && string.IsNullOrEmpty(model?.Item?.MainFile.AuthorName))
            {
                model.Item.MainFile.AuthorName = HttpContext.User.Identity.Name;
            }

            if (!string.IsNullOrEmpty(model.GoUrl))
            {
                model.ActionToRedirect = System.Web.HttpUtility.UrlDecode(model.GoUrl);
            }            
            //Info para subir el archivo
            model.UploadFileForm = model.UploadFileForm ?? new UploadFileFormViewModel();
            if (model.UploadFileForm.MaxFileSize == 0) model.UploadFileForm.MaxFileSize = GlobalSettings.Current.MaxFileSize;
            if (model.UploadFileForm.SupportedExtensions == null) model.UploadFileForm.SupportedExtensions = DocumentSettings.SupportedDocumentExtensions.Select(x => "." + x).ToString(",");

            return Save(model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("New")]
        public virtual ActionResult QuickSaveMultiple(DocumentFormViewModel model)
        {
            var mensaje = new List<string>();
            var error = false;
            if (model.QuantityToCreate < 1)
            {
                model.QuantityToCreate = 1;
            }
            if (!DocumentService.IsGreaterThanLimit(model.QuantityToCreate))
            {
                var item = (Document)model.Item.Clone();
               
                var listFieldValues = new List<FieldValue>();
                foreach (var fv in model.Item.FieldValues)
                {
                    listFieldValues.Add((FieldValue)fv.Clone());
                }
                ActionResult lastActionResult = null;
                mensaje.Add(string.Format("<p>{2} - Iniciando documento {0}/{1}</p> ", model.CountToCreate, model.QuantityToCreate, DateTime.Now.ToLocalTime()));
                model.Item = (Document)item.Clone();
                model.Item.Title.AddValue(model.Item.Title.DefaultLanguage, string.Format("{0}-{1}/{2}", model.Item.Title.SingleString, model.CountToCreate, model.QuantityToCreate));
                model.Item.VersionSerieId = Guid.NewGuid();
                mensaje.Add(string.Format("<p>{0} - Actualizando metadatos</p> ", DateTime.Now.ToLocalTime()));
                foreach (var fv in listFieldValues)
                {
                    model.Item.FieldValues.Add((FieldValue)fv.Clone());
                }
                mensaje.Add(string.Format("<p>{2} - Guardando documento {0}/{1} </p> ", model.CountToCreate, model.QuantityToCreate, DateTime.Now.ToLocalTime()));
                lastActionResult = Save(model);

                if (TempData[MessageType.Error] is string &&
                !string.IsNullOrWhiteSpace(TempData[MessageType.Error].ToString()))
                {
                    mensaje.Add(string.Format("<p>{1} - Error {0} </p>", TempData[MessageType.Error].ToString(), DateTime.Now.ToLocalTime()));
                    model.Item = (Document)item.Clone();
                    error = true;
                    //  break;
                }
                else
                {
                    TempData.Clear();
                    TempData[MessageType.Success] = string.Format("Documento {0} creado.", model.Item.Code);
                    mensaje.Add(string.Format("<p>{0} - {1}</p>", DateTime.Now.ToLocalTime(), TempData[MessageType.Success].ToString()));
                }
                
            }
            else
            {
                mensaje.Add(string.Format("{0}", this.Resource("Messages, CreateMultiLimit")));
                error = true;

            }          
            var htmlMessage = string.Join("", mensaje);
            if (!error)
            {
                var result = new
                {
                    total = model.QuantityToCreate,
                    initial = model.CountToCreate + 1,
                    final = (model.QuantityToCreate == model.CountToCreate),
                    mensaje = htmlMessage,
                    folder = model.Item.Folder.Code


                };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var result = new
                {
                    total = model.QuantityToCreate,
                    initial = model.CountToCreate + 1,
                    final = true,
                    mensaje = htmlMessage,
                    folder = "error"

                };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("New")]
        public virtual JsonResult QuickSaveDragAndDrop(DocumentFormViewModel model)
        {
            if (HttpContext.Request.Files.Count > 0)
            {
                string codeResult;
                var result = QuickDragAndDrop(model, HttpContext.Request.Files[0], out codeResult);
                return Json(new { error = !result, reason = codeResult });
            }
            return Json(new { error = true, reason = "No se encuentra el fichero" });
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("New")]
        public virtual JsonResult QuickSaveDragAndDropMultiple(DocumentFormViewModel model)
        {
            try
            {
                string errorsMessage = "Los siguientes documentos no se han podido crear:<br>";
                var item = (Document)model.Item.Clone();

                //Se busca el modo y tipo documental por defecto
                if (item.Folder != null)
                {
                    var findDocType = true;
                    var findMode = true;
                    var folderToFind = (StaticContent)item.Parent;

                    // Modo de alta del documento
                    if (!DocumentSettings.IsDocumentRegistryEnabled)
                    {
                        item.Mode = DocumentRegistryMode.Normal;
                        findMode = false;
                    }

                    while (findDocType || findMode)
                    {
                        //Se busca el tipo documental por defecto en la carpeta
                        if (findDocType)
                        {
                            var fvDocType = CustomFieldService.GetFieldValueContent(folderToFind,
                                Folder.DefaultDocumentTypeMetadataCode);
                            if (fvDocType != null && !string.IsNullOrWhiteSpace(fvDocType.Value))
                            {
                                var dt = DocumentService.GetDocumentType(fvDocType.Value);
                                if (dt != null)
                                {
                                    item.EntityType = dt;
                                    findDocType = false;
                                }
                            }
                        }

                        //Se busca el modo por defecto en la carpeta
                        if (findMode)
                        {
                            var fvMode = CustomFieldService.GetFieldValueContent(folderToFind,
                                Folder.DefaultDocumentModeMetadataCode);
                            if (fvMode != null && !string.IsNullOrWhiteSpace(fvMode.Value))
                            {
                                int idListElement;
                                if (int.TryParse(fvMode.Value, out idListElement))
                                {
                                    var listElementMode = CustomFieldService.GetListElement(idListElement);
                                    if (listElementMode != null)
                                    {
                                        try
                                        {
                                            var mode =
                                                (DocumentRegistryMode)
                                                    Enum.Parse(typeof(DocumentRegistryMode), listElementMode.Value.SingleString.First().ToString().ToUpper() + listElementMode.Value.SingleString.Substring(1).ToLower());
                                            item.Mode = mode;
                                            findMode = false;

                                        }
                                        catch (Exception)
                                        {
                                            // ignored
                                        }
                                    }
                                }
                            }
                        }

                        //Se busca si el metadato esta inicializado en alguno de sus padres.
                        if (findDocType || findMode)
                        {
                            if (folderToFind.Parent != null)
                            {
                                folderToFind = (StaticContent)folderToFind.Parent;
                            }
                            else
                            {
                                findDocType = false;
                                findMode = false;
                            }
                        }
                    }
                }

                var createdDocs = 0;
                var error = false;
                if (HttpContext.Request.Files.Count > 0)
                {
                    foreach (string fileName in HttpContext.Request.Files)
                    {
                        HttpPostedFileBase requestFile = Request.Files[fileName];
                        string message;
                        model.Item = (Document)item.Clone();
                        model.Item.VersionSerieId = Guid.NewGuid();

                        var result = QuickDragAndDrop(model, requestFile, out message);
                        if (!result)
                        {
                            error = true;
                            errorsMessage += "<br><b>" + requestFile.FileName + ":</b> " + message;
                        }
                        else
                        {
                            createdDocs++;
                        }
                    }
                }
                var m = "";
                if (error)
                {
                    TempData.Clear();
                    TempData[MessageType.Warning] = string.Format("{0} Documentos creados. {1} ", createdDocs,
                        errorsMessage);
                    m = string.Format("{0} Documentos creados. {1} ", createdDocs, errorsMessage);
                }
                else
                {
                    TempData.Clear();
                    TempData[MessageType.Success] = string.Format("{0} Documentos creados.", createdDocs);
                    m = string.Format("{0} Documentos creados.", createdDocs);
                }

                var action = item.Folder as CaseFolder != null ? "CaseFolderExplore" : "Explore";

                var url = Url.Action(action, "Browser", new { Id = item.Folder.Id });

                return Json(new { error, reason = m, url });
            }
            catch (Exception e)
            {
                return Json(new { error = true, reason = e.Message });
            }
        }

        private bool QuickDragAndDrop(DocumentFormViewModel model, HttpPostedFileBase requestFile, out string code)
        {
            try
            {
                model.FromDragAndDrop = true;

                if (requestFile != null)
                {
                    var tempfile = ContentService.UploadFileToTempRepository(requestFile);

                    if (tempfile != null)
                    {
                        //SaveTempFile(model);
                        if (!string.IsNullOrEmpty(model.GoUrl))
                        {
                            model.ActionToRedirect = System.Web.HttpUtility.UrlDecode(model.GoUrl);
                        }

                        //Guardando el file en el modelo
                        model.FileTempId = tempfile.Id;
                        model.UploadFileForm = new UploadFileFormViewModel
                        {
                            File = tempfile,
                            FileName = tempfile.Name
                        };

                        model.Item.MainFile = tempfile;

                        if (model.Item.MainFile != null)
                        {
                            model.Item.MainFile.NumberOfPages = DocumentService.GetNumberOfPagesOfAnnex(model.Item.MainFile);
                        }
                        //Para que no se validen metadatos obligatorios.
                        model.NotValidateCompulsoryMetadatas = true;

                        if (string.IsNullOrEmpty(model.Item.Title.SingleString))
                        {
                            model.Item.Title.AddValue(model.Item.Title.DefaultLanguage, tempfile.Name);
                        }
                        if (model.Item.EntityType.Class != null && model.Item.EntityType.Class.Id != Guid.Empty)
                        {
                            switch (model.Item.EntityType.Class.Mode.ToLower())
                            {
                                case "normal":
                                    model.Item.Mode = DocumentRegistryMode.Normal;
                                    break;
                                case "in":
                                    model.Item.Mode = DocumentRegistryMode.In;
                                    break;
                                case "out":
                                    model.Item.Mode = DocumentRegistryMode.Out;
                                    break;
                                default:
                                    model.Item.Mode = DocumentRegistryMode.Normal;
                                    break;
                            }
                            model.Item.Class = model.Item.EntityType.Class;
                        }

                        if (IsRoleLockerdByClass(model.Item.Class != null ? model.Item.Class.Code : ""))
                        {
                            code = "Usted no puede crear documentos con la clase: " + model.Item.Class.Name.ToString();
                            return false;
                        }
                        Save(model);
                        if (TempData[MessageType.Error] is string &&
                            !string.IsNullOrWhiteSpace(TempData[MessageType.Error].ToString()))
                        {
                            if (TempData[MessageType.Error].ToString() == this.Resource("Messages, WrongDatas"))
                            {
                                var error = "";
                                var mErrores = ModelState.Values.Where(x => x.Errors.Count > 0);
                                foreach (var mError in mErrores)
                                {
                                    foreach (var menErrors in mError.Errors)
                                    {
                                        error += " " + menErrors.ErrorMessage;
                                    }
                                    mError.Errors.Clear();
                                }
                                code = error;
                            }
                            else
                            {
                                code = TempData[MessageType.Error].ToString();
                            }

                            TempData.Remove(MessageType.Error);
                            return false;
                        }
                        code = model.Item.Code;
                        return true;
                    }
                }
                code = "No se encuentra el fichero";
                return false;
            }
            catch (Exception e)
            {
                code = e.Message;
                return false;
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public virtual JsonResult AttachFileDragAndDrop(string id)
        {
            try
            {
                Document document;
                Guid docId;
                if (Guid.TryParse(id, out docId))
                {
                    document = DocumentService.GetDocument(docId);
                }
                else
                {
                    document = DocumentService.GetDocument(id);
                }

                var globalError = false;
                var globalMessage = "";
                if (document != null)
                {
                    if (AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, document))
                    {
                        if (!document.IsLocked)
                        {
                            if (!document.IsRecord)
                            {
                                if (document.IsDraft)
                                {
                                    if (!document.IsRemoved)
                                    {
                                        if (!document.IsArchived)
                                        {
                                            if (HttpContext.Request.Files.Count > 0)
                                            {
                                                var requestFile = HttpContext.Request.Files[0];
                                                var tempfile = ContentService.UploadFileToTempRepository(requestFile);
                                                if (tempfile != null)
                                                {
                                                    var model = new DocumentFormViewModel()
                                                    {
                                                        Item = document,
                                                        FileTempId = tempfile.Id,
                                                        FileTempName = tempfile.Name
                                                    };

                                                    document.MainFile = MoveTempFile(model, document);
                                                    if (document.MainFile != null)
                                                    {
                                                        document.AddChildren(document.MainFile);
                                                        DocumentService.CountPagesAnnexe(document);
                                                        var documentType = document.EntityType as DocumentType;
                                                        if (documentType.Record)
                                                        {
                                                            DocumentService.DocumentToRecord(document);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        globalError = true;
                                                        globalMessage = "No puede realizar la acción: Error en el repositorio.";
                                                    }
                                                }
                                                else
                                                {
                                                    globalError = true;
                                                    globalMessage =
                                                        "No puede realizar la acción: No se encuentra el fichero.";
                                                }
                                            }
                                            else
                                            {
                                                globalError = true;
                                                globalMessage =
                                                    "No puede realizar la acción: No se encuentra el fichero.";
                                            }
                                        }
                                        else
                                        {
                                            globalError = true;
                                            globalMessage = "No puede realizar la acción: El documento esta archivado.";
                                        }
                                    }
                                    else
                                    {
                                        globalError = true;
                                        globalMessage = "No puede realizar la acción: El documento esta en papelera.";
                                    }
                                }
                                else
                                {
                                    globalError = true;
                                    globalMessage = "No puede realizar la acción: El documento debe ser borrador.";
                                }
                            }
                            else
                            {
                                globalError = true;
                                globalMessage = "No puede realizar la acción: El documento es record.";
                            }
                        }
                        else
                        {
                            globalError = true;
                            globalMessage = "No puede realizar la acción: El documento esta bloqueado.";
                        }
                    }
                    else
                    {
                        globalError = true;
                        globalMessage = "No puede realizar la acción: No tiene permiso sobre este contenido.";
                    }
                }
                else
                {
                    globalError = true;
                    globalMessage = "Contenido no encontrado.";
                }
                return Json(new { error = globalError, reason = globalMessage });
            }
            catch (Exception e)
            {
                return Json(new { error = true, reason = e.Message });
            }
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("Move")]
        public virtual JsonResult MoveToHolder(string documentId, string caseFolderId, string holderId)
        {
            try
            {
                Guid docId;
                Guid cfId;
                int cfhId;

                Document doc;
                if (!string.IsNullOrEmpty(documentId) && Guid.TryParse(documentId, out docId))
                {
                    doc = DocumentService.GetDocument(docId);
                }
                else
                {
                    throw new Exception("Documento no seleccionado");
                }

                CaseFolder cf;
                if (!string.IsNullOrEmpty(caseFolderId) && Guid.TryParse(caseFolderId, out cfId))
                {
                    cf = DocumentService.GetCaseFolder(cfId);
                }
                else
                {
                    throw new Exception("Expediente no seleccionado");
                }

                CaseFolderHolder cfHolder = null;
                if (!string.IsNullOrEmpty(holderId) && int.TryParse(holderId, out cfhId))
                {
                    var elem = DocumentService.GetCaseFolderElement(cfhId);
                    if (elem != null)
                    {
                        cfHolder = new CaseFolderHolder
                        {
                            Document = doc,
                            CaseFolder = cf,
                            CaseFolderElement = elem,
                            IsReference = false,
                            IsLabeled = false
                        };
                    }
                }
                else
                {
                    throw new Exception("Hueco no seleccionado");
                }

                if (doc == null || cf == null || cfHolder == null)
                {
                    throw new Exception("No se ha seleccionado el documento o expediente");
                }

                if (!AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User, cf))
                {
                    throw new Exception(this.Resource("Messages, ActionErrorReason", "Usted no posee permisos de edición sobre el expediente destino."));
                }

                var documentSettings = Adapting.Document.DocumentSettings.Current;

                if (documentSettings.ChangeDocTypeOnHolder)
                {
                    DocumentService.ChangeDocumentType(doc, cfHolder.CaseFolderElement.DocumentType);
                }

                var result = ValidateCaseFolderHolder(cf, cfHolder, doc);

                if (result == string.Empty)
                {
                    DocumentService.MoveToCaseFolderHolder(doc, cfHolder, cf, false);

                    result = string.Format("Movido {0} al documento esperado {1}", doc.Title.SingleString,
                        cfHolder.CaseFolderElement.Name);
                    return Json(new { error = false, result });

                }

                throw new Exception(result);
            }
            catch (Exception e)
            {
                return Json(new { error = true, result = e.Message });
            }
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        public virtual JsonResult HolderOutDocument(string documentId)
        {
            try
            {
                Guid docId;

                Document doc;
                if (!string.IsNullOrEmpty(documentId) && Guid.TryParse(documentId, out docId))
                {
                    doc = DocumentService.GetDocument(docId);
                    if (doc == null)
                    {
                        throw new Exception("Documento no seleccionado");
                    }
                }
                else
                {
                    throw new Exception("Documento no seleccionado");
                }

                if (!AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User, doc.Parent))
                {
                    throw new Exception(this.Resource("Messages, ActionErrorReason", "Usted no posee permisos de edición sobre el expediente destino."));
                }
                var holderTitle = "";
                if (doc.Parent is CaseFolder)
                {
                    var caseFolderHolder = DocumentService.GetCaseFolderHolderByDocumentAndCaseFolder(doc,
                        (CaseFolder)doc.Parent);
                    if (caseFolderHolder != null)
                    {
                        holderTitle = caseFolderHolder.CaseFolderElement.Name;
                        caseFolderHolder.CaseFolder.CaseFolderHolders.Remove(caseFolderHolder);
                        DocumentService.SaveCaseFolder(caseFolderHolder.CaseFolder, false);
                        DocumentService.DeleteCaseFolderHolder(caseFolderHolder);
                    }
                }
                else
                {
                    return Json(new { error = true, result = "El documento no se puede convertir a libre porque esta referenciado." });
                }

                var result = string.Format("Ducumento: {0} removido del hueco: {1}", doc.Title.SingleString, holderTitle);
                return Json(new { error = false, result });
            }
            catch (Exception e)
            {
                return Json(new { error = true, result = e.Message });
            }
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("Move")]
        public virtual JsonResult MoveJson(DocumentListViewModel model)
        {
            try
            {
                if (model.Items != null && model.Items.Any() && model.CurrentFolder != null && model.DestinationFolder != null)
                {
                    MoveTo(model);
                    if (TempData[MessageType.Error] is string &&
                        !string.IsNullOrWhiteSpace(TempData[MessageType.Error].ToString()))
                    {
                        var msg = "";
                        if (TempData[MessageType.Error].ToString() == this.Resource("Messages, WrongDatas"))
                        {
                            var error = "";
                            var mErrores = ModelState.Values.Where(x => x.Errors.Count > 0);
                            foreach (var mError in mErrores)
                            {
                                foreach (var menErrors in mError.Errors)
                                {
                                    error += " " + menErrors.ErrorMessage;
                                }
                                mError.Errors.Clear();
                            }
                            msg = error;
                        }
                        else
                        {
                            msg = TempData[MessageType.Error].ToString();
                        }

                        TempData.Remove(MessageType.Error);
                        return Json(new { error = true, result = msg });
                    }
                    return Json(new { error = false, result = "Documento movido con exito." });
                }
                return Json(new { error = true, result = "Funcionalidad no implementada." });
            }
            catch (Exception e)
            {
                return Json(new { error = true, result = e.Message });
            }
        }

        [AcceptVerbs("GET")]
        [RequiresPermission("View")]
        public virtual ActionResult Print(DocumentPrintViewModel model)
        {
            model.DocumentFormViewModel = new DocumentFormViewModel { Id = model.Id };

            model.DocumentFormViewModel.Item = LoadItem(model.DocumentFormViewModel);

            model.PageInfo = new PageInfo
            {
                Title =
                    string.Format("{0}: {1}", this.Resource("Document, Document"),
                                  model.DocumentFormViewModel.Item.Title.SingleString)
            };

            model.DocumentAnnexListViewModel = new DocumentAnnexListViewModel
            {
                Items = model.DocumentFormViewModel.Item.Files,
                Document = model.DocumentFormViewModel.Item,
                ListInfo = new ListInfo
                {
                    Page = 1,
                    PageSize = model.DocumentFormViewModel.Item.Files.Count
                }
            };

            var relatedDocuments = DocumentService.GetRelatedDocuments(model.DocumentFormViewModel.Item);

            var gridItems = new List<DocumentRelationGridItem>();

            foreach (var document in relatedDocuments)
            {
                var documentrelation = new DocumentRelationGridItem
                {
                    Document = document,
                    IsBidirecctional =
                       ContentService.HasBidirectionalRelation(document, model.DocumentFormViewModel.Item)
                };
                gridItems.Add(documentrelation);
            }

            model.DocumentRelationListViewModel = new DocumentRelationListViewModel
            {
                GridItems = gridItems,
                Item = model.DocumentFormViewModel.Item,
                ListInfo = new ListInfo
                {
                    Page = 1,
                    PageSize = gridItems.Count
                }
            };


            var versions = model.DocumentFormViewModel.Item.VersionSerieId != Guid.Empty
                               ? DocumentService.GetVersionDocuments(model.DocumentFormViewModel.Item.VersionSerieId).
                                     ToList()
                               : new List<Document>();

            model.DocumentVersionListViewModel = new VersionListViewModel
            {
                Versions = versions,
                Document = model.DocumentFormViewModel.Item,
                ListInfo = new ListInfo
                {
                    Page = 1,
                    PageSize = versions.Count
                }

            };

            if (AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Permission_View" }))
            {
                model.PermissionsViewModel = new StaticPermissionsViewModel(model.DocumentFormViewModel.Item);
            }

            model.EventLogListViewModel = new EventLogListViewModel
            {
                Items = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == model.Id).ToList()
            };


            var workflowContext = new WorkflowContextBase()
            {
                User = HttpContext.User,
                Content = model.DocumentFormViewModel.Item
            };

            var workflowTransitions = WorkflowService.GetWorkflowTransitions(HttpContext.User, model.DocumentFormViewModel.Item, workflowContext);

            var actions = new List<RelatedAction>();

            foreach (var transitionInfo in workflowTransitions)
            {
                actions.Add(transitionInfo.GetWorkflowRelatedAction(model.DocumentFormViewModel.Item, "Document, Document",
                                                                     "DocumentWorkflow", "Show", string.Empty));
            }

            var workflow = model.DocumentFormViewModel.Item.EntityType.AssociatedWorkflow;

            model.DocumentWorkflowFormViewModel = new DocumentWorkflowFormViewModel
            {
                Item = model.DocumentFormViewModel.Item,
                WorkflowLogs = WorkflowService.FindWorkflowLogs(model.DocumentFormViewModel.Item).ToList(),
                AvailableWorkflowActions = actions,
                WorkflowName = workflow != null ? workflow.Name.SingleString : string.Empty,
                Workflow = workflow
            };

            model.Schemas = CustomFieldService.FindAllSchemas(model.DocumentFormViewModel.Item.EntityType);

            return View("PrintView", model);

        }

        private DocumentFormViewModel BindModelStep1(DocumentFormViewModel model)
        {
            // binding del tipo, fichero y nombre del fichero            
            model.Item = new Document
            {
                EntityType =
                                     !string.IsNullOrEmpty(Form["hDocumentTypeId"])
                                         ? DocumentService.GetDocumentType(new Guid(Form["hDocumentTypeId"]))
                                         : DocumentService.GetDocumentType(DocumentType.RootCode)
            };

            var customFolder = bool.Parse(Form["customFolder"]);

            var folderRoot = DocumentService.GetFolder(Folder.RootCode);
            if (customFolder && Form["hFolderId"].IsGuid() && folderRoot.Id.ToString() != Form["hFolderId"])
            {
                model.Item.Folder = DocumentService.GetFolder(new Guid(Form["hFolderId"]));
            }
            else
            {
                if (model.Item.EntityType != null)
                {
                    model.Item.Folder = ((DocumentType)model.Item.EntityType).DefaultFolder ?? folderRoot;
                }
                else
                {
                    model.Item.Folder = folderRoot;
                }
            }

            var isDocumentTypeFixedRaw = Form.GetValue("isDocumentTypeFixed");

            var isDocumentTypeFixed = (isDocumentTypeFixedRaw != null)
                                          ? bool.Parse(isDocumentTypeFixedRaw.AttemptedValue)
                                          : false;

            model.IsDocumentTypeFixed = isDocumentTypeFixed;

            string s = Form["Holder"];
            var b = false;

            if (bool.TryParse(s, out b))
            {
                if (b)
                {
                    model.Holder = true;
                    model.CaseFolderId = new Guid(Form["caseFolderId"]);
                    model.CaseFolderElementId = int.Parse(Form["caseFolderElementId"]);
                }
            }

            var mainFileResult = this.ValueProvider.GetValue("mainFile");
            this.ModelState.SetModelValue("mainFile", mainFileResult);


            var aux = this.ValueProvider.GetValue("filesAnnexsTempId");
            if (aux != null)
            {
                this.ModelState.SetModelValue("filesAnnexsTempId", aux);
                var guids = aux.AttemptedValue;
                foreach (var guidAnnex in guids.Split(','))
                {
                    Guid gout;
                    if (Guid.TryParse(guidAnnex, out gout))
                    {
                        if (model.FileTempToAnnexes == null)
                        {
                            model.FileTempToAnnexes = new List<Guid>();
                        }

                        if (!model.FileTempToAnnexes.Contains(gout))
                        {
                            model.FileTempToAnnexes.Add(gout);
                        }
                    }
                    else
                    {
                        model.UploadFileErrorMessage = guidAnnex;
                    }
                }
            }

            SaveTempFile(model);

            return model;
        }

        private bool SaveTempFile(DocumentFormViewModel model)
        {
            var tempFieldResult = this.ValueProvider.GetValue("fileTempId");
            if (tempFieldResult != null)
            {
                this.ModelState.SetModelValue("fileTempId", tempFieldResult);

                Guid fileTempId;
                if (Guid.TryParse(tempFieldResult.AttemptedValue, out fileTempId))
                {
                    model.FileTempId = fileTempId;
                    model.UploadFileForm.FileTempId = fileTempId;

                    var tempFile = this.ContentService.GetFile(fileTempId);

                    if (tempFile != null)
                    {
                        model.Item.MainFile = tempFile;
                        var fileName = ValueProvider.GetValue("fileName");

                        model.FileTempName = (fileName == null || string.IsNullOrEmpty(fileName.AttemptedValue)
                                                  ? tempFile.Name
                                                  : fileName.AttemptedValue);

                        // Si se ha cambiado el nombre, lo actualizamos
                        if (fileName != null && !string.IsNullOrEmpty(fileName.AttemptedValue))
                        {
                            var file = ContentService.GetFile(fileTempId);

                            if (file != null)
                            {
                                file.Name = model.FileTempName + Path.GetExtension(file.Name);

                                ContentService.UpdateFile(file);
                            }
                        }

                        return true;
                    }
                }
            }

            return false;
        }

        private void CreateAnnexes(DocumentFormViewModel model, Document document)
        {
            var annexController = DependencyResolver.Current.GetService<DocumentAnnexesController>();
            annexController.ControllerContext = new ControllerContext(this.Request.RequestContext, annexController);

            var count = 0;
            foreach (var guid in model.FileTempToAnnexes)
            {
                var annex = ContentService.GetFile(guid);
                if (annex != null)
                {
                    count++;
                    DocumentAnnexFormViewModel annexModel = new DocumentAnnexFormViewModel
                    {
                        Item = new File
                        {
                            Path = document.Id + "_" + annex.Path,
                            Name = annex.Name,
                            Code = document.Code + "_" + count,
                            Language = document.Language
                        },
                        Document = document,
                        DocumentCode = document.Code,
                        UploadFileForm = new UploadFileFormViewModel
                        {
                            FileTempId = annex.Id,
                            File = annex,
                            FileName = annex.Name
                        }
                    };
                    annexController.Save(annexModel);
                }

            }
        }

        /// <summary>
        /// Obtiene los posibles estados iniciales de un documento
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        private SelectList GetInitialDocumentStates(Document document)
        {
            var initialStates = new Dictionary<string, string>();

            foreach (var state in WorkflowService.GetAllPossibleInitialStates(document))
            {
                initialStates.Add(state.StateName, this.Resource(state.GetStateName()).SanitizeWorkflow());
            }

            return new SelectList(initialStates, "Key", "Value", document.WorkflowState);
        }

        private void ValidateDocumentStep1(DocumentFormViewModel model)
        {
            //validamos que existan tipos documentales
            if (model.Item.EntityType == null)
            {
                ModelState.AddModelError("hDocumentTypeId", this.S("CompulsoryDocumentType", "Messages"));

                var result = ValueProvider.GetValue("hDocumentTypeId");

                ModelState.SetModelValue("hDocumentTypeId", result);
            }

            // validamos tamaï¿½o fichero (si hay)
            if (model.Item.MainFile != null)
            {
                bool isValidFileName = true;

                // Validamos nombre del fichero
                if (!model.Item.MainFile.Name.IsValidFileName())
                {
                    ModelState.AddModelError("fileName", this.S("InvalidFileName", "Messages"));
                    model.IsInvalidFile = true;
                    isValidFileName = false;
                }

                // Validamos el tamaï¿½o del archivo
                if (model.Item.MainFile.Size > GlobalSettings.Current.MaxFileSize)
                {
                    ModelState.AddModelError("mainFile", this.S("FileSize", "Messages"));
                    model.IsInvalidFile = true;
                }
                else
                {
                    // Validamos extensiï¿½n del archivo
                    if (isValidFileName && !Common.Validation.ValidationHelpers.IsSupportedExtension(model.Item.MainFile.Path, DocumentSettings.SupportedDocumentExtensions))
                    {
                        ModelState.AddModelError("mainFile", this.S("InvalidFileFormat", "Messages"));
                        model.IsInvalidFile = true;
                    }
                }
            }

            // Si estamos rellenando un expediente
            if (model.Holder)
            {
                var docSer = ServiceLocator.Current.GetInstance<IDocumentService>();
                var docType = docSer.GetCaseFolderElement(model.CaseFolderElementId).DocumentType;
                var itemDocType = (DocumentType)model.Item.EntityType;

                if (!itemDocType.IsEqualsOrIsChildType(docType))
                {
                    ModelState.AddModelError("Holder", this.Resource("Document, WrongDocumentType", docType.Name.SingleString));
                }
            }
        }

        protected override void OnShow(DocumentFormViewModel model)
        {
            model.ShowViewAndEdit = DocumentService.ShowViewAndEditButton(model.Item);

            if (model.Item.IsLocked)
            {
                if (model.Item.LockedBy == HttpContext.User.Identity.Name)
                {
                    TempData[MessageType.Info] = "Este documento no podrá ser editado por ningún otro usuario hasta que no se desbloquee";
                }
                else
                {
                    TempData[MessageType.Info] = "Este documento se encuentra actualmente bloqueado por el usuario " + model.Item.LockedBy.ToUpper();
                }
            }

            model.CanChangeDocumentTypeOnHolder = DocumentSettings.ChangeDocTypeOnHolder;

            if (model.Item != null && model.Item.MainFile != null)
            {
                model.NumberOfPages = model.Item.MainFile.NumberOfPages;
            }

            this.ShowGuardMessageIfRequired(model.Item);

            //Se validad si estï¿½ dentro de un hueco
            if (model.Item.Folder is CaseFolder)
            {
                var holder = DocumentService.GetCaseFolderHolderByDocumentAndCaseFolder(model.Item, (CaseFolder)model.Item.Folder);

                model.CaseFolderHolder = holder;
            }

            // Actualizamos estadï¿½sticas
            AuditService.SaveOrUpdateStaticContentStatistic(model.Item, User.Identity.Name);
        }

        /// <summary>
        /// Valida si alguna guarda no se cumple para mostrar el mensaje informativo 
        /// </summary>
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

        protected override void OnSave(DocumentFormViewModel model, Document item)
        {

            if (item.MainFile != null && string.IsNullOrEmpty(item.MainFile.AuthorName))
            {
                item.MainFile.AuthorName = HttpContext.User.Identity.Name;
            }

            // Generamos el cï¿½digo justo antes de guardarlo
            if (model.IsNew())
            {
                // se valida si el usuario tiene permiso para crear documento con esa clase
                if (IsRoleLockerdByClass(item.Class != null ? item.Class.Code : ""))
                {
                    throw new InvalidContentCodeGenerationException(
                                    "Usted no puede crear documento con la clase: " + item.Class.Name.ToString());
                }

                // Si el usuario no ha modificado el cï¿½digo en el alta, volvemos a calcularlo (evitamos posibles problemas de concurrencia y ademas se llama al generador con commit = true)
                // Se valida que el cï¿½digo no este vacï¿½o y que no exista, se le solicita otro cï¿½digo al Generador de cï¿½digo.
                if (string.IsNullOrEmpty(model.GeneratedCode) || item.Code == model.GeneratedCode || ContentService.CountContentsByCode(item.Code) > 0 || string.IsNullOrEmpty(item.Code))
                {
                    var newCodeFound = false;
                    var count = 0;

                    while (!newCodeFound && count < 6)
                    {
                        item.Code = DocumentService.GenerateDocumentCode(model.Item.EntityType, model.Item.Folder, model.Item.Mode, true, false, model.Item.Class);
                        newCodeFound = ContentService.CountContentsByCode(item.Code) <= 0;
                        count++;
                    }

                    // Si el cï¿½digo existe en Abox genera un error
                    if (!newCodeFound)
                    {
                        LogError("Se ha producido un problema en el código propuesto, intente guardar nuevamente.", item.Code);
                        throw new InvalidContentCodeGenerationException("Se ha producido un problema en el código propuesto, intente guardar nuevamente.");
                    }

                }
            }
            else
            {
                //if (model.OldRegistryMode == DocumentRegistryMode.Normal && model.Item.Mode != DocumentRegistryMode.Normal)
                if (model.OldRegistryMode != model.Item.Mode)
                {
                    // Se esta pasando el documento por registro de E/S: generamos nuevo cï¿½digo
                    item.Code = DocumentService.GenerateDocumentCode(model.Item.EntityType, model.Item.Folder, model.Item.Mode, true, false);

                    //Si el cï¿½digo existe en Abox genera un error
                    if (ContentService.CountContentsByCode(item.Code) > 0)
                    {
                        item.Code = DocumentService.GenerateDocumentCode(model.Item.EntityType, model.Item.Folder, model.Item.Mode, true, false);
                        if (ContentService.CountContentsByCode(item.Code) > 0)
                        {
                            LogError("Se ha producido un problema en el código propuesto, intente guardar nuevamente.", item.Code);
                            throw new InvalidContentCodeGenerationException(
                                "Se ha producido un problema en el código propuesto, intente guardar nuevamente.");
                        }

                    }

                }
            }
            //Por prevensiï¿½n, se quitan los espacios
            item.Code = item.Code.Replace(" ", "");

            var deviceCode = DocumentCaptureMetadata.StandardNewCode;
            var deviceName = DocumentCaptureMetadata.StandardNewName;

            if (model.IsQuickNew || model.IsFormNew)
            {
                deviceCode = model.IsQuickNew ? DocumentCaptureMetadata.QuickNewCode : DocumentCaptureMetadata.FormNewCode;
                deviceName = model.IsQuickNew ? DocumentCaptureMetadata.QuickNewName : DocumentCaptureMetadata.FormNewName;
            }

            if (model.IsNew())
            {
                // Guardamos datos de captura                
                DocumentService.SetCaptureValues(item, deviceCode, deviceName);
                DocumentService.SetRegistryCaptureValues(item, deviceCode, model.IsNew() ? item.Code : model.OldDocumentCode != item.Code ? model.OldDocumentCode : string.Empty);
            }

            DocumentService.SaveAboxStep1Document(item, model.HasChangeParent);

            // Marcamos un documento como record si el tipo acepta records y el documento tiene anexo
            if (DocumentSettings.HasRecords && ((DocumentType)item.EntityType).Record && item.MainFile != null && item.RecordDateCreated == null)
            {
                item.IsRecord = true;
                item.RecordDateCreated = DateTime.Now.ToUniversalTime();
                item.RecordAuthor = item.Author;
                item.RecordDateHashChecked = DateTime.Now.ToUniversalTime();
            }
            else
            {
                if (!model.IsNew())
                {
                    CheckFileHash(item, true);
                }
            }

            CustomFieldHelper.SaveCustomFields(item, Request, model.Files, CustomFieldService);

            var canCreateMainDocumentFromTemplate = false;

            bool isNewFile = false;
            if (model.IsNew())
            {
                item.Language = CoreSettings.Current.Culture;

                if (model.FileTempId == Guid.Empty)
                {
                    SaveTempFile(model);
                }

                if (model.FileTempId != Guid.Empty)
                {
                    item.MainFile = MoveTempFile(model, item);
                    if (item.MainFile != null)
                    {
                        isNewFile = true;
                        item.MainFile.NumberOfPages = DocumentService.GetNumberOfPagesOfAnnex(item.MainFile);
                        item.AddChildren(item.MainFile);
                        //AuditService.RegisterEntityAction(EventAction.UploadFile, HttpContext.User, item, item.Id, string.Format("Alta de fichero {0}",item.MainFile.Name));
                        DocumentService.CountPagesAnnexe(item);
                    }
                    else
                    {
                        model.FileTempId = Guid.Empty;
                    }
                    //ContentService.SaveFile(item.MainFile, true);
                }
                else
                {
                    canCreateMainDocumentFromTemplate = true;
                }

                if (model.FileTempToAnnexes != null && model.FileTempToAnnexes.Any())
                {
                    CreateAnnexes(model, item);
                }
            }
            else
            {
                if (model.UploadFileForm != null)
                {
                    if (model.UploadFileForm.File != null)
                    {
                        isNewFile = true;

                        item.MainFile = MoveTempFile(model, item);
                        item.AddChildren(item.MainFile);
                        //item.MainFile.Parent = item;
                        DocumentService.CountPagesAnnexe(item);

                        item.MainFile.NumberOfPages = DocumentService.GetNumberOfPagesOfAnnex(item.MainFile);

                        if (model.OldMainFile != null && item.Children.Contains(model.OldMainFile))
                        {
                            RepositoryService.GetRepository(DocumentModule.DocumentRepository).RemoveContent(
                                model.OldMainFile.Path);
                            AuditService.RegisterEntityAction(EventAction.RemoveFile, HttpContext.User, model.OldMainFile, item.Id, this.Resource("Messages, DeleteMainAnnex", model.OldMainFile.Name));
                            //ContentsService.DeleteFile(model.OldMainFile);
                            model.OldMainFile.Parent = null;
                            ContentsService.SaveFile(model.OldMainFile, true, false);
                            item.RemoveChildren(model.OldMainFile);
                            ///item.AddChildren(item.MainFile);

                            if (item.Children.Contains(model.OldMainFile))
                            {
                                RepositoryService.GetRepository(DocumentModule.DocumentRepository).RemoveContent(
                                    model.OldMainFile.Path);
                                AuditService.RegisterEntityAction(EventAction.RemoveFile, HttpContext.User, model.OldMainFile, item.Id, this.Resource("Messages, DeleteMainAnnex", model.OldMainFile.Name));
                                //ContentsService.DeleteFile(model.OldMainFile);
                                model.OldMainFile.Parent = null;
                                ContentsService.SaveFile(model.OldMainFile, true, false);
                                item.RemoveChildren(model.OldMainFile);
                            }
                        }
                    }
                }
            }

            if (item.MainFile != null)
            {
                item.MainFile.NumberOfPages = isNewFile ? item.MainFile.NumberOfPages : model.NumberOfPages;
            }

            // Se intenta controlar el guardado de ficheros y estado de workflows de Abox
            try
            {
                LogError($"Entrando en la asignacion controlada de fichero y flujo del documento: ", item.Code);
                HelpCreateDocument(model, item, deviceCode, deviceName);
            }
            catch (Exception e)
            {
                LogError($"Se ha presentado un problema en el guardado de fichero/flujo error: + {e.Message} se re intentara para el codigo de la entidad: ",item.Code);
                Thread.Sleep(2000);
                try
                {
                    HelpCreateDocument(model, item, deviceCode, deviceName);
                }
                catch (Exception ex)
                {
                    LogError($"No se pudo realizar el re intento: + {ex.Message}  para el codigo de la entidad: ", item.Code);
                }
            }
            LogError($"Saliendo en la asignacion controlada de fichero y flujo del documento: ", item.Code);


            if (string.IsNullOrEmpty(model.ActionToRedirect) && !model.SaveAndContinue)
            {
                if (item.Folder != null && item.Folder.EntityType.Entity.ToLower() == "casefolder")
                {
                    model.ActionToRedirect = Url.Action("Contents", "CaseFolders", new { Id = item.Folder.Id });
                }
                else
                {
                    model.ActionToRedirect = model.Item.Parent.GetType() == typeof(CaseFolder) ? Url.Action("Contents", "CaseFolders", new { Id = item.Folder.Id }) :
                        Url.Action("Explore", "Browser", new { Id = item.Folder.Id });
                }
            }

            if (model.SaveAndContinue && !string.IsNullOrEmpty(model.GoUrl))
            {
                model.ActionToRedirect = string.Empty;
            }
            else
            {
                model.ActionToRedirect = HttpUtility.UrlDecode(model.ActionToRedirect);
            }

            if (model.IsNew() && canCreateMainDocumentFromTemplate && model.CreateFromDocumentType && model.FormTemplateSelected != null)
            {

                var language = Thread.CurrentThread.CurrentUICulture.Name;
                File templateFile = null;

                if (model.IsDynamicTemplate)
                    templateFile = model.DynamicTemplateFile;
                else
                    templateFile = model.FormTemplateSelected.TemplateFiles.FirstOrDefault(x => x.Language == language);
                if (templateFile != null)
                {
                    try
                    {
                        DocumentService.CreateFileToTemplate(item, templateFile, "Alta a través de formulario prueba", model.FormTemplateSelected.Name, "primario", model.IsDynamicTemplate, model.FormTemplateSelected.Code);
                    }
                    catch (Exception)
                    {
                        TempData[MessageType.Error] = this.Resource("Messages, RebuildDocFail");
                    }
                }
            }
            
        }

        public void HelpCreateDocument(DocumentFormViewModel model, Document item, string deviceCode, string deviceName)
        {
             DocumentService.SaveAboxStep2Document(item);

                if (model.IsNew())
                {

                    if (model.Holder)
                    {
                        var caseFolder = DocumentService.GetCaseFolder(model.CaseFolderId);
                        var caseFolderHolder = caseFolder.CaseFolderHolders.Where(x => x.CaseFolderElement.Id == model.CaseFolderElementId);
                        var caseFolderElemet = DocumentService.GetCaseFolderElement(model.CaseFolderElementId);
                        if (caseFolderElemet.Cardinality == 0 || caseFolderHolder.Count() != caseFolderElemet.Cardinality)
                        {
                            LogError($"Expediente: {caseFolder.Code} para asignando Holders: {caseFolderElemet} del documento", item.Code);
                            var csHolder = new CaseFolderHolder
                            {
                                Document = item,
                                CaseFolder = caseFolder,
                                CaseFolderElement = caseFolderElemet,
                                IsReference = false,
                                IsLabeled = false
                            };

                            DocumentService.SaveCaseFolderHolder(csHolder);
                        }
                    }
                }

                // Establecemos datos de captura para registro de E/S
                if (!model.IsNew())
                {
                    // Guardamos datos de captura                
                    DocumentService.SetCaptureValues(item, deviceCode, deviceName);

                    DocumentService.SetRegistryCaptureValues(item, deviceCode, model.IsNew() ? item.Code : model.OldDocumentCode != item.Code ? model.OldDocumentCode : string.Empty);
                }

                // Si no es un borrador y hay workflow compruebo acciones a ejecutar  
                // Nota: tener en cuenta que model.Item.IsDraft es el modelo actual, por tanto es false si se esta anexando el fichero ahora (por otra parte esta item.IsDraft)
                // Nota: La nota anterior no tiene sentido porque ahora un documento en borrador puede tener workflow, entonces solo habrï¿½a que validar si el documento es nuevo.
                if (/*!model.Item.IsDraft*/ model.IsNew() && model.Item.WorkflowId != Guid.Empty)
                {
                    if (string.IsNullOrEmpty(model.Item.WorkflowState))
                    {
                        var initialState = WorkflowService.GetAllPossibleInitialStates(model.Item).FirstOrDefault();
                        if (initialState != null)
                        {
                            item.WorkflowState = initialState.StateName;
                            LogError($"Estado de flujo: {item.WorkflowState} para la entidad: ",item.Code);
                        }
                    }

                    var context = new WorkflowContextBase()
                    {
                        Content = item,
                        User = HttpContext.User,
                        HttpContext = HttpContext,
                        Comments = new CultureString(CultureInfo.CurrentUICulture.Name, this.Resource("Document, WorkflowInit"))
                    };
                    LogError($"Corriendo acciones iniciales del flujo: {item.WorkflowState} para la entidad: ", item.Code);    
                    var contextResult = WorkflowService.OnCreateItemWithWorkflow(item, context);

                    if (contextResult.IsExceptionThrown)
                    {
                        TempData[MessageType.Error] = "Ha habido un error al ejecutar alguna acción o guarda del worklfow: " + contextResult.Exception;
                    }
                    else
                    {
                        if (contextResult.IsSuccess && !string.IsNullOrEmpty(contextResult.Message))
                        {
                            TempData[MessageType.Success] = contextResult.Message;
                        }
                    }
                }
        }

        private void LogError(string msgError, string idCode = "")
        {
            try
            {
                var directoryApp = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"),
                $@"Logs\GenericSqlCodeGenerator\{DateTime.Now.Year.ToString("0000")}\{DateTime.Now.Month.ToString("00")}\{DateTime.Now.Day.ToString("00")}");

                if (!Directory.Exists(directoryApp))
                    Directory.CreateDirectory(directoryApp);

                if (!string.IsNullOrEmpty(directoryApp))
                {
                    using (var globalLog = new StreamWriter($"{directoryApp}/ErrorGenerate.log", true))
                    {
                        msgError = $"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")} => {msgError}  => {idCode} \n ";
                        globalLog.WriteLine(msgError);
                    }
                }

            }
            catch (Exception e)
            {
            }
        }


        private bool CheckFileHash(Document document, bool updateDate)
        {
            if (document == null || document.MainFile == null || !DocumentSettings.HasRecords || !document.IsRecord)
                return false;

            var file = document.MainFile;

            var recalculatedHash = ContentsService.CalculateFileHash(file);

            if (recalculatedHash == file.Hash)
            {
                if (updateDate)
                {
                    document.RecordDateHashChecked = DateTime.Now.ToUniversalTime();

                    DocumentService.SaveDocument(document, false, false, false);
                }
                return true;
            }
            return false;
        }

        private File MoveTempFile(DocumentFormViewModel model, Document parent)
        {
            File file;

            Stream stream = null;
            var tempFile = this.ContentsService.GetFile(model.FileTempId);

            var path = tempFile != null
                           ? tempFile.Path
                           : model.FileTempId.
                                 ToString();
            if (tempFile != null)
            {
                //file = tempFile.Clone() as File;
                file = tempFile as File;
                tempFile = null;
            }
            else
            {
                stream = RepositoryService.GetRepository(FileRepository.TempRepository).GetContent(path);

                if (stream != null)
                {
                    file = new File
                    {
                        Size = stream.Length,
                        Name = model.FileTempName,
                        MimeType = MimeHelper.MimeType(model.FileTempName),
                        Path = model.FileTempId + "_" + model.FileTempName,
                        RepositoryName = DocumentModule.DocumentRepository
                    };
                }
                else
                {
                    return null;
                }
            }

            if (file != null)
            {
                file.DateCreated = DateTime.Now.ToUniversalTime(); // FIXME :: Estï¿½ asï¿½ para que no falle el alta rï¿½pida                
                //file.Name = model.FileTempName;
                file.Code = model.Item.Code + "_" + DateTime.Now.Ticks;
                file.Parent = parent;

                if (file.Code.Length > 60)
                {
                    file.Code = file.Code.Shorten(60).Sanitize();
                }

                if (stream != null)
                {
                    // Lo almacenamos en el directorio definitivo
                    RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(stream, file);
                    stream.Close();
                }
                else
                {
                    // Mover el contenido
                    RepositoryService.GetRepository(DocumentModule.DocumentRepository).MoveContent(file);
                }

                file.RepositoryName = DocumentModule.DocumentRepository;
                file.Reason = this.Resource("Messages, CreateMainAnnex", file.Name);
            }

            // Guardamos en BD
            ContentsService.SaveFile(file, true);

            // Borramos archivo temporal
            RepositoryService.GetRepository(FileRepository.TempRepository).RemoveContent(path);

            if (tempFile != null)
            {
                ContentsService.DeleteFile(tempFile);
            }

            return file;
        }

        protected override void OnDelete(DocumentFormViewModel model, Document item)
        {
            var folderCode = item.Folder.Code;
           
            try
            {
                // Si estoy borrando documentos de un expediente, 
                // hay que saber si se esta borrando un documento o una referencia
                CaseFolder caseFolder = null;
                var currentFolder = ValueProvider.GetValue("currentFolder");

                if (currentFolder != null)
                {
                    var caseFolderId = currentFolder.AttemptedValue;

                    if (caseFolderId.IsGuid())
                    {
                        caseFolder = DocumentService.GetCaseFolder(new Guid(caseFolderId));
                    }
                }

                var caseFolderHolders = DocumentService.FindAllCaseFoldeHolders().Where(x => x.Document != null && x.Document.VersionSerieId == item.VersionSerieId && x.IsReference);
                if (caseFolderHolders != null)
                {

                    if (caseFolderHolders != null && caseFolderHolders.Any())
                    {
                        if (caseFolder != null)
                        {
                            foreach (var holder in caseFolderHolders)
                            {
                                var caseFolderFromHolder = DocumentService.GetCaseFolder(holder.CaseFolder.Id);
                                caseFolder.CaseFolderHolders.Remove(holder);
                                DocumentService.SaveCaseFolder(caseFolder, false);
                                DocumentService.DeleteCaseFolderHolder(holder);
                            }
                        }
                        else
                        {
                            foreach (var holder in caseFolderHolders)
                            {
                                var caseFolderFromHolder = DocumentService.GetCaseFolder(holder.CaseFolder.Id);

                                caseFolderFromHolder.CaseFolderHolders.Remove(holder);
                                DocumentService.SaveCaseFolder(caseFolderFromHolder, false);
                                DocumentService.DeleteCaseFolderHolder(holder);
                            }
                        }

                    }

                }
              
                var results = new List<ErrorResult>();

                var docVersions = DocumentService.GetAllDocumentVersions(item.Code);

                try
                {
                    foreach (var doc in docVersions)
                    {
                        var responseDetele = DocumentService.DeleteDocument(doc);
                        if (responseDetele != null && responseDetele.IsSuccess)
                        {
                            results.Add(responseDetele);
                        }
                    }
                }
                catch (OperationNotPossibleException ex)
                {
                    if (ex.MessageType != null && ex.MessageType == MessageType.Success)
                    {
                        results.Add(new ErrorResult
                        {
                            IsSuccess = true,
                            Message = ex.Message
                        });
                    }
                    else
                    {
                        results.Add(new ErrorResult
                        {
                            IsSuccess = false,
                            Message = ex.Message
                        });
                    }

                }
                catch (Exception e)
                {
                    // Si la respuesta no es exitosa, se devuelve.
                    results.Add(new ErrorResult
                    {
                        IsSuccess = false,
                        Message = "Se ha encontrado y liberado una propiedad incorrecta, por favor intenta de nuevo" + item.Code + "."
                    });
                }

                if (results.Any(x => !x.IsSuccess))
                {
                    TempData[MessageType.Error] = this.Resource("Messages, " + results.FirstOrDefault(x => !x.IsSuccess).Message, item.Code);
                }
                else
                {
                    TempData[MessageType.Success] =  results.First().Message;
                }
            }
            catch (OperationNotPossibleException ex)
            {
                if (ex.MessageType != null)
                {
                    TempData[ex.MessageType.ToString()] = ex.Message;
                }
                else
                {
                    TempData[MessageType.Error] = ex.Message;
                }
            }
            finally
            {
                if (item.Folder is CaseFolder)
                    model.ActionToRedirect = Url.Action("Contents", "CaseFolders", new { area = "Document", id = folderCode });
                else
                    model.ActionToRedirect = Url.Action("Explore", "Browser", new { area = "Document", id = folderCode });
            }
        }
       
        protected override Document LoadItem(DocumentFormViewModel model)
        {
            if (!string.IsNullOrEmpty(model.Code) && model.Code != Guid.Empty.ToString())
            {
                var document = string.IsNullOrEmpty(model.DocumentVersion)
                    ? DocumentService.GetActiveDocumentVersionByCode(model.Code)
                    : DocumentService.GetDocumentByCodeAndVersion(model.Code, model.DocumentVersion);

                if (document == null)
                {
                    return null;
                }

                model.Id = document.Id;

                ModelState.SetModelValue("Id", new ValueProviderResult(document.Id, document.Id.ToString(), CultureInfo.CurrentCulture));

                model.AuthorName = UserService.GetUser(document.Author) != null ? UserService.GetUser(document.Author).FullName : "";

                return document;
            }

            var doc = DocumentService.GetDocument(model.Id);

            model.AuthorName = UserService.GetUser(doc.Author) != null ? UserService.GetUser(doc.Author).FullName : "";

            return doc;
        }

        protected override void LoadFormModelData(DocumentFormViewModel model)
        {
            model.AllFolders = new SelectList(DocumentService.FindAllFolders(), "Id", "Name", model.Item.Folder == null ? Guid.Empty : model.Item.Folder.Id);

            //model.AllDocumentTypes = new SelectList(DocumentService.FindAllDocumentTypes(), "Id", "Name", model.Item.EntityType == null ? Guid.Empty : model.Item.EntityType.Id);

            model.Cultures = GlobalSettings.Current.AvailableCultures;

            model.AvailableLanguages = GetAvailableLanguages(model.Item.Language);

            model.InitialStates = GetInitialDocumentStates(model.Item);

            if (model.Item.Folder == null)
            {
                //Si tampoco encuentra la carpeta Bandeja de entrada, lo guarda en la carpeta raiz.
                model.Item.Folder = (model.Item.EntityType != null
                                         ? ((DocumentType)model.Item.EntityType).DefaultFolder
                                         : DocumentService.GetFolder(Folder.InboxCode)) ??
                                    DocumentService.GetFolder(Folder.RootCode);
            }


            model.FolderHierarchy = (model.Item.Parent).CalculateAllParents().Reverse().ToList().ToStringList(x => x.Name, "/");

            model.SiteViews = PreviewActionExtensions.GetAllowSiteViews(this.HttpContext.User.Identity.Name, "News", "WebPages", model.Item);

            if (model.SiteView != null && model.Item != null)
            {
                model.SiteViewUrl = PreviewActionExtensions.GetRenderUrlFromSite(model.SiteView,
                                                                                 this.HttpContext.User.Identity.Name,
                                                                                 model.Item, "Document", "Documents", false);
            }

            model.HoldersReference = DocumentService.FindAllCaseFolderHolderByDocument(model.Item).Where(x => x.IsReference);

        }

        protected override void OnNew(DocumentFormViewModel model)
        {
            model.ActionToRedirect = Url.Action("New_Step1",
                                                   new
                                                   {
                                                       parentId =
                                                   model.Item.Parent != null ? model.Item.Parent.Id : Guid.Empty,
                                                       folder =
                                                       model.Item.Parent != null ? model.Item.Parent.Id : Guid.Empty,
                                                       hDocumentTypeId = model.Item.EntityType != null ? model.Item.EntityType.Id : Guid.Empty,
                                                       type = model.Item.EntityType != null ? model.Item.EntityType.Id.ToString() : string.Empty,
                                                       formNew = model.IsFormNew,
                                                       itemId = model.Item.MainFile != null ? model.Item.MainFile.Id : Guid.Empty,

                                                   });
        }

        protected override void OnEdit(DocumentFormViewModel model)
        {
            GetViewAndEditMenu(model);
        }

        private static SelectList GetAvailableLanguages(string defaultLanguage)
        {
            var availableLanguages = from lang in GlobalSettings.Current.AvailableCultures
                                     let culture = new CultureInfo(lang)
                                     select new { Code = culture.ToString(), Name = culture.DisplayName };

            return new SelectList(availableLanguages, "Code", "Name", defaultLanguage ?? CoreSettings.Current.Culture);
        }

        protected override void OnList(DocumentListViewModel model)
        {

            UpdateModel(model);

            model.ListInfo.SetDefaults("Name", false);

            model.BaseUrl = BaseUrlHelper.GetBaseUrl(HttpContext);
            var url = HttpContext.Request.Url.ToString();

            var user = UserService.GetUser(HttpContext.User.Identity.Name);
            var roles = UserService.GetIdsRolesFromUser(user);


            if (model.ExternalGuids != null && model.ExternalGuids.Count() > 0)
            {
                model.QueryItems = this.DocumentService.FindAllAllowedDocuments(this.User, "View", model.ExternalGuids).Where(x => x.IsActiveVersion);
            }
            else
            {
                if (url.Contains("List?includeRemoved=true"))
                {

                    if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.Admin))
                    {
                        model.QueryItems = this.DocumentService.FindAllDocumentsQueryOver()
                          .Where(x => x.IsRemoved);

                    }
                    else
                    {
                        AclCacheEntry aclAlias = null;
                        QueryOver<AclCacheEntry, AclCacheEntry> subquery = QueryOver.Of(() => aclAlias)
                            .WhereRestrictionOn(() => aclAlias.Role.Id).IsIn(roles)
                            .And(() => aclAlias.ViewPermission)
                            .Select(Projections.Property(() => aclAlias.Content.Id));

                        model.QueryItems = this.DocumentService.FindAllDocumentsQueryOver()
                            .Where(doc => doc.IsRemoved && doc.Author == HttpContext.User.Identity.Name)
                            .WithSubquery.WhereProperty(doc => doc.Id).In(subquery);
                    }

                }
                else
                {
                    if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
                    {
                        model.QueryItems = this.DocumentService.FindAllDocumentsQueryOver()
                            .Where(x => x.IsActiveVersion);
                        
                    }
                    else
                    {

                        AclCacheEntry aclAlias = null;
                        QueryOver<AclCacheEntry, AclCacheEntry> subquery = QueryOver.Of(() => aclAlias)
                            .WhereRestrictionOn(() => aclAlias.Role.Id).IsIn(roles)
                            .And(() => aclAlias.ViewPermission)
                            .Select(Projections.Property(() => aclAlias.Content.Id));

                        model.QueryItems = this.DocumentService.FindAllDocumentsQueryOver()
                            .Where(doc => doc.IsActiveVersion)
                            .WithSubquery.WhereProperty(doc => doc.Id).In(subquery);
                    }
                }

                if (GlobalSettings.Current.UseRecycleBin && (model.Filter == null || !model.Filter.IsActive))
                {
                    model.QueryItems = model.QueryItems.Where(x => !x.IsRemoved);
                }
                //para que en el listado aparezca el padre del documento
                model.ShowParent = true;

            }
        }


        public override void OrderAndPaginationItems(DocumentListViewModel model)
        {
            if (model.QueryItems != null)
            {
                var total = model.QueryItems.TotalCount();

                model.QueryItems = DocumentService.OrderDocumentsBy(model.QueryItems, model.ListInfo.SortColumn,
                                                                    model.ListInfo.SortAscending);

                var docs = model.QueryItems.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize, total);
                foreach (var doc in docs)
                {
                    if (doc is Document && doc.Class == null)
                    {
                        var docOrig = DocumentService.GetDocument(doc.Id);
                        if (docOrig.Class == null) continue;
                        doc.Class = docOrig.Class;
                    }
                }
                //model.PagedItems = model.QueryItems.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize, total);
                model.PagedItems = docs;
            }
        }


        public override void ApplyFilter(DocumentListViewModel model)
        {
            model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
        }

        private IQueryOver<Document, Document> ApplyFilterToQueryOver(IViewFilter<Document> filter, IQueryOver<Document, Document> items)
        {
            var documentFilter = filter as INhViewFilter<Document>;

            if (documentFilter != null)
            {
                try
                {
                    items = documentFilter.Apply(items);

                    var err = ((DocumentFilter)documentFilter).ErrorMessage;
                    if (!err.IsNullOrEmpty()) TempData[MessageType.Error] = this.Resource(err);
                }
                catch (Exception ex)
                {
                    TempData[MessageType.Error] = this.Resource(ex.Message);
                }
            }

            return items;
        }



        private IPagination<Document> OrderAndPaginationQueryOver(IQueryOver<Document, Document> items, ListInfo listInfo)
        {
            if (items != null)
            {
                items = DocumentService.OrderDocumentsBy(items, listInfo.SortColumn, listInfo.SortAscending);

                return items.AsPagination(listInfo.Page, listInfo.PageSize);
            }

            return null;
        }

        protected override IViewFilter<Document> BindFilter()
        {
            var filter = new DocumentFilter
            {
                States = new Dictionary<string, string>
                                              {
                                                  {"all", this.Resource("Core, AllStates")},
                                                  {"documents", this.Resource("Document, DocumentWithoutRecord")},
                                                  {"record",this.Resource("Document, DocumentWithRecord")},
                                                  {"draft", this.Resource("Document, Draft")},
                                                  {"archived", this.Resource("Document, Archived")}
                                              },
                ModeAll = new Dictionary<string, string>
                                                {
                                                    {"In",this.Resource("Core, MyDocumentsIn")},
                                                    {"Out",this.Resource("Core, MyDocumentsOut")},
                                                    {"Normal",this.Resource("Core, MyDocumentsNormal")}
                                                }
            };


            UpdateModel(filter);

            filter.AllTraslatedStates = WorkflowController.TraslateWorkflowStates(this, filter.AllStates, true);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return GetDocumentsButtonActions(this, false);
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return GetDocumentsDropDownActions(this, false);
        }

        [RequiresPermission("AvoidRecord")]
        public virtual ActionResult AvoidRecord()
        {
            return null;
        }

        protected override IList<ListAction> GetFormActions(DocumentFormViewModel model)
        {
            var actions = new List<ListAction>();

            // Si el documento no esta bloqueado, o el que lo ha bloqueado es el usuario actual Y tiene permiso para editar
            if ((!model.Item.IsLocked || model.Item.LockedBy == HttpContext.User.Identity.Name || (HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser)))
                && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit" }) && AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, model.Item)
                && (model.Item.Parent != null && model.Item.Parent as Folder != null && !(model.Item.Parent as Folder).IsClosed)) // No pertenece a un expediente o carpeta cerrada
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Code, version = model.Item.VersionLabel }));

                AddViewAndEditAction(model.Item, actions);
            }

            if (model.Item.IsLocked && ((AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Unlock" }) || model.Item.LockedBy == HttpContext.User.Identity.Name || HttpContext.User.IsInRole(Role.Admin)) || (HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser))))
            {
                actions.Add(new ListAction("UnLock", this.Resource("Document, UnLock"), new { Id = model.Item.Code }));
            }
            else
            {
                if (!model.Item.IsLocked && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Lock" }) && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit" }))
                {
                    actions.Add(new ListAction("Lock", this.Resource("Document, Lock"), new { Id = model.Item.Code }));
                }
            }

            if (DocumentSettings.HasRecords)
            {
                if (!model.Item.IsRecord && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_ConvertToRecord" }))
                {
                    if (((DocumentType)model.Item.EntityType).Record && !model.Item.IsDraft)
                    {
                        actions.Add(new ListAction("DocumentToRecord", this.Resource("Document, ConvertToRercord"), this.Resource("Document, ConvertToRecordAlert"), new { Id = model.Item.Code }));
                    }
                }
                else
                {
                    if (model.Item.IsRecord && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit", "Document_AvoidRecord" }, AccessCheckOperators.And) && !model.Item.Folder.IsClosed)
                    {
                        actions.Add(new ListAction("RecordToDocument", this.Resource("Document, AvoidRecord"), new { Id = model.Item.Code }));
                    }
                }
            }

            if (!model.Item.IsDraft && !model.Item.IsRecord && !model.Item.IsArchived && !model.Item.Folder.IsClosed &&
                (!model.Item.IsLocked || (model.Item.IsLocked && model.Item.LockedBy == HttpContext.User.Identity.Name))  // Y no esta bloqueado
                && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.Identity.Name == model.Item.Author || AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit", "Document_Delete" }))
                && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit" }))  // Y tengo permiso EDITAR              
            {
                actions.Add(new ListAction("ConvertToDraft", this.Resource("Document, ConvertToDraft"), this.Resource("Document, ConvertToDraftAlert"), new { Id = model.Item.Code }));
            }

            if (HttpContext.User.IsInRole(Role.SuperUser) || (!model.Item.Folder.IsClosed && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Delete" }) && AuthorizationService.CheckStaticAccess("Delete", HttpContext.User, model.Item)))
            {
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), string.Format("{0} {1} {2}", this.Resource("Core, AlertDelete"), this.Resource("Document, AlertReferences"), this.Resource("Core, AlertTasks")), new { Id = model.Item.Code }));
            }

            return actions;
        }

        private void AddViewAndEditAction(Document document, List<ListAction> actions)
        {
            var mainFileType = DocumentService.ShowViewAndEditButton(document);
            var actionToPerfom = string.Empty;

            switch (mainFileType)
            {
                case DocumentMainFileType.Swf:
                    actionToPerfom = "ViewAndEditFlash";
                    break;
                case DocumentMainFileType.Tif:
                case DocumentMainFileType.Mht:
                case DocumentMainFileType.Mail:
                case DocumentMainFileType.Pdf:
                    actionToPerfom = "ViewAndEditPdf";
                    break;
                case DocumentMainFileType.Image:
                    actionToPerfom = "ViewAndEditImage";
                    break;
                case DocumentMainFileType.PlainText:
                    actionToPerfom = "ViewAndEditPlainText";
                    break;
                //case DocumentMainFileType.Tif:
                //    actionToPerfom = "ViewAndEditTif";
                //    break;
                case DocumentMainFileType.Multimedia:
                    actionToPerfom = "ViewAndEditMultimedia";
                    break;
                case DocumentMainFileType.Document:
                    actionToPerfom = "ViewAndEditDocument";
                    break;
                default:
                    actionToPerfom = "ViewAndEditImage";
                    break;
            }
            if (actionToPerfom != string.Empty)
            {
                actions.Add(new ListAction(actionToPerfom, this.Resource("Core, ViewAndEdit"), new { Id = document.Code }));
            }

        }

        protected override ListAction GetCancelAction(DocumentFormViewModel model)
        {
            if (model.Item != null && model.Item.Parent != null)
            {
                if (typeof(CaseFolder).IsAssignableFrom(model.Item.Parent.GetType()))
                {
                    return new ListAction("Contents", this.Resource("Core, BackTo", this.Resource("Document, Browser").ToLower()), new { controller = "CaseFolders", Id = model.Item.Parent != null ? model.Item.Parent.Id : Guid.Empty });
                }
            }

            return new ListAction("Explore", this.Resource("Core, BackTo", this.Resource("Document, Browser").ToLower()), new { controller = "Browser", Id = model.Item.Parent != null ? model.Item.Parent.Id : Guid.Empty });
        }

        /// <summary>
        /// Establece las pestaï¿½as de la derecha de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(DocumentFormViewModel model)
        {
            if (!model.IsNew())
            {
                var document = this.DocumentService.GetDocument(model.Id);

                return GetDocumentFormRightTabs(this, document, string.Empty);
            }

            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(DocumentFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(DocumentFormViewModel model)
        {
            var actions = (List<RelatedActionsGroup>)GetDocumentCommonOperations(this, model.Item, this.HttpContext.User.Identity.Name, model.ShowMenuOtherDocuments);

            return actions;
        }

        /// <summary>
        /// Establece las pestaï¿½as de la derecha de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListRightTabs(DocumentListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(DocumentListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override PageInfo GetPageInfo(DocumentFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("Document, Document"), this.Resource("Core, New")) : this.Resource("Document, Document") + ", " + model.Item.Title.SingleString,
                Header = this.Resource("Document, Document"),
                SubHeader = this.Resource("Document, Document")
            };
        }

        protected override bool ValidateLastUpdate(DocumentFormViewModel model, Document item)
        {
            if (item.DateModified > model.LastUpdate)
                return false;
            return base.ValidateLastUpdate(model, item);
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult MultipleDelete()
        {
            // Obtener documentos seleccionados
            var documents = new List<Document>();
            documents.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocument(x), this);
            documents = documents.Where(x => x != null).ToList();

            // Lista de mensajes de respuesta
            var messages = new List<ErrorResult>();

            // Si estoy borrando documentos de un expediente, 
            // hay que saber si se esta borrando un documento o una referencia
            CaseFolder caseFolder = null;
            var currentFolder = ValueProvider.GetValue("currentFolder");

            if (currentFolder != null)
            {
                var caseFolderId = currentFolder.AttemptedValue;

                if (caseFolderId.IsGuid())
                {
                    caseFolder = DocumentService.GetCaseFolder(new Guid(caseFolderId));
                }
            }

            var errorMessage = "";

            // Borrado de documentos seleccionados
            foreach (var doc in documents)
            {
               
                try
                {
                    var url = HttpContext.Request.Url.ToString();
                    if (url.Contains("includeRemoved=true"))
                    {
                        DeleteContentQueryInBD(doc);
                    }

                    var caseFolderHolders = DocumentService.FindAllCaseFoldeHolders().Where(x => x.Document != null && x.Document.VersionSerieId == doc.VersionSerieId && x.IsReference);
                    if (caseFolderHolders != null)
                    {

                        if (caseFolderHolders != null && caseFolderHolders.Any())
                        {
                            if (caseFolder != null)
                            {
                                foreach (var holder in caseFolderHolders)
                                {
                                    var caseFolderFromHolder = DocumentService.GetCaseFolder(holder.CaseFolder.Id);
                                    caseFolder.CaseFolderHolders.Remove(holder);
                                    DocumentService.SaveCaseFolder(caseFolder, false);
                                    DocumentService.DeleteCaseFolderHolder(holder);
                                }
                            }
                            else {
                                foreach (var holder in caseFolderHolders)
                                {
                                    var caseFolderFromHolder = DocumentService.GetCaseFolder(holder.CaseFolder.Id);

                                    caseFolderFromHolder.CaseFolderHolders.Remove(holder);
                                    DocumentService.SaveCaseFolder(caseFolderFromHolder, false);
                                    DocumentService.DeleteCaseFolderHolder(holder);
                                }
                            }
                            
                        }

                    }

                    var results = new List<ErrorResult>();

                    var docVersions = DocumentService.GetAllDocumentVersions(doc.Code);
                    foreach (var document in docVersions)
                    {
                        results.Add(DocumentService.DeleteDocument(document, caseFolder));
                    }

                    if (results.Any(x => !x.IsSuccess))
                    {
                        messages.Add(new ErrorResult { IsSuccess = false, Message = this.Resource("Messages, " + results.FirstOrDefault(x => !x.IsSuccess).Message, doc.Code) });
                    }
                    else
                    {
                        messages.Add(new ErrorResult { IsSuccess = true, Message = this.Resource("Messages, " + results.First().Message) });
                    }
                }
                catch (OperationNotPossibleException ex)
                {
                    if (ex.MessageType != null && ex.MessageType == MessageType.Success)
                    {
                        messages.Add(new ErrorResult { IsSuccess = true, Message = ex.Message });
                        errorMessage = ex.Message;
                    }
                    else
                        messages.Add(new ErrorResult { IsSuccess = false, Message = ex.Message });

                }
            }

            // Mensajes resultantes
            var allSuccess = messages.All(x => x.IsSuccess);

            if (allSuccess)
            {
                if (errorMessage.IsNullOrEmpty())
                    TempData[MessageType.Success] = this.Resource("Messages, DeleteDocuments");
                else
                    TempData[MessageType.Success] = errorMessage;
            }
            else
            {
                var sb = new StringBuilder();

                if (messages.Any(x => !x.IsSuccess))
                {
                    sb.Append("Los siguientes documentos no fueron eliminados: <br><br>");

                    foreach (var m in messages.Where(x => !x.IsSuccess))
                    {
                        sb.Append(m.Message + "<br>");
                    }
                }

                TempData[MessageType.Warning] = sb.ToString();
            }

            // Retornar a la misma vista
            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        public void DeleteContentQueryInBD(StaticContent content)
        {
            var hqlAclCacheHierarchy = string.Format("delete from {1} where ChildId = '{0}' or ParentId = '{0}' ", content.Id, typeof(AclCacheHierarchy).FullName);

            var frameworkAclCacheHierarchy = new BurrowFramework();
            var sessionFactoryAclCacheHierarchy = frameworkAclCacheHierarchy.GetSessionFactory(typeof(AclCacheHierarchy));
            using (var sessionAclCacheHierarchy = sessionFactoryAclCacheHierarchy.OpenSession())
            {

                using (var transaction = sessionAclCacheHierarchy.BeginTransaction())
                {
                    sessionAclCacheHierarchy.CreateQuery(hqlAclCacheHierarchy).ExecuteUpdate();
                    transaction.Commit();
                }

                sessionFactoryAclCacheHierarchy.Close();

            }


            var hqlAclCacheEntry = string.Format("delete from {1} where contentId = '{0}'", content.Id, typeof(AclCacheEntry).FullName);

            var frameworkAclCacheEntry = new BurrowFramework();
            var sessionFactoryAclCacheEntry = frameworkAclCacheEntry.GetSessionFactory(typeof(AclCacheEntry));
            using (var sessionAclCacheEntry = sessionFactoryAclCacheEntry.OpenSession())
            {

                using (var transaction = sessionAclCacheEntry.BeginTransaction())
                {
                    sessionAclCacheEntry.CreateQuery(hqlAclCacheEntry).ExecuteUpdate();
                    transaction.Commit();
                }

                sessionFactoryAclCacheEntry.Close();

            }


            var hqlStaticContentPermission = string.Format("delete from {1} where staticContentId = '{0}'", content.Id, typeof(StaticContentPermission).FullName);

            var frameworkStaticContentPermission = new BurrowFramework();
            var sessionFactoryStaticContentPermission = frameworkStaticContentPermission.GetSessionFactory(typeof(StaticContentPermission));
            using (var sessionStaticContentPermission = sessionFactoryStaticContentPermission.OpenSession())
            {

                using (var transaction = sessionStaticContentPermission.BeginTransaction())
                {
                    sessionStaticContentPermission.CreateQuery(hqlStaticContentPermission).ExecuteUpdate();
                    transaction.Commit();
                }

                sessionFactoryAclCacheEntry.Close();

            }
        }


        [RequiresPermission("DeleteReference")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult MultipleDeleteReference()
        {
            // Obtener documentos seleccionados
            var documents = new List<Document>();
            documents.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocument(x), this);
            documents = documents.Where(x => x != null).ToList();

            // Lista de mensajes de respuesta
            var messages = new List<ErrorResult>();

            // Si estoy borrando documentos de un expediente, 
            // hay que saber si se esta borrando un documento o una referencia
            CaseFolder caseFolder = null;
            var currentFolder = ValueProvider.GetValue("currentFolder");

            if (currentFolder != null)
            {
                var caseFolderId = currentFolder.AttemptedValue;

                if (caseFolderId.IsGuid())
                {
                    caseFolder = DocumentService.GetCaseFolder(new Guid(caseFolderId));
                }
            }

            var errorMessage = "";

            // Borrado de documentos seleccionados
            foreach (var doc in documents)
            {
                try
                {
                    var results = new List<ErrorResult>();

                    var docVersions = DocumentService.GetAllDocumentVersions(doc.Code);
                    foreach (var document in docVersions)
                    {
                        results.Add(DocumentService.DeleteDocumentReference(document, caseFolder));
                    }

                    if (results.Any(x => !x.IsSuccess))
                    {
                        messages.Add(new ErrorResult { IsSuccess = false, Message = this.Resource("Messages, " + results.FirstOrDefault(x => !x.IsSuccess).Message, doc.Code) });
                    }
                    else
                    {
                        messages.Add(new ErrorResult { IsSuccess = true, Message = this.Resource("Messages, " + results.First().Message) });
                    }
                }
                catch (OperationNotPossibleException ex)
                {
                    if (ex.MessageType != null && ex.MessageType == MessageType.Success)
                    {
                        messages.Add(new ErrorResult { IsSuccess = true, Message = ex.Message });
                        errorMessage = ex.Message;
                    }
                    else
                        messages.Add(new ErrorResult { IsSuccess = false, Message = ex.Message });

                }
            }

            // Mensajes resultantes
            var allSuccess = messages.All(x => x.IsSuccess);

            if (allSuccess)
            {
                if (errorMessage.IsNullOrEmpty())
                    TempData[MessageType.Success] = this.Resource("Messages, DeleteDocumentsReference");
                else
                    TempData[MessageType.Success] = errorMessage;
            }
            else
            {
                var sb = new StringBuilder();

                if (messages.Any(x => !x.IsSuccess))
                {
                    sb.Append("Las siguientes referencias no fueron eliminadas: <br><br>");

                    foreach (var m in messages.Where(x => !x.IsSuccess))
                    {
                        sb.Append(m.Message + "<br>");
                    }
                }

                TempData[MessageType.Warning] = sb.ToString();
            }

            // Retornar a la misma vista
            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }





        [RequiresPermission("Archive")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleArchive()
        {
            var documents = new List<Document>();

            documents.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocument(x), this);

            foreach (var doc in documents)
            {
                DocumentService.ArchiveDocument(doc);
            }

            TempData[MessageType.Success] = this.Resource("Document, ArchivedDocuments");

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        [RequiresPermission("Archive")]
        public ActionResult Archive(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            CheckPermission(model.Item, ContentPermissionType.Edit);

            DocumentService.ArchiveDocument(model.Item);

            TempData[MessageType.Success] = this.Resource("Document, ArchivedDocument");

            return RedirectToAction("Show", "Documents", new { Id = model.Item.Id });
        }

        [RequiresPermission("Archive")]
        public ActionResult Unarchive(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            model.Item.IsArchived = false;

            DocumentService.SaveDocument(model.Item, false);

            TempData[MessageType.Success] = this.Resource("Document, UnarchivedDocument");

            return RedirectToAction("Show", "Documents", new { Id = model.Item.Id });
        }

        [RequiresPermission("Archive")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleUnarchive()
        {
            var documents = new List<Document>();

            documents.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocument(x), this);

            foreach (var doc in documents)
            {
                DocumentService.UnArchiveDocument(doc);
            }

            TempData[MessageType.Success] = this.Resource("Document, UnarchivedDocuments");

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        [RequiresPermission("Lock")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleLock()
        {
            var documents = new List<Document>();

            documents.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocument(x), this);

            foreach (var doc in documents)
            {
                DocumentService.LockDocument(doc);
            }

            TempData[MessageType.Success] = this.Resource("Document, LockedDocuments");

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        [RequiresPermission("Unlock")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleUnlock()
        {
            var documents = new List<Document>();

            documents.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocument(x), this);

            var numUnlockeds = 0;

            foreach (var doc in documents)
            {
                // Solo podrï¿½ desbloquearlo el usuario que lo bloqueï¿½ o quien tenga permiso para desbloquear
                if (doc.IsLocked && (doc.LockedBy == HttpContext.User.Identity.Name || AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Unlock" })))
                {
                    DocumentService.UnlockDocument(doc);
                    numUnlockeds++;
                }
            }

            if (numUnlockeds > 0)
            {
                TempData[MessageType.Success] = this.Resource("Document, UnlockedDocuments", numUnlockeds);
            }
            else
            {
                TempData[MessageType.Error] = "No se ha desbloqueado ningún documento";
            }

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }


        [RequiresPermission("Edit")]
        public ActionResult MultipleReferences(CaseFolderRelationFormViewModel model, string Code)
        {
            var documentSettings = Adapting.Document.DocumentSettings.Current;
            var CodeHolder = documentSettings.CodeHolderForReferenceMultiple;
            DocumentFormViewModel modell = new DocumentFormViewModel();
            var Doc = this.DocumentService.GetDocument(Code);
            string registroMsg = string.Empty;
            int countError = 0;

            if (Doc != null)
            {
                if (DocumentService.IsGreaterThanLimit(model.Targets.Count()))
                {
                    var key = ConfigurationManager.AppSettings["LimitFormActionsMultiples"];
                    if (!string.IsNullOrEmpty(key))
                    {
                        TempData[MessageType.Error] += $"Se supero el limite ({key})";
                    }
                    else
                    {
                        TempData[MessageType.Error] += this.Resource("Messages, NotMoveToLimit");
                        //TempData[MessageType.Error] += this.Resource("Messages, NotMoveToLimit");
                    }

                    return RedirectToAction("Show", "Documents", new { Id = Doc.Id, area = "Document" });
                }

                foreach (var expt in model.Targets)
                {
                    Boolean success = false;
                    string errorMessage = string.Empty;
                    int count = 0;

                    if (expt is CaseFolder)
                    {
                        if (expt.IsClosed)
                        {
                            registroMsg = registroMsg + string.Format("{0} : {1} [{2}]  esta cerrado <br>", this.Resource("Messages, TheExpedient"), expt.Name.ToString(), expt.Code.ToString());
                            countError++;
                            continue;
                        }

                        if (expt.CaseFolderHolders != null && expt.CaseFolderHolders.Count() != 0)
                        {
                            var docHolder = expt.CaseFolderHolders.FirstOrDefault(x => x.Document.Id == Doc.Id);

                            if (docHolder != null)
                            {
                                registroMsg = registroMsg + string.Format(this.Resource("Messages, DocumentExistsReferencesExp") + " {0} [{1}] <br>", expt.Name.ToString(), expt.Code.ToString());
                                countError++;
                                continue;
                            }
                        }

                        var CaseFolderElements = GetFolderElementByCaseFolderRegex(CodeHolder, expt);

                        foreach (var item in CaseFolderElements.OrderBy(x => x.Name))
                        {
                            if (success) break;

                            var holder = new CaseFolderHolder
                            {
                                Document = null,
                                CaseFolder = DocumentService.GetCaseFolder(expt.Id),
                                CaseFolderElement = item,
                                IsReference = false,
                                IsLabeled = false
                            };

                            string msg = ValidateReferenceCaseFolderHolder(expt, holder, Doc);


                            if (msg == string.Empty)
                            {
                                holder.Document = Doc;
                                holder.IsReference = true;

                                if (expt.CaseFolderHolders == null) expt.CaseFolderHolders = new List<CaseFolderHolder>();
                                expt.CaseFolderHolders.Add(holder);
                                expt.DateModified = DateTime.Now;
                                DocumentService.SaveCaseFolder(expt, false);

                                //Se registra en auditoria la accion de referenciar
                                AuditService.RegisterEntityAction(EventAction.Reference, HttpContext.User, holder.Document, holder.Document.Id, string.Format("Referenciado en el expediente: {0} [{1}] - Documento esperado: {2} [{3}]", holder.CaseFolder.Name, holder.CaseFolder.Code, holder.CaseFolderElement.Name, holder.CaseFolderElement.Code));
                                success = true;
                                count++;
                                registroMsg = registroMsg + string.Format("Documento referenciado con Éxito en el expediente: {0} [{1}] <br>", expt.Name.ToString(), expt.Code.ToString());
                            }
                            else
                            {
                                errorMessage = errorMessage + string.Format("{0} [{1}] : {2} <br>", expt.Name, expt.Code, msg);

                            }

                        }

                        if (CaseFolderElements.Count() == 0)
                        {
                            registroMsg = registroMsg + string.Format("No se encontro Holder que coincida con la expresión: {0}, en el expediente: {1} [{2}]  <br> ", CodeHolder.ToString(), expt.Name.ToString(), expt.Code.ToString());
                            countError++;
                        }

                        if (count == 0 && !string.IsNullOrEmpty(errorMessage))
                        {
                            registroMsg = registroMsg + errorMessage;
                            countError++;
                        }
                    }
                }

                if (model.Targets.Count() == 0)
                {
                    TempData[MessageType.Error] = this.Resource("Messages, NotFoundTheFolders");
                }
                else if (countError == 0 && model.Targets.Count() > 0)
                {
                    TempData[MessageType.Success] = registroMsg;
                }
                else if (countError == model.Targets.Count())
                {
                    TempData[MessageType.Error] = registroMsg;
                }
                else
                {
                    TempData[MessageType.Warning] = registroMsg;
                }

                return RedirectToAction("Show", "Documents", new { Id = Doc.Id, area = "Document" });
            }
            else
            {
                TempData[MessageType.Error] = this.Resource("Messages, DocumentWasNotFound");
                return RedirectToAction("Explore", "Browser", new { Id = model });
            }

        }

        public List<CaseFolderElement> GetFolderElementByCaseFolderRegex(string codeHolder, CaseFolder expediente)
        {
            var list = new List<CaseFolderElement>();

            var caseFolderType = expediente.EntityType as CaseFolderType;
            var elements = caseFolderType.CaseFolderElements.ToList();

            try
            {
                foreach (var e in elements)
                {
                    if (Regex.IsMatch(e.Code, codeHolder))
                    {
                        list.Add(e);
                    }
                }
            }
            catch (Exception)
            {

            }

            return list;
        }


        [RequiresPermission("Lock")]
        [AcceptVerbs(HttpVerbs.Get)]
        public virtual ActionResult Lock(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            DocumentService.LockDocument(model.Item);
            var msg = this.HttpContext.Request.QueryString["auditValue"];
            if (!string.IsNullOrEmpty(msg))
            {
                AuditService.RegisterAccionWithMotive(this.User, model.Item, EventAction.Unlock,
                                                      this.Resource("Core,MsgAuditAction",
                                                                    this.Resource("Document, lock"), msg));
            }
            return RedirectToAction("Show", "Documents", new { Id = model.Id, area = "Document" });
        }

        [RequiresPermission("")]
        public virtual ActionResult UnLock(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            // Solo podrï¿½ desbloquearlo el usuario que lo bloqueï¿½ o quien tenga permiso para desbloquear
            if (model.Item.LockedBy == HttpContext.User.Identity.Name || AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Unlock" }))
            {
                DocumentService.UnlockDocument(model.Item);
                //se registra en auditoria sin solicitar mensaje #3329
                AuditService.RegisterAccionWithMotive(this.User, model.Item, EventAction.Unlock, this.Resource("Core,MsgAuditAction", this.Resource("Document, Unlock"), string.Empty));
            }

            return RedirectToAction("Show", "Documents", new { Id = model.Id, area = "Document" });
        }

        [RequiresPermission("Copy")]
        public ActionResult CopyTo(DocumentListViewModel model)
        {
            var docsLocked = model.Items.Where(d => d.IsLocked && d.LockedBy != HttpContext.User.Identity.Name && !(HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser)));
            if (docsLocked.Any())
            {
                model.Items = from item in model.Items
                              join item2 in docsLocked on item equals item2 into g
                              from joinedItem in g.DefaultIfEmpty()
                              where joinedItem == null
                              select item;
                foreach (var docLocked in docsLocked)
                {
                    TempData[MessageType.Warning] = this.Resource("Document, NotMoveDocumentLocked", docLocked.Code);
                }
            }
            else
            {
                TempData[MessageType.Success] = this.Resource("Messages, CopyOK");
            }
            var folder = model.DestinationFolder as Folder;

            if (folder != null && folder.IsClosed)
            {
                TempData[MessageType.Error] = "Disculpe, no se pueden agregar documentos a una carpeta cerrada";

                return RedirectToAction("Explore", "Browser", new { Id = model.Items.ToList()[0].Folder.Id });
            }

            foreach (var document in model.Items)
            {
                CopyDocument(model, document);
            }

            

            if (model.DestinationFolder as CaseFolder != null)
            {
                return RedirectToAction("CaseFolderExplore", "Browser", new { Id = model.DestinationFolder.Code });
            }

            return RedirectToAction("Explore", "Browser", new { Id = model.DestinationFolder.Code });
        }

        private Document CopyDocument(DocumentListViewModel model, Document document)
        {
            var user = HttpContext.User;
            var documentCopy = DocumentService.CreateAndSaveDocumentCopy(document, (Folder)model.DestinationFolder, user);

            // Duplicamos los permisos
            AuthorizationService.DuplicateContentPermissions(document, documentCopy);

            return documentCopy;
        }

        [RequiresPermission("Edit")]
        public ActionResult MultipleRestoreDocuments(DocumentListViewModel model)
        {
            var documents = new List<Document>();

            documents.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocument(x), this);

            var error = false;

            foreach (var doc in documents)
            {
                if (doc.IsRemoved)
                {
                    if (AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User,
                        doc))
                    {
                        string input = doc.Description?.SingleString ?? "";
                        string codigoOriginal = "";

                        var match = Regex.Match(input, @" Entidad enviada a papelera de reciclaje con codificación:\s*\[(.*?)\]");
                        if (match.Success)
                        {
                            codigoOriginal = match.Groups[1].Value; // Esto será el valor dentro de los corchetes
                            input = Regex.Replace(input, @" Entidad enviada a papelera de reciclaje con codificación:\s*\[.*?\]", $"Entidad recuperada de papelera con codificación: [{codigoOriginal}]", RegexOptions.IgnoreCase).Trim();
                        }
                        var currentCulture = Thread.CurrentThread.CurrentCulture.ToString();
                        doc.Description = new CultureString(currentCulture, input);
                        doc.Code = codigoOriginal;
                        doc.IsRemoved = false;
                    }
                    else
                    {
                        error = true;
                    }
                }
            }


            if (error)
                TempData[MessageType.Warning] = "No tiene permiso para restaurar algunos contenidos.";
            else
                TempData[MessageType.Success] = this.Resource("Core, RestoredContents");

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }


        private string ValidateReferenceCaseFolderHolder(CaseFolder caseFolder, CaseFolderHolder holder, Document document)
        {
            if (holder == null)
            {
                return "No se ha indicado el hueco a validar";
            }

            if (document == null)
            {
                return "No se ha indicado el documento a validar";
            }

            if (caseFolder == null)
            {
                return "No se ha indicado el expediente";
            }

            PersistentUtil.Inicialize(holder.CaseFolderElement);

            PersistentUtil.Inicialize(document.EntityType);

            if (caseFolder.HasPendingPrerequisites(holder.CaseFolderElement))
            {
                return string.Format("No se puede adjuntar este documento hasta que no se adjunte el documento del hueco {0} ({1})", holder.CaseFolderElement.Prerequisite.Name, holder.CaseFolderElement.Prerequisite.Code);
            }

            if (holder.CaseFolderElement != null && caseFolder.CaseFolderHolders != null && holder.CaseFolderElement.Cardinality > 0)
            {
                var num = 0;
                try
                {
                    num = caseFolder.CaseFolderHolders.Count(x => x.CaseFolderElement.Id == holder.CaseFolderElement.Id);
                }
                catch (Exception)
                {
                    return string.Format("Ocurrio un problema en: {0} [1]", caseFolder.Name, caseFolder.Code);
                }

                if (num >= holder.CaseFolderElement.Cardinality)
                {
                    return string.Format("Hueco completo: {0} [1]", holder.CaseFolderElement.Name, holder.CaseFolderElement.Code);
                }

            }

            return string.Empty;
        }

        private string ValidateCaseFolderHolder(CaseFolder caseFolder, CaseFolderHolder holder, Document document)
        {
            if (holder == null)
            {
                return "No se ha indicado el hueco";
            }

            if (document == null)
            {
                return "No se ha indicado el documento a validar";
            }

            if (caseFolder == null)
            {
                return "No se ha indicado el expediente";
            }

            if (caseFolder.IsClosed)
            {
                return "No se pueden mover documentos a un expediente cerrado.";
            }

            PersistentUtil.Inicialize(holder.CaseFolderElement);

            PersistentUtil.Inicialize(document.EntityType);


            if (holder.CaseFolderElement != null && holder.CaseFolderElement.HideRoles != null && holder.CaseFolderElement.HideRoles.Any())
            {
                foreach (Role role in holder.CaseFolderElement.HideRoles)
                {
                    if ((this.User != null &&
                         this.User.IsInRole(role.Code)) || role.Code == Role.All)
                    {
                        return "Hueco bloqueado: No puede crear documento en este hueco.";
                    }
                }
            }

            if (holder.CaseFolderElement != null &&
                caseFolder.CaseFolderHolders != null &&
                holder.CaseFolderElement.Cardinality > 0 &&
                caseFolder.CaseFolderHolders.Count(x => x.CaseFolderElement.Id == holder.CaseFolderElement.Id) >=
                holder.CaseFolderElement.Cardinality)
            {
                return "Hueco completo: No puede crear mas documentos en este hueco.";
            }

            if (!((DocumentType)document.EntityType).IsEqualsOrIsChildType(holder.CaseFolderElement.DocumentType))
            {
                if (!DocumentSettings.ChangeDocTypeOnHolder)
                {
                    return this.Resource("Messages, WrongDocumentType");
                }
            }

            if (caseFolder.HasPendingPrerequisites(holder.CaseFolderElement))
            {
                return string.Format("No se puede adjuntar este documento hasta que no se adjunte el documento del tipo esperado: {0} ({1})", holder.CaseFolderElement.Prerequisite.Name, holder.CaseFolderElement.Prerequisite.Code);
            }

            return string.Empty;
        }

        [RequiresPermission("New")]
        public ActionResult MoveToLinkHolder(DocumentListViewModel model)
        {
            var destinationCaseFolder = DocumentService.GetCaseFolder(model.CaseFolderId);

            var holder = new CaseFolderHolder
            {
                Document = null,
                CaseFolder = destinationCaseFolder,
                CaseFolderElement = DocumentService.GetCaseFolderElement(model.CaseFolderElementId),
                IsReference = false,
                IsLabeled = false
            };


            var errorMessage = ValidateCaseFolderHolder(destinationCaseFolder, holder, model.DocumentToLink);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                TempData[MessageType.Error] = errorMessage;
            }
            else
            {
                string changedType = "";

                if (!(model.DocumentToLink.EntityType).IsEqualsOrIsChildType(holder.CaseFolderElement.DocumentType))
                {
                    var result = DocumentService.ChangeDocumentType(model.DocumentToLink, holder.CaseFolderElement.DocumentType);

                    if (result.IsSuccess)
                    {
                        changedType = this.Resource("Messages, ChangeDocumentTypeOK") + ". ";
                    }
                    else
                    {
                        TempData[MessageType.Error] = result.Message;

                        if (!string.IsNullOrEmpty(model.ActionToRedirect))
                        {
                            return Redirect(model.ActionToRedirect);
                        }

                        return RedirectToAction("CaseFolderExplore", "Browser", new { Id = model.CurrentFolder.Id });
                    }
                }
                DocumentService.MoveToCaseFolderHolder(model.DocumentToLink, holder, destinationCaseFolder, false);

                TempData[MessageType.Success] = changedType + this.Resource("Messages, MoveOK");
            }

            if (!string.IsNullOrEmpty(model.ActionToRedirect))
            {
                return Redirect(model.ActionToRedirect);
            }

            return RedirectToAction("Show", "Documents", new { Id = model.DocumentToLink.Code });
        }

        [RequiresPermission("New")]
        public ActionResult MoveDocumentToCaseFolder(DocumentListViewModel model)
        {
            var errorMessage = MoveDocumentToCaseFolder(model.DocumentToLink, (CaseFolder)model.CurrentFolder);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                TempData[MessageType.Error] = errorMessage;
            }
            else
            {
                TempData[MessageType.Success] = this.Resource("Messages, MoveOK");
            }

            /*if (!string.IsNullOrEmpty(model.GoUrl))
            {
                model.ActionToRedirect = System.Web.HttpUtility.UrlDecode(model.GoUrl);

            }*/
            return Redirect(HttpContext.Request.UrlReferrer.ToString());
            //return RedirectToAction("Show", "Documents", new { Id = model.DocumentToLink.Code });
        }

        private string CopyDocumentToCaseFolder(Document doc, CaseFolder casefolder)
        {
            var errorMessage = ValidateMoveAndCopyDocumentToFolder(doc, casefolder);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                return errorMessage;
            }

            var allDocumentVersions = DocumentService.GetAllDocumentVersions(doc.Code);

            foreach (var docu in allDocumentVersions)
            {
                docu.Parent = casefolder;
                DocumentService.SaveDocument(docu, true);
            }

            return string.Empty;
        }
        private string MoveDocumentToCaseFolder(Document doc, CaseFolder casefolder)
        {
            var errorMessage = ValidateMoveAndCopyDocumentToFolder(doc, casefolder);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                return errorMessage;
            }

            DocumentService.MoveDocumentToCaseFolder(casefolder, new List<Document> { doc }, null);

            return string.Empty;
        }

        [RequiresPermission("Copy")]
        public ActionResult CopyDocumentToCaseFolder(DocumentListViewModel model)
        {
            var errorMessage = ValidateMoveAndCopyDocumentToFolder(model.DocumentToLink, (CaseFolder)model.CurrentFolder);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                TempData[MessageType.Error] = errorMessage;
            }
            else
            {
                var copy = CopyDocument(model, model.DocumentToLink);
                copy.Parent = model.CurrentFolder;

                TempData[MessageType.Success] = this.Resource("Messages, CopyOK");
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
                //return RedirectToAction("Show", "Documents", new { Id = copy.Code });
            }
            return Redirect(HttpContext.Request.UrlReferrer.ToString());
            //return RedirectToAction("CaseFolderExplore", "Browser", new { Id = model.CurrentFolder.Id });
        }

        private string ValidateMoveAndCopyDocumentToFolder(Document document, CaseFolder caseFolder)
        {
            if (document == null)
            {
                return "No se ha indicado el documento a validar";
            }

            if (caseFolder == null)
            {
                return "No se ha indicado el expediente";
            }
            if (caseFolder.IsClosed)
            {
                return "No se pueden mover documentos a un expediente cerrado.";
            }
            return string.Empty;
        }

        [RequiresPermission("New")]
        public ActionResult ReferenceToLinkHolder(DocumentListViewModel model)
        {
            var holder = new CaseFolderHolder
            {
                Document = null,
                CaseFolder = DocumentService.GetCaseFolder(model.CaseFolderId),
                CaseFolderElement = DocumentService.GetCaseFolderElement(model.CaseFolderElementId),
                IsReference = false,
                IsLabeled = false
            };

            var errorMessage = ValidateReferenceCaseFolderHolder((CaseFolder)model.CurrentFolder, holder, model.DocumentToLink);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                TempData[MessageType.Error] = errorMessage;
            }
            else
            {
                /*string changedType = "";

                if (!(model.DocumentToLink.EntityType).IsEqualsOrIsChildType(model.Holder.CaseFolderElement.DocumentType))
                {
                    var result = DocumentService.ChangeDocumentType(model.DocumentToLink, model.Holder.CaseFolderElement.DocumentType);

                    if (result.IsSuccess)
                    {
                        changedType = this.Resource("Messages, ChangeDocumentTypeOK") + ". ";
                    }
                    else
                    {
                        TempData[MessageType.Error] = result.Message;
                        return RedirectToAction("CaseFolderExplore", "Browser", new { Id = model.CurrentFolder.Id });
                    }
                }*/

                holder.Document = model.DocumentToLink;
                holder.IsReference = true;

                holder.CaseFolder.DateModified = DateTime.Now;
                DocumentService.SaveCaseFolder(holder.CaseFolder, false);
                DocumentService.SaveCaseFolderHolder(holder);

                TempData[MessageType.Success] = /*changedType +*/ this.Resource("Messages, LinkedOK");

                //Se registra en auditoria la acciï¿½n de referenciar
                AuditService.RegisterEntityAction(EventAction.Reference, HttpContext.User, holder.Document, holder.Document.Id, string.Format("Referenciado en el expediente: {0} [{1}] - Documento esperado: {2} [{3}]", holder.CaseFolder.Name, holder.CaseFolder.Code, holder.CaseFolderElement.Name, holder.CaseFolderElement.Code));
            }

            //SaveTempFile(model);
            if (!string.IsNullOrEmpty(model.ActionToRedirect))
            {
                return Redirect(model.ActionToRedirect);
            }

            return RedirectToAction("CaseFolderExplore", "Browser", new { Id = model.CurrentFolder.Id });
        }


        [RequiresPermission("Copy")]
        public ActionResult CopyToLinkHolder(DocumentListViewModel model)
        {
            var holder = new CaseFolderHolder
            {
                Document = null,
                CaseFolder = DocumentService.GetCaseFolder(model.CaseFolderId),
                CaseFolderElement = DocumentService.GetCaseFolderElement(model.CaseFolderElementId),
                IsReference = false,
                IsLabeled = false
            };

            var errorMessage = ValidateCaseFolderHolder((CaseFolder)model.CurrentFolder, holder, model.DocumentToLink);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                TempData[MessageType.Error] = errorMessage;
            }
            else
            {
                var documentCopy = CopyDocument(model, model.DocumentToLink);

                string changedType = "";

                if (!(documentCopy.EntityType).IsEqualsOrIsChildType(holder.CaseFolderElement.DocumentType))
                {
                    var result = DocumentService.ChangeDocumentType(documentCopy, holder.CaseFolderElement.DocumentType);

                    if (result.IsSuccess)
                    {
                        changedType = this.Resource("Messages, ChangeDocumentTypeOK") + ". ";
                    }
                    else
                    {
                        TempData[MessageType.Error] = result.Message;
                        DocumentService.DeleteDocument(documentCopy);
                        return RedirectToAction("CaseFolderExplore", "Browser", new { Id = model.CurrentFolder.Id });
                    }
                }
                holder.Document = documentCopy;
                holder.IsReference = false;

                DocumentService.SaveCaseFolderHolder(holder);

                TempData[MessageType.Success] = changedType + this.Resource("Messages, CopyOK");
                if (!string.IsNullOrEmpty(model.ActionToRedirect))
                {
                    return Redirect(model.ActionToRedirect);
                }
                return RedirectToAction("Show", "Documents", new { Id = documentCopy.Code });
            }

            if (!string.IsNullOrEmpty(model.ActionToRedirect))
            {
                return Redirect(model.ActionToRedirect);
            }
            return RedirectToAction("CaseFolderExplore", "Browser", new { Id = model.CurrentFolder.Id });
        }

        [RequiresPermission("Move")]
        public ActionResult MoveTo(DocumentListViewModel model)
        {
            TempData[MessageType.Success] = this.Resource("Messages, MoveOK") + string.Format(" ({0} {1}).", model.Items.Count(), this.Resource("Document, Documents"));

            var actionToExecute = RedirectToAction("Explore", "Browser", new { Id = model.DestinationFolder.Code });

            if (model.Items.Any() && !DocumentService.IsGreaterThanLimit(model.Items.Count()))
            {
                if (model.DestinationFolder is CaseFolder destinationCasefolder)
                {
                    if (!destinationCasefolder.IsClosed)
                    {
                        if (model.Light)
                        {
                            DocumentService.MoveDocumentToCaseFolderLight(destinationCasefolder, model.Items);
                        }
                        else
                        {
                            DocumentService.MoveDocumentToCaseFolder(destinationCasefolder, model.Items, "[code]");
                        }
                    }
                    else
                    {
                        TempData[MessageType.Error] = this.Resource("Document, NotMoveToCasefolderClosed");
                    }

                    return model.Items.Count() > 1
                        ? RedirectToAction("Contents", "CaseFolders", new { Id = destinationCasefolder.Code })
                        : RedirectToAction("Show", "Documents", new { Id = model.Items.First().Code });
                }

                actionToExecute = model.Items.Count() > 1
                    ? RedirectToAction("Explore", "Browser", new { Id = model.DestinationFolder.Code })
                    : RedirectToAction("Show", "Documents", new { Id = model.Items.First().Code });

                if (!model.DestinationFolder.Equals(model.CurrentFolder))
                {
                    if (!string.IsNullOrEmpty(DocumentSettings.MetadataCodeForDocumentTransitions))
                    {
                        var codeTransitionField =
                            model.DestinationFolder.GetFieldValue(DocumentSettings.MetadataCodeForDocumentTransitions);
                        if (codeTransitionField != null && !string.IsNullOrEmpty(codeTransitionField.Value))
                        {
                            TempData = DocumentService.MoveDocumentToFolderWithTranstions(
                                (Folder)model.DestinationFolder, model.Items, "[code]", codeTransitionField.Value,
                                this.User);
                            return actionToExecute;
                        }
                    }

                    DocumentService.MoveDocumentToFolder((Folder)model.DestinationFolder, model.Items, "[code]");
                }
            }
            else
            {
                var key = ConfigurationManager.AppSettings["LimitFormActionsMultiples"];
                if (!string.IsNullOrEmpty(key))
                {
                    TempData[MessageType.Error] = this.Resource("Messages,  NotMoveToLimit") + string.Format("({0}) permitido ({1} {2}).", key, model.Items.Count(), this.Resource("Document, Documents"));
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages,  NotMoveToLimit") + string.Format(" ({0} {1}).", model.Items.Count(), this.Resource("Document, Documents"));
                }
            }

            return actionToExecute;

        }

        [RequiresPermission("Copy")]
        public ActionResult MultipleCopyToHolder(DocumentListViewModel model)
        {
            var documentSettings = Adapting.Document.DocumentSettings.Current;

            var isvalid = ValidateMultipleActionToHolder(model);

            var actionResults = new List<MultipleMoveToHolderResult>();

            var uniqueDocCopy = string.Empty;

            if (isvalid)
            {

                var holders = model.Holders;


                foreach (var document in model.Items)
                {
                    //Busco los huecos del mismo tipo.

                    var issuccess = false;

                    string result = string.Empty;

                    foreach (var holder in holders)
                    {

                        if (!model.ChangeDocumentTypeFromHolder || !documentSettings.ChangeDocTypeOnHolder)
                        {
                            result = ValidateCaseFolderHolder(holder.CaseFolder, holder, document);
                        }


                        if (result == string.Empty)
                        {

                            var documentCopy = CopyDocument(model, document);

                            if (string.IsNullOrEmpty(uniqueDocCopy)) uniqueDocCopy = documentCopy.Code;

                            if (model.ChangeDocumentTypeFromHolder && documentSettings.ChangeDocTypeOnHolder)
                            {
                                DocumentService.ChangeDocumentType(documentCopy, holder.CaseFolderElement.DocumentType);
                            }

                            holder.Document = documentCopy;
                            holder.IsReference = false;

                            DocumentService.SaveCaseFolderHolder(holder);

                            holders.Remove(holder);

                            result = this.Resource("Document, CopyToHolderOK", document.Title.SingleString,
                                                   holder.CaseFolderElement.Name);

                            actionResults.Add(new MultipleMoveToHolderResult { Document = document, Holder = holder, IsSuccess = true, Message = result });

                            issuccess = true;

                            break;

                        }

                    }

                    if (!issuccess)
                    {
                        if (model.UsingDocFree)
                        {
                            var documentCopy = CopyDocument(model, document);

                            if (documentSettings.ChangeDocTypeOnHolder && model.NewDocTypeToDocFree != null)
                            {
                                if (documentCopy.EntityType.Id != model.NewDocTypeToDocFree.Id)
                                    DocumentService.ChangeDocumentType(documentCopy, model.NewDocTypeToDocFree);
                            }

                            CopyDocumentToCaseFolder(documentCopy, (CaseFolder)model.DestinationFolder);

                            if (string.IsNullOrEmpty(uniqueDocCopy)) uniqueDocCopy = documentCopy.Code;
                        }
                        else
                        {
                            actionResults.Add(new MultipleMoveToHolderResult { Document = document, IsSuccess = false, Message = result });
                        }
                    }
                }

                //Vemos si es un warning si se ha movido alguno y otros no

                var successCount = actionResults.Where(x => x.IsSuccess).Count();

                var errorCount = actionResults.Where(x => !x.IsSuccess).Count();

                if (model.Items.Count() == successCount)
                {
                    //Todos los documentos se han movido correctamente

                    var sbsuccess = new StringBuilder();

                    sbsuccess.AppendFormat("{0} </br>", this.Resource("Messages, CopyOK"));

                    foreach (var result in actionResults)
                    {
                        sbsuccess.AppendFormat("{0} </br>",
                                               result.Message);

                    }


                    TempData[MessageType.Success] = sbsuccess;

                }

                if (model.Items.Count() == errorCount)
                {
                    //Todos los documentos dieron error.


                    var sbErrors = new StringBuilder();

                    foreach (var result in actionResults)
                    {
                        sbErrors.Append(this.Resource("Document, CopyToHolderKO", result.Document.Title.SingleString,
                                                      result.Message));


                    }

                    isvalid = false;

                    TempData[MessageType.Error] = this.Resource("Messages, ActionErrorReason", sbErrors);

                }

                if (model.Items.Count() != successCount && model.Items.Count() != errorCount && (successCount > 0 && errorCount > 0))
                {
                    //Si se ha movido algun documento

                    var sbsuccess = new StringBuilder();

                    foreach (var result in actionResults.Where(x => x.IsSuccess))
                    {
                        sbsuccess.AppendFormat("{0} </br>",
                                               result.Message);
                    }

                    var sbErrors = new StringBuilder();

                    foreach (var result in actionResults.Where(x => !x.IsSuccess))
                    {
                        sbErrors.Append(this.Resource("Document, CopyToHolderKO", result.Document.Title.SingleString,
                                                      result.Message));

                    }

                    TempData[MessageType.Warning] = this.Resource("Document, WarningCopingToHolder", sbsuccess, sbErrors);
                }

            }

            if (isvalid)
            {
                if (model.DestinationFolder is CaseFolder)
                {
                    if (model.Items.Count() == 1 && !string.IsNullOrEmpty(uniqueDocCopy))
                        return RedirectToAction("Show", "Documents", new { Id = uniqueDocCopy });

                    return RedirectToAction("CaseFolderExplore", "Browser", new { Id = model.DestinationFolder.Id });

                }
                return RedirectToAction("Explore", "Browser", new { Id = model.DestinationFolder.Id });
            }

            if (model.CurrentFolder is CaseFolder)
            {
                if (model.Items.Count() == 1 && !string.IsNullOrEmpty(uniqueDocCopy))
                    return RedirectToAction("Show", "Documents", new { Id = uniqueDocCopy });

                return RedirectToAction("CaseFolderExplore", "Browser", new { Id = model.CurrentFolder.Id });

            }

            if (model.CurrentFolder == null)
            {
                return RedirectToAction(model.Items.FirstOrDefault().Folder is CaseFolder ? "Contents" : "Explore", model.Items.FirstOrDefault().Folder is CaseFolder ? "CaseFolders" : "Browser", new { Id = model.Items.FirstOrDefault().Folder.Id });
            }

            return RedirectToAction("Explore", "Browser", new { Id = model.CurrentFolder.Id });
        }

        private bool ValidateMultipleActionToHolder(DocumentListViewModel model)
        {
            var isvalid = true;

            var holders = model.Holders;

            //validamos

            // q se haya seleccionado por lo menos un documentos

            if (!model.Items.Any() || (model.Holders.Any() && model.UsingDocFree))
            {
                TempData[MessageType.Error] = this.Resource("Document, NoDocumentsSelected");
                return isvalid = false;
            }

            var hasDocsForHolders = false;

            var hasDocumentTypeLocked = false;

            foreach (var holder in holders)
            {
                /*var docs = model.Items.Where(x => x.EntityType.IsEqualsOrIsChildType(holder.CaseFolderElement.DocumentType));

                if (docs.Count() > 0)
                {
                    hasDocsForHolders = true;
                }*/

                hasDocsForHolders = true;
                hasDocumentTypeLocked = hasDocumentTypeLocked || holder.CaseFolderElement.DocumentType.IsLocked;

            }

            if (model.UsingDocFree)
            {
                hasDocsForHolders = true;
            }

            if (!hasDocsForHolders && !model.ChangeDocumentTypeFromHolder)
            {
                TempData[MessageType.Error] = this.Resource("Document, NoDocumentsForHolder");

                return isvalid = false;

            }

            if (hasDocumentTypeLocked)
            {
                if (model.Items.Count() > 1 || !model.ReferenceHolders)
                {
                    TempData[MessageType.Error] = this.Resource("Document, DocumentTypeLockSelectedForHolder");

                    isvalid = false;
                }
            }

            return isvalid;
        }

        [RequiresPermission("Move")]
        public ActionResult MultipleMoveToHolderLight(DocumentListViewModel model)
        {
            if (model.Holders.Count > 0) return MultipleMoveToHolder(model);

            model.Light = true;
            return MoveTo(model);
        }

        [RequiresPermission("Move")]
        public ActionResult MultipleMoveToHolder(DocumentListViewModel model)
        {
            var documentSettings = Adapting.Document.DocumentSettings.Current;
            var isvalid = ValidateMultipleActionToHolder(model);

            if (isvalid)
            {
                if ((model.DestinationFolder is CaseFolder) &&
                   !AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User, model.DestinationFolder))
                {
                    TempData[MessageType.Error] = this.Resource("Messages, ActionErrorReason", "Usted no posee permisos de edición sobre el expediente destino.");

                    if (model.Items.Count() == 1)
                        return RedirectToAction("Show", "Documents", new { Id = model.Items.First().Code });

                    return RedirectToAction("Contents", "CaseFolders", new { Id = model.DestinationFolder.Id });
                }

                if (DocumentService.IsGreaterThanLimit(model.Items.Count()))
                {
                    var key = ConfigurationManager.AppSettings["LimitFormActionsMultiples"];
                    if (!string.IsNullOrEmpty(key))
                    {
                        TempData[MessageType.Error] = $"Se supero el limite ({key}) de documentos seleccionados";
                    }
                    else
                    {
                        TempData[MessageType.Error] = "Se supero el limite de documentos seleccionados";
                    }
                    return RedirectToAction("Contents", "CaseFolders", new { Id = model.CurrentFolder.Id });
                }

                var actionResults = new List<MultipleMoveToHolderResult>();
                var holders = model.Holders;

                foreach (var document in model.Items)
                {
                    //Busco los huecos del mismo tipo.

                    var issuccess = false;
                    string result = string.Empty;

                    foreach (var holder in holders)
                    {
                        if (model.ChangeDocumentTypeFromHolder && documentSettings.ChangeDocTypeOnHolder && !model.ReferenceHolders)
                        {
                            DocumentService.ChangeDocumentType(document, holder.CaseFolderElement.DocumentType);
                        }

                        if (!model.ReferenceHolders)
                        {
                            result = ValidateCaseFolderHolder(holder.CaseFolder, holder, document);

                        }
                        else
                        {
                            result = ValidateReferenceCaseFolderHolder(holder.CaseFolder, holder, document);
                        }

                        if (result == string.Empty)
                        {
                            DocumentService.MoveToCaseFolderHolder(document, holder, holder.CaseFolder, model.ReferenceHolders);

                            holders.Remove(holder);

                            result = string.Format("Movido {0} al documento esperado {1}", document.Title.SingleString,
                                                    holder.CaseFolderElement.Name);

                            issuccess = true;
                            actionResults.Add(new MultipleMoveToHolderResult { Document = document, IsSuccess = true, Message = result, Holder = holder });
                            DocumentService.SaveDocument(document, false);
                            break;
                        }
                    }

                    if (!issuccess)
                    {
                        if (model.UsingDocFree)
                        {
                            if (documentSettings.ChangeDocTypeOnHolder && model.NewDocTypeToDocFree != null)
                            {
                                if (document.EntityType.Id != model.NewDocTypeToDocFree.Id)
                                    DocumentService.ChangeDocumentType(document, model.NewDocTypeToDocFree);
                            }

                            MoveDocumentToCaseFolder(document, (CaseFolder)model.DestinationFolder);
                        }
                        else
                        {
                            actionResults.Add(new MultipleMoveToHolderResult { Document = document, IsSuccess = false, Message = result });
                        }
                    }
                }

                //Vemos si es un warning si se ha movido alguno y otros no

                var successCount = actionResults.Where(x => x.IsSuccess).Count();
                var errorCount = actionResults.Where(x => !x.IsSuccess).Count();

                if (model.Items.Count() == successCount)
                {
                    //Todos los documentos se han movido correctamente

                    var sbsuccess = new StringBuilder();
                    sbsuccess.AppendFormat("{0} </br>", this.Resource("Messages, MoveOK"));

                    foreach (var result in actionResults)
                    {
                        sbsuccess.Append(this.Resource("Document, MoveToHolderOK", result.Document.Title.SingleString,
                                                       result.Holder.CaseFolderElement.Name));
                    }

                    TempData[MessageType.Success] = sbsuccess;

                }

                if (model.Items.Count() == errorCount)
                {
                    //Todos los documentos dieron error.

                    var sbErrors = new StringBuilder();

                    foreach (var result in actionResults)
                    {
                        sbErrors.Append(this.Resource("Document, MoveToHolderKO", result.Document.Title.SingleString,
                                                      result.Message));
                    }

                    isvalid = false;
                    TempData[MessageType.Error] = this.Resource("Messages, ActionErrorReason", sbErrors);
                }

                if (model.Items.Count() != successCount && model.Items.Count() != errorCount && (successCount > 0 && errorCount > 0))
                {
                    //Si se ha movido algun documento

                    var sbsuccess = new StringBuilder();

                    foreach (var result in actionResults.Where(x => x.IsSuccess))
                    {
                        sbsuccess.AppendFormat(this.Resource("Document, MoveToHolderOK", result.Document.Title.SingleString,
                                                       result.Holder.CaseFolderElement.Name));
                    }

                    var sbErrors = new StringBuilder();

                    foreach (var result in actionResults.Where(x => !x.IsSuccess))
                    {
                        sbErrors.AppendFormat(this.Resource("Document, MoveToHolderKO", result.Document.Title.SingleString,
                                                      result.Message));

                    }

                    TempData[MessageType.Warning] = this.Resource("Document, WarningMovingToHolder", sbsuccess, sbErrors);
                }
            }

            if (isvalid)
            {
                if (TempData.Count == 0) TempData[MessageType.Success] = this.Resource("Messages, MoveOK") + string.Format(" ({0} {1}).", model.Items.Count(), this.Resource("Document, Documents"));
                if (model.DestinationFolder is CaseFolder)
                {
                    if (model.Items.Count() == 1)
                        return RedirectToAction("Show", "Documents", new { Id = model.Items.First().Code });

                    return RedirectToAction("Contents", "CaseFolders", new { Id = model.DestinationFolder.Id });
                }
                return RedirectToAction("Explore", "Browser", new { Id = model.DestinationFolder.Id });
            }

            if (model.DestinationFolder is CaseFolder)
            {
                if (model.Items.Count() == 1)
                    return RedirectToAction("Show", "Documents", new { Id = model.Items.First().Code });

                return RedirectToAction("Contents", "CaseFolders", new { Id = model.DestinationFolder.Code });
            }

            return RedirectToAction("Explore", "Browser", new { Id = model.DestinationFolder.Code });
        }

        [RequiresPermission("Move")]
        public ActionResult MultipleMoveToHolderV2(DocumentListViewModel model)
        {
            var documentSettings = Adapting.Document.DocumentSettings.Current;
            var isvalid = ValidateMultipleActionToHolder(model);

            if (isvalid)
            {
                if ((model.DestinationFolder is CaseFolder) &&
                   !AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User, model.DestinationFolder))
                {
                    TempData[MessageType.Error] = this.Resource("Messages, ActionErrorReason", "Usted no posee permisos de edición sobre el expediente destino.");

                    if (model.Items.Count() == 1)
                        return RedirectToAction("Show", "Documents", new { Id = model.Items.First().Code });

                    return RedirectToAction("Contents", "CaseFolders", new { Id = model.DestinationFolder.Id });
                }

                if (DocumentService.IsGreaterThanLimit(model.Items.Count()))
                {
                    var key = ConfigurationManager.AppSettings["LimitFormActionsMultiples"];
                    if (!string.IsNullOrEmpty(key))
                    {
                        TempData[MessageType.Error] = $"Se supero el limite ({key}) de documentos seleccionados";
                    }
                    else
                    {
                        TempData[MessageType.Error] = "Se supero el limite de documentos seleccionados";
                    }
                    return RedirectToAction("Contents", "CaseFolders", new { Id = model.CurrentFolder.Id });
                }

                var actionResults = new List<MultipleMoveToHolderResult>();
                var holders = model.Holders;
                var holderElement = model.Holders.FirstOrDefault();

                foreach (var document in model.Items)
                {
                    string result = string.Empty;
                    CaseFolderHolder csHolder = null;

                    if (holders.Any())
                    {
                        if (document.EntityType.Code != holderElement.CaseFolderElement?.Code)
                        {

                            result = string.Format("No se pudo mover {0} al documento esperado {1} por que no son del mismo tipo, Todos los documentos deben ser del mismo tipo", document.Title.SingleString,
                                                    holderElement.CaseFolderElement?.Name);


                            TempData[MessageType.Error] = this.Resource("Messages, ActionErrorReason", result);
                            return RedirectToAction("Contents", "CaseFolders", new { Id = model.DestinationFolder.Code });
                        }

                        csHolder  = new CaseFolderHolder
                        {
                            Document = null,
                            CaseFolder = holderElement.CaseFolder,
                            CaseFolderElement = holderElement.CaseFolderElement,
                            IsReference = false,
                            IsLabeled = false
                        };
                    }
                            
                    //Busco los huecos del mismo tipo.
                    
                    var issuccess = false;

                    if (holderElement != null)
                    {
                        if (model.ChangeDocumentTypeFromHolder && documentSettings.ChangeDocTypeOnHolder && !model.ReferenceHolders)
                        {
                            DocumentService.ChangeDocumentType(document, csHolder.CaseFolderElement.DocumentType);
                        }

                        if (!model.ReferenceHolders)
                        {
                            result = ValidateCaseFolderHolder(csHolder.CaseFolder, csHolder, document);

                        }
                        else
                        {
                            result = ValidateReferenceCaseFolderHolder(csHolder.CaseFolder, csHolder, document);
                        }

                        if (result == string.Empty)
                        {
                            DocumentService.MoveToCaseFolderHolder(document, csHolder, csHolder.CaseFolder, model.ReferenceHolders);



                            result = string.Format("Movido {0} al documento esperado {1}", document.Title.SingleString,
                                                    csHolder.CaseFolderElement.Name);

                            issuccess = true;
                            actionResults.Add(new MultipleMoveToHolderResult { Document = document, IsSuccess = true, Message = result, Holder = csHolder });
                        }
                    }

                        
                    

                    if (!issuccess)
                    {
                        if (model.UsingDocFree)
                        {
                            if (documentSettings.ChangeDocTypeOnHolder && model.NewDocTypeToDocFree != null)
                            {
                                if (document.EntityType.Id != model.NewDocTypeToDocFree.Id)
                                    DocumentService.ChangeDocumentType(document, model.NewDocTypeToDocFree);
                            }

                            MoveDocumentToCaseFolder(document, (CaseFolder)model.DestinationFolder);
                        }
                        else
                        {
                            actionResults.Add(new MultipleMoveToHolderResult { Document = document, IsSuccess = false, Message = result });
                        }
                    }
                }


                //Vemos si es un warning si se ha movido alguno y otros no

                var successCount = actionResults.Where(x => x.IsSuccess).Count();
                var errorCount = actionResults.Where(x => !x.IsSuccess).Count();

                if (model.Items.Count() == successCount)
                {
                    //Todos los documentos se han movido correctamente

                    var sbsuccess = new StringBuilder();
                    sbsuccess.AppendFormat("{0} </br>", this.Resource("Messages, MoveOK"));

                    foreach (var result in actionResults)
                    {
                        sbsuccess.Append(this.Resource("Document, MoveToHolderOK", result.Document.Title.SingleString,
                                                       result.Holder.CaseFolderElement.Name));
                    }

                    TempData[MessageType.Success] = sbsuccess;

                }

                if (model.Items.Count() == errorCount)
                {
                    //Todos los documentos dieron error.

                    var sbErrors = new StringBuilder();

                    foreach (var result in actionResults)
                    {
                        sbErrors.Append(this.Resource("Document, MoveToHolderKO", result.Document.Title.SingleString,
                                                      result.Message));
                    }

                    isvalid = false;
                    TempData[MessageType.Error] = this.Resource("Messages, ActionErrorReason", sbErrors);
                }

                if (model.Items.Count() != successCount && model.Items.Count() != errorCount && (successCount > 0 && errorCount > 0))
                {
                    //Si se ha movido algun documento

                    var sbsuccess = new StringBuilder();

                    foreach (var result in actionResults.Where(x => x.IsSuccess))
                    {
                        sbsuccess.AppendFormat(this.Resource("Document, MoveToHolderOK", result.Document.Title.SingleString,
                                                       result.Holder.CaseFolderElement.Name));
                    }

                    var sbErrors = new StringBuilder();

                    foreach (var result in actionResults.Where(x => !x.IsSuccess))
                    {
                        sbErrors.AppendFormat(this.Resource("Document, MoveToHolderKO", result.Document.Title.SingleString,
                                                      result.Message));

                    }

                    TempData[MessageType.Warning] = this.Resource("Document, WarningMovingToHolder", sbsuccess, sbErrors);
                }
            }

            if (isvalid)
            {
                if (TempData.Count == 0) TempData[MessageType.Success] = this.Resource("Messages, MoveOK") + string.Format(" ({0} {1}).", model.Items.Count(), this.Resource("Document, Documents"));
                if (model.DestinationFolder is CaseFolder)
                {
                    if (model.Items.Count() == 1)
                        return RedirectToAction("Show", "Documents", new { Id = model.Items.First().Code });

                    return RedirectToAction("Contents", "CaseFolders", new { Id = model.DestinationFolder.Id });
                }
                return RedirectToAction("Explore", "Browser", new { Id = model.DestinationFolder.Id });
            }

            if (model.DestinationFolder is CaseFolder)
            {
                if (model.Items.Count() == 1)
                    return RedirectToAction("Show", "Documents", new { Id = model.Items.First().Code });

                return RedirectToAction("Contents", "CaseFolders", new { Id = model.DestinationFolder.Code });
            }

            return RedirectToAction("Explore", "Browser", new { Id = model.DestinationFolder.Code });
        }

        /// <summary>
        /// Comprueba si el cï¿½digo existe en la BD y no es el del documento que se esta editando
        /// </summary>
        /// <param name="code">Cï¿½digo a comprobar</param>
        /// <param name="oldCode">Cï¿½digo del documento que se esta editando</param>
        /// <returns></returns>  
        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {
                    return Json(false);
                }
            }

            var document = ContentService.GetContentByCode(code);

            return Json(document == null);
        }

        protected override ActionResult GetListResult(DocumentListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason", "Children", "FieldValues", "Schemas", "Parent", "Contents", "ActionNames", "IsDraft", "Name", "AclEntries", "AclCacheHierarchies",
                "Metadata", "Description", "Reference", "WorkflowStateDate", "FileAnnexes", "AnnexesFileNames", "Keywords", "VersionSerieId", "VersionDetail",
                "IsActiveVersion", "HasRelations", "IsArchived", "IsLocked", "IsRecord", "RecordDateCreated", "RecordAuthor", "RecordDateHashChecked", "RecordFile", "IsActive", "IsRegistered",
                "IsLabeled", "LabeledDate", "WorkflowName", "HasCachedAcl", "WorkflowId", "IsDocumentTypeVersionable", "ActionNames", "Language", "NoInheritPermissions", "Comments", "MetaTitle", "MetaDescription",
                "MetaKeyWords", "MotiveRiskInformation", "ExpiryDateRiskInformation", "IsAssingPermission", "IsExecutePermission", "GlobalDate", "LocalDate", "IsRemoved", "PathMainFile","_AclEntries"};

                if (model.ReportCsvExportFields)
                {
                    excludedCsvProperties.Remove("Metadata");
                }

                if (model.QueryItems == null) return new CsvResult(model.Items, excludedCsvProperties);

                var listadoDocuments = PaginationDocumentsQueryOver(model.QueryItems, model.ListInfo);
                return new CsvResult(listadoDocuments, excludedCsvProperties);



            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                if (model.QueryItems == null) return new XmlResult<Document>(model.Items);

                var listadoDocuments = PaginationDocumentsQueryOver(model.QueryItems, model.ListInfo);
                return  new XmlResult<Document>(listadoDocuments);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string> { { "Title", this.Resource("Document, Title") }, { "Code", this.Resource("Core, Code") }, { "DateCreated", this.Resource("Core, DateCreated") }, { "DateModified", this.Resource("Core, DateModified") }, { "Description", this.Resource("Core, Description") } };
                properties.Clear();
                properties.Add("Title", "Asunto");
                properties.Add("Code", "Codigo");
                properties.Add("DateCreated", "Fecha alta");
                properties.Add("DateModified", "Fecha modificación");
                properties.Add("Author", "Autor");
                properties.Add("VersionLabel", "Version");
                properties.Add("EntityType", "Tipo documental");


                if (model.QueryItems == null) return new PdfResult(model.Items, "Listado de documentos", properties);

                var listadoDocuments = PaginationDocumentsQueryOver(model.QueryItems, model.ListInfo);
                return  new PdfResult(listadoDocuments, "Listado de documentos", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Title", this.Resource("Document, Title")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")},
                                                {"DateModified", this.Resource("Core, DateModified")},
                                                {"Description", this.Resource("Core, Description")}
                                            };

                if (model.QueryItems == null) new PrintPreviewResult(model.Items, this.Resource("Document, Documents"), printProperties);

                var listadoDocuments = PaginationDocumentsQueryOver(model.QueryItems, model.ListInfo);
                return  new PrintPreviewResult(listadoDocuments, this.Resource("Document, Documents"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        private IPagination<Document> PaginationDocumentsQueryOver(IQueryOver<Document, Document> items, ListInfo listInfo)
        {
            if (items != null)
            {
                int pageSize = listInfo.PageSize - (listInfo.Page - 1);
                IEnumerable<Document> listado = items.Skip((listInfo.Page - 1)).Take(pageSize).Future<Document>();
                return new CustomPagination<Document>(listado, listInfo.Page, listInfo.PageSize, items.RowCount());
            }

            return new List<Document>().AsPagination(listInfo.Page);
        }

        private void GetViewAndEditMenu(DocumentFormViewModel model)
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
            var hasAccess = this.CheckCustomPermissions(model.Item, ContentPermissionType.View);

            const string msnException = "Messages, UnauthorizedContent_Documents";

            if (!hasAccess)
            {
                AuditService.RegisterAccessDenied(this.User, model.Item as INode, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                throw new UnauthorizedContentException(this.Resource(msnException));
            }

            var groups = new List<RelatedActionsGroup>();

            var transitions = GetWorkflowTransitions(this, model.Item);

            if (transitions != null)
            {
                groups.Add(transitions);
            }

            CreateTaskRelatedActions(this, model.Item, groups);
            if (model.ShowMenuOtherDocuments)
            {
                if (!string.IsNullOrEmpty(model.DocumentsCodeListToShow))
                {
                    CreateLisDocumentsInViewAndEdit(model.Item, model.DocumentsListToShow, model.DocumentsCodeListToShow, groups);
                }
                else
                {
                    CreateLisDocumentsInViewAndEdit(model.Item, groups, model.ShowMenuFilterType, model.CaseFolderId);
                }
            }
            var actions = new List<RelatedAction>();
            var isParentClosed = (model.Item.Folder != null && model.Item.Folder.IsClosed);

            if (authorizationService.CheckAccess(this.User, new[] { "Document_Edit" }))
            {
                if (ValidatePathOCR()) //Valida que exista package OCR si existe agrega accion 
                {
                    if (ValidateOcrConfig())
                    {
                        if (IsRecordOrSignDocument(model.Item))
                        {
                            actions.Add(new RelatedAction(this.Resource("Document, OCR"), this.Url.Action("ConvertToPDFAOcr", "Documents", new { area = "Document", Id = model.Item.Code }), "OCR", true));
                        }
                    }
                }
            }



            if (AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }) &&
                AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User, model.Item))
            {


                //solo se valida si es record en caso tal el tipo tenga el atributo solo formulario = si #4495
                //var isRecord = true;
                //var docType = model.Item.EntityType as DocumentType;
                //if (docType != null && docType.OnlyForms)
                //{
                //    isRecord = !model.Item.IsRecord;
                //}

                if (!model.Item.Folder.IsClosed && authorizationService.CheckAccess(this.User, new[] { "Permission_Edit" }))
                {
                    actions.Add(new RelatedAction(this.Resource("Core, AssignPermissions"), this.Url.Action("Step1", "StaticPermissions", new { area = "Network", staticId = model.Item.Id }), "assign", true));
                }

                actions.Add(new RelatedAction(this.Resource("Core, Print"), this.Url.Action("Print", "Documents", new { area = "Document", format = ListFormat.Print, version = !model.Item.IsActiveVersion ? model.Item.VersionLabel : string.Empty, Id = model.Item.Id }), new { rel = "external" }, "print", true));

                if (!model.Item.Folder.IsClosed && authorizationService.CheckAccess(this.User, new[] { "Document_Edit" }) && authorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User, model.Item))
                {
                    //solo se valida si es record en caso tal el tipo tenga el atributo solo formulario = si #4495
                    var isRecord = true;
                    var docType = model.Item.EntityType as DocumentType;
                    if (docType != null && docType.OnlyForms)
                    {
                        isRecord = !model.Item.IsRecord;
                    }

                    var docIsLocked = false;
                    if (model.Item.IsLocked && !authorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_Unlock" }) && !(System.Web.HttpContext.Current.User.IsInRole(Role.Admin) || System.Web.HttpContext.Current.User.IsInRole(Role.Partner) || System.Web.HttpContext.Current.User.IsInRole(Role.SuperUser)))
                    {
                        docIsLocked = true;
                    }

                    if (isRecord && model.Item.EntityType is DocumentType && ((DocumentType)model.Item.EntityType).FormTemplates.Count > 0 && authorizationService.CheckAccess(this.User, new[] { "Document_CreateAnnexFromTemplate" }))
                    {
                        var dynamicTemplateEntry = configurationService.GetConfigurationEntry("Document", "AllowDynamicTemplates");

                        bool.TryParse(dynamicTemplateEntry.Value, out var templateDynamicIsActive);
                        templateDynamicIsActive = true;
                        if (!model.Item.IsRecord)
                        {
                            actions.Add(new RelatedAction(this.Resource("Document, RebuildDocFromTemplate"), this.Url.Action("RebuildDocumentFromTemplate", "Documents", new { area = "Document", Id = model.Item.Code, hDocumentTypeId = model.Item.EntityType.Id, version = model.Item.VersionLabel }), new { Class = "RebuildDocumentLink", onclick = "javascript:openPopupRebuildDocument(" + templateDynamicIsActive.ToString().ToLower() + ");return false;" }, "rebuild_doc"));
                        }
                    }
                    if (!isParentClosed)
                    {

                        if (GlobalSettings.Current.AllowChangeEntityTypeUp && !model.Item.EntityType.Children.Any())
                        {
                            actions.Add(new RelatedAction(this.Resource("Document, ChangeDocumentType"), this.Url.Action("EditDocumentType", "Documents", new { area = "Document", Id = model.Item.Id, resetEntityTypeTargetLevel = 1 }), "doctype"));
                        }
                        else
                        {
                            actions.Add(new RelatedAction(this.Resource("Document, ChangeDocumentType"), this.Url.Action("EditDocumentType", "Documents", new { area = "Document", Id = model.Item.Id }), "doctype"));
                        }

                        var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
                        bool haveDefaultFolder = documentService.GetDefaultFolderFromFolder(model.Item.Folder) != null;
                        if (authorizationService.CheckAccess(this.User, new[] { "Document_Move" }))
                        {
                            actions.Add(new RelatedAction(this.Resource("Document, MoveTo"),
                                                            this.Url.Action(haveDefaultFolder ? "MoveToDefault" : "MoveTo", "Documents",
                                                                                new { area = "Document", Id = model.Item.Id }),
                                                            new { Class = "actionClass" }, "move"));

                            if (Adapting.Document.DocumentSettings.Current.HasCaseFolders && authorizationService.CheckAccess(this.User, new[] { "CaseFolder_Edit" }))
                            {
                                actions.Add(new RelatedAction(this.Resource("Core, MoveToCaseFolder"), this.Url.Action("MultipleMoveToHolder", "Documents", new { area = "Document", Id = model.Item.Id }), new { Class = "holderActionClass" }, "movetoholder"));
                                //operations.Add(new RelatedAction(controller.Resource("Core, CopyToCaseFolder"), controller.Url.Action("MultipleCopyToHolder", "Documents", new { area = "Document", Id = document.Id }), new { Class = "holderActionClass" }, "copytoholder"));
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(Adapting.Document.DocumentSettings.Current.CodeHolderForReferenceMultiple))
                {
                    actions.Add(new RelatedAction(this.Resource("Document, MultipleReferences"), this.Url.Action("MultipleReferences", "Documents", new { area = "Document", entity = "document", Id = model.Item.Id }), "ReferenciaMultiple", true));
                }

                //copiar link
                actions.Add(new RelatedAction(this.Resource("Document, CopyLink"), this.Url.Action("Show", "Documents", new { area = "Document", Id = model.Item.Code, version = !model.Item.IsActiveVersion ? model.Item.VersionLabel : string.Empty }), new { Class = "linklink", onclick = "javascript:openPopupLink();return false;" }, "copylink", true));

                //Notificar
                if (AuthorizationService.CheckAccess(this.User, new[] { "Document_Notify" }))
                {
                    actions.Add(new RelatedAction(this.Resource("Document, Notify"), this.Url.Action("Notify", "Documents", new { area = "Document", Id = model.Item.Code, type = "Notify", version = model.Item.VersionLabel }), "notify"));
                }
                //Enviar
                if (!model.Item.IsDraft && !model.Item.IsLocked && AuthorizationService.CheckAccess(this.User, new[] { "Document_Send" }))
                {
                    actions.Add(new RelatedAction(this.Resource("Document, Send"), this.Url.Action("SendDocument", "Documents", new { area = "Document", Id = model.Item.Code, type = "SendByMail", version = !model.Item.IsActiveVersion ? model.Item.VersionLabel : string.Empty }), "sendmail"));
                }
                //Reporte PDF
                actions.Add(new RelatedAction(this.Resource("Core, ExportPdf"), this.Url.Action("ExportToPdf", "Documents", new { area = "Document", Id = model.Item.Id }), new { rel = "external" }, "exportpdf", true));

                //Exportar XML
                actions.Add(new RelatedAction(this.Resource("Core, ExportXml"), this.Url.Action("Export", "DataImporter", new { area = "Network", entity = "document", Id = model.Item.Id }), "exportxml", true));

                //Generar etiqueta
                if (authorizationService.CheckAccess(this.User, new[] { "Tag_ToLabel" }))
                {
                    if (model.Item.IsLabeled)
                    {
                        actions.Add(new RelatedAction(this.Resource("Document, MarkNotLabeled"),
                                                       this.Url.Action("UndoLabel", "Tags",
                                                                             new
                                                                             {
                                                                                 area = "Network",
                                                                                 Id = model.Item.Code,
                                                                                 entity = "document"
                                                                             }), "label_delete", true));
                    }

                    actions.Add(new RelatedAction(this.Resource("Document, GenerateTag"),
                                                        this.Url.Action("CreateLabel", "Tags",
                                                                              new
                                                                              {
                                                                                  area = "Network",
                                                                                  Id = model.Item.Code,
                                                                                  entity = "document"
                                                                              }), "label", true));
                }


                //Archivar
                var hasArchivePermission = authorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_Archive" });

                if (!model.Item.Folder.IsClosed && !model.Item.IsArchived && hasArchivePermission)
                {
                    actions.Add(new RelatedAction(this.Resource("Document, Archive"), this.Url.Action("Archive", "Documents", new { area = "Document", Id = model.Item.Id }), new { }, "archive", true));
                }

                if (!model.Item.Folder.IsClosed && model.Item.IsArchived && hasArchivePermission)
                {
                    actions.Add(new RelatedAction(this.Resource("Document, Unarchive"), this.Url.Action("Unarchive", "Documents", new { area = "Document", Id = model.Item.Id }), new { }, "unarchive", true));
                }

                // Punto de extensión para añadir/modificar acciones
                var contentService = ServiceLocator.Current.GetInstance<IContentService>();

                contentService.BeforeShowFormRelatedActionsEvent(model, new FormActionsEventArgs { Actions = actions, Controller = this });

                groups.Add(new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Document, Operations"), HasActionHidden = true });

                if (model.Item != null && model.Item.MainFile != null)
                {
                    model.NumberOfPages = model.Item.MainFile.NumberOfPages;
                }
            }

            // ADMINGROUP

            if (!isParentClosed && AuthorizationService.CheckAccess(this.User, new[] { "Document_Administrator" }))
            {
                var administratorOperations = new List<RelatedAction>();

                administratorOperations.Add(new RelatedAction(this.Resource("Document, ChangeDocumentProperties"), this.Url.Action("ChangeDocumentProperties", "Documents", new { area = "Document", Id = model.Item.Id }), "pencil"));

                groups.Add(new RelatedActionsGroup { RelatedActions = administratorOperations, Title = this.Resource("Document, AdminOperations") });
            }

            model.RelatedActions = groups;

            model.ShowViewAndEdit = DocumentService.ShowViewAndEditButton(model.Item);

            this.ShowGuardMessageIfRequired(model.Item);

            // CanChangeRegistryMode
            model.OldRegistryMode = model.Item.Mode;
            model.CanChangeRegistryMode = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_ConvertToRecord" });

            model.CanChangeDocumentTypeOnHolder = DocumentSettings.ChangeDocTypeOnHolder;

            //Se validad si esta dentro de un hueco
            if (model.Item.Folder is CaseFolder)
            {
                var holder = DocumentService.GetCaseFolderHolderByDocumentAndCaseFolder(model.Item, (CaseFolder)model.Item.Folder);
                model.CaseFolderHolder = holder;

            }


            //Info para subir el archivo
            model.UploadFileForm = model.UploadFileForm ?? new UploadFileFormViewModel();
            model.UploadFileForm.MaxFileSize = GlobalSettings.Current.MaxFileSize;
            model.UploadFileForm.SupportedExtensions = DocumentSettings.SupportedDocumentExtensions.Select(x => "." + x).ToString(",");

            //Volver al explorador
            model.CancelAction = GetCancelAction(model);
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopUpViewAndEdit(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);
            GetViewAndEditMenu(model);
            return View("PopupViewAndEdit", model);
        }
        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupValidateToDelete(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);
            return View("PopupValidateToDelete", model);
        }
        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupValidateToDeleteMultiple(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);
            return View("PopupValidateToDeleteMultiple", model);
        }
      

        [RequiresPermission("View")]
        public ActionResult ViewAndEdit(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.Edit);

            GetViewAndEditMenu(model);
            if (!model.Item.Folder.IsClosed && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }))
            {
                model.CanEditContent = true;
            }
            return View("ViewAndEdit", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditFlash(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.View);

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
                //case DocumentMainFileType.Tif:
                //    return ViewAndEditTif(model);
                case DocumentMainFileType.Multimedia:
                    return ViewAndEditMultimedia(model);
                case DocumentMainFileType.Document:
                    return ViewAndEditDocument(model);
            }

            model.DocumentsListToShow = new List<Document>();
            if (!string.IsNullOrEmpty(model.DocumentsCodeListToShow))
            {
                string[] codes = model.DocumentsCodeListToShow.Split(',');
                foreach (var code in codes)
                {
                    var doc = DocumentService.GetActiveDocumentVersionByCode(code);
                    if (doc != null)
                    {
                        model.DocumentsListToShow.Add(doc);
                    }
                }
            }

            GetViewAndEditMenu(model);
            if (!model.Item.Folder.IsClosed && !model.Item.IsLocked && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }) && this.AuthorizationService.CheckStaticAccess("Edit", this.User, model.Item))
            {
                model.CanEditContent = true;
            }
            model.RigthTabsActions = GetFormRightTabs(model);
            return View("ViewAndEditFlash", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditPdf(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.View);

            var mainFileType = DocumentService.ShowViewAndEditButton(model.Item);
            switch (mainFileType)
            {
                case DocumentMainFileType.Swf:
                    return ViewAndEditFlash(model);
                case DocumentMainFileType.Image:
                    return ViewAndEditImage(model);
                case DocumentMainFileType.PlainText:
                    return ViewAndEditPlainText(model);
                //case DocumentMainFileType.Tif:
                //    return ViewAndEditTif(model);
                case DocumentMainFileType.Multimedia:
                    return ViewAndEditMultimedia(model);
                    //case DocumentMainFileType.Document:
                    //    return ViewAndEditDocument(model);
            }

            model.DocumentsListToShow = new List<Document>();
            if (!string.IsNullOrEmpty(model.DocumentsCodeListToShow))
            {
                string[] codes = model.DocumentsCodeListToShow.Split(',');
                foreach (var code in codes)
                {
                    var doc = DocumentService.GetActiveDocumentVersionByCode(code);
                    if (doc != null)
                    {
                        model.DocumentsListToShow.Add(doc);
                    }
                }
            }

            try
            {
                model.JsonSignInfo = DocumentService.GetSignInfoJson(model.Item.MainFile.Id);
            }
            catch (Exception)
            {
                model.JsonSignInfo = "";
            }
            if (model.Item.MainFile != null)
            {
                if (model.Item.MainFile?.MimeType == "application/pdf")
                {
                    DetectPDFA(model);
                }
            }


            GetViewAndEditMenu(model);
            if (!model.Item.Folder.IsClosed && !model.Item.IsLocked && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }) && this.AuthorizationService.CheckStaticAccess("Edit", this.User, model.Item))
            {
                model.CanEditContent = true;
            }
            model.RigthTabsActions = GetFormRightTabs(model);
            AddSignAction(model);
            return View("ViewAndEditPdf", model);
        }

        /// <summary>
        /// Verifica si el documento y el usuario este habilitado para firmar, para añadir la accion en el model.
        /// </summary>
        /// <returns></returns>
        void AddSignAction(DocumentFormViewModel model)
        {
            model.IsEnabledSigning = false;
            model.UriSigning = string.Empty;
            model.StringMetadataSig = string.Empty;

            if (!GlobalSettings.Current.IsAddSignatureDocumentGallery) return;

            var schemas = GetAllSchemasType(model.Item.EntityType)?.Where(x => x.Fields.Any(f => f.Type == FieldType.SignPdf));

            if (schemas != null && !schemas.Any()) return;

            foreach (var schema in schemas)
            {
                try
                {
                    if (!CustomFieldService.HasSchemaVisibleFields(schema, true)) continue;

                    foreach (var field in schema.Fields.Where(f => f.Type == FieldType.SignPdf).OrderBy(x => x.Position))
                    {
                        var fieldSign = field as SignPdfField;

                        if(fieldSign != null && fieldSign.IsAvailableToSign(model.Item))
                        {
                            model.IsEnabledSigning = true;
                            model.UriSigning = Url.Action("ShowPopupSignPdf", "SignPdf", new { idField = field.Id, idDocument = model.Item.Id, IsLockDocument = false });
                            model.StringMetadataSig = $"Estara firmando con el metadato: <b>{field.Name.SingleString} [{field.Code}]</b>";
                            return;
                        }

                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        }

        private static IEnumerable<Schema> GetAllSchemasType(EntityTypeBase type)
        {
            var schemaList = new List<Schema>();

            if (type != null)
            {
                var propInfo = type.GetType().GetProperty("Parent");

                if (propInfo != null)
                {
                    var parent = propInfo.GetValue(type, null);
                    if (parent != null)
                    {
                        schemaList.AddRange(GetAllSchemasType((EntityTypeBase)parent));
                    }
                }

                schemaList.AddRange(type.Schemas);
            }

            return schemaList.OrderBy(x => x.Position);
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditImage(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.View);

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
                //case DocumentMainFileType.Tif:
                //    return ViewAndEditTif(model);
                case DocumentMainFileType.Multimedia:
                    return ViewAndEditMultimedia(model);
                case DocumentMainFileType.Document:
                    return ViewAndEditDocument(model);
                case DocumentMainFileType.Web:
                    return ViewAndEditWeb(model);
            }

            model.DocumentsListToShow = new List<Document>();
            if (!string.IsNullOrEmpty(model.DocumentsCodeListToShow))
            {
                string[] codes = model.DocumentsCodeListToShow.Split(',');
                foreach (var code in codes)
                {
                    var doc = DocumentService.GetActiveDocumentVersionByCode(code);
                    if (doc != null)
                    {
                        model.DocumentsListToShow.Add(doc);
                    }
                }
            }

            GetViewAndEditMenu(model);
            if (!model.Item.Folder.IsClosed && !model.Item.IsLocked && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }) && this.AuthorizationService.CheckStaticAccess("Edit", this.User, model.Item))
            {
                model.CanEditContent = true;
            }
            model.RigthTabsActions = GetFormRightTabs(model);
            return View("ViewAndEditImage", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditPlainText(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.View);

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

            model.DocumentsListToShow = new List<Document>();
            if (!string.IsNullOrEmpty(model.DocumentsCodeListToShow))
            {
                string[] codes = model.DocumentsCodeListToShow.Split(',');
                foreach (var code in codes)
                {
                    var doc = DocumentService.GetActiveDocumentVersionByCode(code);
                    if (doc != null)
                    {
                        model.DocumentsListToShow.Add(doc);
                    }
                }
            }

            GetViewAndEditMenu(model);
            if (!model.Item.Folder.IsClosed && !model.Item.IsLocked && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }) && this.AuthorizationService.CheckStaticAccess("Edit", this.User, model.Item))
            {
                model.CanEditContent = true;
            }
            LoadPlainTextData(model);
            model.RigthTabsActions = GetFormRightTabs(model);

            return View("ViewAndEditPlainText", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditTif(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.View);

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
                case DocumentMainFileType.Multimedia:
                    return ViewAndEditMultimedia(model);
                case DocumentMainFileType.Document:
                    return ViewAndEditDocument(model);
                case DocumentMainFileType.Web:
                    return ViewAndEditWeb(model);
            }

            model.DocumentsListToShow = new List<Document>();
            if (!string.IsNullOrEmpty(model.DocumentsCodeListToShow))
            {
                string[] codes = model.DocumentsCodeListToShow.Split(',');
                foreach (var code in codes)
                {
                    var doc = DocumentService.GetActiveDocumentVersionByCode(code);
                    if (doc != null)
                    {
                        model.DocumentsListToShow.Add(doc);
                    }
                }
            }

            GetViewAndEditMenu(model);
            if (!model.Item.Folder.IsClosed && !model.Item.IsLocked && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }) && this.AuthorizationService.CheckStaticAccess("Edit", this.User, model.Item))
            {
                model.CanEditContent = true;
            }
            model.RigthTabsActions = GetFormRightTabs(model);
            return View("ViewAndEditTif", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditMultimedia(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.View);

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

            model.DocumentsListToShow = new List<Document>();
            if (!string.IsNullOrEmpty(model.DocumentsCodeListToShow))
            {
                string[] codes = model.DocumentsCodeListToShow.Split(',');
                foreach (var code in codes)
                {
                    var doc = DocumentService.GetActiveDocumentVersionByCode(code);
                    if (doc != null)
                    {
                        model.DocumentsListToShow.Add(doc);
                    }
                }
            }

            GetViewAndEditMenu(model);
            if (!model.Item.Folder.IsClosed && !model.Item.IsLocked && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }) && this.AuthorizationService.CheckStaticAccess("Edit", this.User, model.Item))
            {
                model.CanEditContent = true;
            }
            model.RigthTabsActions = GetFormRightTabs(model);
            return View("ViewAndEditMultimedia", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditDocument(DocumentFormViewModel model)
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

            this.CheckPermission(model.Item, ContentPermissionType.View);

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

            model.DocumentsListToShow = new List<Document>();
            if (!string.IsNullOrEmpty(model.DocumentsCodeListToShow))
            {
                string[] codes = model.DocumentsCodeListToShow.Split(',');
                foreach (var code in codes)
                {
                    var doc = DocumentService.GetActiveDocumentVersionByCode(code);
                    if (doc != null)
                    {
                        model.DocumentsListToShow.Add(doc);
                    }
                }
            }

            GetViewAndEditMenu(model);
            if (!model.Item.Folder.IsClosed && !model.Item.IsLocked && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }) && this.AuthorizationService.CheckStaticAccess("Edit", this.User, model.Item))
            {
                model.CanEditContent = true;
            }

            //Codigo para descargar el documento sin permisos
            var tokentime = (DateTime.UtcNow - new DateTime(1970, 1, 1));
            model.AuthorName = ((int)tokentime.TotalSeconds).ToString();
            model.RigthTabsActions = GetFormRightTabs(model);


            return View("ViewAndEditDocument", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewFlash(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.View);

            model.OldRegistryMode = model.Item.Mode;
            return View("ViewFlash", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewPdf(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.View);

            model.OldRegistryMode = model.Item.Mode;
            try
            {
                model.JsonSignInfo = DocumentService.GetSignInfoJson(model.Item.MainFile.Id);
            }
            catch (Exception)
            {
                model.JsonSignInfo = "";
            }

            if (model.Item.MainFile.MimeType == "application/pdf")
            {
                DetectPDFA(model);
            }

            return View("ViewPdf", model);
        }

        private void DetectPDFA(DocumentFormViewModel model)
        {
            try
            {
                var pdfPath = string.Format("{0}\\{1}", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, model.Item.MainFile.Path);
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

        [RequiresPermission("View")]
        public ActionResult ViewImg(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.View);

            model.OldRegistryMode = model.Item.Mode;
            return View("ViewImg", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewPlainText(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.View);

            LoadPlainTextData(model);
            model.OldRegistryMode = model.Item.Mode;
            return View("ViewPlainText", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewTif(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.View);

            model.OldRegistryMode = model.Item.Mode;
            return View("ViewTif", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewMultimedia(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.View);

            model.OldRegistryMode = model.Item.Mode;
            return View("ViewMultimedia", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewWeb(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            this.CheckPermission(model.Item, ContentPermissionType.View);
            model.OldRegistryMode = model.Item.Mode;
            LoadPlainTextData(model);
            return View("ViewWeb", model);
        }
        public ActionResult ViewAndEditWeb(DocumentFormViewModel model)
        {
            model.DocumentsListToShow = new List<Document>();
            if (!string.IsNullOrEmpty(model.DocumentsCodeListToShow))
            {
                string[] codes = model.DocumentsCodeListToShow.Split(',');
                foreach (var code in codes)
                {
                    var doc = DocumentService.GetActiveDocumentVersionByCode(code);
                    if (doc != null)
                    {
                        model.DocumentsListToShow.Add(doc);
                    }
                }
            }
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
                case DocumentMainFileType.Document:
                    return ViewAndEditDocument(model);
            }

            GetViewAndEditMenu(model);
            if (!model.Item.Folder.IsClosed && !model.Item.IsLocked && AuthorizationService.CheckAccess(this.User, new[] { "Document_Edit" }) && this.AuthorizationService.CheckStaticAccess("Edit", this.User, model.Item))
            {
                model.CanEditContent = true;
            }
            LoadPlainTextData(model);
            model.RigthTabsActions = GetFormRightTabs(model);
            return View("ViewAndEditWeb", model);
        }

        [RequiresPermission("View")]
        public ActionResult ViewDocument(DocumentFormViewModel model)
        {
            //Indica que visor se usa para un documento
            var documentViewer = ConfigurationManager.AppSettings["DocumentViewer"];
            if (!string.IsNullOrWhiteSpace(documentViewer) && documentViewer.ToLower() == "pdf")
            {
                return ViewPdf(model);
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

            this.CheckPermission(model.Item, ContentPermissionType.View);

            model.OldRegistryMode = model.Item.Mode;
            //Codigo para descargar el documento sin permisos
            var tokentime = (DateTime.UtcNow - new DateTime(1970, 1, 1));
            model.AuthorName = ((int)tokentime.TotalSeconds).ToString();

            return View("ViewDocument", model);
        }

        private void LoadPlainTextData(DocumentFormViewModel model)
        {
            var fileId = (model.Item.MainFile != null) ? model.Item.MainFile.Id : Guid.Empty;
            if (fileId != Guid.Empty)
            {
                var repository = RepositoryService.GetRepository("Document");
                if (repository != null)
                {
                    var file = ContentsService.GetFile(fileId);
                    if ((file.MimeType != null && file.MimeType.ToLower() == "text/plain") || file.MimeType.ToLower() == "text/xml" || file.MimeType.ToLower() == "application/xml" || file.MimeType.ToLower() == "text/html")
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

        /// <summary>
        /// Si el documento esta bloqueado impedimos su ediciï¿½n, a no ser que sea el autor del bloqueo
        /// </summary>
        /// <param name="document"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        protected override bool CheckCustomPermissions(Document document, ContentPermissionType permission)
        {
            if (document == null)
            {
                return false;
            }

            if (permission == ContentPermissionType.View || !document.IsLocked)
            {
                return true;
            }

            if ((document.IsLocked && document.LockedBy == HttpContext.User.Identity.Name) || HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
            {
                return true;
            }

            return false;
        }

        private TransportSendResult SendMail(IMailNotification model, NotificationType notificationType)
        {
            return SendMail(model, notificationType, model.RecipientsMails);
        }

        private TransportSendResult SendMail(IMailNotification model, NotificationType notificationType, IMultipleAddress multipleAddress)
        {
            var modelNotify = model as DocumentNotifyFormViewModel;

            var defaultSiteView = this.SiteService.GetDefaultSiteView()
                                  ?? HttpContext.Items[HttpContextKeys.SiteView] as SiteView
                                  ?? SiteViewHelpers.GetSiteViewFromUrl(this.HttpContext);

            //var url = GlobalSettings.Current.SiteUrlForJobs;
            var urlEntry = ConfigurationService.GetConfigurationEntry("Network", "SiteUrlForJobs");

            var url = urlEntry != null ? urlEntry.Value.TrimEnd('/') : string.Empty;

            if (string.IsNullOrEmpty(url))
            {
                url = SiteViewHelpers.GetSiteViewUrl(this.HttpContext, defaultSiteView.Domain);
            }

            var sender = new MailAddress(GlobalSettings.Current.Client, MailSettings.Current.MailingMail);

            TransportSendResult result = null;

            var isSuccess = false;

            var versionLabel = modelNotify.DocumentVersion;

            switch (notificationType)
            {
                case NotificationType.Notify:

                    string genericText;

                    if (modelNotify.DocumentsToNotify.Count() == 1)
                    {
                        var imagelink = "";
                        if (modelNotify.DocumentsToNotify[0].MainFile != null)
                        {
                            imagelink = string.Format(
                               " <a href=\"{2}/Document/Documents/GetFile/{0}\"><img title=\"{1}\" src=\"{2}/Content/Images/downloadv.png\" alt=\"{1}\"></a>",
                               modelNotify.DocumentsToNotify[0].Id, modelNotify.DocumentsToNotify[0].Code, url);
                        }

                        genericText = this.Resource("Document, NotifyMailBody", GlobalSettings.Current.Client, modelNotify.DocumentsToNotify[0].Title.SingleString, string.Format("{0}/Document/Documents/Show/{1}?Version={2}", url, modelNotify.DocumentsToNotify[0].Code, versionLabel), imagelink);
                    }
                    else
                    {
                        var documentsLinks = modelNotify.DocumentsToNotify.Aggregate(string.Empty, (current, document) => current + string.Format("<a href=\"{0}/Document/Documents/Show/{1}?Version={2}\">{3}</a>{4}<br />", url, document.Code, versionLabel, document.Title.SingleString, document.MainFile != null ?
                            string.Format(" <a href=\"{2}/Document/Documents/GetFile/{0}\"><img title=\"{1}\" src=\"{2}/Content/Images/downloadv.png\" alt=\"{1}\"></a>",
                               document.Id, document.Code, url) : ""));

                        genericText = this.Resource("Document, NotifyMultipleMailBody", GlobalSettings.Current.Client, documentsLinks);
                    }

                    var body = new StringBuilder();

                    body.Append(string.Format("{0}<br /><br />{1}", genericText, modelNotify.CustomMessage));

                    var listAddresses = multipleAddress.Addresses.Select(addresse => string.Format("{0} ({1})", addresse.Name, addresse.Address)).ToList();

                    body.Append(string.Format("<br /><br />Este mensaje fue enviado a: {0}", string.Join(", ", listAddresses)));

                    var notifyMessageData = new DocumentNotificationMessage(this.HttpContext, modelNotify.Subject, body.ToString(), defaultSiteView.DefaultLanguage);

                    // var id = multipleAddress.Contents.FirstOrDefault();

                    result = MessagingService.Send(sender, multipleAddress, notifyMessageData, out isSuccess);

                    break;

                case NotificationType.SendByMail:

                    string sendText;

                    if (modelNotify.DocumentsToNotify.Count() == 1)
                    {
                        sendText = this.Resource("Document, SendMailBody", modelNotify.DocumentsToNotify[0].Title.SingleString);
                    }
                    else
                    {
                        var documentTitles = string.Empty;

                        foreach (var document in modelNotify.DocumentsToNotify.Where(x => x != null && !x.IsDraft && !x.IsLocked))
                        {
                            documentTitles += document.Title.SingleString + "<br />";
                        }

                        sendText = this.Resource("Document, SendMultipleMailBody", GlobalSettings.Current.Client, documentTitles);
                    }

                    var sendBody = new StringBuilder();

                    sendBody.Append(string.Format("{0}<br />{1}", sendText, modelNotify.CustomMessage));

                    var listAddressesSend = multipleAddress.Addresses.Select(addresse => string.Format("{0} ({1})", addresse.Name, addresse.Address)).ToList();

                    sendBody.Append(string.Format("<br /><br />Este mensaje fue enviado a: {0}", string.Join(", ", listAddressesSend)));

                    var sendMessageData = new SendDocumentMessage(this.HttpContext, modelNotify.Subject, sendBody.ToString(), modelNotify.DocumentsToNotify, modelNotify.IncludeAnnexes, Thread.CurrentThread.CurrentCulture.Name);

                    var fileCodes = new StringBuilder();
                    foreach (var doc in modelNotify.DocumentsToNotify)
                    {
                        if (doc.MainFile != null)
                        {
                            if (string.IsNullOrEmpty(fileCodes.ToString()))
                            {
                                fileCodes.Append(doc.MainFile.Id);
                            }
                            else
                            {
                                fileCodes.Append("¬" + doc.MainFile.Id);
                            }
                        }

                        if (doc.Files.Any() && modelNotify.IncludeAnnexes)
                        {
                            fileCodes.Append("¬" + string.Join("¬", doc.Files.Select(x => x.Id)));
                        }
                    }

                    //var idcontent = multipleAddress.Contents.FirstOrDefault();

                    result = MessagingService.Send(sender, multipleAddress, sendMessageData, out isSuccess, fileCodes.ToString().Trim('¬'));

                    break;
            }

            return result;
        }

        private PageInfo GetSendByMailPageInfo(FormViewModel<Document, Guid> model, User user)
        {
            string orgUser = string.Empty;
            if (user.Organizations.Any())
            {
                if (user.Organizations.Count > 1)
                {
                    orgUser = string.Format("{0} y {1} más.", user.Organizations.FirstOrDefault().Name,
                                            user.Organizations.Count - 1);
                }
                else
                {
                    orgUser = string.Format("{0}", user.Organizations.FirstOrDefault().Name);
                }
            }
            var pageInfo = new PageInfo
            {
                Header = this.Resource("Document, Document"),
                SubHeader = this.Resource("Document, Document"),
                Title = model.Item != null
                            ? this.Resource("Document, SendDocumentSubject",
                                            model.Item.Title.SingleString, string.Format("{0}({1})", user.Name, user.Email), orgUser)
                            : this.Resource("Document, DocumentsSend", string.Format("{0}({1})", user.Name, user.Email), orgUser)
            };


            return pageInfo;
        }

        [RequiresPermission("Notify")]
        public ActionResult Notify(DocumentNotifyFormViewModel model)
        {
            var path = (HttpContext.Request.UrlReferrer != null) ? HttpContext.Request.UrlReferrer.LocalPath : null;
            model.SourcePath = path;
            model.NotifyType = NotificationType.Notify;
            return NotifyAction(model);

        }

        [AcceptVerbs("Post")]
        [RequiresPermission("Notify")]
        public ActionResult SendNotify(DocumentNotifyFormViewModel model)
        {
            return SendNotification(model, NotificationType.Notify);
        }

        [RequiresPermission("Send")]
        public ActionResult SendDocument(DocumentNotifyFormViewModel model)
        {
            model.NotifyType = NotificationType.SendByMail;
            return NotifyAction(model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("Send")]
        public ActionResult SendDocumentNotification(DocumentNotifyFormViewModel model)
        {
            return SendNotification(model, NotificationType.SendByMail);
        }

        private ActionResult NotifyAction(DocumentNotifyFormViewModel model)
        {
            if (model.DocumentsToNotify.Any())
            {

                GetNotifyPageInfo(model);

                return View("Notify", model);
            }

            if (model.Id != Guid.Empty)
            {
                model.Item = DocumentService.GetDocument(model.Id);
            }
            else
            {
                model.Item = string.IsNullOrEmpty(model.DocumentVersion) ? DocumentService.GetDocument(model.DocumentCode) : DocumentService.GetDocumentByCodeAndVersion(model.DocumentCode, model.DocumentVersion);
            }

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Document), model.Id);
            }

            // Un documento bloqueado no se puede enviar
            if (NotificationType.SendByMail == model.NotifyType && model.Item.IsLocked)
            {
                TempData[MessageType.Error] = this.Resource("Document, ForbidenToSendALockedDocument");

                var documentModel = new DocumentFormViewModel { Item = model.Item };

                return View("View", documentModel);
            }

            GetNotifyPageInfo(model);

            return View("Notify", model);
        }



        //[AcceptVerbs("Post")]
        //[RequiresPermission("Notify")]
        internal ActionResult SendNotification(DocumentNotifyFormViewModel model, NotificationType notificationType)
        {
            model.Validate(this);

            if (ModelState.IsValid)
            {
                var contenidos = model.DocumentsToNotify.Select(doc => doc as StaticContent).ToList();

                IMultipleAddress multipleAddress = new UserActrenListAddress(model.Recipients, model.UserGroupRecipients, contenidos).AddExternalAddresses(model.RecipientsMails);

                var result = SendMail(model, notificationType, multipleAddress);

                if (result.IsSuccess)
                {
                    TempData[MessageType.Success] = this.Resource("Document, SuccessNotify");

                    switch (notificationType)
                    {
                        case NotificationType.Notify:
                            DocumentService.SaveNotificationLog(model.DocumentsToNotify, multipleAddress, model.UserGroupRecipients, model.CustomMessage);
                            break;
                        case NotificationType.SendByMail:
                            DocumentService.SaveSendByMailLog(model.DocumentsToNotify, new UserActrenListAddress(model.Recipients),
                                                              model.UserGroupRecipients, model.CustomMessage,
                                                              model.IncludeAnnexes, model.ExtraRecipients.ToList());
                            break;
                    }


                    var user = UserService.GetUser(this.User.Identity.Name);

                    DocumentService.AfterDocumentNotification(model.Item, model.Recipients, user);

                    if (model.DocumentsToNotify.Count == 1)
                    {
                        return RedirectToAction("Show", new RouteValueDictionary { { "Id", model.DocumentsToNotify[0].Code }, { "selectedTab", model.SelectedTab } });
                    }

                    var parent = model.DocumentsToNotify[0].Parent as StaticContent;

                    var code = parent != null ? parent.Code : Folder.InboxCode;

                    return RedirectToAction("Explore", "Browser", new { area = "Document", Id = code });
                }

                TempData[MessageType.Error] = string.Format("{0} {1}", this.Resource("Messages, SendErrorMessage"), result.Error);
            }

            if (!TempData.ContainsKey(MessageType.Error))
            {
                TempData[MessageType.Error] = !ModelState.IsValid ? this.Resource("Messages, WrongDatas") : this.Resource("Messages, SendErrorMessage");

            }

            GetNotifyPageInfo(model);

            return View("Notify", model);
        }

        bool IsValidExtension(File file)
        {
            bool isValid = false;
            var validExtensions = ".doc,.docx,.xls,.xlsx".Split(',');
            if (file != null)
            {
                var ext = file.Path.GetExtension();
                if (validExtensions.Any(x => x == ext))
                {
                    isValid = true;
                }
            }
            return isValid;
        }

        [RequiresPermission("CreateAnnexFromTemplate")]
        [RequiresPermission("Edit")]
        public ActionResult RebuildDocumentFromTemplate(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.FormTemplateSelected != null || model.DynamicTemplateFile != null)
            {
                TempData[MessageType.Success] = this.Resource("Messages, RebuildDocOk");
                var language = Thread.CurrentThread.CurrentUICulture.Name;

                File templateFile;

                if (model.IsDynamicTemplate && model.DynamicTemplateFile != null)
                {
                    if (IsValidExtension(model.DynamicTemplateFile))
                    {
                        templateFile = model.DynamicTemplateFile;
                    }
                    else
                    {
                        TempData[MessageType.Error] = this.Resource("Messages, DynamicTemplateExtensions");

                        return RedirectToAction("Show", "Documents", new { Id = model.Id, area = "Document" });
                    }
                }
                else
                {
                    templateFile = model.FormTemplateSelected.TemplateFiles.FirstOrDefault(x => x.Language == language);
                }

                try
                {
                    var typeAnnex = string.Empty;
                    if (!model.allowMoveAnnex)
                    {
                        typeAnnex = "primario";
                    }


                    DocumentService.CreateFileToTemplate(model.Item, templateFile, "Reconstruido a través de formulario", model.FormTemplateSelected?.Name, typeAnnex, model.IsDynamicTemplate, model.FormTemplateSelected?.Code);
                    DocumentService.CountPagesAnnexe(model.Item);
                }
                catch (Exception)
                {
                    TempData[MessageType.Error] = this.Resource("Messages, RebuildDocFail");
                }

                return RedirectToAction("Show", "Documents", new { Id = model.Id, area = "Document" });
            }

            TempData[MessageType.Error] = this.Resource("Messages, RebuildDocFail");
            return RedirectToAction("Show", "Documents", new { Id = model.Id, area = "Document" });
        }
        File UploadFile()
        {
            try
            {
                File tempfile = null;

                if (HttpContext.Request.Files.Count > 0)
                {
                    foreach (string fileName in HttpContext.Request.Files)
                    {
                        HttpPostedFileBase requestFile = Request.Files[fileName];

                        if (requestFile != null && requestFile.ContentLength > 0)
                        {
                            tempfile = ContentService.UploadFileToTempRepository(requestFile);
                        }
                    }
                }
                return tempfile;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //[PopupAction]
        //[RequiresPermission("View")]
        //public ActionResult UploadDynamicTemplateFile()
        //{
        //    if (HttpContext.Request.Files.Count > 0)
        //    {

        //        string result = "";

        //        foreach (string fileName in HttpContext.Request.Files)
        //        {
        //            HttpPostedFileBase requestFile = Request.Files[fileName];

        //            if (requestFile != null && requestFile.ContentLength > 0)
        //            {
        //                try
        //                {
        //                    var tempFile = ContentService.UploadFileToTempRepository(requestFile);
        //                    result = tempFile.Id.ToString();
        //                }
        //                catch (Exception e)
        //                {
        //                    return Json(e.Message);
        //                }
        //            }
        //        }
        //        if (!result.IsNullOrEmpty()) return Json(result);
        //    }

        //    return Json(false);
        //}
        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult UploadDynamicTemplateFile()
        {
            if (HttpContext.Request.Files.Count > 0)
            {
                try
                {
                    var tempfile = UploadFile();
                    var result = tempfile;
                    if (result != null) return Json(result.Id.ToString());
                }
                catch (Exception ex)
                {
                    return Json(ex.Message);
                }
            }
            return Json(false);
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult UploadDynamicTemplateFileMasivas()
        {
            if (HttpContext.Request.Files.Count > 0)
            {
                try
                {
                    var tempfile = UploadFile();
                    var result = tempfile;
                    if (result != null) return Json(result);
                }
                catch (Exception ex)
                {
                    return Json(ex.Message);
                }
            }
            return Json(false);
        }

        private void GetNotifyPageInfo(DocumentNotifyFormViewModel model)
        {
            var user = UserService.GetUser(HttpContext.User.Identity.Name);
            string orgUser = string.Empty;
            if (user.Organizations.Any())
            {
                if (user.Organizations.Count > 1)
                {
                    orgUser = string.Format("{0} y {1} más.", user.Organizations.FirstOrDefault().Name,
                                            user.Organizations.Count - 1);
                }
                else
                {
                    orgUser = string.Format("{0}", user.Organizations.FirstOrDefault().Name);
                }
            }
            switch (model.NotifyType)
            {
                case NotificationType.Notify:

                    model.Subject = model.DocumentsToNotify.Count == 1
                        ? this.Resource("Document, DocumentNotificationSubject", model.DocumentsToNotify[0].Title.SingleString, string.Format("{0}({1})", user.Name, user.Email), orgUser)
                        : this.Resource("Document, DocumentNotification", string.Format("{0}({1})", user.Name, user.Email), orgUser);

                    model.FormAction = "SendNotify";

                    model.PageInfo = GetNotificationPageInfo(model, user);

                    break;

                default:
                    model.FormAction = "SendDocumentNotification";

                    model.Subject = model.DocumentsToNotify.Count == 1
                        ? this.Resource("Document, SendDocumentSubject", model.DocumentsToNotify[0].Title.SingleString, string.Format("{0}({1})", user.Name, user.Email), orgUser)
                        : this.Resource("Document, DocumentsSend", string.Format("{0}({1})", user.Name, user.Email), orgUser);

                    model.PageInfo = GetSendByMailPageInfo(model, user);

                    break;
            }
        }

        private PageInfo GetNotificationPageInfo(FormViewModel<Document, Guid> model, User user)
        {
            string orgUser = string.Empty;
            if (user.Organizations.Any())
            {
                if (user.Organizations.Count > 1)
                {
                    orgUser = string.Format("{0} y {1} más.", user.Organizations.FirstOrDefault().Name,
                                            user.Organizations.Count - 1);
                }
                else
                {
                    orgUser = string.Format("{0}", user.Organizations.FirstOrDefault().Name);
                }
            }
            var pageInfo = new PageInfo
            {
                Header = this.Resource("Document, Document"),
                SubHeader = this.Resource("Document, Document"),
                Title = model.Item != null
                            ? this.Resource("Document, DocumentNotify") + " " +
                              model.Item.Title.SingleString
                            : this.Resource("Document, DocumentNotification", string.Format("{0}({1})", user.Name, user.Email), orgUser)
            };


            return pageInfo;
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupLink(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);
            return View("PopupLink", model);
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupRebuildDocument(DocumentFormViewModel model)
        {
            var dynamicTemplateEntry = ConfigurationService.GetConfigurationEntry("Document", "AllowDynamicTemplates");


            bool.TryParse(dynamicTemplateEntry.Value, out var templateDynamicIsActive);

            model.DynamicTemplateIsActive = templateDynamicIsActive;

            return View("PopupRebuildDocument", model);
        }
        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupRebuildDocuments(DocumentFormViewModel model)
        {

            model.DynamicTemplateIsActive = true;

            return View("PopupTemplateAdvancedImport", model);
        }


        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("ConvertToRecord")]
        public virtual ActionResult DocumentToRecord(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            DocumentService.DocumentToRecord(model.Item);

            return RedirectToAction("Show", "Documents", new { Id = model.Id, area = "Document" });
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Edit")]
        public virtual ActionResult ConvertToDraft(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (!model.Item.IsDraft && !model.Item.IsRecord && !model.Item.IsArchived && !model.Item.Folder.IsClosed &&
                (!model.Item.IsLocked || (model.Item.IsLocked && model.Item.LockedBy == HttpContext.User.Identity.Name))  // Y no esta bloqueado
                && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner)
                    || HttpContext.User.Identity.Name == model.Item.Author || AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit", "Document_Delete" })))
            //&& AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_ConvertToDraft" }))  // Y tengo permiso                
            {
                var mainFileName = model.Item.MainFile != null ? model.Item.MainFile.Name : string.Empty;
                if (!string.IsNullOrEmpty(mainFileName))
                {
                    model.Item.MainFile.Reason = this.Resource("Messages, DeleteMainAnnex", mainFileName);
                    EventLog eventLog = AuditModule.LogEvent(EventAction.Delete, model.Item.MainFile, model.Item.Id, null);
                    AuditService.RegisterEntityAction(eventLog);
                }
                DocumentService.DocumentToDraft(model.Item);
            }

           
            if (!string.IsNullOrEmpty(model.GoUrl))
            {
                return Redirect(model.GoUrl);
            }

            return RedirectToAction("Show", "Documents", new { Id = model.Id, area = "Document" });
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("ConvertToRecord")]
        public virtual ActionResult RecordToDocument(DocumentFormViewModel model)
        {

            model.Item = LoadItem(model);

            DocumentService.RecordToDocument(model.Item);

            var msg = this.HttpContext.Request.QueryString["auditValue"];
            if (!string.IsNullOrEmpty(msg))
            {
                AuditService.RegisterAccionWithMotive(this.User, model.Item, EventAction.AvoidRecord, this.Resource("Core,MsgAuditAction", this.Resource("Document, AvoidRecord"), msg));
            }

            return RedirectToAction("Show", "Documents", new { Id = model.Id, area = "Document" });
        }

        [RequiresPermission("View")]
        public virtual ActionResult ExportToPdf(string id)
        {
            if (id.IsGuid())
            {
                var document = DocumentService.GetDocument(new Guid(id));

                if (document != null)
                {
                    return new PdfDocumentGenerator(DocumentService, document, this);
                }
            }

            return RedirectToAction("Show", "Documents", new { Id = id, area = "Document" });
        }

        [RequiresPermission("View")]
        public virtual ActionResult ExportHistoryToPdf(string id)
        {
            if (id.IsGuid())
            {
                var document = DocumentService.GetDocument(new Guid(id));

                if (document != null)
                {
                    return new PdfStaticContentGenerator(AuditService, ContentsService, document, this);
                }
            }

            return RedirectToAction("Show", "Documents", new { Id = id, area = "Document" });
        }

        /// <summary>
        /// Obtiene las acciones relacionadas comunes a mostrar en la derecha de la ficha del documento
        /// </summary>
        /// <param name="controller">The controller</param>
        /// <param name="document">The document</param>
        /// <returns>List of RelatedActionGroups</returns>
        public static IList<RelatedActionsGroup> GetDocumentCommonOperations(Controller controller, Document document, string userToLogIn)
        {
            return GetDocumentCommonOperations(controller, document, userToLogIn, false);
        }

        /// <summary>
        /// Obtiene las acciones relacionadas comunes a mostrar en la derecha de la ficha del documento
        /// </summary>
        /// <param name="controller">The controller</param>
        /// <param name="document">The document</param>
        /// <returns>List of RelatedActionGroups</returns>
        private static IList<RelatedActionsGroup> GetDocumentCommonOperations(Controller controller, Document document, string userToLogIn, bool ShowMenuOtherDocuments)
        {
            var groups = new List<RelatedActionsGroup>();

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();

            var workflowTransitions = GetWorkflowTransitions(controller, document);

            if (workflowTransitions != null)
            {
                groups.Add(workflowTransitions);
            }

            // Acciones de tareas
            CreateTaskRelatedActions(controller, document, groups);

            if (ShowMenuOtherDocuments) ((DocumentsController)controller).CreateLisDocumentsInViewAndEdit(document, groups);

            var operations = new List<RelatedAction>();

            if (authorizationService.CheckAccess(controller.User, new[] { "Document_Edit" }))
            {
                if (ValidatePathOCR()) //Valida que exista package OCR si existe agrega accion 
                {
                    if (ValidateOcrConfig())
                    {
                        if (IsRecordOrSignDocument(document))
                        {
                            operations.Add(new RelatedAction(controller.Resource("Document, OCR"), controller.Url.Action("ConvertToPDFAOcr", "Documents", new { area = "Document", Id = document.Code }), "OCR", true));
                        }
                    }
                }
            }
            if (!document.Folder.IsClosed && authorizationService.CheckAccess(controller.User, new[] { "Permission_Edit" }))
            {
                operations.Add(new RelatedAction(controller.Resource("Core, AssignPermissions"), controller.Url.Action("Step1", "StaticPermissions", new { area = "Network", staticId = document.Id }), "assign", true));
            }

            operations.Add(new RelatedAction(controller.Resource("Core, Print"), controller.Url.Action("Print", "Documents", new { area = "Document", format = ListFormat.Print, version = !document.IsActiveVersion ? document.VersionLabel : string.Empty, Id = document.Id }), new { rel = "external" }, "print", true));

            if (!document.Folder.IsClosed && authorizationService.CheckAccess(controller.User, new[] { "Document_Edit" }) && authorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), controller.User, document))
            {
                //solo se valida si es record en caso tal el tipo tenga el atributo solo formulario = si #4495
                var isRecord = true;
                var docType = document.EntityType as DocumentType;
                if (docType != null && docType.OnlyForms)
                {
                    isRecord = !document.IsRecord;
                }

                var docIsLocked = false;
                if (document.IsLocked && !authorizationService.CheckAccess(controller.HttpContext.User, new[] { "Document_Unlock" }) && !(System.Web.HttpContext.Current.User.IsInRole(Role.Admin) || System.Web.HttpContext.Current.User.IsInRole(Role.Partner) || System.Web.HttpContext.Current.User.IsInRole(Role.SuperUser)))
                {
                    docIsLocked = true;
                }

                if (isRecord && document.EntityType is DocumentType && ((DocumentType)document.EntityType).FormTemplates.Count > 0 && authorizationService.CheckAccess(controller.User, new[] { "Document_CreateAnnexFromTemplate" }))
                {
                    var dynamicTemplateEntry = configurationService.GetConfigurationEntry("Document", "AllowDynamicTemplates");

                    bool.TryParse(dynamicTemplateEntry.Value, out var templateDynamicIsActive);
                    templateDynamicIsActive = true;
                    if (!document.IsRecord)
                    {
                        operations.Add(new RelatedAction(controller.Resource("Document, RebuildDocFromTemplate"), controller.Url.Action("RebuildDocumentFromTemplate", "Documents", new { area = "Document", Id = document.Code, hDocumentTypeId = document.EntityType.Id, version = document.VersionLabel }), new { Class = "RebuildDocumentLink", onclick = "javascript:openPopupRebuildDocument(" + templateDynamicIsActive.ToString().ToLower() + ");return false;" }, "rebuild_doc"));
                    }

                }

                var isParentClosed = (document.Folder != null && document.Folder.IsClosed);

                if (!isParentClosed)
                {

                    if (GlobalSettings.Current.AllowChangeEntityTypeUp && !document.EntityType.Children.Any())
                    {
                        operations.Add(new RelatedAction(controller.Resource("Document, ChangeDocumentType"), controller.Url.Action("EditDocumentType", "Documents", new { area = "Document", Id = document.Id, resetEntityTypeTargetLevel = 1 }), "doctype"));
                    }
                    else
                    {
                        operations.Add(new RelatedAction(controller.Resource("Document, ChangeDocumentType"), controller.Url.Action("EditDocumentType", "Documents", new { area = "Document", Id = document.Id }), "doctype"));
                    }

                    var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
                    bool haveDefaultFolder = documentService.GetDefaultFolderFromFolder(document.Folder) != null;
                    if (authorizationService.CheckAccess(controller.User, new[] { "Document_Move" }))
                    {
                        operations.Add(new RelatedAction(controller.Resource("Document, MoveTo"),
                                                        controller.Url.Action(haveDefaultFolder ? "MoveToDefault" : "MoveTo", "Documents",
                                                                            new { area = "Document", Id = document.Id }),
                                                        new { Class = "actionClass" }, "move"));

                        if (Adapting.Document.DocumentSettings.Current.HasCaseFolders && authorizationService.CheckAccess(controller.User, new[] { "CaseFolder_Edit" }))
                        {
                            operations.Add(new RelatedAction(controller.Resource("Core, MoveToCaseFolder"), controller.Url.Action("MultipleMoveToHolder", "Documents", new { area = "Document", Id = document.Id }), new { Class = "holderActionClass" }, "movetoholder"));
                            //operations.Add(new RelatedAction(controller.Resource("Core, CopyToCaseFolder"), controller.Url.Action("MultipleCopyToHolder", "Documents", new { area = "Document", Id = document.Id }), new { Class = "holderActionClass" }, "copytoholder"));
                        }
                    }
                    

                }
            }

            if (!string.IsNullOrEmpty(Adapting.Document.DocumentSettings.Current.CodeHolderForReferenceMultiple))
            {
                operations.Add(new RelatedAction(controller.Resource("Document, MultipleReferences"), controller.Url.Action("MultipleReferences", "Documents", new { area = "Document", entity = "document", Id = document.Id }), "ReferenciaMultiple", true));
            }

            operations.Add(new RelatedAction(controller.Resource("Document, CopyLink"), controller.Url.Action("Show", "Documents", new { area = "Document", Id = document.Code, version = !document.IsActiveVersion ? document.VersionLabel : string.Empty }), new { Class = "linklink", onclick = "javascript:openPopupLink();return false;" }, "copylink", true));

            if (authorizationService.CheckAccess(controller.User, new[] { "Document_Notify" }))
            {
                operations.Add(new RelatedAction(controller.Resource("Document, Notify"), controller.Url.Action("Notify", "Documents", new { area = "Document", Id = document.Code, type = "Notify", version = document.VersionLabel }), "notify"));
            }

            if (!document.IsDraft && !document.IsLocked && authorizationService.CheckAccess(controller.User, new[] { "Document_Send" }))
            {
                operations.Add(new RelatedAction(controller.Resource("Document, Send"), controller.Url.Action("SendDocument", "Documents", new { area = "Document", Id = document.Code, type = "SendByMail", version = !document.IsActiveVersion ? document.VersionLabel : string.Empty }), "sendmail"));
            }

            operations.Add(new RelatedAction(controller.Resource("Core, ExportPdf"), controller.Url.Action("ExportToPdf", "Documents", new { area = "Document", Id = document.Id }), new { rel = "external" }, "exportpdf", true));
            operations.Add(new RelatedAction(controller.Resource("Core, ExportXml"), controller.Url.Action("Export", "DataImporter", new { area = "Network", entity = "document", Id = document.Id }), "exportxml", true));

            if (authorizationService.CheckAccess(controller.User, new[] { "Tag_ToLabel" }))
            {
                if (document.IsLabeled)
                {
                    operations.Add(new RelatedAction(controller.Resource("Document, MarkNotLabeled"),
                                                   controller.Url.Action("UndoLabel", "Tags",
                                                                         new
                                                                         {
                                                                             area = "Network",
                                                                             Id = document.Code,
                                                                             entity = "document"
                                                                         }), "label_delete", true));
                }

                operations.Add(new RelatedAction(controller.Resource("Document, GenerateTag"),
                                                    controller.Url.Action("CreateLabel", "Tags",
                                                                          new
                                                                          {
                                                                              area = "Network",
                                                                              Id = document.Code,
                                                                              entity = "document"
                                                                          }), "label", true));
            }

            var hasArchivePermission = authorizationService.CheckAccess(controller.HttpContext.User, new[] { "Document_Archive" });

            if (!document.Folder.IsClosed && !document.IsArchived && hasArchivePermission)
            {
                operations.Add(new RelatedAction(controller.Resource("Document, Archive"), controller.Url.Action("Archive", "Documents", new { area = "Document", Id = document.Id }), new { }, "archive", true));
            }

            if (!document.Folder.IsClosed && document.IsArchived && hasArchivePermission)
            {
                operations.Add(new RelatedAction(controller.Resource("Document, Unarchive"), controller.Url.Action("Unarchive", "Documents", new { area = "Document", Id = document.Id }), new { }, "unarchive", true));
            }

            // Punto de extensión para añadir/modificar acciones
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            contentService.BeforeShowFormRelatedActionsEvent(document, new FormActionsEventArgs { Actions = operations, Controller = controller });

            groups.Add(new RelatedActionsGroup { RelatedActions = operations, Title = controller.Resource("Document, Operations"), HasActionHidden = true });

            // ADMINGROUP

            if (!document.Folder.IsClosed && authorizationService.CheckAccess(controller.User, new[] { "Document_Administrator" }))
            {
                var administratorOperations = new List<RelatedAction>();

                administratorOperations.Add(new RelatedAction(controller.Resource("Document, ChangeDocumentProperties"), controller.Url.Action("ChangeDocumentProperties", "Documents", new { area = "Document", Id = document.Id }), "pencil"));

                groups.Add(new RelatedActionsGroup { RelatedActions = administratorOperations, Title = controller.Resource("Document, AdminOperations") });
            }

            //PREVIEWGROUP

            if (Adapting.Document.DocumentSettings.Current.ShowDocumentRenderViewFormOptions)
            {
                var previewActions = PreviewActionExtensions.GetPreviewGroupActions(userToLogIn,
                                                                              controller.Resource("Core, PreviewIn"),
                                                                              "Document", "Documents", document, false);
                if (previewActions.Count() > 0)
                {
                    groups.Add(new RelatedActionsGroup { RelatedActions = previewActions, Title = controller.Resource("Core, Previews") });
                }
            }


            return groups;
        }

        private void CreateLisDocumentsInViewAndEdit(Document document, List<RelatedActionsGroup> groups, string filterType = "", Guid caseFolderId = default(Guid))
        {
            var caseFolder = DocumentService.GetCaseFolder(caseFolderId) ?? document.Parent as CaseFolder;
            var documentList = new List<RelatedAction>();
            if (caseFolder != null)
            {
                if (string.IsNullOrEmpty(filterType))
                {
                    foreach (var doc in DocumentService.GetDocumentsToCaseFolderOrderByExplored(caseFolder, this.User).Where(x => !x.IsRemoved))
                    {
                        if (caseFolder.CaseFolderHolders.Any(x => Equals(x.Document, doc) && x.IsReference))
                        {
                            documentList.Add(this.CreateLinkVisor(doc, document, string.Empty, false, string.Empty, true, caseFolder.Id));
                        }
                        else
                        {
                            documentList.Add(this.CreateLinkVisor(doc, document, string.Empty, false, string.Empty, false, caseFolder.Id));
                        }
                    }

                    if (groups != null && documentList.Any())
                    {
                        groups.Add(new RelatedActionsGroup { RelatedActions = documentList, Title = this.Resource("Document, CasefolderContent") });
                    }
                }
                else
                {
                    var docType = DocumentService.GetDocumentType(filterType);
                    if (docType == null)
                    {
                        foreach (var doc in DocumentService.GetDocumentsToCaseFolderOrderByExplored(caseFolder, this.User).Where(x => !x.IsRemoved))
                        {
                            if (caseFolder.CaseFolderHolders.Any(x => Equals(x.Document, doc) && x.IsReference))
                            {
                                documentList.Add(this.CreateLinkVisor(doc, document, string.Empty, false, string.Empty, true, caseFolder.Id));
                            }
                            else
                            {
                                documentList.Add(this.CreateLinkVisor(doc, document, string.Empty, false, string.Empty, false, caseFolder.Id));
                            }
                        }

                        if (groups != null && documentList.Any())
                        {
                            groups.Add(new RelatedActionsGroup { RelatedActions = documentList, Title = this.Resource("Document, CasefolderContent") });
                        }
                    }
                    else
                    {
                        foreach (var doc in DocumentService.GetDocumentsToCaseFolderOrderByExplored(caseFolder, this.User).Where(x => Equals(x.EntityType, docType) && !x.IsRemoved))
                        {
                            if (caseFolder.CaseFolderHolders.Any(x => Equals(x.Document, doc) && x.IsReference))
                            {
                                documentList.Add(this.CreateLinkVisor(doc, document, string.Empty, false, string.Empty, true, caseFolder.Id));
                            }
                            else
                            {
                                documentList.Add(this.CreateLinkVisor(doc, document, string.Empty, false, string.Empty, false, caseFolder.Id));
                            }
                        }

                        if (groups != null && documentList.Any())
                        {
                            groups.Add(new RelatedActionsGroup { RelatedActions = documentList, Title = docType.Name.SingleString });
                        }
                        var documentList2 = new List<RelatedAction>();

                        foreach (var doc in DocumentService.GetDocumentsToCaseFolderOrderByExplored(caseFolder, this.User).Where(x => !Equals(x.EntityType, docType) && !x.IsRemoved))
                        {
                            if (caseFolder.CaseFolderHolders.Any(x => Equals(x.Document, doc) && x.IsReference))
                            {
                                documentList2.Add(this.CreateLinkVisor(doc, document, string.Empty, false, string.Empty, true, caseFolder.Id));
                            }
                            else
                            {
                                documentList2.Add(this.CreateLinkVisor(doc, document, string.Empty, false, string.Empty, false, caseFolder.Id));
                            }
                        }

                        if (groups != null && documentList2.Any())
                        {
                            groups.Add(new RelatedActionsGroup { RelatedActions = documentList2, Title = this.Resource("Document, CasefolderContentFilterOther"), HasActionHidden = true });
                        }
                    }

                }

            }
        }

        private void CreateLisDocumentsInViewAndEdit(Document document, List<Document> documents, string codes, List<RelatedActionsGroup> groups)
        {

            var documentList = new List<RelatedAction>();
            if (documents != null && documents.Any())
            {//antes se ordenaba por codigo
                foreach (var doc in documents)
                {
                    documentList.Add(this.CreateLinkVisor(doc, document, codes));
                }
                if (groups != null && documentList.Any())
                {
                    groups.Add(
                                new RelatedActionsGroup
                                {
                                    RelatedActions = documentList,
                                    Title = this.Resource("Document, OtherDocuments")
                                }
                    );
                }
            }
        }

        private RelatedAction CreateLinkVisor(Document document, Document currentDocument, string codes, bool hide = false, string codeType = "", bool isRefence = false, Guid caseFolderId = default(Guid))
        {
            var version = document.IsActiveVersion ? "" : " V." + document.VersionLabel;
            var stateDocument = document.WorkflowState;
            var colorsConfigurationEntry = ConfigurationService.FindAllConfigurationEntries().ToList().Find(j => j.Keyword == "CustomizeBackgroundColorByStates");
            var colorsEntry = colorsConfigurationEntry != null ? colorsConfigurationEntry.Value : "";
            var color = stateDocument != null ? Array.Find(colorsEntry.Split(';'), n => Regex.IsMatch(stateDocument, n.Split(',')[0])) : null;
            object attributes;
            if (!document.Equals(currentDocument))
            {
                var mainFileType = DocumentService.ShowViewAndEditButton(document);
                var actionToPerfom = string.Empty;

                switch (mainFileType)
                {
                    case DocumentMainFileType.Swf:
                        actionToPerfom = "ViewAndEditFlash";
                        break;
                    case DocumentMainFileType.Pdf:
                        actionToPerfom = "ViewAndEditPdf";
                        break;
                    case DocumentMainFileType.Image:
                        actionToPerfom = "ViewAndEditImage";
                        break;
                    case DocumentMainFileType.PlainText:
                        actionToPerfom = "ViewAndEditPlainText";
                        break;
                    case DocumentMainFileType.Tif:
                        actionToPerfom = "ViewAndEditTif";
                        break;
                    case DocumentMainFileType.Multimedia:
                        actionToPerfom = "ViewAndEditMultimedia";
                        break;
                    case DocumentMainFileType.Document:
                        actionToPerfom = "ViewAndEditDocument";
                        break;
                    default:
                        actionToPerfom = "ViewAndEditImage";
                        break;
                }

                if (!string.IsNullOrEmpty(color))
                {
                    attributes = new { name = "DocsViewAndEdit", style = "background: " + color.Split(',').ToArray().Last() + ";" };
                }
                else
                {
                    attributes = new { name = "DocsViewAndEdit" };
                }

                return (new RelatedAction("(" + document.Code + ") " + document.Title.SingleString + version,
                    this.Url.Action(actionToPerfom, "Documents", new
                    {
                        area = "Document",
                        Id = document.Code,
                        DocumentsCodes = codes,
                        ShowMenuOtherDocuments = true,
                        version = document.VersionLabel,
                        ShowMenuFilterType = codeType,
                        CaseFolderId = caseFolderId
                    }), attributes, isRefence ? "document_reference" : "", hide));
            }
            else
            {
                if (!string.IsNullOrEmpty(color))
                {
                    attributes = new { id = "CurrentDocument", name = "DocsViewAndEdit", style = "background: " + color.Split(',').ToArray().Last() + ";" };
                }
                else
                {
                    attributes = new { id = "CurrentDocument", name = "DocsViewAndEdit" };
                }

                return (new RelatedAction("(" + document.Code + ") " + document.Title.SingleString + version, "#", attributes, isRefence ? "document_reference" : ""));
            }
        }

        private static void CreateTaskRelatedActions(Controller controller, Document document, List<RelatedActionsGroup> groups)
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            if (Adapting.Document.DocumentSettings.Current.HasTasks)
            {
                var relatedActionTasks = new List<RelatedAction>();

                if (authorizationService.CheckAccess(controller.User, new[] { "Task_View" }))
                {
                    var taskService = ServiceLocator.Current.GetInstance<ITaskService>();

                    var isSupervisor = authorizationService.CheckAccess(controller.User, new[] { "Task_Supervise", "Task_SuperviseMyRoles" });

                    var tasks = taskService.FindAllTasks().Where
                        (x => x.SourceId == document.Id &&
                        !x.IsArchived &&
                       ((x.VersionLabel == null && document.IsActiveVersion) ||
                        (x.VersionLabel != null && x.VersionLabel == document.VersionLabel))
                        );

                    foreach (var task in tasks)
                    {
                        if (isSupervisor || task.HasPermission(controller.User))
                        {
                            // Enlace a la tarea //controller.Resource("Core, ViewTask")
                            //tasks state
                            var stateExpiration = taskService.StateExpirationDate(task);
                            var nameImage = "tasks_gray";
                            var alt = task.IsCompleted ? controller.Resource("Core,Completed") : controller.Resource("Core,Pending");
                            switch (stateExpiration)
                            {
                                case TaskAlertState.AlertLvl1:
                                    nameImage = "tasks_green";
                                    alt = controller.Resource("Core,StateExpiration1");
                                    break;
                                case TaskAlertState.AlertLvl2:
                                    nameImage = "tasks_yellow";
                                    alt = controller.Resource("Core,StateExpiration2");
                                    break;
                                case TaskAlertState.AlertLvl3:
                                    nameImage = "tasks_red";
                                    alt = controller.Resource("Core,StateExpiration3");
                                    break;
                            }

                            relatedActionTasks.Add(new RelatedAction(task.Name.SingleString, controller.Url.Action("Show", "Tasks", new { area = "Network", Id = task.Id, sourceId = document.Id, sourceCode = document.Code, sourceController = "Documents", comeFrom = "document" }), task.IsCompleted ? "tasksOwn" : nameImage, alt));
                        }
                    }
                }

                // Enlace al alta de nueva tarea
                if (authorizationService.CheckAccess(controller.User, new[] { "Task_New" }))
                {
                    relatedActionTasks.Add(new RelatedAction(string.Format("{0} {1}", controller.Resource("Core, NewF"), controller.Resource("Core, Task")), controller.Url.Action("New", "Tasks", new { area = "Network", sourceId = document.Id, sourceCode = document.Code, sourceController = "Documents", sourceArea = "Document", comeFrom = "document", versionLabel = document.VersionLabel }), "tasks_off"));
                }

                if (groups != null && relatedActionTasks.Any())
                {
                    groups.Add(
                        new RelatedActionsGroup
                        {
                            RelatedActions = relatedActionTasks,
                            Title = controller.Resource("Core, Tasks")
                        });
                }
            }
        }

        public static IList<RelatedAction> GetLeftTabs(Controller controller, Document document, bool showTabMetadata)
        {
            var urlBasicData = document.IsActiveVersion
                                   ? controller.Url.Action("Show", "Documents", new { Id = document.Code })
                                   : controller.Url.Action("Show", "Documents", new { Id = document.Code, version = document.VersionLabel });

            var basicDataAction = new RelatedAction(controller.Resource("Core, BasicData"), urlBasicData, string.Empty);

            var relatedActions = new List<RelatedAction> { basicDataAction };


            if (showTabMetadata)
            {
                var urlMetaData = document.IsActiveVersion
                                   ? controller.Url.Action("Show", "Documents", new { Id = document.Code, selectedTab = "tabMetadata" })
                                   : controller.Url.Action("Show", "Documents", new { Id = document.Code, version = document.VersionLabel, selectedTab = "tabMetadata" });

                var metaDataAction = new RelatedAction(controller.Resource("Core, Metadatas"), urlMetaData, string.Empty);

                relatedActions.Add(metaDataAction);
            }

            if (GlobalSettings.Current.HasUserComments)
            {

                var numComments = document.Comments != null ? document.Comments.Count : 0;

                var urlComments = document.IsActiveVersion
                    ? controller.Url.Action("Show", "Documents", new { Id = document.Code, selectedTab = "tabComments" })
                    : controller.Url.Action("Show", "Documents",
                        new { Id = document.Code, version = document.VersionLabel, selectedTab = "tabComments" });

                var commentsAction = new RelatedAction(controller.Resource("Core, Comments") + " (" + numComments + ")", urlComments, string.Empty);

                relatedActions.Add(commentsAction);
            }

            return relatedActions;
        }

        public static IList<ListAction> GetDocumentsButtonActions(Controller controller, bool isFolderClosed)
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            var buttons = new List<ListAction>();

            if (!isFolderClosed && authorizationService.CheckAccess(controller.HttpContext.User, new[] { "Document_Delete" }))
            {
                buttons.Add(new ListAction("MultipleDelete", controller.Resource("Core, Delete"), string.Format("{0} {1} {2}", controller.Resource("Core, AlertDelete"), controller.Resource("Document, AlertReferences"), controller.Resource("Core, AlertTasks")), new { Controller = "Documents" }));
            }

            return buttons;
        }

        public static IList<ListAction> GetDocumentsDropDownActions(Controller controller, bool isClosed)
        {
            return GetDocumentsDropDownActions(controller, null, isClosed);
        }

        public static IList<ListAction> GetDocumentsDropDownActions(Controller controller, Folder folder)
        {
            if (folder != null) return GetDocumentsDropDownActions(controller, folder, folder.IsClosed);
            return GetDocumentsDropDownActions(controller, false);
        }

        public static IList<ListAction> GetDocumentsDropDownActions(Controller controller, Folder folder, bool isClosed)
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            var sessionContainer = ServiceLocator.Current.GetInstance<ISessionContainer>();
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var listAction = new List<ListAction>();

            listAction.Add(new ListAction("ViewAndEditListDocuments", controller.Resource("Document, GoToViewAndEditListDocuments"), string.Empty, new { Controller = "Documents", area = "Document" }));
            if (authorizationService.CheckAccess(controller.User, new[] { "Document_Edit" }))
            {
                if (ValidatePathOCR()) //Valida que exista package OCR si existe agrega accion 
                {
                    if (ValidateOcrConfig())
                    {
                        listAction.Add(new ListAction("MultipleOCRDocuments", controller.Resource("Document, MultipleOCR_Documents"), string.Empty, new { Controller = "Documents", area = "Document" }));
                    }
                }
            }
            if (authorizationService.CheckAccess(controller.HttpContext.User, new[] { "Document_Edit" }))
            {
                bool haveDefaultFolder = documentService.GetDefaultFolderFromFolder(folder) != null;

                if (!isClosed)
                {
                    if (authorizationService.CheckAccess(controller.User, new[] { "Document_Move" }))
                    {
                        listAction.Add(new ListAction(haveDefaultFolder ? "MoveToDefault" : "MoveToDefault", string.Format("{0}...", controller.Resource("Core, MoveTo")), controller.Resource("Core, MoveTo"), new { controller = "Documents", area = "Document" }));

                        if (Adapting.Document.DocumentSettings.Current.HasCaseFolders)
                        {
                            listAction.Add(new ListAction("MultipleMoveToHolder", controller.Resource("Core, MoveToCaseFolder"), controller.Resource("Core, MoveTo"), new { Controller = "Documents", area = "Document" }));
                        }
                    }

                    listAction.Add(new ListAction("MultipleEditDocumentType", string.Format("{0}", controller.Resource("Core, ChangeDocumentTypeMultiple")), controller.Resource("Core, ChangeDocumentTypeMultiple"), new { controller = "Documents", area = "Document", resetEntityTypeTargetLevel = "1" }));
                    listAction.Add(new ListAction("MultipleLabeled", string.Format("{0}", controller.Resource("Core, MultipleLabeled")), controller.Resource("Core, MultipleLabeled"), new { controller = "CustomTags", area = "Network" }));
                }
            }

            if (authorizationService.CheckAccess(controller.HttpContext.User, new[] { "Document_New", "Document_Copy" }, AccessCheckOperators.And))
            {
                bool haveDefaultFolder = documentService.GetDefaultFolderFromFolder(folder) != null;

                listAction.Add(new ListAction(haveDefaultFolder ? "CopyToDefault" : "CopyTo", string.Format("{0}...", controller.Resource("Core, CopyTo")), controller.Resource("Core, CopyTo"), new { controller = "Documents", area = "Document" }));

                if (!isClosed)
                {
                    if (Adapting.Document.DocumentSettings.Current.HasCaseFolders)
                    {
                        listAction.Add(new ListAction("MultipleCopyToHolder", controller.Resource("Core, CopyToCaseFolder"), controller.Resource("Core, CopyTo"), new { Controller = "Documents", area = "Document" }));
                    }
                }
            }

            if (!isClosed && authorizationService.CheckAccess(controller.HttpContext.User, new[] { "Document_Archive" }))
            {
                listAction.Add(new ListAction("MultipleArchive", controller.Resource("Document, Archive"), controller.Resource("Document, AlertArchive"), new { Controller = "Documents", area = "Document" }));
                listAction.Add(new ListAction("MultipleUnarchive", controller.Resource("Document, Unarchive"), controller.Resource("Document, AlertUnarchive"), new { Controller = "Documents", area = "Document" }));
            }

            if (!isClosed)
            {
                if (authorizationService.CheckAccess(controller.HttpContext.User, new[] { "Document_Lock" }))
                {
                    listAction.Add(new ListAction("MultipleLock", controller.Resource("Document, Lock"), controller.Resource("Document, AlertLock"), new { Controller = "Documents", area = "Document" }));
                }
                if (authorizationService.CheckAccess(controller.HttpContext.User, new[] { "Document_Unlock" }))
                {
                    listAction.Add(new ListAction("MultipleUnlock", controller.Resource("Document, Unlock"), controller.Resource("Document, AlertUnlock"), new { Controller = "Documents", area = "Document" }));
                }
            }

            if (!isClosed && authorizationService.CheckAccess(controller.HttpContext.User, new[] { "Permission_Edit" }))
            {
                listAction.Add(new ListAction("MultipleAssignment", controller.Resource("Network, AssignPermissions"), string.Empty, new { Controller = "StaticPermissions", area = "Network" }));
            }

            if (authorizationService.CheckAccess(controller.HttpContext.User, new[] { "Document_Notify" }))
            {
                listAction.Add(new ListAction("Notify", controller.Resource("Document, Notify"), string.Empty, new { Controller = "Documents", area = "Document", type = NotificationType.Notify }));
            }

            if (authorizationService.CheckAccess(controller.HttpContext.User, new[] { "Document_Send" }))
            {
                listAction.Add(new ListAction("SendDocument", controller.Resource("Document, Send"), string.Empty, new { Controller = "Documents", area = "Document", type = NotificationType.SendByMail }));
            }
            if (!isClosed)
            {
                listAction.Add(new ListAction("RelateBetweenDocuments",
                    controller.Resource("Document, RelateBetweenDocuments"),
                    controller.Resource("Document, AlertRelateBetweenDocuments"),
                    new { Controller = "Documents", area = "Document" }));
            }

            if (controller.HttpContext.User.IsInRole(Role.Admin) || controller.HttpContext.User.IsInRole(Role.Partner) || controller.HttpContext.User.IsInRole(Role.SuperUser))
            {
                listAction.Add(new ListAction("MultipleRestoreDocuments", controller.Resource("Core, RestoreContents"), controller.Resource("Core, AlertRestoreContents"), new { Controller = "Documents", area = "Document" }));
            }
            

            if (!isClosed && GlobalSettings.Current.ShowGoForwardOrBacKToState)
            {
                listAction.Add(new ListAction("GoBacKToState", controller.Resource("Core, BackToState"), new { Controller = "Documents", area = "Document" }));
                listAction.Add(new ListAction("GoForwardToState", controller.Resource("Core, GoForwardState"), new { Controller = "Documents", area = "Document" }));
            }

            if (authorizationService.CheckAccess(controller.HttpContext.User, new[] { "Document_Download" }))
            {
                listAction.Add(new ListAction("CreateZip", controller.Resource("Document, CreateZip"), string.Empty, new { Controller = "Documents", area = "Document" }));
            }
            /*listAction.Add(new ListAction("Export", controller.Resource("Core, Print"), new { format = ListFormat.Print, Controller = "Documents", area = "Document", rel = "external" }));*/
            listAction.Add(new ListAction("Export", controller.Resource("Core, ExportPdf"), new { reportFormat = ListFormat.Pdf, Controller = "Documents", area = "Document", rel = "external" }));
            //listAction.Add(new ListAction("Export", controller.Resource("Core, ExportXml"), new { reportFormat = ListFormat.Xml, Controller = "Documents", area = "Document", rel = "external" }));

            //listAction.Add(new ListAction(controller.Resource("Core, ExportXml"), "ExportToXml", string.Empty, new { Controller = "CaseFolders", area = "Document" }));

            //listAction.Add(new ListAction(controller.Resource("Core, ExportXml"), controller.Url.Action("ExportToXml", "CaseFolders", new { Id = folder.Id }), new { onclick = "javascript:openPopupExportToXml();return false;" }, "exportxml", "ExportToxml", true));

            if (folder != null && folder.Documents.Any())
            {
                listAction.Add(new ListAction("ExportXmlByDate", controller.Resource("Core, ExportXml"), string.Empty, new { Controller = "Documents", area = "Document" }));
                listAction.Add(new ListAction("ExportCsvByDate", controller.Resource("Core, ExportCsv"), string.Empty, new { Controller = "Documents", area = "Document" }));
            }

            // Acciones personalizadas
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            contentService.BeforeShowListDropDownActionsEvent(typeof(Document), new ListActionsEventArgs { Actions = listAction, Controller = controller });

            var contentsCollector = sessionContainer.GetValue<ContentsCollector>(ContentsCollectorController.CollectorName);

            if (contentsCollector != null)
            {
                var targerUrl = controller.HttpContext.Request.RawUrl;
                listAction.Add(new ListAction("AddContents", controller.Resource("Core, AddToContentSelector"), new { Controller = "ContentsCollector", Area = "Network", TargetUrl = targerUrl }));
                listAction.Add(new ListAction("RemoveContents", controller.Resource("Core, RemoveFromContentSelector"), new { Controller = "ContentsCollector", Area = "Network", TargetUrl = targerUrl }));
            }

            return listAction;
        }

        public static IList<RelatedAction> GetDocumentFormRightTabs(Controller controller, Document document, string selectedTab)
        {
            var staticContent = document as StaticContent;

            var routeValues = new RouteValueDictionary { { "itemId", document.Code } };

            var documentSettings = Adapting.Document.DocumentSettings.Current;

            if (!document.IsActiveVersion)
            {
                routeValues.Add("version", document.VersionLabel);
            }

            var acu = 0;
            var cService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var schemas = cService.FindAllSchemas(document.EntityType);

            foreach (var eschema in schemas)
            {
                foreach (var field in eschema.Fields.Where(x => x.Type == "AnnexesInServer"))
                {
                    var fieldvalue = document.GetFieldValue(field.Code);
                    if (!string.IsNullOrEmpty(fieldvalue.Value))
                    {
                        acu++;
                    }
                }
            }

            var annexesTabName = string.Empty;
            if (acu == 0 && document.Files.Count == 0)
            {
                annexesTabName = controller.Resource("Document, Annexes");
            }
            else
            {
                if (acu == 0)
                {
                    annexesTabName = String.Format("{0} ({1})", controller.Resource("Document, Annexes"), document.FileAnnexes.Count);
                }
                else
                {
                    annexesTabName = String.Format("{0} ({1}+{2})", controller.Resource("Document, Annexes"), document.FileAnnexes.Count, acu);
                }
            }

            var relatedActions = new List<RelatedAction>
                         {
                             new RelatedAction(annexesTabName,controller.Url.Action("New","DocumentAnnexes", routeValues),new {Class =  selectedTab==DocumentTabs.Annexes ? "selected" : string.Empty}, document.IsRecord ? "hashyes.png" : string.Empty)
                         };

            if (documentSettings.HasRelations)
            {
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
                var relations = documentService.GetRelationsQueryOver(document).List();

                var relatedDocuments = relations.Where(x => x.Target != null && !x.Target.IsRemoved).Select(x => x.Target).ToList();

                var relatedTabName = relatedDocuments.Count > 0
                                         ? string.Format("{0} ({1})", controller.Resource("Document, Relations"), relatedDocuments.Count) : controller.Resource("Document, Relations");

                relatedActions.Add(
                        new RelatedAction(relatedTabName, controller.Url.Action("List", "DocumentRelations", routeValues), new { Class = selectedTab == DocumentTabs.Relations ? "selected" : string.Empty }, string.Empty)
                    );
            }

            if (documentSettings.HasVersions && document.EntityType != null && document.IsDocumentTypeVersionable)
            {
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
                var versions = documentService.GetVersionDocuments(document.VersionSerieId);

                var versionTabName = versions.Count() > 1
                                         ? string.Format("{0} ({1})", controller.Resource("Document, Versions"), versions.Count()) : controller.Resource("Document, Versions");

                relatedActions.Add(
                    new RelatedAction(
                        versionTabName,
                        controller.Url.Action(
                            "List", "DocumentVersions", new { itemId = document.Code, version = document.VersionLabel }),
                        new { Class = selectedTab == DocumentTabs.Versions ? "selected" : string.Empty },
                        string.Empty));
            }

            if (documentSettings.HasDocumentWorkflow /*&& !document.IsDraft*/ && document.EntityType != null && ((DocumentType)document.EntityType).AssociatedWorkflow != null)
            {
                var global = staticContent.GlobalDate;

                if (global != null)
                {
                    relatedActions.Add(
                    new RelatedAction(controller.Resource("Document, Workflow"), controller.Url.Action("Show", "DocumentWorkflow", new { Id = document.Code, version = document.VersionLabel }), new { Class = selectedTab == DocumentTabs.Workflow ? "selected" : string.Empty }, "time.png")
                    );
                }
                else
                {

                    relatedActions.Add(
                            new RelatedAction(controller.Resource("Document, Workflow"), controller.Url.Action("Show", "DocumentWorkflow", new { Id = document.Code, version = document.VersionLabel }), new { Class = selectedTab == DocumentTabs.Workflow ? "selected" : string.Empty }, string.Empty)
                        );
                }
            }
            relatedActions.Add(
                new RelatedAction(controller.Resource("Document, History"), controller.Url.Action("Show", "DocumentHistory", new { Id = document.Code, version = document.VersionLabel }), new { Class = selectedTab == DocumentTabs.History ? "selected" : string.Empty }, string.Empty)
                );

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            if (authorizationService.CheckAccess(controller.User, new[] { "Permission_View" }))
            {
                if (document.NoInheritPermissions)
                {
                    relatedActions.Add(
                       new RelatedAction(controller.Resource("Document, StaticPermissions"), controller.Url.Action("Show", "DocumentPermissions", new { Id = document.Id, version = document.VersionLabel }), new { Class = selectedTab == DocumentTabs.Permissions ? "selected" : string.Empty, Id = controller.Resource("Core, StaticPermissions") }, "NoInherit.png")
                   );
                }
                else
                {
                    relatedActions.Add(
                        new RelatedAction(controller.Resource("Document, StaticPermissions"), controller.Url.Action("Show", "DocumentPermissions", new { Id = document.Id, version = document.VersionLabel }), new { Class = selectedTab == DocumentTabs.Permissions ? "selected" : string.Empty, Id = controller.Resource("Core, StaticPermissions") }, string.Empty)
                    );
                }
            }
            return relatedActions;
        }

        /// <summary>
        /// Obtiene el bloque de transiciones posibles del contenido
        /// </summary>
        /// <param name="controller">controllador donde se pintarón</param>
        /// <param name="content">contenido con workflow</param>
        /// <returns>Related Actions</returns>
        public static RelatedActionsGroup GetWorkflowTransitions(Controller controller, IWorkflableContent content)
        {
            var documentSettings = Adapting.Document.DocumentSettings.Current;

            var canExecuteTransitions = false;

            var workflowController = "DocumentWorkflow";

            var document = content as Document;

            if (document != null)
            {
                canExecuteTransitions = documentSettings.HasDocumentWorkflow && /*!document.IsDraft &&*/ !document.Folder.IsClosed;
            }
            else
            {
                var caseFolder = content as CaseFolder;

                if (caseFolder != null)
                {
                    canExecuteTransitions = documentSettings.HasCaseFolderWorkflow;

                    workflowController = "CaseFolderWorkflow";
                }
            }

            if (canExecuteTransitions)
            {
                var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

                var workflowTransitions = workflowService.GetWorkflowTransitions(controller.User, content, null);

                var actions = new List<RelatedAction>();

                foreach (var transitionInfo in workflowTransitions)
                {
                    RelatedAction action;

                    if (transitionInfo.GuardFails)
                    {
                        var routeValues = new RouteValueDictionary();

                        foreach (string qs in controller.Request.QueryString)
                        {
                            if (qs != null && qs != "transition" && controller.Request.QueryString[qs] != null)
                            {
                                var routevalue = controller.Request.QueryString[qs];
                                string uniquevalue = routevalue;
                                if (qs == "id")
                                {
                                    try
                                    {
                                        uniquevalue = routevalue.Split(',').FirstOrDefault() ?? routevalue;
                                    }
                                    catch { }
                                }
                                if (routeValues.All(x => x.Key != qs))
                                    routeValues.Add(qs, uniquevalue);
                            }
                        }

                        // Parámetro necesario para las guardas
                        if (!routeValues.ContainsKey("transition"))
                        {
                            routeValues.Add("transition", transitionInfo.TransitionName);
                        }

                        action = new RelatedAction(controller.Resource(transitionInfo.GetTransitionName()),
                                controller.Url.Action(
                                    controller.RouteData.Values["action"].ToString(),
                                    controller.RouteData.Values["controller"].ToString(),
                                    routeValues),
                                new { Class = "deshabilitada" },
                                transitionInfo.TransitionName)
                        {
                            CssClass = "deshabilitada"
                        };

                        action.IconPath = transitionInfo.IconPath;
                        actions.Add(action);
                        continue;
                    }

                    action = new RelatedAction(controller.Resource(transitionInfo.GetTransitionName()),
                                                   controller.Url.Action("Confirmation", workflowController,
                                                                         new
                                                                         {
                                                                             area = "Document",
                                                                             itemId = content.Id,
                                                                             transition = transitionInfo.TransitionName,
                                                                             nextState = transitionInfo.FinalStateName,
                                                                             itemCode = content.Code
                                                                         }),
                                                   transitionInfo.TransitionName);
                    action.IconPath = transitionInfo.IconPath;
                    actions.Add(action);
                }

                /*if (actions.Count > 0)
                {*/
                return new RelatedActionsGroup { RelatedActions = actions, Title = controller.Resource("Document, WorkflowBoxTitle") };
                /*}*/
            }

            return null;
        }

        [RequiresPermission("Edit")]
        public ActionResult GoForwardToState(DocumentListViewModel model)
        {
            var guardsResultMessages = "";
            var transitionsFailsMessages = "";
            var successResults = 0;
            var numfailedGuardsResults = 0;
            var numfailedTransitionsResults = 0;
            var withOutTransitions = 0;
            foreach (var document in model.Items)
            {
                if (document != null)
                {
                    var result = WorkflowService.ExecuteGoForwardOrBacKToState(document, Workflow.GoForwardState, this.User);

                    if (!result.IsSuccess)
                    {
                        if (string.IsNullOrEmpty(result.Message))
                            withOutTransitions++;
                        else
                        {
                            numfailedGuardsResults++;
                            guardsResultMessages += "- " + result.Message;
                        }
                    }
                    else
                    {
                        successResults++;
                        //Si fue exitoso se actualiza en la tarea el nuevo estado del origen.
                        if (!result.Message.StartsWith("StateOrigen-"))
                        {
                            transitionsFailsMessages += "- " + document.Code + " - " +
                                                        result.Message.Replace("<br/><br/>", " ") + "</br>";
                            numfailedTransitionsResults++;
                        }
                    }
                }
                else withOutTransitions++;
            }

            var messageType = (withOutTransitions > 0 || numfailedGuardsResults > 0 || numfailedTransitionsResults > 0) ?
                                MessageType.Warning : MessageType.Success;
            const string tipoTran = "avance";
            TempData[messageType] =
                string.Format(
                    "* Se han ejecutado correctamente {0} transiciones de {1} sobre {2} documentos. </br>" +
                    "* Documentos sin transiciones de {1}: {3} </br>" +
                    "* Guardas fallidas ({4}): </br> {5} " +
                    "* Transiciones ejecutadas con errores ({6}): </br> {7}", successResults, tipoTran, model.Items.Count(),
                    withOutTransitions, numfailedGuardsResults, guardsResultMessages, numfailedTransitionsResults, transitionsFailsMessages);

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        [RequiresPermission("Edit")]
        public ActionResult GoBacKToState(DocumentListViewModel model)
        {
            var guardsResultMessages = "";
            var transitionsFailsMessages = "";
            var successResults = 0;
            var numfailedGuardsResults = 0;
            var numfailedTransitionsResults = 0;
            var withOutTransitions = 0;
            foreach (var document in model.Items)
            {
                if (document != null)
                {
                    var result = WorkflowService.ExecuteGoForwardOrBacKToState(document, Workflow.BackToState, this.User);

                    if (!result.IsSuccess)
                    {
                        if (string.IsNullOrEmpty(result.Message))
                            withOutTransitions++;
                        else
                        {
                            numfailedGuardsResults++;
                            guardsResultMessages += "- " + result.Message;
                        }
                    }
                    else
                    {
                        successResults++;
                        if (!result.Message.StartsWith("StateOrigen-"))
                        {
                            transitionsFailsMessages += "- " + document.Code + " - " +
                                                        result.Message.Replace("<br/><br/>", " ") + "</br>";
                            numfailedTransitionsResults++;
                        }
                    }
                }
                else withOutTransitions++;
            }

            var messageType = (withOutTransitions > 0 || numfailedGuardsResults > 0 || numfailedTransitionsResults > 0) ?
                                MessageType.Warning : MessageType.Success;
            const string tipoTran = "retroceso";
            TempData[messageType] =
                string.Format(
                    "* Se han ejecutado correctamente {0} transiciones de {1} sobre {2} documentos. </br>" +
                    "* Documentos sin transiciones de {1}: {3} </br>" +
                    "* Guardas fallidas ({4}): </br> {5} " +
                    "* Transiciones ejecutadas con errores ({6}): </br> {7}", successResults, tipoTran, model.Items.Count(),
                    withOutTransitions, numfailedGuardsResults, guardsResultMessages, numfailedTransitionsResults, transitionsFailsMessages);

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        // Devuelve el fichero principal del documento
        [RequiresPermission("Download")]
        public ActionResult GetFile(string id)
        {
            var document = DocumentService.GetDocument(id);

            if (document == null)
            {
                throw new ResourceNotFoundException(typeof(Document), id);
            }

            // Un documento bloqueado no se puede descargar
            //if (document.IsLocked && !(AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Unlock" }) && (HttpContext.User.Identity.Name.ToLower() == document.LockedBy.ToLower() || HttpContext.User.Identity.Name.ToLower() == document.Author.ToLower() || HttpContext.User.IsInRole(Role.Admin))) && !HttpContext.User.IsInRole(Role.Partner) && !HttpContext.User.IsInRole(Role.SuperUser))
            //{
            //    TempData[MessageType.Error] = this.Resource("Document, ForbidenDownloadALockedDocument");

            //    var model = new DocumentFormViewModel { Item = document };

            //    return RedirectToAction("Show", "Documents", new { Id = model.Id });
            //}

            return RedirectToAction("GetFile", "File", new { id = document.MainFile.Id, repository = "Document", area = "Network" });
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Export(string reportFormat)
        {
            var documents = new List<Document>();

            documents.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocument(x), this);

            var model = new DocumentListViewModel
            {
                ListInfo = new ListInfo { Format = reportFormat },
                Items = documents
            };

            return GetListResult(model);
        }

        [RequiresPermission("Download")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult CreateZip()
        {
            var documents = new List<Document>();

            documents.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocument(x), this);

            var folder = documents.FirstOrDefault().Folder;

            List<Document> documentList = documents.Where(d => d.MainFile != null).ToList();
            //var zipPath = string.Format("{0}\\{1}-{2}.zip", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, folder.Code, folder.Name);
            var rootPath = FolderService.GenerateFolderWithAnnexes(documentList, RepositoryService.GetRepository(FileRepository.TempRepository).RootPath);
            var zipPath = string.Format("{0}.zip", rootPath);
            ZipUtils.CreateDirectoryZip(rootPath, zipPath);

            if (Directory.Exists(rootPath))
            {
                Directory.Delete(rootPath, true);
            }

            if (System.IO.File.Exists(string.Format(@"{0}\logZip.txt", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath)))
            {
                FolderService.CreateAnnexesZipLog(folder,
                                                  string.Format(@"{0}\logZip.txt",
                                                                RepositoryService.GetRepository(
                                                                    FileRepository.TempRepository).RootPath));
                System.IO.File.Delete(string.Format(@"{0}\logZip.txt", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath));
            }

            var fileStreamResult = new FileStreamResult(new FileStream(zipPath, FileMode.Open), "application/zip")
            {
                FileDownloadName = string.Format("{0}", zipPath.Substring(zipPath.LastIndexOf('\\'), zipPath.Length - zipPath.LastIndexOf('\\')).Trim('\\'))
            };

            return fileStreamResult;
        }

        [RequiresPermission("Download")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ExportCsvByDate(DocumentListViewModel model)
        {

            var folder = model.ReportCsvFolder as Folder;
            if (folder != null && folder.Documents.Any())
            {
                var documents = (IEnumerable<Document>)folder.Documents;

                if (!string.IsNullOrEmpty(model.SearchDateReportCsv) && model.SearchDateReportCsv.ToLower() == "datemodified")
                {
                    if (model.ReportCsvFromDate != null)
                    {
                        documents = documents.Where(x => x.DateModified.ToLocalTime() >= model.ReportCsvFromDate);
                    }

                    if (model.ReportCsvToDate != null)
                    {
                        documents = documents.Where(x => x.DateModified.ToLocalTime() <= model.ReportCsvToDate);
                    }
                }
                else
                {
                    if (model.ReportCsvFromDate != null)
                    {
                        documents = documents.Where(x => x.DateCreated.ToLocalTime() >= model.ReportCsvFromDate);
                    }

                    if (model.ReportCsvToDate != null)
                    {
                        documents = documents.Where(x => x.DateCreated.ToLocalTime() <= model.ReportCsvToDate);
                    }
                }

                model.ListInfo = new ListInfo { Format = ListFormat.Csv };
                model.Items = documents;
            }

            return GetListResult(model);
        }


        [RequiresPermission("Download")]
        [AcceptVerbs(HttpVerbs.Post)]
        public FileContentResult ExportXmlByDate(DocumentListViewModel model)
        {

            var folder = model.ReportCsvFolder as Folder;
            if (folder != null && folder.Documents.Any())
            {
                var documents = (IEnumerable<Document>)folder.Documents;

                if (!string.IsNullOrEmpty(model.SearchDateReportCsv) && model.SearchDateReportCsv.ToLower() == "datemodified")
                {
                    if (model.ReportCsvFromDate != null)
                    {
                        documents = documents.Where(x => x.DateModified.ToLocalTime() >= model.ReportCsvFromDate);
                    }

                    if (model.ReportCsvToDate != null)
                    {
                        documents = documents.Where(x => x.DateModified.ToLocalTime() <= model.ReportCsvToDate);
                    }
                }
                else
                {
                    if (model.ReportCsvFromDate != null)
                    {
                        documents = documents.Where(x => x.DateCreated.ToLocalTime() >= model.ReportCsvFromDate);
                    }

                    if (model.ReportCsvToDate != null)
                    {
                        documents = documents.Where(x => x.DateCreated.ToLocalTime() <= model.ReportCsvToDate);
                    }
                }

                model.ListInfo = new ListInfo { Format = ListFormat.Xml };
                model.Items = documents;
            }


            var xmlFile = new XmlResult<Document>(model.Items);

            var xmlString = xmlFile.BuildCasefolderXml();
            if (!xmlString.IsNullOrEmpty())
            {
                byte[] bytes = new byte[xmlString.Length * sizeof(char)];
                System.Buffer.BlockCopy(xmlString.ToCharArray(), 0, bytes, 0, bytes.Length);
                return File(bytes, "application/xml", string.Format("{0} ({1}).xml", folder.Code, folder.Name));
            }


            return null;
        }


    

        /// <summary>
        /// Actualiza la fecha de comprobación del Hash
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult UpdateRecordCheckHashDate(Guid id)
        {
            var document = DocumentService.GetDocument(id);

            if (document != null)
            {
                document.RecordDateHashChecked = DateTime.Now.ToUniversalTime();

                DocumentService.SaveDocument(document, false, false, false);

                return Json(true);
            }


            return Json(false);
        }

        private static IList<Guid> StaticContentsToDeleteList;

        /// <summary>
        /// Total de documentos en el repositorio Document que no tienen un Documento relacionado
        /// </summary>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult DocumentsToCleanCount()
        {
            var staticContentsToDelete =
                ContentService.FindAllFilesQueryOver().Select(x => x.Id)
                    .WithSubquery.WhereProperty(x => x.Id)
                    .NotIn(QueryOver.Of<Document>().Where(doc => doc.MainFile != null).Select(doc => doc.MainFile.Id)).And(x => x.RepositoryName == "Document" && x.Parent == null);

            StaticContentsToDeleteList = staticContentsToDelete.List<Guid>();

            return Json(StaticContentsToDeleteList.Count);
        }

        /// <summary>
        /// Total de documentos y expedientes que han perdido todos sus permisos
        /// </summary>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult RebuildContentLostPermissionCount()
        {
            List<string> result = new List<string>();
            var allAclEntriesContentId = AuthorizationService.FindAllAclCacheEntries().Select(x => x.Content.Id);
            var documentsToRebuild = DocumentService.FindAllDocuments().Where(x => !allAclEntriesContentId.Contains(x.Id)).Select(y => "{\"code\": \"" + y.Code + "\", \"id\": \"" + y.Id + "\", \"type\": \"document\"}");
            var casefoldersToRebuild = DocumentService.FindAllCaseFolders().Where(x => !allAclEntriesContentId.Contains(x.Id)).Select(y => "{\"code\": \"" + y.Code + "\", \"id\": \"" + y.Id + "\", \"type\": \"casefolder\"}");
            result.AddRange(documentsToRebuild);
            result.AddRange(casefoldersToRebuild);

            return Json(result);
        }

        /// <summary>
        /// Recalcular permisos en Documentos y Expedientes que han perdido todos sus permisos
        /// </summary>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult RebuildContentLostPermission()
        {
            var contentsRebuilded = 0;
            var error = 0;
            var codes = "";
            var result = "";
            try
            {
                //Expedientes.
                var idsCf = sendq($"SELECT caseFolderId  FROM CaseFolders WHERE  caseFolderId not in (SELECT contentId FROM[AclCacheEntries] where IsRemoved = 0 GROUP BY contentId)").List<Guid>();
                if (idsCf.Any())
                {
                    foreach (var content in idsCf)
                    {
                        var contents = ContentService.GetContent(content);
                        AuthorizationService.DeletePermissionCache(contents);
                        AuthorizationService.DeleteHierarchie(contents, false);
                        AuthorizationService.RebuildHierarchie(contents);
                        AuthorizationService.RebuildPermissionCache(contents, false);
                        codes += string.Format("{0}, ", contents.Code);
                        contentsRebuilded++;
                    }
                }
                //Documentos
                var ids = sendq($"SELECT documentId  FROM Documents WHERE documentId not in (SELECT contentId FROM [AclCacheEntries] where IsRemoved=0 GROUP BY contentId)").List<Guid>();
                if (ids.Any())
                {
                    foreach (var content in ids)
                    {
                        var contents = ContentService.GetContent(content);
                        ContentService.InheritPermissionsStaticContent(contents);
                        AuthorizationService.DeleteInheritPermissionCacheChildren(contents, true);
                        AuthorizationService.RebuildPermissionCacheChildren(contents, true);
                        codes += string.Format("{0}, ", contents.Code);
                        contentsRebuilded++;
                    }
                }
            }
            catch (Exception e)
            {
                result = e.Message + "<br>";
                error++;
            }

            return Json(
                new
                {
                    message = result,
                    contRebuilded = contentsRebuilded,
                    contError = error
                }
            );
        }
        private IQuery sendq(string querystring)
        {
            var bf = CreateSession();
            var session = (bf.GetSession());
            IQuery query = session.CreateSQLQuery(querystring);
            return query;
        }
        private BurrowFramework CreateSession()
        {
            var burrowFramework = new BurrowFramework();

            if (!burrowFramework.WorkSpaceIsReady)
            {
                burrowFramework.InitWorkSpace();
            }

            return burrowFramework;
        }


        /// <summary>
        /// Elimina los documentos en el repositorio Document que no tienen un Documento relacionado
        /// </summary>
        /// <returns></returns>
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult CleanDocuments(bool newCall)
        {
            if (StaticContentsToDeleteList == null || !StaticContentsToDeleteList.Any())
            {
                StaticContentsToDeleteList = null;
                return Json(
                    new
                    {
                        message = "Sin documentos",
                        docDeleted = 0,
                        docError = 0,
                        finish = true
                    }
                );
            }

            var stopTime = DateTime.Now.AddSeconds(3);

            var result = "";
            var count = 0;
            var error = 0;
            var finish = true;
            for (int i = StaticContentsToDeleteList.Count - 1; i >= 0; i--)
            {
                File file = null;
                try
                {
                    file = ContentService.GetFile(StaticContentsToDeleteList[i]);
                    AuditService.RegisterEntityAction(EventAction.Delete, HttpContext.User, file, file.Id, this.Resource("Messages, DeleteMainAnnex", file.Name));
                    ContentService.DeleteFile(StaticContentsToDeleteList[i]);
                    count++;
                }
                catch (Exception e)
                {
                    result += e.Message + "<br>";
                    error++;
                }
                StaticContentsToDeleteList.RemoveAt(i);
                if (DateTime.Now >= stopTime)
                {
                    finish = false;
                    break;
                }
            }

            return Json(
                    new
                    {
                        message = result,
                        docDeleted = count,
                        docError = error,
                        finish
                    }
                );
        }

        [RequiresPermission("Download")]
        [AcceptVerbs("GET")]
        public ActionResult GetFile(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);
            var onlyShow = !string.IsNullOrEmpty(Request.QueryString["onlyShow"]);
            if (model.Item == null)
            {
                if (!model.FileTempId.Equals(Guid.Empty))
                {
                    return RedirectToAction(onlyShow ? "GetFileWithoutMarkAsDownloaded" : "GetFile", "File", new { Id = model.FileTempId, area = "Network", repository = "Temp" });
                }

                TempData[MessageType.Error] = this.Resource("Document, MainFileEmpty");

                if (HttpContext.Request.UrlReferrer != null)
                    return Redirect(HttpContext.Request.UrlReferrer.ToString());
                return RedirectToAction("Show", "Documents", new { Id = model.Id });

            }

            // Un documento bloqueado no se puede descargar
            //if (model.Item.IsLocked && !(AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Unlock" }) && (HttpContext.User.Identity.Name.ToLower() == model.Item.LockedBy.ToLower() || HttpContext.User.Identity.Name.ToLower() == model.Item.Author.ToLower() || HttpContext.User.IsInRole(Role.Admin))) && !HttpContext.User.IsInRole(Role.Partner) && !HttpContext.User.IsInRole(Role.SuperUser))
            //{
            //    TempData[MessageType.Error] = this.Resource("Document, ForbidenDownloadALockedDocument");

            //    return RedirectToAction("Show", "Documents", new { Id = model.Id });
            //}

            if (model.Item.MainFile != null)
            {
                return RedirectToAction(onlyShow ? "GetFileWithoutMarkAsDownloaded" : "GetFile", "File", new { Id = model.Item.MainFile.Id.ToString(), area = "Network", repository = model.Item.MainFile.RepositoryName });
            }

            TempData[MessageType.Error] = this.Resource("Document, MainFileEmpty");
            if (HttpContext.Request.UrlReferrer != null)
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            return RedirectToAction("Show", "Documents", new { Id = model.Id });
        }

        [RequiresPermission("View")]

        [AcceptVerbs("POST")]
        public JsonResult UnmarkAsDownloaded(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                return Json(false);
            }

            if (model.Item.MainFile != null)
            {
                var user = UserService.GetUser(HttpContext.User.Identity.Name);

                if (user != null && model.Item.MainFile.DownloadedUsers.Contains(user))
                {
                    model.Item.MainFile.DownloadedUsers.Remove(user);
                    return Json(true);
                }
            }

            return Json(false);
        }

        [RequiresPermission("Edit")]
        [HttpGet]
        public ActionResult EditDocumentType(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Document), model.Id);
            }

            LoadFormModelData(model);

            Folder folder = model.Item.Folder;

            var isParentClosed = (folder != null && folder.IsClosed);

            if (isParentClosed)
            {
                TempData[MessageType.Error] = this.Resource("Document, ClosedFolder");


                return RedirectToAction("Show", new { Id = model.Id });
            }

            while ((folder as CaseFolder) != null)
            {
                folder = folder.Parent;
            }

            FieldValue relatedDocumentTypeFieldValue = folder.GetFieldValue(Folder.DefaultDocumentTypeMetadataCode);

            if (relatedDocumentTypeFieldValue != null && !string.IsNullOrEmpty(relatedDocumentTypeFieldValue.Value))
            {
                var docType = DocumentService.GetDocumentType(relatedDocumentTypeFieldValue.Value);

                if (docType != null)
                {
                    model.HasRelatedDocumentType = true;
                }
            }

            if (!model.HasRelatedDocumentType)
            {
                int level = 1;
                EntityTypeBase currentEntityType;

                if (model.RootEntityTypeLevel == 0)
                {
                    if (model.ResetEntityTypeTargetLevel <= 0)
                    {
                        model.EntityTypeTarget = model.Item.EntityType;
                    }
                    else
                    {
                        var actualDocumentType = model.Item.EntityType;

                        for (int i = 0; i < model.ResetEntityTypeTargetLevel; i++)
                        {
                            if (actualDocumentType.Parent != null)
                                actualDocumentType = actualDocumentType.Parent;
                            else
                                break;
                        }

                        model.EntityTypeTarget = actualDocumentType;
                    }

                    currentEntityType = model.EntityTypeTarget;
                    while (currentEntityType.Parent != null)
                    {
                        level++;
                        currentEntityType = currentEntityType.Parent;
                    }
                }
                else
                {
                    model.RootEntityTypeLevel = 0;

                    if (model.ResetEntityTypeTargetLevel <= 0)
                    {
                        model.EntityTypeTarget = model.Item.EntityType;
                    }

                    currentEntityType = model.EntityTypeTarget;
                    while (currentEntityType.Parent != null)
                    {
                        level++;
                        currentEntityType = currentEntityType.Parent;
                    }

                    model.EntityTypeTarget = currentEntityType;
                }

                model.RootEntityTypeLevel = level;
            }
            else
            {
                DocumentType documentType = DocumentService.GetDocumentType(relatedDocumentTypeFieldValue.Value);
                model.EntityTypeTarget = documentType;
            }

            model.PageInfo = GetChangeDocumentTypePageInfo(model);
            model.CanEditContent = AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, model.Item);
            return View("ChangeDocumentType", model);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult MultipleEditDocumentType(DocumentListViewModel model)
        {
            if (model.Items == null)
            {
                throw new ResourceNotFoundException("No hay documentos");
            }
            var firstDoc = model.Items.FirstOrDefault();

            if (DocumentService.IsGreaterThanLimit(model.Items.Count()))
            {
                var key = ConfigurationManager.AppSettings["LimitFormActionsMultiples"];
                if (!string.IsNullOrEmpty(key))
                {
                    TempData[MessageType.Error] = $"Se supero el limite ({key}) de documentos seleccionados";
                }
                else
                {
                    TempData[MessageType.Error] = "Se supero el limite de documentos seleccionados";//this.Resource("Document, ClosedFolder");
                }

                return RedirectToAction("Contents", "CaseFolders", new { Id = model.CurrentFolder.Id });
            }

            Folder folder = firstDoc.Folder;

            var isParentClosed = (folder != null && folder.IsClosed);

            if (isParentClosed)
            {
                TempData[MessageType.Error] = this.Resource("Document, ClosedFolder");


                return RedirectToAction("Show", new { Id = firstDoc.Id });
            }

            while ((folder as CaseFolder) != null)
            {
                folder = folder.Parent;
            }

            var hasRelatedDocumentType = false;

            FieldValue relatedDocumentTypeFieldValue = folder.GetFieldValue(Folder.DefaultDocumentTypeMetadataCode);

            if (relatedDocumentTypeFieldValue != null && !string.IsNullOrEmpty(relatedDocumentTypeFieldValue.Value))
            {
                var docType = DocumentService.GetDocumentType(relatedDocumentTypeFieldValue.Value);

                if (docType != null)
                {
                    hasRelatedDocumentType = true;
                }
            }

            if (!hasRelatedDocumentType)
            {
                int level = 1;
                EntityTypeBase currentEntityType;

                if (model.RootEntityTypeLevel == 0)
                {
                    if (model.ResetEntityTypeTargetLevel <= 0)
                    {
                        model.EntityTypeTarget = firstDoc.EntityType;
                    }
                    else
                    {
                        var actualDocumentType = firstDoc.EntityType;

                        for (int i = 0; i < model.ResetEntityTypeTargetLevel; i++)
                        {
                            if (actualDocumentType.Parent != null)
                                actualDocumentType = actualDocumentType.Parent;
                            else
                                break;
                        }

                        model.EntityTypeTarget = actualDocumentType;
                    }

                    currentEntityType = model.EntityTypeTarget;
                    while (currentEntityType.Parent != null)
                    {
                        level++;
                        currentEntityType = currentEntityType.Parent;
                    }
                }
                else
                {
                    model.RootEntityTypeLevel = 0;

                    if (model.ResetEntityTypeTargetLevel <= 0)
                    {
                        model.EntityTypeTarget = firstDoc.EntityType;
                    }

                    currentEntityType = model.EntityTypeTarget;
                    while (currentEntityType.Parent != null)
                    {
                        level++;
                        currentEntityType = currentEntityType.Parent;
                    }

                    model.EntityTypeTarget = currentEntityType;
                }

                model.RootEntityTypeLevel = level;
            }
            else
            {
                DocumentType documentType = DocumentService.GetDocumentType(relatedDocumentTypeFieldValue.Value);
                model.EntityTypeTarget = documentType;
            }

            model.PageInfo = new PageInfo() { Title = this.Resource("Document, ChangeDocumentTypeMultiple") };
            model.CanEditContent = AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, firstDoc);
            return View("ChangeDocumentTypeMultiple", model);
        }

        [RequiresPermission("Edit")]
        [HttpPost]
        public ActionResult MultipleChangeDocumentType(DocumentListViewModel model)
        {


            if (model.Items == null)
            {
                throw new ResourceNotFoundException("no hay documentos");
            }

            var success = true;

            foreach (var document in model.Items)
            {
                var result = DocumentService.ChangeDocumentType(document, (DocumentType)model.EntityTypeTarget, false);

                if (!result.IsSuccess)
                {
                    success = false;
                    TempData[MessageType.Error] += (this.Resource("Messages, TheDocumentCode") + ": " + document.Code + " : " + result.Message + " <br> ");
                }
                else
                {
                    if (document.Folder is CaseFolder)
                    {
                        var expediente = document.Folder as CaseFolder;
                        var caseFolderType = expediente.EntityType as CaseFolderType;
                        var elements = caseFolderType.CaseFolderElements.ToList();
                        var element = elements.FirstOrDefault(x => x.DocumentType.Code == model.EntityTypeTarget.Code);

                        if (element != null)
                        {
                            try
                            {
                                DocumentService.AssignDocumentToHolder(document.Folder as CaseFolder, document, element.Code);
                            }
                            catch (Exception e)
                            {
                                var error = e as ArgumentException;
                                TempData[MessageType.Error] += (this.Resource("Messages, TheDocumentCode") + ": " + document.Code + " : " + error.ParamName + " <br> ");
                            }
                        }

                    }
                }
            }

            if (success)
            {
                TempData[MessageType.Success] = this.Resource("Messages, ChangeDocumentTypeOK");
            }

            if (model.Items.FirstOrDefault().Folder.EntityDiscriminator == "folder")
            {
                return RedirectToAction("Explore", "Browser", new { Id = model.Items.FirstOrDefault().Folder.Id });
            }
            else
            {
                return RedirectToAction("Contents", "CaseFolders", new { Id = model.Items.FirstOrDefault().Folder.Id });
            }
        }

        [RequiresPermission("Edit")]
        [HttpPost]
        public ActionResult ChangeDocumentType(DocumentFormViewModel model)
        {
            var document = LoadItem(model);

            if (document == null)
            {
                throw new ResourceNotFoundException(typeof(Document), model.Id);
            }

            model.PageInfo = GetChangeDocumentTypePageInfo(model);

            var result = DocumentService.ChangeDocumentType(document, (DocumentType)model.Item.EntityType, false);

            if (result.IsSuccess)
            {
                if (string.IsNullOrEmpty(result.Message))
                {
                    TempData[MessageType.Success] = this.Resource("Messages, ChangeDocumentTypeOK");
                }
                else
                {
                    TempData[MessageType.Success] = result.Message;
                }
            }
            else
            {
                TempData[MessageType.Error] = result.Message;
            }

            return RedirectToAction("Show", new { Id = model.Id });
        }

        private PageInfo GetChangeDocumentTypePageInfo(DocumentFormViewModel model)
        {
            return new PageInfo
            {
                Title = string.Format("{0} : {1}", this.Resource("Document, ChangeDocumentType"), model.Item.Title.SingleString)
            };
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(DocumentListViewModel model)
        {
            var groups = new List<RelatedActionsGroup>();

            var relatedActions = base.GetCommonListAction(new List<string>());


            groups.Add(new RelatedActionsGroup { RelatedActions = relatedActions, Title = this.Resource("Core, Actions") });

            if (Adapting.Document.DocumentSettings.Current.ShowDocumentRenderViewFormOptions)
            {
                var previewActions = PreviewActionExtensions.GetPreviewGroupActions(this.HttpContext.User.Identity.Name,
                                                                                    this.Resource("Core, PreviewIn"),
                                                                                    "Document", "Documents", null, true);
                if (previewActions.Count() > 0)
                {
                    groups.Add(new RelatedActionsGroup
                    { RelatedActions = previewActions, Title = this.Resource("Core, Previews") });
                }
            }

            return groups;
        }

        [RequiresPermission("Edit")]
        public ActionResult CreateDocument(DocumentFormViewModel model)
        {
            model.CreateFromDocumentType = true;
            model.Item.Code = DocumentService.GenerateDocumentCode(model.Item.EntityType, model.Item.Folder);
            model.Item.Author = HttpContext.User.Identity.Name;
            model.Validate(this);
            if (ModelState.IsValid)
            {
                if (HttpContext.Request.Files.Count > 0)
                {
                    try
                    {
                        model.DynamicTemplateFile = UploadFile();
                        if (model.DynamicTemplateFile != null)
                            model.IsDynamicTemplate = true;
                    }
                    catch (Exception ex)
                    {
                        TempData[MessageType.Error] = ex.Message;
                        return Redirect(HttpContext.Request.UrlReferrer.ToString());
                    }
                }
                OnSave(model, model.Item);
                TempData[MessageType.Success] = this.Resource("Messages, NewOK");
                if (model.SaveAndContinue) return RedirectToAction("Edit", "Documents", new { Id = model.Item.Id });
                if (!string.IsNullOrEmpty(model.GoUrl))
                {
                    model.ActionToRedirect = HttpUtility.UrlDecode(model.GoUrl);
                    return Redirect(model.ActionToRedirect);
                }
                if (model.Item.Folder is CaseFolder)
                {
                    return RedirectToAction("CaseFolderExplore", "Browser", new { id = model.Item.Folder.Code });
                }
                return RedirectToAction("Explore", "Browser", new { id = model.Item.Folder.Code });
            }
            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");
            LoadFormModelData(model);
            model.PageInfo = this.GetPageInfo(model);
            model.RigthTabsActions = this.GetFormRightTabs(model);
            model.LeftTabsActions = this.GetFormLeftTabs(model);
            return View("FormMetadata", model);
        }

        [IsVisible]
        [RequiresPermission("Edit")]
        public ActionResult FormDocument(DocumentFormViewModel model)
        {
            model.Item.Title = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, DocumentSettings.SuggestTittle ? string.Format("{0} - {1}", this.Resource("Document, NewDocument"),
                model.Item.EntityType.Name.SingleString) : (model.Item.Title != null ? model.Item.Title.SingleString : string.Empty));

            if (model.Item.Class == null && model.Item.EntityType.Class != null)
            {
                model.Item.Class = model.Item.EntityType.Class;
            }

            model.PageInfo = new PageInfo
            {
                Title = this.Resource("Document, CreateDocumentOfType", model.Item.EntityType.Name.SingleString)
            };

            model.Cultures = GlobalSettings.Current.AvailableCultures;

            return View("FormMetadata", model);
        }

        [RequiresPermission("Administrator")]
        [HttpGet]
        public ActionResult ChangeDocumentProperties(DocumentFormViewModel model)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Document), model.Id);
            }

            if (model.ResetEntityTypeTargetLevel <= 0)
            {
                model.EntityTypeTarget = model.Item.EntityType;
            }
            else
            {
                var actualDocumentType = model.Item.EntityType;
                for (int i = 0; i < model.ResetEntityTypeTargetLevel; i++)
                {
                    if (actualDocumentType.Parent != null)
                        actualDocumentType = actualDocumentType.Parent;
                    else
                        break;
                }
                model.EntityTypeTarget = actualDocumentType;
            }

            model.PageInfo = new PageInfo
            {
                Title = string.Format("{0} : {1}", this.Resource("Document, ChangeDocumentProperties"), model.Item.Title.SingleString)
            };

            return View("ChangeDocumentProperties", model);
        }

        [RequiresPermission("Administrator")]
        [HttpPost]
        public ActionResult ChangeDocumentPropertiesAction(DocumentFormViewModel model)
        {
            var document = LoadItem(model);

            if (document == null)
            {
                throw new ResourceNotFoundException(typeof(Document), model.Id);
            }

            if (model.NewDateCreated == null)
            {
                TempData[MessageType.Error] = this.Resource("Core, DateTimeNotValid");
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            document.DateCreated = model.NewDateCreated.Value.ToUniversalTime();

            var saveDocument = false;

            if (!string.IsNullOrWhiteSpace(model.NewDocumentCode) && model.NewDocumentCode != document.Code)
            {
                if (DocumentService.ExistDocument(model.NewDocumentCode))
                {
                    TempData[MessageType.Error] = this.Resource("Core, RejectCode");
                    return Redirect(HttpContext.Request.UrlReferrer.ToString());
                }
                document.Code = model.NewDocumentCode;
                saveDocument = true;
            }

            if (model.ChangeDocumentMode && model.NewDocumentMode != document.Mode)
            {
                document.Mode = model.NewDocumentMode;
                saveDocument = true;
            }

            if (model.Item.Class != null && document.Class != model.Item.Class)
            {
                document.Class = model.Item.Class;
                saveDocument = true;
            }

            if (model.Item.VersionLabel != null && document.VersionLabel != model.Item.VersionLabel)
                document.VersionLabel = model.Item.VersionLabel;


            var deviceCode = DocumentCaptureMetadata.StandardNewCode;
            var deviceName = DocumentCaptureMetadata.StandardNewName;
            var newVersionTrd = this.ControllerContext.HttpContext.Request.Form["NewVersionTrd"];
            if (!string.IsNullOrEmpty(newVersionTrd))
            {
                Guid.TryParse(newVersionTrd, out Guid id);
                var trdVersion = TrdVersionService.GetTrdVersion(document.TrdVersionId);
                var newtrd = TrdVersionService.GetTrdVersion(id);
                if (trdVersion != null)
                {
                    if (newtrd != null && newVersionTrd != trdVersion.VersionLabel)
                    {
                        document.TrdVersionId = newtrd.Id;
                        saveDocument = true;
                    }
                }
            }
            var newTypeTrd = this.ControllerContext.HttpContext.Request.Form["NewTypeTrd"];
            if (!string.IsNullOrEmpty(newTypeTrd))
            {
                var trdEntityType = DocumentService.GetDocumentType(newTypeTrd);
               
                if (trdEntityType != null && trdEntityType.Id != document.TrdEntityType)
                {
                    document.TrdEntityType = trdEntityType.Id;
                    saveDocument = true;
                }
            }
            DocumentService.SetCaptureValues(document, deviceCode, deviceName);
            DocumentService.SetRegistryCaptureValues(document, deviceCode, model.NewDocumentCode != model.Item.Code ? model.NewDocumentCode : string.Empty);

            
            if (saveDocument)
                DocumentService.SaveDocument(document, false);

            return RedirectToAction("Show", new { Id = model.Id });
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetClassByMode(string mode)
        {
            List<SelectListItem> options = new List<SelectListItem>();

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var listClass = documentService.GetClass().Where(x => x.Mode == mode);
            foreach (var classItem in listClass)
            {
                options.Add(new SelectListItem { Value = classItem.Id.ToString(), Text = classItem.Name.ToString() + " (" + this.Resource(string.Format("Document, {0}", classItem.Mode)) + ")" });
            }
            return Json(new { options });
        }


        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult OnChangeType(string entityTypeId, string registryMode, string folderId)
        {
            Guid guid;

            if (Guid.TryParse(entityTypeId, out guid))
            {
                var documentType = DocumentService.GetDocumentType(guid);

                Guid folderGuid;
                var folder = Guid.TryParse(folderId, out folderGuid) ? DocumentService.GetFolder(folderGuid) : documentType.DefaultFolder;

                var mode = (DocumentRegistryMode)Enum.Parse(typeof(DocumentRegistryMode), registryMode);

                var code = DocumentService.GenerateDocumentCode(documentType, folder, mode, false, false);
                var onlyForms = documentType.OnlyForms;
                var isVersionable = documentType.Versionable;
                var entityTypeName = documentType.Name.ToString();

                var helper = GetNewHtmlHelper(this.ControllerContext);

                var document = new Document { Folder = folder, Mode = mode, Code = code, EntityType = documentType };

                var mandatory = helper.DrawCompulsoryMetadatasFromEntityType(documentType, document);

                return Json(new { code = code, onlyForms = onlyForms, isVersionable = isVersionable, entityTypeName = entityTypeName, mandatoryMetadatas = mandatory.ToHtmlString() });
            }

            return Json(false);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ValidateVersion(string documentCode, string version)
        {
            ErrorResult result = DocumentService.ValidateExistingVersion(documentCode, version);

            if (!result.IsSuccess)
            {
                return Json(new { error = true, reason = result.Message });
            }

            return Json(new { error = false, reason = string.Empty });
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMinFolderInfo(string Id)
        {
            Guid guid;
            CaseFolder casefolder = null;
            Folder folder = null;
            if (Guid.TryParse(Id, out guid))
            {
                casefolder = DocumentService.GetCaseFolder(guid);
                if (casefolder == null)
                {
                    folder = DocumentService.GetFolder(guid);
                }
            }
            else
            {
                casefolder = DocumentService.GetCaseFolder(Id);
                if (casefolder == null)
                {
                    folder = DocumentService.GetFolder(Id);
                }
            }

            var holderInfo = MvcHtmlString.Empty;
            var state = string.Empty;
            if (casefolder != null)
            {
                var count = casefolder.Documents.Count;
                holderInfo = count > 0 ? (casefolder.CaseFolderHolders != null && !((CaseFolderType)casefolder.EntityType).IsStorageType) ? DocumentExtensions.CaseFolderInformation(null, casefolder) : MvcHtmlString.Create(string.Format("({0})", count)) : MvcHtmlString.Empty;
                if (!casefolder.WorkflowState.IsNullOrEmpty())
                {
                    state = this.Resource(string.Format("Workflow, {0}", casefolder.WorkflowState)).SanitizeWorkflow();
                }
            }

            var tostring = CreateMinInfoFolder(casefolder ?? folder, holderInfo, state);
            return Json(new { error = false, reason = tostring });
        }
        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetFolderInfo(string Id)
        {
            Guid guid;
            CaseFolder casefolder = null;
            Folder folder = null;
            if (Guid.TryParse(Id, out guid))
            {
                casefolder = DocumentService.GetCaseFolder(guid);
                if (casefolder == null)
                {
                    folder = DocumentService.GetFolder(guid);
                }
            }
            else
            {
                casefolder = DocumentService.GetCaseFolder(Id);
                if (casefolder == null)
                {
                    folder = DocumentService.GetFolder(Id);
                }
            }

            var _folder = casefolder ?? folder;
            if (_folder == null) return Json(new { error = true, reason = "Id or Code not found." });

            var rep = new
            {
                type = _folder.GetType().Name,
                code = _folder.Code,
                id = _folder.Id.ToString(),
                isClosed = _folder.IsClosed,
                isArchived = _folder.IsArchived,
                isRecord = _folder.IsRecord,
                isProtected = _folder.IsProtected,
                isRemoved = _folder.IsRemoved,
                isComplete = _folder is CaseFolder ? ((CaseFolder)_folder).IsCompleted : false,
                isLabeled = _folder is CaseFolder ? ((CaseFolder)_folder).IsLabeled : false,
                error = false,
                reason = ""
            };

            return Json(rep);
        }

        private string CreateMinInfoFolder(Folder folder, MvcHtmlString caseFolderInfo, string state)
        {
            var result = "";
            if (folder != null)
            {
                //Comprueba si es un expediente
                var isCasefolder = caseFolderInfo != MvcHtmlString.Empty;

                //Diferencia de textos entre expedientes y carpetas
                var entityTypeRes = isCasefolder ? "CaseFolderType" : "FolderType";

                //Diferencia de valores entre expedientes y carpetas
                var documentCount = isCasefolder ? caseFolderInfo.ToString() : FolderService.CountDocuments(folder).ToString();

                //Todas las carpetas hijas
                var chidFolders = FolderService.FindAllowedChildFoldersAndCaseFolders(folder, HttpContext.User, "View");

                var metadataInfoRiskAssessment = AuthorizationService.GetLevelRiskAssign(folder);
                //var metadataInfoRiskAssessment = GetInfoMetadataInfoRiskAssessment(folder);
                result = "<table><tbody>";
                const string formatdivs = "<tr><td class=\"tcolumna1\"><strong>{0}</strong></td><td class=\"tcolumna2\"><strong>{1}</strong></td></tr>";
                result += string.Format(formatdivs, this.Resource("Document, Code") + ":", folder.Code);
                if (isCasefolder) result += string.Format(formatdivs, this.Resource("Core, State") + ":", state);
                result += string.Format(formatdivs, this.Resource("Document, " + entityTypeRes) + ":", folder.EntityType.Name.SingleString);
                result += string.Format(formatdivs, this.Resource("Document, Folders") + ":", chidFolders.Where(x => !x.IsArchived).RowCount() + " Activas / " + chidFolders.Where(x => x.IsArchived).RowCount() + " Inactivas");
                result += string.Format(formatdivs, this.Resource("Document, Documents") + ":", documentCount);
                result += string.Format(formatdivs, this.Resource("Document, Author") + ":", folder.Author);
                result += string.Format(formatdivs, "Creación:", folder.DateCreated.ToLocalTime());
                result += string.Format(formatdivs, "Modificación:", folder.DateModified.ToLocalTime());
                result += !string.IsNullOrEmpty(metadataInfoRiskAssessment) ? string.Format(formatdivs, this.Resource("Core, RiskIndex") + ":",
                    "<span style=\"white-space: pre-line;line-height: 1;max-width: 350px;display: -webkit-inline-box;-webkit-line-clamp: 3;overflow: hidden;-webkit-box-orient: vertical;\">"
                    + metadataInfoRiskAssessment) +
                    "</span>" : "";
                result += "</tbody></table>";
            }
            return result;
        }
        public string GetInfoMetadataInfoRiskAssessment(Folder folder)
        {
            var type = folder.GetType().Name;
            var field = CustomFieldService.GetFieldValueContent(folder, "InfoRiskAssessment_" + type);
            if (field != null && field.Field.Type == "InfoRiskAssessment" && !string.IsNullOrEmpty(field.Value))
            {
                var values = field.Value.Split('|');
                var list = (values.FirstOrDefault(x => x.Contains("list=")) ?? "").Replace("list=", "");
                var date = (values.FirstOrDefault(x => x.Contains("date=")) ?? "").Replace("date=", "");
                var text = (values.FirstOrDefault(x => x.Contains("reason=")) ?? "").Replace("reason=", "");
                if (!string.IsNullOrEmpty(list))
                {
                    var item = new Core.Web.Metadata.InfoRiskAssessmentField().GetList()[list];
                    var result = "";
                    result += !string.IsNullOrEmpty(date) ? ", " + this.Resource("Core, DateToExpire") + ": " + date : "";
                    result += !string.IsNullOrEmpty(text) ? "\n" + this.Resource("Core, MotiveAction") + ": " + text : "";
                    return item + result;
                }
            }

            return "";
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMinUserInfo(string Id)
        {
            var user = UserService.GetUser(Id);

            var result = "";
            if (user != null)
            {
                result = "<table><tbody>";
                var organizations = "";
                const string formatdivs = "<tr><td class=\"tcolumna1\"><strong>{0}</strong></td><td style=\"padding: 0px;\"><strong>{1}</strong></td></tr>";
                //result += string.Format(formatdivs, this.Resource("Core, Username")+":",user.UserName);
                if (user.Organizations.Any())
                {
                    foreach (var orgCodeName in user.Organizations.OrderBy(x => x.Code).Select(x => new { x.Code, x.Name }))
                    {
                        organizations += string.Format("<p style='padding: 0px;'><strong>{0}, {1}</strong></p>", orgCodeName.Code, orgCodeName.Name);
                    }
                }

                result += string.Format(formatdivs, this.Resource("Core, User") + ":", user);
                result += string.Format(formatdivs, this.Resource("Core, Code") + ":", user.Name);
                result += string.Format(formatdivs, this.Resource("Core, Email") + ":", user.Email);
                result += string.Format(formatdivs, this.Resource("Core, State") + ":", string.Format("{0}", user.Enabled ? this.Resource("Core, Active") : this.Resource("Core, Inactive")));
                result += string.Format(formatdivs, this.Resource("Core, receiveNotifications") + ":", string.Format("{0}", user.AllowMailing ? this.Resource("Core, Yes") : this.Resource("Core, No")));
                result += string.Format(formatdivs, this.Resource("Core, Organizations") + ":", organizations);

                result += "</tbody></table>";
            }

            return Json(new { error = false, reason = result });
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMinDocumentTypeInfo(string Id)
        {
            Guid guid;
            Guid.TryParse(Id, out guid);
            var docType = DocumentService.GetDocumentType(guid);

            var result = "";
            if (docType != null)
            {
                result = "<table><tbody><caption style=\"background: none;border: none;\">" + this.Resource("Document, DocumentType") + "</caption>";
                const string formatdivs = "<tr><td class=\"tcolumna1\"><strong>{0}</strong></td><td class=\"tcolumna2\"><strong>{1}</strong></td></tr>";
                result += string.Format(formatdivs, this.Resource("Document, Code") + ":", docType.Code);
                result += string.Format(formatdivs, this.Resource("Core, Name") + ":", HttpUtility.HtmlEncode(docType.Name.SingleString));
                result += string.Format(formatdivs, this.Resource("Document, WorkflowCode") + ":", docType.Workflow != null ? docType.Workflow.Code : string.Empty);
                result += string.Format(formatdivs, this.Resource("Document, Description") + ":", docType.Description);
                result += "</tbody></table>";
            }

            return Json(new { error = false, reason = result });
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMinCommentsInfo(string Id)
        {
            var result = "";
            if (!string.IsNullOrEmpty(Id))
            {
                result = "<table><tbody>";
                const string formatdivs = "<tr><td class=\"tcolumna2\"><strong>{0}</strong></td></tr>";
                result += string.Format(formatdivs, Id);
                result += "</tbody></table>";
            }

            return Json(new { error = false, reason = result });
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMinCaseFolderTypeInfo(string Id)
        {
            Guid guid;
            Guid.TryParse(Id, out guid);
            var caseFolderType = DocumentService.GetCaseFolderType(guid);

            var result = "";
            if (caseFolderType != null)
            {
                result = "<table><tbody>";
                const string formatdivs = "<tr><td class=\"tcolumna1\"><strong>{0}</strong></td><td class=\"tcolumna2\"><strong>{1}</strong></td></tr>";
                result += string.Format(formatdivs, this.Resource("Document, Code") + ":", caseFolderType.Code);
                result += string.Format(formatdivs, this.Resource("Core, Name") + ":", HttpUtility.HtmlEncode(caseFolderType.Name.SingleString));
                result += string.Format(formatdivs, this.Resource("Document, WorkflowCode") + ":", caseFolderType.Workflow != null ? caseFolderType.Workflow.Code : string.Empty);
                result += string.Format(formatdivs, this.Resource("Document, Description") + ":", caseFolderType.Description);
                result += "</tbody></table>";
            }

            return Json(new { error = false, reason = result });
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetMinCaseFolderHolderInfo(string Id)
        {
            Guid guid;
            Guid.TryParse(Id, out guid);
            var caseFolderHolder = DocumentService.GetCaseFolderHolder(guid);

            var result = "";
            if (caseFolderHolder != null)
            {
                result = "<table><tbody><caption style=\"background: none;border: none;\">" + this.Resource("Document, CaseFolderElement") + "</caption>";
                const string formatdivs = "<tr><td class=\"tcolumna1\"><strong>{0}</strong></td><td class=\"tcolumna2\"><strong>{1}</strong></td></tr>";
                result += string.Format(formatdivs, this.Resource("Document, Code") + ":", caseFolderHolder.CaseFolderElement.Code);
                result += string.Format(formatdivs, this.Resource("Core, Name") + ":", caseFolderHolder.CaseFolderElement.Name);
                result += string.Format(formatdivs, this.Resource("Core, Cardinality") + ":", caseFolderHolder.CaseFolderElement.GetCardinalityText);
                result += string.Format(formatdivs, this.Resource("Core, Compulsory") + ":", caseFolderHolder.CaseFolderElement.Mandatory ? this.Resource("Core, Yes") : this.Resource("Core, No"));

                if (caseFolderHolder.DateClassification != null)
                    result += string.Format(formatdivs, string.Format("{0} Clasif", this.Resource("Core, Date")), caseFolderHolder.DateClassification?.ToString("dd/MM/yyyy HH:mm:ss"));

                result += "</tbody></table>";
            }

            return Json(new { error = false, reason = result });
        }

        [RequiresPermission("View")]
        public ActionResult RelateBetweenDocuments()
        {
            var documents = new List<Document>();
            documents.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocument(x), this);

            if (DocumentService.IsGreaterThanLimit(documents.Count))
            {
                var key = ConfigurationManager.AppSettings["LimitFormActionsMultiples"];
                if (!string.IsNullOrEmpty(key))
                {
                    TempData[MessageType.Error] = $"Se supero el limite ({key}) de documentos seleccionados";
                }
                else
                {
                    TempData[MessageType.Error] = "Se supero el limite de documentos seleccionados";//this.Resource("Messages, AlertSelectMoreThanOne");
                }
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            if (documents.Count > 1)
            {
                foreach (var doc in documents)
                {
                    for (int i = documents.IndexOf(doc) + 1; i < documents.Count(); i++)
                    {
                        var docRel = documents[i];

                        // Si la relaciï¿½n doc-docRel ya existï¿½a no la duplico
                        if (ContentService.FindAllContentRelations(doc).Where(x => x.Target == docRel).Count() == 0)
                        {
                            var relation = new ContentRelation { Target = docRel, Source = doc };
                            ContentService.SaveContentRelation(relation);
                        }
                        // Si la relaciï¿½n docRel-doc ya existï¿½a no la duplico
                        if (ContentService.FindAllContentRelations(docRel).Where(x => x.Target == doc).Count() == 0)
                        {
                            var relation = new ContentRelation { Target = doc, Source = docRel };
                            ContentService.SaveContentRelation(relation);
                        }

                    }
                    //Se actualiza el documento indicando que tiene relaciones
                    if (!doc.HasRelations)
                    {
                        doc.HasRelations = true;
                        DocumentService.SaveDocument(doc, false);
                    }
                }
                TempData[MessageType.Success] = this.Resource("Document, NewRelationMessage", this.Resource("Document, Documents").ToLower());
            }
            else
            {
                TempData[MessageType.Error] = this.Resource("Messages, AlertSelectMoreThanOne");
            }

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetLastUpdate(string id)
        {
            Document document = null;
            Guid guid;

            if (Guid.TryParse(id, out guid))
            {
                document = DocumentService.GetDocument(guid);

                if (document == null)
                {
                    return Json(string.Empty);
                }
            }

            if (document == null) return Json(string.Empty);

            return Json(document.DateModified.Ticks.ToString());
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult IsDocumentTypeLocked(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Json("No se pudo realizar la operación, intetelo nuevamente (Id del tipo vácio)");
            }

            Guid guid;
            if (Guid.TryParse(id, out guid))
            {
                var docType = DocumentService.GetDocumentType(guid);

                if (docType == null)
                {
                    return Json("No se pudo realizar la operación, intetelo nuevamente (El id del tipo no corresponde a ninguno en abox)");
                }

                if (docType.IsLocked)
                {
                    return Json("El tipo documental seleccionado está bloqueado");
                }

                return Json(string.Empty);
            }

            return Json("No se pudo realizar la operación, intetelo nuevamente (El Id no es un guid)");
        }

        [RequiresPermission("")]
        public JsonResult GetDocumentsTypes(string documentType, string hFolderId, string hDocumentTypeId, string mode)
        {
            IEnumerable<DocumentType> result = new List<DocumentType>();
            IEnumerable<DocumentType> filteredDocumentTypes = new List<DocumentType>();
            DocumentType typeParent = null;
            var includeChildren = true;

            List<object> docsTypes = new List<object>();

            var regularExpression = "";

            switch (mode)
            {
                case "In":
                    regularExpression = DocumentSettings.ModeInRegularExpression;
                    break;
                case "Out":
                    regularExpression = DocumentSettings.ModeOutRegularExpression;
                    break;
                case "Normal":
                    regularExpression = DocumentSettings.ModeNormalRegularExpression;
                    break;
            }

            if (!string.IsNullOrEmpty(documentType))
            {
                if (!string.IsNullOrEmpty(hFolderId))
                {
                    var folder = DocumentService.GetFolder(new Guid(hFolderId));
                    if (folder != null)
                    {
                        var relatedDocumentType = folder.GetFieldValue(Folder.DefaultDocumentTypeMetadataCode);
                        if (relatedDocumentType != null && !string.IsNullOrEmpty(relatedDocumentType.Value))
                        {
                            typeParent = DocumentService.GetDocumentType(relatedDocumentType.Value);

                            var isDocumentTypeFixed = folder.GetFieldValue("isDocumentTypeFixed");
                            if (isDocumentTypeFixed != null && !string.IsNullOrEmpty(isDocumentTypeFixed.Value))
                            {
                                includeChildren = isDocumentTypeFixed.Value.Equals("false");
                            }
                        }
                    }
                }
                if (typeParent == null && !string.IsNullOrEmpty(hDocumentTypeId))
                {
                    typeParent = DocumentService.GetDocumentType(new Guid(hDocumentTypeId));
                }


                var documentTypeNormalizado = documentType.ToLower().Normalize(NormalizationForm.FormD);
                Regex reg = new Regex("[^a-zA-Z0-9 ]");
                string docTypeSinAcentos = reg.Replace(documentTypeNormalizado, "");

                filteredDocumentTypes = typeParent != null ? DocumentService.FindAllDocumentTypesFiltered(typeParent, docTypeSinAcentos, includeChildren, regularExpression) :
                                                             DocumentService.FindAllDocumentTypesFiltered(docTypeSinAcentos, regularExpression);

                if (filteredDocumentTypes.Any())
                {
                    result = filteredDocumentTypes.OrderBy(x => x.Code);

                    foreach (var docType in result)
                    {
                        docsTypes.Add(new { id = docType.Id.ToString(), name = docType.Name.SingleString, code = docType.Code });
                    }
                }
            }

            return Json(docsTypes);
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditListDocuments(DocumentListViewModel model)
        {
            Document firstDocument = model.Items.FirstOrDefault();

            var mainFileType = DocumentService.ShowViewAndEditButton(firstDocument);

            string codes = model.Items.Aggregate("", (current, document) => current + document.Code + ",");

            var documentFormViewModel = new DocumentFormViewModel()
            {
                Id = firstDocument.Id,
                DocumentsCodeListToShow = codes,
                ShowMenuOtherDocuments = true,
                DocumentVersion = firstDocument.VersionLabel,
                Cultures = GlobalSettings.Current.AvailableCultures,
                Item = firstDocument,

            };

            switch (mainFileType)
            {
                case DocumentMainFileType.Swf:
                    return ViewAndEditFlash(documentFormViewModel);
                case DocumentMainFileType.Tif:
                case DocumentMainFileType.Mht:
                case DocumentMainFileType.Mail:
                case DocumentMainFileType.Pdf:
                    return ViewAndEditPdf(documentFormViewModel);
                case DocumentMainFileType.Image:
                    return ViewAndEditImage(documentFormViewModel);
                case DocumentMainFileType.PlainText:
                    return ViewAndEditPlainText(documentFormViewModel);
                //case DocumentMainFileType.Tif:
                //    actionToPerfom = "ViewAndEditTif";
                //    break;
                case DocumentMainFileType.Multimedia:
                    return ViewAndEditMultimedia(documentFormViewModel);
                case DocumentMainFileType.Document:
                    return ViewAndEditDocument(documentFormViewModel);
                default:
                    break;
            }

            return ViewAndEditImage(documentFormViewModel);

        }
        public static bool ValidatePathOCR()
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
        public File CreateAndSaveFile(string pathPdf, string docCode, string nameFile)
        {
            var fileInfo = new FileInfo(pathPdf);
            var name = Path.GetFileName(fileInfo.Name);
            var index = name.IndexOf("_", StringComparison.Ordinal);
            var file = new File
            {
                Code = docCode + "_" + DateTime.Now.Ticks,
                Size = fileInfo.Length,
                MimeType = "application/pdf",
                Name = name.Substring(index + 1, name.Length - index - 1),
                Path = nameFile + ".pdf",
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                AuthorName = HttpContext.User.Identity.Name,
                Description = "Convertido a PDF/A y parseado por OCR con fecha " + DateTime.Now + " por: " + HttpContext.User.Identity.Name
            };

            var stream = RepositoryService.GetRepository(FileRepository.TempRepository).GetContent(pathPdf);
            RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(stream, file);
            stream.Close();
            return file;
        }
        public void OcrProcess(string pathLib, string documetnPath)
        {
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
                //Language to process the OCR
                //mas adelante se pondra en configuracion/parametrizacion
                processor.Settings.Language = "spa";
                processor.PerformOCR(lDoc, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Content\Syncfusion\OCRProcessor\Tessdata\"));
                lDoc.Save();
                lDoc.Close(true);
            }
        }
        [RequiresPermission("Edit")]
        [HttpGet]
        public ActionResult ConvertToPDFAOcr(DocumentFormViewModel model)
        {
            string message = "";
            Document document = new Document();
            document = DocumentService.GetDocument(model.Code);
            //document.GetSignatureProperties()
            try
            {

                bool Is_PDFA = bool.Parse(IsPFDA(document.MainFile));
                //bool.TryParse(IsPFDA(document.MainFile), out bool IsPDFA);
                if (!Is_PDFA)
                {

                    var Filepath = string.Format("{0}\\{1}", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, document.MainFile.Path);
                    if (!System.IO.File.Exists(Filepath))
                    {
                        TempData[MessageType.Error] = string.Format(this.Resource("Document, FailVerifyDocumentsOCR", document.Name.ToString())) + " <br/>";
                        return RedirectToAction("Show", "Documents", new { Id = model.Code });
                    }
                    var pathLib = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Content\Syncfusion\OCRProcessor");
                    switch (document.MainFile.MimeType)
                    {
                        case "application/pdf":
                            //Create a new document with PDF/A standard.
                            var lpdf = new PdfLoadedDocument(Filepath);
                            Syncfusion.Pdf.PdfDocument pdfA = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);
                            pdfA.Append(lpdf);
                            if (lpdf.Form != null)
                            {
                                foreach (Syncfusion.Pdf.Interactive.PdfField field in lpdf.Form.Fields)
                                {
                                    var sign = field as PdfLoadedSignatureField;
                                    if (sign != null)
                                    {
                                        pdfA.Form.Fields.Clear();
                                    }
                                }
                            }
                            var pathPdf = string.Format("{0}\\{1}", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, document.MainFile.Path);
                            pdfA.Save(pathPdf);
                            pdfA.Close();
                            OcrProcess(pathLib, pathPdf);
                            if (!DocumentService.GetSignInfoJson(document.MainFile.Id).IsNullOrEmpty() || document.IsRecord)
                            {

                                var filepdf = CreateAndSaveFile(pathPdf, document.Code, document.Name);
                                if (document.MainFile != null)
                                {
                                    document.RemoveChildren(document.MainFile);
                                    document.MainFile = null;
                                    filepdf.Parent = document;
                                    document.MainFile = filepdf;
                                    RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).RemoveContent(pathPdf);
                                    ContentService.SaveFile(filepdf, true);
                                }
                                //document.AddChildren(filepdf);
                                //ContentService.SaveFile(filepdf, true);
                                //document.DateModified = DateTime.Now.ToUniversalTime();
                                //DocumentService.SaveDocument(document, false);
                            }
                            else
                            {
                                var filepdf = CreateAndSaveFile(pathPdf, document.Code, document.Code + "-" + document.Name);
                                if (document.MainFile != null)
                                {
                                    document.RemoveChildren(document.MainFile);
                                    document.MainFile = null;
                                    filepdf.Parent = document;
                                    document.MainFile = filepdf;
                                    RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).RemoveContent(pathPdf);
                                    ContentService.SaveFile(filepdf, true);
                                }
                            }
                            message += string.Format(this.Resource("Document, SuccessVerifyDocumentsOCR", document.Name.ToString())) + " <br/>";
                            break;
                        case "image/jpg":
                        case "image/jpeg":
                        case "image/png":
                            var path = string.Format("{0}\\{1}",
                                                     RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath,
                                                     document.MainFile.Path);
                            if (!System.IO.File.Exists(path))
                            {
                                TempData[MessageType.Error] = string.Format(this.Resource("Document, FailVerifyDocumentsOCR", document.Name.ToString())) + " <br/>";
                                return RedirectToAction("Show", "Documents", new { Id = model.Code });
                            }
                            Syncfusion.Pdf.PdfDocument doc = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);
                            PdfSection section = doc.Sections.Add();
                            Syncfusion.Pdf.PdfPage page = section.Pages.Add();
                            PdfGraphics g = page.Graphics;
                            Syncfusion.Pdf.Graphics.PdfImage image = new PdfBitmap(path);
                            g.DrawImage(image, 0, 0, page.Graphics.ClientSize.Width, page.Graphics.ClientSize.Height);
                            var nameWithoutExtPng = document.MainFile.Name.Substring(0, document.MainFile.Name.LastIndexOf("."));
                            var pathPdfimg = string.Format("{0}\\{1}.pdf", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, nameWithoutExtPng);
                            doc.Save(pathPdfimg);
                            doc.Close();
                            OcrProcess(pathLib, pathPdfimg);
                            if (document.IsRecord)
                            {
                                var filepdf3 = CreateAndSaveFile(pathPdfimg, document.Code, nameWithoutExtPng);
                                if (document.MainFile != null)
                                {
                                    var annexToMove = document.MainFile;
                                    annexToMove.Parent = document;
                                    document.AddChildren(annexToMove);
                                    ContentService.SaveFile(annexToMove, true);
                                    document.MainFile = null;
                                    filepdf3.Parent = document;
                                    document.MainFile = filepdf3;
                                    RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).RemoveContent(pathPdfimg);
                                    ContentService.SaveFile(filepdf3, true);



                                }
                                //document.AddChildren(filepdf3);
                                //ContentService.SaveFile(filepdf3, true);
                                //document.DateModified = DateTime.Now.ToUniversalTime();
                                //DocumentService.SaveDocument(document, false);
                            }
                            else
                            {
                                var filepdf3 = CreateAndSaveFile(pathPdfimg, document.Code, nameWithoutExtPng);
                                if (document.MainFile != null)
                                {
                                    //DocumentService.RecordToDocument(document);
                                    //mover anexo principal a secundario
                                    var annexToMove = document.MainFile;
                                    annexToMove.Parent = document;
                                    document.AddChildren(annexToMove);
                                    ContentService.SaveFile(annexToMove, true);
                                    document.MainFile = null;
                                    filepdf3.Parent = document;
                                    document.MainFile = filepdf3;
                                    RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).RemoveContent(pathPdfimg);
                                    ContentService.SaveFile(filepdf3, true);
                                    // DocumentService.DocumentToRecord(document);
                                }
                            }
                            message += string.Format(this.Resource("Document, SuccessVerifyDocumentsOCR", document.Name.ToString())) + " <br/>";
                            break;
                        case "image/tiff":
                        case "image/x-tiff":
                            var pathTif = string.Format("{0}\\{1}", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, document.MainFile.Path);
                            if (!System.IO.File.Exists(pathTif))
                            {
                                TempData[MessageType.Error] = string.Format(this.Resource("Document, FailVerifyDocumentsOCR", document.Name.ToString())) + " <br/>";
                                return RedirectToAction("Show", "Documents", new { Id = model.Code });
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
                            var nameWithoutExt = document.MainFile.Name.Substring(0, document.MainFile.Name.LastIndexOf("."));
                            var pathPdf2 = string.Format("{0}\\{1}.pdf", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, nameWithoutExt);
                            docTif.Save(pathPdf2);
                            docTif.Close();
                            OcrProcess(pathLib, pathPdf2);
                            if (document.IsRecord)
                            {

                                var filepdf2 = CreateAndSaveFile(pathPdf2, document.Code, nameWithoutExt);
                                if (document.MainFile != null)
                                {
                                    //DocumentService.RecordToDocument(document);
                                    //mover anexo principal a secundario
                                    var annexToMove = document.MainFile;
                                    annexToMove.Parent = document;
                                    document.AddChildren(annexToMove);
                                    ContentService.SaveFile(annexToMove, true);
                                    document.MainFile = filepdf2;
                                    ContentService.SaveFile(filepdf2, true);
                                    //DocumentService.DocumentToRecord(document);
                                }

                                //var filepdf2 = CreateAndSaveFile(pathPdf2, document.Code, nameWithoutExt);
                                //document.AddChildren(filepdf2);
                                //ContentService.SaveFile(filepdf2, true);
                                //document.DateModified = DateTime.Now.ToUniversalTime();
                                //DocumentService.SaveDocument(document, false);
                            }
                            else
                            {
                                var filepdf2 = CreateAndSaveFile(pathPdf2, document.Code, nameWithoutExt);
                                if (document.MainFile != null)
                                {
                                    //DocumentService.RecordToDocument(document);
                                    //mover anexo principal a secundario
                                    var annexToMove = document.MainFile;
                                    annexToMove.Parent = document;
                                    document.AddChildren(annexToMove);
                                    ContentService.SaveFile(annexToMove, true);
                                    document.MainFile = filepdf2;
                                    ContentService.SaveFile(filepdf2, true);
                                    //DocumentService.DocumentToRecord(document);
                                }
                            }
                            message += string.Format(this.Resource("Document, SuccessVerifyDocumentsOCR", document.Name.ToString())) + " <br/>";
                            break;
                        default:
                            message += string.Format(this.Resource("Document, WarningMimeTypeOCR", document.Name.ToString(), document.MainFile.MimeType.ToString())) + " <br/>";
                            break;
                    }
                }
                else
                {
                    message += "" + string.Format(this.Resource("Document, SuccessPreviouslyDocumentsOCR", document.Name.ToString())) + " <br/>";
                }
            }
            catch (FormatException)
            {
                TempData[MessageType.Error] = string.Format(this.Resource("Document, ErrorVerifyDocumentsOCR", document.Name.ToString(), "No Existe un Anexo principal por favor verifique que exista el fichero")) + " <br/>";
                return RedirectToAction("Show", "Documents", new { Id = model.Code });
            }
            catch (Exception a)
            {
                TempData[MessageType.Error] = string.Format(this.Resource("Document, ErrorVerifyDocumentsOCR", document.Name.ToString(), a.Message)) + " <br/>";
                return RedirectToAction("Show", "Documents", new { Id = model.Code });
            }
            //------------------------------------------------------------------------------------------------------------------------
            //------------------------------------------------------------------------------------------------------------------------------------
            TempData[MessageType.Success] = message;
            return RedirectToAction("Show", "Documents", new { Id = model.Code });
        }
        [RequiresPermission("Edit")]
        public ActionResult MultipleOCRDocuments()
        {
            string message = "";
            var documents = new List<Document>();
            documents.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocument(x), this);
            if (documents != null)
            {
                foreach (var doc in documents)
                {
                    Document document = DocumentService.GetDocument(doc.Id);

                    try
                    {
                        bool Is_PDFA = bool.Parse(IsPFDA(document.MainFile));
                        if (!Is_PDFA)
                        {
                            var Filepath = string.Format("{0}\\{1}", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, doc.MainFile.Path);
                            if (!System.IO.File.Exists(Filepath))
                            {
                                message += string.Format(this.Resource("Document, FailVerifyDocumentsOCR", doc.MainFile.Name.ToString())) + " <br/>";
                            }
                            var pathLib = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Content\Syncfusion\OCRProcessor");
                            switch (doc.MainFile.MimeType)
                            {
                                case "application/pdf":
                                    //Create a new document with PDF/A standard.
                                    var lpdf = new PdfLoadedDocument(Filepath);
                                    Syncfusion.Pdf.PdfDocument pdfA = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);
                                    pdfA.Append(lpdf);
                                    if (lpdf.Form != null)
                                    {
                                        foreach (Syncfusion.Pdf.Interactive.PdfField field in lpdf.Form.Fields)
                                        {
                                            var sign = field as PdfLoadedSignatureField;
                                            if (sign != null)
                                            {
                                                pdfA.Form.Fields.Clear();
                                            }
                                        }
                                    }
                                    var pathPdf = string.Format("{0}\\{1}", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, document.MainFile.Path);
                                    pdfA.Save(pathPdf);
                                    pdfA.Close();
                                    OcrProcess(pathLib, pathPdf);
                                    var filepdf1 = CreateAndSaveFile(pathPdf, document.Code, document.Name);
                                    if (!DocumentService.GetSignInfoJson(document.MainFile.Id).IsNullOrEmpty() || document.IsRecord)
                                    {
                                        if (document.MainFile != null)
                                        {
                                            document.RemoveChildren(document.MainFile);
                                            document.MainFile = null;
                                            filepdf1.Parent = document;
                                            document.MainFile = filepdf1;
                                            RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).RemoveContent(pathPdf);
                                            ContentService.SaveFile(filepdf1, true);
                                        }
                                        //document.AddChildren(filepdf1);
                                        //ContentService.SaveFile(filepdf1, true);
                                        //document.DateModified = DateTime.Now.ToUniversalTime();
                                        //DocumentService.SaveDocument(document, false);
                                    }
                                    else
                                    {
                                        if (document.MainFile != null)
                                        {
                                            document.RemoveChildren(document.MainFile);
                                            document.MainFile = null;
                                            filepdf1.Parent = document;
                                            document.MainFile = filepdf1;
                                            RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).RemoveContent(pathPdf);
                                            ContentService.SaveFile(filepdf1, true);
                                        }
                                    }
                                    message += string.Format(this.Resource("Document, SuccessVerifyDocumentsOCR", document.Name.ToString())) + " <br/>";
                                    break;
                                case "image/jpg":
                                case "image/jpeg":
                                case "image/png":
                                    var path = string.Format("{0}\\{1}",
                                                                RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath,
                                                                document.MainFile.Path);
                                    if (!System.IO.File.Exists(path))
                                    {
                                        message += string.Format(this.Resource("Document, FailVerifyDocumentsOCR", doc.MainFile.Name.ToString())) + " <br/>";
                                    }
                                    Syncfusion.Pdf.PdfDocument docs = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);
                                    PdfSection section = docs.Sections.Add();
                                    Syncfusion.Pdf.PdfPage page = section.Pages.Add();
                                    PdfGraphics g = page.Graphics;

                                    Syncfusion.Pdf.Graphics.PdfImage image = new PdfBitmap(path);
                                    g.DrawImage(image, 0, 0, page.Graphics.ClientSize.Width, page.Graphics.ClientSize.Height);
                                    var nameWithoutExtPng = document.MainFile.Name.Substring(0, document.MainFile.Name.LastIndexOf("."));
                                    var pathPdf2 = string.Format("{0}\\{1}.pdf", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, nameWithoutExtPng);
                                    docs.Save(pathPdf2);
                                    docs.Close();
                                    OcrProcess(pathLib, pathPdf2);
                                    var filepdf3 = CreateAndSaveFile(pathPdf2, document.Code, nameWithoutExtPng);
                                    if (document.IsRecord)
                                    {
                                        if (document.MainFile != null)
                                        {
                                            //mover anexo principal a secundario
                                            var annexToMove = document.MainFile;
                                            annexToMove.Parent = document;
                                            document.AddChildren(annexToMove);
                                            ContentService.SaveFile(annexToMove, true);
                                            document.MainFile = null;
                                            filepdf3.Parent = document;
                                            document.MainFile = filepdf3;
                                            RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).RemoveContent(pathPdf2);
                                            ContentService.SaveFile(filepdf3, true);
                                        }


                                        //document.AddChildren(filepdf3);
                                        //ContentService.SaveFile(filepdf3, true);
                                        //document.DateModified = DateTime.Now.ToUniversalTime();
                                        //DocumentService.SaveDocument(document, false);
                                    }
                                    else
                                    {
                                        if (document.MainFile != null)
                                        {
                                            //mover anexo principal a secundario
                                            var annexToMove = document.MainFile;
                                            annexToMove.Parent = document;
                                            document.AddChildren(annexToMove);
                                            ContentService.SaveFile(annexToMove, true);
                                            document.MainFile = null;
                                            filepdf3.Parent = document;
                                            document.MainFile = filepdf3;
                                            RepositoryService.GetRepository(Core.Contents.FileRepository.TempRepository).RemoveContent(pathPdf2);
                                            ContentService.SaveFile(filepdf3, true);
                                        }
                                    }

                                    message += string.Format(this.Resource("Document, SuccessVerifyDocumentsOCR", document.Name.ToString())) + " <br/>";
                                    break;
                                case "image/tiff":
                                case "image/x-tiff":
                                    var pathTif = string.Format("{0}\\{1}", RepositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath, document.MainFile.Path);
                                    if (!System.IO.File.Exists(pathTif))
                                    {
                                        message += string.Format(this.Resource("Document, FailVerifyDocumentsOCR", doc.MainFile.Name.ToString())) + " <br/>";
                                    }
                                    Syncfusion.Pdf.PdfDocument docTif = new Syncfusion.Pdf.PdfDocument(PdfConformanceLevel.Pdf_A1B);
                                    //PdfSection sectionTif = docTif.Sections.Add();
                                    //PdfPage pageTif = sectionTif.Pages.Add();
                                    //PdfGraphics gTif = pageTif.Graphics;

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
                                    var nameWithoutExt = document.MainFile.Name.Substring(0, document.MainFile.Name.LastIndexOf("."));
                                    var pathPdf3 = string.Format("{0}\\{1}.pdf", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, nameWithoutExt);
                                    docTif.Save(pathPdf3);
                                    docTif.Close();
                                    OcrProcess(pathLib, pathPdf3);
                                    var filepdf = CreateAndSaveFile(pathPdf3, document.Code, nameWithoutExt);
                                    if (document.IsRecord)
                                    {

                                        if (document.MainFile != null)
                                        {
                                            //mover anexo principal a secundario
                                            var annexToMove = document.MainFile;
                                            annexToMove.Parent = document;
                                            document.AddChildren(annexToMove);
                                            ContentService.SaveFile(annexToMove, true);
                                            document.MainFile = filepdf;
                                            ContentService.SaveFile(filepdf, true);
                                        }
                                        //document.AddChildren(filepdf);
                                        //ContentService.SaveFile(filepdf, true);
                                        //document.DateModified = DateTime.Now.ToUniversalTime();
                                        //DocumentService.SaveDocument(document, false);
                                    }
                                    else
                                    {
                                        if (document.MainFile != null)
                                        {
                                            //mover anexo principal a secundario
                                            var annexToMove = document.MainFile;
                                            annexToMove.Parent = document;
                                            document.AddChildren(annexToMove);
                                            ContentService.SaveFile(annexToMove, true);
                                            document.MainFile = filepdf;
                                            ContentService.SaveFile(filepdf, true);
                                        }
                                    }

                                    message += string.Format(this.Resource("Document, SuccessVerifyDocumentsOCR", document.Name.ToString())) + " <br/>";
                                    break;
                                default:
                                    message += string.Format(this.Resource("Document, WarningMimeTypeOCR", document.Name.ToString(), document.MainFile.MimeType.ToString())) + " \n";
                                    break;
                            }
                        }
                        else
                        {
                            message += "" + string.Format(this.Resource("Document, SuccessPreviouslyDocumentsOCR", document.Name.ToString())) + " <br/>";
                        }
                    }
                    catch (FormatException)
                    {
                        message += string.Format(this.Resource("Document, ErrorVerifyDocumentsOCR", doc.Name.ToString(), "No Existe un Anexo principal por favor verifique que exista el fichero")) + " <br/>";
                    }
                    catch (Exception a)
                    {
                        message += string.Format(this.Resource("Document, ErrorVerifyDocumentsOCR", doc.Name.ToString(), a.Message)) + " <br/>";
                    }
                }
            }
            TempData[MessageType.Info] = message;
            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }
        public static bool IsRecordOrSignDocument(Document doc)
        {
            if (doc != null)
            {
                if (doc.MainFile != null)
                {
                    return true;
                }
            }
            return false;
        }

        public Boolean IsRoleLockerdByClass(string CodeClass)
        {
            var user = UserService.GetUser(HttpContext.User.Identity.Name);

            if (String.IsNullOrEmpty(CodeClass)) return false;

            var clase = DocumentService.GetClass(CodeClass);

            if (clase == null || clase.BlockedRoles == null) return false;

            var codeRoles = clase.BlockedRoles.Split(',');

            foreach (var iten in codeRoles)
            {
                var blockedRolesCode = user.Roles.FirstOrDefault(x => x.Code == iten);

                if (blockedRolesCode != null)
                {
                    return true;
                }
            }

            return false;
        }

        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult GetDefaultValue(string idMetadata)
        {
            var sb = new StringBuilder();
            if (!string.IsNullOrEmpty(idMetadata))
            {
                var idField = idMetadata.Split('_').First();
                var field = CustomFieldService.GetField(int.Parse(idField));
                if (field == null) return Json(sb.ToString());
                var defaultValue = field.DefaultValue;
                sb.Append(defaultValue);
                return Json(sb.ToString());
            }

            return Json(sb.ToString());
        }
        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult GetMetadataValue(string idMetadata, string prop = "DefaultValue")
        {
            var sb = new StringBuilder();
            Field field = null;
            Field fieldChildren = null;
            int isEntero = 0;
            bool isId = false;
            if (!string.IsNullOrEmpty(idMetadata))
            {
                var idField = idMetadata.Split('_').First();
                isId = int.TryParse(idField, out isEntero);
                if (isId)
                {
                    field = CustomFieldService.GetField(isEntero);
                }
                else 
                {

                    field = CustomFieldService.GetField(idField);
                }
                
                if (field == null) return Json(sb.ToString());
                System.Reflection.PropertyInfo[] props = typeof(Field).GetAllProperties();
                string val = ""
;                foreach (System.Reflection.PropertyInfo desc in props)
                {
                    if (desc.Name.ToString().ToLower() == prop.ToLower())
                    {
                        val = desc.GetValue(field, null).ToString();
                    }
                    
                }

                fieldChildren = CustomFieldService.GetField(val);
                if (fieldChildren != null)
                {
                    val = fieldChildren.Id.ToString();
                    sb.Append(val);
                    return Json(sb.ToString());
                }
                sb.Append(val);
                return Json(sb.ToString());
            }

            return Json(sb.ToString());
        }

        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult ValidateTypeField(string idMetadata, string typesInvalid)
        {
            StringBuilder sb = new StringBuilder();
            Field field = null;
            bool isValid = false;
            if (string.IsNullOrEmpty(idMetadata)) return Json(sb.Append("false").ToString());
            var idField = idMetadata.Split('_').First();
            bool isId = int.TryParse(idField, out int isEntero);
            if (isId)
            {
                field = CustomFieldService.GetField(isEntero);
            }
            else
            {

                field = CustomFieldService.GetField(idField);
            }

            if(field == null) return Json(sb.Append("false").ToString());

            foreach (var item in typesInvalid.Split(','))
            {
                isValid = field.Type.ToString().ToLower() == item.ToLower();
            }
            return Json(sb.Append(isValid.ToString().ToLower()).ToString());
        }
        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public JsonResult GetDefaultValueAndType(string idMetadata)
        {
            object result = null;

            if (!string.IsNullOrEmpty(idMetadata))
            {
                var idField = idMetadata.Split('_').First();
                var field = CustomFieldService.GetField(int.Parse(idField));
                if (field != null)
                {
                    result = new { DefaultValue = field.DefaultValue, Type = field.Type.ToString() };

                }  
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult GetRoleUser(string idUSer)
        {
            var sb = new StringBuilder();
            
            if (HttpContext.User.IsInRole(Role.Admin))
            {
                return Json(sb.Append("true").ToString());
            }
            if (HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser))
            {
                return Json(sb.Append("true").ToString());
            }
           
            return Json(sb.Append("false").ToString());
        }


        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public string UserFilter(string organizations, string idField, string codeRolSearch)
        {
            var listIdsUsers = new List<string>();
            System.Web.Script.Serialization.JavaScriptSerializer oSerializer =
            new System.Web.Script.Serialization.JavaScriptSerializer();
            List<Guid> idRoles = new List<Guid>();
            List<Guid> idOrganizations = new List<Guid>();
            if (string.IsNullOrEmpty(idField)) return oSerializer.Serialize(listIdsUsers);

            int.TryParse(idField, out var fieldId);
            var field = CustomFieldService.GetField(fieldId);
            if (field == null) return oSerializer.Serialize(listIdsUsers);

            if (!string.IsNullOrEmpty(codeRolSearch))
            {
                foreach (var value in codeRolSearch.Split(','))
                {
                    if (!string.IsNullOrEmpty(value))
                    {
                        var role = UserService.GetRole(value);
                        if (role == null) return oSerializer.Serialize(listIdsUsers);
                        idRoles.Add(role.Id);
                    }
                  

                }

            }
            else
            {
                foreach (var value in field.MinValue.Split(';'))
                {
                    if (value.StartsWith("r_"))
                    {
                        var idClean = value.Replace("r_", "");
                        Guid.TryParse(idClean, out var idRol);
                        idRoles.Add(idRol);
                    }

                }

            }
           

            foreach (var org in organizations.Split(','))
            {
                if (!string.IsNullOrEmpty(org))
                {
                    Guid.TryParse(org, out var idOrg);
                    idOrganizations.Add(idOrg);
                }
                
            }


            var collectionUser = UserService.FindAllQueryUsers().Where(x=>x.Enabled);
            if (idOrganizations.Count > 0 )
            {
                collectionUser.JoinQueryOver<Organization>(x => x.Organizations).Where(c => c.Id.IsIn(idOrganizations.ToArray()));
            }

            if (idRoles.Count > 0)
            {
                collectionUser.JoinQueryOver<Role>(x => x.Roles).Where(c => c.Id.IsIn(idRoles.ToArray()));
            }

            var idUser = collectionUser.Select(x=> x.FullName, x => x.Id).List<object[]>()
                .Select(prop => new { FullName = (string)prop[0], Id = (Guid)prop[1] });

            var users = idUser.Distinct();

            foreach (var user in users)
            {
                listIdsUsers.Add(user.FullName + ";" + user.Id.ToString());
            }

            
            return oSerializer.Serialize(listIdsUsers);

        }

        #region Boton eliminar referencia

        [RequiresPermission("")]
        [AcceptVerbs("GET")]
        public ActionResult DrawButton()
        {
            string[] array = new string[1] { "Document_DeleteReference" };
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            if (!authorizationService.CheckAccess(HttpContext.User, array))
            {
                return Content("", "text/html", Encoding.UTF8);
            }
            

            var sb = new StringBuilder();

            sb.Append("<button name=\"MultipleDeleteReferenceButton\" " +
                "onclick=\"javaScript:RequestActionConfirmation(\'Atención, esta acción de borrado no se puede deshacer, ¿desea continuar? Las referencias a documentos radicados en expedientes no cerrados también serán borradas. Si existen tareas asociadas también se borrarán. \'," +
                "\'/Document/Documents/MultipleDeleteReference\',\'Disculpe, debe seleccionar algún elemento de la lista\',\'ListCaseFolderContent\');\" type=\"button\">" + this.Resource("Core, DeleteReference") + "</button>");


            return Content(sb.ToString(), "text/html", Encoding.UTF8);
        }
        #endregion


        // Jerarquia ParentFolder
        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public string DrawFolderInheritanceBuilder(string idContent, string controller, string urlBase, string showFolderImages = "", string hiddenHierarchyFolder = "")
        {
            var result = string.Empty;
            try
            {
                Guid.TryParse(idContent, out Guid contentId);
                bool.TryParse(hiddenHierarchyFolder, out bool hiddenFolder);
                bool.TryParse(showFolderImages, out bool showImages);
                var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                var currentFolder = contentService.GetContent(contentId);
                var drawImage = false;
                Folder lastElement = null;
                Folder current = currentFolder.Parent as Folder;
                int sw = 0;


                if (current.IsClosed)
                {
                    result = string.Format(" <img alt='{0}' src='{2}Content/Images/closed{1}.png' title='{0}' />", current.Name, (current.IsRecord) ? "Certified" : "", urlBase);
                }

                while (current != null)
                {
                    if (lastElement != null)
                    {

                        var isLastElementCaseFolder = lastElement as CaseFolder;
                        var isCurrentElementCaseFolder = current as CaseFolder;

                        if (isLastElementCaseFolder != isCurrentElementCaseFolder)
                        {
                            drawImage = true;
                        }

                        if (drawImage)
                        {
                            result = ((showImages) ? FolderImage(lastElement, urlBase) : "") + " " + result;
                        }
                    }

                    var actionName = "Explore";
                    var controllerName = controller;

                    if (current is CaseFolder)
                    {
                        actionName = "Contents";
                        controllerName = "CaseFolders";
                    }

                    if (current.IsClosed && sw == 0)
                    {
                        result = string.Format("<a href='{4}Document/{0}/{1}/{2}'>{3}</a> ", controllerName, actionName, current.Id, current.Name, urlBase) + ((!string.IsNullOrEmpty(result)) ? "  " : "") + result;
                        sw = 1;
                    }
                    else
                    {
                        result = string.Format("<a href='{4}Document/{0}/{1}/{2}'>{3}</a> ", controllerName, actionName, current.Id, current.Name, urlBase) + ((!string.IsNullOrEmpty(result)) ? "<span>></span>" : "") + result;
                    }

                    lastElement = current;
                    current = current.Parent;

                    if (current == null && !lastElement.IsClosed)
                    {
                        result = ((showImages) ? FolderImage(lastElement, urlBase) : "") + " " + result;
                    }

                    drawImage = false;

                    if (hiddenFolder) break;
                }
            }
            catch (Exception)
            {

                return string.Empty;
            }

            return result;
        }

        public static string FolderImage(IEntity<Guid> folder, string urlBase)
        {
            if (folder == null)
            {
                return string.Empty;
            }

            var str1 = "folder.gif";

            if (folder is CaseFolder)
            {
                str1 = "file.gif";
            }

            var stringImage =string.Format(" <img alt='{0}' src='{2}Content/Images/{1}' title='{0}' />", folder.Name, str1, urlBase);
            return stringImage;
        }
        public static string GetTrdVersionId(Guid versionId)
        {
            var trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>();
            var versionTrd = trdVersionService.GetTrdVersion(versionId);
            if (versionTrd != null) {
                return versionTrd.VersionLabel;
            }
            return  versionTrd.VersionLabel = "" ;

        }
        public static string GetEntityTrd(Guid contentId, bool IsDoc)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var empty = "Vacio";
            if (contentId == null) { return empty; }
            if (contentId != null)
            {
                if (IsDoc)
                {
                    var document = documentService.GetDocument(contentId);
                    var trdEntityType = documentService.GetDocumentType(document.TrdEntityType);
                    if (trdEntityType == null) { return empty; }
                    return trdEntityType.Code;
                }
                var caseFolder = documentService.GetCaseFolder(contentId);
                if (caseFolder == null) { return empty; }
                var trdEntityTypeFolder = CustomFieldService.GetEntityType(caseFolder.TrdEntityType);
                if (trdEntityTypeFolder == null) { return empty; }
                return trdEntityTypeFolder.Code;
            }
            return empty;
        }
        [RequiresPermission("View")]
        public ActionResult ExistDocumentEntityTrd(string documentCode)
        {
            if (!String.IsNullOrWhiteSpace(documentCode))
            {
                return Json(DocumentService.GetDocumentType(documentCode) != null);
            }
            return Json(false);
        }
        [RequiresPermission("View")]
        [CheckRequiresPermissionAttribute]
        [IsVisible]
        [AcceptVerbs("GET", "POST")]
        public bool GetConfirmationDeleteDocument()
        {
          return  DocumentSettings.ConfirmDeleteDocument;
        }

    }
}
