namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Common.Providers;
    using Adapting.Document.Workflow.Simulation;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Util;
    using Core.Application;
    using Core.Models.Workflow;
    using Core.Tasks;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Core.Workflow;
    using Domain;
    using Models;
    using Services;
    using Workflow;

    [ManagesEntity("CaseFolder")]
    [Area("Document")]
    public class CaseFolderWorkflowController : CommonController<CaseFolder, Guid, CaseFolderWorkflowListViewModel, CaseFolderWorkflowFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IDocumentSettings DocumentSettings { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public ITaskService TaskService { get; set; }

        protected override void OnList(CaseFolderWorkflowListViewModel model)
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

        protected override IList<RelatedActionsGroup> GetListRelatedActions(CaseFolderWorkflowListViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override IList<RelatedAction> GetListRightTabs(CaseFolderWorkflowListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(CaseFolderWorkflowListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override CaseFolder LoadItem(CaseFolderWorkflowFormViewModel model)
        {
            CaseFolder caseFolder;

            if (!string.IsNullOrEmpty(model.CaseFolderCode) && model.CaseFolderCode != Guid.Empty.ToString())
            {
                caseFolder = this.DocumentService.GetCaseFolder(model.CaseFolderCode);
                if (caseFolder != null)
                {
                    model.Id = caseFolder.Id;
                }
            }
            else
            {
                caseFolder = this.DocumentService.GetCaseFolder(model.Id);
            }

            return caseFolder;
        }

        protected override void LoadFormModelData(CaseFolderWorkflowFormViewModel model)
        {
            model.WorkflowLogs = WorkflowService.FindWorkflowLogs(model.Item).ToList();

            var workflowContext = new WorkflowContextBase() { Content = model.Item, User = HttpContext.User };

            var workflowTransitions = WorkflowService.GetWorkflowTransitions(HttpContext.User, model.Item, workflowContext);

            var actions = new List<RelatedAction>();

            foreach (var transitionInfo in workflowTransitions)
            {
                actions.Add(transitionInfo.GetWorkflowRelatedAction(model.Item, "Document, CaseFolder", "CaseFolderWorkflow", "Show", string.Empty));
            }

            model.AvailableWorkflowActions = actions;
        }

        protected override void OnNew(CaseFolderWorkflowFormViewModel model)
        {
        }

        protected override void OnEdit(CaseFolderWorkflowFormViewModel model)
        {
        }

        protected override void OnSave(CaseFolderWorkflowFormViewModel model, CaseFolder item)
        {
        }

        protected override void OnDelete(CaseFolderWorkflowFormViewModel model, CaseFolder item)
        {
        }

        protected override void OnShow(CaseFolderWorkflowFormViewModel model)
        {
            SimulationWorkFlow.CreateDirectoryConfigSimulation();

            // Si el workflow esta habilitado            
            var result = this.ValueProvider.GetValue("transition");

            if (DocumentSettings.HasCaseFolderWorkflow)
            {
                if (result != null)
                {
                    // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                    var workflowContext = new WorkflowContextBase(model.Item.WorkflowState, result.AttemptedValue, HttpContext.User)
                        {
                            Content = model.Item
                        };

                    var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item,
                                                                                       workflowContext);

                    if (transitionInfo != null && transitionInfo.GuardFails)
                    {
                        TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                    }
                }
            
                var workflow = WorkflowService.LoadWorkflow(model.Item);

                model.Workflow = model.Item.EntityType.AssociatedWorkflow;
                model.WorkflowName = model.Workflow != null ? model.Workflow.Name.SingleString : string.Empty;

                // Simulador BPMN
                SimulationWorkFlow.CreateBpmnSimulation(model.Workflow.WorkflowFile.Code);
                SimulationWorkFlow.CreateJsonSimulation(model.WorkflowLogs);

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

        protected override IList<ListAction> GetFormActions(CaseFolderWorkflowFormViewModel model)
        {
            var actions = new List<ListAction>();
                        
            if (model.Item.Parent != null && !model.Item.Parent.IsClosed && AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolder_ResetWorkflow" }))
            {
                actions.Add(new ListAction("ResetWorkflow", this.Resource("Workflow, ResetWorkflow"), this.Resource("Workflow, ResetWorkflowAlert"), new { Id = model.Item.Id }));
            }

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolder_Edit" }))
            {
                if (!model.Item.IsClosed)
                {
                    if (AuthorizationService.CheckStaticAccess("Edit", HttpContext.User, model.Item))
                    {
                        actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Code, Controller = "CaseFolders", area = "Document"}));
                    }

                    if (AuthorizationService.CheckStaticAccess("Delete", HttpContext.User, model.Item))
                    {
                        actions.Add(new ListAction("Delete", this.Resource("Core, Delete"),
                                                   this.Resource("Core, AlertDelete"), new { Id = model.Item.Id, Controller = "CaseFolders", area = "Document"}));
                    }

                    if (model.Item.IsArchived)
                    {
                        actions.Add(new ListAction("Unarchive", this.Resource("Document, Unarchive"),
                                                   new { Id = model.Item.Id, Controller = "CaseFolders", area = "Document" }));
                    }

                    // TODO :: implementar entrada de configuración de cerrar carpetas
                    if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolder_Close" }))
                    {
                        actions.Add(new ListAction("CloseCaseFolder", this.Resource("Document, CloseCaseFolder"),
                                                   new { Id = model.Item.Id, Controller = "CaseFolders", area = "Document" }));
                    }
                }
                else
                {
                    if (!model.Item.IsArchived &&
                        AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolder_Archive" }))
                    {
                        actions.Add(new ListAction("Archive", this.Resource("Document, Archive"),
                                                   this.Resource("Document, AlertArchiveFolder"),
                                                   new { Id = model.Item.Id, Controller = "CaseFolders", area = "Document" }));
                    }
                    else
                    {
                        if (model.Item.IsArchived)
                        {
                            actions.Add(new ListAction("Unarchive", this.Resource("Document, Unarchive"),
                                                       new { Id = model.Item.Id, Controller = "CaseFolders", area = "Document" }));
                        }
                    }
                }

                if (model.Item.IsClosed && !model.Item.IsRecord && (model.Item.Author == HttpContext.User.Identity.Name || AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolder_AvoidClousure" })))
                {
                    actions.Add(new ListAction("OpenCaseFolder", this.Resource("Document, AvoidClousure"), new { Id = model.Item.Id, Controller = "CaseFolders", area = "Document" }));
                }

            }
            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "FiscalClosure_FiscalClosure" }))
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
                actions.Add(new ListAction("ViewAndEditListDocuments", this.Resource("Document, ViewAndEditListDocuments"), new { Id = model.Item.Id, Controller = "CaseFolders", area = "Document" }));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(CaseFolderWorkflowFormViewModel model)
        {
            return new ListAction("Explore", this.Resource("Core, BackTo", this.Resource("Document, Browser").ToLower()), new { controller = "Browser", Id = model.Item.Parent != null ? model.Item.Parent.Id : Guid.Empty });
        }

        protected override IList<RelatedAction> GetFormRightTabs(CaseFolderWorkflowFormViewModel model)
        {
            return CaseFoldersController.GetCaseFolderFormRightTabs(this, model.Item, DocumentTabs.Workflow);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(CaseFolderWorkflowFormViewModel model)
        {
            var showTabMetadata = CustomFieldService.SomeSchemaAvailable(model.Item.EntityType);

            return CaseFoldersController.GetLeftTabs(this, model.Item, showTabMetadata);
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(CaseFolderWorkflowFormViewModel model)
        {
            return CaseFoldersController.GetCaseFolderCommonOperations(this, model.Item);
        }

        protected override PageInfo GetPageInfo(CaseFolderWorkflowFormViewModel model)
        {
            var pageInfo = new PageInfo
                    {
                        Title = this.Resource("Document, CaseFolder") + "," + model.Item.Name,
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
        public ActionResult Confirmation(string itemId, string transition, string nextState, string itemCode)
        {
            var caseFolder = DocumentService.GetCaseFolder(new Guid(itemId));

            var urlReferer = string.Empty;

            var Code = string.IsNullOrWhiteSpace(itemCode) ? caseFolder.Code : itemCode;

            if (this.HttpContext != null && this.HttpContext.Request.UrlReferrer != null)
            {
                // Obtenemos la url donde tenemos que volver, quitando el parámetro transition para que no vuelva a validar las guardas de la transición ya ejecutada
                urlReferer = this.HttpContext.Request.UrlReferrer.PathAndQuery.Replace("transition=", string.Empty);
            }

            if (transition.EndsWith("@"))
                return ExecuteWorkflow(new Guid(itemId), transition, caseFolder.WorkflowState, "", urlReferer, itemCode);

            var model = new WorkflowConfirmationModel
            {
                ItemId = new Guid(itemId),
                ItemName = caseFolder.Title.SingleString,
                ItemCode = itemCode,
                TransitionName = transition,
                CurrentState = caseFolder.WorkflowState,
                NextState = nextState,
                UrlReferer = urlReferer,
                Cultures = GlobalSettings.Current.AvailableCultures,
                PageInfo = new PageInfo { Title = caseFolder.Title.SingleString }
            };

            return View("Confirmation", model);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs("POST")]
        public ActionResult ExecuteWorkflow(Guid itemId, string transition, string state, string comments, string urlReferer, string itemCode)
        {
            var caseFolder = DocumentService.GetCaseFolder(itemId);

            caseFolder.DateModified = DateTime.Now.ToUniversalTime(); 

            var context = new WorkflowContextBase(state, transition, HttpContext.User)
                              {
                                  Content = caseFolder,
                                  Comments = new CultureString(CultureInfo.CurrentUICulture.Name, comments)
                              };

            var oldState = caseFolder.WorkflowState;

            // Por si el código del documento cambia
            var oldDocCode = string.IsNullOrWhiteSpace(itemCode) ? caseFolder.Code : itemCode;

            var result = WorkflowService.ExecuteWorkflow(caseFolder, context);

            // Por si el código del documento cambia
            urlReferer = ChangeUrlCaseFolderCode(oldDocCode, caseFolder.Code, urlReferer);

            //Cambia el modo editar del expediente cuando esta cerrado
            if(caseFolder.IsClosed && urlReferer.Contains("/Edit/")) urlReferer = (urlReferer.Contains('?') ? urlReferer.Remove(urlReferer.IndexOf('?')) : urlReferer).Replace("/Edit/","/Contents/");

            string messageType;
            string message;
            string infoSc = caseFolder != null ? $"Code:({caseFolder?.Code}) - id ({caseFolder.Id })" : string.Empty;

            if (result.IsSuccess)
            {
                messageType = MessageType.Success;

                message = this.Resource("Document, UpdatedState", caseFolder.Title.SingleString, this.Resource("Workflow, " + oldState).SanitizeWorkflow(), this.Resource("Workflow, " + caseFolder.WorkflowState).SanitizeWorkflow());

                if (!string.IsNullOrEmpty(result.Message))
                {
                    message = result.Message;
                }

                LogError(message, context.Transition, infoSc);
            }
            else
            {
                messageType = MessageType.Error;
                message = !string.IsNullOrEmpty(result.Message) ? result.Message : this.Resource("Document, UpdatedStateError");

                LogError(message, context.Transition, infoSc);
            }

            TempData[messageType] = message;

            return Redirect(urlReferer);
        }

        private void LogError(string msgError, string nameTransition, string infoDoc = "")
        {
            try
            {

                var directoryApp = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"),
                $@"Logs\TransiccionesAbox\{DateTime.Now.Year.ToString("0000")}\{DateTime.Now.Month.ToString("00")}\{DateTime.Now.Day.ToString("00")}\{nameTransition}");

                if (!Directory.Exists(directoryApp))
                    Directory.CreateDirectory(directoryApp);

                if (!string.IsNullOrEmpty(directoryApp))
                {
                    using (var globalLog = new StreamWriter($"{directoryApp}/workflow.log", true))
                    {
                        msgError = $"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")} => {infoDoc} => {msgError}\n ";
                        globalLog.WriteLine(msgError);
                    }
                }

            }
            catch (Exception e)
            {
            }
        }

        private static string ChangeUrlCaseFolderCode(string oldDocCode, string newCode, string urlReferer)
        {
            if (oldDocCode != newCode)
            {
                string newUrl = string.Empty;
                string[] strings = urlReferer.Split('/');

                for (int index = 0; index < strings.Length; index++)
                {
                    if (index == strings.Length - 1)
                    {
                        newUrl += string.Format("{0}", strings[index].Replace(oldDocCode, newCode));
                    }
                    else
                    {
                        newUrl += string.Format("{0}/", strings[index]);
                    }
                }

                urlReferer = newUrl;
            }

            return urlReferer;
        }

        /// <summary>
        /// Cambia el estado del documento a un estado inicial del workflow
        /// </summary>        
        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("ResetWorkflow")]
        public ActionResult ResetWorkflow(CaseFolderWorkflowFormViewModel model)
        {
            var isValid = !(model.Id == Guid.Empty);            

            if(isValid)
            {            
                DocumentService.ResetWorkflowCasefolder(model.Item, model.Id);
            }

            return RedirectToAction("Show", "CaseFolderWorkflow", new { Id = model.Id, area = "Document" });
        }

        /// <summary>
        /// Obtiene un estado inicial según un tipo documental
        /// </summary>
        [RequiresPermission("View")]
        public ActionResult GetInitialState(Guid caseFolderTypeId)
        {
            var caseFolderType = DocumentService.GetCaseFolderType(caseFolderTypeId);

            if (caseFolderType != null)
            {
                var caseFolder = new CaseFolder
                {
                    EntityType = caseFolderType
                };

                var statesInfo = WorkflowService.GetAllPossibleInitialStates(caseFolder);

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
            var route = CaseFolderWorkflowController.LoadCsvRouteDescriptions("ConfirmationWorkflowDescription");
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
        //Funcion que lee el app.setings y retorna el fichero de acuerdo a una key en especifico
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
