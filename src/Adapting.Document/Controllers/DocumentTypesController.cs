using NHibernate;

namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using System.Text.RegularExpressions;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Licensing;
    using Common.Providers;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Tasks;
    using Core.Template;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Core.Workflow;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Network.Domain;
    using Network.Models.Template;
    using Network.Web.Models.Contents;
    using Services;
    using File = Core.Contents.File;
    using Adapting.Document.Utils;
    using Adapting.Common.Data;
    using Adapting.Common.NH;
    using NHibernate.Burrow;
    using Adapting.Core.Application;

    [Area("Document")]
    [ManagesEntity("DocumentType")]
    public class DocumentTypesController : CommonController<DocumentType, Guid, DocumentTypeListViewModel, DocumentTypeFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public ITaskService TaskService { get; set; }
        public ITemplateService TemplateService { get; set; }
        public ITrdVersionService trdVersionService { get; set; }
        public IRepository<EventLog> EventLogRepository { get; set; }

        protected override IViewFilter<DocumentType> BindFilter()
        {
            var filter = new DocumentTypeFilter();

            UpdateModel(filter);

            if (filter.Parent != null)
            {
                filter.SelectedParentsDocumentTypes = ((EntityTypeBase)filter.Parent).CalculateAllParents().ToList();//DocumentService.CalculateAllParentsDocumentsTypes(filter.Parent) as IList<EntityTypeBase>;

                if ((filter.Parent.Code != DocumentType.RootCode && AuthorizationService.CheckAccess(this.User, new[] { "DocumentType_Edit" })) || ((this.User.IsInRole(Role.SuperUser) || this.User.IsInRole(Role.Partner)) && filter.Parent.Code == DocumentType.RootCode))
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

        protected IList<ListAction> GetMetadataButtonActions(string documentTypeId)
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDeleteSchemasInType", this.Resource("Core, Remove"), this.Resource("Core, RemoveSchemaAlert"),new {documentTypeId = documentTypeId})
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
            var documentTypes = new List<DocumentType>();

            documentTypes.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocumentType(x), this);

            var error = false;
            var msgError = string.Empty;

            foreach (var type in documentTypes)
            {
                    try
                    {
                        DocumentService.DuplicateDocumentType(type, type.Parent as DocumentType);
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
            return RedirectToRoute("DocumentTypes/List");
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleLock()
        {
            var documentTypes = new List<DocumentType>();

            documentTypes.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocumentType(x), this);

            foreach (var documentType in documentTypes)
            {
                if (!documentType.IsLocked){
                    DocumentService.LockDocumentType(documentType);
                }
            }

            TempData[MessageType.Success] = this.Resource("Document, LockedDocumentTypes");

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleUnlock()
        {
            var documentTypes = new List<DocumentType>();

            documentTypes.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocumentType(x), this);

            foreach (var documentType in documentTypes)
            {
                if (documentType.IsLocked)
                {
                    DocumentService.UnlockDocumentType(documentType);
                }
            }

            TempData[MessageType.Success] = this.Resource("Document, UnlockedDocumentTypes");

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        /// <summary>
        /// Establece las pestañas de la derecha de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListRightTabs(DocumentTypeListViewModel model)
        {
            return new List<RelatedAction>();

        }

        protected override IList<RelatedAction> GetListLeftTabs(DocumentTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override DocumentType LoadItem(DocumentTypeFormViewModel model)
        {
            DocumentType documentType;

            if (string.IsNullOrEmpty(model.Code))
            {
                documentType = DocumentService.GetDocumentType(model.Id);
            }
            else
            {
                documentType = DocumentService.GetDocumentType(model.Code);
                if(documentType!=null)
                {
                    model.Id = documentType.Id;
                }
                
            }

            return documentType;
        }

        protected override void LoadFormModelData(DocumentTypeFormViewModel model)
        {
            var result = ValueProvider.GetValue("parentId");

            if (result != null && result.ToString() != "0")
            {
                var parentTypeId = new Guid(result.AttemptedValue);

                if (parentTypeId != model.Item.Id)
                {
                    model.Item.Parent = DocumentService.GetDocumentType(parentTypeId);
                }
            }
            
            model.RootDocumentType = DocumentService.GetDocumentType(DocumentType.RootCode);
            model.RootFolder = DocumentService.GetFolder(Folder.RootCode);

            // si la carpeta es nula cargamos la de por defecto
            if (model.Item.DefaultFolder == null)
            {
                model.Item.DefaultFolder = DocumentService.GetFolder(Folder.RootCode);
            }

            model.Cultures = GlobalSettings.Current.AvailableCultures;

            // Cargamos el workflow asociado al tipo, puede ser propio, heredado o no tener
            Workflow associatedWorkflow = null;

            if (model.Item.Parent != null && model.Item.Parent.AssociatedWorkflow != null)
            {
                associatedWorkflow = model.Item.Parent.AssociatedWorkflow;
            }

            var allWorkflows = WorkflowService.FindAllWorkflowsAvailableWorkflowsByEntity("document");

            var selected = model.Item.Workflow == null ? Guid.Empty : model.Item.Workflow.Id;

            if (associatedWorkflow != null)
            {
                allWorkflows = allWorkflows.OrderBy(x => x.Name).ToList();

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

            model.Cultures = GlobalSettings.Current.AvailableCultures;

            var allTemplates = TemplateService.FindAllTemplatesByEntityAndType(TemplateEntity.Document, TemplateType.Content).OrderBy(x => x.Name);
            model.DefaultTemplate = TemplateService.GetDefaultTemplateByEntityAndType(TemplateEntity.Document, TemplateType.Content);

            model.ShowTemplate = model.Item.NoInheritTemplate ? model.Item.Template : model.Item.AssociatedTemplate;
            model.AllTemplates = new SelectList(allTemplates, "Id", "Name", model.ShowTemplate == null ? model.DefaultTemplate == null ? Guid.Empty : model.DefaultTemplate.Id : model.ShowTemplate.Id);
            model.TemplateMode = model.Item.Template != null ? TemplateMode.OwnTemplate : TemplateMode.InheritTemplate;

            var allSummaryMailingTemplates = TemplateService.FindAllTemplatesByEntityAndType(TemplateEntity.Document, TemplateType.MailingSummary).OrderBy(x => x.Name);
            model.DefaultMailingSummaryTemplate = TemplateService.GetDefaultTemplateByEntityAndType(TemplateEntity.Document, TemplateType.MailingSummary);

            model.ShowMailingSummaryTemplate = model.Item.NoInheritMailingSummaryTemplate ? model.Item.MailingSummaryTemplate : model.Item.AssociatedMailingSummaryTemplate;
            model.AllMailingSummaryTemplates = new SelectList(allSummaryMailingTemplates, "Id", "Name", model.ShowMailingSummaryTemplate == null ? model.DefaultMailingSummaryTemplate == null ? Guid.Empty : model.DefaultMailingSummaryTemplate.Id : model.ShowMailingSummaryTemplate.Id);
            model.MailingSummaryTemplateMode = model.Item.MailingSummaryTemplate != null ? TemplateMode.OwnTemplate : TemplateMode.InheritTemplate;

            var allListMailingTemplates = TemplateService.FindAllTemplatesByEntityAndType(TemplateEntity.Document, TemplateType.ListSummary).OrderBy(x => x.Name);
            model.DefaultListSummaryTemplate = TemplateService.GetDefaultTemplateByEntityAndType(TemplateEntity.Document, TemplateType.ListSummary);

            model.ShowListSummaryTemplate = model.Item.NoInheritListSummaryTemplate ? model.Item.ListSummaryTemplate : model.Item.AssociatedListSummaryTemplate;
            model.AllListSummaryTemplates = new SelectList(allListMailingTemplates, "Id", "Name", model.ShowListSummaryTemplate == null ? model.DefaultListSummaryTemplate == null ? Guid.Empty : model.DefaultListSummaryTemplate.Id : model.ShowListSummaryTemplate.Id);
            model.ListSummaryTemplateMode = model.Item.ListSummaryTemplate != null ? TemplateMode.OwnTemplate : TemplateMode.InheritTemplate;
            model.Item.ListClasses = GetListClasses();
        }

        public override void ApplyFilter(DocumentTypeListViewModel model)
        {
            if (model.QueryItems != null) model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
            else base.ApplyFilter(model);
        }

        private  IQueryOver<DocumentType, DocumentType> ApplyFilterToQueryOver(IViewFilter<DocumentType> filter, IQueryOver<DocumentType, DocumentType> items)
        {
            var caseFolderTypeFilter = filter as INhViewFilter<DocumentType>;

            if (caseFolderTypeFilter != null)
            {
                try
                {
                    return caseFolderTypeFilter.Apply(items);
                }
                catch(Exception ex)
                {
                    TempData[MessageType.Error] = this.Resource(ex.Message);
                }
                
            }

            return items;
        }

        public override void OrderAndPaginationItems(DocumentTypeListViewModel model)
        {
            if (model.QueryItems != null)
            {
                var total = model.QueryItems.Where(x => !x.Inactive).TotalCount();

                model.QueryItems = model.QueryItems.Where(x => !x.Inactive).OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);

                model.PagedItems = model.QueryItems.Where(x => !x.Inactive).AsPagination(model.ListInfo.Page, model.ListInfo.PageSize, total);
            }
        }

        protected override void OnList(DocumentTypeListViewModel model)
        {
            var sortColumn = DocumentSettings.Current.OrderDocumentTypesByName ? "Name" : "Code";

            model.ListInfo.SetDefaults(sortColumn, false);

            var rootDocumentType = DocumentService.GetDocumentType(DocumentType.RootCode);

            /*model.Items = DocumentService.FindAllDocumentTypes();

            model.Items = from item in model.Items where item != rootDocumentType select item;*/

            model.QueryItems = DocumentService.FindAllQueryDocumentTypes().Where(x => x.Code != DocumentType.RootCode);

            //var rootParents = DocumentService.FindAllRootDocumentTypes().OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending).ToList();

            model.RootParents = new List<EntityTypeBase>() { rootDocumentType };
            
           /*foreach (var rootParent in rootParents)
            {
                model.RootParents.Add(rootParent);
            }

            foreach (var rootParent in model.RootParents.Where(rootParent => rootParent.Children != null))
            {
                rootParent.Children = rootParent.Children.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending).ToList();
            }*/

            var canNew = AuthorizationService.CheckAccess(this.HttpContext.User, new[] {"DocumentType_New"});
            model.IsNewDocumentTypeEnabled = IsNewDocumentTypeEnableInLicense() && canNew;
        }

        /// <summary>
        /// Comprueba si la Feature New_Document_Types esta habilitada en la licencia
        /// </summary>
        /// <returns>true si lo esta, false en caso contrario</returns>
        private bool IsNewDocumentTypeEnableInLicense()
        {
            // LICENSE::Feature New_DocumentTypes           
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);
            try
            {
                var license = License.Load(dataPath);

                return license.IsFeatureEnabled(LicenseFeatures.NewDocumentTypes);
            }
            catch (LicenseException)
            {
                return false;
            }
        }

        protected override void OnNew(DocumentTypeFormViewModel model)
        {
            if (!HttpContext.User.IsInRole(Role.SuperUser) && !HttpContext.User.IsInRole(Role.Partner) && !IsNewDocumentTypeEnableInLicense())
            {
                model.ActionToRedirect = Url.Action("InvalidLicense", "Errors", new { area = "Network" });
            }

            model.Item.Code = DocumentService.GenerateDocumentTypeCode(model.Item.Parent);
        }

        protected override void OnEdit(DocumentTypeFormViewModel model)
        {
        }

        protected override void OnSave(DocumentTypeFormViewModel model, DocumentType item)
        {
            var image = model.Image;

            if (image != null)
            {
                // Borramos foto antigua si no está relacionada a ningún otro tipo
                if (item.Image.HasValue && item.Image != Guid.Empty && item.Image.ToString() != DocumentType.DefaultDocTypeImageId)
                {
                    var sameImages = DocumentService.FindAllDocumentTypesWithImage(item.Image.Value);
                    if (sameImages.Count() < 2)
                    {
                        ContentService.DeleteFile(item.Image.Value);
                    }
                }

                var ext = Path.GetExtension(image.FileName);
                var file = new File
                {
                    Name = item.Code + "_" + DateTime.Now.Ticks,
                    Code = item.Code + "_" + DateTime.Now.Ticks,
                    Path = item.Code + "_" + DateTime.Now.Ticks + ext,
                    Size = image.ContentLength,
                    MimeType = image.ContentType,
                    RepositoryName = FileRepository.ImageTypeRepository
                };

                RepositoryService.GetRepository(FileRepository.ImageTypeRepository).SaveContent(image.InputStream, file);

                ContentService.SaveFile(file);

                item.Image = file.Id;
            }
            //if(model.Item.Class != null)
            //{
                item.Class = model.Item.Class;              
            //}
           
            DocumentService.SaveDocumentType(item);

            var parent = item.Parent;

            if (parent != null)
            {
                parent.Children.Add(item);
                DocumentService.UpdateDocumentType(parent as DocumentType);
            }
        }

        protected override void OnDelete(DocumentTypeFormViewModel model, DocumentType item)
        {
            try
            {
                if (!item.IsProtected && item.Code != DocumentType.RootCode)
                {
                    DocumentService.DeleteDocumentType(item);

                    TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");

                    model.ActionToRedirect = Url.Action("List",
                                                       new
                                                       {
                                                           parentId = item.Parent != null ? item.Parent.Id : model.Id,
                                                       });
                }
                else
                {
                    TempData[MessageType.Error] = TempData[MessageType.Error] = this.Resource("Messages, ForbidenDeleteProtectedEntity");
                }

            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(DocumentTypeFormViewModel model)
        {
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult ShowVersions(DocumentTypeFormViewModel model, ListInfo listInfo)
        {
            model.Item = LoadItem(model);

            if (model.Item != null)
            {
                model.Versions = ToolsTrdVersion.GetVersions(model.Item);
                model.ButtonActions = GetMetadataButtonActions(model.Item.Id.ToString());
            }

            model.LeftTabsActions = GetFormLeftTabs(model, "ListSchemas");
            model.RigthTabsActions = GetFormRightTabs(model, "VersionsData");

            model.RelatedActions = GetFormRelatedActions(model);
            model.PageInfo = GetPageInfo(model);

            return View("Versions", model);
        }

        protected override IList<ListAction> GetFormActions(DocumentTypeFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "DocumentType_Edit" }))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                }
            }

            return actions;
        }

        protected override ListAction GetCancelAction(DocumentTypeFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { });
        }


        private IList<RelatedAction> GetFormRightTabs(DocumentTypeFormViewModel model, string selectedTab)
        {
            var tabs = new List<RelatedAction>();

            if (!model.IsNew() && (AuthorizationService.CheckAccess(HttpContext.User, new[] { "DocumentType_Edit" }) || HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner)))
            {
                tabs.Add(new RelatedAction(this.Resource("Core, FormTemplates"),
                                            this.Url.Action("ListTemplates", "DocumentTypes", new { Id = model.Item.Id }),
                                            new { Class = string.Format("{0}", selectedTab == "ListTemplates" ? "selected" : string.Empty) }, string.Empty));

                tabs.Add(
                    new RelatedAction(this.Resource("Core, MetadataSchemas"),
                                      this.Url.Action("ListSchemas", "DocumentTypes", new { Id = model.Item.Id }),
                                      new { Class = string.Format("{0}", selectedTab == "ListSchemas" ? "selected" : string.Empty) }, string.Empty));
                tabs.Add(
                    new RelatedAction(this.Resource("Document, Versions"),
                    this.Url.Action("ShowVersions", "DocumentTypes", new { Id = model.Item.Id }),
                    new { Class = string.Format("{0}", selectedTab == "VersionsData" ? "selected" : string.Empty) }, string.Empty));
            }

            return tabs;
        }


        protected override IList<RelatedAction> GetFormRightTabs(DocumentTypeFormViewModel model)
        {
            return GetFormRightTabs(model, "BasicData");
        }

        protected override IList<RelatedAction> GetFormLeftTabs(DocumentTypeFormViewModel model)
        {
            return GetFormLeftTabs(model, "BasicData");
        }

        private IList<RelatedAction> GetFormLeftTabs(DocumentTypeFormViewModel model, string selectedTab)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","DocumentTypes",new {Id=model.Item.Id}),
                                          new {Class= string.Format("tabgrande {0}", selectedTab == "BasicData" ? "selected" : string.Empty)},string.Empty)
                                      };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(DocumentTypeFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, Print"), "javascript:print();", "print")
                       };

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            if (DocumentSettings.Current.HasDocumentWorkflow && authorizationService.CheckAccess(this.User, new[] { "Document_ResetWorkflow" }))
            {
                relatedActions.Add(
                    new RelatedAction(
                        this.Resource("Workflow, ResetWorkflow"),
                        this.Url.Action("ResetEntityTypeContentsConfirm", "Workflow", new { area = "Network", Id = model.Id }),
                        "doctype")
                    );
            }

            if (model.Item.FormTemplates != null && model.Item.FormTemplates.Count >= 1)
            {
                relatedActions.Add(

                    new RelatedAction(
                        this.Resource("Document, CreateDocument"),
                        this.Url.Action("FormDocument", "Documents", new {area = "Document", hDocumentTypeId = model.Id}),
                        "rebuild_doc")
                    );
            }

            if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.Admin) || HttpContext.User.IsInRole(Role.Archivist))
            {
                relatedActions.Add(new RelatedAction(this.Resource("Core, AllowEditTrdUpdateChildren"), this.Url.Action("AllowEditTrdUpdateChildren", "DocumentTypes", new { area = "Document", id = model.Id }), this.Resource("Core, ImageAllowEditTrdUpdateChildren")));
                relatedActions.Add(new RelatedAction(this.Resource("Core, DoNotAllowEditTrdUpdateChildren"), this.Url.Action("DoNotAllowEditTrdUpdateChildren", "DocumentTypes", new { area = "Document", id = model.Id }), this.Resource("Core, ImageDoNotAllowEditTrdUpdateChildren")));
            }
            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActions, Title = this.Resource("Core, Actions") } };
        }

        protected override PageInfo GetPageInfo(DocumentTypeFormViewModel model)
        {
            var title = model.Item.Name == null ? string.Empty : model.Item.Name.SingleString;

            return new PageInfo
            {
                Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("Document, DocumentType"), this.Resource("Core, New")) : this.Resource("Document, DocumentType") + "," + model.Item.Name.SingleString,
                Header = this.Resource("Document, DocumentType") + ": ",
                SubHeader = title
            };
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var documentTypes = new List<DocumentType>();

            documentTypes.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetDocumentType(x), this);

            var error = false;
            var msgError = string.Empty;

            foreach (var type in documentTypes)
            {
                //la validacion del tipo protegido se paso a la capa de servicio
                try
                {
                    DocumentService.DeleteDocumentType(type);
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
                TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }
            return RedirectToRoute("DocumentTypes/List");
        }

        protected override ActionResult GetListResult(DocumentTypeListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason", "Schemas", "Entity", "AssociatedWorkflowId", "Image" };

                return new CsvResult(model.QueryItems.List(), excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id", "Reference", "Reason" };

                return new XmlResult<DocumentType>(model.QueryItems.List(), excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };

                return new PdfResult(model.QueryItems.List(), "Listado de tipos documentales", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.QueryItems.List(), "Listado de tipos documentales", printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        [RequiresPermission("View")]
        public ActionResult ShowPopupDocumentTypeSelection(DocumentTypeFormViewModel model)
        {
            model.RootDocumentTypes = model.RootDocumentTypes ?? new List<EntityTypeBase>();
            model.LockedDocumentTypes = model.LockedDocumentTypes ?? new List<EntityTypeBase>();
            var lookedDocumentTypes = model.HasNotLinkedDocumentTypes ? DocumentService.GetAllLockedDocumentTypes() : new List<DocumentType>();

            foreach (var lookedDocumentType in lookedDocumentTypes)
            {
                model.LockedDocumentTypes.Add(lookedDocumentType);
            }

            model.Item = LoadItem(model);

            
            
            if (model.Id == Guid.Empty)
            {
                var rootDocumentType = DocumentService.GetDocumentType(DocumentType.RootCode);
                if (rootDocumentType != null)
                {
                    model.RootDocumentTypes.Add(rootDocumentType);
                }
                else
                {
                    var rootDocumentTypes = DocumentService.FindAllRootDocumentTypes().Where(x => !x.Inactive);
                    foreach (var documentType in rootDocumentTypes)
                    {
                        model.RootDocumentTypes.Add(documentType);
                    }
                }
            }
            else
            {
                model.RootDocumentTypes.Add(DocumentService.GetDocumentType(model.Id));
            }

            // Ordenar
            var sortColumn = DocumentSettings.Current.OrderDocumentTypesByName ? "Name" : "Code";

            if (model.RootDocumentTypes.Count > 0)
                model.RootDocumentTypes = model.RootDocumentTypes.OrderBy(sortColumn, false).ToList();

            foreach (var rootParent in model.RootDocumentTypes)
            {
                if (rootParent != null && rootParent.Children != null)
                {
                    rootParent.Children = rootParent.Children.OrderBy(sortColumn, false).ToList();
                    
                }
            }

            if (model.RootDocumentTypes.Count > 0)
                model.LockedDocumentTypes = model.LockedDocumentTypes.OrderBy(sortColumn, false).ToList();

            if (model.NewMode)
            {
                return View("PopupDocumentTypeSelectionChangeCode", model);
            }

            if (model.MultipleTransition)
            {
                return View("PopupDocumentTypeSelectionMultipleTransition", model);
            }


            return View("PopupDocumentTypeSelection", model);
        }

        [RequiresPermission("Edit")]
        public ActionResult DeleteTypeImage(Guid id)
        {
            var documentType = DocumentService.GetDocumentType(id);

            if (documentType.Image.HasValue && documentType.Image != Guid.Empty)
            {
                //Se borra solo si no hay más tipos que tengan relacionada la imagen
                var sameImages = DocumentService.FindAllDocumentTypesWithImage(documentType.Image.Value);
                if (sameImages.Count() < 2)
                {
                    var photo = ContentService.GetFile(documentType.Image.Value);

                    // Borrado físico
                    RepositoryService.DeleteFile(FileRepository.ImageTypeRepository, photo.Id);

                    // Borrado lógico
                    ContentService.DeleteFile(photo);
                }
                documentType.Image = null;
                DocumentService.UpdateDocumentType(documentType);
            }

            return Json(true);
        }

        /// <summary>
        /// Acción para mostrar la pestaña de esquemas de metadatos
        /// </summary>    
        [RequiresPermission("Edit")]
        public ActionResult ListSchemas(DocumentTypeFormViewModel model, ListInfo listInfo)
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

                model.ButtonActions = GetMetadataButtonActions(model.Item.Id.ToString());
            }

            model.LeftTabsActions = GetFormLeftTabs(model, "ListSchemas");
            model.RigthTabsActions = GetFormRightTabs(model, "ListSchemas");

            model.RelatedActions = GetFormRelatedActions(model);
            model.PageInfo = GetPageInfo(model);

            return View("Metadata", model);
        }

        /// <summary>
        /// Acción para mostrar la pestaña de plantillas
        /// </summary>    
        [RequiresPermission("Edit")]
        public ActionResult ListTemplates(DocumentTypeFormViewModel model, ListInfo listInfo)
        {
            model.Item = LoadItem(model);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(DocumentType),
                                                    !string.IsNullOrEmpty(model.Code) ? model.Code : model.Id.ToString());
            }

            model.TemplateListViewModel = new TemplateListViewModel
            {
                ListInfo = listInfo,
                Items = model.Item.FormTemplates
            };

            model.ButtonActions = this.GetTemplateButtonActions(model.Item.Id.ToString());

            model.RigthTabsActions = this.GetFormRightTabs(model, "ListTemplates");
            model.LeftTabsActions = this.GetFormLeftTabs(model, "ListTemplates");


            model.RelatedActions = this.GetFormRelatedActions(model);
            model.CancelAction = this.GetCancelAction(model);


            model.PageInfo = this.GetPageInfo(model);

            return View("ListTemplates", model);
        }

        [RequiresPermission("View")]
        public ActionResult SaveSchemas(DocumentTypeFormViewModel model, string hSelectedSchemasIds)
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
                                DocumentService.SaveDocumentType((DocumentType)childrenType);
                            }
                        }
                    }
                }

                DocumentService.SaveDocumentType(model.Item);
            }

            return RedirectToAction("ListSchemas", model);
        }


        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteSchemasInType(Guid documentTypeId)
        {
            var documentFolderType = DocumentService.GetDocumentType(documentTypeId);

            var schemasToDelete = new List<Schema>();

            schemasToDelete.BindCheckBoxList("ids_check", ValueProvider, x => CustomFieldService.GetSchema(x), this);

            foreach (var schema in schemasToDelete)
            {
                documentFolderType.RemoveSchema(schema);
            }

            DocumentService.SaveDocumentType(documentFolderType);

            TempData["success"] = this.Resource("Messages, SchemaDeleted");

            return RedirectToAction("ListSchemas", new { Id = documentTypeId });
        }


        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, Guid actualId)
        {
            var documentTypes = DocumentService.FindDocumentTypesByCodeExceptActual(code, actualId);

            return Json(documentTypes.Count == 0);
        }

        [RequiresPermission("Edit")]
        public JsonResult GetDocumentType(Guid docTypeId)
        {
            var documentType = DocumentService.GetDocumentType(docTypeId);
            if (documentType == null)
            {
                return Json(string.Empty);
            }
           
            var oDocType = new 
                {
                    name = documentType.Name.SingleString,
                    code = documentType.Code,
                    id = documentType.Id,
                    isLocked = documentType.IsLocked,
                    image = documentType.Image,
                    repository = FileRepository.ImageTypeRepository,
                    description = documentType.Description
                };
            return Json(oDocType);
        }


        [RequiresPermission("View")]
        public JsonResult GetFolderId(Guid typeId)
        {
            var documentType = DocumentService.GetDocumentType(typeId);

            return Json((documentType == null || documentType.DefaultFolder == null)
                        ? string.Empty
                        : documentType.DefaultFolder.Id.ToString());
        }

        [RequiresPermission("View")]
        public JsonResult GetChildDocumentTypeBrowser(string root, string documentTypeId, bool hasNotLinkedDocumentTypes, bool hasExcludedDocumentTypes, bool? showDocumentTypesCodeInTree)
        {
            return GetChildDocumentTypeBrowserWithMode(root, documentTypeId, hasNotLinkedDocumentTypes, hasExcludedDocumentTypes, showDocumentTypesCodeInTree, "");  
        }

        [RequiresPermission("View")]
        public JsonResult GetChildDocumentTypeBrowserWithMode(string root, string documentTypeId, bool hasNotLinkedDocumentTypes, bool hasExcludedDocumentTypes, bool? showDocumentTypesCodeInTree, string mode)
        {
        var result = new List<object>();

            Guid currentTypeId;

            var currenttype = Guid.TryParse(documentTypeId, out currentTypeId) ? DocumentService.GetDocumentType(currentTypeId) : DocumentService.GetDocumentType(DocumentType.RootCode);

            var id = new Guid(root);

            if (id != Guid.Empty)
            {
                var documentType = DocumentService.GetDocumentType(id);
                var regularExpression = "";
                if (!string.IsNullOrEmpty(mode))
                {
                    switch (mode)
                    {
                        case "In":
                            regularExpression = DocumentSettings.Current.ModeInRegularExpression;
                            break;
                        case "Out":
                            regularExpression = DocumentSettings.Current.ModeOutRegularExpression;
                            break;
                        case "Normal":
                            regularExpression = DocumentSettings.Current.ModeNormalRegularExpression;
                            break;
                    }
                }

                var subDocumentsType = string.IsNullOrEmpty(regularExpression)? DocumentService.FindAllDocumentTypeByParent(documentType) :
                    DocumentService.FindAllDocumentTypeByParentAndCode(documentType, regularExpression).Where(x => !x.Inactive);

                IEnumerable<DocumentType> childDocumentTypes;

                if(DocumentSettings.Current.OrderDocumentTypesByName)
                {
                    childDocumentTypes = subDocumentsType.OrderBy(x => x.Name);
                }
                else
                {
                    childDocumentTypes = subDocumentsType.OrderBy(x => x.Code);
                }

                foreach (var childDocumentType in childDocumentTypes)
                {
                    if (!(hasExcludedDocumentTypes && childDocumentType.Id == currenttype.Id))
                    {
                        var numChildren = childDocumentType.Children.Count;

                        string text = string.Empty;

                         if(DocumentSettings.Current.OrderDocumentTypesByName)
                         {
                             text = childDocumentType.Name.SingleString +
                                    ((showDocumentTypesCodeInTree.HasValue && showDocumentTypesCodeInTree.Value)
                                         ? " - " + childDocumentType.Code + ""
                                         : string.Empty);
                         }
                         else
                         {
                             text = ((showDocumentTypesCodeInTree.HasValue && showDocumentTypesCodeInTree.Value)
                                         ? "" + childDocumentType.Code + " - "
                                         : string.Empty) +
                                    childDocumentType.Name.SingleString;
                         }

                        result.Add(new
                                       {
                                           text = text,
                                           href = Url.Action("List", "DocumentTypes", new { parentId = childDocumentType.Id }),
                                           expanded = false,
                                           hasChildren = numChildren > 0,
                                           id = childDocumentType.Id,
                                           classes =
                                       string.Format("{0} {1}", "tipodoc",
                                                     childDocumentType == currenttype ? "selected" : ""),
                                           linked = !hasNotLinkedDocumentTypes || !childDocumentType.IsLocked
                                       }
                            );
                    }

                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        public ActionResult SaveTemplates(DocumentTypeFormViewModel model, string hSelectedTemplatesIds)
        {
            model.Item = LoadItem(model);
            model.SelectedTab = FormTabs.Templates;

            if (!string.IsNullOrEmpty(hSelectedTemplatesIds))
            {
                foreach (var selectedTemplateId in hSelectedTemplatesIds.Split(','))
                {
                    Guid templateId;

                    if (Guid.TryParse(selectedTemplateId, out templateId))
                    {
                        var template = TemplateService.GetTemplate(templateId);

                        if (!model.Item.FormTemplates.Contains(template))
                        {
                            model.Item.FormTemplates.Add(template);
                        }
                    }
                }

                DocumentService.SaveDocumentType(model.Item);
            }

            return RedirectToAction("ListTemplates", model);
        }


        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteTemplatesInDocumentType(string documentTypeId)
        {
            Guid documentTypeGuid;

            if (Guid.TryParse(documentTypeId, out documentTypeGuid))
            {
                var documentType = DocumentService.GetDocumentType(documentTypeGuid);

                var templatesToDelete = new List<Template>();

                templatesToDelete.BindCheckBoxList("ids_check", this.ValueProvider,
                                                   x => this.TemplateService.GetTemplate(x), this);

                foreach (var template in templatesToDelete)
                {
                    documentType.FormTemplates.Remove(template);
                }

                DocumentService.SaveDocumentType(documentType);

                TempData["success"] = this.Resource("Messages, TemplateDeleted");
            }

            return RedirectToAction("ListTemplates", new { Id = documentTypeId });
        }

        protected IList<ListAction> GetTemplateButtonActions(string documentTypeId)
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDeleteTemplatesInDocumentType", this.Resource("Core, Remove"), this.Resource("Core, RemoveTemplateAlert"),new {documentTypeId = documentTypeId})
                       };
        }

        [HttpGet]
        [RequiresPermission("View")]
        public JsonResult SearchWithName(string q)
        {
            var searchResults =
                DocumentService.FindAllDocumentTypes().ToList().Where(x => !x.IsLocked && x.Name.SingleString.RemoveAccentsAndLowercase().Contains(q.RemoveAccentsAndLowercase())).OrderBy(x => x.Name.SingleString);
            var jsonResult = searchResults.Select(results => new { id = results.Id, name = results.Name.SingleString, code = results.Code });
            return Json(jsonResult, JsonRequestBehavior.AllowGet);
        }

        public List<SelectListItem> GetListClasses()
        {
            List<SelectListItem> options = new List<SelectListItem>();
            try
            {
                
                IList<Class> listClass = DocumentService.GetClass();
                

                foreach(Class List in listClass.OrderBy("Code"))
                {
                    options.Add(new SelectListItem { Value = List.Id.ToString(), Text = List.Name.ToString()+" ("+this.Resource("Document,"+List.Mode.ToString())+")"});
                }
                return options;
            }
            catch (Exception a)
            {
                options.Add(new SelectListItem { Value = "Error", Text = a.Message.ToString() });
                return options;
            }
        }

        // Jerarquia DocumentType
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
                var documentTypeRepository = ServiceLocator.Current.GetInstance<IRepository<DocumentType>>();
                DocumentType documentType = DocumentService.GetDocumentType(id);
                TrdVersion trdVersion = trdVersionService.GetTrdVersion(documentType.TrdVersionId);
                var oldAllowEditTrd = documentType.AllowEditTrd;

                UpdateContentWithTrdVersion(documentType, trdVersion, false);

                TempData[MessageType.Success] = this.Resource("Core, AllowEditTrdUpdateChildrenOk");

                if (!TempData.ContainsKey(MessageType.Error))
                {
                    var actionName = this.Resource("core, AllowEditTrdUpdateChildren");
                    var newAllowEditTrd = $"True|{actionName}|{id}";

                    var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

                    var docTitle = documentType.Name.SingleString.ToString();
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
                        Target = documentType.GetType().FullName,
                        TargetName = docTitle,
                        TargetId = documentType.Id,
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

            return RedirectToAction("Show", "DocumentTypes", new { Id = id });
        }


        [RequiresPermission("")]
        public ActionResult DoNotAllowEditTrdUpdateChildren(Guid id)
        {
            try
            {
                var documentTypeRepository = ServiceLocator.Current.GetInstance<IRepository<DocumentType>>();
                DocumentType documentType = DocumentService.GetDocumentType(id);
                TrdVersion trdVersion = trdVersionService.GetTrdVersion(documentType.TrdVersionId);
                var oldAllowEditTrd = documentType.AllowEditTrd;

                UpdateContentWithTrdVersion(documentType, trdVersion, true);

                TempData[MessageType.Success] = this.Resource("Core, AllowEditTrdUpdateChildrenOk");

                if (!TempData.ContainsKey(MessageType.Error))
                {
                    var actionName = this.Resource("core, DoNotAllowEditTrdUpdateChildren");
                    var newAllowEditTrd = $"False|{actionName}|{id}";

                    var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

                    var docTitle = documentType.Name.SingleString.ToString();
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
                        Target = documentType.GetType().FullName,
                        TargetName = docTitle,
                        TargetId = documentType.Id,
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

            return RedirectToAction("Show", "DocumentTypes", new { Id = id });
        }

        public void UpdateContentWithTrdVersion(DocumentType docType, TrdVersion trdVersion, bool removeStartTrdVersion = false)
        {
            if (trdVersion == null)
                throw new NullReferenceException("No se puede editar la BD debido a que la versión de TRD es null");

            var actionName = removeStartTrdVersion ? this.Resource("core, DoNotAllowEditTrdUpdateChildren") : this.Resource("core, AllowEditTrdUpdateChildren");
            var trdVersionId = trdVersion.Id;
            var sufijo = $"{trdVersion.VersionLabel}.";
            var docTypeId = docType.Id;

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
                              AND Type = 'document';";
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
                              AND Type = 'document'";
                }
        

                var session = new BurrowFramework().GetSession(typeof(EntityTypeBase));
                session.CreateSQLQuery(sql)
                    .SetParameter("sufijo", sufijo)
                    .SetParameter("parentId", docTypeId)
                    .SetParameter("actionName", actionName)
                    .ExecuteUpdate();
                session.Flush();
            });


        }

    }
}
