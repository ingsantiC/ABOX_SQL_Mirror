using System.Drawing;
using System.Drawing.Imaging;
using System.Web;
using System.Web.Script.Serialization;
using Adapting.Common.Exceptions;
using Adapting.Core.Metadata;
using MvcContrib.UI.Html;

namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using Castle.Components.DictionaryAdapter;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Licensing;
    using Common.Providers;
    using Common.Util;
    using Common.XML;
    using Core.Application;
    using Core.Tasks;
    using Core.Web.Settings;
    using Core.Workflow;
    using Core.Contents;
    using Core.Interfaces;
    using Core.Membership;
    using Core.Models.Workflow;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Models.Workflow;
    using FluentNHibernate.Utils;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using NHibernate.Linq;
    using System.Diagnostics.Contracts;
    using Adapting.Common.NH;
    using Adapting.Common.Data;
    using Adapting.Network.Services.PdfGenerators;

    [Area("Network")]
    [ManagesEntity("Workflow")]
    public class WorkflowController : CommonController<Workflow, Guid, WorkflowListViewModel, WorkflowFormViewModel>
    {
        public IWorkflowService WorkflowService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public IContentService ContentService { get; set; }
        public ITaskService TaskService { get; set; }
        private IRepository<EventLog> _EventLogRepository;
        private IRepository<EventLog> EventLogRepository
        {
            get { return this._EventLogRepository ?? (this._EventLogRepository = ServiceLocator.Current.GetInstance<IRepository<EventLog>>()); }
        }


        protected override void OnList(WorkflowListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            model.Items = WorkflowService.FindAllWorkflows();

            if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
            {
                model.IsNewWorkflowEnabled = true;
            }
            else
            {
                var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

                try
                {
                    var license = License.Load(dataPath);

                    model.IsNewWorkflowEnabled = license.IsFeatureEnabled(LicenseFeatures.NewWorkflows);
                }
                catch(LicenseException)
                {
                    model.IsNewWorkflowEnabled = false;
                }                
            }
        }

        protected override IViewFilter<Workflow> BindFilter()
        {
            var filter = new WorkflowFilter {Entities = new Dictionary<string, string>()};
            
            UpdateModel(filter);

            filter.Entities = WorkflowService.GetAllEntitiesWithWorkflows(this);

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
            return new List<ListAction>();
        }

        protected override ActionResult GetListResult(WorkflowListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id" };

                return new XmlResult<Workflow>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"IsAvailable", this.Resource("Core, Available")},
                                             {"EntityTypes", this.Resource("Core, EntityTypes")},
                                             {"DateModified", this.Resource("Core, DateModified")},
                                             {"DateCreated", this.Resource("Core, DateCreated")},
                                         };

                return new PdfResult(model.Items, "Listado de workflows", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"IsAvailable", this.Resource("Core, Available")},
                                                {"EntityTypes", this.Resource("Core, Types")},
                                                {"DateModified", this.Resource("Core, DateModified")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Workflow, Workflows"), printProperties);
            }
            else
            {
                //Parar ningun caso
            }

            return View("List", model);
        }

        protected override IList<RelatedAction> GetListRightTabs(WorkflowListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(WorkflowListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Workflow LoadItem(WorkflowFormViewModel model)
        {
            Workflow workflow;

            if (!string.IsNullOrEmpty(model.Code))
            {
                workflow = WorkflowService.GetWorkflow(model.Code);
                model.Id = workflow.Id;
            }
            else
            {
                workflow = WorkflowService.GetWorkflow(model.Id);
            }

            return workflow;
        }

        protected override void LoadFormModelData(WorkflowFormViewModel model)
        {
            model.Entities = WorkflowService.GetAllEntitiesWithWorkflows(this);

            model.IsCodeEditable = WorkflowService.IsCodeEditable();
        }

        protected override void OnNew(WorkflowFormViewModel model)
        {
            // LICENSE::Feature New_Workflows
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            bool isValidLicense = true;

            try
            {
                var license = License.Load(dataPath);

                if (!HttpContext.User.IsInRole(Role.SuperUser) && !HttpContext.User.IsInRole(Role.Partner) &&
                    !license.IsFeatureEnabled(LicenseFeatures.NewWorkflows))
                {
                    isValidLicense = false;
                    
                }
            }
            catch(LicenseException)
            {
                isValidLicense = false;
            }

            if (!isValidLicense)
            {
                model.ActionToRedirect = Url.Action("InvalidLicense", "Errors", new { area = "Network" });
            }

            model.Item.Code = WorkflowService.GenerateWorkflowCode(); 

            GetPageInfo(model);
        }

        protected override void OnEdit(WorkflowFormViewModel model)
        {
            // Obtenemos el contenido del xml para la edición online
            var repository = RepositoryService.GetRepository(NetworkModule.WorkflowRepository);

            if (model.Item.WorkflowFile != null)
            {
                var xmlPath = Path.Combine(repository.RootPath, model.Item.WorkflowFile.Path);

                if (System.IO.File.Exists(xmlPath))
                {
                    model.XmlContent = System.IO.File.ReadAllText(xmlPath);
                }

                model.IsDMN = model.Item.WorkflowFile.Code.EndsWith("_DMN");
            }
        }

        protected override void OnSave(WorkflowFormViewModel model, Workflow item)
        {
            var workflowRepository = RepositoryService.GetRepository(NetworkModule.WorkflowRepository);
            FileStream stream = null;
            if (model.PostedFile != null)
            {
                // Obtenemos el fichero temporal que se creó para la validación. No utilizamos el PostedFile xq al abrirlo para validarlo ahora no se almacena correctamente
                stream = new FileStream(model.TempXmlPath, FileMode.Open);

                workflowRepository.SaveContent(stream, item.WorkflowFile);

                Core.Contents.File fileBpmn = null;
                var isDmn = Path.GetExtension(model.TempXmlPath) == ".dmn";
                var pathBpmn = isDmn ? Path.ChangeExtension(model.TempXmlPath, "dmn") : Path.ChangeExtension(model.TempXmlPath,"bpmn");
                if (!string.IsNullOrEmpty(pathBpmn) && System.IO.File.Exists(pathBpmn))
                {
                    if (!isDmn)
                    {
                        using (var bpmnStream = new FileStream(pathBpmn, FileMode.Open))
                        {
                            fileBpmn = new Adapting.Core.Contents.File
                            {
                                Code = item.WorkflowFile.Code +  "_BPMN",
                                Size = bpmnStream.Length,
                                MimeType = "text/xml",
                                Name = Path.ChangeExtension(item.WorkflowFile.Name, "bpmn"),
                                Path = Path.ChangeExtension(item.WorkflowFile.Path, "bpmn")
                            };
                            workflowRepository.SaveContent(bpmnStream, fileBpmn);
                        }
                    }
                }

                if (item.WorkflowFile != null)
                {
                    if (isDmn) 
                    {
                        item.WorkflowFile.Code = item.WorkflowFile.Code + "_DMN";
                    }
                    string moduleName = "Core";
                    var target = typeof(Workflow);
                    string targetName = item.WorkflowFile.ToString();
                    // Obtiene el peso del archivo en bytes
                    var fileSizeInKB = item.WorkflowFile.Size;
                    var namefile = item.WorkflowFile.ToString();
                    
                    var filepath = item.WorkflowFile.Path;
                    if (fileBpmn != null) {
                        namefile = fileBpmn.Name;
                        filepath = Path.ChangeExtension(filepath, "bpmn");
                    }
                    object[] parameters = new object[] { "workflow", namefile, fileSizeInKB, HttpContext.User.Identity.Name, filepath }; //OJO con alterar o agregar valores en los parametros aqui por que dañaria el evenlog de la vista, ajustar los metodos si es necesario.

                    Contract.Assert(parameters != null);

                    // Get IP
                    var currentIP = "127.0.0.1"; // Localhost, if not hosted

                    if (System.Web.Hosting.HostingEnvironment.IsHosted)
                    {
                        currentIP = System.Web.HttpContext.Current.Request.UserHostAddress;
                    }

                    var logEntry = new EventLog
                    {
                        UserName = HttpContext.User.Identity.Name,
                        Action = EventAction.ImportWorkflow,
                        Date = DateTime.Now.ToUniversalTime(),
                        Ip = currentIP,
                        Target = AuditListener.GetTargetByType(target),
                        TargetName = namefile,
                        TargetId = item.Id,
                        Description = string.Format("Importación de entidad ({0}) - Nombre del fichero: {1} - Tamaño del fichero:  {2}kb - Autor: {3}", parameters),
                        Module = moduleName,
                        Parameters = parameters.Length > 0 ? new XmlData(parameters) : new XmlData(string.Empty)
                    };

                    var eventLog = EventLogRepository.SaveOrUpdate(logEntry);
                    ContentService.SaveFile(item.WorkflowFile);
                    
                    if (fileBpmn != null)
                    {
                        ContentService.SaveFile(fileBpmn);
                    }
                }
                model.PostedFile.InputStream.Close();
            }
            else
            {
                if (!string.IsNullOrEmpty(model.XmlContent))
                {
                    var xmlConfig = new MemoryStream(Encoding.UTF8.GetBytes(model.XmlContent));    

                    workflowRepository.SaveContent(xmlConfig, item.WorkflowFile);

                    xmlConfig.Close();

                    string moduleName = "Core";
                    var target = typeof(Workflow);
                    string targetName = item.WorkflowFile.ToString();
                    // Obtiene el peso del archivo en bytes

                    var fileSizeInKB = item.WorkflowFile.Size;
                    var NameFile = item.WorkflowFile.ToString();
                    object[] parameters = new object[] { "workflow", NameFile, fileSizeInKB, HttpContext.User.Identity.Name, item.WorkflowFile.Path };

                    Contract.Assert(parameters != null);

                    // Get IP
                    var currentIP = "127.0.0.1"; // Localhost, if not hosted

                    if (System.Web.Hosting.HostingEnvironment.IsHosted)
                    {
                        currentIP = System.Web.HttpContext.Current.Request.UserHostAddress;
                    }

                    var logEntry = new EventLog
                    {
                        UserName = HttpContext.User.Identity.Name,
                        Action = EventAction.ImportWorkflow,
                        Date = DateTime.Now.ToUniversalTime(),
                        Ip = currentIP,
                        Target = AuditListener.GetTargetByType(target),
                        TargetName = item.WorkflowFile.ToString(),
                        TargetId = item.Id,
                        Description = string.Format("Guardado online ({0}) - Nombre del fichero: {1} - Tamaño del fichero:  {2}kb - Autor: {3}", parameters),
                        Module = moduleName,
                        Parameters = parameters.Length > 0 ? new XmlData(parameters) : new XmlData(string.Empty)
                    };

                    var eventLog = EventLogRepository.SaveOrUpdate(logEntry);
                }
            }

            WorkflowService.SaveWorkflow(item);

            if (model.BpmnImage != null)
            {
                CreateImage(item, model.BpmnImage);
            }
            else
            {
                WorkflowService.SaveImage(item, model.WorkflowImage, Workflow.ImageSuffix);
            }

            // Borramos si existe el fichero temporal creado para la validación
            if (System.IO.File.Exists(model.TempXmlPath))
            {
                try
                {
                    if(stream != null) stream.Close();
                    System.IO.File.Delete(model.TempXmlPath);
                }
                catch (IOException)
                {
                    //Código para capturar excepción de tipo IOException
                }
            }
        }

        public void CreateImage(Workflow item, Image img)
        {
            var suffix = Workflow.ImageSuffix;

            suffix = "_" + suffix;

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            var baseId = item.Id + suffix;

            var image = contentService.GetFile(baseId);

            if (image != null)
            {
                contentService.DeleteFile(image.Id);
            }

            var testStream = ToStream(img, ImageFormat.Png);

            const string ext = ".png";
            var file = new Core.Contents.File
            {
                Name = item.Code + suffix,
                Code = item.Id + suffix,
                Path = item.Id + suffix + ext,
                Size = testStream.Length,
                MimeType = "image/png",
                RepositoryName = "WorkflowImages"
            };

            repositoryService.GetRepository("WorkflowImages").SaveContent(testStream, file);

            contentService.SaveFile(file);
        }

        public Stream ToStream(Image image, ImageFormat format)
        {
            var stream = new System.IO.MemoryStream();
            image.Save(stream, format);
            stream.Position = 0;
            return stream;
        }

        protected override void OnDelete(WorkflowFormViewModel model, Workflow item)
        {
            if (item.EntityTypes.Count > 0)
            {
                TempData[MessageType.Error] = string.Format("El worflow {0} no se puede eliminar mientras tenga tipos asociados.", item.Name.SingleString);
            }
            else
            {
                if (!item.IsProtected)
                {
                    if (item.WorkflowFile != null)
                    {
                        var fileId = item.WorkflowFile.Id;

                        // Borrado físico (el borrado lógico se hace en cascada)
                        if (RepositoryService.ExistFile(NetworkModule.WorkflowRepository, fileId))
                        {
                            RepositoryService.DeleteFile(NetworkModule.WorkflowRepository, fileId);
                        }
                    }
                    
                    WorkflowService.DeleteWorkflow(item.Id);
                }
                else
                {
                    TempData[MessageType.Error] = string.Format("El workflow {0} esta protegido, no se puede eliminar.", item.Name.SingleString);
                }
            }            
        }

        protected override void OnShow(WorkflowFormViewModel model)
        {
            var stateMachine = WorkflowService.GetStateMachine(model.Item);

            if (stateMachine != null)
            {
                var sbStatesInfo = new StringBuilder();
                foreach (var state in stateMachine.StatesInfo)
                {
                    if (state.StateName != Workflow.BeforeCreateState)
                    {
                        sbStatesInfo.AppendFormat("{0} [{1}]<br />", this.Resource(state.GetStateName()).SanitizeWorkflow(), state.StateName);
                    }
                }
                sbStatesInfo.Append("<br />");

                var sbTransitionsInfo = new StringBuilder();
                foreach (var transition in stateMachine.TransitionsInfo)
                {
                    if (transition.InitialStateName != Workflow.BeforeCreateState)
                    {
                        var image = string.Format("<img alt='{0}' src='{1}' title='{0}' style='width: 16px; height: 16px;'>",
                                    transition.TransitionName, Url.Content(string.Format("~/Content/Images/{0}", !string.IsNullOrEmpty(transition.IconPath) ?
                                    "Workflow/" + transition.IconPath : transition.TransitionName + ".png")));

                        sbTransitionsInfo.AppendFormat("{4}  {0} [{3}] (de {1} a {2})<br />",
                                                       this.Resource(transition.GetTransitionName()).SanitizeWorkflow(),
                                                       this.Resource("Workflow, " + transition.InitialStateName).SanitizeWorkflow(),
                                                       this.Resource("Workflow, " + transition.FinalStateName).SanitizeWorkflow(),
                                                       transition.TransitionName,
                                                       image);
                    }
                }

                model.StatesInfo = sbStatesInfo.ToString();
                model.TransitionsInfo = sbTransitionsInfo.ToString();
            }           
        }

        [RequiresPermission("Edit")]
        public ActionResult DeleteImage(Guid id)
        {
            var workflow = WorkflowService.GetWorkflow(id);

            if (workflow != null)
            {
                var imageCode = id + "_" + Workflow.ImageSuffix;

                var imagen = ContentService.GetFile(imageCode);

                // Borrado físico
                RepositoryService.DeleteFile(NetworkModule.WorkflowImagesRepository, imagen.Id);

                // Borrado lógico
                ContentService.DeleteFile(imagen);
            }

            return Json(true);
        }

        protected override IList<ListAction> GetFormActions(WorkflowFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] {"UserType_Edit"}))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new {Id = model.Item.Code}));
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new {Id = model.Item.Id}));
                }                
            }

            return actions;
        }

        protected override ListAction GetCancelAction(WorkflowFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(WorkflowFormViewModel model)
        {
            return new List<RelatedAction>
            {
              new RelatedAction(this.Resource("Document, History"),this.Url.Action("WorkflowHistory","Workflow",new { Id = model.Item.Id}), string.Empty),
            };
        }
        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult WorkflowHistory(WorkflowFormViewModel model)
        {
            model.Item = WorkflowService.GetWorkflow(model.Id);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(WorkflowFormViewModel), model.Id.ToString());
            }
            model.SelectedTab = string.IsNullOrEmpty(model.SelectedTab) ? "BasicData" : model.SelectedTab;
            LoadFormModelData(model);
            model.Events = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == model.Id).OrderByDescending(x => x.Date).ToList();

            model.ButtonActions = GetFormActions(model);
            model.LeftTabsActions = GetFormLeftTabs(model);
            model.RigthTabsActions = GetFormRightTabs(model);

            return View("ViewHistory", model);
        }

        [RequiresPermission("View")]
        public virtual ActionResult ExportHistoryToPdf(string id)
        {
            if (id.IsGuid())
            {
                var workflow = WorkflowService.GetWorkflow(new Guid(id));

                if (workflow != null)
                {
                    return new PdfStaticContentGenerator(AuditService, ContentService, workflow, this);
                }
            }

            return RedirectToAction("Show", "Workflow", new { Id = id, area = "Core" });
        }

        protected override IList<RelatedAction> GetFormLeftTabs(WorkflowFormViewModel model)
        {
            return new List<RelatedAction>
            {
              new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Workflow",new { Id = model.Item.Id }), new { Class = string.Format("{0}", string.IsNullOrEmpty(model.SelectedTab) ? "selected" : string.Empty) }, string.Empty),
            };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(WorkflowFormViewModel model)
        {
            var groups = new List<RelatedActionsGroup>();
            var operations = new List<RelatedAction>();
            operations.Add(new RelatedAction("Generar informe", null ,new { Class = "", href = "javascript:generateReport();return false;" }, ""));
            groups.Add(new RelatedActionsGroup { RelatedActions = operations, Title = "Acciones" });
            return groups;
        }

        protected override PageInfo GetPageInfo(WorkflowFormViewModel model)
        {
            return new PageInfo
            {
                Title =
                    model.IsNew()
                        ? string.Format("{0} : {1}", this.Resource("Document, Workflow"), this.Resource("Core, New"))
                        : this.Resource("Document, Workflow") + "," + model.Item.Name.SingleString,
            }; 
        }
        /// <summary>
        /// Valida que el fichero xml del workflow soporta la estructura predefinida en el xsd. También valida contenido.
        /// </summary>
        /// <param name="path">Ruta dentro del repositorio de workflow donde se encuentra el workflow a validar</param>
        /// <returns>Redirección a urlReferrer</returns>
        [RequiresPermission("View")]
        public ActionResult ValidateXml(string path)
        {
            var workflowRepository = RepositoryService.GetRepository(NetworkModule.WorkflowRepository);

            var xmlPath = Path.Combine(workflowRepository.RootPath, path);
            var xsdPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Content/Xsd/workflow.xsd");

            string message;

            // Validamos estructura
            var result = XMLValidator.Validate(xmlPath, xsdPath, "urn:workflow-configuration");

            const string divMessage = "<div id=\"message\" class=\"{0} Cmessage\" style=\"display: block;\">{1}</div>";

            switch (result.Result)
            {
                case XmlValidationResult.Ok:

                    // validamos contenido
                    var validationResult = WorkflowService.ValidateXmlContent(xmlPath);

                    if (!validationResult.IsSuccess)
                    {
                        message = string.Format(divMessage, MessageType.Error, validationResult.Message);                        
                        break;
                    }

                    message = string.Format(divMessage, MessageType.Success, "Validación correcta.");
                    break;

                case XmlValidationResult.Invalid:
                    message = string.Format(divMessage, MessageType.Error, "<b>El documento XML no es válido</b>:<br />" + result.Message);
                    break;

                default:
                    message = string.Format(divMessage, MessageType.Error, "No se ha encontrado el documento a validar");
                    break;
            }

            return Json(message);
        }        

        [Obsolete("Esta función ya no se utiliza. No permitimos borrar únicamente el fichero, pues es obligatorio")]
        [RequiresPermission("Edit")]
        public ActionResult DeleteWorkflowFile(Guid id)
        {
            var workflow = this.WorkflowService.GetWorkflow(id);

            if (workflow.WorkflowFile != null)
            {
                var fileId = workflow.WorkflowFile.Id; 

                // Borrado físico
                if (RepositoryService.ExistFile(NetworkModule.WorkflowRepository, fileId))
                {
                    RepositoryService.DeleteFile(NetworkModule.WorkflowRepository, fileId);
                }

                // Borrado lógico 
                workflow.WorkflowFile = null;
                this.WorkflowService.UpdateWorkflow(workflow);
                           
                this.ContentService.DeleteFile(fileId);
            }
            
            return Json(true);
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var workflows = new List<Workflow>();

            workflows.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.WorkflowService.GetWorkflow(x), this);

            foreach (var wf in workflows)
            {
                OnDelete(new WorkflowFormViewModel(), wf);
            }

            TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");

            if (HttpContext.Request.UrlReferrer == null)
            {
                return RedirectToAction("List");
            }
            
            return Redirect(HttpContext.Request.UrlReferrer.ToString());                        
        }

        public static IList<object> GetTraslatedWorkflowStates(Controller controller, Guid idWorkflow)
        {
            return GetTraslatedWorkflowStates(controller, idWorkflow, false);
        }

        public static IList<object> GetTraslatedWorkflowStates(Controller controller, Guid idWorkflow, bool statesWithStateName)
        {
            var result = new List<object>();

            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

            var workflow = workflowService.GetWorkflow(idWorkflow);

            var states = workflowService.GetAllStates(workflow).Where(x => x.StateName != Workflow.BeforeCreateState);

            foreach (var state in states)
            {
                result.Add(new { Id = state.StateName, Name = string.Format("{0} {1}", controller.Resource(state.GetStateName()).SanitizeWorkflow(), statesWithStateName ? "[" + state.StateName + "]" : "") });
            }

            return result;
        }

        public static IDictionary<string, StateInfo> TraslateWorkflowStates(Controller controller, IList<StateInfo> notTraslatedWorkflowStates)
        {
            return TraslateWorkflowStates(controller, notTraslatedWorkflowStates, false);
        }

        public static IDictionary<string, StateInfo> TraslateWorkflowStates(Controller controller, IList<StateInfo> notTraslatedWorkflowStates, bool statesWithStateName)
        {
            if (notTraslatedWorkflowStates==null)
            {
                return new Dictionary<string, StateInfo>();
            }

            return notTraslatedWorkflowStates.ToDictionary(state => string.Format("{0} {1}", controller.Resource(state.GetStateName()).SanitizeWorkflow(), statesWithStateName ? "[" +state.StateName+ "]":""));
        }

        [IsVisible]
        [RequiresPermission("View")]
        [AcceptVerbs(new[] { "Post", "Get" })]
        public ActionResult MultipleTransition(MultipleTransitionModel model)
        {
            var entities = WorkflowService.GetAllEntitiesWithWorkflows(this);
            
            model.WorkflableEntities = new SelectList(entities, "key", "value", model.WorkfableEntity);

            model.PageInfo = new PageInfo { Title = "Transiciones múltiples" };

            if (model.WorkfableEntity != null)
            {
                var constructor =
                    typeof (MultipleTransitionModel<,>).MakeGenericType(new[] {model.WorkfableEntity, typeof (Guid)}).
                        GetConstructor(new Type[] {});
                    
                if (constructor != null)
                {
                    var multipleTransitionModel = constructor.Invoke(new object[] { }) as MultipleTransitionModel;

                    if (multipleTransitionModel == null) return RedirectToAction("MultipleTransition");

                    multipleTransitionModel.WorkflableEntities = model.WorkflableEntities;
                    multipleTransitionModel.WorkfableEntity = model.WorkfableEntity;
                    multipleTransitionModel.AllWorkflows = model.AllWorkflows;
                    multipleTransitionModel.Workflow = model.Workflow;
                    multipleTransitionModel.WorkflowState = model.WorkflowState;
                    multipleTransitionModel.PageInfo = model.PageInfo;                    
                    multipleTransitionModel.FilterMultipleTransition = model.FilterMultipleTransition;
                    multipleTransitionModel.MultipleTransitionFilterType = model.MultipleTransitionFilterType;

                    return View("MultipleTransition", multipleTransitionModel);
                }
            }
           
            return View("MultipleTransition", model);
        }


        [RequiresPermission("View")]
        [AcceptVerbs(new []{"Post", "Get"})]
        public ActionResult MultipleTransitionList(MultipleTransitionModel model, ListInfo listInfo)
        {
            if (model.WorkfableEntity == null)
            {
                return RedirectToAction("MultipleTransition");
            }

            var entities = WorkflowService.GetAllEntitiesWithWorkflows(this);
            var constructor = typeof (MultipleTransitionModel<,>).MakeGenericType(new[] {model.WorkfableEntity, typeof (Guid)}).GetConstructor(new Type[] {});
            if (constructor == null) return RedirectToAction("MultipleTransition");

            var multipleTransitionModel = constructor.Invoke(new object[] {}) as MultipleTransitionModel;
            if (multipleTransitionModel == null) return RedirectToAction("MultipleTransition");

            multipleTransitionModel.ListInfo = listInfo;
            multipleTransitionModel.InitDate = model.InitDate;
            multipleTransitionModel.EndDate = model.EndDate;

            multipleTransitionModel.AllWorkflows = model.AllWorkflows;
            multipleTransitionModel.Workflow = model.Workflow;
            multipleTransitionModel.WorkflowState = model.WorkflowState;

            multipleTransitionModel.EntityType = model.EntityType;
            multipleTransitionModel.WorkfableEntity = model.WorkfableEntity;
            multipleTransitionModel.FilterMultipleTransition = model.FilterMultipleTransition;
            multipleTransitionModel.MultipleTransitionFilterType = model.MultipleTransitionFilterType;
            multipleTransitionModel.WorkflableEntities = new SelectList(entities, "key", "value", model.WorkfableEntity);
            multipleTransitionModel.PageInfo = new PageInfo { Title = "Transiciones múltiples" };

            model.Validate(this);

            if (ModelState.IsValid)
            {
                if (model.IsSelection)
                {
                    multipleTransitionModel.GetType().GetProperty("SelectedIdStrings").SetValue(multipleTransitionModel, model.SelectedIdStrings, null);
                }

                multipleTransitionModel.ListInfo.SetDefaults("DateCreated", false);

                // Añado los items al modelo
                multipleTransitionModel.Filter();

                var items = multipleTransitionModel.GetType().GetProperty("Items").GetValue(multipleTransitionModel, null) as IEnumerable<IWorkflableContent>;

                if (items == null) return View("MultipleTransition", multipleTransitionModel);

                var workflowResults = new List<MultipleTransitionResult>();

                if (model.ExecuteTransitions || model.OnlyCheckGuards)
                {
                    var workflow = model.EntityType == null
                                       ? multipleTransitionModel.Workflow
                                       : model.EntityType.AssociatedWorkflow;

                    var stateMachine = WorkflowService.GetStateMachine(workflow);

                    if (stateMachine == null) return View("MultipleTransition", multipleTransitionModel);

                    var transitionInfo = stateMachine.GetTransitionInfo(model.FilterMultipleTransition.Transition);

                    var EntityTransitionFailInfoResult = new Dictionary<Guid, string>();

                    multipleTransitionModel.RelatedActions = GetFormRelatedActions(null);

                    if(model.OnlyCheckGuards)
                    {
                        foreach(var item in items)
                        {
                            if(transitionInfo != null)
                            {
                                var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
                                var workflowTransitions = workflowService.GetWorkflowTransitions(HttpContext.User, item,
                                                                                                 new WorkflowContextBase(transitionInfo.InitialStateName,
                                                                                                     transitionInfo.TransitionName, HttpContext.User){Content = item});
                                var actions = new List<RelatedAction>();

                                if(workflowTransitions != null)
                                {

                                    var transitionInfoResult = workflowTransitions.FirstOrDefault(x => x.TransitionName == transitionInfo.TransitionName);
                                    if (transitionInfoResult == null)
                                    {
                                        EntityTransitionFailInfoResult.Add(item.Id,this.Resource("Workflow, TransitionWrongWay"));
                                    }
                                    else 
                                    {
                                        if (transitionInfoResult.GuardFails)
                                        {
                                            EntityTransitionFailInfoResult.Add(item.Id, transitionInfoResult.GuardFailMessage);
                                        }
                                        else
                                        {
                                            EntityTransitionFailInfoResult.Add(item.Id, "");
                                        }
                                    }
                                }
                            }
                        }

                        multipleTransitionModel.EntityTransitionFailInfoResult = EntityTransitionFailInfoResult;
                        multipleTransitionModel.ids = string.Join(",", EntityTransitionFailInfoResult.Select(x => x.Key));
                        multipleTransitionModel.results = string.Join(",", EntityTransitionFailInfoResult.Select(x => x.Value));
                        multipleTransitionModel.ReportCode = GetReportCode(multipleTransitionModel.WorkfableEntity, "OnlyCheckGuards");

                        return View("MultipleTransition", multipleTransitionModel);
                    }

                    foreach (var item in items)
                    {
                        var context = new WorkflowContextBase(transitionInfo.InitialStateName,
                                                              transitionInfo.FinalStateName,
                                                              transitionInfo.TransitionName, HttpContext.User)
                                          {Comments = model.Comments};

                        var workflowResult = WorkflowService.ExecuteWorkflow(item, context);
                        
                        workflowResults.Add(new MultipleTransitionResult(){Content = item, Result = workflowResult});
                    }

                    multipleTransitionModel.WorkflowState = "_SomeState_";
                    multipleTransitionModel.Filter();

                    multipleTransitionModel.ReportCode = GetReportCode(multipleTransitionModel.WorkfableEntity, "ExecuteTransitions");

                    multipleTransitionModel.TransitionResults = workflowResults;

                    multipleTransitionModel.ids = string.Join(",", workflowResults.Select(x => x.Content.Id));
                    multipleTransitionModel.results = string.Join(",", workflowResults.Select(x => x.Result.Message));

                    var successResults = workflowResults.Count(x => x.Result.IsSuccess);
                    var failedResults = workflowResults.Count(x => !x.Result.IsSuccess);

                    var messageType = failedResults > 0 ? (workflowResults.Count() == failedResults ? MessageType.Error : MessageType.Warning) : MessageType.Success;

                    TempData[messageType] = string.Format("Se han ejecutado {0} de {1} transiciones", successResults, successResults + failedResults);

                    // Punto de anclaje para plugins
                    Services.WorkflowService.OnAfterExecuteMultipleTransition(workflowResults, new EventArgs());
                }
            }
                                    
            return View("MultipleTransition", multipleTransitionModel);
        }

        private string GetReportCode(Type type, string action)
        {
            if (type.Name == "Document")
            {
                if (action == "OnlyCheckGuards")
                {
                    return GlobalSettings.Current.ReportDocumentsCodeBeforeMassiveTransitions;
                }

                if (action == "ExecuteTransitions")
                {
                    return GlobalSettings.Current.ReportDocumentsCodeAfterMassiveTransitions;
                }
            }

            if (type.Name == "CaseFolder")
            {
                if (action == "OnlyCheckGuards")
                {
                    return GlobalSettings.Current.ReportCaseFoldersCodeBeforeMassiveTransitions;
                }

                if (action == "ExecuteTransitions")
                {
                    return GlobalSettings.Current.ReportCaseFoldersCodeAfterMassiveTransitions;
                }
            }

            return "";
        }

        /// <summary>
        /// Función llamada por Ajax para obtener las transiciones de un tipo
        /// </summary>
        /// <param name="entityType">Entitdad de la que se quieren obtener sus tipos</param>
        /// <param name="initialState">Filtro de las trasiciones que se obtendrán</param>
        /// <returns>Json con los nombres de los tipos de la entidad</returns>
        [RequiresPermission("View")]
        public ActionResult GetTransitions(string entityType, string initialState)
        {
            var entityTypeBase = entityType.IsGuid()
                                     ? CustomFieldService.GetEntityType(new Guid(entityType))
                                     : CustomFieldService.GetEntityType(entityType);

            if (entityTypeBase == null) return new JsonResult();

            var workflow = entityTypeBase.AssociatedWorkflow;

            return GetTransitions(workflow, initialState);
        }       

        /// <summary>
        /// Función llamada por Ajax para obtener las transiciones de un workflow
        /// </summary>
        /// <param name="workflowId">Workflow del que se quieren obtener las transiciones</param>
        /// <param name="initialState">Filtro de las trasiciones que se obtendrán</param>
        /// <returns>Json con los nombres de los tipos de la entidad</returns>
        [RequiresPermission("View")]
        public ActionResult GetTransitionsByWorkflow(string workflowId, string initialState)
        {
            if (string.IsNullOrEmpty(workflowId))
            {
                return new JsonResult();
            }

            var workflow = WorkflowService.GetWorkflow(new Guid(workflowId));
            
            return GetTransitions(workflow, initialState);
        }

        private ActionResult GetTransitions(Workflow workflow, string initialState)
        {
            if (workflow == null) return new JsonResult();

            var stateMachine = WorkflowService.GetStateMachine(workflow);

            if (stateMachine == null) return new JsonResult();

            // Filtramos si se ha indicado un estado inicial
            var transitionsInfo = stateMachine.TransitionsInfo;
            if (!string.IsNullOrEmpty(initialState) && initialState != "_SomeState_" && initialState != "undefined")
            {
                transitionsInfo = stateMachine.TransitionsInfo.Where(x => x.InitialStateName == initialState).ToList();
            }

            var transitions = transitionsInfo.ToDictionary(transition => transition.TransitionName,
                                                                        transition =>
                                                                        string.Format("{0} (De {1} a {2})",
                                                                                      this.Resource(transition.GetTransitionName()),
                                                                                      this.Resource("Workflow, " +
                                                                                                    transition.InitialStateName),
                                                                                      this.Resource("Workflow, " +
                                                                                                    transition.FinalStateName)));

           

            var translatedTransitions = transitions.ToDictionary(transition => transition.Key, transition => transition.Value);

            var result = translatedTransitions.Aggregate("", (current, entity) => current + (entity.Key + ":" + entity.Value + ";"));

            return Json(result);
        }

        /// <summary>
        /// Función llamada por Ajax para obtener los estados de un workflow a partir del tipo
        /// </summary>
        [RequiresPermission("View")]
        public ActionResult GetWorkflowStates(string entityType)
        {
            var entityTypeBase = entityType.IsGuid()
                                     ? CustomFieldService.GetEntityType(new Guid(entityType))
                                     : CustomFieldService.GetEntityType(entityType);

            if (entityTypeBase == null) return new JsonResult();

            var workflow = entityTypeBase.AssociatedWorkflow;

            if (workflow == null) return new JsonResult();

            return GetWorkflowStatesByWorkflow(workflow.Id.ToString());
        }

        /// <summary>
        /// Función llamada por Ajax para obtener los estados de un workflow
        /// </summary>
        /// <param name="workflowId">Workflow del que se quieren obtener las transiciones</param>
        /// <returns>Json con los nombres de los tipos de la entidad</returns>
        [RequiresPermission("View")]
        public ActionResult GetWorkflowStatesByWorkflow(string workflowId)
        {
            if (string.IsNullOrEmpty(workflowId))
            {
                return new JsonResult();
            }

            var workflow = WorkflowService.GetWorkflow(new Guid(workflowId));

            if (workflow == null) return new JsonResult();

            var stateMachine = WorkflowService.GetStateMachine(workflow);

            if (stateMachine == null) return new JsonResult();

            var allStates = new Dictionary<string, string>() { { "_SomeState_", this.Resource("Workflow, SomeState") } };

            var states = stateMachine.StatesInfo.Where(x => x.StateName != Workflow.BeforeCreateState).ToDictionary(state => state.StateName, state => this.Resource(state.GetStateName()));

            foreach (var state in states)
            {
                allStates.Add(state.Key, state.Value);
            }

            var result = allStates.Aggregate("", (current, entity) => current + (entity.Key + ":" + entity.Value + ";"));

            return Json(result);        
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleTransitionSummary(MultipleTransitionModel model, ListInfo listInfo)
        {
            Services.WorkflowService.OnBeforeExecuteMultipleTransition(model, new EventArgs());

            if (!string.IsNullOrEmpty(model.SelectedIdStrings))
            {

                ViewData["itemsSelected"] = model.SelectedIdStrings;
            }

            return View("MultipleTransitionSummary", model);
        }

        [RequiresPermission("")]
        public ActionResult ResetEntityTypeContentsConfirm(ListInfo listInfo, Guid id)
        {
            var model = new ResetWorkflowModel()
            {
                UrlReferrer = this.Request.UrlReferrer != null ? Request.UrlReferrer.AbsoluteUri : string.Empty
            };

            var entityType = CustomFieldService.GetEntityType(id);

            var contents = new List<StaticContent>();
            foreach (var content in ContentService.FindAllContents())
            {
                var workfableContent = content as IWorkflableContent;
                if (workfableContent != null && workfableContent.EntityType == entityType)
                {
                    contents.Add(content);
                }
            }

            model.Items = contents;
            
            model.EntityType = entityType;

            model.ListInfo = listInfo;

            model.PageInfo = new PageInfo()
            {
                Title = this.Resource("Workflow, ResetWorkflow")
            };

            return View("ResetWorkflow", model);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public ActionResult ResetEntityTypeContents(Guid id, string urlReferrer)
        {
            var entityType = CustomFieldService.GetEntityType(id);

            if (entityType == null)
            {
                return Redirect(this.Request.UrlReferrer.AbsoluteUri);
            }

            var contents = new List<StaticContent>();
            foreach (var content in ContentService.FindAllContents())
            {
                var workfableContent = content as IWorkflableContent;
                if (workfableContent != null && workfableContent.EntityType == entityType)
                {
                    contents.Add(content);
                }
            }

            var count = 0;

            IList<StateInfo> statesInfo = new List<StateInfo>();

            foreach (var staticContent in contents)
            {
                if (!AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), this.User, staticContent))
                {
                    continue;
                }

                if (statesInfo == null || statesInfo.Count == 0)
                {
                    statesInfo = WorkflowService.GetAllPossibleInitialStates(staticContent as IWorkflableContent);
                }

                var workfableContent = staticContent as IWorkflableContent;

                if (workfableContent != null && statesInfo != null && statesInfo.Count > 0)
                {
                    // Eliminamos los logs anteriores sobre cambios de estado
                    foreach (var log in WorkflowService.FindWorkflowLogs(staticContent))
                    {
                        WorkflowService.DeleteWorkflowLog(log);
                    }

                    // Eliminamos tareas asociadas al contenido
                    foreach (var task in TaskService.FindAllTasks().Where(x => x.SourceId == workfableContent.Id))
                    {
                        TaskService.DeleteTask(task);
                    }

                    // Actualizamos doucumento
                    workfableContent.WorkflowState = statesInfo[0].StateName;
                    workfableContent.WorkflowStateDate = DateTime.Now;

                    ContentService.SaveContent(workfableContent as StaticContent);

                    // Guardamos log del cambio del nuevo estado
                    var workflowLog = new WorkflowLog
                    {
                        DateState = DateTime.Now.ToUniversalTime(),
                        PreviousState = null,
                        CurrentState = statesInfo[0].StateName,
                        TargetId = staticContent.Id,
                        TransitionName = string.Empty,
                        UserName = HttpContext.User.Identity.Name,
                        Comments = new CultureString("es-ES", "Estado inicial")
                    };

                    WorkflowService.SaveWorkflowLog(workflowLog);

                    count++;
                }
            }

            if (contents.Count == 0)
            {
                TempData[MessageType.Info] = this.Resource("Core, EntityTypeWithoutEntities", entityType.Name.SingleString);
            }
            else
            {
                if (contents.Count == count)
                {
                    TempData[MessageType.Success] = this.Resource("Workflow, ResetStateCount", count);
                }
                else
                {
                    TempData[MessageType.Warning] = this.Resource("Workflow, ResetStateCount", count) + " " + this.Resource("Workflow, ResetStateWarning");
                }   
            }            

            return Redirect(urlReferrer);
        }

        // Devuelve el fichero principal del documento
        [RequiresPermission("View")]
        public ActionResult GetBpmn(string id)
        {
            Guid guid;
            var workflow = Guid.TryParse(id, out guid) ? WorkflowService.GetWorkflow(guid) : WorkflowService.GetWorkflow(id);

            if (workflow == null || workflow.WorkflowFile == null)
            {
                throw new ResourceNotFoundException(typeof(Workflow), id);
            }

            var bpmnFile = ContentService.GetFile(workflow.WorkflowFile.Code + "_BPMN");

            if (bpmnFile == null)
            {
                throw new ResourceNotFoundException(typeof(Core.Contents.File), workflow.WorkflowFile.Code + "_BPMN");
            }

            return RedirectToAction("GetFile", "File", new { id = bpmnFile.Id, repository = "Workflow", area = "Network" });
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetEntityTypesInfo(string Id)
        {
            Workflow item = null;

            if (!string.IsNullOrEmpty(Id))
            {
                item = Guid.TryParse(Id, out var idGuid) ? WorkflowService.GetWorkflow(idGuid) : WorkflowService.GetWorkflow(Id);
            }

            if (item == null) return Json(new { error = true, reason = "Workflow no found" });
            
            StringBuilder result1 = new StringBuilder("<div id=\"tooltipsterdiv\" style=\"height: 200px; overflow-y: scroll;\"><table><tbody><caption style=\"background: none;border: none;\">" + this.Resource("Core, EntityTypes") + "</caption>");
            const string formatDivs = "<tr><td class=\"tcolumna2\"><strong>(<a href=\"{1}\" target=\"_blank\">{0}</a>) - {2}</strong></td></tr>";
            foreach (var type in item.EntityTypes)
            {
                result1.AppendLine(string.Format(formatDivs, type.Code, GetEntityTypeLink(type), HttpUtility.HtmlEncode(type.Name.SingleString)));
                result1.AppendLine("</br>");
            }
            result1.AppendLine("</tbody></table></div>");

            return Json(new { error = false, reason = result1.ToString() });
        }

        private string GetEntityTypeLink(EntityTypeBase entityType)
        {
            if (entityType == null) return "#";

            switch (entityType.Entity.ToLower())
            {
                case "folder":
                    return Url.Action("Show", "FolderTypes", new { area = "Document", id = entityType.Id });

                case "container":
                    return Url.Action("Show", "ContainerTypes", new { area = "Archivo", id = entityType.Id });

                case "document":
                    return Url.Action("Show", "DocumentTypes", new { area = "Document", id = entityType.Id });

                case "casefolder":
                    return Url.Action("Show", "CaseFolderTypes", new { area = "Document", id = entityType.Id });

                case "article":
                    return Url.Action("Show", "ArticleTypes", new { area = "News", id = entityType.Id });

                case "organization":
                    return Url.Action("Show", "OrganizationTypes", new { id = entityType.Id });

                case "webpage":
                    return Url.Action("Show", "WebPageTypes", new { area = "News", id = entityType.Id });

                case "service":
                    return Url.Action("Show", "ServiceTypes", new { area = "Archivo", id = entityType.Id });

                case "user":
                    return Url.Action("Show", "UserTypes", new { id = entityType.Id });

            }
            return "#";
        }
    }
}
