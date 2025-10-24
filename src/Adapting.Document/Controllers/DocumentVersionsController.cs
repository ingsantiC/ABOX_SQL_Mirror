using System.Web;
using Adapting.Document.Utils;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Culture;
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
    using System.Globalization;

    [ManagesEntity("Document")]
    [Area("Document")]
    public class DocumentVersionsController : CommonController
    {
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IDocumentSettings DocumentSettings { get; set; }
        public IRepositoryService RepositoryService { get; set; }

        [RequiresPermission("View")]
        public ActionResult List(VersionListViewModel model)
        {               
            model.ListInfo = new ListInfo { Page = 1, PageSize = 10, SortColumn = "DateModified", SortAscending = true };

            model.Document = BindDocumentSource();

            // Compruebo si tengo permiso para ver el documento que contiene el listado de versiones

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
            model.CanVersionDocuments = AuthorizationService.CheckAccess(this.User, new[] {"Document_Version"});

            model.Versions = model.Document.VersionSerieId != Guid.Empty ? DocumentService.GetVersionDocuments(model.Document.VersionSerieId).ToList() : new List<Document>();

            model.ButtonActions = this.GetButtonActions();
            model.DropDownActions = this.GetDropDownActions();
            model.LeftTabsActions = this.GetListLeftTabs(model);
            model.RigthTabsActions = this.GetListRightTabs(model);
            model.RelatedActions = this.GetRelatedActions(model);
            model.CancelAction = GetCancelAction(model);

            model.PageInfo = GetPageInfo(model);

            // Si el workflow esta habilitado            
            var result = this.ValueProvider.GetValue("transition");

            if (DocumentSettings.HasDocumentWorkflow && result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje                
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

            var documentSettings = ServiceLocator.Current.GetInstance<IDocumentSettings>();
            model.CanChangeDocumentTypeOnHolder = documentSettings.ChangeDocTypeOnHolder;
            return View("List", model);
        }

        private IList<RelatedActionsGroup> GetRelatedActions(VersionListViewModel model)
        {

            return DocumentsController.GetDocumentCommonOperations(this, model.Document, this.HttpContext.User.Identity.Name);            
        }

        protected ListAction GetCancelAction(VersionListViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { itemId = model.Document.Code });
        }

        private IList<RelatedAction> GetListRightTabs(VersionListViewModel model)
        {
            return DocumentsController.GetDocumentFormRightTabs(this,model.Document, DocumentTabs.Versions);
        }

        private IList<RelatedAction> GetListLeftTabs(VersionListViewModel model)
        {
            var showTabMetadata = CustomFieldService.SomeSchemaAvailable(model.Document.EntityType);

            return DocumentsController.GetLeftTabs(this, model.Document, showTabMetadata);
        }

        private IList<ListAction> GetDropDownActions()
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Version" }))
            {
                actions.Add(new ListAction("ActiveVersion", this.Resource("Core, ActivateVersion"), this.Resource("Core, NoItemSelected")));
            }

            return actions;
        }

        private IList<ListAction> GetButtonActions()
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Version"}))
            {
                actions.Add(new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete") + " (La versión activa de un documento no se puede borrar)"));
            }

            return actions;
        }

        /// <summary>
        /// Obtiene el documento origen, a partir de este se obtendrán las versiones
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
                    var version = string.Empty;

                    if (resultVersion != null)
                    {
                        if (resultVersion.AttemptedValue.Contains(","))
                        {
                            version = resultVersion.AttemptedValue.Split(',')[1];
                        }
                        else
                        {
                            version = resultVersion.AttemptedValue;
                        }
                    }

                    source = resultVersion != null
                                 ? this.DocumentService.GetDocumentByCodeAndVersion(resultDocumentId.AttemptedValue, version)
                                 : this.DocumentService.GetActiveDocumentVersionByCode(resultDocumentId.AttemptedValue);
                }
            }

            return source;
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var doc = this.DocumentService.GetActiveDocumentVersionByCode(ValueProvider.GetValue("itemId").AttemptedValue);
            var versions = new List<Document>();
            versions.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocument(x), this);

            var messages = new StringBuilder();

            foreach (var version in versions)
            {                
                // No permitimos borrar la versión actual
                if (doc.Id != version.Id)
                {
                    DocumentService.DeleteDocument(version);
                    messages.AppendFormat("La versión {0} ha sido eliminada <br>", version.VersionLabel);
                }
                else
                {
                    messages.AppendFormat("La versión {0} no puede ser eliminada porque es la actual <br>", version.VersionLabel);
                }
            }

            if (versions.Count == 0)
            {
                TempData[MessageType.Info] = this.Resource("Core, NoItemSelected");
                return RedirectToAction("List", new { itemId = doc.Id });
            }

            TempData[MessageType.Success] = messages.ToString();            
            return RedirectToAction("List", new { itemId = doc.Id });
        } 

        [RequiresPermission("Version")]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult New(string versionSerieId)
        {                        
            var model = new VersionFormViewModel();

            if (versionSerieId.IsGuid())
            {
                model.LatestVersion = DocumentService.GetActiveVersion(new Guid(versionSerieId));

                if (model.LatestVersion == null)
                {
                    model.LatestVersion = DocumentService.GetLatestDocumentVersion(new Guid(versionSerieId));
                }
            }

            model.UploadFileForm = new UploadFileFormViewModel();

            if (model.LatestVersion != null)
            {
                model.UploadFileForm.File = model.LatestVersion.MainFile;
            }

            model.UploadFileForm.MaxFileSize = GlobalSettings.Current.MaxFileSize;
            model.UploadFileForm.SupportedExtensions = DocumentSettings.SupportedDocumentExtensions.Select(x => "." + x).ToString(",");
            
            return View("New", model);
        }

        private PageInfo GetPageInfo(VersionListViewModel model)
        {
            return new PageInfo
            {
                Title = model.Document.Id == Guid.Empty ? string.Format("{0} : {1}", this.Resource("Document, Document"), this.Resource("Core, New")) : this.Resource("Document, Document") + ", " + model.Document.Title.SingleString,
                Header = this.Resource("Document, Document"),
                SubHeader = this.Resource("Document, Document")
            };
        }

        
        [RequiresPermission("Version")]
        [AcceptVerbs(HttpVerbs.Post)]
        [ValidateAntiForgeryToken]
        public ActionResult Save(VersionFormViewModel model)
        {
            if (model.UploadFileErrorMessage != null)
            {
                if (model.UploadFileErrorMessage.Contains ("corrupto"))
                {
                    TempData[MessageType.Error] = this.Resource(string.Format("Document, {0}", model.UploadFileErrorMessage));
                    LoadUploadFileFormData(model);
                    return View("New", model);
                }

            }
            model.Validate(this);

            if (ModelState.IsValid)
            {
                Document newVersion = null;
                
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                if (!string.IsNullOrEmpty(model.Version))
                {
                    ErrorResult result = documentService.ValidateExistingVersion(model.VersionSerieId, model.Version);

                    if (!result.IsSuccess)
                    {
                        TempData[MessageType.Error] = this.Resource(string.Format("Document, {0}", result.Message));
                        LoadUploadFileFormData(model);
                        return View("New", model);
                    }

                    newVersion = DocumentService.GetNewVersion(model.LatestVersion.VersionSerieId, model.MajorVersion, model.VersionDetail);
                    newVersion.VersionLabel = model.Version;
                }
                else
                {
                    if (model.AnonimoVersion == true)
                    {

                        var nextNumberVersion = documentService.GetNextVersionLabel(model.LatestVersion.VersionSerieId, model.MajorVersion, model.AnonimoVersion);
                        ErrorResult result = documentService.ValidateExistingVersion(model.VersionSerieId, nextNumberVersion);

                        if (!result.IsSuccess)
                        {
                            TempData[MessageType.Error] = this.Resource(string.Format("Document, {0}", result.Message));
                            LoadUploadFileFormData(model);
                            return View("New", model);
                        }

                        newVersion = DocumentService.GetNewVersion(model.LatestVersion.VersionSerieId, model.MajorVersion, model.VersionDetail, model.AnonimoVersion);
                    }
                    else
                    {
                        var nextNumberVersion = documentService.GetNextVersionLabel(model.LatestVersion.VersionSerieId, model.MajorVersion);
                        ErrorResult result = documentService.ValidateExistingVersion(model.VersionSerieId, nextNumberVersion);

                        if (!result.IsSuccess)
                        {
                            TempData[MessageType.Error] = this.Resource(string.Format("Document, {0}", result.Message));
                            LoadUploadFileFormData(model);
                            return View("New", model);
                        }

                        newVersion = DocumentService.GetNewVersion(model.LatestVersion.VersionSerieId, model.MajorVersion, model.VersionDetail, model.AnonimoVersion);
                    }
                }

                newVersion.IsActiveVersion = false;

                var isResultOk=SetMainFile(model, newVersion);
                var documentType = newVersion.EntityType as DocumentType;

                if (documentType != null)
                {
                    if (documentType.Record)
                    {
                        DocumentService.DocumentToRecord(newVersion);
                    }
                    else
                    {
                        DocumentService.RecordToDocument(newVersion);
                    }
                }

                if (!isResultOk)
                {
                    LoadUploadFileFormData(model);
                    return View("New", model);
                }

                if (model.FileTempToAnnexes != null && model.FileTempToAnnexes.Any())
                {
                    CreateAnnexes(model, newVersion);
                }

                // Duplicamos los permisos
                AuthorizationService.DuplicateContentPermissions(model.LatestVersion, newVersion);
                LoadUploadFileFormData(model);
                DocumentService.SaveDocument(newVersion, true);

                TempData[MessageType.Success] = this.Resource("Messages, NewOK");
                return RedirectToAction("List", "DocumentVersions", new {itemId = newVersion.Id});
            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");
            LoadUploadFileFormData(model);
            return View("New", model);
        }

        private void LoadUploadFileFormData(VersionFormViewModel model)
        {
            model.UploadFileForm = new UploadFileFormViewModel();

            model.UploadFileForm.MaxFileSize = GlobalSettings.Current.MaxFileSize;

            model.UploadFileForm.SupportedExtensions = DocumentSettings.SupportedDocumentExtensions.Select(x => "." + x).ToString(",");
        }

        private bool SetMainFile(VersionFormViewModel model,Document newVersion)
        {
            if(!model.IsExistentDocument)
            {
                if (model.UploadFileForm != null)
                {
                    newVersion.MainFile = model.UploadFileForm.File;
                    if (newVersion.MainFile != null && newVersion.MainFile.Parent == null)
                    {
                        newVersion.MainFile.Parent = newVersion;
                    }


                    if (!string.IsNullOrEmpty(model.AlternativeFileName))
                    {
                        newVersion.MainFile.Name = model.AlternativeFileName;
                    }

                    var stream =
                         RepositoryService.GetRepository(FileRepository.TempRepository).GetContent(
                             model.UploadFileForm.File.Path);

                    RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(stream, model.UploadFileForm.File);

                    model.UploadFileForm.File.Size = stream.Length;

                    stream.Close();
                }    
            }else
            {
                var referenceDocument = model.ExistentDocument;
                    if (referenceDocument != null)
                    {
                        var description = string.Format("{0}: {1} {2}<br/>{3}: {4}<br/>{5}",this.Resource("Core, OriginalEntityP",new object[]{this.Resource("Core, Code")}),
                            referenceDocument.Code, (!string.IsNullOrEmpty(referenceDocument.VersionLabel)) ? string.Format("(v. {0})", referenceDocument.VersionLabel) : string.Empty, 
                            this.Resource("Core, OriginalEntityP", new object[] { this.Resource("Core, Title") }), referenceDocument.Title.SingleString,referenceDocument.Description.SingleString);

                        newVersion.Description = new CultureString(CultureInfo.CurrentUICulture.Name,description);
                        if (referenceDocument.MainFile != null)
                        {
                            newVersion.MainFile = referenceDocument.MainFile;
                            newVersion.MainFile.Parent = newVersion;
                            referenceDocument.MainFile = null;

                            try
                            {
                                DocumentService.DeleteDocument(referenceDocument);
                            }
                            catch (OperationNotPossibleException ex)
                            {
                                if (GlobalSettings.Current.UseRecycleBin && ex.MessageType == MessageType.Success && ex.Message.ToLower().Contains("papelera"))
                                {
                                    DocumentService.DeleteDocument(referenceDocument);
                                }
                                else
                                {
                                    referenceDocument.MainFile = newVersion.MainFile;
                                    TempData[MessageType.Error] = ex.Message;
                                    return false;
                                }
                            }
                        }                                   
                    }                 
            }
            return true;
        }

        private void CreateAnnexes(VersionFormViewModel model, Document document)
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

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ActiveVersion()
        {
            var doc = new Document();
            var resultDocumentId = ValueProvider.GetValue("Ids_Check");

            try
            {
                if (resultDocumentId != null)
                {
                    var value = string.Empty;

                    if (resultDocumentId.AttemptedValue.Contains(","))
                    {
                        value = resultDocumentId.AttemptedValue.Split(',')[1];
                    }
                    else
                    {
                        value = resultDocumentId.AttemptedValue;
                    }

                    doc = value.IsGuid() ? DocumentService.GetDocument(new Guid(value)) : DocumentService.GetActiveDocumentVersionByCode(value);

                }
                else
                {
                    TempData[MessageType.Info] = this.Resource("Core, NoItemSelected");
                    return Redirect(HttpContext.Request.UrlReferrer.ToString());
                }

                if (doc.Folder.IsClosed)
                {
                    TempData[MessageType.Error] = this.Resource("Document, ClosedFolder");
                }
                else
                {
                    if (!doc.IsActiveVersion)
                    {
                        DocumentService.ActivateVersion(doc);
                    }
                }
            }
            catch (Exception)
            {
                //
            }

            return RedirectToAction("List", new { itemId = doc.Code });
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("New")]
        public JsonResult QuickSaveDragAndDropMultiple(VersionFormViewModel model)
        {
            try
            {
                string errorsMessage = "Los siguientes anexos no se han podido crear:<br>";

                var item = model;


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
                            if (requestFile != null && requestFile.ContentLength > 0)
                            {
                                var aboxTempFile = ContentService.UploadFileToTempRepository(requestFile);
                                //Crear el UploadFileForm
                                model.UploadFileForm = new UploadFileFormViewModel
                                {
                                    File = aboxTempFile,
                                    FileName = aboxTempFile.Name
                                };
                                model.FileTempId = aboxTempFile.Id;
                            }

                            Save(model);
                            createdDocs++;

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
                    TempData[MessageType.Warning] = string.Format("{0} Versiones creadas. {1} ", createdDocs,
                        errorsMessage);
                    m = string.Format("{0} Versiones creadas. {1} ", createdDocs, errorsMessage);
                }
                else
                {
                    TempData.Clear();
                    TempData[MessageType.Success] = string.Format("{0} Versiones creadas.", createdDocs);
                    m = string.Format("{0} Versiones creadas.", createdDocs);
                }
                return Json(new {error, reason = m});
            }
            catch (Exception e)
            {
                return Json(new { error = true, reason = e.Message });
            }
        }

    }
}
