using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web.Mvc;
using System.Web.Routing;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Helpers;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Archivo.Services.PdfGenerators;
using Adapting.Archivo.Workflow;
using Adapting.Common.Attributes;
using Adapting.Common.Culture;
using Adapting.Common.Exceptions;
using Adapting.Common.Interfaces;
using Adapting.Common.Messaging;
using Adapting.Common.Serializers;
using Adapting.Common.Util;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Portal;
using Adapting.Core.Tasks;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.ActionResults;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Helpers;
using Adapting.Core.Web.Models;
using Adapting.Core.Web.Settings;
using Adapting.Core.Workflow;
using Adapting.Document.Models;
using Adapting.Document.Services;
using Adapting.Network.Controllers;
using Adapting.Network.Domain.Messaging;
using Microsoft.AspNet.SignalR;
using Microsoft.Practices.ServiceLocation;
using MvcContrib.Pagination;

namespace Adapting.Archivo.Controllers
{
    public class ServicesController : CommonController<Service, Guid, ServiceListViewModel, ServiceFormViewModel>
    {
        public IServiceService ServiceService { get; set; }
        public IArchivoService ArchivoService { get; set; }
        public IDocumentService DocumentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IUserService UserService { get; set; }
        public IMessagingService MessagingService { get; set; }
        public static ICustomFieldService customFieldService { get; set; }
        public ISiteService SiteService { get; set; }

        private ICompressService _CompressService;
        private ICompressService CompressService
        {
            get { return _CompressService ?? (_CompressService = ServiceLocator.Current.GetInstance<ICompressService>()); }
        }

        protected override void OnList(ServiceListViewModel model)
        {
            //ACTIVAR PARA TRABAJAR CON IQUEYOVER
            UpdateModel(model);
            model.ListInfo.SetDefaults("DateCreated", true);
            model.Filter = BindFilter();
            if (model.ExternalGuids != null && model.ExternalGuids.Count() > 0)
            {
                model.QueryItems = this.ServiceService.FindAllAllowedService(this.User, "View", model.ExternalGuids);
            }
            else
            {
                model.QueryItems = !model.Filter.IsActive ? this.ServiceService.FindAllFilteredNoClosed(this.User, "View") : this.ServiceService.FindAllFiltered(this.User, "View");
            }

            if (model.Items == null)
            {
                model.Items = new List<Service>();
            }
        }

        //ACTIVAR PARA TRABAJAR CON IQUEYOVER
        public override void OrderAndPaginationItems(ServiceListViewModel model)
        {
            if (model.QueryItems != null)
            {
                var total = model.QueryItems.TotalCount();
                model.QueryItems = ServiceService.OrderServicesQuery(model.QueryItems, model.ListInfo.SortColumn,model.ListInfo.SortAscending);
                model.PagedItems = model.QueryItems.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize, total);
            }
            else
            {
                base.OrderAndPaginationItems(model);
            }
        }

        protected override IViewFilter<Service> BindFilter()
        {
            var filter = new ServiceFilter();
            UpdateModel(filter);
            IList<ServiceType> serviceTypes = ServiceService.FindAllServiceType();
            filter.AllServiceTypes = new List<string>();
            foreach (var serviceType in serviceTypes)
            {
                filter.AllServiceTypes.Add(serviceType.Name.ToString());
            }
            filter.ServicesTypes = new Dictionary<string, string>();
            filter.ServicesTypes = serviceTypes.ToDictionary(x=>x.Name.SingleString, x=>x.Code);
            filter.States = new Dictionary<string, StateInfo>();
            var workflowsServices = WorkflowService.FindAllWorkflowsAvailableWorkflowsByEntity("service");
            foreach (var workflow in workflowsServices)
            {
                filter.States = WorkflowController.TraslateWorkflowStates(this, WorkflowService.GetAllStates(workflow));
            }
            return filter;
        }
         //DESCOMENTAR AL TRABAJAR CON IQUERYOVER
        public override void ApplyFilter(ServiceListViewModel model)
        {
            ServiceFilter filter = model.Filter as ServiceFilter;
            if (filter != null)
            {
                model.QueryItems = filter.Apply(model.QueryItems);
            }
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                        new ListAction("OnMultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), this.Resource("Core, Warning"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return GetServicesDropDownActions(this);
        }

        public static IList<ListAction> GetServicesDropDownActions(Controller controller)
        {
            var listAction = new List<ListAction>();
            listAction.Add(new ListAction("ClosedMultipleService", controller.Resource("Core, ClosedMultipleService"), controller.Resource("Core, ClosedMultipleService"), new { controller = "Services" }));
            return listAction;
        }

        [AcceptVerbs("GET", "POST")]
        [RequiresPermission("Close")]
        public ActionResult ClosedMultipleService(ServiceListViewModel model)
        {
            string error = "";
            foreach (var serviceModel in model.Items)
            {
                var service = ServiceService.GetService(serviceModel.Code);
                var validationMessage = ServiceService.CloseServiceValidation(service);
                if (string.IsNullOrEmpty(validationMessage))
                {
                    ServiceService.CloseService(service, this);
                }
                else
                {
                    error +="; " + validationMessage;
                }
            }
            if(!string.IsNullOrEmpty(error))
            TempData[MessageType.Error] = error;

            if (!string.IsNullOrWhiteSpace(model.ActionToRedirect))
            {
                return Redirect(model.ActionToRedirect);
            }

            return RedirectToAction("",new {state="Stored"});
        }

        protected override IList<RelatedAction> GetListRightTabs(ServiceListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ServiceListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Service LoadItem(ServiceFormViewModel model)
        {
            Service service = null;
            if(model.Id!=Guid.Empty)
            {
                service = ServiceService.GetServiceQ(model.Id);
            }
            else 
            {
                if (!string.IsNullOrEmpty(model.Code) && model.Code != Guid.Empty.ToString())
                {
                   service = ServiceService.GetServiceQ(model.Code);
                }
            }
            //Se debe quitar para que los muestre todos
           //service= ServiceService.ShowContentsInList(service);
           return service;
        }

        protected override void LoadFormModelData(ServiceFormViewModel model)
        {
            customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            model.AllServiceTypes = ServiceService.FindAllServiceType().Where(x => x.Code != "RootServiceType").ToList();
            if (model.Item != null && model.IsNew())
            {
                model.RootFolder = DocumentService.GetFolder(Adapting.Document.Domain.Folder.RootCode);
                model.Item.FechaInicioServicio = DateTime.Now;
                model.Item.Autor = HttpContext.User.Identity.Name;
                model.Item.FechaInicioServicio = DateTime.Now;
                if (model.AllServiceTypes.Count == 1)
                {
                    model.Item.EntityType = model.AllServiceTypes[0];

                }

                if (model.Item.EntityType != null)
                {
                    model.Item.Code = ServiceService.GenerateServiceCode(model.Item.EntityType);
                }
                model.InitialStates = this.GetInitialServiceStates(model.Item);
            }

            if (!model.IsNew() && model.Item.EntityType != null)
            {
                model.InitialStates = this.GetInitialServiceStates(model.Item);
                model.Item.SetFieldValue(customFieldService.GetField("caseFolderSummary"), ServiceService.ResumeService(model.Item, "CaseFolder"));
                model.Item.SetFieldValue(customFieldService.GetField("resumen"), ServiceService.ResumeService(model.Item, "Folder"));
                var organizationName = ServiceService.GetOrganizacionInService(model.Item);
                model.Item.Organization = organizationName;          
                model.RelatedActions = GetFormRelatedActions(model);
                var result = this.ValueProvider.GetValue("transition");
                if (result != null)
                {
                    // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                    var workflowContext = new ServiceWorkflowContext(null, result.AttemptedValue, model.Item, HttpContext.User);
                    var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item, workflowContext);    //   }
                    if (transitionInfo != null && transitionInfo.GuardFails)
                    {
                        TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                    }
                }
            }           
        }

        private SelectList GetInitialServiceStates(Service service)
        {
            var initialStates = new Dictionary<string, string>();
            foreach (var state in WorkflowService.GetAllPossibleInitialStates(service))
            {
                initialStates.Add(state.StateName, this.Resource(state.GetStateName()).SanitizeWorkflow());
            }
            return new SelectList(initialStates, "Key", "Value", service.WorkflowState);
        }
        
        protected override void OnNew(ServiceFormViewModel model)
        {
            if (model.Item.EntityType == null)
            {
                model.ActionToRedirect = Url.Action("New_Step1");
                model.Item.IsClosed = false;
            }
        }

        protected override void OnEdit(ServiceFormViewModel model)
        {

        }

        [RequiresPermission("New")]
        public ActionResult IncluirDocsAlServicio(ServiceFormViewModel model)
        {
            var servicio = ServiceService.GetService(model.Code);
            if (model.DocsAGuardar != null)
            {
                var documentsInService = ServiceService.GetDocumentsInService(servicio);
                var documentsValidos = model.DocsAGuardar.Distinct().Except(documentsInService);
                foreach (var doc in documentsValidos)
                {
                    servicio.AddDocument(doc, "Solicitado");
                }
            }
            ServiceService.SaveService(servicio);
            return RedirectToAction("EscogerDocumentos", "Services", new { Id = servicio.Code, area = "Archivo" });
        }

        [RequiresPermission("New")]
        public ActionResult IncluirContenedoresAlServicio(ServiceFormViewModel model)
        {
            var servicio = ServiceService.GetService(model.Code);
            if (model.ContsAGuardar != null)
            {
                var containersInService = ServiceService.GetContainersInService(servicio);
                var containersValidos = model.ContsAGuardar.Distinct().Except(containersInService);
                foreach (var conts in containersValidos)
                {
                        servicio.AddContainer(conts, "Solicitado");
                        ServiceService.SolicitarPrestamoHijos(servicio, conts);
                }
            }

            if (model.CasefoldersAGuardar != null)
            {
                var listGuid = model.CasefoldersAGuardar.Select(x => x.Id);
                var casefoldersInService = ServiceService.GetCaseFoldersInService(servicio);
                var casefoldersValidos = listGuid.Distinct().Except(casefoldersInService);
                foreach (var conts in casefoldersValidos)
                {
                    servicio.AddCaseFolder(conts, "Solicitado");
                }
            }

            ServiceService.SaveService(servicio);
            return RedirectToAction("EscogerContenedores", "Services", new { Id = servicio.Code, area = "Archivo" });
        }

        protected override void OnSave(ServiceFormViewModel model, Service item)
        {
            if (!item.Code.Equals("RootService"))
            {
                item.Parent = ServiceService.GetService(Service.RootCode);
                ServiceService.SaveServiceOnly(item);
            }
            // Si hay workflow compruebo acciones a ejecutar
            if (model.IsNew() && !string.IsNullOrEmpty(model.Item.WorkflowState))
            {
                var context = new ServiceWorkflowContext(item, HttpContext.User)
                                  {
                                      Comments =
                                          new CultureString(
                                          "<string default=\"es\"><value lang=\"es\"></value></string>")
                                  };

                var contextResult = WorkflowService.OnCreateItemWithWorkflow(item, context);
                if (contextResult.IsSuccess && !string.IsNullOrEmpty(contextResult.Message))
                {
                    TempData[MessageType.Success] = contextResult.Message;
                }
            }
        }

        protected override void OnDelete(ServiceFormViewModel model, Service item)
        {
            if (item.ServiceDocumentStates.Count == 0)
                ServiceService.DeleteService(item);
            else
            {
                TempData[MessageType.Error] = "No se puede borrar este servicio porque tiene documentos asociados";
            }

        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult OnMultipleDelete(ServiceListViewModel model)
        {
            var cont = 0;
            var services = model.Items;
            foreach (var service1 in services)
            {
                if (service1.ServiceDocumentStates.Count == 0)
                {
                    ServiceService.DeleteService(service1);
                    cont++;
                }
            }

            if (cont == 0)
                TempData[MessageType.Error] = "No se puede borrar ningun servicio porque estos tienen documentos asociados";
            else
            {
                if (cont < services.Count())
                    TempData[MessageType.Warning] = "Se borraron (" + cont + ") servicios con exito, (" +
                                                    (services.Count() - cont) +
                                                    ") no fue posible borrarlos porque estos tienen documentos asociados";
                else
                {
                    TempData[MessageType.Success] = "Se borraron (" + cont + ") servicios con exito";
                }

            }
            return RedirectToAction("List", "Services", new { });
        }
        
        protected override void OnShow(ServiceFormViewModel model)
        {
            
        }
        
        protected override IList<ListAction> GetFormActions(ServiceFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Service_Edit" }))
            {
                if (!model.Item.IsArchived && !model.Item.IsClosed && AuthorizationService.CheckStaticAccess("Edit", HttpContext.User, model.Item))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Code }));
                }

