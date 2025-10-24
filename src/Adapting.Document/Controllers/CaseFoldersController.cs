namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Portal;
    using Core.Web.Events;
    using Core.Web.Providers;
    using Network.Helpers;
    using Common.Exceptions;
    using Common.Messaging;
    using Core.Metadata;
    using Core.Tasks;
    using Core.Web.ActionResults;
    using Network.Controllers;
    using Network.Domain.Messaging;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Attributes;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Common.Culture;
    using Common.Util;
    using Core.Application;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Core.Workflow;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Network.Services.PdfGenerators;
    using Services;
    using Services.PdfGenerators;
    using System.Linq;
    using System.Net.Mime;
    using System.Text;
    using System.Threading;
    using Adapting.Common.NH;
    using Adapting.Document.Exceptions;
    using Adapting.Document.Helpers;
    using Adapting.Network.Web.Helpers;
    using NHibernate;
    using NHibernate.Criterion;
    using System.Configuration;
    using Adapting.Document.Utils;
    using Adapting.Document.Serializers;
    using System.Xml.Serialization;
    using System.Text.RegularExpressions;
    using System.Globalization;
    using Adapting.Common.Data;
    using NHibernate.Burrow;

    [Area("Document")]
    [ManagesEntity("CaseFolder")]
    public class CaseFoldersController : CommonController<CaseFolder, Guid, CaseFolderListViewModel, CaseFolderFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }

        public IFolderService FolderService { get; set; }

        public IAuditService AuditService { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        public IDocumentSettings DocumentSettings { get; set; }

        public IContentService ContentService { get; set; }

        public IUserService UserService { get; set; }

        public ISiteService SiteService { get; set; }

        public IMessagingService MessagingService { get; set; }

        public IRepositoryService RepositoryService { get; set; }
        
        public ITrdVersionService TrdVersionService { get; set; }

        [RequiresPermission("Copy")]
        public virtual ActionResult CopyToPermission()
        {
            return null;
        }

        [IsVisible]
        [RequiresPermission("New")]
        public virtual ActionResult New_Step1(CaseFolderFormViewModel model)
        {
            LoadFormModelData(model);

            // Comprobamos paremiso para crear carpeta dentro del contenido padre (tengo que tener Control Total en el padre)
            if (model.Item != null && model.Item.Parent != null && !(AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, model.Item.Parent)
                && AuthorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.User, model.Item.Parent)))
            {
                throw new AuthorizationException(this.Resource("Core, ParentTotalControlPermissionRequired"));
            }

            if (model.Item == null || model.Item.EntityType == null || (model.Item.EntityType != null && !model.IsCaseFolderTypeFixed && !model.SaveAndContinue))
            {
                model.PageInfo = new PageInfo { Title = "Paso 1", Header = "Expedientes", SubHeader = "Nuevo" };

                return View("Step1", model);
            }

            model.Item.Author = this.HttpContext.User.Identity.Name;

            model.Item.Code = DocumentService.GenerateCaseFolderCode(model.Item.EntityType, model.Item.Parent);

            model.PageInfo = new PageInfo { Title = "Paso 2", Header = "Expedientes", SubHeader = "Nuevo" };

            if (model.IsNew())
            {
                model.InitialStates = this.GetInitialCaseFolderStates(model.Item);
            }

            return View("Edit", model);
        }

        protected override void OnList(CaseFolderListViewModel model)
        {
            UpdateModel(model);

            model.ListInfo.SetDefaults("DateCreated", true);
            var url = HttpContext.Request.Url.ToString();
            var user = UserService.GetUser(HttpContext.User.Identity.Name);
            var roles = UserService.GetIdsRolesFromUser(user);

            if (model.Items == null)
            {
                model.Items = new List<CaseFolder>();
            }

            //verificar el uso del servicion FolderService.FindAllFiltered(IPrincipal principal, string permission) ya que al parecer
            //solamente es utilizado en este método. Validar si el metodo valido a utilizar es

            if (model.ExternalGuids != null && model.ExternalGuids.Count() > 0)
            {
                model.QueryItems = this.DocumentService.FindAllAllowedCaseFolders(this.User, "View", model.ExternalGuids);
            }
            else
            {

                if (url.Contains("List?includeRemoved=true"))
                {
                    if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.Admin))
                    {
                        model.QueryItems = this.DocumentService.FindAllCaseFoldersQueryOver()
                          .Where(x => x.IsRemoved);

                    }
                    else
                    {
                        AclCacheEntry aclAlias = new AclCacheEntry();
                        QueryOver<AclCacheEntry, AclCacheEntry> subquery = QueryOver.Of(() => aclAlias)
                            .WhereRestrictionOn(() => aclAlias.Role.Id).IsIn(roles)
                            .And(() => aclAlias.ViewPermission)
                            .Select(Projections.Property(() => aclAlias.Content.Id));

                        model.QueryItems = this.DocumentService.FindAllCaseFoldersQueryOver().Where(x => x.IsRemoved && x.Author == HttpContext.User.Identity.Name)
                            .WithSubquery.WhereProperty(x => x.Id).In(subquery);
                    }
                }
                else
                {

                    if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
                    {
                        model.QueryItems = this.DocumentService.FindAllCaseFoldersQueryOver();

                    }
                    else
                    {
                        AclCacheEntry aclAlias = new AclCacheEntry();
                        QueryOver<AclCacheEntry, AclCacheEntry> subquery = QueryOver.Of(() => aclAlias)
                            .WhereRestrictionOn(() => aclAlias.Role.Id).IsIn(roles)
                            .And(() => aclAlias.ViewPermission)
                            .Select(Projections.Property(() => aclAlias.Content.Id));

                        model.QueryItems = this.DocumentService.FindAllCaseFoldersQueryOver()
                            .WithSubquery.WhereProperty(x => x.Id).In(subquery);
                    }
                }

            }

            model.CanNewCaseFolder = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "CaseFolder_New" });


            if (GlobalSettings.Current.UseRecycleBin && (model.Filter == null || !model.Filter.IsActive))
            {
                model.QueryItems = model.QueryItems.Where(x => !x.IsRemoved);
            }
        }

        [RequiresPermission("View")]
        public ActionResult GetSimpleCaseFolder(string code)
        {
            object result = "";
            CaseFolder caseFolder;
            if (!string.IsNullOrEmpty(code))
            {
                caseFolder = DocumentService.GetCaseFolder(code);
                if (caseFolder != null)
                {
                    result = new { id = caseFolder.Id, code = caseFolder.Code, name = caseFolder.Name };
                }
            }

            return Json(result);
        }

        public override void ApplyFilter(CaseFolderListViewModel model)
        {
            model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
        }

        private IQueryOver<CaseFolder, CaseFolder> ApplyFilterToQueryOver(IViewFilter<CaseFolder> filter, IQueryOver<CaseFolder, CaseFolder> items)
        {
            var caseFolderFilter = filter as INhViewFilter<CaseFolder>;

            if (caseFolderFilter != null)
            {
                try
                {
                    items = caseFolderFilter.Apply(items);

                    var err = ((CaseFolderFilter)caseFolderFilter).ErrorMessage;
                    if (!err.IsNullOrEmpty()) TempData[MessageType.Error] = this.Resource(err);
                }
                catch (Exception ex)
                {
                    TempData[MessageType.Error] = this.Resource(ex.Message);
                }
            }

            return items;
        }

        public override void OrderAndPaginationItems(CaseFolderListViewModel model)
        {
            if (model.QueryItems != null)
            {
                var total = model.QueryItems.TotalCount();

                model.QueryItems = this.FolderService.OrderCaseFoldersQuery(model.QueryItems, model.ListInfo.SortColumn,
                                                                            model.ListInfo.SortAscending);

                model.PagedItems = model.QueryItems.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize, total);
            }
            else
            {
                base.OrderAndPaginationItems(model);
            }
        }

        protected override IViewFilter<CaseFolder> BindFilter()
        {
            var filter = new CaseFolderFilter();

            this.UpdateModel(filter);

            filter.AllTraslatedStates = WorkflowController.TraslateWorkflowStates(this, filter.AllStates);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        private IList<ListAction> GetDropDownActionsForContent(bool isClosed)
        {
            var listAction = new List<ListAction>();
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            if (authorizationService.CheckAccess(this.User, new[] { "Document_Move" }))
            {
                if (Adapting.Document.DocumentSettings.Current.HasCaseFolders)
                {
                    listAction.Add(new ListAction("MultipleMoveToHolder", this.Resource("Core, MoveToCaseFolder"), this.Resource("Core, MoveTo"), new { Controller = "Documents", area = "Document" }));
                }
            }
            if (authorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_Edit" }))
            {
                if (!isClosed)
                {
                    listAction.Add(new ListAction("MultipleEditDocumentType", string.Format("{0}", this.Resource("Core, ChangeDocumentTypeMultiple")), this.Resource("Core, ChangeDocumentTypeMultiple"), new { controller = "Documents", area = "Document", resetEntityTypeTargetLevel = "1" }));
                }
            }

            if (!isClosed)
            {
                listAction.Add(new ListAction("RelateBetweenDocuments", this.Resource("Document, RelateBetweenDocuments"), this.Resource("Document, AlertRelateBetweenDocuments"), new { Controller = "Documents", area = "Document" }));
            }
            if (authorizationService.CheckAccess(this.User, new[] { "Document_Move" }))
            {
                if (Adapting.Document.DocumentSettings.Current.HasCaseFolders)
                {
                    listAction.Add(new ListAction("MultipleMoveToHolderV2", this.Resource("Mover multiple a Expediente"), this.Resource("Core, MoveTo"), new { Controller = "Documents", area = "Document" }));
                }
            }

            return listAction;
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            var sessionContainer = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var listAction = new List<ListAction>();

            if (authorizationService.CheckAccess(this.HttpContext.User, new[] { "CaseFolder_New" }))
            {
                if (authorizationService.CheckAccess(this.HttpContext.User, new[] { "CaseFolder_Copy" }))
                {
                    listAction.Add(new ListAction("CopyTo", string.Format("{0}...", this.Resource("Core, CopyTo")), this.Resource("Core, CopyTo"), new { controller = "Folders", ActionToRedirect = Url.Action("List", "CaseFolders") }));
                }
            }

            if (authorizationService.CheckAccess(this.HttpContext.User, new[] { "Folder_Move" }))
            {
                listAction.Add(new ListAction("MoveTo", string.Format("{0}...", this.Resource("Core, MoveTo")), this.Resource("Core, MoveTo"), new { controller = "Folders", ActionToRedirect = Url.Action("List", "CaseFolders") }));
            }

            if (authorizationService.CheckAccess(this.HttpContext.User, new[] { "CaseFolder_Archive" }))
            {
                listAction.Add(new ListAction("MultipleArchive", this.Resource("Document, Archive"), this.Resource("Document, AlertArchive"), new { Controller = "CaseFolders" }));
                listAction.Add(new ListAction("MultipleUnarchive", this.Resource("Document, Unarchive"), this.Resource("Document, AlertUnarchive"), new { Controller = "CaseFolders" }));
            }

            if (authorizationService.CheckAccess(this.HttpContext.User, new[] { "CaseFolder_Close" }))
            {
                listAction.Add(new ListAction("MultipleClose", this.Resource("Document, Close"), this.Resource("Document, AlertClose"), new { Controller = "CaseFolders" }));
            }
            if (authorizationService.CheckAccess(this.HttpContext.User, new[] { "CaseFolder_Close" }))
            {
                listAction.Add(new ListAction("MultipleOpen", this.Resource("Document, UnClose"), this.Resource("Document, AlertClose"), new { Controller = "CaseFolders" }));
            }


            if (authorizationService.CheckAccess(this.HttpContext.User, new[] { "Permission_Edit" }))
            {
                listAction.Add(new ListAction("MultipleAssignment", this.Resource("Network, AssignPermissions"), string.Empty, new { Controller = "StaticPermissions", area = "Network" }));
            }

            if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.Admin))
            {
                listAction.Add(new ListAction("MultipleRestoreCaseFolders", this.Resource("Core, RestoreContents"), this.Resource("Core, AlertRestoreContents"), new { Controller = "CaseFolders" }));
            }
               

            if (GlobalSettings.Current.ShowGoForwardOrBacKToState)
            {
                listAction.Add(new ListAction("GoBacKToState", this.Resource("Core, BackToState"), new { Controller = "CaseFolders", area = "Document" }));
                listAction.Add(new ListAction("GoForwardToState", this.Resource("Core, GoForwardState"), new { Controller = "CaseFolders", area = "Document" }));
            }

            listAction.Add(new ListAction("Export", this.Resource("Core, ExportPdf"), new { reportFormat = ListFormat.Pdf, Controller = "CaseFolders", rel = "external" }));
            listAction.Add(new ListAction("Export", this.Resource("Core, ExportXml"), new { reportFormat = ListFormat.Xml, Controller = "CaseFolders", rel = "external" }));
            listAction.Add(new ListAction("Export", this.Resource("Core, ExportCsv"), new { reportFormat = ListFormat.Csv, Controller = "CaseFolders", rel = "external" }));

            // Acciones personalizadas
            var customActions = ViewActionRegistry.GetActions<ListAction>(typeof(Document), ViewActionLocation.ListDropDown);

            listAction.AddRange(customActions);

            var contentsCollector = sessionContainer.GetValue<ContentsCollector>(ContentsCollectorController.CollectorName);

            if (contentsCollector != null)
            {
                var targerUrl = this.HttpContext.Request.RawUrl;
                listAction.Add(new ListAction("AddContents", this.Resource("Core, AddToContentSelector"), new { Controller = "ContentsCollector", Area = "Network", TargetUrl = targerUrl }));
                listAction.Add(new ListAction("RemoveContents", this.Resource("Core, RemoveFromContentSelector"), new { Controller = "ContentsCollector", Area = "Network", TargetUrl = targerUrl }));
            }

            // Registro a evento para acciones personalizadas            
            ContentService.BeforeShowListDropDownActionsEvent(typeof(CaseFolder), new ListActionsEventArgs { Actions = listAction, Controller = this });


            return listAction;
        }

        [RequiresPermission("Edit")]
        public ActionResult MultipleRestoreCaseFolders(CaseFolderListViewModel model)
        {
            var error = false;
            foreach (var caseFolder in model.Items)
            {
                if (caseFolder.IsRemoved)
                {
                    if (AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User,
                        caseFolder))
                    {

                        string input = caseFolder.Description?.SingleString ?? "";
                        string codigoOriginal = "";

                        var match = Regex.Match(input, @" Entidad enviada a papelera de reciclaje con codificación:\s*\[(.*?)\]");
                        if (match.Success)
                        {
                            codigoOriginal = match.Groups[1].Value; // Esto será el valor dentro de los corchetes
                            input = Regex.Replace(input, @" Entidad enviada a papelera de reciclaje con codificación:\s*\[.*?\]", $"Entidad recuperada de papelera con codificación: [{codigoOriginal}]", RegexOptions.IgnoreCase).Trim();
                        }
                        var currentCulture = Thread.CurrentThread.CurrentCulture.ToString();
                        caseFolder.Description = new CultureString(currentCulture, input);
                        caseFolder.Code = codigoOriginal;
                        FolderService.Restore(caseFolder);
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

        [RequiresPermission("Archive")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleArchive(CaseFolderListViewModel model)
        {
            foreach (var caseFolder in model.Items)
            {
                FolderService.Archive(caseFolder);
            }

            TempData[MessageType.Success] = this.Resource("Document, ArchivedDocuments");

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        [RequiresPermission("Close")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleClose(CaseFolderListViewModel model)
        {
            foreach (var caseFolder in model.Items)
            {
                var validationMessage = FolderService.CloseFolderValidation(caseFolder);

                if (string.IsNullOrEmpty(validationMessage))
                {
                    FolderService.CloseFolder(caseFolder);
                }
                else
                {
                    TempData[MessageType.Error] = validationMessage;
                }
            }

            TempData[MessageType.Success] = this.Resource("Document, ClosedCaseFolders");

            return RedirectToAction("List", "CaseFolders");
        }

        [RequiresPermission("AvoidClousure")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleOpen(CaseFolderListViewModel model)
        {
            var recordPermission = AuthorizationService.CheckAccess(HttpContext.User, new[] { "FiscalClosure_FiscalClosure" });

            foreach (var caseFolder in model.Items)
            {
                if (caseFolder.IsRecord)
                {
                    if (recordPermission)
                    {
                        FolderService.RecordToFolder(caseFolder);
                    }
                    else
                    {
                        continue;
                    }
                }
                FolderService.OpenFolder(caseFolder);
            }

            TempData[MessageType.Success] = this.Resource("Document, OpenedCaseFolders");

            return RedirectToAction("List", "CaseFolders");
        }

        [RequiresPermission("Archive")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleUnarchive(CaseFolderListViewModel model)
        {
            foreach (var caseFolder in model.Items)
            {
                FolderService.UnArchive(caseFolder);
            }

            TempData[MessageType.Success] = this.Resource("Document, UnarchivedDocuments");

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        [RequiresPermission("Edit")]
        public ActionResult GoForwardToState(CaseFolderListViewModel model)
        {
            return GoToStateDirection(model, Workflow.GoForwardState);
        }

        [RequiresPermission("Edit")]
        public ActionResult GoBacKToState(CaseFolderListViewModel model)
        {
            return GoToStateDirection(model, Workflow.BackToState);
        }

        private ActionResult GoToStateDirection(CaseFolderListViewModel model, string direction)
        {
            if (direction == Workflow.GoForwardState || direction == Workflow.BackToState)
            {
                var guardsResultMessages = "";
                var transitionsFailsMessages = "";
                var successResults = 0;
                var numfailedGuardsResults = 0;
                var numfailedTransitionsResults = 0;
                var withOutTransitions = 0;
                foreach (var casefolder in model.Items)
                {
                    if (casefolder != null)
                    {
                        var result = WorkflowService.ExecuteGoForwardOrBacKToState(casefolder, direction, this.User);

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
                                transitionsFailsMessages += "- " + casefolder.Code + " - " +
                                                            result.Message.Replace("<br/><br/>", " ") + "</br>";
                                numfailedTransitionsResults++;
                            }
                        }
                    }
                    else withOutTransitions++;
                }

                var messageType =
                    (withOutTransitions > 0 || numfailedGuardsResults > 0 || numfailedTransitionsResults > 0)
                        ? MessageType.Warning
                        : MessageType.Success;
                TempData[messageType] =
                    string.Format(
                        "* Se han ejecutado correctamente {0} transiciones de {1} sobre {2} expedientes. </br>" +
                        "* Expedientes sin transiciones de {1}: {3} </br>" +
                        "* Guardas fallidas ({4}): </br> {5} " +
                        "* Transiciones ejecutadas con errores ({6}): </br> {7}", successResults,
                        Workflow.GoForwardState == direction ? "avance" : "retroceso", model.Items.Count(),
                        withOutTransitions, numfailedGuardsResults, guardsResultMessages, numfailedTransitionsResults,
                        transitionsFailsMessages);
            }
            else
            {
                //State direction doesn't exist
                TempData[MessageType.Error] = "El tipo de dirección no existe";
            }

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Export(string reportFormat)
        {
            var casefolders = new List<CaseFolder>();

            casefolders.BindCheckBoxList("Ids_Check", ValueProvider, x => DocumentService.GetCaseFolder(x), this);

            var model = new CaseFolderListViewModel
            {
                ListInfo = new ListInfo { Format = reportFormat },
                Items = casefolders
            };

            return GetListResult(model);
        }

        /// <summary>
        /// Establece las pestañas de la derecha de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListRightTabs(CaseFolderListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(CaseFolderListViewModel model)
        {
            return new List<RelatedAction>();
        }

        public static IList<RelatedAction> GetLeftTabs(Controller controller, CaseFolder caseFolder, bool showTabMetadata)
        {
            var urlBasicData = controller.Url.Action("Show", "CaseFolders", new { Id = caseFolder.Code });
            var basicDataAction = new RelatedAction(controller.Resource("Core, BasicData"), urlBasicData, string.Empty);
            var relatedActions = new List<RelatedAction> { basicDataAction };

            if (showTabMetadata)
            {
                var urlMetaData = controller.Url.Action("Show", "CaseFolders", new { Id = caseFolder.Code, selectedTab = "tabMetadata" });

                var metaDataAction = new RelatedAction(controller.Resource("Core, Metadatas"), urlMetaData, string.Empty);

                relatedActions.Add(metaDataAction);
            }

            if (GlobalSettings.Current.HasUserComments)
            {

                var numComments = caseFolder.Comments != null ? caseFolder.Comments.Count : 0;

                var urlComments = controller.Url.Action("Show", "CaseFolders", new { Id = caseFolder.Code, selectedTab = "tabComments" });

                var commentsAction = new RelatedAction(controller.Resource("Core, Comments") + " (" + numComments + ")", urlComments, string.Empty);

                relatedActions.Add(commentsAction);
            }

            return relatedActions;
        }

        protected override CaseFolder LoadItem(CaseFolderFormViewModel model)
        {
            CaseFolder caseFolder;

            if (!string.IsNullOrEmpty(model.Code) && model.Code != Guid.Empty.ToString())
            {
                caseFolder = this.DocumentService.GetCaseFolder(model.Code);
                if (caseFolder != null)
                {
                    model.Id = caseFolder.Id;
                }
            }
            else
            {
                caseFolder = this.DocumentService.GetCaseFolder(model.Id);
            }
            if (caseFolder != null)
            {
                var user = UserService.GetUser(caseFolder.Author);
                model.AuthorName = user != null ? user.FullName : "";
            }

            model.CanEditContent = AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, caseFolder);

            return caseFolder;
        }

        protected override void LoadFormModelData(CaseFolderFormViewModel model)
        {
            var allCaseFolderTypes = DocumentService.FindAllRootCaseFolderTypes();

            model.AllCaseFolderTypes = new List<EntityTypeBase>();

            foreach (var otype in allCaseFolderTypes.ToList())
            {
                model.AllCaseFolderTypes.Add(otype);
            }

            model.Cultures = GlobalSettings.Current.AvailableCultures;

            model.RootFolder = DocumentService.GetFolder(Folder.RootCode);

            if (model.IsNew())
            {
                model.InitialStates = this.GetInitialCaseFolderStates(model.Item);
            }

            model.FolderHierarchy = ((Folder)model.Item).CalculateAllParents().Reverse().ToList().ToStringList(x => x.Name, "/");
            //isCaseFolderTypeFixed
            var isCaseFolderTypeFixedRaw = ValueProvider.GetValue("isCaseFolderTypeFixed");

            if (isCaseFolderTypeFixedRaw != null)
            {
                bool isCaseFolderTypeFixed;
                bool.TryParse(isCaseFolderTypeFixedRaw.AttemptedValue, out isCaseFolderTypeFixed);
                model.IsCaseFolderTypeFixed = isCaseFolderTypeFixed;
            }
        }

        protected override void OnNew(CaseFolderFormViewModel model)
        {
            if (model.Item != null && model.Item.EntityType != null && model.Item.Parent != null)
            {
                model.Item.Code = DocumentService.GenerateCaseFolderCode(model.Item.EntityType, model.Item.Parent);
            }

            if (model.Item != null)
            {
                model.Item.Author = this.HttpContext.User.Identity.Name;

                model.Item.IsClosed = false;
            }

            if (model.Item != null && model.Item.EntityType == null)
            {
                model.ActionToRedirect = Url.Action("New_Step1",
                                                    new
                                                    {
                                                        parentId =
                                                        model.Item.Parent != null ? model.Item.Parent.Id : Guid.Empty
                                                    });
            }
        }

        protected override void OnEdit(CaseFolderFormViewModel model)
        {
            var groups = new List<RelatedActionsGroup>();

            var transitions = DocumentsController.GetWorkflowTransitions(this, model.Item);

            if (transitions != null)
            {
                groups.Add(transitions);
            }

            CreateTaskRelatedActions(this, model.Item, groups);
            this.ShowGuardMessageIfRequired(model);
        }

        protected override void OnSave(CaseFolderFormViewModel model, CaseFolder item)
        {
            bool allowedCreateCaseFolder = true;
            var rootNotCreateCaseFolderEquals = ConfigurationManager.AppSettings["NotCreateCaseFolderEquals"];
            if (rootNotCreateCaseFolderEquals != null)
            {
                if (rootNotCreateCaseFolderEquals == "1" || rootNotCreateCaseFolderEquals.ToLower() == "true")
                {
                    var caseFolderDuplicate = NotCreateCaseFolderEquals(model, item);

                    if (caseFolderDuplicate != null)
                    {
                        if (HttpContext != null && HttpContext.Request != null) // se obtiene una url acorde al abox en cual se este ejecuantdo el plugin
                        {

                            string baseUrl = HttpContext.Request.Url.Scheme + "://" + HttpContext.Request.Url.Authority +
                                             HttpContext.Request.ApplicationPath.TrimEnd('/');

                            var urlDoc = string.Format("{0}/Document/CaseFolders/Contents/{1}", baseUrl, caseFolderDuplicate.Code); // Si extiste un expediente de igual nombre se obtiene la  url de dicho expediente existente
                            var resultMessage = "No se puede crear el expediente porque es similar a  <a href='" + urlDoc + "' target='_blank'> " + caseFolderDuplicate.Name + "</a>";

                            TempData[MessageType.Error] = resultMessage;
                            allowedCreateCaseFolder = false;
                            if (model.IsQuickNew)
                            {
                                this.LoadFormModelData(model);

                                model.PageInfo = this.GetPageInfo(model);
                                model.RigthTabsActions = this.GetFormRightTabs(model);
                                model.LeftTabsActions = this.GetFormLeftTabs(model);

                                model.ActionToRedirect = Url.Action("QuickNew", "CaseFolders", new { hCaseFolderTypeId = model.Item.EntityType.Code, hFolderId = model.Item.Folder.Id, GoUrl = model.GoUrl, hDocumentToMoveId = model.DocumentToMoveId, HasChangeParent = model.HasChangeParent, isCaseFolderTypeFixed = model.IsCaseFolderTypeFixed });

                            }

                        }
                    }

                }

            }

            if (allowedCreateCaseFolder)
            {
                if (model.IsNew())
                {
                    item.Language = CoreSettings.Current.Culture;

                    // Si el usuario no ha modificado el código en el alta, volvemos a calcularlo (evitamos posibles problemas de concurrencia y ademas se llama al generador con commit = true)
                    if ((string.IsNullOrEmpty(model.GeneratedCode) || item.Code == model.GeneratedCode) || ContentService.CountContentsByCode(item.Code) > 0 || string.IsNullOrEmpty(item.Code))
                    {
                        var newCodeFound = false;
                        var count = 0;

                        while (!newCodeFound && count < 6)
                        {
                            item.Code = DocumentService.GenerateCaseFolderCode(model.Item.EntityType, model.Item.Folder, true, false);
                            newCodeFound = ContentService.CountContentsByCode(item.Code) <= 0;
                            count++;
                        }

                        //Si el código existe en Abox genera un error
                        if (!newCodeFound)
                        {
                            throw new InvalidContentCodeGenerationException("Se ha producido un problema en el código propuesto, intente guardar nuevamente.");
                        }
                    }


                }

                if (item.Parent == null)
                {
                    var rootFolder = DocumentService.GetFolder(Folder.RootCode);
                    item.Parent = rootFolder;
                }

                //Por prevensión, se quitan los espacios
                item.Code = item.Code.Replace(" ", "");

                try
                {
                    if (GlobalSettings.Current.DoNotRecalculatePermissions && model.HasChangeParent && !model.IsNew())
                    {
                        var ContentService = ServiceLocator.Current.GetInstance<IContentService>();
                        bool notRebuildPermission = true;

                        int Nchildren = ContentService.FindAllContentsQueryOver().Where(x => x.Parent == (StaticContent)item).RowCount();
                        notRebuildPermission = DocumentService.IsGreaterThanLimit(Nchildren);

                        // Si el # de hijos no supera el numero limite de config, entonces tenemos en cuenta los nietos del folder
                        if (!notRebuildPermission) notRebuildPermission = DocumentService.IsGreaterThanLimit(item.GetChildCount(true));

                        if (!notRebuildPermission)
                        {
                            // Se eliminan los permisos porque el metodo principal no lo hace (solo añade los nuevos permisos)
                            AuthorizationService.DeletePermissionCache(item);
                            AuthorizationService.DeleteHierarchie(item, false);
                        }
                        DocumentService.SaveCaseFolder(item, !notRebuildPermission);

                        // si no recalculo permisos dejamos un registro en EventLog
                        if (notRebuildPermission) AuditService.RegisterEntityAction(EventAction.NotRecalculatePermissions, HttpContext.User, item, item.Id, $"No se recalculo permisos de: {item.Name} [{item.Code}]");

                    }
                    else
                    {
                        DocumentService.SaveCaseFolder(item, model.HasChangeParent);
                    }

                    CustomFieldHelper.SaveCustomFields(item, this.Request, model.Files, this.CustomFieldService);

                    // Si hay workflow compruebo acciones a ejecutar
                    if (model.IsNew() && !string.IsNullOrEmpty(model.Item.WorkflowState))
                    {
                        var context = new WorkflowContextBase
                        {
                            Content = item,
                            User = HttpContext.User,
                            Comments = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, string.Empty)
                        };

                        var contextResult = WorkflowService.OnCreateItemWithWorkflow(item, context);

                        if (contextResult.IsSuccess && !string.IsNullOrEmpty(contextResult.Message))
                        {
                            TempData[MessageType.Success] = contextResult.Message;
                        }
                    }

                    if (string.IsNullOrEmpty(model.ActionToRedirect) && !model.SaveAndContinue)
                    {
                        var action = model.Item.Parent as CaseFolder != null ? "CaseFolderExplore" : "Explore";

                        model.ActionToRedirect = Url.Action(action, "Browser", new { Id = item.Parent != null ? item.Parent.Code : string.Empty });
                    }

                    //se almacena la imagen de la portada en la carpeta correspondiente;
                    if (!string.IsNullOrEmpty(model.ImageTempId))
                    {
                        Guid fileTempId;
                        if (Guid.TryParse(model.ImageTempId, out fileTempId))
                        {
                            var file = ContentService.GetFile(fileTempId);
                            var pathDest =
                                Path.Combine(
                                    RepositoryService.GetRepository(FileRepository.CoverCaseFolderRepository).RootPath,
                                    string.Format("{0}{1}", item.Id, Path.GetExtension(file.Name)));
                            if (System.IO.File.Exists(pathDest))
                            {
                                System.IO.File.Delete(pathDest);
                            }
                            System.IO.File.Copy(Path.Combine(RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, file.Path), pathDest);
                            ContentService.DeleteFile(file);
                        }
                    }

                    //Mover documento al expediente guardado
                    if (!model.DocumentToMoveId.IsNullOrEmpty())
                    {
                        Guid docId;
                        if (Guid.TryParse(model.DocumentToMoveId, out docId))
                        {
                            var document = DocumentService.GetDocument(docId);
                            if (document != null) DocumentService.MoveDocumentToCaseFolder(item, new List<Document> { document }, "");
                        }
                    }


                }
                catch (OperationNotPossibleException ex)
                {
                    if (ex.Type == FolderExceptionTypes.InvalidDestinationFolder.ToString())
                    {

                        TempData[(ex.MessageType != null) ? ex.MessageType.ToString() : MessageType.Error] = this.Resource("Messages, TargetParentFolderIsSubfolder",
                                                                        (item.Parent != null) ? item.Parent.Name : null, item.Name);
                        item.Parent = model.CurrentParentFolder;
                        model.ActionToRedirect = Url.Action("Edit", "Folders", new { Id = item.Id });
                    }

                    TempData[(ex.MessageType != null) ? ex.MessageType.ToString() : MessageType.Error] = ex.Message;
                    if (model.IsQuickNew)
                    {
                        this.LoadFormModelData(model);

                        model.PageInfo = this.GetPageInfo(model);
                        model.RigthTabsActions = this.GetFormRightTabs(model);
                        model.LeftTabsActions = this.GetFormLeftTabs(model);

                        model.ActionToRedirect = Url.Action("QuickNew", "CaseFolders", new { hCaseFolderTypeId = model.Item.EntityType.Code, hFolderId = model.Item.Folder.Id, GoUrl = model.GoUrl, hDocumentToMoveId = model.DocumentToMoveId, HasChangeParent = model.HasChangeParent, isCaseFolderTypeFixed = model.IsCaseFolderTypeFixed });

                    }

                }

            }

        }

        public CaseFolder NotCreateCaseFolderEquals(CaseFolderFormViewModel model, CaseFolder item)
        {
            var CaseFolder = item;
            bool isNew = false;

            if (model.IsNew())
            {
                isNew = true;
            }

            if (CaseFolder != null) // Se verifica si es un expediente
            {
                var seriedocumentalcode = CaseFolder.EntityType.Code; // Se obtiene el código de la serie Documental
                var newcasefoldertitle = CaseFolder.Title.SingleString;
                DateTime todaydate = DateTime.Now; // Se obtiene la fecha del día
                if (isNew)
                {
                    var casesfoldersexists = DocumentService.FindAllCaseFolders().Where(x => x.EntityType.Code == seriedocumentalcode && x.DateCreated > todaydate.AddDays(-30)); // Query que busca la serie Documental con respecto al código expediente además muestra los expedientes de dicha serie Documental durante los últimos 30 días

                    newcasefoldertitle = new string(newcasefoldertitle.Select(x => char.IsLetterOrDigit(x) ? x : ' ').ToArray()); // Convierte los caracteres especiales en espacios
                    string casefoldername = string.Concat(newcasefoldertitle.Where(c => !Char.IsWhiteSpace(c))); // Reduce los espacios de una cadena de texto
                    string newcasefoldername = string.Concat(Regex.Replace(casefoldername, @"(?i)[\p{L}-[ña-z]]+", m => m.Value.Normalize(NormalizationForm.FormD)).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)); //Deja que los textos solo tengan letras y numero A-Z, 0-9, elimina las tildes 
                    string definitivecasefoldername = (newcasefoldername.ToLower()); // Convierte el texto a letra minuscula

                    foreach (CaseFolder casefolder in casesfoldersexists) // se consulta si el expediente creado es igual al uno existente
                    {

                        var namecasefolder = casefolder.Title.SingleString;
                        var casefoldertitleexistreplace = casefolder.Title.SingleString;
                        casefoldertitleexistreplace = new string(casefoldertitleexistreplace.Select(x => char.IsLetterOrDigit(x) ? x : ' ').ToArray());
                        string casefoldertitleexistreplacenew = string.Concat(casefoldertitleexistreplace.Where(c => !Char.IsWhiteSpace(c)));
                        string newcasefoldertitleexistreplace = string.Concat(Regex.Replace(casefoldertitleexistreplacenew, @"(?i)[\p{L}-[ña-z]]+", m => m.Value.Normalize(NormalizationForm.FormD)).Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));
                        string definitivecasefoldertitleexistreplace = (newcasefoldertitleexistreplace.ToLower());


                        if (definitivecasefoldername.Equals(definitivecasefoldertitleexistreplace))
                        {
                            return casefolder;
                        }
                    }
                }
            }

            return null;
        }
        protected override void OnDelete(CaseFolderFormViewModel model, CaseFolder item)
        {
            try
            {
                bool control = false;
                foreach (var child in item.Contents)
                {
                    if (child.GetType() == typeof(Document) || child.GetType() == typeof(Folder) || child.GetType() == typeof(CaseFolder))
                    {
                        control = true;
                        break;
                    }
                }

                if (!control)
                {
                    //Borrar  AclCacheHierarchy relacionados al item
                    var AclCacheHierarchyRepository = ServiceLocator.Current.GetInstance<IRepository<AclCacheHierarchy>>();
                    var items = AclCacheHierarchyRepository.FindAll().Where(x => x.Parent.Id == item.Id);

                    if (items.Count() >= 1 && item.Children.Count == 0)
                    {
                        var sessionQuery = (new BurrowFramework().GetSession(typeof(AclCacheHierarchy)));

                        string hqlEntriesHierarchy = string.Format("delete from {1} where parentId = '{0}'", item.Id, typeof(AclCacheHierarchy).FullName);

                        sessionQuery.CreateQuery(hqlEntriesHierarchy).ExecuteUpdate();

                        sessionQuery.Flush();
                    }

                    model.ActionToRedirect = !string.IsNullOrEmpty(model.GoUrl) ? System.Web.HttpUtility.UrlDecode(model.GoUrl) : Url.Action(item.Parent is CaseFolder ? "CaseFolderExplore" : "Explore", "Browser", new { id = item.Parent.Id });
                    DocumentService.DeleteCaseFolder(item);
                    TempData[MessageType.Success] = this.Resource("Messages, CaseFoldersDeleted");

                }
                else { TempData[MessageType.Error] = this.Resource("Messages, NotDeletedAssociatedEntitys"); }
                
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
        }

        protected override void OnShow(CaseFolderFormViewModel model)
        {
            this.ShowGuardMessageIfRequired(model);

            // Actualizamos estadísticas
            AuditService.SaveOrUpdateStaticContentStatistic(model.Item, User.Identity.Name);
        }

        private void ShowGuardMessageIfRequired(CaseFolderFormViewModel model)
        {
            // Si el workflow esta habilitado            
            var result = this.ValueProvider.GetValue("transition");

            if (this.DocumentSettings.HasCaseFolderWorkflow && result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var transitionInfo = this.WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item, null);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    this.TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }
        }

        protected override IList<ListAction> GetFormActions(CaseFolderFormViewModel model)
        {
            var actions = new List<ListAction>();
            var PermissionsUser = AuthorizationService.GetPermissions(HttpContext.User);

            if (CheckAccess(PermissionsUser, HttpContext.User, new[] { "CaseFolder_Edit" }))
            {
                if (!model.Item.IsClosed)
                {
                    if (AuthorizationService.CheckStaticAccess("Edit", HttpContext.User, model.Item))
                    {
                        actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Code }));
                    }

                    if (AuthorizationService.CheckStaticAccess("Delete", HttpContext.User, model.Item))
                    {
                        actions.Add(new ListAction("Delete", this.Resource("Core, Delete"),
                                                   this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                    }

                    if (model.Item.IsArchived)
                    {
                        actions.Add(new ListAction("Unarchive", this.Resource("Document, Unarchive"),
                                                   new { Id = model.Item.Id }));
                    }

                    // TODO :: implementar entrada de configuración de cerrar carpetas
                    if (CheckAccess(PermissionsUser, HttpContext.User, new[] { "CaseFolder_Close" }))
                    {
                        actions.Add(new ListAction("CloseCaseFolder", this.Resource("Document, CloseCaseFolder"),
                                                   new { Id = model.Item.Id }));
                    }
                }
                else
                {
                    if (!model.Item.IsArchived &&
                        CheckAccess(PermissionsUser, HttpContext.User, new[] { "CaseFolder_Archive" }))
                    {
                        actions.Add(new ListAction("Archive", this.Resource("Document, Archive"),
                                                   this.Resource("Document, AlertArchiveFolder"),
                                                   new { Id = model.Item.Id }));
                    }
                    else
                    {
                        if (model.Item.IsArchived)
                        {
                            actions.Add(new ListAction("Unarchive", this.Resource("Document, Unarchive"),
                                                       new { Id = model.Item.Id }));
                        }
                    }
                }

                if (model.Item.IsClosed && !model.Item.IsRecord && (model.Item.Author == HttpContext.User.Identity.Name || CheckAccess(PermissionsUser, HttpContext.User, new[] { "CaseFolder_AvoidClousure" })))
                {
                    actions.Add(new ListAction("OpenCaseFolder", this.Resource("Document, AvoidClousure"), new { Id = model.Item.Id }));
                }

            }
            if (CheckAccess(PermissionsUser, HttpContext.User, new[] { "FiscalClosure_FiscalClosure" }))
            {
                if (!model.Item.IsRecord)
                {
                    actions.Add(new ListAction("ConvertToRecord", (model.Item.IsClosed) ? this.Resource("Document, CreateIndex") : this.Resource("Document, CreateIndexWithClousure"), new { Id = model.Item.Id, Controller = "Folders", area = "Document" }));
                }
                else
                {
                    actions.Add(new ListAction("AvoidRecord", this.Resource("Document, AvoidIndex"),
                                               new { Id = model.Item.Id, Controller = "Folders", area = "Document" }));
                }
            }
            if (!((CaseFolderType)model.Item.EntityType).IsStorageType && (model.Item.Documents.Any() || model.Item.CaseFolderHolders.Any()))
            {
                actions.Add(new ListAction("ViewAndEditListDocuments", this.Resource("Document, ViewAndEditListDocuments"), new { Id = model.Item.Id }));
            }
            var compressDataPath = ConfigurationManager.AppSettings["compressDataPath"];
            if (!compressDataPath.IsNullOrEmpty())
            {
                if (CheckAccess(PermissionsUser, HttpContext.User, new[] { "Compress_View" }))
                {
                    actions.Add(new ListAction("SearchFromCasefolder", this.Resource("Document, ViewCompress"), new { controller = "Compress", area = "Document", code = model.Item.Code }));
                }
            }
            return actions;
        }

        protected override ListAction GetCancelAction(CaseFolderFormViewModel model)
        {
            var actionName = model.Item.Parent is CaseFolder ? "CaseFolderExplore" : "Explore";
            return new ListAction(actionName, this.Resource("Core, BackTo", this.Resource("Document, Browser").ToLower()), new { controller = "Browser", Id = model.Item.Parent != null ? model.Item.Parent.Id : Guid.Empty });
        }

        /// <summary>
        /// Establece las pestañas de la derecha de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(CaseFolderFormViewModel model)
        {
            if (!model.IsNew())
            {
                var caseFolder = this.DocumentService.GetCaseFolder(model.Id);

                return GetCaseFolderFormRightTabs(this, caseFolder, string.Empty);
            }

            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(CaseFolderFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(CaseFolderFormViewModel model)
        {
            return GetCaseFolderCommonOperations(this, model.Item);
        }

        protected override PageInfo GetPageInfo(CaseFolderFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("Document, CaseFolder"), this.Resource("Core, New")) : this.Resource("Document, CaseFolder") + "," + model.Item.Title.SingleString,
            };
        }

        protected override bool ValidateLastUpdate(CaseFolderFormViewModel model, CaseFolder item)
        {
            if (item.DateModified > model.LastUpdate)
                return false;
            return base.ValidateLastUpdate(model, item);
        }

        /// <summary>
        /// Comprueba si el código existe en la BD y no es el del expediente que se esta editando
        /// </summary>
        /// <param name="code">Código a comprobar</param>
        /// <param name="oldCode">Código del expediente que se esta editando</param>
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

            var caseFolder = ContentService.GetContentByCode(code);

            return Json(caseFolder == null);
        }

        /// <summary>
        /// Obtiene los posibles estados iniciales de un expediente
        /// </summary>        
        private SelectList GetInitialCaseFolderStates(CaseFolder caseFolder)
        {
            var initialStates = new Dictionary<string, string>();

            foreach (var state in WorkflowService.GetAllPossibleInitialStates(caseFolder))
            {
                initialStates.Add(state.StateName, this.Resource(state.GetStateName()).SanitizeWorkflow());
            }

            return new SelectList(initialStates, "Key", "Value", caseFolder.WorkflowState);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Close")]
        public ActionResult CloseCaseFolder(CaseFolderFormViewModel model)
        {
            var caseFolder = DocumentService.GetCaseFolder(model.Id);

            var validationMessage = FolderService.CloseFolderValidation(caseFolder);

            if (string.IsNullOrEmpty(validationMessage))
            {
                FolderService.CloseFolder(caseFolder);
            }
            else
            {
                TempData[MessageType.Error] = validationMessage;
            }

            return RedirectToAction("Show", "CaseFolders", new { Id = model.Id });
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("AvoidClousure")]
        public ActionResult OpenCaseFolder(CaseFolderFormViewModel model)
        {
            var caseFolder = DocumentService.GetCaseFolder(model.Id);
          
            var trdVersion = TrdVersionService.GetTrdVersion(caseFolder.TrdVersionId);
            if (trdVersion == null) {
                TempData[MessageType.Warning] = this.Resource("Document,TrdClosed");
                return RedirectToAction("Show", "CaseFolders", new { Id = model.Id });
            }
            if (!trdVersion.IsActive)
            {
                TempData[MessageType.Warning] = this.Resource("Document,TrdClosed");
                return RedirectToAction("Show", "CaseFolders", new { Id = model.Id });
            }

            FolderService.OpenFolder(caseFolder);

            var msg = this.HttpContext.Request.QueryString["auditValue"];
            if (!string.IsNullOrEmpty(msg))
            {
                AuditService.RegisterAccionWithMotive(this.User, caseFolder, EventAction.AvoidClousure, this.Resource("Core,MsgAuditAction", this.Resource("Document, AvoidClousure"), msg));
            }

            return RedirectToAction("Show", "CaseFolders", new { Id = model.Id });
        }

        [RequiresPermission("View")]
        public virtual ActionResult ExportToPdf(string id)
        {
            if (id.IsGuid())
            {
                var caseFolder = DocumentService.GetCaseFolder(new Guid(id));

                if (caseFolder != null)
                {
                    return new PdfCaseFolderGenerator(DocumentService, caseFolder, this);
                }
            }

            // Si no se ha encontrado el documento vuelvo donde estaba
            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Archive")]
        public ActionResult Archive(CaseFolderFormViewModel model)
        {
            var caseFolder = DocumentService.GetCaseFolder(model.Id);

            FolderService.Archive(caseFolder);

            return RedirectToAction("Show", "CaseFolders", new { Id = caseFolder.Code });
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Archive")]
        public ActionResult Unarchive(CaseFolderFormViewModel model)
        {
            var caseFolder = DocumentService.GetCaseFolder(model.Id);
            var trdVersion = TrdVersionService.GetTrdVersion(caseFolder.TrdVersionId);
            if (trdVersion == null)
            {
                TempData[MessageType.Warning] = this.Resource("Document,TrdClosed");
                return RedirectToAction("Show", "CaseFolders", new { Id = model.Id });
            }
            if (!trdVersion.IsActive)
            {
                TempData[MessageType.Warning] = this.Resource("Document,TrdClosed");
                return RedirectToAction("Show", "CaseFolders", new { Id = model.Id });
            }
            FolderService.UnArchive(caseFolder);

            var msg = this.HttpContext.Request.QueryString["auditValue"];
            if (!string.IsNullOrEmpty(msg))
            {
                AuditService.RegisterAccionWithMotive(this.User, caseFolder, EventAction.AvoidArchive, this.Resource("Core,MsgAuditAction", this.Resource("Document, Unarchive"), msg));
            }

            return RedirectToAction("Show", "CaseFolders", new { Id = caseFolder.Code });
        }
        public static IList<RelatedAction> GetCaseFolderFormRightTabs(Controller controller, CaseFolder caseFolder, string selectedTab)
        {
            return GetCaseFolderFormRightTabs(controller, caseFolder, null, selectedTab);
        }
        public static IList<RelatedAction> GetCaseFolderFormRightTabs(Controller controller, CaseFolder caseFolder, CaseFolderBrowserViewModel model, string selectedTab)
        {
            var staticContent = caseFolder as StaticContent;

            var routeValues = new RouteValueDictionary();

            routeValues.Add("itemId", caseFolder.Code);
            routeValues.Add("caseFolderId", caseFolder.Code);
            routeValues.Add("Id", caseFolder.Code);

            var documentSettings = Adapting.Document.DocumentSettings.Current;

            var relatedActions = new List<RelatedAction>();
            var cfresumeSesion = controller.HttpContext.Session["cfresume_" + caseFolder.Code];
            string result, cfresume;
            if (selectedTab == "Contents" && model.SelectedFolder == null)
            {
                var count = model != null ? model.AllowedDocuments.TotalCount() : caseFolder.Documents.Count;
                result = count > 0 ? (caseFolder.CaseFolderHolders != null && !((CaseFolderType)caseFolder.EntityType).IsStorageType) ? DocumentExtensions.CaseFolderInformation(null, caseFolder).ToString() : string.Format("({0})", count) : "";
                cfresume = result.Replace("docs", "").Replace(" ", "");
                controller.HttpContext.Session.Add("cfresume_" + caseFolder.Code, cfresume);
            }
            else
            {
                cfresume = cfresumeSesion != null ? cfresumeSesion.ToString() : string.Empty;
            }

            relatedActions.Add(
                    new RelatedAction(controller.Resource("Core, Contents") + " " + cfresume, controller.Url.Action("Contents", "CaseFolders", new { Id = caseFolder.Code }), new { Class = selectedTab == DocumentTabs.Contents ? "selected" : string.Empty }, string.Empty)
                    );

            if (Adapting.Document.DocumentSettings.Current.ShowFinderTab)
            {
                var compressService = ServiceLocator.Current.GetInstance<ICompressService>();

                var findFolderInactive = compressService.FindAllFoldersCompressed().FirstOrDefault(x => x.Code == caseFolder.Code || x.AboxId == caseFolder.Id);

                var iconName = findFolderInactive != null ? "finish.png" : string.Empty;


                relatedActions.Add(
                   new RelatedAction(controller.Resource("Core, Viewfinder"),
                   controller.Url.Action("CombinedContents", "CaseFolders",
                   new { Id = caseFolder.Code }), new { Class = selectedTab == DocumentTabs.CombinedContent ? "selected" : string.Empty },
                   iconName)
                   );
            }


            if (documentSettings.HasCaseFolderRelations)
            {
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                var relations = documentService.GetRelationsQueryOver(caseFolder).List();

                var relatedCaseFolders = relations.Where(x => !x.Target.IsRemoved).Select(x => x.Target).ToList();

                var relatedTabName = relatedCaseFolders.Count > 0
                                         ? string.Format("{0} ({1})", controller.Resource("Document, Relations"), relatedCaseFolders.Count) : controller.Resource("Document, Relations");

                relatedActions.Add(
                        new RelatedAction(relatedTabName, controller.Url.Action("List", "CaseFolderRelations", routeValues), new { Class = selectedTab == DocumentTabs.Relations ? "selected" : string.Empty }, string.Empty)
                );
            }


            if (documentSettings.HasCaseFolderWorkflow && caseFolder.EntityType != null && (caseFolder.EntityType).AssociatedWorkflow != null)
            {
                var global = staticContent.GlobalDate;
                if (global != null)
                {
                    relatedActions.Add(
                    new RelatedAction(controller.Resource("Document, Workflow"), controller.Url.Action("Show", "CaseFolderWorkflow", new { Id = caseFolder.Code }), new { Class = selectedTab == DocumentTabs.Workflow ? "selected" : string.Empty }, "time.png")
                    );
                }
                else
                {
                    relatedActions.Add(
                        new RelatedAction(controller.Resource("Document, Workflow"), controller.Url.Action("Show", "CaseFolderWorkflow", new { Id = caseFolder.Code }), new { Class = selectedTab == DocumentTabs.Workflow ? "selected" : string.Empty }, string.Empty)
                        );
                }
            }

            relatedActions.Add(
                    new RelatedAction(controller.Resource("Document, History"), controller.Url.Action("Show", "CaseFolderHistory", new { Id = caseFolder.Code }), new { Class = selectedTab == DocumentTabs.History ? "selected" : string.Empty }, string.Empty)
                );

            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            if (authorizationService.CheckAccess(controller.User, new[] { "Permission_View" }))
            {
                if (caseFolder.NoInheritPermissions)
                {
                    relatedActions.Add(
                        new RelatedAction(controller.Resource("Core, StaticPermissions"), controller.Url.Action("Show", "CaseFolderPermissions", new { Id = caseFolder.Id }), new { Class = selectedTab == DocumentTabs.Permissions ? "selected" : string.Empty, Id = controller.Resource("Core, StaticPermissions") }, "NoInherit.png")
                    );
                }
                else
                {
                    relatedActions.Add(
                      new RelatedAction(controller.Resource("Core, StaticPermissions"), controller.Url.Action("Show", "CaseFolderPermissions", new { Id = caseFolder.Id }), new { Class = selectedTab == DocumentTabs.Permissions ? "selected" : string.Empty, Id = controller.Resource("Core, StaticPermissions") }, string.Empty)
                      );
                }
            }
            return relatedActions;
        }
        [RequiresPermission("View")]
        public ActionResult GetDownloadLink(string code)
        {
            return Json(CompressedSearchModule.GetDownloadLink(code, Url), JsonRequestBehavior.AllowGet);
        }
        [RequiresPermission("View")]
        public ActionResult GetDownloadLinkAnnexes(string code)
        {
            return Json(CompressedSearchModule.GetDownloadLinkAnnexes(code, Url), JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        public FileContentResult ExportToXml(Guid id)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var folder = documentService.GetFolder(id);

            if (folder != null)
            {
                var scList = new List<StaticContent> { folder };
                scList.AddRange(folder.Documents);
                scList.AddRange(folder.Folders);

                var xmlFile = new XmlResult<StaticContent>(scList, new List<string> { "FieldValues", "ActionNames", "Children", "AclEntries", "_AclEntries" }, false);

                var xmlString = xmlFile.BuildCasefolderXml();
                if (!xmlString.IsNullOrEmpty())
                {
                    byte[] bytes = new byte[xmlString.Length * sizeof(char)];
                    System.Buffer.BlockCopy(xmlString.ToCharArray(), 0, bytes, 0, bytes.Length);
                    return File(bytes, "application/xml", string.Format("{0} ({1}).xml", folder.Code, folder.Name));
                }
            }
            return null;
        }

        [RequiresPermission("View")]
        public FileContentResult ExportFoliation(Guid id, bool IsFoliationXml)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var folder = documentService.GetFolder(id);

            if (folder != null)
            {
                var scList = new List<StaticContent>();
                scList.AddRange(folder.Documents);
                var holders = DocumentService.FindAllCaseFoldeHolders().Where(x => x.CaseFolder == folder && x.IsReference);

                if (holders != null)
                {
                    scList.AddRange(holders.Select(x => x.Document));
                }

                //LoadContentsModel
                var xmlFile = new XmlResult<StaticContent>(scList.OrderBy(x => x.DateCreated), new List<string> { "AnnexesFileNames", "Author", "Class", "Comments", "DateModified", "Description", "ExpiryDateRiskInformation",
                "Files", "Folder", "GlobalDate", "HasCachedAcl", "HasRelations", "HibernateLazyInitializer", "IsActive", "IsActiveVersion", "IsArchived", "IsAssingPermission",
                "IsDocumentTypeVersionable", "IsDraft", "IsExecutePermission", "IsLabeled", "IsLocked", "IsRecord", "IsRegistered", "IsRemoved", "Keywords", "LabeledDate", "Language", "LocalDate",
                "LockedBy", "Metadata", "MetaDescription", "MetaKeyWords", "MetaTitle", "Mode", "MotiveRiskInformation", "NoInheritPermissions", "PathMainFile", "Reason", "RecordAuthor",
                "RecordFile", "Reference", "RiskLevelInformation", "Schemas", "Title", "VersionDetail", "VersionSerieId", "WorkflowId", "WorkflowName", "WorkflowState",
                "WorkflowStateDate", "Contents", "AclEntries", "_AclEntries", "ActionNames", "Children", "FieldValues", "RecordDateHashChecked" }, false);
                bool isIndexXml = false;
                var xmlString = xmlFile.BuildFoliationXml(folder.Id, folder.Code, Tools.GetDateClassification, Tools.GetIsReference, Tools.GetFileAnnxeInServer , isIndexXml, IsFoliationXml);
                if (!xmlString.IsNullOrEmpty())
                {
                    byte[] bytes = new byte[xmlString.Length * sizeof(char)];
                    System.Buffer.BlockCopy(xmlString.ToCharArray(), 0, bytes, 0, bytes.Length);
                    return File(bytes, "application/xml", string.Format("{0} ({1}).xml", folder.Code, folder.Name));
                }
            }
            return null;
        }

        [RequiresPermission("View")]
        public ActionResult SpreadSheet(Guid id)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var folder = documentService.GetCaseFolder(id);


            if (folder != null)
            {
                var scList = new List<StaticContent>();
                scList.AddRange(folder.Documents);
                var holders = DocumentService.FindAllCaseFoldeHolders().Where(x => x.CaseFolder == folder && x.IsReference);

                if (holders != null)
                {
                    scList.AddRange(holders.Select(x => x.Document));
                }

                //LoadContentsModel
                var xmlFile = new XmlResult<StaticContent>(scList.OrderBy(x => x.DateCreated), new List<string> { "AnnexesFileNames", "Author", "Class", "Comments", "DateModified", "Description", "ExpiryDateRiskInformation",
                "Files", "Folder", "GlobalDate", "HasCachedAcl", "HasRelations", "HibernateLazyInitializer", "IsActive", "IsActiveVersion", "IsArchived", "IsAssingPermission",
                "IsDocumentTypeVersionable", "IsDraft", "IsExecutePermission", "IsLabeled", "IsLocked", "IsRecord", "IsRegistered", "IsRemoved", "Keywords", "LabeledDate", "Language", "LocalDate",
                "LockedBy", "Metadata", "MetaDescription", "MetaKeyWords", "MetaTitle", "Mode", "MotiveRiskInformation", "NoInheritPermissions", "PathMainFile", "Reason", "RecordAuthor",
                "RecordFile", "Reference", "RiskLevelInformation", "Schemas", "Title", "VersionDetail", "VersionSerieId", "WorkflowId", "WorkflowName", "WorkflowState",
                "WorkflowStateDate", "Contents", "AclEntries", "_AclEntries", "ActionNames", "Children", "FieldValues", "RecordDateHashChecked" }, false);

                var xmlString = xmlFile.BuildFoliationXml(folder.Id, folder.Code, Tools.GetDateClassification, Tools.GetIsReference, Tools.GetFileAnnxeInServer);

                if (!xmlString.IsNullOrEmpty())
                {

                    XmlSerializer serializer = new XmlSerializer(typeof(XmlFoliationSerializer));
                    StringReader read = new StringReader(xmlString);
                    XmlFoliationSerializer foliation = (XmlFoliationSerializer)serializer.Deserialize(read);

                    string templateFile = Server.MapPath("~/Config/AGN/Formato_hoja_de_control_v1.xlsx");
                    string outputFile = Server.MapPath("~/Config/AGN/Formato_hoja_de_control_v1_result.xlsx");

                    var created = DocumentService.GetCaseFolderContentReportSpreadSheet(foliation, this, templateFile, outputFile, folder);

                    if (created)
                    {
                        var cd = new ContentDisposition
                        {
                            FileName = "Hoja_de_control_" + folder.Code + ".xlsx",
                            Inline = false,
                        };
                        Response.AppendHeader("Content-Disposition", cd.ToString());
                        return File(outputFile, "xml");
                    }


                    byte[] bytes = new byte[xmlString.Length * sizeof(char)];
                    System.Buffer.BlockCopy(xmlString.ToCharArray(), 0, bytes, 0, bytes.Length);
                    var newFile = File(bytes, "application/xml", string.Format("{0} ({1}).xml", folder.Code, folder.Name));

                    return newFile;
                }
            }
            return null;
        }

        [RequiresPermission("View")]
        public ActionResult ControlSheet(Guid id)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var folder = documentService.GetCaseFolder(id);


            if (folder != null)
            {
                var scList = new List<StaticContent>();

                scList.AddRange(folder.Documents);
                foreach (var subCaseFolder in folder.Children)
                {
                    scList.AddRange(subCaseFolder.Documents);
                    var holdersSubCaseFolder = DocumentService.FindAllCaseFoldeHolders().Where(x => x.CaseFolder == subCaseFolder && x.IsReference);
                    if (holdersSubCaseFolder != null)
                    {
                        scList.AddRange(holdersSubCaseFolder.Select(x => x.Document));

                    }
                }
                var holders = DocumentService.FindAllCaseFoldeHolders().Where(x => x.CaseFolder == folder && x.IsReference);
                if (holders != null)
                {
                    scList.AddRange(holders.Select(x => x.Document));

                }

                //LoadContentsModel
                var xmlFile = new XmlResult<StaticContent>(scList.OrderBy(x => x.OfficialDate), new List<string> { "AnnexesFileNames", "Author", "Class", "Comments", "DateModified", "Description", "ExpiryDateRiskInformation",
                "Files", "Folder", "GlobalDate", "HasCachedAcl", "HasRelations", "HibernateLazyInitializer", "IsActive", "IsActiveVersion", "IsArchived", "IsAssingPermission",
                "IsDocumentTypeVersionable", "IsDraft", "IsExecutePermission", "IsLabeled", "IsLocked", "IsRecord", "IsRegistered", "IsRemoved", "Keywords", "LabeledDate", "Language", "LocalDate",
                "LockedBy", "Metadata", "MetaDescription", "MetaKeyWords", "MetaTitle", "Mode", "MotiveRiskInformation", "NoInheritPermissions", "PathMainFile", "Reason", "RecordAuthor",
                "RecordFile", "Reference", "RiskLevelInformation", "Schemas", "Title", "VersionDetail", "VersionSerieId", "WorkflowId", "WorkflowName", "WorkflowState",
                "WorkflowStateDate", "Contents", "AclEntries", "_AclEntries", "ActionNames", "Children", "FieldValues", "RecordDateHashChecked" }, false);

                var xmlString = xmlFile.BuildFoliationXml(folder.Id, folder.Code, Tools.GetDateClassification, Tools.GetIsReference, Tools.GetFileAnnxeInServer);

                if (!xmlString.IsNullOrEmpty())
                {

                    XmlSerializer serializer = new XmlSerializer(typeof(XmlFoliationSerializer));
                    StringReader read = new StringReader(xmlString);
                    XmlFoliationSerializer foliation = (XmlFoliationSerializer)serializer.Deserialize(read);

                    string templateFile = Server.MapPath("~/Config/AGN/Formato_hoja_de_control.xlsx");
                    string outputFile = Server.MapPath("~/Config/AGN/Formato_hoja_de_control_result.xlsx");

                    var created = DocumentService.GetCaseFolderContentReportControlSheet(foliation, this, templateFile, outputFile, folder);
                    if (created)
                    {
                        var cd = new ContentDisposition
                        {
                            FileName = "Hoja_de_control_" + folder.Code + ".xlsx",
                            Inline = false,
                        };
                        Response.AppendHeader("Content-Disposition", cd.ToString());
                        return File(outputFile, "xml");
                    }


                    byte[] bytes = new byte[xmlString.Length * sizeof(char)];
                    System.Buffer.BlockCopy(xmlString.ToCharArray(), 0, bytes, 0, bytes.Length);
                    var newFile = File(bytes, "application/xml", string.Format("{0} ({1}).xml", folder.Code, folder.Name));

                    return newFile;
                }
            }

            return null;
        }

        [RequiresPermission("View")]
        public ActionResult GenerateStickert(Guid id, CaseFolderBrowserViewModel model)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var folder = documentService.GetCaseFolder(id);

            if (folder != null)
            {
                var scList = new List<StaticContent>();

                scList.AddRange(folder.Documents);
                foreach (var subCaseFolder in folder.Children)
                {
                    scList.AddRange(subCaseFolder.Documents);
                    var holdersSubCaseFolder = DocumentService.FindAllCaseFoldeHolders().Where(x => x.CaseFolder == subCaseFolder && x.IsReference);
                    if (holdersSubCaseFolder != null)
                    {
                        scList.AddRange(holdersSubCaseFolder.Select(x => x.Document));

                    }
                }
                var holders = DocumentService.FindAllCaseFoldeHolders().Where(x => x.CaseFolder == folder && x.IsReference);
                if (holders != null)
                {
                    scList.AddRange(holders.Select(x => x.Document));

                }

                //LoadContentsModel
                var xmlFile = new XmlResult<StaticContent>(scList.OrderBy(x => x.OfficialDate), new List<string> { "AnnexesFileNames", "Author", "Class", "Comments", "DateModified", "Description", "ExpiryDateRiskInformation",
                "Files", "Folder", "GlobalDate", "HasCachedAcl", "HasRelations", "HibernateLazyInitializer", "IsActive", "IsActiveVersion", "IsArchived", "IsAssingPermission",
                "IsDocumentTypeVersionable", "IsDraft", "IsExecutePermission", "IsLabeled", "IsLocked", "IsRecord", "IsRegistered", "IsRemoved", "Keywords", "LabeledDate", "Language", "LocalDate",
                "LockedBy", "Metadata", "MetaDescription", "MetaKeyWords", "MetaTitle", "Mode", "MotiveRiskInformation", "NoInheritPermissions", "PathMainFile", "Reason", "RecordAuthor",
                "RecordFile", "Reference", "RiskLevelInformation", "Schemas", "Title", "VersionDetail", "VersionSerieId", "WorkflowId", "WorkflowName", "WorkflowState",
                "WorkflowStateDate", "Contents", "AclEntries", "_AclEntries", "ActionNames", "Children", "FieldValues", "RecordDateHashChecked" }, false);

                var xmlString = xmlFile.BuildFoliationXml(folder.Id, folder.Code, Tools.GetDateClassification, Tools.GetIsReference, Tools.GetFileAnnxeInServer);

                if (!xmlString.IsNullOrEmpty())
                {

                    XmlSerializer serializer = new XmlSerializer(typeof(XmlFoliationSerializer));
                    StringReader read = new StringReader(xmlString);
                    XmlFoliationSerializer foliation = (XmlFoliationSerializer)serializer.Deserialize(read);

                    string templateFile = Server.MapPath("~/Config/AGN/Formato_Generate_Stickert.xlsx");
                    string outputFile = Server.MapPath("~/Config/AGN/Formato_Generate_Stickert_result.xlsx");

                    var created = DocumentService.GetGenerateStickert(templateFile, outputFile, folder, foliation);
                    if (created)
                    {
                        var cd = new ContentDisposition
                        {
                            FileName = "GenerateStickert_" + folder.Code + ".xlsx",
                            Inline = false,
                        };
                        Response.AppendHeader("Content-Disposition", cd.ToString());
                        return File(outputFile, "xml");
                    }


                    byte[] bytes = new byte[xmlString.Length * sizeof(char)];
                    System.Buffer.BlockCopy(xmlString.ToCharArray(), 0, bytes, 0, bytes.Length);
                    var newFile = File(bytes, "application/xml", string.Format("{0} ({1}).xml", folder.Code, folder.Name));

                    return newFile;
                }
            }
            return null;
        }


        /// <summary>
        /// Obtiene las acciones relacionadas comunes a mostrar en la derecha de la ficha del expediente
        /// </summary>
        public static IList<RelatedActionsGroup> GetCaseFolderCommonOperations(Controller controller, CaseFolder caseFolder)
        {
            var documentSettings = Adapting.Document.DocumentSettings.Current;
            //var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            var PermissionsUser = authorizationService.GetPermissions(controller.User);

            var groups = new List<RelatedActionsGroup>();

            if (documentSettings.HasCaseFolderWorkflow && caseFolder != null)
            {

                var transitions = DocumentsController.GetWorkflowTransitions(controller, caseFolder);

                if (transitions != null)
                {
                    groups.Add(transitions);
                }


            }

            // Acciones de tareas
            CreateTaskRelatedActions(controller, caseFolder, groups);

            var operations = new List<RelatedAction>();

            operations.Add(new RelatedAction(controller.Resource("Core, ViewContents"), controller.Url.Action("CaseFolderExplore", "Browser", new { Id = caseFolder.Id, area = "Document" }), "casefolder_small", true));

            if (!caseFolder.IsClosed && CheckAccess(PermissionsUser, controller.User, new[] { "Permission_Edit" }))
            {
                operations.Add(new RelatedAction(controller.Resource("Core, AssignPermissions"), controller.Url.Action("Step1", "StaticPermissions", new { area = "Network", staticId = caseFolder.Id }), "assign", true));
            }

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            bool haveDefaultFolder = documentService.GetDefaultFolderFromFolder(caseFolder.Parent) != null;
            if (!caseFolder.IsClosed && CheckAccess(PermissionsUser, controller.User, new[] { "CaseFolder_Edit" }) && authorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), controller.User, caseFolder))
            {
                var isParentClosed = (caseFolder.Parent != null && caseFolder.Parent.IsClosed);
                if (!isParentClosed && !caseFolder.IsClosed)
                {

                    if (GlobalSettings.Current.AllowChangeEntityTypeUp && !caseFolder.EntityType.Children.Any())
                    {
                        operations.Add(new RelatedAction(controller.Resource("Document, ChangeCaseFolderType"), controller.Url.Action("EditCaseFolderType", "CaseFolders", new { area = "Document", Id = caseFolder.Id, resetEntityTypeTargetLevel = 1 }), "doctype"));
                    }
                    else
                    {
                        operations.Add(new RelatedAction(controller.Resource("Document, ChangeCaseFolderType"), controller.Url.Action("EditCaseFolderType", "CaseFolders", new { area = "Document", Id = caseFolder.Id }), "doctype"));
                    }

                    if (CheckAccess(PermissionsUser, controller.User, new[] { "Folder_Move" }))
                    {
                        operations.Add(new RelatedAction(controller.Resource("Document, MoveTo"),
                                                    controller.Url.Action(haveDefaultFolder ? "MoveToDefault" : "MoveTo", "Folders",
                                                                            new
                                                                            {
                                                                                area = "Document",
                                                                                Id = caseFolder.Id
                                                                            }),
                                                    new { Class = "actionClass" }, "move", true));
                    }
                }
            }

            if (authorizationService.CheckAccess(controller.User, new[] { "CaseFolder_New", "CaseFolder_Copy" }, AccessCheckOperators.And))
            {
                operations.Add(new RelatedAction(controller.Resource("Document, CopyTo"), controller.Url.Action(haveDefaultFolder ? "CopyToDefault" : "CopyTo", "Folders", new { area = "Document", Id = caseFolder.Id }), new { Class = "copyActionClass" }, "copy", true));
            }

            operations.Add(new RelatedAction(controller.Resource("Document, CopyLink"), controller.Url.Action("Show", "CaseFolders", new { area = "Document", Id = caseFolder.Code }), new { Class = "linklink", onclick = "javascript:openPopupLink();return false;" }, "copylink", true));

            if (CheckAccess(PermissionsUser, controller.User, new[] { "CaseFolder_Notify" }))
            {
                operations.Add(new RelatedAction(controller.Resource("Document, Notify"), controller.Url.Action("Notify", "CaseFolders", new { area = "Document", Id = caseFolder.Code, type = "Notify" }), "notify"));
            }

            operations.Add(new RelatedAction(controller.Resource("Core, ExportPdf"), controller.Url.Action("ExportToPdf", "CaseFolders", new { area = "Document", Id = caseFolder.Id }), new { rel = "external" }, "exportpdf", true));

            if (CheckAccess(PermissionsUser, controller.User, new[] { "Tag_ToLabel" }))
            {

                if (caseFolder.IsLabeled)
                {
                    operations.Add(new RelatedAction(controller.Resource("Document, MarkNotLabeled"),
                                                   controller.Url.Action("UndoLabel", "Tags",
                                                                         new
                                                                         {
                                                                             area = "Network",
                                                                             Id = caseFolder.Code,
                                                                             entity = "caseFolder"
                                                                         }), "label"));
                }

                operations.Add(new RelatedAction(controller.Resource("Document, GenerateTag"), controller.Url.Action("CreateLabel", "Tags", new { area = "Network", Id = caseFolder.Code, entity = "caseFolder" }), "label", true));
            }

            if (CheckAccess(PermissionsUser, controller.User, new[] { "CaseFolder_Download" }))
            {
                operations.Add(new RelatedAction(controller.Resource("Document, CreateZip"), controller.Url.Action("CreateAnnexesZip", "CaseFolders", new { Id = caseFolder.Id }), new { onclick = "javascript:openPopupCreateZip();return false;" }, "zip"));
            }

            operations.Add(new RelatedAction(controller.Resource("Core, ExportXml"), controller.Url.Action("ExportToXml", "CaseFolders", new { Id = caseFolder.Id }), new { onclick = "javascript:openPopupExportToXml();return false;" }, "exportxml", "ExportToxml", true));
            operations.Add(new RelatedAction(controller.Resource("Core, ExportFoliation"), controller.Url.Action("ExportFoliation", "CaseFolders", new { area = "Document", id = caseFolder.Id, IsFoliationXml = true }), "exportxml", true));

            if (GlobalSettings.Current.ShowGenerateStikertCaseFolders)
            {
                operations.Add(new RelatedAction(controller.Resource("Core, SpreadSheet"), controller.Url.Action("ControlSheet", "CaseFolders", new { area = "Document", id = caseFolder.Id }), "exportcsv", true));
                operations.Add(new RelatedAction(controller.Resource("Core, GenerateStickert"), controller.Url.Action("GenerateStickert", "CaseFolders", new { area = "Document", id = caseFolder.Id }), "exportcsv", true));
            }
            else
            {
                operations.Add(new RelatedAction(controller.Resource("Core, SpreadSheet"), controller.Url.Action("SpreadSheet", "CaseFolders", new { area = "Document", id = caseFolder.Id }), "exportcsv", true));
            }


            // Punto de extensión para añadir nuevas acciones
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var eventArgs = new FormActionsEventArgs { Actions = operations, Controller = controller };

            contentService.BeforeShowFormRelatedActionsEvent(caseFolder, eventArgs);

            groups.Add(new RelatedActionsGroup { RelatedActions = operations, Title = controller.Resource("Document, Operations") });

            if (!caseFolder.IsClosed && CheckAccess(PermissionsUser, controller.User, new[] { "Document_Administrator" }))
            {
                var administratorOperations = new List<RelatedAction>();

                administratorOperations.Add(new RelatedAction(controller.Resource("Document, ChangeDocumentProperties"), controller.Url.Action("ChangeFolderProperties", "Folders", new { area = "Document", Id = caseFolder.Id }), "pencil"));

                groups.Add(new RelatedActionsGroup { RelatedActions = administratorOperations, Title = controller.Resource("Document, AdminOperations") });
            }

            return groups;
        }

        private static bool CheckAccess(IQueryable<Permission> PermissionsUser, System.Security.Principal.IPrincipal user, string[] permissions)
        {
            if (PermissionsUser == null)
                return false;

            if(user != null)
            {
                if (user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner))
                    return true;
            }
            
            var permissionList =
                 new PermissionCollection().AddPermissions(from p in PermissionsUser where p.Allow select p);

            var joined = (from p in permissionList select p.Key).Intersect(permissions).ToArray();

            return joined.Any();
        }

        private static void CreateTaskRelatedActions(Controller controller, CaseFolder caseFolder, List<RelatedActionsGroup> groups)
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            var PermissionsUser = authorizationService.GetPermissions(controller.User);

            if (Adapting.Document.DocumentSettings.Current.HasTasks)
            {
                var relatedActionTasks = new List<RelatedAction>();

                if (CheckAccess(PermissionsUser, controller.User, new[] { "Task_View" }))
                {
                    var taskService = ServiceLocator.Current.GetInstance<ITaskService>();

                    var isSupervisor = CheckAccess(PermissionsUser, controller.User, new[] { "Task_Supervise", "Task_SuperviseMyRoles" });

                    var tasks = taskService.FindAllTasks().Where(x => x.SourceId == caseFolder.Id && !x.IsArchived);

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
                            relatedActionTasks.Add(new RelatedAction(task.Name.SingleString, controller.Url.Action("Show", "Tasks", new { area = "Network", Id = task.Id, sourceId = caseFolder.Id, sourceCode = caseFolder.Code, sourceController = "CaseFolders", comeFrom = "caseFolder" }), task.IsCompleted ? "tasksOwn" : nameImage, alt));
                        }
                    }
                }

                // Enlace al alta de nueva tarea
                if (CheckAccess(PermissionsUser, controller.User, new[] { "Task_New" }))
                {
                    relatedActionTasks.Add(new RelatedAction(string.Format("{0} {1}", controller.Resource("Core, NewF"), controller.Resource("Core, Task")), controller.Url.Action("New", "Tasks", new { area = "Network", sourceId = caseFolder.Id, sourceCode = caseFolder.Code, sourceController = "CaseFolders", comeFrom = "caseFolder" }), "tasks"));
                }

                groups.Add(new RelatedActionsGroup { RelatedActions = relatedActionTasks, Title = controller.Resource("Core, Tasks") });
            }
        }

        protected override bool CheckCustomPermissions(CaseFolder caseFolder, ContentPermissionType permission)
        {
            if (caseFolder == null)
            {
                return false;
            }

            if (permission == ContentPermissionType.View)
            {
                return true;
            }

            // Si el expediente no esta cerrado permitimos su edición
            return !caseFolder.IsClosed;
        }

        [RequiresPermission("Download")]
        public FileResult CreateAnnexesZip(CaseFolderFormViewModel model, string filter)
        {
            model.Item = LoadItem(model);


            var codes = filter != null && filter.Equals("true")? DocumentSettings.DocumentTypesListInDownloadZip:"";

            var rootPath = FolderService.GenerateFolderWithAnnexes(model.Item, RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, codes);
            var zipPath = string.Format("{0}.zip", rootPath);
            ZipUtils.CreateDirectoryZip(rootPath, zipPath);

            if (Directory.Exists(rootPath))
            {
                Directory.Delete(rootPath, true);
            }

            var fileStreamResult = new FileStreamResult(new FileStream(zipPath, FileMode.Open), "application/zip")
            {
                FileDownloadName = string.Format("{0}", zipPath.Substring(zipPath.LastIndexOf('\\'), zipPath.Length - zipPath.LastIndexOf('\\')).Trim('\\'))
            };

            if (System.IO.File.Exists(string.Format(@"{0}\logZip.txt", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath)))
            {
                FolderService.CreateAnnexesZipLog(model.Item,
                                                  string.Format(@"{0}\logZip.txt",
                                                                RepositoryService.GetRepository(
                                                                    FileRepository.TempRepository).RootPath));
                System.IO.File.Delete(string.Format(@"{0}\logZip.txt", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath));    
            }

            return fileStreamResult;
        }

        [RequiresPermission("Download")]
        public FileResult CreateAnnexesZipByDates(CaseFolderFormViewModel model)
        {
            model.Item = LoadItem(model);
           
            var rootPath = FolderService.GenerateFolderWithAnnexesByDates(model.Item, RepositoryService.GetRepository(FileRepository.TempRepository).RootPath, model.CreateZipFromDate, model.CreateZipToDate, model.DownloadWithAnnexesPopUp);
            var zipPath = string.Format("{0}.zip", rootPath);
            ZipUtils.CreateDirectoryZip(rootPath, zipPath);

            if (Directory.Exists(rootPath))
            {
                Directory.Delete(rootPath, true);
            }

            var fileStreamResult = new FileStreamResult(new FileStream(zipPath, FileMode.Open), "application/zip")
            {
                FileDownloadName = string.Format("{0}", zipPath.Substring(zipPath.LastIndexOf('\\'), zipPath.Length - zipPath.LastIndexOf('\\')).Trim('\\'))
            };

            if (System.IO.File.Exists(string.Format(@"{0}\logZip.txt", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath)))
            {
                FolderService.CreateAnnexesZipLog(model.Item,
                    string.Format(@"{0}\logZip.txt",
                        RepositoryService.GetRepository(
                            FileRepository.TempRepository).RootPath));
                System.IO.File.Delete(string.Format(@"{0}\logZip.txt", RepositoryService.GetRepository(FileRepository.TempRepository).RootPath));
            }

            return fileStreamResult;
        }


        [RequiresPermission("Download")]
        public FileContentResult ExportToXmlByDates(CaseFolderFormViewModel model)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var folder = documentService.GetFolder(model.Id);

            if (folder != null)
            {
                var fromDate = (DateTime)model.ExportToXmlFromDate;
                var toDate = (DateTime)model.ExportToXmlToDate;
                var scList = new List<StaticContent> { folder };

                scList.AddRange(folder.Documents.Where(x=> x.DateCreated >= fromDate.ToUniversalTime() && x.DateCreated <= toDate.ToUniversalTime()).Take(GlobalSettings.Current.CaseFolderVolumeSize));
                var holders = DocumentService.FindAllCaseFoldeHolders().Where(x => x.CaseFolder == folder && x.IsReference);
                if (holders.Count() > 0)
                {
                    List<Document> documents = new List<Document>();
                    documents.AddRange(holders.Select(x => x.Document));
                    scList.AddRange(documents.Where(x => x.DateCreated >= fromDate.ToUniversalTime() && x.DateCreated <= toDate.ToUniversalTime()).Take(GlobalSettings.Current.CaseFolderVolumeSize));
                }
                scList.AddRange(folder.Folders.Where(x => x.DateCreated >= fromDate.ToUniversalTime() && x.DateCreated <= toDate.ToUniversalTime()).Take(GlobalSettings.Current.CaseFolderVolumeSize));

                var newList = scList.Take(GlobalSettings.Current.CaseFolderVolumeSize);

                var xmlFile = new XmlResult<StaticContent>(newList, new List<string> { "FieldValues", "ActionNames", "Children", "AclEntries", "_AclEntries" }, false);

                var xmlString = xmlFile.BuildCasefolderExportXml(model.ExportToXmlFromDate, model.ExportToXmlToDate);
                if (!xmlString.IsNullOrEmpty())
                {
                    byte[] bytes = new byte[xmlString.Length * sizeof(char)];
                    System.Buffer.BlockCopy(xmlString.ToCharArray(), 0, bytes, 0, bytes.Length);
                    return File(bytes, "application/xml", string.Format("{0} ({1}).xml", folder.Code, folder.Name));
                }
            }
            return null;
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ValidateAnnexesZip(CaseFolderFormViewModel model)
        {
            bool successful;
            var msgError = "";

            model.Item = LoadItem(model);

            successful = FolderService.ValidateAnnexesInFolder(model.Item, model.CreateZipFromDate, model.CreateZipToDate, 0, 0,model.DownloadWithAnnexesPopUp);

            if (!successful)
            {
                msgError = this.Resource("Messages, ReduceDateRange");
            }

            return Json(new { success = successful, error = msgError });
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupCreateZip(CaseFolderFormViewModel model)
        {
            return View("PopupCreateZip", model);
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupExportToXml(CaseFolderFormViewModel model)
        {
            return View("PopupExportToXml", model);
        }

        [RequiresPermission("Edit")]
        public ActionResult ChangeCode(Guid folderId, Guid entityTypeId)
        {
            var folder = DocumentService.GetFolder(folderId);

            var entityType = DocumentService.GetCaseFolderType(entityTypeId);

            var code = DocumentService.GenerateCaseFolderCode(entityType, folder);

            return Json(code);
        }

        [RequiresPermission("View")]
        public virtual ActionResult ExportHistoryToPdf(string id)
        {
            if (id.IsGuid())
            {
                var caseFolder = DocumentService.GetCaseFolder(new Guid(id));

                if (caseFolder != null)
                {
                    return new PdfStaticContentGenerator(AuditService, ContentService, caseFolder, this);
                }
            }

            return RedirectToAction("Show", "CaseFolders", new { Id = id, area = "Document" });
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete(FolderListViewModel model)
        {
            var message = "";
            var msgType = "";
            var error = false;

            foreach (var folder in model.Items)
            {
                var caseFolder = folder as CaseFolder;
                if (caseFolder != null && !caseFolder.IsProtected)
                {
                    foreach (var child in caseFolder.Contents)
                    {
                        if (child.GetType() == typeof(Document) || child.GetType() == typeof(Folder) || child.GetType() == typeof(CaseFolder))
                        {
                            TempData[MessageType.Error] = this.Resource("Messages, NotDeletedAssociatedEntitys");
                            return RedirectToAction("List", "CaseFolders", new { });
                        }
                    }

                    try
                    {
                        DocumentService.DeleteCaseFolder(caseFolder);
                    }
                    catch (OperationNotPossibleException ex)
                    {
                        message += ex.Message + "<br />";
                        msgType = ex.MessageType.ToString();
                        error = true;
                    }
                }
            }

            if (error)
            {
                if (string.IsNullOrEmpty(msgType))
                {
                    msgType = MessageType.Error;
                }

                TempData[msgType] = message;
            }
            else
            {
                TempData[MessageType.Success] = this.Resource("Messages, CaseFoldersDeleted");
            }

            return RedirectToAction("List", "CaseFolders", new { });
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupLink(CaseFolderFormViewModel model)
        {
            return View("PopupLink", model);
        }

        [RequiresPermission("View")]
        public ActionResult ShowPopupCaseFolderHolderSelection(CaseFolderHolderPopupViewModel model)
        {
            model.Items = DocumentService.FindAllCaseFolderHolderByDocument(model.DocumentReference).Where(x => x.IsReference);           
            return View("PopupCaseFolderHolders", model);
        }

        [RequiresPermission("Edit")]
        [HttpGet]
        public ActionResult EditCaseFolderType(CaseFolderFormViewModel model)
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

            FieldValue relatedCaseFolderTypeFieldValue = folder.GetFieldValue("relatedCaseFolderType");

            if (relatedCaseFolderTypeFieldValue != null && !string.IsNullOrEmpty(relatedCaseFolderTypeFieldValue.Value))
            {
                model.HasRelatedCaseFolderType = true;
            }

            if (!model.HasRelatedCaseFolderType)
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
                CaseFolderType caseFolderType = DocumentService.GetCaseFolderType(relatedCaseFolderTypeFieldValue.Value);
                model.EntityTypeTarget = caseFolderType;
            }

            model.PageInfo = GetChangeCaseFolderTypePageInfo(model);
            model.CanEditContent = AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, model.Item);
            return View("ChangeCaseFolderType", model);
        }

        [RequiresPermission("Edit")]
        [HttpPost]
        [ValidateInput(true)]
        public ActionResult ChangeCaseFolderType(CaseFolderFormViewModel model)
        {
            var caseFolder = LoadItem(model);

            if (caseFolder == null)
            {
                throw new ResourceNotFoundException(typeof(CaseFolder), model.Id);
            }

            model.PageInfo = GetChangeCaseFolderTypePageInfo(model);

            var result = DocumentService.ChangeCaseFolderType(caseFolder, (CaseFolderType)model.Item.EntityType, this);

            if (result.IsSuccess)
            {
                if (string.IsNullOrEmpty(result.Message))
                {
                    TempData[MessageType.Success] = this.Resource("Messages, ChangeCaseFolderTypeOK");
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

        private PageInfo GetChangeCaseFolderTypePageInfo(CaseFolderFormViewModel model)
        {
            return new PageInfo
            {
                Title = string.Format("{0} : {1}", this.Resource("Document, ChangeCaseFolderType"), model.Item.Title.SingleString)
            };
        }

        [RequiresPermission("Notify")]
        public ActionResult Notify(CaseFolderNotifyFormViewModel model)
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
            model.Subject = model.CaseFoldersToNotify.Count == 1
                           ? this.Resource("Document, CaseFolderNotificationSubject", model.CaseFoldersToNotify[0].Title.SingleString, string.Format("{0}({1})", user.Name, user.Email), orgUser)
                           : this.Resource("Document, CaseFolderNotification", string.Format("{0}({1})", user.Name, user.Email),orgUser); 
            
            model.FormAction = "SendNotification";
            model.PageInfo = new PageInfo
                {
                    Header = this.Resource("Document, CaseFolder"), 
                    SubHeader = this.Resource("Document, CaseFolder")
                };


            model.PageInfo.Title = model.CaseFoldersToNotify.Count == 1
                                 ? this.Resource("Document, CaseFolderNotify") + " " + model.CaseFoldersToNotify[0].Title.SingleString
                                 : this.Resource("Document, CaseFolderNotification", string.Format("{0}({1})", user.Name, user.Email), orgUser);

            model.CaseFolderIdsToNotify = model.CaseFoldersToNotify.ToIdList<CaseFolder, Guid>();

            return View("Notify", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("Notify")]
        public ActionResult SendNotification(CaseFolderNotifyFormViewModel model)
        {
            model.Validate(this);

            if (ModelState.IsValid && SendMail(model))
            {
                TempData[MessageType.Success] = this.Resource("Document, SuccessNotify");

                DocumentService.SaveNotificationLog(model.CaseFoldersToNotify, model.RecipientsMails,new List<UserGroup>(),model.CustomMessage );

                var user = UserService.GetUser(this.User.Identity.Name);

                DocumentService.AfterCaseFolderNotification(model.Item, model.Recipients, user);

                if (model.CaseFoldersToNotify.Count == 1)
                {
                    return RedirectToAction("Show", new RouteValueDictionary { { "Id", model.CaseFoldersToNotify[0].Code }, { "selectedTab", model.SelectedTab } });
                }

                var parent = model.CaseFoldersToNotify[0].Parent as StaticContent;

                var code = parent != null ? parent.Code : Folder.InboxCode;

                return RedirectToAction("CaseFolderExplore", "Browser", new { area = "Document", Id = code });
            }

            TempData[MessageType.Error] = !ModelState.IsValid ? this.Resource("Messages, WrongDatas") : this.Resource("Messages, SendErrorMessage");

            model.PageInfo = new PageInfo
            {
                Title = this.Resource("Document, CaseFolder") + "," + this.Resource("Document, DocumentNotify") + " " + model.Item.Title.SingleString,
                Header = this.Resource("Document, CaseFolder"),
                SubHeader = this.Resource("Document, CaseFolder")
            };

            return View("Notify", model);
        }

        private bool SendMail(IMailNotification model)
        {
            var modelNotify = model as CaseFolderNotifyFormViewModel;

            var defaultSiteView = this.SiteService.GetDefaultSiteView()
                        ?? HttpContext.Items[HttpContextKeys.SiteView] as SiteView 
                        ?? SiteViewHelpers.GetSiteViewFromUrl(this.HttpContext);

            var url = SiteViewHelpers.GetSiteViewUrl(this.HttpContext, defaultSiteView.Domain);      

            var sender = new MailAddress(GlobalSettings.Current.Client, MailSettings.Current.MailingMail);
            var isSuccess = false;

            string genericText;

            if (modelNotify.CaseFoldersToNotify.Count() == 1)
            {
                genericText = this.Resource("Document, NotifyCaseFolderMailBody", GlobalSettings.Current.Client, modelNotify.CaseFoldersToNotify[0].Title.SingleString, string.Format("{0}Document/Browser/CaseFolderExplore/{1}", url, modelNotify.CaseFoldersToNotify[0].Code));
            }
            else
            {
                var caseFoldersLinks = modelNotify.CaseFoldersToNotify.Aggregate(string.Empty, (current, caseFolder) => current + string.Format("<a href=\"{0}Document/Browser/CaseFolderExplore/{1}\">{2}</a><br />", url, caseFolder.Code, caseFolder.Title.SingleString));

                genericText = this.Resource("Document, NotifyMultipleCaseFolderMailBody", GlobalSettings.Current.Client, caseFoldersLinks);
            }

            var body = new StringBuilder();

            body.Append(string.Format("{0}<br /><br />{1}", genericText, modelNotify.CustomMessage));

            var listAddresses = model.RecipientsMails.Addresses.Select(addresse => string.Format("{0} ({1})", addresse.Name, addresse.Address)).ToList();

            body.Append(string.Format("<br /><br />Este mensaje fue enviado a: {0}", string.Join(", ", listAddresses)));


            var language = defaultSiteView.DefaultLanguage;

            var notifyMessageData = new DocumentNotificationMessage(this.HttpContext, modelNotify.Subject, body.ToString(), language);

            isSuccess = MessagingService.Send(sender, model.RecipientsMails, notifyMessageData);

            return isSuccess;
        }

        protected override ActionResult GetListResult(CaseFolderListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id", "Title", "Reference", "Reason", "AclCacheHierarchies", "CodeAndName", "Documents", "NotArchivedDocuments", "NotArchivedFolders", "NotArchivedCaseFolders", "Folders", "CaseFolders", "IsProtected", "IsClosed", "IsArchived", "Keywords", "Children", "AllChildren", "ActionNames", "NoInheritPermissions", "Contents", "Children", "FieldValues", "Comments", "Schemas", "HasCachedAcl", "AclEntries", "_AclEntries" };

                int result = model.ListInfo.PageSize - (model.ListInfo.Page - 1);
                return model.QueryItems == null ? new CsvResult(model.Items, excludedCsvProperties) : new CsvResult(model.QueryItems.Skip(model.ListInfo.Page - 1).Take(result).List<CaseFolder>(), excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                int result = model.ListInfo.PageSize - (model.ListInfo.Page - 1);
                return model.QueryItems == null ? new XmlResult<CaseFolder>(model.Items) : new XmlResult<CaseFolder>(model.QueryItems.Skip(model.ListInfo.Page - 1).Take(result).List<CaseFolder>());
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                        {
                            { "Name", this.Resource("Core, Name") },
                            { "Code", this.Resource("Core, Code") },
                            { "DateCreated", this.Resource("Core, DateCreated") },
                            { "TrdVersionId", "Version trd" }
                        };

                int result = model.ListInfo.PageSize - (model.ListInfo.Page - 1);
                return model.QueryItems == null ? new PdfResult(model.Items, "Listado de expedientes", properties) : new PdfResult(model.QueryItems.Skip(model.ListInfo.Page - 1).Take(result).List<CaseFolder>(), "Listado de expedientes", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                        {
                            { "Name", this.Resource("Core, Name") },
                            { "Code", this.Resource("Core, Code") },
                            { "DateCreated", this.Resource("Core, DateCreated") }
                        };

                int result = model.ListInfo.PageSize - (model.ListInfo.Page - 1);
                return model.QueryItems == null ? new PrintPreviewResult(model.Items, this.Resource("Document, CaseFolders"), printProperties) : new PrintPreviewResult(model.QueryItems.Skip(model.ListInfo.Page - 1).Take(result).List<CaseFolder>(), "Listado de expedientes", printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetLastUpdate(string code)
        {
            var caseFolder = DocumentService.GetCaseFolder(code);

            if (caseFolder == null)
            {
                return Json(string.Empty);
            }

            return Json(caseFolder.DateModified.Ticks.ToString());
        }

        [RequiresPermission("View")]
        public ActionResult ViewAndEditListDocuments(CaseFolderFormViewModel model)
        {
            var caseFolder = Guid.Empty.Equals(model.Id)? DocumentService.GetCaseFolder(model.Code): DocumentService.GetCaseFolder(model.Id);
            if ((caseFolder.Documents != null && caseFolder.Documents.Any()) || caseFolder.CaseFolderHolders.Any())
            {
                Document firstDocument = null;

                if (!string.IsNullOrEmpty(model.ShowMenuFilterType))
                {
                    var docType = DocumentService.GetDocumentType(model.ShowMenuFilterType);
                    if (docType != null)
                    {
                        firstDocument = DocumentService.GetDocumentsToCaseFolderOrderByExplored(caseFolder,this.User).FirstOrDefault(x => x.EntityType == docType && !x.IsRemoved);   
                    }

                }

                if (firstDocument == null)
                {
                   firstDocument = DocumentService.GetDocumentsToCaseFolderOrderByExplored(caseFolder, this.User).FirstOrDefault(x=> !x.IsRemoved);
                }

                if (firstDocument != null)
                {
                    var mainFileType = DocumentService.ShowViewAndEditButton(firstDocument);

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

                    return RedirectToAction(actionToPerfom, "Documents", new { Id = firstDocument.Code, ShowMenuOtherDocuments = true, ShowMenuFilterType = model.ShowMenuFilterType, CaseFolderId = caseFolder.Id });
                }
            }
            TempData[MessageType.Warning] = this.Resource("Document, NoDocumentsWithMainFile");
            return RedirectToAction("CaseFolderExplore", "Browser", new { Id = model.Id});
        }

        [IsVisible]
        [AcceptVerbs("GET", "POST")]
        [RequiresPermission("New")]
        public virtual ActionResult QuickNew(CaseFolderFormViewModel model)
        {
            model.PageInfo = new PageInfo
            {
                Title = this.Resource("Document, QuickNew")
            };

            var result = ValueProvider.GetValue("hCaseFolderTypeId");

            // Cargamos tipo)
            if (result != null)
            {
                model.Item.EntityType = result.AttemptedValue.IsGuid() ? DocumentService.GetCaseFolderType(new Guid(result.AttemptedValue)) : DocumentService.GetCaseFolderType(result.AttemptedValue);
            }
            else
            {
                model.Item.EntityType = DocumentService.GetCaseFolderType(CaseFolderType.RootCode);
            }

            if (model.Item.EntityType == null)
            {
                model.Item.EntityType = DocumentService.GetCaseFolderType(CaseFolderType.RootCode);
            }

            var hFolderId = ValueProvider.GetValue("hFolderId");

            if (hFolderId != null)
            {
                model.Item.Folder = hFolderId.AttemptedValue.IsGuid()
                                        ? DocumentService.GetFolder(new Guid(hFolderId.AttemptedValue))
                                        : DocumentService.GetFolder(hFolderId.AttemptedValue);
            }

            model.Item.Title = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, DocumentSettings.SuggestTittle ? model.Item.EntityType.Name.ToString() : string.Empty);

            model.IsCodeEditable = DocumentService.IsCaseFolderCodeEditable();

            if(model.IsCodeEditable)
            {
                model.Item.Code = DocumentService.GenerateCaseFolderCode(model.Item.EntityType, model.Item.Folder, false);
            }
            else
            {
                model.Item.Code = this.Resource("Messages, PendingToAssign");
            }

            LoadFormModelData(model);

            return View("QuickNew", model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("New")]
        public virtual ActionResult QuickSave(CaseFolderFormViewModel model)
        {

            if (!string.IsNullOrEmpty(model.GoUrl))
            {
                model.ActionToRedirect = System.Web.HttpUtility.UrlDecode(model.GoUrl);
            }
            return Save(model);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult OnChangeType(string entityTypeId, string folderId)
        {
            Guid guid;

            if (Guid.TryParse(entityTypeId, out guid))
            {
                var caseFolderType = DocumentService.GetCaseFolderType(guid);

                Guid folderGuid;
                var folder = Guid.TryParse(folderId, out folderGuid) ? DocumentService.GetFolder(folderGuid) : caseFolderType.DefaultFolder;

                var code = DocumentService.GenerateCaseFolderCode(caseFolderType, folder, false);
                var entityTypeName = caseFolderType.Name.ToString();

                var helper = GetNewHtmlHelper(this.ControllerContext);

                var content = new CaseFolder { Folder = folder, Code = code, EntityType = caseFolderType };

                var mandatory = helper.DrawCompulsoryMetadatasFromEntityType(caseFolderType, content);

                return Json(new { code = code, entityTypeName = entityTypeName, mandatoryMetadatas = mandatory.ToHtmlString() });
            }

            return Json(false);
        }

        [RequiresPermission("View")]
        public ActionResult DownloadCaseFolderContentReport(string caseFolderId)
        {
            var caseFolder = Guid.TryParse(caseFolderId, out var guidCaseFolder) ? DocumentService.GetCaseFolder(guidCaseFolder) : DocumentService.GetCaseFolder(caseFolderId);

            if (caseFolder != null )
            {
                string templateFile = Server.MapPath("~/Config/Report/CheckList.xlsx");
                string outputFile = Server.MapPath("~/Config/Report/CheckList_result.xlsx");

                var created = DocumentService.GetCaseFolderContentReport(caseFolder, this, templateFile, outputFile);

                if (created)
                {
                    var cd = new ContentDisposition
                    {
                        FileName = "Checklist_" + caseFolder.Code + ".xlsx",
                        Inline = false,
                    };
                    Response.AppendHeader("Content-Disposition", cd.ToString());
                    return File(outputFile, "xml");
                }

            }
            return RedirectToAction("AgnReport");
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult ContentsLite(CaseFolderFormViewModel model, string holderId = "", string page = "1", string pageSize = "100")
        {
            model.Item = this.LoadItem(model);

            if(model.Item == null)
                throw new ResourceNotFoundException(typeof(CaseFolder), model.Id);

            this.ShowGuardMessageIfRequired(model);

            ValidateRecycleBin(model.Item);

            CheckPermission(model.Item, ContentPermissionType.View);

            this.LoadFormModelData(model);

            model.CfBrowser = new CaseFolderBrowserViewModel();
            if (model.CfBrowser.GridItems == null)
            {
                model.CfBrowser.GridItems = new List<ExpectedDocumentGridItem>();
            }
            model.CfBrowser.Item = model.Item;

            #region Get Documents the CaseFolder

            var allowedDocuments = DocumentService.FindAllAllowedDocuments(this.User, ContentPermissionType.View.ToString());
            var contentIdAlias = Projections.SqlProjection("documentId as DocumentId", new[] { "DocumentId" }, new NHibernate.Type.IType[] { NHibernateUtil.Guid });

            if (int.TryParse(holderId, out int resultHolderId))
            {
                var cfhQuery = QueryOver.Of<CaseFolderHolder>().Where(x => x.CaseFolder == model.Item && x.CaseFolderElement.Id == resultHolderId).Select(contentIdAlias);

                model.CfBrowser.AllowedDocuments = allowedDocuments.Where(
                                 Restrictions.Disjunction().Add(Subqueries.WhereProperty<Document>(m => m.Id).In(cfhQuery))
                );
            }
            else if(holderId?.ToLower() == "toclasify")
            {
                if (DocumentService.FindAllCaseFolderHoldersQueryOver() is QueryOver<CaseFolderHolder, CaseFolderHolder> cfhQuery)
                {
                    try
                    {
                        var subQuery = cfhQuery.Where(x => x.CaseFolder == model.Item).Select(x => x.Document.Id);
                        allowedDocuments = allowedDocuments.Where(x => x.Parent == model.Item && x.IsRemoved == false && x.IsActiveVersion && x.IsArchived == false);
                        model.CfBrowser.AllowedDocuments = allowedDocuments.WithSubquery.WhereProperty(x => x.Id).NotIn(subQuery);
                    }
                    catch (Exception e)
                    {
                        TempData[MessageType.Error] = "Se ha presentado un problema" + e.Message;
                    }
                }
            }
            else
            {
                var docs = QueryOver.Of<Document>().Where(x => x.Parent == model.Item && x.IsRemoved == false && x.IsActiveVersion && x.IsArchived == false).Select(contentIdAlias);
                var cfhQuery = QueryOver.Of<CaseFolderHolder>().Where(x => x.CaseFolder == model.Item && x.IsReference == true).Select(contentIdAlias);

                model.CfBrowser.AllowedDocuments = allowedDocuments.Where(
                                 Restrictions.Disjunction()
                                .Add(Subqueries.WhereProperty<Document>(m => m.Id).In(docs))
                                .Add(Subqueries.WhereProperty<Document>(m => m.Id).In(cfhQuery))
                );
            }

            #endregion
			var currentFolderSelected = model.CfBrowser.SelectedFolder ?? model.Item;
            if (model.CfBrowser.AllowedDocuments != null)
            {
                if(model.ListInfo == null)
                {
                    model.ListInfo = new ListInfo { Page = int.Parse(page), PageSize = int.Parse(pageSize) };
                }
                model.PagedItems = model.CfBrowser.AllowedDocuments.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize, model.CfBrowser.AllowedDocuments.RowCount());
            }

            model.RigthTabsActions = GetCaseFolderFormRightTabs(this, model.Item, model.CfBrowser, DocumentTabs.Contents);

            var showTabMetadata = CustomFieldService.SomeSchemaAvailable(model.Item.EntityType);
            model.LeftTabsActions = GetLeftTabs(this, model.Item, showTabMetadata);

            model.ButtonActions = GetFormActions(model);
            model.CancelAction = GetCancelAction(model);

            model.RelatedActions = GetFormRelatedActions(model);
            var operationsAction = model.RelatedActions.First(x => x.Title == this.Resource("Document, Operations")).RelatedActions;
            var moveToAction = operationsAction.FirstOrDefault(x => x.LinkName == this.Resource("Document, MoveTo"));
            var copyToAction = operationsAction.FirstOrDefault(x => x.LinkName == this.Resource("Document, CopyTo"));
            if (moveToAction != null) operationsAction.Remove(moveToAction);
            if (copyToAction != null) operationsAction.Remove(copyToAction);
            model.PageInfo = this.GetPageInfo(model);
			 //Permisos
            model.CfBrowser.CanAddChildren = model.CanEditContent && AuthorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.User, model.Item);
            model.CfBrowser.CanCopyDocument = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_Copy" });
            model.CfBrowser.CanNewDocument = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_New" }) && model.CfBrowser.CanAddChildren;
            model.CfBrowser.CanEditContent = model.CanEditContent;
            model.CfBrowser.SelectedPathFolders = FolderService.CalculateAllParentFolders(model.Item);

            var firstParentFolder = model.CfBrowser.SelectedPathFolders.FirstOrDefault(x => x.EntityDiscriminator.ToLower() == "folder");

            //Ocultar botones de ALTA EXPEDIENTE/ ALTA DOCUMENTO/ ALTA CARPETA cuando los metadatos de la carpeta padre NO permiten ninguna creación #4387
            ViewData["NotPermitNewCaseFolder"] = firstParentFolder.GetFieldValue("relatedCaseFolderType")?.Value?.Contains(".STOP") ?? false;
            ViewData["NotPermitNewFolder"] = firstParentFolder.GetFieldValue("relatedSubfolderType")?.Value?.Contains(".STOP") ?? false;
            ViewData["NotPermitNewDocument"] = firstParentFolder.GetFieldValue("relatedDocumentType")?.Value?.Contains(".STOP") ?? false;

            model.CfBrowser.ButtonActions = DocumentsController.GetDocumentsButtonActions(this, currentFolderSelected.IsClosed);

            //Se valida si se quiere optener el contenido como almacenamiento tipo volúmenes 
            var isVolumes = currentFolderSelected is CaseFolder ?
                ((CaseFolderType)currentFolderSelected.EntityType).IsStorageType && GlobalSettings.Current.CaseFolderVolumeSize > 0 :
                ((CaseFolderType)model.Item.EntityType).IsStorageType && GlobalSettings.Current.CaseFolderVolumeSize > 0;

            if (isVolumes)
            {
                LoadVolumesModel(model.CfBrowser);
            }
            else
            {
                LoadContentsModel(model.CfBrowser);
            }
            LoadDocumentListInfo(model.CfBrowser);
            FillMetadataConfiguration(model.CfBrowser);

            return View(isVolumes ? "VolumesLite" : "ContentsLite", model);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult Contents(CaseFolderFormViewModel model)
        {
            model.Item = this.LoadItem(model);
             
            this.ShowGuardMessageIfRequired(model);

            ValidateRecycleBin(model.Item);
            CheckPermission(model.Item, ContentPermissionType.View);

            this.LoadFormModelData(model);

            /*CASEFOLDERBROWSER*/

            model.CfBrowser = new CaseFolderBrowserViewModel();
            if (model.CfBrowser.GridItems == null)
            {
                model.CfBrowser.GridItems = new List<ExpectedDocumentGridItem>();
            }
            model.CfBrowser.Item = model.Item;
            model.CfBrowser.DropDownActions = GetDropDownActionsForContent(model.CfBrowser.Item != null ? model.CfBrowser.Item.IsClosed : false);

            var sFolder = this.ControllerContext.HttpContext.Request.QueryString["fids"];
            Guid idFolder;
            if (!string.IsNullOrWhiteSpace(sFolder) && Guid.TryParse(sFolder, out idFolder))
            {
                model.CfBrowser.SelectedFolder = DocumentService.GetFolder(idFolder);
            }

            var currentFolderSelected = model.CfBrowser.SelectedFolder ?? model.Item;

            var allowedDocuments = FolderService.FindAllowedChildDocuments(model.CfBrowser.SelectedFolder != null ? model.CfBrowser.SelectedFolder : model.Item, this.User,
                    ContentPermissionType.View.ToString());

            var canViewArchived = HttpContext.User.IsInRole(Role.Admin) ||
                HttpContext.User.IsInRole(Role.SuperUser) ||
                HttpContext.User.IsInRole(Role.Partner) ||
                AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_ViewArchived" });
            model.CfBrowser.Filter = BindCaseFolderBrowserFilter();
            if (model.CfBrowser.Filter != null)
            {
                model.CfBrowser.Filter.Validate();
                if (canViewArchived &&
                    ModelState.IsValid && 
                    model.CfBrowser.Filter.IsActive &&
                    model.CfBrowser.Filter.IsArchived != null && 
                    model.CfBrowser.Filter.IsArchived.Value)
                {
                    model.CfBrowser.AllowedDocuments = allowedDocuments.Where(x => x.IsActiveVersion);
                    string originalPath = this.Request.RawUrl;
                    if (!originalPath.Contains("archived"))
                    {
                        this.HttpContext.RewritePath(string.Format(originalPath + "{0}archived=true", originalPath.Contains('?') ? "&" : "?"));
                    }

                }                
                else
                {
                    model.CfBrowser.AllowedDocuments = allowedDocuments.Where(x => x.IsActiveVersion && !x.IsArchived);
                }
                model.CfBrowser.Filter.CanViewArchived = canViewArchived;
            }            

            model.RigthTabsActions = GetCaseFolderFormRightTabs(this, model.Item, model.CfBrowser, DocumentTabs.Contents);
            var showTabMetadata = CustomFieldService.SomeSchemaAvailable(model.Item.EntityType);
            model.LeftTabsActions = GetLeftTabs(this, model.Item, showTabMetadata);
            model.RelatedActions = GetFormRelatedActions(model);
            var operationsAction = model.RelatedActions.First(x => x.Title == this.Resource("Document, Operations")).RelatedActions;
            var moveToAction = operationsAction.FirstOrDefault(x => x.LinkName == this.Resource("Document, MoveTo"));
            var copyToAction = operationsAction.FirstOrDefault(x => x.LinkName == this.Resource("Document, CopyTo"));
            if (moveToAction != null) operationsAction.Remove(moveToAction);
            if (copyToAction != null) operationsAction.Remove(copyToAction);
            
            model.ButtonActions = GetFormActions(model);
            model.CancelAction = GetCancelAction(model);

            model.AllCaseFolderTypes = DocumentService.FindAllFolderTypes().ToList<EntityTypeBase>();          

            //Permisos
            model.CfBrowser.CanAddChildren = model.CanEditContent && AuthorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.User, model.Item);
            model.CfBrowser.CanCopyDocument = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_Copy" });
            model.CfBrowser.CanNewDocument = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_New" }) && model.CfBrowser.CanAddChildren;
            model.CfBrowser.CanEditContent = model.CanEditContent;

            model.CfBrowser.SelectedPathFolders = FolderService.CalculateAllParentFolders(model.Item);

            var firstParentFolder = model.CfBrowser.SelectedPathFolders.FirstOrDefault(x => x.EntityDiscriminator.ToLower() == "folder");

            //Ocultar botones de ALTA EXPEDIENTE/ ALTA DOCUMENTO/ ALTA CARPETA cuando los metadatos de la carpeta padre NO permiten ninguna creación #4387
            ViewData["NotPermitNewCaseFolder"] = firstParentFolder.GetFieldValue("relatedCaseFolderType")?.Value?.Contains(".STOP") ?? false;
            ViewData["NotPermitNewFolder"] = firstParentFolder.GetFieldValue("relatedSubfolderType")?.Value?.Contains(".STOP") ?? false;
            ViewData["NotPermitNewDocument"] = firstParentFolder.GetFieldValue("relatedDocumentType")?.Value?.Contains(".STOP") ?? false;

            model.CfBrowser.ButtonActions = DocumentsController.GetDocumentsButtonActions(this, currentFolderSelected.IsClosed);

            //Se valida si se quiere optener el contenido como almacenamiento tipo volúmenes 
            var isVolumes = currentFolderSelected is CaseFolder ? 
                ((CaseFolderType)currentFolderSelected.EntityType).IsStorageType && GlobalSettings.Current.CaseFolderVolumeSize > 0 :
                ((CaseFolderType)model.Item.EntityType).IsStorageType && GlobalSettings.Current.CaseFolderVolumeSize > 0;

            if (isVolumes)
            {
                LoadVolumesModel(model.CfBrowser);
            }
            else
            { 
                LoadContentsModel(model.CfBrowser);
            }
            LoadDocumentListInfo(model.CfBrowser);
            FillMetadataConfiguration(model.CfBrowser);

            model.PageInfo = this.GetPageInfo(model);
            

            return View( isVolumes ? "Volumes" : "Contents", model);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult CombinedContents(string Code, CaseFolderFormViewModel model)
        {
            if (!string.IsNullOrEmpty(Code))
                model.Code = Code;

            var helper = GetNewHtmlHelper(this.ControllerContext);

            model.Item = this.LoadItem(model);

            this.ShowGuardMessageIfRequired(model);

            ValidateRecycleBin(model.Item);
            CheckPermission(model.Item, ContentPermissionType.View);

            this.LoadFormModelData(model);

            model.RigthTabsActions = GetCaseFolderFormRightTabs(this, model.Item, DocumentTabs.CombinedContent);
            var showTabMetadata = CustomFieldService.SomeSchemaAvailable(model.Item.EntityType);
            model.LeftTabsActions = GetLeftTabs(this, model.Item, showTabMetadata);
            model.RelatedActions = GetFormRelatedActions(model);

            model.ButtonActions = GetFormActions(model);
            model.CancelAction = GetCancelAction(model);

            var searchModel = new CompressSearchViewModel();
            searchModel.CFCode = model.Item.Code;            
            var currentDateTime = DateTime.Now;
            

            searchModel.MetadataCriterias = new List<MetadataCriteria>();
            searchModel .Author = Request.QueryString["filterStringAutor"];
            searchModel.DocCode = Request.QueryString["filterStringCode"];
            searchModel.Name = Request.QueryString["filterStringName"];
            searchModel.DocType = Request.QueryString["filterStringTypeCode"];           
            searchModel.MinDate =  Request.QueryString["minDate"];
            searchModel.MaxDate =  Request.QueryString["maxDate"]; 

            if (string.IsNullOrEmpty(searchModel.MinDate) &&
               string.IsNullOrEmpty(searchModel.MaxDate))
            {

                searchModel.MinDate = currentDateTime.AddYears(-1).ToString("dd/MM/yyyy hh:mm:ss");
                searchModel.MaxDate = currentDateTime.ToString("dd/MM/yyyy hh:mm:ss");
            }



            model.ModelCombinedContent = CompressedSearchModule.SearchDocumentsActiveAndInactiveByFolder(searchModel, helper, Url,this.User);
            var gridrealation = model.ModelCombinedContent.showGridRelations;
            model.PageInfo = this.GetPageInfo(model);

            return View("CombinedContents",model);
        }

        private void LoadDocumentListInfo(CaseFolderBrowserViewModel model)
        {
            model.DocumentsListInfo = new ListInfo();
            var request = this.ControllerContext.HttpContext.Request;

            int documentpage;
            var lastPage = 1;
            var volumeSize = GlobalSettings.Current.PageSize;

            if (GlobalSettings.Current.CaseFolderVolumeSize > 0)
            {
                volumeSize = GlobalSettings.Current.CaseFolderVolumeSize;
                decimal numPage = (decimal)model.GridItems.Count() / (decimal)volumeSize;
                lastPage = Convert.ToInt32(Math.Ceiling(numPage));
            }
            

            model.DocumentsListInfo.Page = int.TryParse(request.QueryString["documentpage"], out documentpage)
                                               ? documentpage
                                               : lastPage;

            int documentpageSize;

            model.DocumentsListInfo.PageSize = int.TryParse(request.QueryString["documentpageSize"],
                                                            out documentpageSize)
                                                   ? documentpageSize
                                                   : volumeSize;


            string documentorderBy = request.QueryString["documentorderBy"];

            if (!string.IsNullOrEmpty(documentorderBy))
            {
                var order = documentorderBy.Split(',');

                model.DocumentsListInfo.SortColumn = order[0];
                model.DocumentsListInfo.SortAscending = bool.Parse(order[1]);
            }
            else
            {
                model.DocumentsListInfo.SortColumn = "DateModified";
                model.DocumentsListInfo.SortAscending = true;
            }
        }
        private CaseFolderBrowserFilter BindCaseFolderBrowserFilter()
        {
            var filter = new CaseFolderBrowserFilter();

            UpdateModel(filter);

            return filter;
        }
        private void FillMetadataConfiguration(CaseFolderBrowserViewModel model)
        {
            // Restringir tipos de documentos
            var pFolder = model.Item.Parent;
            int sw = 0;

            while (sw == 0)
            {
                var caseFolder = pFolder as CaseFolder;

                if (caseFolder != null && caseFolder.EntityDiscriminator == "casefolder")
                {
                    pFolder = pFolder.Parent;
                }
                else
                {
                    sw = 1;
                }
            }

            var content = pFolder;

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            // Tipo documental permitido
            var documentTypeCodeFieldValue = content.GetFieldValue(BrowserViewModel.RelatedDocumentTypeFieldCode);
            if (documentTypeCodeFieldValue != null)
            {
                model.ParentFolderCurrentRelatedDocumentType = documentService.GetDocumentType(documentTypeCodeFieldValue.RawValue);
            }

            // Tipo documental permitido fijado
            var isDocumentTypeFixedFieldValue = content.GetFieldValue(BrowserViewModel.IsRelatedDocumentTypeFixedFieldCode);
            if (isDocumentTypeFixedFieldValue != null)
            {
                bool isDocumentTypeFixed;
                if (bool.TryParse(isDocumentTypeFixedFieldValue.RawValue, out isDocumentTypeFixed) && isDocumentTypeFixed)
                {
                    model.IsParentFolderCurrentRelatedDocumentTypeFixed = true;
                }
            }

            // Serie documental fijada
            var caseFolderTypeCodeFieldValue = content.GetFieldValue(BrowserViewModel.RelatedCaseFolderTypeFieldCode);
            if (caseFolderTypeCodeFieldValue != null)
            {
                model.ParentFolderCurrentRelatedCaseFolderType = documentService.GetCaseFolderType(caseFolderTypeCodeFieldValue.RawValue);
            }

            // Serie documental permitido fijado
            var isCasefolderTypeFixedFieldValue = content.GetFieldValue(BrowserViewModel.IsRelatedCaseFolderTypeFixedFieldCode);
            if (isCasefolderTypeFixedFieldValue != null)
            {
                var metadataValue = isCasefolderTypeFixedFieldValue.RawValue;
                bool isCasefolderTypeFixed;
                if ((bool.TryParse(metadataValue, out isCasefolderTypeFixed) && isCasefolderTypeFixed) || metadataValue.Equals("1"))
                {
                    model.IsParentFolderCurrentRelatedCasefolderTypeFixed = true;
                }
            }
        }

        [RequiresPermission("View")]
        public ActionResult LoadImageCaseFolder(string caseFolderId)
        {
            Guid guid = Guid.Empty;
            Guid.TryParse(caseFolderId, out guid);
            if (guid == Guid.Empty)
            {
                var cf = DocumentService.GetCaseFolder(caseFolderId);
                if (cf != null)
                {
                    caseFolderId = cf.Id.ToString();
                }
            }
            var folderPath = RepositoryService.GetRepository(FileRepository.CoverCaseFolderRepository).RootPath;
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
                return Json(string.Empty);
            }
            var directoryInfo = new DirectoryInfo(folderPath);
            var file = directoryInfo.GetFiles(caseFolderId + ".*").OrderByDescending(x=> x.LastWriteTime).First();
            if (file.Length <= 0)
            {
                return Json(string.Empty);
            }
            return File(new FileStream(file.FullName,FileMode.Open), MimeMappingStealer.GetMimeMapping(file.Name));
        }

        
        public bool ExistImageCaseFolder(string caseFolderId)
        {
            var folderPath = RepositoryService.GetRepository(FileRepository.CoverCaseFolderRepository).RootPath;
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
                return false;
            }
            var directoryInfo = new DirectoryInfo(folderPath);
            var files = directoryInfo.GetFiles(caseFolderId + ".*");
            if (files.Length <= 0)
            {
                return false;
            }
            return true;
        }

        private void LoadContentsModel(CaseFolderBrowserViewModel model)
        {
            var showOfficialDate = GlobalSettings.Current.ShowOfficialDate;

            if (model.Item != null)
            {
                var folder = model.Item.Folder;
                if (model.GridItems == null)
                {
                    model.GridItems = new List<ExpectedDocumentGridItem>();
                }

                if (model.CaseFoldersDocumentTypesHolders == null)
                {
                    model.CaseFoldersDocumentTypesHolders = new Dictionary<Guid, string>();
                }

                var related = DocumentService.GetRelatedDocuments(model.SelectedDocument);

                if (model.SelectedFolder == null || model.SelectedFolder is CaseFolder)
                {

                    var caseFolderType = model.SelectedFolder != null
                        ? model.SelectedFolder.EntityType as CaseFolderType ?? model.Item.EntityType as CaseFolderType
                        : model.Item.EntityType as CaseFolderType;

                    foreach (var elem in caseFolderType.CaseFolderElements.OrderBy(x => x.Position))
                    {
                        var holders = model.SelectedFolder != null
                            ? model.SelectedFolder is CaseFolder
                                ? ((CaseFolder)model.SelectedFolder).CaseFolderHolders
                                : null
                            : model.Item.CaseFolderHolders;


                        if (holders != null && holders.Any(x => x.CaseFolderElement == elem))
                        {
                            foreach (var hol in holders.Where(x => x.CaseFolderElement == elem && !x.IsRemove))
                            {
                                if (hol.Document != null)
                                {
                                    //Solo se añade el documento esperado en el grid, si usuario tiene permiso de ver el documento que contiene el documento esperado
                                    if (AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(),
                                        this.User, hol.Document))
                                    {
                                        model.GridItems.Add(new ExpectedDocumentGridItem { Holder = hol, IsFirstChild = model.SelectedFolder == null });
                                    }
                                }

                                if (model.CanChangeDocumentTypeOnHolder &&
                                    !model.CaseFoldersDocumentTypesHolders.ContainsKey(
                                        hol.CaseFolderElement.DocumentType.Id))
                                {
                                    model.CaseFoldersDocumentTypesHolders.Add(hol.CaseFolderElement.DocumentType.Id,
                                        string.Format("{0} - {1}", hol.CaseFolderElement.DocumentType.Code,
                                            hol.CaseFolderElement.DocumentType.Name.SingleString));
                                }
                            }

                            if (caseFolderType.CaseFolderElements.First(x => x == elem).Cardinality == 0 || holders.Where(x => x.CaseFolderElement == elem).Count() <
                                caseFolderType.CaseFolderElements.First(x => x == elem).Cardinality)
                            {
                                if (elem.Mandatory)
                                {
                                    var HolderCount = holders.Where(x => x.CaseFolderElement == elem).Count();

                                    for (int i = 0; i < elem.Cardinality - HolderCount; i++)
                                    {
                                        SetHolders(model, elem);
                                    }
                                }
                                else
                                {
                                    SetHolders(model, elem);
                                }
                            }
                        }
                        else
                        {
                            if (elem.Mandatory)
                            {
                                for (int i = 0; i < elem.Cardinality; i++)
                                {
                                    SetHolders(model, elem);
                                }
                            }
                            else
                            {
                                SetHolders(model, elem);
                            }                           
                        }
                    }
                }

                if (model.SelectedFolder != null)
                {
                    var alldocs = model.AllowedDocuments;

                    IQueryOver<Document, Document> result1 = alldocs;

                    if (model.SelectedFolder is CaseFolder)
                    {

                        if (DocumentService.FindAllCaseFolderHoldersQueryOver() is QueryOver<CaseFolderHolder, CaseFolderHolder> cfhQuery)
                        {
                            try
                            {
                                var subQuery = cfhQuery.Where(x => x.CaseFolder == model.SelectedFolder).Select(x => x.Document.Id);
                                result1 = alldocs.WithSubquery.WhereProperty(x => x.Id).NotIn(subQuery);
                            }
                            catch (Exception)
                            {
                                //Obtenemos los docmentos que estan dentro de un hueco para excluirlos
                                var filledexpecteddocs1 = ((CaseFolder)model.SelectedFolder).CaseFolderHolders.Where(x => x.IsFilled).Select(x => x.Document);
                                result1 = alldocs.WhereRestrictionOn(x => x.Id).Not.IsIn(filledexpecteddocs1.Select(x => x.Id).ToArray());
                            }
                        }
                        else
                        {
                            //Obtenemos los docmentos que estan dentro de un hueco para excluirlos
                            var filledexpecteddocs1 = ((CaseFolder)model.SelectedFolder).CaseFolderHolders.Where(x => x.IsFilled).Select(x => x.Document);
                            result1 = alldocs.WhereRestrictionOn(x => x.Id).Not.IsIn(filledexpecteddocs1.Select(x => x.Id).ToArray());
                        }

                    }

                    foreach (var doc in result1.List())
                    {
                        model.GridItems.Add(new ExpectedDocumentGridItem {Document = doc, IsFirstChild = false});
                    }

                    foreach (var cfholder in model.Item.CaseFolderHolders)
                    {
                        if (cfholder.Document != null)
                        {
                            //Solo se añade el documento esperado en el grid, si usuario tiene permiso de ver el documento que contiene el documento esperado
                            if (AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(),
                                this.User, cfholder.Document))
                            {
                                model.GridItems.Add(new ExpectedDocumentGridItem { Holder = cfholder, Document = cfholder.Document});
                            }
                        }
                    }

                }
                else
                {
                    // Filtramos solo por los documentos que son una versión activa     
                    
                    var activedocs = model.AllowedDocuments;

                    //Excluimos los documentos que ya están en un hueco.
                    IQueryOver<Document, Document> result;

                    if (DocumentService.FindAllCaseFolderHoldersQueryOver() is QueryOver<CaseFolderHolder, CaseFolderHolder> cfhQuery)
                    {
                        try
                        {
                            var subQuery = cfhQuery.Where(x => x.CaseFolder == model.Item).Select(x => x.Document.Id);
                            result = activedocs.WithSubquery.WhereProperty(x => x.Id).NotIn(subQuery);
                        }
                        catch (Exception)
                        {
                            //Obtenemos los docmentos que estan dentro de un hueco para excluirlos
                            var filledexpecteddocs = model.Item.CaseFolderHolders.Where(x => x.IsFilled).Select(x => x.Document);
                            result = activedocs.WhereRestrictionOn(x => x.Id).Not.IsIn(filledexpecteddocs.Select(x => x.Id).ToArray());
                        }
                    }
                    else
                    {
                        //Obtenemos los docmentos que estan dentro de un hueco para excluirlos
                        var filledexpecteddocs = model.Item.CaseFolderHolders.Where(x => x.IsFilled).Select(x => x.Document);
                        result = activedocs.WhereRestrictionOn(x => x.Id).Not.IsIn(filledexpecteddocs.Select(x => x.Id).ToArray());
                    }


                    

                    foreach (var document in result.List())
                    {
                        if (!(document == model.SelectedDocument || related.Contains(document)))
                        {
                            var doc = DocumentService.GetDocument(document.Id);
                            if (document.OfficialDate == null)
                            {
                                document.OfficialDate = doc.OfficialDate;

                            }
                            document.FieldValues = doc.FieldValues;
                            model.GridItems.Add(new ExpectedDocumentGridItem {Document = document});

                        }
                    }
                }

                if (Adapting.Document.DocumentSettings.Current.OrderHoldersListToCreateDocumentDate)
                {
                    IEnumerable<ExpectedDocumentGridItem> documents = null;

                    if (DocumentSettings.OrderOfficialDate && showOfficialDate)
                    {
                        documents = model.GridItems.Where(x => x.Document != null).OrderBy(x => x.Document.OfficialDate);
                    }
                    else
                    {
                        documents = model.GridItems.Where(x => x.Document != null).OrderBy(x => x.Document.DateCreated);
                    }
                    
                    var holders = model.GridItems.Where(x => x.Document == null).OrderBy(x => x.Holder.CaseFolderElement.Position);


                    if (model.SelectedFolder != null ?
                    model.SelectedFolder.EntityType is CaseFolderType && !((CaseFolderType)model.SelectedFolder.EntityType).AreHoldersBeforeDocuments :
                    !((CaseFolderType)model.Item.EntityType).AreHoldersBeforeDocuments)
                    {
                        model.GridItems = documents.Union(holders).ToList();
                    }
                    else
                    {                        
                        model.GridItems = holders.Union(documents).ToList();
                    }
                }               

                //Se quitan los documentos en papelera
                if (GlobalSettings.Current.UseRecycleBin)
                {
                    model.GridItems = model.GridItems.Where(x => x.Document == null || !x.Document.IsRemoved).ToList();
                }

            }
        }

        private void LoadVolumesModel(CaseFolderBrowserViewModel model)
        {
            if (model.Item != null)
            {
                if (model.GridItems == null)
                {
                    model.GridItems = new List<ExpectedDocumentGridItem>();
                }

                var related = DocumentService.GetRelatedDocuments(model.SelectedDocument);

                if (model.GridCaseFolderElements == null)
                {
                    model.GridCaseFolderElements = new List<ExpectedDocumentGridItem>();
                }


                var caseFolderType = model.SelectedFolder != null
                    ? model.SelectedFolder.EntityType as CaseFolderType ?? model.Item.EntityType as CaseFolderType
                    : model.Item.EntityType as CaseFolderType;

                foreach (var elem in caseFolderType.CaseFolderElements.OrderBy(x => x.Position))
                {                 
                    var csHolder = new CaseFolderHolder
                    {
                        Document = null,
                        CaseFolder = model.SelectedFolder != null ? model.SelectedFolder as CaseFolder ?? model.Item as CaseFolder : model.Item as CaseFolder,
                        CaseFolderElement = elem,
                        IsReference = false,
                        IsLabeled = false
                    };
                    model.GridCaseFolderElements.Add(new ExpectedDocumentGridItem { Holder = csHolder, IsFirstChild = model.SelectedFolder == null, HideRoles = elem.HideRoles });
                    
                }

                var docs = model.AllowedDocuments.List().OrderBy(x => x.DateCreated);

                foreach (var document in docs)
                {
                    if (!(document == model.SelectedDocument || related.Contains(document)))
                    {
                        var doc = DocumentService.GetDocument(document.Id);
                        document.FieldValues = doc.FieldValues; 
                        model.GridItems.Add(new ExpectedDocumentGridItem { Document = document });

                    }
                }

                if (GlobalSettings.Current.UseRecycleBin)
                {
                    model.GridItems = model.GridItems.Where(x => x.Document == null || !x.Document.IsRemoved).ToList();
                }
            }
        }

        private void SetHolders(CaseFolderBrowserViewModel model, CaseFolderElement elem)
        {
            var csHolder = new CaseFolderHolder
            {
                Document = null,
                CaseFolder = (CaseFolder)model.SelectedFolder ?? model.Item,
                CaseFolderElement = elem,
                IsReference = false,
                IsLabeled = false
            };

            model.GridItems.Add(new ExpectedDocumentGridItem { Holder = csHolder, IsFirstChild = model.SelectedFolder == null, HideRoles = elem.HideRoles });

            if (model.CanChangeDocumentTypeOnHolder && !model.CaseFoldersDocumentTypesHolders.ContainsKey(csHolder.CaseFolderElement.DocumentType.Id))
            {
                model.CaseFoldersDocumentTypesHolders.Add(csHolder.CaseFolderElement.DocumentType.Id, string.Format("{0} - {1}", csHolder.CaseFolderElement.DocumentType.Code, csHolder.CaseFolderElement.DocumentType.Name.SingleString));
            }
        }
        [RequiresPermission("")]
        public ActionResult ButtonActionRightClickForSubCaseFolder(string CaseFolderId, string Option, string Name)
        {
            if (!CaseFolderId.IsNullOrEmpty())
            {
                try
                {
                    CaseFolder caseFolder= DocumentService.GetCaseFolder(new Guid(CaseFolderId));

                    if (caseFolder != null)
                    {
                        switch (Option)
                        {
                            case "Borrar":
                                try
                                {
                                    DocumentService.DeleteCaseFolder(caseFolder);
                                    TempData[MessageType.Success] = "Se ha eliminado correctamente";
                                    return Json("True");
                                }
                                catch (Exception e)
                                {
                                    TempData[MessageType.Error] = e.Message;
                                    return Json("False");
                                }
                            case "Editar":
                                try
                                {
                                    if (!Name.IsNullOrEmpty())
                                    {
                                        if (Name == caseFolder.Title.ToString())
                                        {
                                            TempData[MessageType.Error] = "Debe asignar un nombre diferente";
                                            return Json("False");
                                        }
                                        else
                                        {
                                            caseFolder.Title = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, Name);
                                            DocumentService.UpdateFolder(caseFolder);
                                            TempData[MessageType.Success] = "Se ha modificado correctamente";
                                            return Json("True");
                                        }
                                    }
                                    else
                                    {
                                        TempData[MessageType.Error] = "El campo no puede estar vacio";
                                        return Json("False");
                                    }
                                }
                                catch (Exception e)
                                {
                                    TempData[MessageType.Error] = e.Message;
                                    return Json("False");
                                }
                            case "Cerrar":
                                try
                                {
                                    FolderService.CloseFolder(caseFolder);
                                    TempData[MessageType.Success] = "Se ha cerrado correctamente";
                                    return Json("True");
                                }
                                catch (Exception e)
                                {
                                    TempData[MessageType.Error] = e.Message;
                                    return Json("False");
                                }
                            case "Anular Cierre":
                                try
                                {
                                    FolderService.OpenFolder(caseFolder);
                                    TempData[MessageType.Success] = "Se ha anulado el cierre ";
                                    return Json("True");
                                }
                                catch (Exception e)
                                {
                                    TempData[MessageType.Error] = e.Message;
                                    return Json("False");
                                }
                            case "Archivar":
                                try
                                {
                                    FolderService.Archive(caseFolder);
                                    TempData[MessageType.Success] = "Se ha archivado correctamente";
                                    return Json("True");
                                }
                                catch (Exception e)
                                {
                                    TempData[MessageType.Error] = e.Message;
                                    return Json("False");
                                }
                            case "Anular Archivo":
                                try
                                {
                                    FolderService.UnArchive(caseFolder);
                                    TempData[MessageType.Success] = "Se ha anulado correctamnete";
                                    return Json("True");
                                }
                                catch (Exception e)
                                {
                                    TempData[MessageType.Error] = e.Message;
                                    return Json("False");
                                }
                            default:
                                TempData[MessageType.Error] = "Se ha presentado un problema al ejecutar la accion";
                                return Json("False");
                        }
                    }
                    else
                    {
                        Folder folder = DocumentService.GetFolder(new Guid(CaseFolderId));
                        switch (Option)
                        {
                            case "Borrar":
                                try
                                {
                                    DocumentService.DeleteFolder(folder);
                                    TempData[MessageType.Success] = "Se ha eliminado correctamente";
                                    return Json("True");
                                }
                                catch (Exception e)
                                {
                                    TempData[MessageType.Error] = e.Message;
                                    return Json("False");
                                }
                            case "Editar":
                                try
                                {
                                    if (!Name.IsNullOrEmpty())
                                    {
                                        if (Name == folder.Title.ToString())
                                        {
                                            TempData[MessageType.Error] = "Debe asignar un nombre diferente";
                                            return Json("False");
                                        }
                                        else
                                        {
                                            folder.Title = new CultureString(Thread.CurrentThread.CurrentUICulture.Name, Name);
                                            DocumentService.UpdateFolder(folder);
                                            TempData[MessageType.Success] = "Se ha modificado correctamente";
                                            return Json("True");
                                        }
                                    }
                                    else
                                    {
                                        TempData[MessageType.Error] = "El campo no puede estar vacio";
                                        return Json("False");
                                    }
                                }
                                catch (Exception e)
                                {
                                    TempData[MessageType.Error] = e.Message;
                                    return Json("False");
                                }
                            case "Cerrar":
                                try
                                {
                                    FolderService.CloseFolder(folder);
                                    TempData[MessageType.Success] = "Se ha cerrado correctamente";
                                    return Json("True");
                                }
                                catch (Exception e)
                                {
                                    TempData[MessageType.Error] = e.Message;
                                    return Json("False");
                                }
                            case "Anular Cierre":
                                try
                                {
                                    FolderService.OpenFolder(folder);
                                    TempData[MessageType.Success] = "Se ha anulado el cierre ";
                                    return Json("True");
                                }
                                catch (Exception e)
                                {
                                    TempData[MessageType.Error] = e.Message;
                                    return Json("False");
                                }
                            case "Archivar":
                                try
                                {
                                    FolderService.Archive(folder);
                                    TempData[MessageType.Success] = "Se ha archivado correctamente";
                                    return Json("True");
                                }
                                catch (Exception e)
                                {
                                    TempData[MessageType.Error] = e.Message;
                                    return Json("False");
                                }
                            case "Anular Archivo":
                                try
                                {
                                    FolderService.UnArchive(folder);
                                    TempData[MessageType.Success] = "Se ha anulado correctamnete";
                                    return Json("True");
                                }
                                catch (Exception e)
                                {
                                    TempData[MessageType.Error] = e.Message;
                                    return Json("False");
                                }
                            default:
                                TempData[MessageType.Error] = "Se ha presentado un problema al ejecutar la accion";
                                return Json("False");
                        }
                    }
                }
                catch (Exception ex)
                {
                    TempData[MessageType.Error] = "Se ha presentado un problema al ejecutar la accion "+ ex.Message;
                    return Json("False");
                }
            }
            else
            {
                TempData[MessageType.Error] = "Se ha presentado un problema al ejecutar la accion";
                return Json("False");
            }
        }

        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult GetCode(string folderCode, string entityTypeCode)
        {
            var folder = DocumentService.GetFolder(folderCode);
            var entities = DocumentService.GetCaseFolderType(entityTypeCode);

            if(entities == null)
            {
                return Json("");
            }

            if(folder == null)
            {
                folder = entities.DefaultFolder;
            }

            var code = DocumentService.GenerateCaseFolderCode(entities, folder, false);

            return Json(code);
        }
		[RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult CreateMenuOptions(int id, bool canEdit, bool canNew, bool canCopyDocument, bool canMoveDocument, string goUrl,string idCaseFolder)
        {
            var CFElement = DocumentService.GetCaseFolderElement(id);
            var caseFolder = DocumentService.GetCaseFolder(new Guid(idCaseFolder));
            var holderWithoutPrerequisites = string.Empty;
            var urlhelper = new UrlHelper(HttpContext.Request.RequestContext);

            
            TextWriter writer = new StringWriter();
            var html =
                new HtmlHelper(
                    new ViewContext(this.ControllerContext,
                                    new WebFormView(this.ControllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            if (caseFolder == null || CFElement == null)
                return Json(holderWithoutPrerequisites);

                if (canEdit && canMoveDocument && !CFElement.DocumentType.IsLocked)
                {
                    holderWithoutPrerequisites += questionToChangeDocumentType(html.Resource("Core, AlertChangeDocumentType"), "Mover desde...",
                                                                        urlhelper.Action("MoveToLinkHolder", "Documents", new
                                                                        {
                                                                            Holder = true,
                                                                            caseFolderId = caseFolder.Id,
                                                                            caseFolderElementId = CFElement.Id,
                                                                            GoUrl = goUrl
                                                                        }), "move-icon");
                }

                if (canNew)
                {
                    if (canCopyDocument && !CFElement.DocumentType.IsLocked)
                    {
                        holderWithoutPrerequisites += questionToChangeDocumentType(html.Resource("Core, AlertChangeDocumentType"), "Copiar desde...",
                                                                       urlhelper.Action("CopyToLinkHolder", "Documents", new
                                                                       {
                                                                           Holder = true,
                                                                           caseFolderId = caseFolder.Id,
                                                                           caseFolderElementId = CFElement.Id,
                                                                           GoUrl = goUrl
                                                                       }), "copy-icon");
                    }


                    if (!CFElement.DocumentType.IsLocked && !CFElement.DocumentType.OnlyForms)
                    {
                        holderWithoutPrerequisites += string.Format("<li class=\"e-list\" role=\"menuitem\" ><a href=\"{0}\"><span style=\"margin-left: 5px; margin-top: 1px; \" class=\"table-icons add-icon\" ></span>Nuevo Documento</a></li>",
                                                       urlhelper.Action("QuickNew", "Documents",
                                                                        new
                                                                        {
                                                                            hDocumentTypeId = CFElement.DocumentType.Id,
                                                                            hfolderId = caseFolder.Id,
                                                                            Holder = true,
                                                                            caseFolderId = caseFolder.Id,
                                                                            caseFolderElementId = CFElement.Id,
                                                                            GoUrl = goUrl
                                                                        }));
                    }

                    if (CFElement.DocumentType.FormTemplates.Count > 0 && !CFElement.DocumentType.IsLocked)
                    {
                        holderWithoutPrerequisites += string.Format("<li class=\"e-list\" role=\"menuitem\" ><a href=\"{0}\"><span style=\"margin-left: 5px; margin-top: 1px; \" class=\"table-icons closed-ico\" ></span>Crear desde plantilla...</a></li>",
                                                       urlhelper.Action("FormDocument", "Documents",
                                                                        new
                                                                        {
                                                                            area = "Document",
                                                                            hDocumentTypeId = CFElement.DocumentType.Id,
                                                                            Holder = true,
                                                                            caseFolderId = caseFolder.Id,
                                                                            caseFolderElementId = CFElement.Id,
                                                                            hfolderId = caseFolder.Id,
                                                                            GoUrl = goUrl
                                                                        }));


                    }
                }
                

                if (canEdit && caseFolder is CaseFolder && !((CaseFolderType)caseFolder.EntityType).IsStorageType)
                {
                    holderWithoutPrerequisites +=
                        questionToChangeDocumentTypeOnReference(html.Resource("Core, AlertReferenceToCaseFolder"), "Referenciar...",
                            urlhelper.Action("ReferenceToLinkHolder",
                                "Documents",
                                new
                                {
                                    Holder = true,
                                    caseFolderId = caseFolder.Id,
                                    caseFolderElementId = CFElement.Id,
                                    GoUrl = goUrl
                                }), "referer-icon");
                
                }
            

            return Json(holderWithoutPrerequisites);
        }

        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult ValidateQuickNewInCfElement(string idCaseFolderElement)
        {
            int.TryParse(idCaseFolderElement, out int id);
            StringBuilder sb = new StringBuilder();
            var CFElement = DocumentService.GetCaseFolderElement(id);
            if (CFElement == null) return Json(sb.Append("false").ToString());

            if (!CFElement.DocumentType.IsLocked && !CFElement.DocumentType.OnlyForms)
            {
                return Json(sb.Append("true").ToString());
            }
            else
            {
                return Json(sb.Append("false").ToString());
            }
        }


        private static string questionToChangeDocumentType(string message, string name, string action, string icon = "")
        {
            var documentSettings = ServiceLocator.Current.GetInstance<IDocumentSettings>();
            if (documentSettings.ChangeDocTypeOnHolder)
                return string.Format("<li class=\"e-list\" role=\"menuitem\"><a href=\"#\" onclick=\"javaScript:if(confirm('{0}')){{SelectDocument('{1}')}}\"><span style=\"margin-left: 5px; margin-top: 1px; \" class=\"table-icons {3}\" data-opt=\"move\"></span>{2}</a></li>", message, action, name, icon);
            return string.Format("<li class=\"e-list\" role=\"menuitem\"><a href=\"#\" onclick=\"javaScript:SelectDocument('{0}')\"><span style=\"margin-left: 5px; margin-top: 1px; \" class=\"table-icons {2}\" data-opt=\"move\"></span>{1}</a></li>", action, name, icon);
        }

        private  string questionToChangeDocumentTypeOnReference(string message, string name, string action, string icon = "")
        {
            var documentSettings = ServiceLocator.Current.GetInstance<IDocumentSettings>();
            if (!documentSettings.ChangeDocTypeOnHolder)
                return string.Format("<li class=\"e-list\" ><a href=\"#\" onclick=\"javaScript:if(confirm('{0}')){{SelectDocument('{1}')}}\"><span style=\"margin-left: 5px; margin-top: 1px; \" class=\"table-icons {3}\" data-opt=\"move\"></span>{2}</a></li>", message, action, name,icon);
            return string.Format("<li class=\"e-list\" ><a href=\"#\" onclick=\"javaScript:SelectDocument('{0}')\"><span style=\"margin-left: 5px; margin-top: 1px; \" class=\"table-icons {2}\" data-opt=\"move\"></span>{1}</a></li>", action, name,icon);
        }
        
        public static List<SelectListItem> TrdVersionlist( bool IsSearchAvanced = false)
        {   
            
            var trdVersion = ServiceLocator.Current.GetInstance<ITrdVersionService>();

            List<SelectListItem> trdversionLabel = new List<SelectListItem>();
            if (!IsSearchAvanced)
            {
                trdversionLabel.Add(new SelectListItem { Value = "", Text = "Seleccionar version Trd" });
            }
            
            foreach (var item in trdVersion.TrdVersions)
            {
                if (item.IsActive || ToolsTrdVersion.HasBeenActivated(item.Id))
                {
                    trdversionLabel.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.IsActive ? $"{item.VersionLabel} \U0001F7E2" : $"{item.VersionLabel}" });
                }
            }
            

            return trdversionLabel;

        }


        #region ::casefolderlink

        [RequiresPermission("")]
        public JsonResult GetCasefolders(string csfName, string folder, string caseFolderTypeId)
        {
            return GetCasefoldersWithFilterType(csfName, folder, caseFolderTypeId, string.Empty);
        }

        [RequiresPermission("")]
        public JsonResult GetCasefoldersWithFilterType(string csfName, string folder, string caseFolderTypeId, string resultsLimit)
        {
            IEnumerable<CaseFolder> result = new List<CaseFolder>();
            List<object> csfs = new List<object>();
            CaseFolderType caseFolderType = null;
            int limit = int.MaxValue;
            var isResultsLimit = false;

            if (!string.IsNullOrEmpty(caseFolderTypeId))
            {
                Guid id;
                if (Guid.TryParse(caseFolderTypeId,out id))
                {
                    caseFolderType = DocumentService.GetCaseFolderType(id);
                }
            }

            if (!string.IsNullOrEmpty(resultsLimit))
            {
                isResultsLimit = int.TryParse(resultsLimit, out limit);
            }

            if (!string.IsNullOrEmpty(folder))
            {
                IEnumerable<CaseFolder> filteredCasefolders = getFilteredCasefolders(folder);


                if (caseFolderType != null)
                {
                    result = isResultsLimit ? 
                    filteredCasefolders.Where(
                        x =>
                        x.EntityType.Id == caseFolderType.Id && (x.Name.ToLower().Contains(csfName.ToLower()) || x.Code.ToLower().Contains(csfName.ToLower()))).Take(limit) :
                    filteredCasefolders.Where(
                        x =>
                        x.EntityType.Id == caseFolderType.Id && (x.Name.ToLower().Contains(csfName.ToLower()) || x.Code.ToLower().Contains(csfName.ToLower())));
                }
                else
                {
                    result = isResultsLimit ?
                    filteredCasefolders.Where(
                        x =>
                        x.Name.ToLower().Contains(csfName.ToLower()) || x.Code.ToLower().Contains(csfName.ToLower())).Take(limit) : 
                    filteredCasefolders.Where(
                        x =>
                        x.Name.ToLower().Contains(csfName.ToLower()) || x.Code.ToLower().Contains(csfName.ToLower()));
                }


                if (result.Any())
                {
                    result = result.OrderBy(x => x.Name).ToList();
                    foreach (var _caseFolder in result)
                    {
                        csfs.Add(new { id = _caseFolder.Id.ToString(), name = _caseFolder.Name, code = _caseFolder.Code });
                    }
                }
                return Json(csfs);
            }

            if (!string.IsNullOrWhiteSpace(csfName))
            {
                if (caseFolderType != null)
                {
                    result = isResultsLimit ? 
                        DocumentService.FindAllCaseFolders().Where(x => x.EntityType.Id == caseFolderType.Id && (x.Name.ToLower().Contains(csfName.ToLower()) || x.Code.ToLower().Contains(csfName.ToLower()))).Take(limit) :
                        DocumentService.FindAllCaseFolders().Where(x => x.EntityType.Id == caseFolderType.Id && (x.Name.ToLower().Contains(csfName.ToLower()) || x.Code.ToLower().Contains(csfName.ToLower())));
                }
                else
                {
                    result = isResultsLimit ? 
                        DocumentService.FindAllCaseFolders().Where(x => x.Name.ToLower().Contains(csfName.ToLower()) || x.Code.ToLower().Contains(csfName.ToLower())).Take(limit) :
                        DocumentService.FindAllCaseFolders().Where(x => x.Name.ToLower().Contains(csfName.ToLower()) || x.Code.ToLower().Contains(csfName.ToLower()));
                }

                if (result.Any())
                {
                    result = result.OrderBy(x => x.Name).ToList();
                    foreach (var _caseFolder in result)
                    {
                        csfs.Add(new { id = _caseFolder.Id.ToString(), name = _caseFolder.Name, code = _caseFolder.Code });
                    }
                }
                return Json(csfs);
            }
            
            return Json(csfs);
        }

        private IEnumerable<CaseFolder> getFilteredCasefolders(string foldercode)
        {
            IEnumerable<CaseFolder> result = new List<CaseFolder>();

            Folder folder = null;
            Guid guid;
            if (Guid.TryParse(foldercode, out guid))
            {

                folder = DocumentService.GetFolder(guid);
            }
            
            if (folder != null)
            {
                var todo = folder.AllChildren;
                var fol = todo.OfType<CaseFolder>().ToList();
                result = fol;
            }
            
            return result;

        }

        [RequiresPermission("Edit")]
        public ActionResult DeleteCoverCaseFolder(string caseFolderId)
        {
            Guid guid;
            if (Guid.TryParse(caseFolderId, out guid))
            {
                var path = RepositoryService.GetRepository(FileRepository.CoverCaseFolderRepository).RootPath;
                DirectoryInfo folder = new DirectoryInfo(path);
                var files = folder.GetFiles(string.Format("{0}.*", caseFolderId));
                foreach (var file in files)
                {
                    System.IO.File.Delete(file.FullName);
                }
                return RedirectToAction("Edit", "CaseFolders", new { Id = caseFolderId });
            }
            TempData[MessageType.Warning] = "Id no coincide con un guid";
            return RedirectToAction("Edit", "CaseFolders", new {Id = caseFolderId});
        }
#endregion

    }
}
