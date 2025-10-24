namespace Adapting.Document.Controllers
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Util;
    using Core.Models.Workflow;
    using Core.Tasks;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Core.Workflow;
    using Services;
    using Common.Attributes;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Domain;
    using System;
    using Models;
    using Core.Web.Extensions;
    using Adapting.Core.Membership;
    using Adapting.Core.Contents;
    using Adapting.Document.Workflow.Simulation;
    using System.Configuration;
    using System.IO;
    using Adapting.Common.Providers;
    using Adapting.Core.Web.Helpers;
    using System.Text.RegularExpressions;

    [ManagesEntity("Document")]
    [Area("Document")]
    public class DocumentWorkflowController : CommonController<Document, Guid, DocumentWorkflowListViewModel, DocumentWorkflowFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IDocumentSettings DocumentSettings { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public ITaskService TaskService { get; set; }

        protected override void OnList(DocumentWorkflowListViewModel model)
        {

        }

        protected override IViewFilter<Document> BindFilter()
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

        protected override IList<RelatedActionsGroup> GetListRelatedActions(DocumentWorkflowListViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override IList<RelatedAction> GetListRightTabs(DocumentWorkflowListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(DocumentWorkflowListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Document LoadItem(DocumentWorkflowFormViewModel model)
        {
            Document document;

            if (!string.IsNullOrEmpty(model.DocumentCode))
            {
                document = string.IsNullOrEmpty(model.DocumentVersion) ? DocumentService.GetActiveDocumentVersionByCode(model.DocumentCode) : DocumentService.GetDocumentByCodeAndVersion(model.DocumentCode, model.DocumentVersion);
                model.Id = document.Id;
            }
            else
            {
                document = DocumentService.GetDocument(model.Id);
            }

            return document;
        }

        protected override void LoadFormModelData(DocumentWorkflowFormViewModel model)
        {
            model.WorkflowLogs = WorkflowService.FindWorkflowLogs(model.Item).ToList();

            var workflowContext = new WorkflowContextBase
            {
                User = HttpContext.User,
                Content = model.Item
            };

            var workflowTransitions = WorkflowService.GetWorkflowTransitions(HttpContext.User, model.Item,
                                                                             workflowContext);

            var actions = new List<RelatedAction>();

            foreach (var transitionInfo in workflowTransitions)
            {
                actions.Add(transitionInfo.GetWorkflowRelatedAction(model.Item, "Document, Document",
                                                        "DocumentWorkflow", "Show", string.Empty));
            }

            model.AvailableWorkflowActions = actions;
        }

        protected override void OnNew(DocumentWorkflowFormViewModel model)
        {

        }

        protected override void OnEdit(DocumentWorkflowFormViewModel model)
        {

        }

        protected override void OnSave(DocumentWorkflowFormViewModel model, Document item)
        {

        }

        protected override void OnDelete(DocumentWorkflowFormViewModel model, Document item)
        {

        }
       
        protected override void OnShow(DocumentWorkflowFormViewModel model)
        {
            SimulationWorkFlow.CreateDirectoryConfigSimulation();

            var result = this.ValueProvider.GetValue("transition");

            if (DocumentSettings.HasDocumentWorkflow)
            {
                if (result != null)
                {
                    // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                    var workflowContext = new WorkflowContextBase
                    {
                        User = HttpContext.User,
                        Content = model.Item
                    };

                    var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item, workflowContext);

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
            
            model.CanChangeDocumentTypeOnHolder = DocumentSettings.ChangeDocTypeOnHolder;
        }

        protected override IList<ListAction> GetFormActions(DocumentWorkflowFormViewModel model)
        {
            var actions = new List<ListAction>();

            var isParentClosed = false;

            var folder = model.Item.Parent as Folder;

            if (folder != null && folder.IsClosed)
            {
                isParentClosed = true;
            }

            if (!isParentClosed && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_ResetWorkflow" }))
            {
                actions.Add(new ListAction("ResetWorkflow", this.Resource("Workflow, ResetWorkflow"), this.Resource("Workflow, ResetWorkflowAlert"), new { Id = model.Item.Id }));
            }

            // Si el documento no esta bloqueado, o el que lo ha bloqueado es el usuario actual Y tiene permiso para editar
            if ((!model.Item.IsLocked || model.Item.LockedBy == HttpContext.User.Identity.Name || (HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser)))
                && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit" }) && AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, model.Item)
                && (model.Item.Parent != null && model.Item.Parent as Folder != null && !(model.Item.Parent as Folder).IsClosed)) // No pertenece a un expediente o carpeta cerrada
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Code, version = model.Item.VersionLabel, Controller = "Documents", area = "Document" }));

                AddViewAndEditAction(model.Item, actions);
            }

            if (/*!model.Item.IsRecord &&*/ !model.Item.Folder.IsClosed)
            {
                if (model.Item.IsLocked && ((AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Unlock" }) || model.Item.LockedBy == HttpContext.User.Identity.Name || HttpContext.User.IsInRole(Role.Admin)) || (HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser))))
                {
                    actions.Add(new ListAction("UnLock", this.Resource("Document, UnLock"), new { Id = model.Item.Code, Controller = "Documents", area = "Document" }));
                }
                else
                {
                    if (!model.Item.IsLocked && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Lock" }) && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit" }))
                    {
                        actions.Add(new ListAction("Lock", this.Resource("Document, Lock"), new { Id = model.Item.Code, Controller = "Documents", area = "Document" }));
                    }
                }
            }

            if (DocumentSettings.HasRecords)
            {
                if (!model.Item.IsRecord && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_ConvertToRecord" }))
                {
                    if (((DocumentType)model.Item.EntityType).Record && !model.Item.IsDraft)
                    {
                        actions.Add(new ListAction("DocumentToRecord", this.Resource("Document, ConvertToRercord"), this.Resource("Document, ConvertToRecordAlert"), new { Id = model.Item.Code, Controller = "Documents", area = "Document" }));
                    }
                }
                else
                {
                    if (model.Item.IsRecord && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit", "Document_AvoidRecord" }, AccessCheckOperators.And) && !model.Item.Folder.IsClosed)
                    {
                        actions.Add(new ListAction("RecordToDocument", this.Resource("Document, AvoidRecord"), new { Id = model.Item.Code, Controller = "Documents", area = "Document" }));
                    }
                }
            }

            if (!model.Item.IsDraft && !model.Item.IsRecord && !model.Item.IsArchived && !model.Item.Folder.IsClosed &&
                (!model.Item.IsLocked || (model.Item.IsLocked && model.Item.LockedBy == HttpContext.User.Identity.Name))  // Y no esta bloqueado
                && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner)
                    || HttpContext.User.Identity.Name == model.Item.Author || AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Edit"})))
            //&& AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_ConvertToDraft" }))  // Y tengo permiso                
            {
                actions.Add(new ListAction("ConvertToDraft", this.Resource("Document, ConvertToDraft"), this.Resource("Document, ConvertToDraftAlert"), new { Id = model.Item.Code, Controller = "Documents", area = "Document" }));
            }

            if (HttpContext.User.IsInRole(Role.SuperUser) || (!model.Item.Folder.IsClosed && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_Delete" }) && AuthorizationService.CheckStaticAccess("Delete", HttpContext.User, model.Item)))
            {
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), string.Format("{0} {1} {2}", this.Resource("Core, AlertDelete"), this.Resource("Document, AlertReferences"), this.Resource("Core, AlertTasks")), new { Id = model.Item.Code, Controller = "Documents", area = "Document" }));
            }

            return actions;
        }
        private void AddViewAndEditAction(Document document, List<ListAction> actions)
        {
            var mainFileType = DocumentService.ShowViewAndEditButton(document);
            var actionToPerfom = string.Empty;

            switch (mainFileType)
            {
                case DocumentMainFileType.Swf:
                    actionToPerfom = "ViewAndEditFlash";
                    break;
                case DocumentMainFileType.Tif:
                case DocumentMainFileType.Mht:
                case DocumentMainFileType.Mail:
                case DocumentMainFileType.Pdf:
                    actionToPerfom = "ViewAndEditPdf";
                    break;
                case DocumentMainFileType.Image:
                    actionToPerfom = "ViewAndEditImage";
                    break;
                case DocumentMainFileType.PlainText:
                    actionToPerfom = "ViewAndEditPlainText";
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
            if (actionToPerfom != string.Empty)
            {
                actions.Add(new ListAction(actionToPerfom, this.Resource("Core, ViewAndEdit"), new { Id = document.Code, Controller = "Documents", area = "Document" }));
            }

        }

        protected override ListAction GetCancelAction(DocumentWorkflowFormViewModel model)
        {
            if (model.Item != null && model.Item.Parent != null)
            {
                if (typeof(CaseFolder).IsAssignableFrom(model.Item.Parent.GetType()))
                {
                    return new ListAction("Contents", this.Resource("Core, BackTo", this.Resource("Document, Browser").ToLower()), new { controller = "CaseFolders", Id = model.Item.Parent != null ? model.Item.Parent.Id : Guid.Empty });
                }
            }

            return new ListAction("Explore", this.Resource("Core, BackTo", this.Resource("Document, Browser").ToLower()), new { controller = "Browser", Id = model.Item.Parent != null ? model.Item.Parent.Id : Guid.Empty });
        }

        protected override IList<RelatedAction> GetFormRightTabs(DocumentWorkflowFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>();

            foreach (var action in DocumentsController.GetDocumentFormRightTabs(this,model.Item, DocumentTabs.Workflow))
            {
                relatedActions.Add(action);
            }

            return relatedActions;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(DocumentWorkflowFormViewModel model)
        {
            var showTabMetadata = CustomFieldService.SomeSchemaAvailable(model.Item.EntityType);

            return DocumentsController.GetLeftTabs(this, model.Item, showTabMetadata);
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(DocumentWorkflowFormViewModel model)
        {
            return DocumentsController.GetDocumentCommonOperations(this, model.Item, this.HttpContext.User.Identity.Name);
        }

        protected override PageInfo GetPageInfo(DocumentWorkflowFormViewModel model)
        {
            return new PageInfo
                               {
                                   Title = this.Resource("Document, Document") + "," + model.Item.Title.ToString(),
                                   Header = "HomeDocument",
                                   Crumbs = new List<ListAction>
                                                {
                                                    new ListAction(this.Resource("Document, Documents"), "Explore", new { Controller = "Browser", Id = model.Item.Parent.Id})
                                                }
                               };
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
            var document = DocumentService.GetDocument(new Guid(itemId));

            var urlReferer = string.Empty;

            var Code = string.IsNullOrWhiteSpace(itemCode) ? document.Code : itemCode;

            if (this.HttpContext != null && this.HttpContext.Request.UrlReferrer != null)
            {
                // Obtenemos la url donde tenemos que volver, quitando el parámetro transition para que no vuelva a validar las guardas de la transición ya ejecutada
                urlReferer = this.HttpContext.Request.UrlReferrer.PathAndQuery.Replace("transition=", string.Empty);
            }

            if (transition.EndsWith("@"))
                return ExecuteWorkflow(new Guid(itemId), transition, document.WorkflowState, "", urlReferer, itemCode);


            var model = new WorkflowConfirmationModel
            {
                ItemId = new Guid(itemId),
                ItemName = document.Title.SingleString,
                ItemCode = Code,
                Version = document.VersionLabel,
                TransitionName = transition,
                CurrentState = document.WorkflowState,
                NextState = nextState,
                UrlReferer = urlReferer,
                Cultures = GlobalSettings.Current.AvailableCultures,
                PageInfo = new PageInfo { Title = document.Title.SingleString }
                

            };

            return View("Confirmation", model);
        }

        private static readonly Dictionary<string, object> _locksByItemId = new Dictionary<string, object>();
        private static readonly object _globalLock = new object();

        [RequiresPermission("Edit")]
        [AcceptVerbs("POST")]
        public ActionResult ExecuteWorkflow(Guid itemId, string transition, string state, string comments, string urlReferer, string itemCode)
        {
            var configTransition = DocumentSettings.CodeTransitionDocument;
            Dictionary<string, int> transitionConfig = new Dictionary<string, int>();

            if (!string.IsNullOrEmpty(configTransition))
            {
                // Parse: Ejemplo: "davidcodetransicion;2,alvarocodetransicion;5"
                foreach (var entry in configTransition.Split(','))
                {
                    var parts = entry.Split(';');
                    if (parts.Length == 2 && int.TryParse(parts.Last(), out int minutes))
                    {
                        if (!transitionConfig.ContainsKey(parts.First()))
                        {
                            transitionConfig.Add(parts.First(), minutes);
                        }
              
                    }
                }
            }

            string machineName = this.HttpContext?.Server?.MachineName ?? Environment.MachineName;
            string userName = this.HttpContext?.User?.Identity?.Name ?? "Anonymous";

            if (transitionConfig.ContainsKey(transition))
            {
                // Ruta de logs por día
                var directory = Path.Combine(
                    FileRepositoryRegistry.GetFullRepositoryPath("Data"),
                    $@"Logs\Block\CodeTransitionDocument\{DateTime.Now:yyyy\\MM\\dd}"
                );

                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                // Archivo de bloqueo por entidad
                var lockFilePath = Path.Combine(directory, $"{itemId}.lock");
                FileStream lockFile = null;
 
                var bloqueoMinutos = transitionConfig[transition];
                var ahora = DateTime.Now;

                if (System.IO.File.Exists(lockFilePath))
                {
                    var lastWrite = System.IO.File.GetCreationTime(lockFilePath);

                    if ((ahora - lastWrite).TotalMinutes > bloqueoMinutos)
                    {
                        // El bloqueo ya expiró, eliminamos el archivo
                        System.IO.File.Delete(lockFilePath);
                    }
                    else
                    {
                        string lockInfo = string.Empty;
                        try
                        {
                            lockInfo = System.IO.File.ReadAllText(lockFilePath);
                        }
                        catch (Exception ex)
                        {
                            lockInfo = $"(No se pudo leer el archivo de bloqueo: {ex.Message})";
                        }

                        TempData[MessageType.Error] = $"{this.Resource("Document, BlockEntityForWorkflow")}.";

                        return RedirectToAction("Show", "Documents", new { Id = itemId });
                    }

                    try
                    {
                        lockFile = System.IO.File.Create(lockFilePath);
                        using (var writer = new StreamWriter(lockFile))
                        {
                            writer.WriteLine($"Maquina: {machineName}");
                            writer.WriteLine($"User: {userName}");
                            writer.WriteLine($"Fecha: {ahora:yyyy-MM-dd HH:mm:ss}");
                            writer.Flush();
                        }
                        return ExecuteWorkflowInternal(itemId, transition, state, comments, urlReferer, itemCode, transitionConfig.Keys.ToList());
                    }
                    finally
                    {
                        lockFile.Close();
                        System.IO.File.Delete(lockFilePath);

                    }
                }
                else
                {
                    try
                    {
                        lockFile = System.IO.File.Create(lockFilePath);
                        using (var writer = new StreamWriter(lockFile))
                        {
                            writer.WriteLine($"Maquina: {machineName}");
                            writer.WriteLine($"User: {userName}");
                            writer.WriteLine($"Fecha: {ahora:yyyy-MM-dd HH:mm:ss}");
                            writer.Flush();
                        }
                        return ExecuteWorkflowInternal(itemId, transition, state, comments, urlReferer, itemCode, transitionConfig.Keys.ToList());
                    }
                    finally
                    {
                        lockFile.Close();
                        System.IO.File.Delete(lockFilePath);

                    }
               
                }
            }
            else
            {
                // Sin lock, ejecución normal
                return ExecuteWorkflowInternal(itemId, transition, state, comments, urlReferer, itemCode, transitionConfig.Keys.ToList());
            }
        }

        /// <summary>
        /// Contiene la lógica original de ejecución del workflow.
        /// </summary>
        private ActionResult ExecuteWorkflowInternal(Guid itemId, string transition, string state, string comments, string urlReferer, string itemCode, List<string> listTransitions)
        {
            var doc = DocumentService.GetDocument(itemId);

            if (!doc.Folder.IsClosed)
            {
                bool constainsTransition = false;
                if (listTransitions.Contains(transition))
                {
                    constainsTransition = true;
                }

               var context = new WorkflowContextBase(state, transition, HttpContext.User)
                {
                    Content = doc,
                    Comments = new CultureString(CultureInfo.CurrentUICulture.Name, comments)
                };

                var oldState = doc.WorkflowState;

                context.TransitionViewName = this.Resource("Workflow, " + context.Transition).SanitizeWorkflow();

                string infoSc = doc != null ? $"Code:({doc?.Code}) - id ({doc.Id })" : string.Empty;
                // Por si el código del documento cambia
                var oldDocCode = string.IsNullOrWhiteSpace(itemCode) ? doc.Code : itemCode;

                if (constainsTransition)
                    LogErrorBlock($"Antes de ejecutar workflow Old doc Parent: {doc.Folder.Code} -  {doc.Folder.Name}", transition, $"{infoSc}");


                var result = WorkflowService.ExecuteWorkflow(doc, context);

                if (constainsTransition)
                    LogErrorBlock($"Despues de ejecutar workflow doc Parent: {doc.Folder.Code} - {doc.Folder.Name}", transition, $"{infoSc}");

                // Por si el código del documento cambia
                bool changeCode = false;
                urlReferer = ChangeUrlDocumentCode(oldDocCode, doc.Code, urlReferer, ref changeCode);

                string messageType;
                string message;
            
                if (result.IsSuccess)
                {
                    message = !string.IsNullOrEmpty(result.Message) ? result.Message : this.Resource("Document, UpdatedState", doc.Title.SingleString, this.Resource("Workflow, " + oldState), this.Resource("Workflow, " + doc.WorkflowState).SanitizeWorkflow());
                    messageType = MessageType.Success;
                    doc.DateModified = DateTime.Now.ToUniversalTime();
                    LogError(message, context.Transition, infoSc);
                }
                else
                {
                    messageType = MessageType.Error;
                    message = !string.IsNullOrEmpty(result.Message) ? result.Message : this.Resource("Document, UpdatedStateError");;
                    LogError(message, context.Transition, infoSc);
                }

                TempData[messageType] = message;

                if (changeCode)
                {
                    return RedirectToAction("Show", "Documents", new { Id = itemId });
                }
                else
                {
                    var baseUrl = BaseUrlHelper.GetBaseUrl(this.HttpContext) ?? string.Empty;
                    urlReferer = baseUrl + urlReferer;
                    urlReferer = Regex.Replace(urlReferer, @"(?<!https?:)/{2,}", "/");
                    return Redirect(urlReferer);
                }
            }

            TempData[MessageType.Error] = this.Resource("Document, NotExecuteWorkflow");

            var model = new WorkflowConfirmationModel
            {
                ItemId = itemId,
                ItemName = doc.Title.SingleString,
                ItemCode = doc.Code,
                Version = doc.VersionLabel,
                TransitionName = transition,
                CurrentState = doc.WorkflowState,
                NextState = state,
                UrlReferer = urlReferer,
                Cultures = GlobalSettings.Current.AvailableCultures,
                PageInfo = new PageInfo { Title = doc.Title.SingleString }
            };

            return View("Confirmation", model);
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


        private void LogErrorBlock(string msgError, string nameTransition, string infoDoc = "")
        {
            try
            {

                var directoryApp = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"),
                $@"Logs\Actions\{nameTransition}\{DateTime.Now.Year.ToString("0000")}\{DateTime.Now.Month.ToString("00")}\{DateTime.Now.Day.ToString("00")}");

                if (!Directory.Exists(directoryApp))
                    Directory.CreateDirectory(directoryApp);

                if (!string.IsNullOrEmpty(directoryApp))
                {
                    using (var globalLog = new StreamWriter($"{directoryApp}/{nameTransition}.log", true))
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


        private static string ChangeUrlDocumentCode(string oldDocCode, string newCode, string urlReferer, ref bool changeCode)
        {
            if (oldDocCode != newCode)
            {
                changeCode = true;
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
        /// Obtiene un estado inicial según un tipo documental
        /// </summary>
        [RequiresPermission("View")]        
        public ActionResult GetInitialState(Guid documentTypeId)
        {
            var documentType = DocumentService.GetDocumentType(documentTypeId);

            if (documentType != null)
            {
                var document = new Document
                                   {
                                       EntityType = documentType
                                   };

                var statesInfo = WorkflowService.GetAllPossibleInitialStates(document);

                if (statesInfo != null && statesInfo.Count > 0)
                {
                    return Json(string.Format("{0},{1}", this.Resource(statesInfo[0].GetStateName()).SanitizeWorkflow(), statesInfo[0].StateName));
                }
            }

            return Json(",");
        }

        /// <summary>
        /// Camiba el estado del documento a un estado inicial del workflow
        /// </summary>        
        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("ResetWorkflow")]
        public ActionResult ResetWorkflow(DocumentWorkflowFormViewModel model)
        {
            bool isValid = !(model.Id == Guid.Empty);

            var parent = model.Item.Parent as Folder;

            if (parent != null && parent.IsClosed)
            {
                isValid = false;
            }

            if(isValid)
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

                    // Actualizamos documento
                    model.Item.WorkflowState = statesInfo[0].StateName;
                    model.Item.WorkflowStateDate = DateTime.Now;

                    DocumentService.SaveDocument(model.Item, false);

                    // Compruebo si hay acciones a ejecutar del workflow
                    var context = new WorkflowContextBase()
                    {
                        Content = model.Item,
                        User = HttpContext.User,
                        Comments = new CultureString("es-ES", "Estado inicial"),
                        HttpContext = HttpContext
                    };

                    WorkflowService.OnCreateItemWithWorkflow(model.Item, context);
                }
            }
            
            return RedirectToAction("Show", "DocumentWorkflow", new { Id = model.Id, area = "Document" });
        }

        //Funcion que le el contenido de un fichero csv para mostrarlo dentro de un combobox
        //Ticket #5151
        public static List<SelectListItem> ReadDescriptions()
        {
            List<SelectListItem> s1 = new List<SelectListItem>();
            var route = DocumentWorkflowController.LoadCsvRouteDescriptions("ConfirmationWorkflowDescription");
            switch (route)
            {
                case "1":
                    s1.Add(new SelectListItem { Value = "Error", Text = "Ardvertencia : No existen entradas de configuración"});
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
