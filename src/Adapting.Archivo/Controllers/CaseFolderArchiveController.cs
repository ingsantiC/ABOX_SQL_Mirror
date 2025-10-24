using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Common.Attributes;
using Adapting.Common.Culture;
using Adapting.Common.Interfaces;
using Adapting.Common.Util;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Core.Web.Settings;
using Adapting.Core.Workflow;
using Adapting.Document.Domain;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Controllers
{
    [Area("Archivo")]
    [ManagesEntity("Container")]
    public class CaseFolderArchiveController : CommonController<CaseFolder, Guid, CaseFolderArchiveListViewModel, CaseFolderArchiveFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IUserService UserService { get; set; }
        public IArchivoService ArchivoService { get; set; }
        protected override void OnList(CaseFolderArchiveListViewModel model)
        {
            
        }

        protected override IViewFilter<CaseFolder> BindFilter()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(CaseFolderArchiveListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListLeftTabs(CaseFolderArchiveListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override CaseFolder LoadItem(CaseFolderArchiveFormViewModel model)
        {   model.Item= new CaseFolder();
            return model.Item;
        }

        protected override void LoadFormModelData(CaseFolderArchiveFormViewModel model)
        {
          
            model.Item.Folder = model.Item.Folder ?? new Folder();
            model.Item.EntityType = model.Item.EntityType ?? new CaseFolderType();
            model.Organization = model.Organization ?? new Organization();
            model.WorksflowsStates = ArchivoService.GetStatesWorkFLow(model.Item.EntityType);
            model.AvailableLanguages = new SelectList(GlobalSettings.Current.AvailableCultures);
            model.Cultures = GlobalSettings.Current.AvailableCultures;
            model.AllCaseFolderTypes = new List<EntityTypeBase>();
            var allCaseFolderTypes = DocumentService.FindAllCaseFolderTypes();
            foreach (var otype in allCaseFolderTypes.ToList())
            {
                model.AllCaseFolderTypes.Add(otype);
            }
            model.RootFolder = DocumentService.FindAllRootFolders().FirstOrDefault();
            model.FolderHierarchy = "";
            model.Digitos = new Dictionary<int, string>();
            for (int i = 2; i <= 10; i++)
            {
                model.Digitos.Add(i, i.ToString());
            }   
        }

        protected override void OnNew(CaseFolderArchiveFormViewModel model)
        {
            
        }

        protected override void OnEdit(CaseFolderArchiveFormViewModel model)
        {
           
        }

        protected override void OnSave(CaseFolderArchiveFormViewModel model, CaseFolder item)
        {
            
        }

        protected override void OnDelete(CaseFolderArchiveFormViewModel model, CaseFolder item)
        {
            
        }

        protected override void OnShow(CaseFolderArchiveFormViewModel model)
        {
           
        }

        protected override IList<ListAction> GetFormActions(CaseFolderArchiveFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(CaseFolderArchiveFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(CaseFolderArchiveFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(CaseFolderArchiveFormViewModel model)
        {
            CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var formLeftTabs = new List<RelatedAction>();
            if (CustomFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                formLeftTabs.Add(
                    new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("LoadCaseFolder", "CaseFolderArchive", new { Id = model.Item.Id, selectedTab = "tabMetadata" }), string.Empty)
                                                     );
            }
            return formLeftTabs;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(CaseFolderArchiveFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }
        [RequiresPermission("New")]
        public ActionResult LoadCaseFolder(CaseFolderArchiveFormViewModel model)
        {
            LoadFormModelData(model);
            model.PageInfo = new PageInfo();
            model.PageInfo.Title = "Alta masiva de expedientes";
            model.PageInfo.Header = "Alta masiva de expedientes";
            if (model.Item.EntityType == null) model.Item.EntityType = DocumentService.GetCaseFolderType("RootCaseFolderType");
            var folderEt = ((CaseFolderType)model.Item.EntityType).DefaultFolder;
            model.Item.Folder = folderEt ?? DocumentService.GetFolder("Inbox");
            model.Item.Author = UserService.GetUser(HttpContext.User.Identity.Name).Name;
            model.Organization = UserService.GetOrganization("RootOrganization");
            model.Cultures = GlobalSettings.Current.AvailableCultures;
            model.AvailableLanguages = GetAvailableLanguages(model.Item.Language);
            model.LeftTabsActions = GetFormLeftTabs(model);
            var ws = new Dictionary<string, StateInfo>();
            model.WorksflowsStates = model.WorksflowsStates ?? ArchivoService.GetStatesWorkFLow(model.Item.EntityType);
            foreach (var workflowState in model.WorksflowsStates)
            {
                string traduccion = this.Resource(workflowState.Value.GetStateName());
                if (traduccion.IndexOf("Workflow,") == 0) traduccion = traduccion.Substring(10);
                ws.Add(traduccion, workflowState.Value);

            }
            model.WorksflowsStates = ws;

            return View("LoadCaseFolder", model);
        }

        private static SelectList GetAvailableLanguages(string defaultLanguage)
        {
            var availableLanguages = from lang in GlobalSettings.Current.AvailableCultures
                                     let culture = new CultureInfo(lang)
                                     select new { Code = culture.ToString(), Name = culture.DisplayName };
            return new SelectList(availableLanguages, "Code", "Name", defaultLanguage ?? CoreSettings.Current.Culture);
        }

        [IsVisible]
        [RequiresPermission("New")]
        public ActionResult LoadCaseFolders_Step1(CaseFolderArchiveFormViewModel model)
        {
            model.PageInfo = new PageInfo();
            model.PageInfo.Title = "Alta masiva de expedientes";
            model.PageInfo.Header = "Alta masiva de expedientes";

            model.Item = LoadItem(model);
            model.Item.EntityType = DocumentService.GetCaseFolderType("RootCaseFolderType") ?? new CaseFolderType();
            LoadFormModelData(model);
            return View("LoadCaseFolder_Step1", model);
        }

        [RequiresPermission("View")]
        public ActionResult CreateCaseFolders(CaseFolderArchiveFormViewModel model)
        {

            if (model.Item.Name.Equals(""))
            {
                ModelState.AddModelError("prefijo", this.Resource("Archivo, PrefixEmpty"));
            }
            if (model.PrefixCode.Equals(string.Empty) || model.PrefixCode.LastIndexOf(" ") > 0)
            {
                ModelState.AddModelError("prefixCode", "Campo Invalido");
            }
            if (model.Item.Folder == null)
            {
                ModelState.AddModelError("hFolderId", this.Resource("Archivo, FolderEmpty"));
            }
            if (model.Item.EntityType == null)
            {
                ModelState.AddModelError("hCaseFolderypeId", this.Resource("Archivo, DocumentEmpty"));
            }

            if (model.Cantidad <= 0 || model.Cantidad > 250)
            {
                ModelState.AddModelError("cantidad", this.Resource("Archivo, CantidadNoValida"));
            }
            if (model.Container != null)
            {
                if (model.Container.IsClosed)
                {
                    ModelState.AddModelError("hContainerId", this.Resource("Archivo, ContainerClose"));
                }
                else
                {
                    if (!((ContainerType)model.Container.EntityType).AllowsDocuments)
                    {
                        ModelState.AddModelError("hContainerId", this.Resource("Archivo, ContainerTypeNotAllowDocument"));
                    }
                    else
                    {
                        if (!ArchivoService.IsMetadatosOkCaseFolderArchive(model.Container, model.Item, true))
                        {
                            ModelState.AddModelError("hContainerId", this.Resource("Archivo, MetadatosBad"));
                        }
                    }
                }

            }



            //Valores provisionales para que pase el Validate.
            model.Item.Code = model.PrefixCode;
            model.Item.Title = new CultureString("es-ES", model.Item.Name);
            model.Item.Author = UserService.GetUser(HttpContext.User.Identity.Name).Name;
            model.Validate(this);
            if (!ModelState.IsValid)
            {
                LoadFormModelData(model);
                TempData[MessageType.Error] = this.Resource("Por favor verifique los valores ingresados");
                return View("LoadCaseFolder", model);
            }


           

            var cont = ArchivoService.GetIndexExpediente(model.PrefixCode, model.Separador, model.Digito);

            for (int i = 0; i < model.Cantidad; i++)
            {

                var caseFolder = new CaseFolder()
                {
                    Code = model.Item.Code.Replace(" ", "") + model.Separador + String.Format(cont.ToString("D" + model.Digito)).Trim(' '),
                    Title = new CultureString(model.Item.Language, model.Item.Name + model.Separador + String.Format((cont).ToString("D" + model.Digito)).Trim(' ')),
                  

                                        Description = model.Item.Description,
                                        Language = model.Item.Language,
                                        Author = UserService.GetUser(HttpContext.User.Identity.Name).Name,
                                        DateCreated = DateTime.Now.ToUniversalTime(),
                                        DateModified = DateTime.Now.ToUniversalTime(),
                                        WorkflowStateDate = DateTime.Now.ToUniversalTime(),
                                        WorkflowState = model.Item.WorkflowState,
                                        EntityType = model.Item.EntityType,
                                        Folder = model.Item.Folder,
                                        Keywords = model.Item.Keywords,
                                        FieldValues = new List<FieldValue>()

                                     };

                caseFolder.FieldValues = model.Item.FieldValues;


                caseFolder = DocumentService.SaveCaseFolder(caseFolder, true);
                if (model.Container != null)
                { 
                    var signatura = caseFolder.GetFieldValue("Exp.UbicFisica.Signatura");
                    

                    var tipoAlmacenValues = ArchivoSettings.Current.TipoAlmacenExp;
                    if (tipoAlmacenValues != null)
                    {
                        var values = tipoAlmacenValues.Split(',');
                        if (values.Count() > 3)
                        {
                            var tipoAlmacen = values[1]; //Metadato de almacenamiento del expediente
                            if (!ArchivoService.CreateCasefolderArchive2(signatura, caseFolder, model.Container, tipoAlmacen))
                            {
                                TempData[MessageType.Error] = this.Resource("Hubo un error en la ejecución");
                            }
                        }
                        else
                        {
                            string message = string.Format("Verifique que el parámetro de configuración \"{0}\" tenga valores válidos.", "TipoAlmacenExp");
                            TempData[MessageType.Error] = message;
                        }
                    }

                   
                }

                cont++;
            }
            if (model.Container != null)
            {
                model.Container.IsClosed = model.ContainerClose;
                ArchivoService.SaveContainer(model.Container, false);
               
                
            }

           

            TempData[MessageType.Success] = this.Resource("Archivos creados con  éxito");

            return RedirectToAction("Explore", "../Document/Browser", new { Id = model.Item.Folder.Code });
        }

        [RequiresPermission("Edit")]
        public ActionResult ChangeCode(string folderId, string entityTypeId)
        {
            var result = new List<object>();
            var entityType = DocumentService.GetDocumentType(new Guid(entityTypeId));
            var folder = DocumentService.GetFolder(new Guid(folderId));

            result.Add(new
            {
                folderId = folderId != "" ? folder.Id : entityType.DefaultFolder.Id,
                folderName = folderId != "" ? folder.Name : entityType.DefaultFolder.Name,
                workflowId = entityType.Workflow != null ? entityType.Workflow.Id : Guid.Empty,
                workflowName = entityType.Workflow != null ? entityType.Workflow.Name.ToString() : "",
                estados = ArchivoService.GetStatesWorkFLow(entityType)
            });



            return Json(result);
        }
    }
}
