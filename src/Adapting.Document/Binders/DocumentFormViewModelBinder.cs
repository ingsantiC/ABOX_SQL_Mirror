namespace Adapting.Document.Binders
{
    using Common.Culture;
    using Common.Util;
    using Core.Contents;
    using Core.Metadata;
    using Core.Portal;
    using Core.Template;
    using Core.Web.Binding;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Core.Workflow;
    using Domain;
    using Models;
    using Services;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;

    public class DocumentFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IContentService ContentService { get; set; }
        public ITemplateService TemplateService { get; set; }
        public ISiteService SiteService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DocumentFormViewModel));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as DocumentFormViewModel ?? new DocumentFormViewModel();

            var ticks = helper.BindText("lastUpdate");

            if (!string.IsNullOrEmpty(ticks))
            {
                model.LastUpdate = new DateTime(long.Parse(ticks));
            }

            var guid = helper.BindGuid("fileTempId");

            if (guid == Guid.Empty)
            {
                model.UploadFileErrorMessage = helper.BindText("FileTempId");
            }

            model.FileTempId = helper.BindGuid("fileTempId");

            model.FileTempName = helper.BindText("fileTempName");

            var filesAnnexId = helper.BindText("filesAnnexsTempId");
            if (!string.IsNullOrEmpty(filesAnnexId))
            {
                foreach (var guidAnnex in filesAnnexId.Split(','))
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


            model.Cultures = GlobalSettings.Current.AvailableCultures;

            model.Item = new Document();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            if (int.TryParse(helper.BindText("numberOfPages"), out int _numbreOfPages))
            {
                model.NumberOfPages = _numbreOfPages;
            }

            model.DocumentVersion = helper.BindText("version");

            model.GeneratedCode = helper.BindText("generatedCode");

            model.Item.Code = helper.BindText("code").SanitizeUrlParam();

            model.Item.Author = helper.BindText("author");

            model.Item.Keywords = helper.BindGuidList("keywords", x => DocumentService.GetKeyword(x));

            model.Item.Description = helper.BindCultureString("description");

            model.Item.OfficialDate = helper.BindNullableDateTime("officialDate")?.ToUniversalTime();

            model.ResetEntityTypeTargetLevel = helper.BindInt("resetEntityTypeTargetLevel");

            model.RootEntityTypeLevel = helper.BindInt("rootEntityTypeLevel");

            model.NewDocumentCode = helper.BindText("NewDocumentCode");

            model.DocumentsCodeListToShow = helper.BindText("DocumentsCodes");

            model.ShowMenuOtherDocuments = string.IsNullOrEmpty(model.DocumentsCodeListToShow) ? helper.BindBool("ShowMenuOtherDocuments") : true;

            model.ShowMenuFilterType = string.IsNullOrEmpty(model.DocumentsCodeListToShow) ? helper.BindText("ShowMenuFilterType") : "";

           model.TypeFileInvalidError = helper.BindText("error_TypeFile");


            try
            {
                model.NewDocumentMode = (DocumentRegistryMode)Enum.Parse(typeof(DocumentRegistryMode), helper.BindText("mode"));
                model.ChangeDocumentMode = true;
            }
            catch (Exception)
            {
                model.ChangeDocumentMode = false;
            }

            var documentTypeId = helper.BindGuid("hDocumentTypeId");
            var documentTypeCode = string.Empty;

            if (documentTypeId == Guid.Empty)
            {
                documentTypeCode = helper.BindText("hDocumentTypeId") == "undefined" ? string.Empty : helper.BindText("hDocumentTypeId");
            }

            model.Item.EntityType = helper.BindEntityByGuid("hDocumentTypeId", x => DocumentService.GetDocumentType(x)) ?? DocumentService.GetDocumentType(DocumentType.RootCode);

            if (documentTypeId != Guid.Empty || !string.IsNullOrEmpty(documentTypeCode))
            {
                model.Item.EntityType = !string.IsNullOrEmpty(documentTypeCode) ? DocumentService.GetDocumentType(documentTypeCode) : DocumentService.GetDocumentType(documentTypeId);
            }

            if (model.Item.EntityType == null)
            {
                model.Item.EntityType = DocumentService.GetDocumentType(DocumentType.RootCode);
            }

            model.Item.Language = string.IsNullOrEmpty(helper.BindText("language")) ? CoreSettings.Current.Culture : helper.BindText("language");

            model.FolderInUrl = helper.BindBool("folderInURL");

            var folderId = helper.BindGuid("hFolderId");
            model.IsFolderDefined = helper.BindBool("FolderDefined");
            model.IsQuickNew = helper.BindBool("quickNew");

            if (model.IsQuickNew && !model.IsFolderDefined)
            {
                var documentType = model.Item.EntityType as DocumentType;

                if (documentType.DefaultFolder != null)
                {
                    folderId = documentType.DefaultFolder.Id;
                }
            }

            var folderCode = string.Empty;

            if (folderId == Guid.Empty)
            {
                folderCode = helper.BindText("hFolderId") == "undefined" ? string.Empty : helper.BindText("hFolderId");
            }

            if (folderId == Guid.Empty && string.IsNullOrEmpty(folderCode))
            {
                if (model.Item.EntityType != null)
                {
                    var documentType = model.Item.EntityType as DocumentType;

                    if (documentType.DefaultFolder != null)
                    {
                        model.Item.Folder = documentType.DefaultFolder;
                    }
                }
            }
            else
            {
                model.Item.Folder = !string.IsNullOrEmpty(folderCode)
                                            ? DocumentService.GetFolder(folderCode)
                                            : DocumentService.GetFolder(folderId);
                model.FolderInUrl = true;
            }

            if (model.Item.Folder == null)
            {
                model.Item.Folder = DocumentService.GetFolder(Folder.InboxCode);
            }

            model.Item.Title = helper.BindCultureString("title");

            model.Holder = helper.BindBool("Holder");
            model.CaseFolderId = helper.BindGuid("caseFolderId");
            model.CaseFolderElementId = helper.BindInt("CaseFolderElementId");

            if (model.Item.Title.IsEmpty() && model.CaseFolderElementId != null)
            {
                if (DocumentSettings.Current.SuggestTittle)
                {
                    var cfe = DocumentService.GetCaseFolderElement(model.CaseFolderElementId);

                    if (cfe != null)
                    {
                        model.Item.Title = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, cfe.Name);
                    }
                }
            }

            model.Item.WorkflowStateDate = helper.BindNullableDateTime("stateDate") ?? DateTime.Now.ToUniversalTime();
            model.Item.WorkflowState = helper.BindText("state");

            if (!model.Item.IsDraft && string.IsNullOrEmpty(model.Item.WorkflowState))
            {
                var initialState = WorkflowService.GetAllPossibleInitialStates(model.Item).FirstOrDefault();
                if (initialState != null)
                {
                    model.Item.WorkflowState = initialState.StateName;
                }
            }

            model.Preview = helper.BindBool("Preview");
            model.SiteView = helper.BindEntityById("siteView", x => SiteService.GetSiteView(x));


            // Indica si vengo de un alta desde formularios
            model.IsFormNew = helper.BindBool("formNew");
            model.Item.Class = DocumentService.GetClass(helper.BindGuid("class"));


            // Modo de alta del documento
            if (!DocumentSettings.Current.IsDocumentRegistryEnabled)
            {
                model.Item.Mode = DocumentRegistryMode.Normal;
            }
            else
            {
                try
                {
                    model.Item.Mode = (DocumentRegistryMode)Enum.Parse(typeof(DocumentRegistryMode), helper.BindText("mode"));
                }
                catch (Exception)
                {
                    model.Item.Mode = DocumentRegistryMode.Normal;
                }

                try
                {
                    model.OldRegistryMode = (DocumentRegistryMode)Enum.Parse(typeof(DocumentRegistryMode), helper.BindText("oldRegistryMode"));
                }
                catch (Exception)
                {
                }
            }

            if (model.IsNew())
            {
                // Inicializamos datos de versión
                model.Item.VersionSerieId = Guid.NewGuid();
                model.Item.VersionLabel = helper.BindText("versionTextBox");
                model.Item.VersionDetail = "Original document";
                model.Item.IsActiveVersion = true;
            }
            else
            {
                // al editar un documento no se cambia la versión, solo se cambia al crear nueva versión
                model.Item.VersionSerieId = helper.BindGuid("versionSerieId");
                model.Item.VersionLabel = helper.BindText("versionLabel");
                model.Item.VersionDetail = helper.BindText("versionDetail");
                model.Item.IsActiveVersion = helper.BindBool("latestVersion");
            }

            model.Item.MainFile = helper.BindEntityByGuid("mainFile", x => ContentService.GetFile(x));

            if (model.FileTempId != Guid.Empty)
            {

                var tempFile = ContentService.GetFile(model.FileTempId);

                model.UploadFileForm = new UploadFileFormViewModel
                {
                    File = tempFile,
                    FileName = model.FileTempName
                };

                model.Item.MainFile = tempFile;
            }

            if (model.Item.MainFile == null)
            {
                // obtengo el anexo principal (si se ha modificado). Se saca del if por el alta rápida
                if (controllerContext.HttpContext.Request.Files.AllKeys.Length > 0)
                {
                    HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["mainFile"];

                    if (file != null && file.ContentLength > 0)
                    {
                        model.PostedMainFile = file;
                        model.Item.MainFile = file.ToFile(model.Item.Code);
                    }
                    else
                    {
                        // Si estamos recargando la página tras un fallo de validación, volvemos a cargar el fichero
                        if (!model.IsNew())
                        {
                            var storedDocument = DocumentService.GetDocument(model.Id);
                            if (storedDocument != null)
                            {
                                model.Item.MainFile = storedDocument.MainFile;
                                model.Item.IsRecord = storedDocument.IsRecord;
                            }
                        }
                    }
                }
                else
                {
                    var doc = DocumentService.GetDocument(model.Id);
                    if (doc != null)
                    {
                        model.Item.MainFile = doc.MainFile;
                        model.Item.IsRecord = doc.IsRecord;
                    }
                }
            }

            if (model.Item.EntityType != null)
            {
                CustomFieldHelper.BindCustomFields(model.Item, (CommonController)controllerContext.Controller, model.Files, this.CustomFieldService);
            }

            model.CreatedByForm = helper.BindBool("createdByForm");

            model.FormTemplateSelected = helper.BindEntityByGuid("template", x => TemplateService.GetTemplate(x));

            var guidDynamicTemp = helper.BindGuid("dynamicFileTempId");
            model.allowMoveAnnex= helper.BindBool("allowMoveAnnex");
           

            if (guidDynamicTemp != Guid.Empty)
            {
                model.IsDynamicTemplate = true;

                model.DynamicTemplateFile = ContentService.GetFile(guidDynamicTemp);
            }

            model.SaveAndContinue = helper.BindBool("hSaveAndContinue");

            var redirectQuickNew = helper.BindText("actionToRedirectQuickNew");

            model.ActionToRedirect = string.IsNullOrEmpty(redirectQuickNew) ? helper.BindText("actionToRedirect") : redirectQuickNew;

            model.GoUrl = helper.BindText("GoUrl");

            if (string.IsNullOrEmpty(model.ActionToRedirect)) model.ActionToRedirect = model.GoUrl;

            model.SelectedTab = helper.BindText("selectedTab");

            model.CanChangeRegistryMode = helper.BindBool("canChangeRegistryMode");

            model.MultipleCreate = helper.BindBool("multipleCreate");
            model.QuantityToCreate = helper.BindInt("quantityToCreate");
            model.CountToCreate = helper.BindInt("countToCreate");
            model.NewDateCreated = helper.BindNullableDateTime("newDateCreated");

            return model;
        }
    }
}