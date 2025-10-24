using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Common.Attributes;
using Adapting.Common.Culture;
using Adapting.Common.Interfaces;
using Adapting.Common.Util;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Core.Web.Settings;
using Adapting.Document;
using Adapting.Document.Services;
using Adapting.Core.Workflow;
using Microsoft.Practices.ServiceLocation;
using File = Adapting.Core.Contents.File;

namespace Adapting.Archivo.Controllers
{
    using Adapting.Archivo.Domain;
    using Adapting.Document.Domain;
    [ManagesEntity("Container")]
    [Area("Archivo")]
    public class PendingDocumentsController : CommonController<Document, Guid, PendingDocumentListViewModel,PendingDocumentFormViewModel>
    {
        public IUserService UserService { get; set; }
        public IArchivoService Archivoservice { get; set; }
        public IDocumentService DocumentService { get; set; }

        protected override void OnList(PendingDocumentListViewModel model)
        {
            UpdateModel(model);
            model.ListInfo.SetDefaults("Name", true);
            model.Items = new Collection<Document>();
            model.RootContainer = Archivoservice.GetRootContainer();
          
        }

        protected override IViewFilter<Document> BindFilter()
        {
            var filter = new PendingDocumentFilter();
            filter.AllTraslatedStates = new Dictionary<string, StateInfo>();
            filter.States = new Dictionary<string, string>() { { "all", "Todos los estados" }, { "documents", "Documento" }, { "draft", "Borrador" }, { "archived", "Archivado" } };
            filter.Archived = new Dictionary<string, string>(){ {"NoArchived","Documentos no almacenados"},{"archived","Documentos almacenados"},{"all", "Todos los documentos"}};
            filter.Organizations = UserService.FindAllOrganizations().ToList();
            UpdateModel(filter);
            foreach (var state in filter.AllStates)
            {
                string traduccion = this.Resource(state.GetStateName());
                if (traduccion.IndexOf("Workflow,") == 0) traduccion = traduccion.Substring(10); 
                filter.AllTraslatedStates.Add(traduccion, state);
            }
            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
           return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(PendingDocumentListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(PendingDocumentListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Document LoadItem(PendingDocumentFormViewModel model)
        {
            return new Document();
        }

        protected override void OnNew(PendingDocumentFormViewModel model)
        {
           
        }

        protected override void OnEdit(PendingDocumentFormViewModel model)
        {
            
        }

        protected override void OnSave(PendingDocumentFormViewModel model, Document item)
        {
           
        }

        protected override void OnDelete(PendingDocumentFormViewModel model, Document item)
        {
           
        }

        protected override void OnShow(PendingDocumentFormViewModel model)
        {
           
        }

        protected override IList<ListAction> GetFormActions(PendingDocumentFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(PendingDocumentFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(PendingDocumentFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(PendingDocumentFormViewModel model)
        {
            CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var formLeftTabs = new List<RelatedAction>();
            if (model.Item.Id != Guid.Empty)
            {
                formLeftTabs.Add(new RelatedAction(string.Empty, "Core,BasicData", "Services", "Show",
                                                   string.Format("id={0}", model.Item.Id), "class=" + string.Empty));

            }
            if (CustomFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                formLeftTabs.Add(
                    new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("LoadDocuments", "PendingDocuments", new { Id = model.Item.Id, selectedTab = "tabMetadata" }), string.Empty)
                                                     );
            }
            return formLeftTabs;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(PendingDocumentFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override PageInfo GetListPageInfo(PendingDocumentListViewModel model)
        {
            return new PageInfo
            {
                Title = string.Format("{0},{1}",
                                      this.Resource("Core, List"), "Documentos Pendientes")
            };
        }

        protected override void LoadFormModelData(PendingDocumentFormViewModel model)
        {
            model.UploadFileForm = model.UploadFileForm ?? new UploadFileFormViewModel();
            model.Item.Folder = model.Item.Folder ?? new Folder();
            model.Item.EntityType = model.Item.EntityType ?? new DocumentType();
            model.Organization = model.Organization ?? new Organization();
            model.WorksflowsStates = Archivoservice.GetStatesWorkFLow(model.Item.EntityType);
            model.AvailableLanguages = new SelectList(GlobalSettings.Current.AvailableCultures);
            model.Cultures = GlobalSettings.Current.AvailableCultures;
            model.Digitos = new Dictionary<int, string>();
            for (int i = 2; i <= 10; i++)
            {
                model.Digitos.Add(i, i.ToString());
            }
        }

        [RequiresPermission("View")]
        public ActionResult LoadDocuments(PendingDocumentFormViewModel model)
        {
            LoadFormModelData(model);
            model.PageInfo = new PageInfo();
            model.PageInfo.Title = "Alta masiva de documentos";
            model.PageInfo.Header = "Alta masiva de documentos";
           if(model.Item.EntityType==null)model.Item.EntityType= DocumentService.GetDocumentType("RootDocumentType");
            var folderEt = ((DocumentType) model.Item.EntityType).DefaultFolder;
            model.Item.Folder = folderEt ?? DocumentService.GetFolder("Inbox");
            model.Item.Author = UserService.GetUser(HttpContext.User.Identity.Name).Name;
            model.Organization = UserService.GetOrganization("RootOrganization");
            model.Cultures = GlobalSettings.Current.AvailableCultures;
            model.AvailableLanguages = GetAvailableLanguages(model.Item.Language);
            model.LeftTabsActions = GetFormLeftTabs(model);
            var ws = new Dictionary<string, StateInfo>();
            model.WorksflowsStates = model.WorksflowsStates ?? Archivoservice.GetStatesWorkFLow(model.Item.EntityType);
            foreach (var workflowState in model.WorksflowsStates)
            {
                string traduccion = this.Resource("Workflow, " + workflowState.Value.GetStateName());
                if (traduccion.IndexOf("Workflow,") == 0) traduccion = traduccion.Substring(10); 
                ws.Add(traduccion, workflowState.Value);

            }
            model.WorksflowsStates = ws;
            return View("LoadDocument", model);
        }

        private static SelectList GetAvailableLanguages(string defaultLanguage)
        {
            var availableLanguages = from lang in GlobalSettings.Current.AvailableCultures
                                     let culture = new CultureInfo(lang)
                                     select new { Code = culture.ToString(), Name = culture.DisplayName };
            return new SelectList(availableLanguages, "Code", "Name", defaultLanguage ?? CoreSettings.Current.Culture);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult LoadDocs_Step1(PendingDocumentFormViewModel model)
        {
            model.PageInfo = new PageInfo();
            model.PageInfo.Title = "Alta masiva de documentos";
            model.PageInfo.Header = "Alta masiva de documentos";
           
            model.Item = LoadItem(model);
            model.UploadFileForm = new UploadFileFormViewModel
                                       {
                                           MaxFileSize = 9000,
                                           SupportedExtensions =
                                               "doc, docx, txt, rtf, htm, html, css, dot, eml, msg, zip, rar, arj, xls, xlsx, " +
                                               "ppt, pptx, pps, vsd, pdf, rtf, xml, tif, jpg, jpeg, gif, png"
                                       };
            model.Item.EntityType = DocumentService.GetDocumentType("RootDocumentType") ?? new DocumentType();
            LoadFormModelData(model);
            return View("LoadDocs_Step1", model);
        }
       
       [RequiresPermission("View")]
        public ActionResult CreateDocuments(PendingDocumentFormViewModel model)
        {
            if (model.Item.Name.Equals(""))
            {
                ModelState.AddModelError("prefijo", this.Resource("Archivo, PrefixEmpty"));
            }
            if (model.Item.Folder == null)
            {
                ModelState.AddModelError("hFolderId",  this.Resource("Archivo, FolderEmpty"));
            }
            if (model.Item.EntityType == null)
            {
                ModelState.AddModelError("hDocumentTypeId", this.Resource("Archivo, DocumentEmpty"));
            }

            if (model.Cantidad <= 0 || model.Cantidad > 250)
            {
                ModelState.AddModelError("cantidad", this.Resource("Archivo, CantidadNoValida"));
            }

            if(model.Container!=null)
            {
                if (model.Container.IsClosed)
                {
                    ModelState.AddModelError("hContainerId", this.Resource("Archivo, ContainerClose"));
                }
                else
                {
                    if (!((ContainerType) model.Container.EntityType).AllowsDocuments)
                    {
                        ModelState.AddModelError("hContainerId", this.Resource("Archivo, ContainerTypeNotAllowDocument"));
                    }
                    else
                    {
                        if (!Archivoservice.IsMetadatosOkArchive(model.Container, model.Item))
                        {
                            ModelState.AddModelError("hContainerId", this.Resource("Archivo, MetadatosBad"));
                        }
                    }
                }
            }

            //Valores provisionales para que pase el Validate.
            model.Item.Code = model.Item.Name;
            model.Item.Title = new CultureString("es-ES", model.Item.Code);
            model.Item.Author = UserService.GetUser(HttpContext.User.Identity.Name).Name;
            model.Validate(this);
            if(!ModelState.IsValid)
            {
                LoadFormModelData(model);
                TempData[MessageType.Error] = this.Resource("Por favor verifique los valores ingresados");
                return View("LoadDocument", model);
            }
            //Archivo anexo
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
            var repositoryDocument = repositoryService.GetRepository(DocumentModule.DocumentRepository);
            var repositoryTemp = repositoryService.GetRepository(FileRepository.TempRepository);
            var fullPath = model.Item.MainFile!=null?repositoryTemp.GetFullPath(model.Item.MainFile.Path):"";  
            var cont = Archivoservice.GetIndexDoc(model.Item.Name, model.Separador, model.Digito);
            int numArchivados = 0;
            for(int i =0; i<model.Cantidad; i++)
            {
                var document = new Document
                {
                    Code = model.Item.Name.Replace(" ", "") + model.Separador + String.Format(cont.ToString("D" + model.Digito)).Trim(' '),
                    Title = new CultureString(model.Item.Language, model.Item.Name + model.Separador + String.Format((cont).ToString("D" + model.Digito)).Trim(' ')),
                    Mode = DocumentRegistryMode.Normal,
                    Description = model.Item.Description,
                    Language = model.Item.Language,
                    VersionSerieId = Guid.NewGuid(),
                    Author = UserService.GetUser(HttpContext.User.Identity.Name).Name,
                    VersionLabel = "1.0",
                    DateCreated = DateTime.Now.ToUniversalTime(),
                    DateModified = DateTime.Now.ToUniversalTime(),
                    WorkflowStateDate = DateTime.Now.ToUniversalTime(),
                    WorkflowState = model.Item.WorkflowState,
                    EntityType = model.Item.EntityType,
                    Folder = model.Item.Folder,
                    VersionDetail = "Orignal document",
                    IsActiveVersion = true,
                    Keywords = model.Item.Keywords,
                    FieldValues = new List<FieldValue>()
                };
                document.FieldValues = model.Item.FieldValues;
                //----------------------------
               
                if (model.Item.MainFile != null)
                {
                    Stream stream = repositoryDocument.GetContent(fullPath);

                    var file = new File
                    {
                        Code = document.Code,
                        Name = document.Code+"-"+model.Item.MainFile.Name,
                        Description = model.Item.Name,
                        Path = document.Code+model.Item.MainFile.Path,
                        MimeType = model.Item.MainFile.MimeType,
                        RepositoryName = DocumentModule.DocumentRepository
                    };
                    var repository = repositoryService.GetRepository(DocumentModule.DocumentRepository);
                    repository.SaveContent(stream, file);
                    contentService.SaveFile(file);
                    stream.Close();
                    document.MainFile = file;
                    document.AddChildren(file);
                }
                document = DocumentService.SaveDocument(document, true);
                //Almacenar en contenedor
                if (model.Container != null)
                {
                    var almacenContainer = model.Container.GetFieldValue("Cod.Archivo.Almacen");
                    var folios = Archivoservice.GetFolioNumber(document);
                    var archive = Archivoservice.GetCapacityContainerToArchive(model.Container, folios);
                    if (archive <= ((ContainerType) model.Container.EntityType).CapacityDocument)
                    {
                        model.Container.AddDocument(document);
                        model.Container.PorcetajeUso = model.Container.PorcetajeUso + folios;
                        DocumentService.SaveDocument(
                            Archivoservice.SetDocumentArchivo(document, model.Container, almacenContainer.Value), true);
                        numArchivados++;
                    }
                }
                cont++;
            }

            if (model.Container != null)
            {
                model.Container.IsClosed = model.ContainerClose;
                Archivoservice.SaveContainer(model.Container, false);
            }

            if (model.Item.MainFile != null) repositoryService.DeleteFile(repositoryTemp.Name, model.Item.MainFile.Id);

            if (model.Container!=null && numArchivados != model.Cantidad) TempData[MessageType.Warning] = this.Resource(model.Container.Name+" llegó a su límite, se archivaron " + numArchivados + " de " + model.Cantidad+ "documentos");
            else TempData[MessageType.Success] = this.Resource("Archivos creados con  éxito");

            return RedirectToAction("Explore", "../Document/Browser", new{Id=model.Item.Folder.Code});
        }

        [RequiresPermission("Edit")]
        public ActionResult ChangeCode(string folderId, string entityTypeId)
        {
            var result = new List<object>();
            var entityType = DocumentService.GetDocumentType(new Guid(entityTypeId));
            var folder = DocumentService.GetFolder(new Guid(folderId));
            result.Add(new
                           {
                               folderId = folderId!=""?folder.Id: entityType.DefaultFolder.Id,
                               folderName = folderId!=""?folder.Name: entityType.DefaultFolder.Name,
                               workflowId = entityType.Workflow!=null? entityType.Workflow.Id:Guid.Empty,
                               workflowName = entityType.Workflow!=null? entityType.Workflow.Name.ToString():"",
                               estados = Archivoservice.GetStatesWorkFLow(entityType)
                           });
            return Json(result);
        }
    }
}
