namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Licensing;
    using Common.Providers;
    using Core.Contents;
    using Core.Membership;
    using Core.Tasks;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Common.Util;
    using Core.Metadata;
    using Core.Web.Settings;
    using Core.Workflow;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Network.Web.Models.Contents;
    using Services;
    using Core.Web.ActionResults;
    using System.Web;
    using Adapting.Document.Utils;
    using Adapting.Common.Data;
    using Adapting.Common.NH;
    using NHibernate.Burrow;
    using Adapting.Core.Application;

    [Area("Document")]
    [ManagesEntity("CaseFolderType")]
    public class CaseFolderTypesController : CommonController<CaseFolderType, Guid, CaseFolderTypeListViewModel, CaseFolderTypeFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public ITaskService TaskService { get; set; }
        public ITrdVersionService trdVersionService { get; set; }
        public IRepository<EventLog> EventLogRepository { get; set; }

        [RequiresPermission("Edit")]
        public ActionResult DeleteTypeImage(Guid id, string imageCode)
        {
            var caseFolderType = DocumentService.GetCaseFolderType(id);

            if (caseFolderType != null)
            {
                var photo = ContentService.GetFile(imageCode);

                // Borrado físico
                RepositoryService.DeleteFile(FileRepository.ImageTypeRepository, photo.Id);

                // Borrado lógico
                ContentService.DeleteFile(photo);
            }

            return Json(true);
        }

        protected override void OnList(CaseFolderTypeListViewModel model)
        {
            var sortColumn = DocumentSettings.Current.OrderDocumentTypesByName ? "Name" : "Code";

            model.ListInfo.SetDefaults(sortColumn, false);

            var rootCaseFolderType = DocumentService.GetCaseFolderType(CaseFolderType.RootCode);

            model.Items = DocumentService.FindAllCaseFolderTypes();

            model.Items = from item in model.Items where item != rootCaseFolderType select item;

            var rootParents = DocumentService.FindAllRootCaseFolderTypes().OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending).ToList();

            model.RootParents = new List<EntityTypeBase>();

            foreach (var rootParent in rootParents)
            {
                model.RootParents.Add(rootParent);
            }

            foreach (var rootParent in model.RootParents.Where(rootParent => rootParent.Children != null))
            {
                rootParent.Children = rootParent.Children.OrderBy(x => x.Name).ToList();
            }
            model.IsNewCaseFolderTypeEnabled = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "CaseFolderType_New" });

        }

        /// <summary>
        /// Comprueba si la Feature New_Document_Types esta habilitada en la licencia
        /// </summary>
        /// <returns>true si lo esta, false en caso contrario</returns>
        private static bool IsNewCaseFolderTypeEnableInLicense()
        {
            // LICENSE::Feature New_DocumentTypes           
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);
            try
            {
                var license = License.Load(dataPath);

                return license.IsFeatureEnabled(LicenseFeatures.NewCaseFolderTypes);
            }
            catch (LicenseException)
            {
                return false;
            }
        }

        protected override IViewFilter<CaseFolderType> BindFilter()
        {
            var filter = new CaseFolderTypeFilter();

            this.UpdateModel(filter);

            if (filter.Parent != null)
            {

                filter.SelectedParentsCaseFolderTypes = (filter.Parent).CalculateAllParents().ToList();

                if ((filter.Parent.Code != DocumentType.RootCode && AuthorizationService.CheckAccess(this.User, new[] { "CaseFolderType_Edit" })) || ((this.User.IsInRole(Role.SuperUser) || this.User.IsInRole(Role.Partner)) && filter.Parent.Code == CaseFolderType.RootCode))
                {
                    filter.CanEdit = true;
                }
            }

            return filter;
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
            listAction.Add(new ListAction("MultipleDuplicate", this.Resource("Core, Duplicate"), string.Empty));
            listAction.Add(new ListAction("MultipleLock", this.Resource("Core, Lock"), string.Empty));
            listAction.Add(new ListAction("MultipleUnLock", this.Resource("Core, Unlock"), string.Empty));
            return listAction;
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDuplicate()
        {
            var caseFolderTypes = new List<CaseFolderType>();

            caseFolderTypes.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetCaseFolderType(x), this);

            var error = false;
            var msgError = string.Empty;

            foreach (var type in caseFolderTypes)
            {
                try
                {
                    DocumentService.DuplicateCaseFolderType(type, type.Parent as CaseFolderType);
                }
                catch (OperationNotPossibleException ex)
                {
                    msgError += ex.Message + "<br />";
                    error = true;
                }
            }

            if (error)
            {
                TempData[MessageType.Error] = msgError;
            }
            else
            {
                TempData[MessageType.Success] = this.Resource("Messages, DuplicateMultipleOK");
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }
            return RedirectToRoute("CaseFolderTypes/List");
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleLock()
        {
            var casefolderTypes = new List<CaseFolderType>();

            casefolderTypes.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetCaseFolderType(x), this);

            foreach (var casefolderType in casefolderTypes)
            {
                if (!casefolderType.IsLocked)
                {
                    DocumentService.LockCaseFolderType(casefolderType);
                }
            }

            TempData[MessageType.Success] = this.Resource("Document, LockedCaseFolderTypes");

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleUnlock()
        {
            var caseFolderTypes = new List<CaseFolderType>();

            caseFolderTypes.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetCaseFolderType(x), this);

            foreach (var caseFolderType in caseFolderTypes)
            {
                if (caseFolderType.IsLocked)
                {
                    DocumentService.UnlockCaseFolderType(caseFolderType);
                }
            }

            TempData[MessageType.Success] = this.Resource("Document, UnlockedCaseFolderTypes");

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(CaseFolderTypeListViewModel model)
        {
            var actions = this.GetCommonListAction();

            var newDocumentTypeAction = new RelatedAction(this.Resource("Core, New", this.Resource("Core, DocumentType")),
                                                      Url.Action("New", "DocumentTypes", new { }), string.Empty,
                                                      "newtype");

            actions.Add(newDocumentTypeAction);

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var caseFolderTypes = new List<CaseFolderType>();

            caseFolderTypes.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.DocumentService.GetCaseFolderType(x), this);

            var error = false;

            var ulMessage = new TagBuilder("ul");
            var lisString = new StringBuilder();

            foreach (var caseFolderType in caseFolderTypes)
            {
                if (caseFolderType != null)
                {
                    try
                    {
                        this.DocumentService.DeleteCaseFolderType(caseFolderType);
                    }
                    catch (OperationNotPossibleException ex)
                    {
                        var li = new TagBuilder("li");
                        li.SetInnerText(ex.Message);
                        lisString.Append(li.ToString(TagRenderMode.Normal));

                        error = true;
                    }

                }
            }

            if (error)
            {
                ulMessage.InnerHtml = lisString.ToString();
                TempData[MessageType.Error] = ulMessage.ToString(TagRenderMode.Normal);

            }
            else
            {
                TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");
            }


            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        /// <summary>
        /// Establece las pestañas de la derecha de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListRightTabs(CaseFolderTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(CaseFolderTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override CaseFolderType LoadItem(CaseFolderTypeFormViewModel model)
        {
            CaseFolderType caseFolderType;

            if (string.IsNullOrEmpty(model.Code))
            {
                caseFolderType = DocumentService.GetCaseFolderType(model.Id);
            }
            else
            {
                caseFolderType = DocumentService.GetCaseFolderType(model.Code);
                if (caseFolderType != null)
                    model.Id = caseFolderType.Id;
            }

            return caseFolderType;   
        }

        protected override void LoadFormModelData(CaseFolderTypeFormViewModel model)
        {
            var result = this.ValueProvider.GetValue("parentId");

            if (result != null && result.ToString() != "0")
            {
                var parentTypeId = new Guid(result.AttemptedValue);

                model.Item.Parent = this.DocumentService.GetCaseFolderType(parentTypeId);
            }

            model.RootCaseFolderType = DocumentService.GetCaseFolderType(CaseFolderType.RootCode);

            model.AllTypes = new SelectList(DocumentService.FindAllCaseFolderTypes().Except(new[] { model.Item }),
                                            "Id", "Name",
                                            model.Item.Parent == null ? "" : model.Item.Parent.Id.ToString());

            model.Cultures = GlobalSettings.Current.AvailableCultures;

            model.RootFolder = DocumentService.GetFolder(Folder.RootCode);

            // Cargamos el workflow asociado al tipo, puede ser propio, heredado o no tener
            Workflow associatedWorkflow = null;

            if (model.Item.Parent != null && model.Item.Parent.AssociatedWorkflow != null)
            {
                associatedWorkflow = model.Item.Parent.AssociatedWorkflow;
            }

            var allWorkflows = WorkflowService.FindAllWorkflowsAvailableWorkflowsByEntity("caseFolder");

            var selected = model.Item.Workflow == null ? Guid.Empty : model.Item.Workflow.Id;

            if (associatedWorkflow != null)
            {
                allWorkflows = allWorkflows.Where(x => x.Code != associatedWorkflow.Code).OrderBy(x => x.Name).ToList();

                if (selected == Guid.Empty && !model.Item.NoInheritWorkflow)
                {
                    selected = associatedWorkflow.Id;
                }
            }

            model.Workflows = new SelectList(allWorkflows, "Id", "Name.SingleString", selected);

            if (model.Item.Workflow != null)
            {
                model.WorkflowMode = WorkflowMode.OwnWorkflow;
            }
            else
            {
                if (!model.Item.NoInheritWorkflow)
                {
                    model.WorkflowMode = associatedWorkflow == null ? WorkflowMode.NoWorkflow : WorkflowMode.InheritWorkflow;
                }
                else
                {
                    model.WorkflowMode = WorkflowMode.NoWorkflow;
                }
            }            
        }

        protected override void OnNew(CaseFolderTypeFormViewModel model)
        {
            model.Item.Code = DocumentService.GenerateCaseFolderTypeCode(model.Item.Parent);
        }

        protected override void OnEdit(CaseFolderTypeFormViewModel model)
        {

        }

        protected override void OnSave(CaseFolderTypeFormViewModel model, CaseFolderType item)
        {
            item.OrderChildrenByDate = model.Item.OrderChildrenByDate;
            DocumentService.SaveCaseFolderType(item);

            SaveCaseFolderTypeRelatedImages(model, item);
            
             var parent = item.Parent;

             if (parent != null)
             {
                 parent.Children.Add(item);
                 DocumentService.UpdateCaseFolderType(parent as CaseFolderType);
             }
        }

        private static void SaveCaseFolderTypeRelatedImages(CaseFolderTypeFormViewModel model, CaseFolderType item)
        {
            if (model == null) return;

            Helpers.ContentExtensions.SaveImageType(item, model.SmallFilledCaseFolderImage, CaseFolderType.SmallFilledCaseFolderImage);
            Helpers.ContentExtensions.SaveImageType(item, model.LargeFilledCaseFolderImage, CaseFolderType.LargeFilledCaseFolderImage);
            Helpers.ContentExtensions.SaveImageType(item, model.SmallEmptyCaseFolderImage, CaseFolderType.SmallEmptyCaseFolderImage);
            Helpers.ContentExtensions.SaveImageType(item, model.LargeEmptyCaseFolderImage, CaseFolderType.LargeEmptyCaseFolderImage);
        }

        protected override void OnDelete(CaseFolderTypeFormViewModel model, CaseFolderType item)
        {

            // Validamos que no se este intentando borrar el nodo raíz
            if (item.Parent == null)
            {
                ViewData.ModelState.AddModelError("error", "No se puede borrar el elemento raíz");
            }
            else
            {
                try{
                    DocumentService.DeleteCaseFolderType(item);
                    TempData[MessageType.Success] = this.Resource("Messages, DeleteOk");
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
                    model.ActionToRedirect = Url.Action("List", new { parentId = item.Parent != null ? item.Parent.Id : model.Id, });
                }
            }
            model.ActionToRedirect = Url.Action("List", new { parentId = item.Parent != null ? item.Parent.Id : model.Id, });
        }

        protected override void OnShow(CaseFolderTypeFormViewModel model)
        {
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult ShowVersions(CaseFolderTypeFormViewModel model, ListInfo listInfo)
        {
            model.Item = LoadItem(model);

            if (model.Item != null)
            {
                model.Versions = ToolsTrdVersion.GetVersions(model.Item);

            }

            model.ButtonActions = this.GetMetadataButtonActions(model.Item.Id.ToString());
            model.RelatedActions = this.GetFormRelatedActions(model);
            model.LeftTabsActions = this.GetMetadataFormLeftTabs(model);
            model.RigthTabsActions = this.GetMetadataFormRightTabs(model, "VersionsData");
            model.PageInfo = this.GetPageInfo(model);

            return View("Versions", model);
        }

        protected override PageInfo GetPageInfo(CaseFolderTypeFormViewModel model)
        {
            return new PageInfo
                       {
                           Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("Document, CaseFolderType"), this.Resource("Core, New")) : this.Resource("Document, CaseFolderType") + "," + model.Item.Name.SingleString
                       };
        }

        protected override IList<ListAction> GetFormActions(CaseFolderTypeFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolderType_Edit" }))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                }
            }

            return actions;
        }

        protected override ListAction GetCancelAction(CaseFolderTypeFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        /// <summary>
        /// Establece las pestañas de la derecha de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(CaseFolderTypeFormViewModel model)
        {
            var tabs = new List<RelatedAction>();
            if (AuthorizationService.CheckAccess(this.User, new[] { "CaseFolderType_Edit" }) || HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
            {
                tabs = new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Document, Structure"), this.Url.Action("List","CaseFolderElements",new {CaseFolderTypeId=model.Item.Id}),string.Empty),
                           new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","CaseFolderTypes",new {Id=model.Item.Id}),string.Empty),
                           new RelatedAction(this.Resource("Document, Versions"), this.Url.Action("ShowVersions","CaseFolderTypes",new {Id=model.Item.Id}),string.Empty)
                      };
            }
            return tabs;
        }

        protected IList<RelatedAction> GetMetadataFormRightTabs(CaseFolderTypeFormViewModel model, string selectedTab = "ListSchemas")
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Document, Structure"), this.Url.Action("List","CaseFolderElements",new {CaseFolderTypeId=model.Item.Id}),new { Class = string.Format("{0}", selectedTab == "Structure" ? "selected" : string.Empty) },string.Empty),
                           new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","CaseFolderTypes",new {Id=model.Item.Id}),new { Class = string.Format("{0}", selectedTab == "ListSchemas" ? "selected" : string.Empty) },string.Empty),
                           new RelatedAction(this.Resource("Document, Versions"), this.Url.Action("ShowVersions","CaseFolderTypes",new {Id=model.Item.Id}),new { Class = string.Format("{0}", selectedTab == "VersionsData" ? "selected" : string.Empty) },string.Empty)
                      };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(CaseFolderTypeFormViewModel model)
        {
            return GetFormLeftTabs(model, "BasicData");
        }

        private IList<RelatedAction> GetFormLeftTabs(CaseFolderTypeFormViewModel model, string selectedTab)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","CaseFolderTypes", new {Id=model.Item.Id}),
                                          new {Class= string.Format("tabgrande {0}", selectedTab == "BasicData" ? "selected" : string.Empty)},string.Empty)
                                      };
        }

        protected IList<ListAction> GetMetadataButtonActions(string caseFolderTypeId)
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDeleteSchemasInType", this.Resource("Core, Remove"), this.Resource("Core, RemoveSchemaAlert"), new {caseFolderTypeId = caseFolderTypeId})
                       };
        }

        protected IList<RelatedAction> GetMetadataFormLeftTabs(CaseFolderTypeFormViewModel model)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","CaseFolderTypes",new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
                                      };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(CaseFolderTypeFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, Print"), "javascript:print();", "print")
                       };

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            if (DocumentSettings.Current.HasCaseFolderWorkflow && authorizationService.CheckAccess(this.User, new[] { "CaseFolder_ResetWorkflow" }))
            {
                relatedActions.Add(
                    new RelatedAction(
                        this.Resource("Workflow, ResetWorkflow"),
                        this.Url.Action("ResetEntityTypeContentsConfirm", "Workflow", new { area = "Network", Id = model.Id }), 
                        "doctype")
                    );
            }

            if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.Admin) || HttpContext.User.IsInRole(Role.Archivist))
            {
                relatedActions.Add(new RelatedAction(this.Resource("Core, AllowEditTrdUpdateChildren"), this.Url.Action("AllowEditTrdUpdateChildren", "CaseFolderTypes", new { area = "Document", id = model.Id }), this.Resource("Core, ImageAllowEditTrdUpdateChildren")));
                relatedActions.Add(new RelatedAction(this.Resource("Core, DoNotAllowEditTrdUpdateChildren"), this.Url.Action("DoNotAllowEditTrdUpdateChildren", "CaseFolderTypes", new { area = "Document", id = model.Id }), this.Resource("Core, ImageDoNotAllowEditTrdUpdateChildren")));
            }
            

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActions, Title = this.Resource("Core, Actions") } };

        }

        protected override ActionResult GetListResult(CaseFolderTypeListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason", "CaseFolderElements", "Children", "Schemas", "Entity" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id", "Reference", "Reason" };

                return new XmlResult<CaseFolderType>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };

                return new PdfResult(model.Items, "Listado de tipos de expedientes", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {

                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Document, caseFolderTypes"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        /// <summary>
        /// Acción para mostrar la pestaña de esquemas de metadatos
        /// </summary>   
        [RequiresPermission("Edit")]
        public ActionResult ListSchemas(CaseFolderTypeFormViewModel model, ListInfo listInfo)
        {
            model.Item = LoadItem(model);

            if (model.Item != null)
            {
                model.SchemaViewModel = new SchemaViewModel
                {
                    ListInfo = listInfo,
                    Schemas = CustomFieldService.FindAllSchemas(model.Item as EntityTypeBase),
                    OwnSchemas = model.Item.Schemas
                };
            }

            model.ButtonActions = this.GetMetadataButtonActions(model.Item.Id.ToString());
            model.RelatedActions = this.GetFormRelatedActions(model);
            model.LeftTabsActions = this.GetMetadataFormLeftTabs(model);
            model.RigthTabsActions = this.GetMetadataFormRightTabs(model);
            model.PageInfo = this.GetPageInfo(model);

            return View("Metadata", model);
        }

        [RequiresPermission("View")]
        public ActionResult SaveSchemas(CaseFolderTypeFormViewModel model, string hSelectedSchemasIds)
        {
            model.Item = LoadItem(model);

            if (!string.IsNullOrEmpty(hSelectedSchemasIds))
            {
                foreach (var selectedSchemaId in hSelectedSchemasIds.Split(','))
                {
                    int schemaId;

                    if (int.TryParse(selectedSchemaId, out schemaId))
                    {
                        var schema = CustomFieldService.GetSchema(schemaId);

                        if (!model.Item.Schemas.Contains(schema))
                        {
                            model.Item.AddSchema(schema);
                        }

                        //Eliminamos el esquema si algún tipo hijo lo tiene. Así el item continua teniendo los metadatos
                        //pero no tiene dos veces el esquema
                        foreach (var childrenType in model.Item.Children)
                        {
                            if (childrenType.Schemas.Contains(schema))
                            {
                                childrenType.Schemas.Remove(schema);
                                DocumentService.SaveCaseFolderType((CaseFolderType)childrenType);
                            }
                        }
                    }
                }

                DocumentService.SaveCaseFolderType(model.Item);
            }

            return RedirectToAction("ListSchemas", model);
        }


        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteSchemasInType(Guid caseFolderTypeId)
        {
            var caseFolderType = DocumentService.GetCaseFolderType(caseFolderTypeId);

            var schemasToDelete = new List<Schema>();

            schemasToDelete.BindCheckBoxList("ids_check", this.ValueProvider, x => this.CustomFieldService.GetSchema(x), this);

            foreach (var schema in schemasToDelete)
            {
                caseFolderType.RemoveSchema(schema);
            }

            DocumentService.SaveCaseFolderType(caseFolderType);

            TempData[MessageType.Success] = this.Resource("Messages, SchemaDeleted");

            return RedirectToAction("ListSchemas", new { Id = caseFolderTypeId });
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, Guid actualId)
        {
            var caseFolderTypes = DocumentService.FindCaseFolderByCodeExceptActual(code, actualId);

            return Json(caseFolderTypes.Count == 0);
        }
        
        [RequiresPermission("View")]
        public ActionResult ShowPopupCaseFolderTypeSelection(CaseFolderTypeFormViewModel model)
        {
            model.RootCaseFolderTypes = new List<EntityTypeBase>();
            model.LockedCaseFolderTypes = new List<EntityTypeBase>();
            
            if (model.HasNotLinkedCaseFolderTypes)
            {
                foreach (var lockedCaseFolderType in DocumentService.GetAllLockedCaseFolderTypes())
                {
                    model.LockedCaseFolderTypes.Add(lockedCaseFolderType);
                }
            }            

            model.Item = LoadItem(model);

            if (model.Id == Guid.Empty)
            {
                var rootCaseFolderType = DocumentService.GetCaseFolderType(CaseFolderType.RootCode);
                if (rootCaseFolderType != null)
                {
                    model.RootCaseFolderTypes.Add(rootCaseFolderType);
                }
                else
                {
                    foreach (var root in DocumentService.FindAllRootCaseFolderTypes())
                    {
                        model.RootCaseFolderTypes.Add(root);    
                    }                    
                }
            }
            else
            {
                model.RootCaseFolderTypes.Add(DocumentService.GetCaseFolderType(model.Id));
            }


            foreach (var rootParent in model.RootCaseFolderTypes)
            {
                if (rootParent != null && rootParent.Children != null)
                {
                    rootParent.Children = rootParent.Children.OrderBy(x => x.Name).ToList();
                }
            }

            if (model.NewMode)
            {
                return View("PopupCaseFolderTypeSelectionChangeCode", model);
            }

            if (model.MultipleTransition)
            {
                return View("PopupCaseFolderTypeSelectionMultipleTransition", model);
            }

            return View("PopupCaseFolderTypeSelection", model);
        }

        [RequiresPermission("Edit")]
        public JsonResult GetCaseFolderType(Guid casefolderTypeId)
        {
            var casefoldeType = DocumentService.GetCaseFolderType(casefolderTypeId);
            if (casefoldeType == null)
            {
                return Json(string.Empty);
            }

            File file = null;
            try
            {
                file = ContentService.GetFile(casefolderTypeId.ToString() + "_" + CaseFolderType.SmallEmptyCaseFolderImage);
            }
            catch (Exception)
            {
                //Código para capturar excepción
            }


            var oDocType = new
            {
                name = casefoldeType.Name.SingleString,
                code = casefoldeType.Code,
                id = casefoldeType.Id,
                isLocked = casefoldeType.IsLocked,
                image = file == null ? null : file.Id.ToString(),
                repository = FileRepository.ImageTypeRepository
            };
            return Json(oDocType);
        }


        [RequiresPermission("View")]
        public JsonResult GetChildCaseFolderTypeBrowser(string root, string caseFolderTypeId, bool hasNotLinkedCaseFolderTypes, bool hasExcludedCaseFolderTypes, bool? showCaseFolderTypesCodeInTree)
        {
            var result = new List<object>();

            Guid currentTypeId;
            
            var currenttype = (Guid.TryParse(caseFolderTypeId, out currentTypeId) ? DocumentService.GetCaseFolderType(currentTypeId) : DocumentService.GetCaseFolderType(CaseFolderType.RootCode)) ??
                              DocumentService.GetCaseFolderType(CaseFolderType.RootCode);

            var notLinkedCaseFolderTypes = hasNotLinkedCaseFolderTypes ? DocumentService.GetAllLockedCaseFolderTypes() : new List<CaseFolderType>();

            var id = new Guid(root);

            if (id != Guid.Empty)
            {
                var caseFolderType = DocumentService.GetCaseFolderType(id);

                var subCaseFolderType = DocumentService.FindAllCaseFolderTypeByParent(caseFolderType);

                IEnumerable<CaseFolderType> childCaseFolderTypes;

                if (DocumentSettings.Current.OrderDocumentTypesByName)
                {
                    childCaseFolderTypes = subCaseFolderType.OrderBy(x => x.Name);
                }
                else
                {
                    childCaseFolderTypes = subCaseFolderType.OrderBy(x => x.Code);
                }

                foreach (var childCaseFolderType in childCaseFolderTypes)
                {
                    if (!(hasExcludedCaseFolderTypes && childCaseFolderType.Id == currenttype.Id))
                    {
                        var numChildren = childCaseFolderType.Children.Count;

                        string text = string.Empty;

                        if (DocumentSettings.Current.OrderDocumentTypesByName)
                        {
                            text = childCaseFolderType.Name.SingleString +
                                   ((showCaseFolderTypesCodeInTree.HasValue && showCaseFolderTypesCodeInTree.Value)
                                        ? " - " + childCaseFolderType.Code + ""
                                        : string.Empty);
                        }
                        else
                        {
                            text = ((showCaseFolderTypesCodeInTree.HasValue && showCaseFolderTypesCodeInTree.Value)
                                        ? "" + childCaseFolderType.Code + " - "
                                        : string.Empty) +
                                   childCaseFolderType.Name.SingleString;
                        }

                        result.Add(new
                                       {
                                           text = text,
                                           href = Url.Action("List", "CaseFolderTypes", new {parentId = childCaseFolderType.Id}),
                                           expanded = false,
                                           hasChildren = numChildren > 0,
                                           id = childCaseFolderType.Id,
                                           classes =
                                       string.Format("{0} {1}", "tipodoc",
                                                     childCaseFolderType == currenttype ? "selected" : ""),
                                           linked = !notLinkedCaseFolderTypes.Contains(childCaseFolderType)
                                       }
                            );
                    }

                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }    
        
        // Jerarquia CaseFolderType
        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public string DrawEntityTypeInheritanceBuilder(string idContent, string controller, string urlBase, string hiddenHierarchyDocumentType = "")
        {
            var result = string.Empty;
            try
            {
                Guid.TryParse(idContent, out Guid contentId);
                bool.TryParse(hiddenHierarchyDocumentType, out bool hiddenDocumentType);
                var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                var item = contentService.GetContent(contentId);
                var content = (ITypedNode)item;
                var current = content.EntityType;
                result += string.Format("<a href='{4}Document/{0}/Show/{1}'>{2}{3}</a>", controller, current.Id, current.Name.SingleString, !current.Inactive ? "" : "(Inactivo)", urlBase);
                current = current.Parent;
                if (hiddenDocumentType)
                {
                    while (current != null)
                    {
                        result = string.Format("<a href='{3}Document/{0}/Show/{1}'>{2}</a>" + " <span>></span>" + result, controller, current.Id, current.Name.SingleString, urlBase);
                        current = current.Parent;
                    }
                }

            }
            catch (Exception)
            {

                return string.Empty;
            }

            return result;
        }

        [RequiresPermission("")]
        public ActionResult AllowEditTrdUpdateChildren(Guid id)
        {
            try
            {
                var casefolderTypeRepository = ServiceLocator.Current.GetInstance<IRepository<CaseFolderType>>();
                CaseFolderType caseFolderType = DocumentService.GetCaseFolderType(id);
                TrdVersion trdVersion = trdVersionService.GetTrdVersion(caseFolderType.TrdVersionId);
                var oldAllowEditTrd = caseFolderType.AllowEditTrd;

                UpdateContentWithTrdVersion(caseFolderType, trdVersion);


                TempData[MessageType.Success] = this.Resource("Core, AllowEditTrdUpdateChildrenOk");

                if (!TempData.ContainsKey(MessageType.Error))
                {
                    var actionName = this.Resource("core, AllowEditTrdUpdateChildren");
                    var newAllowEditTrd = $"True|{actionName}|{id}";

                    var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

                    var docTitle = caseFolderType.Name.SingleString.ToString();
                    if (docTitle.Length > 255)
                    {
                        docTitle = docTitle.Substring(0, 255);
                    }

                    // Guardamos manualmente el log de auditoría
                    var eventLog = new EventLog
                    {
                        Action = EventAction.Update,
                        Date = DateTime.Now.ToUniversalTime(),
                        Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext != null ? HttpContext.Request.UserHostAddress : "127.0.0.1",
                        Target = caseFolderType.GetType().FullName,
                        TargetName = docTitle,
                        TargetId = caseFolderType.Id,
                        Module = "document",
                        UserName = userName,
                        Description = string.Empty,
                        Parameters = new XmlData(string.Format("<data><item><name>AllowEditTrd</name><type>System.String</type><value>{0}</value><oldValue>{1}</oldValue></item></data>", newAllowEditTrd, oldAllowEditTrd))
                    };

                    EventLogRepository.SaveOrUpdate(eventLog);
                }
            }
            catch (Exception e)
            {

                TempData[MessageType.Error] = e.Message;
            }
            return RedirectToAction("Show", "CaseFolderTypes", new { Id = id });
        }

        [RequiresPermission("")]
        public ActionResult DoNotAllowEditTrdUpdateChildren(Guid id)
        {
            try
            {
                var casefolderTypeRepository = ServiceLocator.Current.GetInstance<IRepository<CaseFolderType>>();
                CaseFolderType caseFolderType = DocumentService.GetCaseFolderType(id);
                TrdVersion trdVersion = trdVersionService.GetTrdVersion(caseFolderType.TrdVersionId);
                var oldAllowEditTrd = caseFolderType.AllowEditTrd;

                UpdateContentWithTrdVersion(caseFolderType, trdVersion, true);

                if (!TempData.ContainsKey(MessageType.Error))
                {
                    var actionName = this.Resource("core, DoNotAllowEditTrdUpdateChildren");
                    var newAllowEditTrd = $"False|{actionName}|{id}";

                    var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

                    var docTitle = caseFolderType.Name.SingleString.ToString();
                    if (docTitle.Length > 255)
                    {
                        docTitle = docTitle.Substring(0, 255);
                    }

                    // Guardamos manualmente el log de auditoría
                    var eventLog = new EventLog
                    {
                        Action = EventAction.Update,
                        Date = DateTime.Now.ToUniversalTime(),
                        Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext != null ? HttpContext.Request.UserHostAddress : "127.0.0.1",
                        Target = caseFolderType.GetType().FullName,
                        TargetName = docTitle,
                        TargetId = caseFolderType.Id,
                        Module = "document",
                        UserName = userName,
                        Description = string.Empty,
                        Parameters = new XmlData(string.Format("<data><item><name>AllowEditTrd</name><type>System.String</type><value>{0}</value><oldValue>{1}</oldValue></item></data>", newAllowEditTrd, oldAllowEditTrd))
                    };

                    EventLogRepository.SaveOrUpdate(eventLog);
                }

                TempData[MessageType.Success] = this.Resource("Core, AllowEditTrdUpdateChildrenOk");
            }
            catch (Exception e)
            {

                TempData[MessageType.Error] = e.Message;
            }
            return RedirectToAction("Show", "CaseFolderTypes", new { Id = id });
        }


        public void UpdateContentWithTrdVersion(CaseFolderType cfType, TrdVersion trdVersion, bool removeStartTrdVersion = false)
        {
            if (trdVersion == null)
                throw new NullReferenceException("No se puede editar la BD debido a que la versión de TRD es null");

            var trdVersionId = trdVersion.Id;
            var sufijo = $"{trdVersion.VersionLabel}.";
            var cfTypeId = cfType.Id;
            var actionName = removeStartTrdVersion ? this.Resource("core, DoNotAllowEditTrdUpdateChildren") : this.Resource("core, AllowEditTrdUpdateChildren");

            var executedSteps = new HashSet<string>();

            void ExecuteStep(string stepName, Action action)
            {
                if (executedSteps.Contains(stepName))
                {
                    return;
                }
                bool success = false;
                int retries = 1;

                while (!success && retries > 0)
                {
                    try
                    {
                        action();
                        executedSteps.Add(stepName);
                        success = true;
                    }
                    catch (Exception ex)
                    {
                        retries--;
                        if (retries == 0)
                        {
                            TempData[MessageType.Error] = $"Error persistente en '{stepName}': {ex.Message}";
                        }
                    }
                }
            }

            ExecuteStep("EntityTypes", () =>
            {
                string sql = string.Empty;
                if (removeStartTrdVersion)
                {
                    sql = @"
                        WITH RecursiveChildren AS (
                            SELECT Id, ParentId
                            FROM EntityTypes
                            WHERE Id = :parentId

                            UNION ALL

                            SELECT en.Id, en.ParentId
                            FROM EntityTypes en
                            INNER JOIN RecursiveChildren rc ON en.ParentId = rc.Id
                        )
                        UPDATE en
                            SET 
                                 Code = CASE 
                                             WHEN Code LIKE :sufijo + '%' THEN STUFF(Code, 1, LEN(:sufijo), '')
                                             ELSE Code 
                                           END,
                                Name =  CASE 
                                    WHEN Name LIKE '<string default=""es-ES""><value lang=""es-ES"">' + :sufijo + '%'
                                        THEN REPLACE(Name, '<value lang=""es-ES"">' + :sufijo, '<value lang=""es-ES"">')
                                    ELSE Name
                                END,
                                AllowEditTrd = 'False|' + CAST(:actionName AS VARCHAR(200)) + '|' + CAST(:parentId AS VARCHAR(40))
                        FROM EntityTypes en
                        INNER JOIN RecursiveChildren rc ON en.Id = rc.Id
                        WHERE Code NOT LIKE 'root%'
                          AND Type = 'caseFolder';";
                }
                else
                {
                    sql = @"
                        WITH RecursiveChildren AS (
                                SELECT Id, ParentId
                                FROM EntityTypes
                                WHERE Id = :parentId

                                UNION ALL

                                SELECT en.Id, en.ParentId
                                FROM EntityTypes en
                                INNER JOIN RecursiveChildren rc ON en.ParentId = rc.Id
                            )
                            UPDATE en
                            SET 
                                Code = :sufijo + Code,
                                Name = REPLACE(Name, '<value lang=""es-ES"">', '<value lang=""es-ES"">' + :sufijo),
                                AllowEditTrd = 'True|' + CAST(:actionName AS VARCHAR(200)) + '|' + CAST(:parentId AS VARCHAR(40))
                            FROM EntityTypes en
                            INNER JOIN RecursiveChildren rc ON en.Id = rc.Id
                            WHERE Code NOT LIKE 'root%'
                              AND Type = 'caseFolder'";
                }

                var session = new BurrowFramework().GetSession(typeof(EntityTypeBase));
                session.CreateSQLQuery(sql)
                    .SetParameter("sufijo", sufijo)
                    .SetParameter("parentId", cfType)
                    .SetParameter("actionName", actionName)
                    .ExecuteUpdate();
                session.Flush();
            });

            ExecuteStep("CaseFolderElements", () =>
            {
                string sql = string.Empty;
                if (removeStartTrdVersion)
                {
                    sql = @"
                            WITH RecursiveChildren AS (
                                SELECT Id, ParentId
                                FROM EntityTypes
                                WHERE Id = :parentId
                                  AND Type = 'caseFolder'

                                UNION ALL

                                SELECT en.Id, en.ParentId
                                FROM EntityTypes en
                                INNER JOIN RecursiveChildren rc ON en.ParentId = rc.Id
                                WHERE en.Type = 'caseFolder'
                            )
                            UPDATE cfe
                            SET 
                               Code = CASE 
                                             WHEN Code LIKE :sufijo + '%' THEN STUFF(Code, 1, LEN(:sufijo), '')
                                             ELSE Code 
                                           END,
                                Name = CASE 
                                             WHEN Name LIKE :sufijo + '%' THEN STUFF(Name, 1, LEN(:sufijo), '')
                                             ELSE Name 
                                           END
                            FROM CaseFolderElements cfe
                            INNER JOIN RecursiveChildren rc ON cfe.caseFolderTypeId = rc.Id;";
                }
                else
                {
                    sql = @"
                        WITH RecursiveChildren AS (
                            SELECT Id, ParentId
                            FROM EntityTypes
                            WHERE Id = :parentId
                              AND Type = 'caseFolder'

                            UNION ALL

                            SELECT en.Id, en.ParentId
                            FROM EntityTypes en
                            INNER JOIN RecursiveChildren rc ON en.ParentId = rc.Id
                            WHERE en.Type = 'caseFolder'
                        )
                        UPDATE cfe
                        SET 
                            Code = :sufijo + Code,
                            Name = :sufijo + Name
                        FROM CaseFolderElements cfe
                        INNER JOIN RecursiveChildren rc ON cfe.caseFolderTypeId = rc.Id;";
                }    

                var session = new BurrowFramework().GetSession(typeof(CaseFolderElement));
                session.CreateSQLQuery(sql)
                    .SetParameter("sufijo", sufijo)
                    .SetParameter("parentId", cfType)
                    .ExecuteUpdate();
                session.Flush();
            });

        }


    }
}
