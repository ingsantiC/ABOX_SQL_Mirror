using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Archivo.Workflow;
using Adapting.Common.Attributes;
using Adapting.Common.Culture;
using Adapting.Common.Interfaces;
using Adapting.Common.Util;
using Adapting.Core.Application;
using Adapting.Core.Models.Workflow;
using Adapting.Core.Tasks;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Core.Web.Settings;
using Adapting.Core.Workflow;
using Adapting.Document;
using Adapting.Document.Domain;

namespace Adapting.Archivo.Controllers
{
    [ManagesEntity("Service")]
    [Area("Archivo")]
    public class ServiceWorkflowController: CommonController<Service, Guid, ServiceWorkflowListViewModel, ServiceWorkflowFormViewModel>
    {
        public IServiceService ServiceService { get; set; }
        public IDocumentSettings DocumentSettings { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public ITaskService TaskService { get; set; }

        protected override void OnList(ServiceWorkflowListViewModel model)
        {

        }

        protected override IViewFilter<Service> BindFilter()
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

        protected override IList<RelatedActionsGroup> GetListRelatedActions(ServiceWorkflowListViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override IList<RelatedAction> GetListRightTabs(ServiceWorkflowListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ServiceWorkflowListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Service LoadItem(ServiceWorkflowFormViewModel model)
        {
            if (!string.IsNullOrEmpty(model.CaseFolderCode) && model.CaseFolderCode != Guid.Empty.ToString())
            {
                var service = this.ServiceService.GetService(model.Code);
                if (service == null)
                {
                    return null;
                }
                model.Id = service.Id;
                return service;
            }
            return ServiceService.GetService(model.Id);
        }

        protected override void LoadFormModelData(ServiceWorkflowFormViewModel model)
        {
            model.WorkflowLogs = WorkflowService.FindWorkflowLogs(model.Item).ToList();
            var workflowContext = new ServiceWorkflowContext(model.Item, HttpContext.User);
            var workflowTransitions = WorkflowService.GetWorkflowTransitions(HttpContext.User, model.Item, workflowContext);
            var actions = new List<RelatedAction>();
            foreach (var transitionInfo in workflowTransitions)
            {
                actions.Add(transitionInfo.GetWorkflowRelatedAction(model.Item, "Archivo, Service", "ServiceWorkflow", "Show", string.Empty));
            }
            model.AvailableWorkflowActions = actions;
        }

        protected override void OnNew(ServiceWorkflowFormViewModel model)
        {
        }

        protected override void OnEdit(ServiceWorkflowFormViewModel model)
        {
        }

        protected override void OnSave(ServiceWorkflowFormViewModel model, Service item)
        {
        }

        protected override void OnDelete(ServiceWorkflowFormViewModel model, Service item)
        {
        }

        protected override void OnShow(ServiceWorkflowFormViewModel model)
        {
            //// Si el workflow esta habilitado            
            var result = this.ValueProvider.GetValue("transition");
            if (DocumentSettings.HasCaseFolderWorkflow)
            {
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

                var workflow = WorkflowService.LoadWorkflow(model.Item);
                model.Workflow = model.Item.EntityType.AssociatedWorkflow;
                model.WorkflowName = model.Workflow != null ? model.Workflow.Name.SingleString : string.Empty;

                if (workflow == null)
                {
                    TempData[MessageType.Info] = model.WorkflowName;
                }
                else
                {
                    if (!WorkflowService.IsValidState(model.Item, workflow))
                    {
                        TempData[MessageType.Error] = this.Resource("Workflow, NotValidState");
                    }
                }
            }
        }

        protected override IList<ListAction> GetFormActions(ServiceWorkflowFormViewModel model)
        {
            var actions = new List<ListAction>();
            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Service_ResetWorkflow" }))
            {
                actions.Add(new ListAction("ResetWorkflow", this.Resource("Workflow, ResetWorkflow"), this.Resource("Workflow, ResetWorkflowAlert"), new { Id = model.Item.Id }));
            }
            return actions;
        }

        protected override ListAction GetCancelAction(ServiceWorkflowFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel", this.Resource("Archivo, Service").ToLower()), new { controller = "Services"});
        }

        protected override IList<RelatedAction> GetFormRightTabs(ServiceWorkflowFormViewModel model)
        {
            return ServicesController.GetServiceFormRightTabs(this, model.Item, DocumentTabs.Workflow);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ServiceWorkflowFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                        new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Services",new {Id=model.Code, entity="casefolder"}),string.Empty)
                                     };
            if (CustomFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                relatedActions.Add(new RelatedAction(this.Resource("Core, Metadatas"), this.Url.Action("Show", "Services", new { Id = model.Code, selectedTab = "tabMetadata" }), string.Empty));
            }
            return relatedActions;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ServiceWorkflowFormViewModel model)
        {
            return ServicesController.GetServiceCommonOperations(this, model.Item);
        }

        protected override PageInfo GetPageInfo(ServiceWorkflowFormViewModel model)
        {
            var pageInfo = new PageInfo
                    {
                        Title = this.Resource("Archivo, Service") + "," + model.Item.Name,
                    };
            return pageInfo;
        }

        /// <summary>
        /// Acción previa al cambio de estado del workflow (Lleva a página de confirmación / solicitud datos para ejecución)
        /// </summary>
        /// <param name="itemId"></param>
        /// <param name="transition"></param>
        /// <param name="nextState"></param>
        /// <returns></returns>
        [RequiresPermission("Edit")]
        public ActionResult Confirmation(string itemId, string transition, string nextState)
        {
            var service = ServiceService.GetService(new Guid(itemId));
            var urlReferer = string.Empty;
            if (this.HttpContext != null && this.HttpContext.Request.UrlReferrer != null)
            {
                urlReferer = this.HttpContext.Request.UrlReferrer.LocalPath;
            }
            var model = new WorkflowConfirmationModel
            {
                ItemId = new Guid(itemId),
                ItemName = service.Name,
                TransitionName = transition,
                CurrentState = service.WorkflowState,
                NextState = nextState,
                UrlReferer = urlReferer,
                Cultures = GlobalSettings.Current.AvailableCultures,
                PageInfo = new PageInfo { Title = service.Name }
                
            };
            return View("Confirmation", model);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs("POST")]
        public ActionResult ExecuteWorkflow(Guid itemId, string transition, string state, string comments, string urlReferer)
        {
            var service = ServiceService.GetService(itemId);
            var context = new ServiceWorkflowContext(state, transition, service, HttpContext.User)
                              {
                                  Comments = new CultureString(CultureInfo.CurrentUICulture.Name, comments)
                              };

            var oldState = service.WorkflowState;
            var result = WorkflowService.ExecuteWorkflow(service, context);
            string messageType;
            string message;
            if (result.IsSuccess)
            {
                messageType = MessageType.Success;
                message = this.Resource("Document, UpdatedState", service.Name, this.Resource("Workflow, " + oldState).SanitizeWorkflow(), this.Resource("Workflow, " + service.WorkflowState).SanitizeWorkflow());
                if (!string.IsNullOrEmpty(result.Message))
                {
                    message = result.Message;
                }
            }
            else
            {
                messageType = MessageType.Error;
                message = !string.IsNullOrEmpty(result.Message) ? result.Message : this.Resource("Document, UpdatedStateError");
            }
            TempData[messageType] = message;
            return Redirect(urlReferer);
        }

        /// <summary>
        /// Camiba el estado del documento a un estado inicial del workflow
        /// </summary>        
        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("ResetWorkflow")]
        public ActionResult ResetWorkflow(ServiceWorkflowFormViewModel model)
        {
            if (model.Id != Guid.Empty)
            {
                var statesInfo = WorkflowService.GetAllPossibleInitialStates(model.Item);
                if (statesInfo != null && statesInfo.Count > 0)
                {
                    // Eliminamos los logs anteriores sobre cambios de estado
                    foreach (var log in WorkflowService.FindWorkflowLogs(model.Item))
                    {
                        WorkflowService.DeleteWorkflowLog(log);
                    }
                    // Eliminamos tareas asociadas al documento
                    foreach (var task in TaskService.FindAllTasks().Where(x => x.SourceId == model.Item.Id))
                    {
                        TaskService.DeleteTask(task);
                    }
                    // Actualizamos expediente
                    model.Item.WorkflowState = statesInfo[0].StateName;
                    model.Item.WorkflowStateDate = DateTime.Now;
                    ServiceService.SaveService(model.Item);
                    // Guardamos log del cambio del nuevo estado
                    var workflowLog = new WorkflowLog
                    {
                        DateState = DateTime.Now.ToUniversalTime(),
                        PreviousState = null,
                        CurrentState = statesInfo[0].StateName,
                        TargetId = model.Id,
                        TransitionName = string.Empty,
                        UserName = HttpContext.User.Identity.Name,
                        Comments = new CultureString("es-ES", "Estado inicial")
                    };
                    WorkflowService.SaveWorkflowLog(workflowLog);
                }
            }
            return RedirectToAction("Show", "ServiceWorkflow", new { Id = model.Item.Code, area = "Archivo" });
        }

        /// <summary>
        /// Obtiene un estado inicial según un tipo documental
        /// </summary>
        [RequiresPermission("View")]
        public ActionResult GetInitialState(Guid serviceTypeId)
        {
            var serviceType = ServiceService.GetServiceType(serviceTypeId);
            if (serviceType != null)
            {
                var service = new Service
                {
                    EntityType = serviceType
                };
                var statesInfo = WorkflowService.GetAllPossibleInitialStates(service);
                if (statesInfo != null && statesInfo.Count > 0)
                {
                    return Json(string.Format("{0},{1}", this.Resource(statesInfo[0].GetStateName()).SanitizeWorkflow(), statesInfo[0].StateName));
                }
            }
            return Json(",");
        }

        //Funcion que le el contenido de un fichero csv para mostrarlo dentro de un combobox
        //Ticket #5151
        public static List<SelectListItem> ReadDescriptions()
        {
            List<SelectListItem> s1 = new List<SelectListItem>();
            var route = ServiceWorkflowController.LoadCsvRouteDescriptions("ConfirmationWorkflowDescription");
            switch (route)
            {
                case "1":
                    s1.Add(new SelectListItem { Value = "Error", Text = "Ardvertencia : No existen entradas de configuración" });
                    break;
                case "2":
                    s1.Add(new SelectListItem { Value = "Error", Text = "Ardvertencia : No existe una entrada de configuración en appSettings.config para la clave ConfirmationWorkflowDescription" });
                    break;
                case "3":
                    s1.Add(new SelectListItem { Value = "Error", Text = "Ardvertencia : No existe una entrada de configuración en appSettings.config para la clave ConfirmationWorkflowDescription" });
                    break;
                case "4":
                    s1.Add(new SelectListItem { Value = "Error", Text = "Ardvertencia : El fichero de configuración no existe" });
                    break;
                default:
                    string[] lines = System.IO.File.ReadAllLines(route);
                    int i = 1;
                    foreach (string line in lines)
                    {
                        if (i != 1)
                        {
                            string[] Separador = line.Split(';');
                            s1.Add(new SelectListItem { Value = Separador[1], Text = Separador[0].ToUpper() });
                        }
                        i++;
                    }
                    break;
            }
            return s1;
        }
        //Funcion que le el contenido de un fichero csv para mostrarlo dentro de un combobox
        //Ticket #5151
        public static string LoadCsvRouteDescriptions(string Key)
        //------------------------------------Retorna la ruta del fichero de configuracion de la llave anteriormente ingresa------------------------------------------------------------------------------------------
        {
            var appSettings = ConfigurationManager.AppSettings;
            if (!appSettings.HasKeys())
            {
                return "1";
            }
            var keyvalues = appSettings.GetValues(Key);
            if (keyvalues == null)
            {
                return "2";
            }
            var customSetting = keyvalues[0];
            if (customSetting == null)
            {
                return "3";
            }
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileRoute = Path.Combine(baseDirectory, customSetting);
            if (!System.IO.File.Exists(fileRoute))
            {
                return "4";
            }
            return fileRoute;
        }
    }

}