                if (AuthorizationService.CheckStaticAccess("Delete", HttpContext.User, model.Item))
                {
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"),
                                               this.Resource("Core, AlertDelete"), new { Id = model.Item.Code }));
                }

                if (model.Item.IsClosed && !model.Item.IsArchived && AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolder_Archive" }))
                {
                    actions.Add(new ListAction("Archive", this.Resource("Document, Archive"), this.Resource("Document, AlertArchiveFolder"), new { Id = model.Item.Code }));
                }
                else
                {
                    if (model.Item.IsArchived)
                    {
                        actions.Add(new ListAction("Unarchive", this.Resource("Document, Unarchive"), new { Id = model.Item.Code }));
                    }
                }

                // TODO :: implementar entrada de configuraciÃ³n de cerrar carpetas
                if (!model.Item.IsClosed && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Service_Close" }))
                {
                    actions.Add(new ListAction("CloseService", this.Resource("Archivo, CloseService"), new { Id = model.Item.Code }));
                }

                if (model.Item.IsClosed && !model.Item.IsArchived && //(model.Item.Author == HttpContext.User.Identity.Name
                    AuthorizationService.CheckAccess(HttpContext.User, new[] { "Service_AvoidClousure" }))
                {
                    actions.Add(new ListAction("OpenService", this.Resource("Archivo, AvoidClousure"), new { Id = model.Item.Code }));
                }
            }

            return actions;
        }

        protected override ListAction GetCancelAction(ServiceFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(ServiceFormViewModel model)
        {
            return GetServiceFormRightTabs(this, model.Item, model.SelectedTab);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ServiceFormViewModel model)
        {
            var formLeftTabs = new List<RelatedAction>();
            if (model.Item.Id != Guid.Empty)
            {
                formLeftTabs.Add(new RelatedAction(string.Empty, "Core,BasicData", "Services", "Show",
                                                   string.Format("id={0}", model.Item.Id), "class=" + string.Empty));
            }

            return formLeftTabs;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ServiceFormViewModel model)
        {
            model.GetFormRouteValues();
            return GetServiceCommonOperations(this, model.Item);
        }

        [IsVisible]
        [RequiresPermission("New")]
        public virtual ActionResult New_Step1(ServiceFormViewModel model)
        {
            LoadFormModelData(model);
            // Comprobamos paremiso para crear carpeta dentro del contenido padre (tengo que poder editar el padre)
            if (model.Item != null && model.Item.Parent != null &&
                !(AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User,
                                                         model.Item.Parent) &&
                  AuthorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.User,
                                                         model.Item.Parent)))
            {
                throw new AuthorizationException(this.Resource("Core, ParentTotalControlPermissionRequired"));
            }

            if (model.Item == null || model.Item.EntityType == null)
            {
                model.PageInfo = new PageInfo
                {
                    Title = model.IsNew()
                   ? string.Format("{0},{1}", this.Resource("Core, New"), this.Resource("Core, Step1"))
                   : this.Resource("Archivo, Service") + "," + model.Item.Name,
                    Header = this.Resource("Core, Network"),
                    SubHeader = this.Resource("Core, New")
                };
                return View("Step1", model);
            }

            if (model.IsNew())
            {
                model.InitialStates = this.GetInitialServiceStates(model.Item);
            }

            model.PageInfo = new PageInfo
            {
                Title = this.Resource("Core, Step2"),
                Header = this.Resource("Archivo, Service"),
                SubHeader = this.Resource("Core, New")
            };
            return View("Edit", model);
        }
        
        [RequiresPermission("New")]
        public virtual ActionResult EscogerDocumentos(ServiceFormViewModel model)
        {
            model.SelectedTab = "Documents";
            model.Item = LoadItem(model);
            model.Item.ServiceDocumentStates = ServiceService.FindAllDocumentsInService(model.Item);
            var result = this.ValueProvider.GetValue("transition");
            if (result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var workflowContext = new ServiceWorkflowContext(null, result.AttemptedValue, model.Item, HttpContext.User);
                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item, workflowContext);
                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }
            model.RigthTabsActions = GetFormRightTabs(model);
            model.LeftTabsActions = GetFormServiceLeftTabs(model);
            model.ButtonActions = GetButtonDeleteDocument(model.Item.Id);
            if (!model.Item.IsClosed && !model.Item.IsArchived)
                model.DropDownActions = GetDocumentDropDownActions(model.Item.Code);
            model.RelatedActions = GetFormRelatedActions(model);
            model.PageInfo = new PageInfo
            {
                 Title = model.IsNew()
                        ? string.Format("{0},{1}", this.Resource("Core, New"), "Servicio")
                        : this.Resource("Archivo, Service") + "," + model.Item.Name + " (" + model.Item.Code + ")",
                 Header = this.Resource("Archivo, Service"),
                 SubHeader = this.Resource("Archivo, Service")
            };
            return View("ChooseDocument", model);
        }

        [RequiresPermission("New")]
        public virtual ActionResult EscogerContenedores(ServiceFormViewModel model)
        {
            model.SelectedTab = "Containers";
            model.Item=LoadItem(model);
            model.Item.ServiceContainerStates = ServiceService.FindAllContainersInService(model.Item);
            model.Item.ServiceContainerStates = model.Item.ServiceContainerStates.OrderBy(x => x.Container?.Code).ToList();
            // Si el workflow esta habilitado            
            var result = this.ValueProvider.GetValue("transition");

            if (result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var workflowContext = new ServiceWorkflowContext(null, result.AttemptedValue, model.Item, HttpContext.User);
                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item, workflowContext);
                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }
            model.RigthTabsActions = GetFormRightTabs(model);
            model.LeftTabsActions = GetFormServiceLeftTabs(model);
            model.ButtonActions = GetButtonDeleteContainer(model.Item.Id);
            model.RelatedActions = GetFormRelatedActions(model);
            if (!model.Item.IsClosed && !model.Item.IsArchived)
                model.DropDownActions = GetContainerDropDownActions(model.Item.Code);
            model.PageInfo = new PageInfo
            {
                Title = model.IsNew()
                       ? string.Format("{0},{1}", this.Resource("Core, New"), "Servicio")
                       : this.Resource("Archivo, Service") + "," + model.Item.Name + " (" + model.Item.Code + ")",
                Header = this.Resource("Archivo, Service"),
                SubHeader = this.Resource("Archivo, Service")
            };
            return View("ChooseContainer", model);
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, Guid actualId)
        {
            var serviceCount = ServiceService.FindServiceByCodeExceptActual(code, actualId);
            return Json(serviceCount.Count == 0);
        }

        [RequiresPermission("View")]
        public ActionResult ListDocuments(ServiceFormViewModel model, ListInfo listInfo)
        {
            model.Item = LoadItem(model);
            var result = this.ValueProvider.GetValue("transition");
            if (result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var workflowContext = new ServiceWorkflowContext(null, result.AttemptedValue, model.Item, HttpContext.User);
                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item, workflowContext);
                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }
            if (model.Item != null)
            {
                model.ServiceDocumentStateListViewModel = new ServiceDocumentStateListViewModel()
                {
                    ListInfo = listInfo,
                    Items = model.Item.ServiceDocumentStates
                };
            }
            model.RelatedActions = this.GetFormRelatedActions(model);
            model.LeftTabsActions = this.GetFormLeftTabs(model);
            model.RigthTabsActions = this.GetFormRightTabs(model);
            model.PageInfo = this.GetPageInfo(model);
            return View("Metadata", model);
        }

        public static IList<RelatedAction> GetServiceFormRightTabs(Controller controller, Service service, string selectedTab)
        {
            const bool showDocument = false;
            var routeValues = new RouteValueDictionary();

            routeValues.Add("itemId", service.Id);
            routeValues.Add("serviceId", service.Id);
            routeValues.Add("Id", service.Id);

            var selectedWorkFlow = string.Empty;
            var selectedDocuments = string.Empty;
            var selectedContainers = string.Empty;
            var selectedHistory = string.Empty;
            var selectedPermission = string.Empty;

            switch (selectedTab)
            {
                case "Workflow":
                    selectedWorkFlow = "selected";
                    break;
                case "Documents":
                    selectedDocuments = "selected";
                    break;
                case "Containers":
                    selectedContainers = "selected";
                    break;
                case "History":
                    selectedHistory = "selected";
                    break;
                case "Permission":
                    selectedPermission = "selected";
                    break;

            }

            var relatedActions = new List<RelatedAction>();
            var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();

            if(service.ServiceContainerStatesQO == null)
            {
                service.ServiceContainerStatesQO = serviceService.FindAllContainersInServiceQO(service);
            }

            if (showDocument && service.ServiceDocumentStatesQO == null)
            {
                service.ServiceDocumentStatesQO = serviceService.FindAllDocumentsInServiceQO(service);
            }
           
            var docsPrestados = 0;
            var docsSolicitados = 0;
            var docsCerrados = 0;
            var docsRechazados = 0;
            var contPrestados = 0;
            var contCerrados = 0;
            var contsSolicitados = 0;
            var contsRechazados = 0;
            if(!Guid.Empty.Equals(service.Id))
            {
                if (showDocument)
                {
                    docsPrestados = service.CountDocumentosPrestados();
                    docsSolicitados = service.CountDocumentosSolicitados();
                    docsCerrados = service.CountDocumentosCerrados();
                    docsRechazados = service.CountDocumentosRechazados();
                }
                contPrestados = service.CountContenedoresPrestados();
                contCerrados = service.CountContenedoresCerrados();
                contsSolicitados = service.CountContenedoresSolicitados();
                contsRechazados = service.CountContenedoresRechazados();
            }

            if (showDocument)
            {
                relatedActions.Add(
                    new RelatedAction(
                        controller.Resource("Archivo, AllowedDocuments",
                            new object[] {docsSolicitados, docsPrestados, docsCerrados, docsRechazados}),
                        controller.Url.Action("EscogerDocumentos", "Services", new {Id = service.Code}),
                        new {Class = selectedDocuments}, string.Empty)
                    );
            }
            relatedActions.Add(
                                  new RelatedAction(controller.Resource("Archivo, AllowedContainers", new object[] { contsSolicitados, contPrestados, contCerrados, contsRechazados }), controller.Url.Action("EscogerContenedores", "Services", new { Id = service.Code }), new { Class = selectedContainers, title = controller.Resource("Archivo, SPCR") }, string.Empty)
                             );

            if (service.EntityType != null && ((ServiceType)service.EntityType).AssociatedWorkflow != null)
            {
                relatedActions.Add(
                    new RelatedAction(controller.Resource("Document, Workflow"), controller.Url.Action("Show", "ServiceWorkflow", new { Id = service.Code }), new { Class = selectedWorkFlow }, string.Empty)
                    );
            }

            relatedActions.Add(
                     new RelatedAction(controller.Resource("Document, History"), controller.Url.Action("Show", "ServiceHistory", new { Id = service.Code }), new { Class = selectedHistory }, string.Empty)
                 );
            relatedActions.Add(
                   new RelatedAction(controller.Resource("Core, Permission"), controller.Url.Action("Show", "ServicePermission", new { Id = service.Code }), new { Class = selectedPermission }, string.Empty)
               );
            return relatedActions;
        }
        
        protected IList<RelatedAction> GetFormServiceLeftTabs(ServiceFormViewModel model)
        {
            customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var formLeftTabs = new List<RelatedAction>();
            if (model.Item.Id != Guid.Empty)
            {
                formLeftTabs.Add(new RelatedAction(string.Empty, "Core,BasicData", "Services", "Show",
                                                   string.Format("id={0}", model.Item.Code), "class=" + string.Empty));
            }
            if (customFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                formLeftTabs.Add(
                    new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("Show", "Services", new { Id = model.Item.Code, selectedTab = "tabMetadata" }), string.Empty)
                                                     );
            }
            return formLeftTabs;
        }

        public static IList<RelatedActionsGroup> GetServiceCommonOperations(Controller controller, Service service)
        {
            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            var groups = new List<RelatedActionsGroup>();

            if (service.EntityType.AssociatedWorkflow != null)
            {
                var workflowContext = new ServiceWorkflowContext(service, controller.User);
                var workflowTransitions = workflowService.GetWorkflowTransitions(controller.User, service, workflowContext);
                var actions = new List<RelatedAction>();
                foreach (var transitionInfo in workflowTransitions)
                {
                    RelatedAction action;
                    if (transitionInfo.GuardFails)
                    {
                        var routeValues = new RouteValueDictionary();
                        foreach (string qs in controller.Request.QueryString)
                        {
                            if (controller.Request.QueryString[qs] != null)
                            {
                                routeValues.Add(qs, controller.Request.QueryString[qs]);
                            }
                        }
                        action = new RelatedAction(controller.Resource(transitionInfo.GetTransitionName()).SanitizeWorkflow(),
                               controller.Url.Action(controller.RouteData.Values["action"].ToString(), controller.RouteData.Values["controller"].ToString(),
                               new
                               {
                                   area = "Archivo",
                                   itemId = service.Id,
                                   transition = transitionInfo.TransitionName,
                                   nextState = transitionInfo.FinalStateName
                               }),
                                                     new
                                                     {
                                                         Class = "deshabilitada"
                                                     },
                               transitionInfo.TransitionName);

                        action.CssClass = "deshabilitada";
                        actions.Add(action);
                        continue;
                    }
                    action = new RelatedAction(controller.Resource(transitionInfo.GetTransitionName()).SanitizeWorkflow(),
                                                   controller.Url.Action("Confirmation", "ServiceWorkflow",
                                                                         new
                                                                         {
                                                                             area = "Archivo",
                                                                             itemId = service.Id,
                                                                             transition = transitionInfo.TransitionName,
                                                                             nextState = transitionInfo.FinalStateName
                                                                         }),
                                                   transitionInfo.TransitionName);
                    actions.Add(action);
                }

                if (actions.Count > 0)
                {
                    groups.Add(new RelatedActionsGroup { RelatedActions = actions, Title = controller.Resource("Archivo, Activities") });
                }

            }
            var tareas = new List<RelatedAction>();
            if (Document.DocumentSettings.Current.HasTasks)
            {
                var taskService = ServiceLocator.Current.GetInstance<ITaskService>();
                var tasks = taskService.FindAllTasks().Where(x => x.SourceId == service.Id && !x.IsArchived);
                if (authorizationService.CheckAccess(controller.User, new[] { "Task_View" }))
                {
                    foreach (var task in tasks)
                    {
                        // Enlace a la tarea
                        tareas.Add(new RelatedAction(task.Name.ToString(), controller.Url.Action("Show", "Tasks", new { area = "Network", Id = task.Id, sourceId = service.Id, sourceCode = service.Code, sourceController = "Services", sourceArea = "Archivo" }), "tasks"));
                    }
                }
                // Enlace al alta de nueva tarea
                if (authorizationService.CheckAccess(controller.User, new[] { "Task_New" }))
                {
                    tareas.Add(new RelatedAction(controller.Resource("Core, CreateTask"), controller.Url.Action("New", "Tasks", new { area = "Network", sourceId = service.Code, sourceCode = service.Code, sourceController = "Services", sourceArea = "Archivo" }), "tasks"));
                }


            }
            groups.Add(new RelatedActionsGroup { RelatedActions = tareas, Title = controller.Resource("Core, Tasks") });
            var operations = new List<RelatedAction>();
            if (authorizationService.CheckAccess(controller.User, new[] { "Permission_Edit" }))
            {
                operations.Add(new RelatedAction(controller.Resource("Core, AssignPermissions"),
                                                     controller.Url.Action("Step1", "StaticPermissions",
                                                                           new
                                                                           {
                                                                               area = "Network",
                                                                               staticId = service.Id
                                                                           }), "assign"));
            }

            operations.Add(new RelatedAction(controller.Resource("Core, ExportPdf"), controller.Url.Action("ExportToPdf", "Services", new { area = "Archivo", serviceId = service.Code }), new { rel = "external" }, "exportpdf"));
            if (authorizationService.CheckAccess(controller.User, new[] { "Document_Notify" }))
            {
                operations.Add(new RelatedAction(controller.Resource("Document, Notify"), controller.Url.Action("Notify", "Services", new { area = "Archivo", serviceId = service.Code, type = "Notify" }), "notify"));
            }
            groups.Add(new RelatedActionsGroup { RelatedActions = operations, Title = controller.Resource("Document, Operations") });
            return groups;
        }

        [RequiresPermission("View")]
        public virtual ActionResult ExportHistoryToPdf(string id)
        {
            if (id.IsGuid())
            {
                var service = ServiceService.GetService(new Guid(id));
                if (service != null)
                {
                    return new PdfServicesGenerator(service, this);
                }
            }
            return RedirectToAction("Show", "Services", new { Id = id, area = "Archivo" });
        }

        protected override PageInfo GetListPageInfo(ServiceListViewModel model)
        {
            return new PageInfo
            {
                Title = string.Format("{0},{1}",
                                      this.Resource("Core, List"), "Servicio")
            };
        }

        protected override PageInfo GetPageInfo(ServiceFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew()
                        ? string.Format("{0},{1}", this.Resource("Core, New"), "Servicio")
                        : this.Resource("Archivo, Service") + "," + model.Item.Name + " (" + model.Item.Code + ")",
                Header = this.Resource("Archivo, Service"),
                SubHeader = this.Resource("Archivo, Service")
            };
        }

        protected override ActionResult GetListResult(ServiceListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> {
                                                                    "Id", "ServiceDocumentStates", "ServiceContainerStates", "ServiceDocumentStatesQO", "ServiceContainerStatesQO", "Reference", "Reason", "Children", "FieldValues", "Schemas", "Parent", "Contents", "ActionNames",
                                                                    "IsDraft", "AclEntries", "AclCacheHierarchies", "WorkflowId", "Organization", "NoInheritPermissions", "NoInheritPermissions", "Comments","MetaTitle",
                                                                    "MetaDescription", "MetaKeyWords", "HasCachedAcl", "Motivo", "Language"

                                                                 };
                return model.QueryItems == null
                    ? new CsvResult(model.Items, excludedCsvProperties)
                    : new CsvResult(model.QueryItems.List<Service>(), excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> {
                                                                    "Id", "ServiceDocumentStates", "ServiceContainerStates", "ServiceDocumentStatesQO", "ServiceContainerStatesQO", "Reference", "Reason", "Children", "FieldValues", "Schemas", "Parent", "Contents", "ActionNames",
                                                                    "IsDraft", "Name", "AclEntries", "AclCacheHierarchies"
                                                                 };
                return model.QueryItems == null ? new XmlResult<Service>(model.Items, excludedXmlProperties) : new XmlResult<Service>(model.QueryItems.List<Service>(), excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };
                return model.QueryItems == null ? new PdfResult(model.Items, this.Resource("Archivo, Services"), properties) : new PdfResult(model.QueryItems.List<Service>(), this.Resource("Archivo, Services"), properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };
                return model.QueryItems == null ? new PrintPreviewResult(model.Items, this.Resource("Archivo, Services"), printProperties) : new PrintPreviewResult(model.QueryItems.List<Service>(), this.Resource("Archivo, Services"), printProperties);
            }
            else
            {
                //ningun caso
            }
            return View("List", model);
        }

        public IList<ListAction> GetButtonDeleteDocument(Guid serviceID)
        {
            return new List<ListAction>
                       {
                        new ListAction("MultipleDeleteDocuments", "Quitar", this.Resource("Core, AlertDelete"), new {serviceId = serviceID})
                       };
        }

        public IList<ListAction> GetButtonDeleteContainer(Guid serviceID)
        {
            return new List<ListAction>
                       {
                        new ListAction("MultipleDeleteContainers", "Quitar", this.Resource("Core, AlertDelete"), new {serviceId = serviceID})
                       };
        }

        private static IList<ListAction> GetDocumentDropDownActions(string serviceId)
        {
            return new List<ListAction>()
                    {
                        new ListAction("PrestarDocumentos", "Prestar",new {serviceId = serviceId, controller = "Services"}),
                        new ListAction("DevolverDocumentos", "Devolver", new {serviceId = serviceId, controller = "Services"}),
                    };
        }

        private static IList<ListAction> GetContainerDropDownActions(string serviceId)
        {
            return new List<ListAction>()
                    {
                        new ListAction("PrestarContenedores", "Prestar",new {serviceId = serviceId, controller = "Services"}),
                        new ListAction("DevolverContenedores", "Devolver", new {serviceId = serviceId, controller = "Services"}),
                    };
        }

        [RequiresPermission("Edit")]
        public ActionResult PrestarDocumentos(string serviceId, string controller)
        {
            var estadoValues = ArchivoSettings.Current.EstadoPrestamoDoc;
            var estado = "";
            if(estadoValues!=null)
            {
                var values = estadoValues.Split(',');
                if(values.Count()>2)
                {
                    estado = values[2];
                }
            }
            customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var serviceDocumentselected = new List<ServiceDocumentState>();
            var service = ServiceService.GetService(serviceId);
            serviceDocumentselected.BindCheckBoxList("ids_check", this.ValueProvider, x => this.ServiceService.GetServiceDocumentState(service, x), this);
            int cont = 0;
            foreach (var serviceDocument in serviceDocumentselected)
            {
                if (serviceDocument.State.Equals("Solicitado"))
                {
                    var isAvalible = ServiceService.IsAvalibleToBorrowing((Document.Domain.Document)serviceDocument.Document, null);
                    if (isAvalible)
                    {
                        serviceDocument.State = "Realizado";
                        serviceDocument.Document.SetFieldValue(customFieldService.GetField("Doc.DatosUbicFisica.Estado"), estado);
                        serviceDocument.Document.SetFieldValue(customFieldService.GetField("Doc.DatosUbicFisica.FechaUltPrestamo"), DateTime.Now.ToString());
                        DocumentService.SaveDocument((Document.Domain.Document)serviceDocument.Document, false);
                        ServiceService.SetStateBorrowing((Document.Domain.Document)serviceDocument.Document, service);
                        cont++;
                    }
                    else
                    {
                        serviceDocument.State = "Rechazado";
                    }
                    ServiceService.SaveServiceDocumentState(serviceDocument);
                }
            }
            if (cont == 0)
            {
                TempData[MessageType.Error] = "Los documentos que está intentando prestar no se encuentran disponibles";
            }
            else
            {
                if (cont < serviceDocumentselected.Count)
                {
                    TempData[MessageType.Warning] = "Se prestaron (" + cont + ") documentos, de " + serviceDocumentselected.Count + " algunos de los documentos que está intentando prestar no se encuentran disponibles";
                }
                else
                {
                    TempData[MessageType.Success] = " Se prestaron (" + cont + ") documentos, de " +
                                                    serviceDocumentselected.Count + " con exito ";
                }
            }
            return RedirectToAction("EscogerDocumentos", "Services", new { Id = service.Code, area = "Archivo" });
        }

        [RequiresPermission("Edit")]
        public ActionResult PrestarContenedores(string serviceId, string controller)
        {
            var estadoValues = ArchivoSettings.Current.EstadoPrestamoDoc;
            var estado = "";
            if (estadoValues != null)
            {
                var values = estadoValues.Split(',');
                if (values.Count() > 2)
                {
                    estado = values[2];
                }
            }
            customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var serviceContainerselected = new List<ServiceContainerState>();
            var service = ServiceService.GetService(serviceId);
            serviceContainerselected.BindCheckBoxList("ids_check", this.ValueProvider, x => this.ServiceService.GetServiceContainerState(service, x), this);
            int cont = 0;

            //Toca incluir a mano los hijos porque el checkbox esta disabled
            var copiaServiceContainerselected = new List<ServiceContainerState>();
            foreach (var serviceContainer in serviceContainerselected)
            {
                copiaServiceContainerselected.Add(serviceContainer);
                if (serviceContainer.Container != null)
                {
                    copiaServiceContainerselected = ServiceService.GetStatesChildren(serviceContainer.Container, service, copiaServiceContainerselected);
                }
            }
            serviceContainerselected = copiaServiceContainerselected;
            foreach (var serviceContainer in serviceContainerselected)
            {
                if (serviceContainer.State.Equals("Solicitado"))
                {
                    if (serviceContainer.Container != null)
                    {
                        var isAvalible = ServiceService.IsContainerAvailableToBorrow(serviceContainer.Container, service);
                        if (isAvalible)
                        {
                            serviceContainer.State = "Realizado";
                            customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                            serviceContainer.Container.SetFieldValue(customFieldService.GetField("Cod.Almacen.Prestamo"), "true");
                            ArchivoService.SaveContainer(serviceContainer.Container, false);
                            var folder = ArchivoService.GetFolder(serviceContainer.Container);
                            if (folder != null)
                            {
                                var estadoValuesExpediente = ArchivoSettings.Current.EstadoPrestamoExp;
                                if (estadoValuesExpediente != null)
                                {
                                    var estadoExpediente = estadoValuesExpediente.Split(',');
                                    if (estadoExpediente.Count() > 2)
                                    {
                                        folder.SetFieldValue(customFieldService.GetField("Exp.UbicFisica.EstadoPrest"), estadoExpediente[2]);
                                        DocumentService.UpdateFolder(folder);
                                    }
                                }

                            }

                            var docsInContainer = serviceContainer.Container.Documents.ToList();
                            foreach (var documento in docsInContainer)
                            {
                                var serviceDocument = ServiceService.GetServiceDocumentState(service, documento.Id);
                                if (serviceDocument == null)
                                {
                                    serviceDocument = new ServiceDocumentState
                                    {
                                        Service = service,
                                        Document = documento,
                                        State = "Realizado",
                                        Code = service.Code,
                                        Name = "Doc. " + documento.Name
                                    };
                                }


                                documento.SetFieldValue(customFieldService.GetField("Doc.DatosUbicFisica.Estado"), estado);
                                documento.SetFieldValue(customFieldService.GetField("Doc.DatosUbicFisica.FechaUltPrestamo"),DateTime.Now.ToString());
                                DocumentService.SaveDocument(documento, false);
                                ServiceService.SetStateBorrowing(documento, service);
                                //Anteriormente solo se estaba marcando el documento como prestado pero no se estaba creando la relación
                                // con el servicio para que no lo listara. Pidieron que esto cambiara.
                                service.ServiceDocumentStates.Add(serviceDocument);
                                ServiceService.SaveServiceDocumentState(serviceDocument);
                            }
                            ServiceService.SetStateBorrowing(serviceContainer.Container, service);
                            cont++;
                        }
                        else
                        {
                            serviceContainer.State = "Rechazado";
                        }
                    }
                    else
                    {
                        var isAvalible = ServiceService.IsCaseFolderAvailableToBorrow(serviceContainer.FolderId, service);
                        if (isAvalible)
                        {
                            serviceContainer.State = "Realizado";
                            customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                            var folder = CaseFolderHelper.GetCaseFolder(serviceContainer.FolderId);
                            if (folder != null)
                            {
                                if (!folder.IsInactive)
                                {
                                    var caseFolder = DocumentService.GetCaseFolder(folder.Id);
                                    if (caseFolder != null)
                                    {
                                        var estadoValuesExpediente = ArchivoSettings.Current.EstadoPrestamoExp;
                                        if (estadoValuesExpediente != null)
                                        {
                                            var estadoExpediente = estadoValuesExpediente.Split(',');
                                            if (estadoExpediente.Count() > 2)
                                            {
                                                caseFolder.SetFieldValue(customFieldService.GetField("Exp.UbicFisica.EstadoPrest"), estadoExpediente[2]);
                                                caseFolder.SetFieldValue(customFieldService.GetField("Exp.UbicFisica.FechaUltAlmac"), DateTime.Now.ToString());
                                                DocumentService.UpdateFolder(caseFolder);
                                            }
                                        }
                                    }
                                }
                                ServiceService.SetStateBorrowing(folder.Id, service);
                            }
                            cont++;
                        }
                        else
                        {
                            serviceContainer.State = "Rechazado";
                        }
                    }

                    ServiceService.SaveServiceContainerState(serviceContainer);
                }
            }
            if (cont == 0)
            {
                TempData[MessageType.Error] = "Los contenedores/expedientes que está intentando prestar no se encuentran disponibles";
            }
            else
            {
                if (cont < serviceContainerselected.Count)
                {
                    TempData[MessageType.Warning] = "Se prestaron (" + cont + ") contenedores/expedientes de " + serviceContainerselected.Count + ", algunos de los contenedores/expedientes que está intentando prestar no se encuentran disponibles";
                }
                else
                {
                    TempData[MessageType.Success] = " Se prestaron (" + cont + ") contenedores/expedientes de " + serviceContainerselected.Count + " con exito ";
                }
            }
            return RedirectToAction("EscogerContenedores", new { Id=service.Code });
        }

        [RequiresPermission("Edit")]
        public ActionResult DevolverDocumentos(string serviceId, string controller)
        {
            var estadoValues = ArchivoSettings.Current.EstadoPrestamoDoc;
            var estado = "";
            if (estadoValues != null)
            {
                var values = estadoValues.Split(',');
                if (values.Count() > 2)
                {
                    estado = values[1];
                }
            }
            var serviceDocumentselected = new List<ServiceDocumentState>();
            var service = ServiceService.GetService(serviceId);
            serviceDocumentselected.BindCheckBoxList("ids_check", this.ValueProvider, x => this.ServiceService.GetServiceDocumentState(service, x), this);
            int cont = 0;
            foreach (var serviceDocument in serviceDocumentselected)
            {
                if (serviceDocument.State.Equals("Realizado"))
                {
                    serviceDocument.State = "Cerrado";
                    serviceDocument.Document.SetFieldValue(customFieldService.GetField("Doc.DatosUbicFisica.Estado"), estado);
                    serviceDocument.Document.SetFieldValue(customFieldService.GetField("Doc.DatosUbicFisica.FechaDevolucion"), DateTime.Now.ToString());
                    DocumentService.SaveDocument((Document.Domain.Document)serviceDocument.Document, false);
                    ServiceService.SetStateBorrowing((Document.Domain.Document)serviceDocument.Document, service);
                    cont++;
                    ServiceService.SaveServiceDocumentState(serviceDocument);
                }
            }
            if (cont == 0)
            {
                TempData[MessageType.Error] = "Los documentos que está intentando devolver no se encontraban prestados";
            }
            else
            {
                if (cont < serviceDocumentselected.Count)
                {
                    TempData[MessageType.Warning] = "Se devolvieron (" + cont + ") documentos, de " + serviceDocumentselected.Count + " algunos de los documentos que está intentando devolver no se encuentran prestados";
                }
                else
                {
                    TempData[MessageType.Success] = " Se devolvieron (" + cont + ") documentos, de " + serviceDocumentselected.Count + " con exito ";
                }
            }
            return RedirectToAction("EscogerDocumentos", "Services", new { Id = service.Code, area = "Archivo" });
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteDocuments(string serviceId)
        {
            var servicio = ServiceService.GetService(serviceId);
            var serviceDocumentsToDelete = new List<ServiceDocumentState>();
            var cont = 0;
            serviceDocumentsToDelete.BindCheckBoxList("ids_check", this.ValueProvider,x => this.ServiceService.GetServiceDocumentState(servicio, x), this);
            foreach (var serviceDocumento in serviceDocumentsToDelete)
            {
                if (!serviceDocumento.State.Equals("Realizado"))
                {
                    ServiceService.DeleteServiceDocumentState(serviceDocumento);
                    servicio.ServiceDocumentStates.Remove(serviceDocumento);
                    cont++;
                }
            }
            if (cont == 0)
                TempData[MessageType.Error] = "No se puedieron  borrar (" + serviceDocumentsToDelete.Count + ") documentos porque estos aún no han sido devueltos";
            else
            {
                if (cont < serviceDocumentsToDelete.Count())
                    TempData[MessageType.Warning] = "Se borraron (" + cont + ") documentos con exito, (" +
                                                    (serviceDocumentsToDelete.Count() - cont) +
                                                    ") documentos no fue posible borrarlos porque estos aún no han sido devueltos";
                else
                {
                    TempData[MessageType.Success] = "Se borraron (" + cont + ") documentos con exito";
                }

            }
            ServiceService.SaveService(servicio);
            return RedirectToAction("EscogerDocumentos", "Services", new { Id = servicio.Code, area = "Archivo" });
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteContainers(string serviceId)
        {
            var servicio = ServiceService.GetService(serviceId);
            var serviceContainersToDelete = new List<ServiceContainerState>();
            var cont = 0;
            serviceContainersToDelete.BindCheckBoxList("ids_check", this.ValueProvider,  x => this.ServiceService.GetServiceContainerState(servicio, x), this);
            //Toca incluir a mano los hijos porque el checkbox esta disabled
            var copiaServiceContainerselected = new List<ServiceContainerState>();
            foreach (var serviceContainer in serviceContainersToDelete)
            {
                copiaServiceContainerselected.Add(serviceContainer);
                if (serviceContainer.Container != null)
                {
                    copiaServiceContainerselected = ServiceService.GetStatesChildren(serviceContainer.Container,servicio, copiaServiceContainerselected);
                }
            }
            serviceContainersToDelete = copiaServiceContainerselected;
            foreach (var serviceContainer in serviceContainersToDelete)
            {
                if (!serviceContainer.State.Equals("Realizado"))
                {
                    if (serviceContainer.Container != null)
                    {
                        var serviceDocumentsState = ServiceService.FindAllServiceDocumentState(servicio, serviceContainer.Container);
                        foreach (var serviceDocumento in serviceDocumentsState)
                        {
                            if (!serviceDocumento.State.Equals("Realizado"))
                            {
                                ServiceService.DeleteServiceDocumentState(serviceDocumento);
                                servicio.ServiceDocumentStates.Remove(serviceDocumento);
                            }
                        }
                    }

                    ServiceService.DeleteServiceContainerState(serviceContainer);
                    servicio.ServiceContainerStates.Remove(serviceContainer);
                    cont++;
                }
            }
            if (cont == 0)
                TempData[MessageType.Error] = "No se puedieron  borrar (" + serviceContainersToDelete.Count + ") contenedores/expedientes porque estos aún no han sido devueltos";
            else
            {
                if (cont < serviceContainersToDelete.Count())
                    TempData[MessageType.Warning] = "Se borraron (" + cont + ") contenedores/expedientes con exito, (" +
                                                    (serviceContainersToDelete.Count() - cont) +
                                                    ") contenedores/expedientes no fue posible borrarlos porque estos aún no han sido devueltos";
                else
                {
                    TempData[MessageType.Success] = "Se borraron (" + cont + ") contenedores/expedientes con exito";
                }

            }
            ServiceService.SaveService(servicio);
            return RedirectToAction("EscogerContenedores", new { Id = servicio.Code });
        }
        
        [RequiresPermission("Edit")]
        public ActionResult DevolverContenedores(string serviceId, string controller)
        {
            customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var serviceContainerselected = new List<ServiceContainerState>();
            var service = ServiceService.GetService(serviceId);
            serviceContainerselected.BindCheckBoxList("ids_check", this.ValueProvider, x => this.ServiceService.GetServiceContainerState(service, x), this);
            int cont = 0;
            //Toca incluir a mano los hijos porque el checkbox esta disabled
            var copiaServiceContainerselected = new List<ServiceContainerState>();
            foreach (var serviceContainer in serviceContainerselected)
            {
                copiaServiceContainerselected.Add(serviceContainer);
                if (serviceContainer.Container != null)
                {
                    copiaServiceContainerselected = ServiceService.GetStatesChildren(serviceContainer.Container, service,copiaServiceContainerselected);
                }
            }
            serviceContainerselected = copiaServiceContainerselected;
            foreach (var serviceContainer in serviceContainerselected)
            {
                if (serviceContainer.State.Equals("Realizado"))
                {
                    serviceContainer.State = "Cerrado";
                    if (serviceContainer.Container != null)
                    {
                        ServiceService.SetStateBorrowing(serviceContainer.Container, service);
                    }
                    else
                    {
                        ServiceService.SetStateBorrowing(serviceContainer.FolderId, service);
                    }

                    cont++;
                    ServiceService.SaveServiceContainerState(serviceContainer);

                    if (serviceContainer.Container != null)
                    {
                        var serviceDocumentsState = ServiceService.FindAllServiceDocumentState(service, serviceContainer.Container);
                        ServiceService.DevolverDocumentos(serviceDocumentsState.ToList());
                        serviceContainer.Container.SetFieldValue(customFieldService.GetField("Cod.Almacen.Prestamo"), "false");
                        var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
                        archivoService.SaveContainer(serviceContainer.Container, true);
                    }
                    else
                    {
                        var estadoPrestamoValues = ArchivoSettings.Current.EstadoPrestamoDoc;
                        var estado = "";
                        if (estadoPrestamoValues != null)
                        {
                            var values = estadoPrestamoValues.Split(',');
                            if (values.Count() > 2)
                            {
                                estado = values[1];
                            }
                        }

                        customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

                        var folder = CaseFolderHelper.GetCaseFolder(serviceContainer.FolderId);
                        if (folder != null)
                        {
                            if (!folder.IsInactive)
                            {
                                var caseFolder = DocumentService.GetCaseFolder(folder.Id);
                                if (caseFolder != null)
                                {
                                    caseFolder.SetFieldValue(customFieldService.GetField("Exp.UbicFisica.EstadoPrest"), estado);
                                    caseFolder.SetFieldValue(customFieldService.GetField("Exp.UbicFisica.FechaUltAlmac"), DateTime.Now.ToString());
                                    DocumentService.UpdateFolder(caseFolder);
                                }
                            }
                        }
                    }
                }
            }
            if (cont == 0)
            {
                TempData[MessageType.Error] = "Los contenedores/expedientes que está intentando devolver no se encontraban prestados";
            }
            else
            {
                if (cont < serviceContainerselected.Count)
                {
                    TempData[MessageType.Warning] = "Se devolvieron (" + cont + ") contenedores/expedientes de " + serviceContainerselected.Count + ", algunos de los contenedores/expedientes que está intentando devolver no se encuentran prestados";
                }
                else
                {
                    TempData[MessageType.Success] = "Se devolvieron (" + cont + ") contenedores/expedientes de " + serviceContainerselected.Count + " con exito ";
                }
            }
            return RedirectToAction("EscogerContenedores", new { Id = service.Code });
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Close")]
        public ActionResult CloseService(ServiceFormViewModel model)
        {
            var service = ServiceService.GetService(model.Code);
            var validationMessage = ServiceService.CloseServiceValidation(service);
            if (string.IsNullOrEmpty(validationMessage))
            {
                ServiceService.CloseService(service, this);
            }
            else
            {
                TempData[MessageType.Error] = validationMessage;
            }
            return RedirectToAction("Show", "Services", new { Id = service.Code });
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("AvoidClousure")]
        public ActionResult OpenService(ServiceFormViewModel model)
        {
            ServiceService.OpenService(ServiceService.GetService(model.Code));
            return RedirectToAction("Show", "Services", new { Id = model.Code });
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Archive")]
        public ActionResult Archive(ServiceFormViewModel model)
        {
            var service = ServiceService.GetService(model.Item.Code);
            ServiceService.Archive(service);
            return RedirectToAction("Show", "Services", new { Id = service.Code });
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Archive")]
        public ActionResult Unarchive(ServiceFormViewModel model)
        {
            var service = ServiceService.GetService(model.Item.Code);
            ServiceService.UnArchive(service);
            return RedirectToAction("Show", "Services", new { Id = service.Code });
        }

        [RequiresPermission("View")]
        public JsonResult IsContainerAvaibleToBorrow(string serviceId, string containerId, string prefix)
        {
            var result = new List<object>();
            var containerService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var currentId = new Guid(containerId.Substring(prefix.Length + 1));
            var container = containerService.GetContainer(currentId);
            var service = ServiceService.GetService(serviceId);
            var state = false;
            var messages = string.Empty;
            var code = string.Empty;

            if (container != null)
            {
                var message = ServiceService.IsContainerAvailableToBorrowWithMessage(container, service);
                state = message.IsNullOrEmpty();
                messages = message;
                code = container.Code;
            }
            else
            {
                var message = ServiceService.IsCaseFolderAvailableToBorrowWithMessage(currentId, service);
                state = message.IsNullOrEmpty();
                messages = message;
                code = GetCodeCaseFolder(currentId);
            }
            result.Add(new
            {
                isOk = state,
                mensaje = messages,
                code = code
            });
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        
        private string GetCodeCaseFolder(Guid folderId)
        {
            var caseFolder = DocumentService.GetCaseFolder(folderId);
            if (caseFolder != null)
            {
                return caseFolder.Code;
            }
            else
            {
                var caseFolderI = CompressService.GetFolderCompressed(folderId);
                return caseFolderI != null ? caseFolderI.Code : string.Empty;
            }
        }

        [RequiresPermission("View")]
        public virtual ActionResult ExportToPdf(string serviceId)
        {
            var servicio = ServiceService.GetService(serviceId);
            return new PdfServiceGenerator(ServiceService, servicio, this);
        }

        private TransportSendResult SendMail(ServiceNotifyViewModel model, NotificationType notificationType)
        {
            var modelNotify = model as ServiceNotifyViewModel;
            var defaultSiteView = SiteService.GetDefaultSiteView()
                                  ?? HttpContext.Items[HttpContextKeys.SiteView] as SiteView
                                  ?? SiteViewHelpers.GetSiteViewFromUrl(HttpContext);
            var url = SiteViewHelpers.GetSiteViewUrl(HttpContext, defaultSiteView.Domain);
            string baseUrl = BaseUrlHelper.GetBaseUrl(HttpContext);
            var ruta = HttpContext.Request.Url.Authority.Split('/');
            var sender = new MailAddress(GlobalSettings.Current.Client, MailSettings.Current.MailingMail);
            TransportSendResult result = null;
            var isSuccess = false;
            switch (notificationType)
            {
                case NotificationType.Notify:
                    string genericText;
                    if (modelNotify.ServiceToNotify.Count() == 1)
                    {
                        genericText = this.Resource("Archivo, NotifyMailBody", GlobalSettings.Current.Client, modelNotify.ServiceToNotify[0].Name, string.Format("{0}Archivo/Services/Show/{1}", url, modelNotify.ServiceToNotify[0].Code));
                    }
                    else
                    {
                        modelNotify.Subject = this.Resource("Archivo, Subject");
                        var servicesLinks = modelNotify.ServiceToNotify.Aggregate(string.Empty, (current, service) => current +
                            string.Format("<a href=\"{0}Archivo/Services/Show/{1}\">{2}</a><br />", url, service.Code, service.Name));

                        genericText = this.Resource("Archivo, NotifyMailBody", GlobalSettings.Current.Client, servicesLinks);
                    }
                    var body = string.Format("{0}<br /><br />{1}", genericText, modelNotify.CustomMessage);
                    var notifyMessageData = new ServiceNotificationMessage(this.HttpContext, modelNotify.Subject, body, defaultSiteView.DefaultLanguage);
                    result = MessagingService.Send(sender, model.RecipientsMails, notifyMessageData, out isSuccess);
                    break;

                case NotificationType.SendByMail:
                   string sendText="";
                   if (modelNotify != null){ 

                       if (modelNotify.ServiceToNotify.Count() == 1)
                       {
                            sendText = this.Resource("Archivo, Subject", modelNotify.ServiceToNotify[0].Name);
                       }
                       var sendBody = string.Format("{0}<br />{1}", sendText, modelNotify.CustomMessage);
                       var sendMessageData = new SendServiceMessage(this.HttpContext, modelNotify.Subject, sendBody, modelNotify.ServiceToNotify,  Thread.CurrentThread.CurrentCulture.Name);
                       result = MessagingService.Send(sender, model.RecipientsMails, sendMessageData, out isSuccess);
                   }
                   break;
            }

            return result;
        }

        private PageInfo GetSendByMailPageInfo(FormViewModel<Service, Guid> model)
        {
            var pageInfo = new PageInfo
            {
                Header = this.Resource("Archivo, Service"),
                SubHeader = this.Resource("Archivo, Service"),
                Title = model.Item != null
                            ? this.Resource("Archivo, SendServiceSubject",
                                            model.Item.Name)
                            : this.Resource("Archivo, ServicesSend")
            };
            return pageInfo;
        }

        private void GetNotifyPageInfo(ServiceNotifyViewModel model)
        {
            switch (model.NotifyType)
            {
                case ServiceNotifyViewModel.NotificationType.Notify:
                    model.Subject = model.ServiceToNotify.Count == 1
                        ? this.Resource("Archivo, ServiceNotificationSubject", model.ServiceToNotify[0].Name)
                        : this.Resource("Archivo, ServiceNotification");
                    model.FormAction = "SendNotify";
                    model.PageInfo = GetNotificationPageInfo(model);
                    break;
                default:
                    model.FormAction = "SendServiceNotification";
                    model.Subject = model.ServiceToNotify.Count == 1
                        ? this.Resource("Archivo, SendServiceSubject", model.ServiceToNotify[0].Name)
                        : this.Resource("Archivo, ServicesSend");
                    model.PageInfo = GetSendByMailPageInfo(model);
                    break;
            }
        }

        private PageInfo GetNotificationPageInfo(FormViewModel<Service, Guid> model)
        {
            var pageInfo = new PageInfo
            {
                Header = this.Resource("Archivo, Service"),
                SubHeader = this.Resource("Archivo, Service"),
                Title = model.Item != null
                            ? this.Resource("Archivo, ServiceSubjectSend") + " " +
                              model.Item.Name
                            : this.Resource("Archivo, ServiceSubjectSend")
            };
            return pageInfo;
        }

        [RequiresPermission("Notify")]
        public ActionResult Notify(ServiceNotifyViewModel model)
        {
            var path = (HttpContext.Request.UrlReferrer != null) ? HttpContext.Request.UrlReferrer.LocalPath : null;
            model.SourcePath = path;
            model.NotifyType = ServiceNotifyViewModel.NotificationType.Notify;
            return NotifyAction(model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("Notify")]
        public ActionResult SendNotify(ServiceNotifyViewModel model)
        {
            return SendNotification(model, NotificationType.Notify);
        }

        [RequiresPermission("Send")]
        public ActionResult SendNotification(ServiceNotifyViewModel model)
        {
            model.NotifyType = ServiceNotifyViewModel.NotificationType.SendByMail;
            return NotifyAction(model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("Send")]
        public ActionResult SendServiceNotification(ServiceNotifyViewModel model)
        {
            return SendNotification(model, NotificationType.SendByMail);
        }

        private ActionResult NotifyAction(ServiceNotifyViewModel model)
        {
            if (model.Id != Guid.Empty)
            {
                model.Item = ServiceService.GetService(model.Id);
            }
            else
            {
                if (!string.IsNullOrEmpty(model.Code) && model.Code != Guid.Empty.ToString())
                {
                    model.Item = ServiceService.GetService(model.Code);
                }
            }
            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(Service), model.Id);
            }
            GetNotifyPageInfo(model);
            return View("Notify", model);
        }
        
        internal ActionResult SendNotification(ServiceNotifyViewModel model, NotificationType notificationType)
        {
            model.Validate(this);
            if (ModelState.IsValid)
            {
                var result = SendMail(model, notificationType);
                if (result.IsSuccess)
                {
                    TempData[MessageType.Success] = this.Resource("Archivo, SuccessNotify");
                    ServiceService.SaveNotificationLog(model.ServiceToNotify, model.RecipientsMails);
                    var user = UserService.GetUser(User.Identity.Name);
                    ServiceService.AfterServiceNotification(model.Item, model.Recipients, user);
                    if (model.ServiceToNotify.Count == 1)
                    {
                        return RedirectToAction("Show", new RouteValueDictionary { { "Id", model.ServiceToNotify[0].Code }, { "selectedTab", model.SelectedTab } });
                    }
                    var service = model.ServiceToNotify[0].Parent as StaticContent;
                    if (service != null)
                        return RedirectToAction("Show", "Services", new { Id = service.Code, area = "Archivo" });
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

        [RequiresPermission("Edit")]
        public ActionResult GetServiceContainersChildren(Guid containerId, Guid serviceId)
        {
            var service = ServiceService.GetService(serviceId);
            var container = ArchivoService.GetContainer(containerId);
            string hijos = ServiceService.GetHijosConcatenados(container, service, string.Empty);
            return Json(hijos);
        }

        [RequiresPermission("")]
        public JsonResult GetAllServices()
        {
            List<object> borrowList = new List<object>();
            var result = ServiceService.FindAllService().ToList();
            if (result.Any())
            {
                result = result.OrderBy(x => x.Name).ToList();
                foreach (var borrow in result)
                {
                    borrowList.Add(new { id = borrow.Id.ToString(), name = borrow.Name, code = borrow.Code });
                }
            }
            return Json(borrowList,JsonRequestBehavior.AllowGet);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult MassiveReturnContainers(ServiceFormViewModel model)
        {
            model.PageInfo = new PageInfo()
                                 {
                                     Title = "Devolución masiva de contenedores",
                                     Header = "Devolución masiva de contenedores"
                                 };
            model.ResultMessages = new List<string>();
            if (!model.ContainersCode.IsNullOrEmpty())
            {
                //En caso no venir separados por comoa(,) si no por saltos de linea, se reconoce por la forma  "&#13;&#10;
                var codigos = model.ContainersCode.Replace("&#13;&#10;", ",").Split(',');
                int linea = 0;
                int fin = model.initImport + model.batchSizeImport - 1;
                int importTotal = codigos.Length;
                int importCount = 0;
                this.SetMessage("(" + model.initImport + "-" + (fin <= importTotal ? fin : importTotal) + " / " + importTotal + ") Iniciando...", true);

                foreach (var codigo in codigos)
                {
                    linea++;
                    importCount++;
                    if (fin != 0 && (model.initImport > importCount)) continue;
                    if (fin != 0 && importCount > fin) break;
                    var container = ArchivoService.GetContainer(codigo.Trim());
                    if (container != null)
                    {
                        var service = ServiceService.GetService(container);
                        if (service != null)
                        {
                            //Toca incluir a mano los hijos porque si la caja se devuelve, toca devolver los hijos
                            var copiaServiceContainerselected = new List<ServiceContainerState>();
                            var serviceContainer = ServiceService.GetServiceContainerState(service, container.Id);
                            copiaServiceContainerselected.Add(serviceContainer);
                            copiaServiceContainerselected = ServiceService.GetStatesChildren(serviceContainer.Container,service, copiaServiceContainerselected);
                            ServiceService.DevolverContenedores(copiaServiceContainerselected);
                            SetMessage(string.Format("<strong>Linea {0}: </strong>: OK, Contenedor {1} devuelto exitosamente", linea, codigo));
                        }
                        else
                        {
                            SetMessage(string.Format("<strong>Linea {0}: </strong>: El contenedor {1} no se encuentra prestado.", linea, codigo));
                        }
                    }
                    else
                    {
                        SetMessage(string.Format("<strong>Linea {0}: </strong>: No existe un contenedor con código {1}.", linea, codigo));
                    }
                }
                model.Final = (importTotal <= fin || fin == 0);
                if(model.Final)
                    SetMessage(string.Format("Se han procesado un total de {0} contenedores.", importTotal), true);

                var result = new
                {
                    initial = model.initImport + model.batchSizeImport,
                    batchSizeValue = model.batchSizeImport,
                    final = model.Final
                };
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            return View("MassiveReturnContainers", model);
        }

        private void SetMessage(string message, bool stop = false)
        {
            var context = GlobalHost.ConnectionManager.GetHubContext<HubSerializer>();
            var _htmlMessage = "<p>" + message + "</p>";
            context.Clients.All.receiveNotification(_htmlMessage, stop);
        }
    }
}
