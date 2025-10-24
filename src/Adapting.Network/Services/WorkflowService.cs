using NHibernate;

namespace Adapting.Network.Services
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Security.Principal;
    using System.Web;
    using System.Web.Mvc;
    using System.Xml;
    using System.Xml.Serialization;
    using Common.Providers;
    using CodeGenerators.Context;
    using Common.Attributes;
    using Common.Culture;
    using Common.Data;
    using Common.Events;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.XML;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Core.Workflow.Guards;
    using Core.Application;
    using Core.Contents;
    using Core.Interfaces;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Tasks;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using BPMN;
    using FluentNHibernate.Utils;
    using System.Text.RegularExpressions;

    [Service]
    public class WorkflowService : IWorkflowService
    {
        private IRepositoryService RepositoryService { get; set; }

        private IRepository<WorkflowLog> WorkflowLogRepository { get; set; }

        private IRepository<Workflow> WorkflowRepository { get; set; }

        private IRepository<ContentPermission> ContentPermissionRepository { get; set; }

        private IRepository<Role> RoleRepository { get; set; }

        private IRepository<Task> TaskRepository { get; set; }

        private IRepository<EntityTypeBase> EntityTypeRepository { get; set; }

        public CodeGenerationProvider CodeGenerationProvider { get; set; }

        public IPersistentUtil PersistentUtil { get; set; }

        public IAuthorizationService AuthorizationService { get; set; }

        public IUserService UserService { get; set; }

        public IContentService ContentService { get; set; }

        public WorkflowService(IRepositoryService repositoryService, IRepository<WorkflowLog> workflowLogRepository, IRepository<Workflow> workflowRepository, IRepository<ContentPermission> contentPermissionRepository, IRepository<Role> roleRepository, IRepository<Task> taskRepository, IRepository<EntityTypeBase> entityTypeRepository)
        {
            this.RepositoryService = repositoryService;
            this.WorkflowLogRepository = workflowLogRepository;
            this.WorkflowRepository = workflowRepository;
            this.ContentPermissionRepository = contentPermissionRepository;
            this.RoleRepository = roleRepository;
            this.TaskRepository = taskRepository;
            this.EntityTypeRepository = entityTypeRepository;
        }

        public void Initialize()
        {

        }

        public IQueryable<WorkflowLog> FindWorkflowLogs(StaticContent item)
        {
            return from log in WorkflowLogRepository.FindAll()
                   where log.TargetId == item.Id
                   orderby log.DateState
                   select log;
        }

        public WorkflowLog SaveWorkflowLog(WorkflowLog workflowLog)
        {
            return WorkflowLogRepository.SaveOrUpdate(workflowLog);
        }

        public void DeleteWorkflowLog(WorkflowLog workflowLog)
        {
            WorkflowLogRepository.Delete(workflowLog);
        }

        public Workflow GetWorkflow(string code)
        {
            return (from w in WorkflowRepository.FindAll()
                    where w.Code == code
                    select w).FirstOrDefault();
        }

        /// <summary>
        /// Obtiene un listado con los workflows disponibles en el sistema ordenados por fecha creación
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Workflow> FindAllWorkflows()
        {
            return from w in WorkflowRepository.FindAll()
                   orderby w.DateCreated descending
                   select w;
        }

        /// <summary>
        /// Obtiene un listado con los workflows disponibles en el sistema ordenados por fecha creación
        /// </summary>
        /// <returns></returns>
        public IQueryOver<WorkflowLog, WorkflowLog> FindAllWorkflowsLogs()
        {
            return WorkflowLogRepository.FindAllQueryOver();
        }

        public IEnumerable<Workflow> FindAllWorkflowsAvailableWorkflowsByEntity(string entity)
        {
            return
                WorkflowRepository.FindAll().Where(
                    x => x.IsAvailable && x.EntityName.ToLowerInvariant() == entity.ToLowerInvariant());
        }

        public IEnumerable<Workflow> FindWorkflowByCodeExceptActual(string code, Guid id)
        {
            return WorkflowRepository.FindAll().Where(x => x.Code == code && x.Id != id);
        }

        /// <summary>
        /// Obtiene un workflow a partir del identificador
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Workflow GetWorkflow(Guid id)
        {
            return (from w in WorkflowRepository.FindAll()
                    where w.Id == id
                    select w).FirstOrDefault();
        }

        /// <summary>
        /// Obtiene el workflow a partir del nombre
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Workflow GetWorkflow(CultureString name)
        {
            return (from w in WorkflowRepository.FindAll()
                    where w.Name.Equals(name)
                    select w).FirstOrDefault();
        }

        public Workflow SaveWorkflow(Workflow workflow)
        {
            var e = new SaveEventArgs();

            OnBeforeSavingWorkflow(workflow, e);

            if (!e.Cancel)
            {
                var savedWorkflow = WorkflowRepository.SaveOrUpdate(workflow);

                OnAfterSavingWorkflow(workflow, e);

                return savedWorkflow;
            }

            throw new OperationNotPossibleException(e.Message);
        }

        public Workflow UpdateWorkflow(Workflow workflow)
        {
            return SaveWorkflow(workflow);
        }

        public bool DeleteWorkflow(Guid id)
        {
            var workflow = GetWorkflow(id);

            if (workflow == null)
            {
                return false;
            }

            DeleteWorkflow(workflow);

            return true;
        }

        public bool DeleteWorkflow(string code)
        {
            var workflow = GetWorkflow(code);

            if (workflow == null)
            {
                return false;
            }

            DeleteWorkflow(workflow);

            return true;
        }

        public bool DeleteWorkflow(Workflow workflow)
        {
            var e = new DeleteEventArgs();

            OnDeletingWorkflowValidation(workflow, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingWorkflow(workflow, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            WorkflowRepository.Delete(workflow);

            return true;
        }


        public IDictionary<string, string> GetAllEntitiesWithWorkflows(Controller controller)
        {
            var result = new Dictionary<string, string>();

            foreach (var key in EntityRegistry.GetKeys(KnowTypes.WorkflowTypes))
            {
                var moduleName = EntityRegistry.GetModuleName(KnowTypes.WorkflowTypes, key);

                if (moduleName == "Network")
                {
                    moduleName = "Core";
                }

                result.Add(key, controller.Resource(string.Format("{0}, {1}", moduleName, key)));
            }
            return result;
        }

        public string GenerateWorkflowCode()
        {
            var code = string.Empty;

            var generator = this.CodeGenerationProvider.GetGenerator(typeof(Workflow));
            var context = new WorkflowCodeGenerationContext(this);

            if (generator != null)
            {
                code = generator.Generate(context);
            }

            return code;
        }

        public bool IsCodeEditable()
        {
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(Workflow));

            if (generator != null)
            {
                return generator.IsEditable();
            }

            return false;
        }

        /// <summary>
        /// Obtiene el tipo a partir de la propiedad (reflection)
        /// </summary>       
        /// <param name="entityType">Tipo que contiene la propiedad</param>
        private EntityTypeBase GetEntityTypeFromProperty(EntityTypeBase entityType, PropertyInfo entityTypeProperty)
        {
            try
            {
                return entityTypeProperty.GetValue(entityType, null) as EntityTypeBase;
            }
            catch (TargetException)
            {
                return null;
            }
        }

        /// <summary>
        /// Obtiene la maquina de estados asociada al contenido (puede ser propio o venir heredado)
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public XmlStateMachine LoadWorkflow<T>(T item) where T : IHasWorkflow, ITypedNode
        {
            // Primero comprobamos que el tipo tenga un workflow asociado, o venga heredado
            var type = item.EntityType;

            if (type == null)
            {
                return null;
            }

            // Esta función de hibernate convierte el objeto si es un proxy al tipo original
            PersistentUtil.Inicialize(type);

            var parentProperty = type.GetType().GetProperty("Parent");

            if (parentProperty != null && !type.NoInheritWorkflow)
            {
                var parent = GetEntityTypeFromProperty(type, parentProperty);

                while (type.Workflow == null && parent != null && !type.NoInheritWorkflow)
                {
                    type = parent;

                    // Añadido por david en la 2.7.4
                    parentProperty = type.GetType().GetProperty("Parent");

                    parent = GetEntityTypeFromProperty(type, parentProperty);                                        
                }
            }

            if (type.Workflow == null || type.Workflow.IsFrozen || type.Workflow.WorkflowFile == null)
            {
                return null; // No hay ningún workflow definido o esta deshabilitado
            }

            var workflowRepository = this.RepositoryService.GetRepository(NetworkModule.WorkflowRepository);

            var xmlPath = Path.Combine(workflowRepository.RootPath, type.Workflow.WorkflowFile.Path);

            if (!System.IO.File.Exists(xmlPath))
            {
                // Falta el fichero xml de configuración
                throw new FileNotFoundException("No se encuentra el workflow", xmlPath);
            }

            return new XmlStateMachine(item, xmlPath);
        }

        private XmlStateMachineConfiguration _workflowXml;
        private List<string> _diagramIds;
        private List<Element> _listdiagram;
        private Dictionary<string, XmlStateMachineConfiguration> _workflowsXml;
        private List<string> _IdsStartEvent = new List<string>();
        private List<string> _IdsEndEvent = new List<string>();

        private string _typeSubProcess = "callActivity";

        public string BpmnToXml(string xmlBpmn, string fileName, out System.Drawing.Image bpmnImage, Workflow item)
        {
            _workflowXml = new XmlStateMachineConfiguration();
            _workflowXml.States = new List<StateInfo>();
            _workflowXml.Transitions = new List<TransitionInfo>();

            _diagramIds = new List<string>();
            _listdiagram = new List<Element>();

            _workflowsXml = new Dictionary<string, XmlStateMachineConfiguration>();

            bpmnImage = null;

            var tempFileName = Path.GetTempFileName();

            var tempXmlPath = tempFileName + ".bpmn";

            if (!string.IsNullOrEmpty(xmlBpmn))
            {
                // Obtenemos datos del fichero xml nuevo
                var buffer = System.Text.Encoding.UTF8.GetBytes(xmlBpmn);

                System.IO.File.WriteAllBytes(tempXmlPath, buffer);


                // Se lee el bpmn y se mapea
                var bpmn =
                    Model.Read(tempXmlPath);

                if (bpmn.Root != null && bpmn.Root.Elements != null)
                {

                    var process =
                        bpmn.Root.Elements.FirstOrDefault(
                            x => string.Equals(x.Key, "process", StringComparison.CurrentCultureIgnoreCase));

                    if (process.Value != null)
                    {
                        return _Process(process,bpmn,item,tempFileName,fileName, out bpmnImage);
                    }
                }

                return null;

            }
            return null;
        }

        private string _Process(KeyValuePair<string, List<Element>> process, Model bpmn, Workflow item, string tempFileName,
            string fileName, out System.Drawing.Image bpmnImage)
        {
            var workflowXml = new XmlStateMachineConfiguration();

            var diagram = process.Value.First(x => x.Elements.ContainsKey("laneSet") && x.Elements["laneSet"] != null);

            if (diagram != null && _diagramIds.IndexOf(ElementID(diagram)) < 0)
            {
                _diagramIds.Add(ElementID(diagram));
            }

            workflowXml.States = new List<StateInfo>();
            workflowXml.Transitions = new List<TransitionInfo>();

            var sequenceFlows = new List<TransitionInfo>();
            var startEvents = new List<StateInfo>();

            var actionsByStates = new Dictionary<string, List<WorkflowAction>>();
            var removedTransitionsMap = new Dictionary<string, List<string[]>>();

            //Events on a CallActivity
            var boundaryEvents = GetElementsByLevel(diagram, x => string.Equals(x.Key, "boundaryEvent", StringComparison.CurrentCultureIgnoreCase)).Where(bpmnBoundary => bpmnBoundary.Attributes.ContainsKey("attachedToRef") && !string.IsNullOrWhiteSpace(bpmnBoundary.Attributes["attachedToRef"])).ToDictionary(ElementID, bpmnBoundary => bpmnBoundary.Attributes["attachedToRef"]);

            //Estados iniciales--
            _GetStartEvent(diagram, startEvents, workflowXml);

            //Estados---
            _GetStatesOrEndEvent(diagram, actionsByStates, workflowXml, false);

            //Estado final (Esto se hace para se inserte al final de la lista y salga al final del xml)
            _GetStatesOrEndEvent(diagram, actionsByStates, workflowXml, true);

            //Transiciones
            _GetTransiciones(diagram, boundaryEvents, actionsByStates, removedTransitionsMap, sequenceFlows, workflowXml);

            //Find initials States
            _FindInitialsState(startEvents, workflowXml);

            //Gateways
            _GetGateways(diagram, sequenceFlows, actionsByStates, removedTransitionsMap, workflowXml);

            //Lanes - Permissions
            _GetPermissionsLanes(diagram, workflowXml);

            // Transiciones BPMN
            _GetTransitionNames(workflowXml);

            workflowXml = OrderTransitionsAndStates(bpmn, workflowXml, _diagramIds);

            var processId = process.Value.First().ID;
            if (!_workflowsXml.ContainsKey(processId))
            {
                _workflowsXml.Add(processId, workflowXml);
            }

            _workflowXml = workflowXml;

            // Sub Process
            _CallSubProcess(diagram, true, bpmn, process, null, null);
            

            var previousElementId = string.Empty;

            if (_workflowsXml.Count > 0)
            {
                foreach(var _diagram in _listdiagram)
                {
                   
                    _CallSubProcess(_diagram, false, null, process, workflowXml, previousElementId);
                } 
            }

            _workflowXml = OrderTransitionsAndStates(bpmn, _workflowXml, _diagramIds);

           return _SaveXml(bpmn, item, tempFileName, fileName, out bpmnImage);
        }

        private void _SubProcecss(KeyValuePair<string, List<Element>> process, Model bpmn, string calledElement)
        {
            var workflowXml = new XmlStateMachineConfiguration();

            if (process.Value != null)
            {
                var sub_diagram = process.Value.First(x => x.Elements.ContainsKey("laneSet") && x.Elements["laneSet"] != null && string.Equals(x.ID, calledElement));


                if (sub_diagram != null && _diagramIds.IndexOf(ElementID(sub_diagram)) < 0)
                {
                    _diagramIds.Add(ElementID(sub_diagram));
                }

                workflowXml.States = new List<StateInfo>();
                workflowXml.Transitions = new List<TransitionInfo>();

                var sub_sequenceFlows = new List<TransitionInfo>();
                var sub_startEvents = new List<StateInfo>();

                var sub_actionsByStates = new Dictionary<string, List<WorkflowAction>>();
                var sub_removedTransitionsMap = new Dictionary<string, List<string[]>>();

                //Events on a CallActivity
                var sub_boundaryEvents = GetElementsByLevel(sub_diagram, x => string.Equals(x.Key, "boundaryEvent", StringComparison.CurrentCultureIgnoreCase)).Where(bpmnBoundary => bpmnBoundary.Attributes.ContainsKey("attachedToRef") && !string.IsNullOrWhiteSpace(bpmnBoundary.Attributes["attachedToRef"])).ToDictionary(ElementID, bpmnBoundary => bpmnBoundary.Attributes["attachedToRef"]);

                //Estados iniciales--
                _GetStartEvent(sub_diagram, sub_startEvents, workflowXml,true);

                //Estados---
                _GetStatesOrEndEvent(sub_diagram, sub_actionsByStates, workflowXml, false, true);

                //Estado final (Esto se hace para se inserte al final de la lista y salga al final del xml)
                _GetStatesOrEndEvent(sub_diagram, sub_actionsByStates, workflowXml, true, true);

                //Transiciones
                _GetTransiciones(sub_diagram, sub_boundaryEvents, sub_actionsByStates, sub_removedTransitionsMap, sub_sequenceFlows, workflowXml);

                //Find initials States
                _FindInitialsState(sub_startEvents, workflowXml);

                //Gateways
                _GetGateways(sub_diagram, sub_sequenceFlows, sub_actionsByStates, sub_removedTransitionsMap, workflowXml);

                //Lanes - Permissions
                _GetPermissionsLanes(sub_diagram, workflowXml);

                // Transiciones BPMN
                _GetTransitionNames(workflowXml);

                workflowXml = OrderTransitionsAndStates(bpmn, workflowXml, _diagramIds);

                var processId = process.Value.First(x => string.Equals(x.ID, calledElement)).ID;
                if (!_workflowsXml.ContainsKey(processId))
                {
                    _workflowsXml.Add(processId, workflowXml);
                }

                // Sub Process
                _CallSubProcess(sub_diagram, true, bpmn, process, null, null);
                
            }
        }

        private void _GetStartEvent(Element diagram, List<StateInfo> startEvents, XmlStateMachineConfiguration workflowXml, bool isSubprocess = false)
        {
            //Estados iniciales
            foreach (
                var bpmnStates in
                    GetElementsByLevel(diagram,
                        x => string.Equals(x.Key, "startEvent", StringComparison.CurrentCultureIgnoreCase)))
            {
                var state = new StateInfo();
                state.StateName = ElementID(bpmnStates);
                state.BpmnStateId = ElementID(bpmnStates);
                workflowXml.States.Add(state);
                startEvents.Add(state);

                if (isSubprocess) _IdsStartEvent.Add(state.BpmnStateId);
            }
        }
        private void _GetStatesOrEndEvent(Element diagram, Dictionary<string, List<WorkflowAction>> actionsByStates, XmlStateMachineConfiguration workflowXml, bool isEndEvent, bool isSubprocess = false)
        {
            foreach (
                var bpmnStatesStruct in
                    diagram.Elements.Where(
                        x =>
                            isEndEvent ? string.Equals(x.Key, "endEvent", StringComparison.CurrentCultureIgnoreCase) : 
                                        string.Equals(x.Key, "task", StringComparison.CurrentCultureIgnoreCase) ||
                                        string.Equals(x.Key, "sendTask", StringComparison.CurrentCultureIgnoreCase) ||
                                        string.Equals(x.Key, "receiveTask", StringComparison.CurrentCultureIgnoreCase) ||
                                        string.Equals(x.Key, "userTask", StringComparison.CurrentCultureIgnoreCase) ||
                                        string.Equals(x.Key, "callActivity", StringComparison.CurrentCultureIgnoreCase) ||
                                        string.Equals(x.Key, "subProcess", StringComparison.CurrentCultureIgnoreCase)
                            )
                    )
            {
                if (bpmnStatesStruct.Value != null)
                {
                    foreach (var bpmnStates in bpmnStatesStruct.Value)
                    {
                        if (bpmnStates.Elements != null)
                        {
                            var state = new StateInfo();
                            state.StateName = ElementID(bpmnStates);
                            state.BpmnStateId = ElementID(bpmnStates);
                            actionsByStates.Add(ElementID(bpmnStates),
                                CheckAndCreateActions(bpmnStates, out var roles, out var label));
                            if (roles.Any())
                            {
                                state.RolesPermissions = roles;
                            }

                            state.Label = label;
                            workflowXml.States.Add(state);

                            if (isSubprocess && isEndEvent) _IdsEndEvent.Add(state.BpmnStateId);
                        }
                    }
                }
            }
        }

        private void _GetTransiciones(Element diagram, Dictionary<string, string> boundaryEvents, 
            Dictionary<string, List<WorkflowAction>> actionsByStates, 
            Dictionary<string, List<string[]>> removedTransitionsMap, 
            List<TransitionInfo> sequenceFlows, XmlStateMachineConfiguration workflowXml)
        {
            var lastTargetRef = string.Empty;

            //Transiciones
            foreach (
                var bpmnTransitionStruct in
                    diagram.Elements.Where(
                        x => string.Equals(x.Key, "sequenceFlow", StringComparison.CurrentCultureIgnoreCase))
                ) 
            {
                if (bpmnTransitionStruct.Value != null)
                {
                    foreach (var bpmnTransition in bpmnTransitionStruct.Value)
                    {
                        if (bpmnTransition.Elements != null)
                        {
                            var transition = new TransitionInfo();

                            transition.BpmnTransitionId = ElementID(bpmnTransition);
                            transition.TransitionName = ElementID(bpmnTransition);

                            var initialId = bpmnTransition.Attributes["sourceRef"];

                            if (!string.IsNullOrWhiteSpace(initialId))
                            {
                                var initialIdWithBoundary = boundaryEvents.ContainsKey(initialId)
                                    ? boundaryEvents[initialId]
                                    : initialId;

                                var initialState =
                                    workflowXml.States.FirstOrDefault(x => x.BpmnStateId == initialIdWithBoundary);

                                transition.InitialStateName = initialState != null
                                    ? initialState.StateName
                                    : "";
                                transition.BpmnInitialStateId = initialIdWithBoundary;
                            }

                            var finalId = bpmnTransition.Attributes["targetRef"];

                            if (!string.IsNullOrWhiteSpace(finalId))
                            {
                                lastTargetRef = finalId;

                                var finalState =
                                    workflowXml.States.FirstOrDefault(x => x.BpmnStateId == finalId);
                                transition.FinalStateName = finalState != null ? finalState.StateName : "";
                                transition.BpmnFinalStateId = finalId;

                                transition.Guard = CheckAndCreateGuard(bpmnTransition, out var back, out var forward, out var noconfirmation, out var iconPath, out var order, out var label);

                                //Final que se le pone al nombre de la transición
                                transition.TransitionName += (forward ? ".F" : back ? ".B" : "") + (noconfirmation ? "@" : "");
                                transition.IconPath = iconPath;
                                transition.OrderPriority = order;
                                transition.Label = label;
                            }

                            if (!string.IsNullOrWhiteSpace(transition.InitialStateName) &&
                                !string.IsNullOrWhiteSpace(transition.FinalStateName))
                            {
                                transition.Actions = actionsByStates[transition.BpmnFinalStateId];
                                workflowXml.Transitions.Add(transition);
                            }// Se usa transition.BpmnInitialStateId porque contiene el boundary en caso que exista uno.
                            else
                            {
                                if (!string.IsNullOrEmpty(finalId) && string.IsNullOrWhiteSpace(transition.FinalStateName))
                                {
                                    if (removedTransitionsMap.ContainsKey(finalId))
                                    {
                                        removedTransitionsMap[finalId].Add(
                                            new[]
                                            {
                                                            transition.BpmnInitialStateId,
                                                            transition.InitialStateName,
                                                            string.Empty
                                            });
                                    }
                                    else
                                    {
                                        removedTransitionsMap.Add(finalId,
                                            new List<string[]>
                                            {
                                                            new[]
                                                            {
                                                                transition.BpmnInitialStateId,
                                                                transition.InitialStateName,
                                                                string.Empty
                                                            }
                                            });
                                    }
                                }
                            }

                            sequenceFlows.Add(transition);
                        }
                    }
                }
            }
        }

        private void _FindInitialsState(List<StateInfo> startEvents, XmlStateMachineConfiguration workflowXml)
        {
            //Find initials States
            foreach (var startEvent in startEvents)
            {
                var startTransition =
                    workflowXml.Transitions.FirstOrDefault(
                        x => x.BpmnInitialStateId == startEvent.BpmnStateId);
                if (startTransition != null)
                {
                    var initialState =
                        workflowXml.States.FirstOrDefault(
                            x => x.BpmnStateId == startTransition.BpmnFinalStateId);
                    initialState.IsInitial = true;
                }
            }
        }

        private void _GetGateways(Element diagram, List<TransitionInfo> sequenceFlows, 
            Dictionary<string, List<WorkflowAction>> actionsByStates, 
            Dictionary<string, List<string[]>> removedTransitionsMap, XmlStateMachineConfiguration workflowXml)
        {
            var lanset = GetElementsByLevel(diagram, x => string.Equals(x.Key, "laneSet", StringComparison.CurrentCultureIgnoreCase));

            var orderLanset = GetOrderOfLane(lanset);

            var elementsByLevel = GetElementsByLevel(diagram,
                        x =>
                            string.Equals(x.Key, "manualTask", StringComparison.CurrentCultureIgnoreCase) ||
                            string.Equals(x.Key, "exclusiveGateway", StringComparison.CurrentCultureIgnoreCase) ||
                            string.Equals(x.Key, "inclusiveGateway", StringComparison.CurrentCultureIgnoreCase) ||
                            string.Equals(x.Key, "parallelGateway", StringComparison.CurrentCultureIgnoreCase) ||
                            string.Equals(x.Key, "complexGateway", StringComparison.CurrentCultureIgnoreCase) ||
                            string.Equals(x.Key, "eventBasedGateway", StringComparison.CurrentCultureIgnoreCase) ||
                            string.Equals(x.Key, "intermediateCatchEvent", StringComparison.CurrentCultureIgnoreCase) ||
                            string.Equals(x.Key, "intermediateThrowEvent", StringComparison.CurrentCultureIgnoreCase)).OrderBy(x => orderLanset.IndexOf(x.ID)).ToList();
            //Gateways
            foreach (var bpmnGateway in elementsByLevel)
            {

                var incomingStruct =
                    bpmnGateway.Elements.FirstOrDefault(
                        x => string.Equals(x.Key, "incoming", StringComparison.CurrentCultureIgnoreCase));
                var outgoingStruct =
                    bpmnGateway.Elements.FirstOrDefault(
                        x => string.Equals(x.Key, "outgoing", StringComparison.CurrentCultureIgnoreCase));

                if (incomingStruct.Value != null && outgoingStruct.Value != null)
                {
                    foreach (var incoming in incomingStruct.Value)
                    {
                        foreach (var outgoing in outgoingStruct.Value)
                        {
                            if (!string.IsNullOrEmpty(ElementValue(incoming)) &&
                                !string.IsNullOrEmpty(ElementValue(outgoing)))
                            {
                                var incomingTransition =
                                    sequenceFlows.FirstOrDefault(
                                        x => x.BpmnTransitionId == ElementValue(incoming));
                                var outgoingTransition =
                                    sequenceFlows.FirstOrDefault(
                                        x => x.BpmnTransitionId == ElementValue(outgoing));
                                if (incomingTransition != null && outgoingTransition != null)
                                {
                                    //Se verifica que el estado final del outgoing sea una actividad(Estado), ya que puede ser un gateway.
                                    if (workflowXml.States.Any(x => x.BpmnStateId == outgoingTransition.BpmnFinalStateId))
                                    {
                                        var initialStates = searchRemoveTransitionsRecursive(incomingTransition.BpmnInitialStateId, removedTransitionsMap.DeepClone());

                                        if (initialStates.Count < 1)
                                        {
                                            initialStates.Add(new[] { incomingTransition.BpmnInitialStateId, incomingTransition.InitialStateName });
                                        }

                                        //En caso que el estado inicial de la transición incomingTransition sea un gateway, se busca las actividades mas cercana que sera un estado real en el workflow.
                                        foreach (var initialState in initialStates)
                                        {
                                            if (workflowXml.States.Any(x => x.BpmnStateId == initialState[1]))
                                            {
                                                var transition = new TransitionInfo();
                                                transition.TransitionName =
                                                    outgoingTransition.TransitionName;
                                                transition.BpmnTransitionId =
                                                    outgoingTransition.BpmnTransitionId;

                                                transition.BpmnInitialStateId = initialState[0];
                                                transition.InitialStateName = initialState[1];
                                                transition.BpmnFinalStateId =
                                                    outgoingTransition.BpmnFinalStateId;
                                                transition.FinalStateName =
                                                    outgoingTransition.FinalStateName;

                                                transition.Guard = outgoingTransition.Guard;

                                                if (transition.Guard != null)
                                                {
                                                    if (incomingTransition.Guard != null)
                                                    {
                                                        foreach(var guardParam in incomingTransition.Guard.WorkflowGuardParams)
                                                        {
                                                            transition.Guard.WorkflowGuardParams.Add(guardParam);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    transition.Guard = incomingTransition.Guard;
                                                }
                                                transition.IconPath = outgoingTransition.IconPath;
                                                transition.OrderPriority = outgoingTransition.OrderPriority;
                                                transition.Label = outgoingTransition.Label;
                                                transition.Actions =
                                                    actionsByStates[transition.BpmnFinalStateId];

                                                workflowXml.Transitions.Add(transition);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (outgoingTransition.Guard != null)
                                        {
                                            if (incomingTransition.Guard != null)
                                            {
                                                foreach (var guardParam in incomingTransition.Guard.WorkflowGuardParams)
                                                {
                                                    outgoingTransition.Guard.WorkflowGuardParams.Add(guardParam);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            outgoingTransition.Guard = incomingTransition.Guard;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private List<string> GetOrderOfLane(List<Element> lanset)
        {
            var order = new List<string>();

            if (lanset.Count >= 1)
            {
                var lane =
                    lanset.First().Elements.FirstOrDefault(
                        x => string.Equals(x.Key, "lane", StringComparison.CurrentCultureIgnoreCase));

                if (lane.Value != null)
                {
                    var flowNodeRefs = lane.Value.First().Elements.FirstOrDefault(
                        x => string.Equals(x.Key, "flowNodeRef", StringComparison.CurrentCultureIgnoreCase));

                    foreach (var element in flowNodeRefs.Value)
                    {
                        foreach (var attr in element.Attributes)
                        {
                            order.Add(attr.Value);
                        }
                    }
                }
            }

            return order;
        }

        private void _GetPermissionsLanes(Element diagram, XmlStateMachineConfiguration workflowXml)
        {
            //Lanes - Permissions
            foreach (
                var bpmnLanes in
                    GetElementsByLevel(diagram,
                        x => string.Equals(x.Key, "laneSet", StringComparison.CurrentCultureIgnoreCase)))
            {
                foreach (
                    var bpmnLane in
                        GetElementsByLevel(bpmnLanes,
                            x => string.Equals(x.Key, "lane", StringComparison.CurrentCultureIgnoreCase)))
                {
                    var roles = new List<EntityRole>();

                    //Buscar conjunto de roles del lane
                    foreach (var property in GetBpmnProperties(bpmnLane))
                    {
                        var parse = ElementValue(property).Split('_');
                        if (parse.Length > 0)
                        {
                            var erole = new EntityRole();
                            if (parse.Length == 2)
                            {
                                switch (parse[0])
                                {
                                    case "u":
                                        erole.Entity = "user";
                                        break;
                                    case "o":
                                        erole.Entity = "organization";
                                        break;
                                    case "r":
                                        erole.Entity = "role";
                                        break;
                                }
                                erole.Code = parse[1];
                            }
                            else
                            {
                                erole.Code = ElementValue(property);
                            }

                            roles.Add(erole);
                        }
                    }

                    if (roles.Any())
                    {
                        foreach (
                            var bpmnState in
                                GetElementsByLevel(bpmnLane,
                                    x =>
                                        string.Equals(x.Key, "flowNodeRef",
                                            StringComparison.CurrentCultureIgnoreCase)))
                        {
                            var stateId = ElementValue(bpmnState);
                            foreach (
                                var transition in
                                    workflowXml.Transitions.Where(x => x.BpmnInitialStateId == stateId))
                            {
                                transition.EntityRoles = roles;
                            }
                        }
                    }

                }
            }
        }

        private void _GetTransitionNames(XmlStateMachineConfiguration workflowXml)
        {
            var transitionNames = new List<string>();
            foreach (var transition in workflowXml.Transitions)
            {
                var haveArroba = transition.TransitionName.Contains("@");
                var haveForward = transition.TransitionName.Contains(".F");
                var haveBack = transition.TransitionName.Contains(".B");

                var tName = transition.TransitionName.Replace("@", "").Replace(".F", "").Replace(".B", "");

                if (transitionNames.Contains(tName))
                {
                    var i = 0;
                    do
                    {
                        i++;
                    } while (transitionNames.Contains(tName + i));

                    transition.TransitionName = tName + i +
                    (haveForward ? ".F" : "") +
                    (haveBack ? ".B" : "") +
                    (haveArroba ? "@" : "");
                    transitionNames.Add(tName + i);
                }
                else
                {
                    transitionNames.Add(tName);
                }
            }
        }

        private string _SaveXml(BPMN.Model bpmn, Workflow item, string tempFileName, string fileName, out System.Drawing.Image bpmnImage)
        {

            FileStream stream;
            var resultPath = tempFileName + ".xml";
            using (stream = System.IO.File.Open(resultPath, FileMode.Create))
            {
                var serializer = new XmlSerializer(typeof(XmlStateMachineConfiguration));
                serializer.Serialize(stream, _workflowXml);

                item.WorkflowFile = new Adapting.Core.Contents.File
                {
                    Code = "workflow_" + DateTime.Now.Ticks,
                    Size = stream.Length,
                    MimeType = "text/xml",
                    Name = Path.GetFileNameWithoutExtension(fileName) + ".xml",
                    Path = Guid.NewGuid() + "_" + Path.GetFileNameWithoutExtension(fileName) + ".xml"
                };

                stream.Flush();
                stream.Close();
            }

            bpmnImage = bpmn.GetImage(0, 2.0f);

            return resultPath;
        }

        private void _OrdenSubProcess(XmlStateMachineConfiguration firstWorkflowXml, string callElementId, string elementId, 
            string previousElementId = null)
        {
            if (!string.IsNullOrEmpty(callElementId))
            {
                var currentWorkflowXml = _workflowsXml[callElementId];

                foreach(var item in _IdsEndEvent)
                {
                    currentWorkflowXml.States.RemoveAll(x => String.Equals(x.BpmnStateId, item, StringComparison.OrdinalIgnoreCase));
                }

                foreach (var item in _IdsStartEvent)
                {
                    currentWorkflowXml.States.RemoveAll(x => String.Equals(x.BpmnStateId, item, StringComparison.OrdinalIgnoreCase));
                }

                if (currentWorkflowXml != null)
                {
                    _SubProcessStartEvenet(firstWorkflowXml, currentWorkflowXml, elementId, previousElementId);

                    _SubProcessEndEvent(firstWorkflowXml, currentWorkflowXml, elementId, previousElementId);
                    
                    _SubProcessTransition(currentWorkflowXml);

                }

                foreach (var state in currentWorkflowXml.States)
                {
                    if (!_workflowXml.States.Contains(state))
                    {
                        state.IsInitial = false;
                        _workflowXml.States.Add(state);
                    }
                }
            }

        }

        private void _SubProcessStartEvenet(XmlStateMachineConfiguration firstWorkflowXml, XmlStateMachineConfiguration currentWorkflowXml,
            string elementId, string previousElementId)
        {
            var elementsTransitions = firstWorkflowXml.Transitions.FindAll(x => string.Equals(x.BpmnFinalStateId, elementId));
            if (elementsTransitions != null)
            {
                foreach (var elementTransition in elementsTransitions)
                {
                    foreach (var transition in currentWorkflowXml.Transitions)
                    {
                        var startElement = _IdsStartEvent.Find(x => String.Equals(x, transition.BpmnInitialStateId, StringComparison.OrdinalIgnoreCase));
                        // Si inicia con startEvent
                        if (startElement != null)
                        {
                            if (elementTransition.BpmnInitialStateId.Equals(previousElementId))
                            {
                                var existingTransitions = _workflowXml.Transitions
                                    .FindAll(x => string.Equals(x.BpmnFinalStateId, elementId));

                                foreach (var existingTransition in existingTransitions)
                                {
                                    var beforeTansition = existingTransition;

                                    existingTransition.BpmnFinalStateId = transition.BpmnFinalStateId;

                                    var _currentGuardParams = transition.Guard;
                                    var _currentActions = transition.Actions;

                                    var _lastGuardParams = existingTransition.Guard;
                                    var _lastActions = existingTransition.Actions;

                                    if (_currentGuardParams != null)
                                    {
                                        if (_lastGuardParams != null)
                                        {
                                            foreach (var guardaParam in _currentGuardParams.WorkflowGuardParams)
                                            {
                                                existingTransition.Guard.WorkflowGuardParams.Add(guardaParam);
                                            }
                                        }
                                        else
                                        {
                                            existingTransition.Guard = _currentGuardParams;
                                        }
                                    }

                                    if (_currentActions != null)
                                    {
                                        if (_lastActions != null)
                                        {
                                            foreach (var action in _currentActions)
                                            {
                                                existingTransition.Actions.Add(action);
                                            }
                                        }
                                        else
                                        {
                                            existingTransition.Actions = _currentActions;
                                        }
                                    }

                                    existingTransition.OrderPriority = transition.OrderPriority;
                                    existingTransition.FinalStateName = transition.FinalStateName;

                                    _workflowXml.Transitions.Remove(beforeTansition);

                                    var findState = _workflowXml.States.Find(x => string.Equals(x.BpmnStateId, elementId));

                                    if (findState != null) _workflowXml.States.Remove(findState);

                                    _workflowXml.Transitions.Add(existingTransition);
                                }

                                continue;
                            }

                            elementTransition.BpmnFinalStateId = transition.BpmnFinalStateId;

                            var currentGuardParams = transition.Guard;
                            var currentActions = transition.Actions;

                            var lastGuardParams = elementTransition.Guard;
                            var lastActions = elementTransition.Actions;

                            if (currentGuardParams != null)
                            {
                                if (lastGuardParams != null)
                                {
                                    foreach(var guardaParam in currentGuardParams.WorkflowGuardParams)
                                    {
                                        elementTransition.Guard.WorkflowGuardParams.Add(guardaParam);
                                    }
                                }
                                else
                                {
                                    elementTransition.Guard = currentGuardParams;
                                }
                            }

                            if (currentActions != null)
                            {
                                if (lastActions != null)
                                {
                                    foreach(var action in currentActions)
                                    {
                                        elementTransition.Actions.Add(action);
                                    }
                                }
                                else
                                {
                                    elementTransition.Actions = currentActions;
                                }
                            }

                            elementTransition.OrderPriority = transition.OrderPriority;
                            elementTransition.FinalStateName = transition.FinalStateName;

                            var newTransition = _workflowXml.Transitions.Contains(elementTransition);
                            if (!newTransition)
                            {
                                _workflowXml.Transitions.Add(elementTransition);
                            }

                            var find = _workflowXml.States.Find(x => string.Equals(x.BpmnStateId, elementId));

                            if (find != null) _workflowXml.States.Remove(find);
                        }
                    }
                }
            }
        }

        private void _SubProcessEndEvent(XmlStateMachineConfiguration firstWorkflowXml, XmlStateMachineConfiguration currentWorkflowXml,
            string elementId, string previousElementId)
        {
            var arrayTransitions = new List<TransitionInfo>();

            var elementsTransitions = firstWorkflowXml.Transitions.FindAll(x => string.Equals(x.BpmnInitialStateId, elementId));
            if (elementsTransitions != null)
            {
                foreach (var elementTransition in elementsTransitions)
                {
                    foreach (var transition in currentWorkflowXml.Transitions)
                    {
                        var endElement = _IdsEndEvent.Find(x => String.Equals(x, transition.BpmnFinalStateId, StringComparison.OrdinalIgnoreCase));
                        // Si inicia con EndEvent
                        if (endElement != null)
                        {
                            if (elementTransition.BpmnFinalStateId.Equals(previousElementId))
                            {
                                var existingTransitions = _workflowXml.Transitions
                                    .FindAll(x => string.Equals(x.BpmnInitialStateId, elementId));

                                foreach (var existingTransition in existingTransitions)
                                {
                                    var beforeTansition = existingTransition;

                                    existingTransition.BpmnInitialStateId = transition.BpmnInitialStateId;

                                    var _currentGuardParams = transition.Guard;
                                    var _currentActions = transition.Actions;

                                    var _lastGuardParams = existingTransition.Guard;
                                    var _lastActions = existingTransition.Actions;

                                    if (_currentGuardParams != null)
                                    {
                                        if (_lastGuardParams != null)
                                        {
                                            foreach (var guardaParam in _currentGuardParams.WorkflowGuardParams)
                                            {
                                                existingTransition.Guard.WorkflowGuardParams.Add(guardaParam);
                                            }
                                        }
                                        else
                                        {
                                            existingTransition.Guard = _currentGuardParams;
                                        }
                                    }

                                    existingTransition.OrderPriority = transition.OrderPriority;
                                    existingTransition.InitialStateName = transition.InitialStateName;

                                }

                                continue;
                            }

                            var newTransitionInfo = new TransitionInfo();

                            // Asignar el valor de elementTransition
                            // no copia
                            newTransitionInfo.Actions = elementTransition.Actions;
                            newTransitionInfo.Guard = elementTransition.Guard?.DeepClone();
                            newTransitionInfo.EntityRoles = elementTransition.EntityRoles;
                            newTransitionInfo.BpmnInitialStateId = elementTransition.BpmnInitialStateId;
                            newTransitionInfo.BpmnFinalStateId = elementTransition.BpmnFinalStateId;
                            newTransitionInfo.BpmnTransitionId = elementTransition.BpmnTransitionId;
                            newTransitionInfo.FinalStateId = elementTransition.FinalStateId;
                            newTransitionInfo.TransitionName = elementTransition.TransitionName;
                            newTransitionInfo.TransitionId = elementTransition.TransitionId;
                            newTransitionInfo.OrderPriority = elementTransition.OrderPriority;
                            newTransitionInfo.Label = elementTransition.Label;
                            newTransitionInfo.InitialStateName = elementTransition.InitialStateName;
                            newTransitionInfo.InitialStateId = elementTransition.InitialStateId;
                            newTransitionInfo.FinalStateName = elementTransition.FinalStateName;
                            newTransitionInfo.GuardFailMessage = elementTransition.GuardFailMessage;
                            newTransitionInfo.GuardFails = elementTransition.GuardFails;
                            newTransitionInfo.IconPath = elementTransition.IconPath;

                            newTransitionInfo.BpmnInitialStateId = transition.BpmnInitialStateId;

                            var findTransitionId = _workflowXml.Transitions.Find(x => string.Equals(x.BpmnTransitionId, newTransitionInfo.BpmnTransitionId));

                            if (findTransitionId != null)
                            {
                                var findTransitionIdSub = _workflowXml.Transitions.Find(x => string.Equals(x.BpmnTransitionId, transition.BpmnTransitionId));
                                if (findTransitionIdSub == null)
                                {
                                    newTransitionInfo.BpmnTransitionId = transition.BpmnTransitionId;
                                    newTransitionInfo.TransitionName = transition.TransitionName;
                                }
                            }

                            var currentGuardParams = transition.Guard;

                            var lastGuardParams = newTransitionInfo.Guard;

                            if (currentGuardParams != null)
                            {
                                if (lastGuardParams != null)
                                {
                                    foreach (var guardaParam in currentGuardParams.WorkflowGuardParams)
                                    {
                                        newTransitionInfo.Guard.WorkflowGuardParams.Add(guardaParam);
                                    }
                                }
                                else
                                {
                                    newTransitionInfo.Guard = currentGuardParams;
                                }
                            }

                            newTransitionInfo.OrderPriority = transition.OrderPriority;
                            newTransitionInfo.InitialStateName = transition.InitialStateName;

                            var newTransition = _workflowXml.Transitions.Find(x => string.Equals(x.BpmnInitialStateId, newTransitionInfo.BpmnInitialStateId) && string.Equals(x.BpmnFinalStateId, newTransitionInfo.BpmnFinalStateId));
                            if (newTransition == null)
                            {
                                _workflowXml.Transitions.Add(newTransitionInfo);
                            }

                            // Remove old transition
                            var findTransitionInfo = _workflowXml.Transitions
                                                    .Find(x => string.Equals(x.BpmnInitialStateId, elementTransition.BpmnInitialStateId) &&
                                                    string.Equals(x.BpmnFinalStateId, elementTransition.BpmnFinalStateId));

                            if (findTransitionInfo != null) _workflowXml.Transitions.Remove(findTransitionInfo);

                            // Remove old state
                            var findState = _workflowXml.States.Find(x => string.Equals(x.BpmnStateId, elementId));

                            if (findState != null) _workflowXml.States.Remove(findState);
                        }
                    }
                }
            }
        }

        private void _SubProcessTransition(XmlStateMachineConfiguration currentWorkflowXml)
        {
            foreach (var transition in currentWorkflowXml.Transitions)
            {
                var transitionStart = _IdsStartEvent.Find(x => String.Equals(x, transition.BpmnInitialStateId, StringComparison.OrdinalIgnoreCase));
                var transitionFinal = _IdsEndEvent.Find(x => String.Equals(x, transition.BpmnFinalStateId, StringComparison.OrdinalIgnoreCase));

                if (transitionStart == null && transitionFinal == null)
                {
                    var newTransition = _workflowXml.Transitions.Contains(transition);
                    if (!newTransition)
                    {
                        _workflowXml.Transitions.Add(transition);
                    }
                }
            }
        }

        private void _CallSubProcess(Element diagram, bool isSubProcess, Model bpmn, KeyValuePair<string,List<Element>> process,
            XmlStateMachineConfiguration firstWorkflowXml, string previousElementId)
        {
            // Sub Process
            foreach (
                var bpmnStatesStruct in
                    diagram.Elements.Where(
                        x =>
                            string.Equals(x.Key, "callActivity", StringComparison.CurrentCultureIgnoreCase)))
            {
                if (bpmnStatesStruct.Value != null)
                {
                    foreach (var bpmnStates in bpmnStatesStruct.Value)
                    {
                        if (bpmnStates.Attributes != null)
                        {
                            if (string.Equals(bpmnStates.TypeName, _typeSubProcess))
                            {
                                var calledElement = bpmnStates.Attributes["calledElement"];

                                if (!string.IsNullOrEmpty(calledElement))
                                {
                                    if (isSubProcess)
                                    {
                                        if (!_listdiagram.Contains(diagram))
                                        {
                                            _listdiagram.Add(diagram);
                                        }
                                        _SubProcecss(process, bpmn, calledElement);
                                    }
                                    else
                                    {
                                        _OrdenSubProcess(firstWorkflowXml, calledElement, bpmnStates.ID, previousElementId);
                                        previousElementId = bpmnStates.ID;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private XmlStateMachineConfiguration OrderTransitionsAndStates(BPMN.Model bpmn, XmlStateMachineConfiguration workflowXml, List<string> processIds)
        {
            foreach(var processId in processIds)
            {
                try
                {
                    var resultTransitionInfos = new List<TransitionInfo>();
                    var resultStateInfos = new List<StateInfo>();
                    var collaboration =
                        bpmn.Root.Elements.FirstOrDefault(
                            x => string.Equals(x.Key, "collaboration", StringComparison.CurrentCultureIgnoreCase));

                    if (collaboration.Value != null)
                    {
                        var element = collaboration.Value.FirstOrDefault(p => p.Elements.Any(x =>
                            string.Equals(x.Key, "participant", StringComparison.CurrentCultureIgnoreCase) && x.Value.Any(
                                y => y.Attributes.First(z =>
                                             string.Equals(z.Key, "processRef", StringComparison.CurrentCultureIgnoreCase))
                                         .Value == processId)));

                        if (element != null)
                        {
                            var stateOrderList = GetBpmnProperties(element);

                            if (stateOrderList.Any())
                            {

                                foreach (var stateOrder in stateOrderList)
                                {
                                    if (stateOrder.Attributes.Any(x => x.Key == "name" && x.Value == "order") &&
                                        stateOrder.Attributes.Any(x => x.Key == "value"))
                                    {
                                        var stateId = stateOrder.Attributes["value"];
                                        if (workflowXml.Transitions.Any(x => x.BpmnInitialStateId == stateId))
                                        {
                                            var transitions =
                                                workflowXml.Transitions.Where(x => x.BpmnInitialStateId == stateId);
                                            resultTransitionInfos.AddRange(transitions.OrderBy(x => x.OrderPriority));
                                        }

                                        if (workflowXml.States.Any(x => x.BpmnStateId == stateId))
                                        {
                                            var states =
                                                workflowXml.States.Where(x => x.BpmnStateId == stateId);
                                            resultStateInfos.AddRange(states);
                                        }
                                    }
                                }

                                foreach (var transition in workflowXml.Transitions.OrderBy(x => x.OrderPriority))
                                {
                                    if (resultTransitionInfos.Any(x => x.BpmnTransitionId == transition.BpmnTransitionId)) continue;
                                    resultTransitionInfos.Add(transition);
                                }

                                foreach (var state in workflowXml.States)
                                {
                                    if (resultStateInfos.Any(x => x.BpmnStateId == state.BpmnStateId)) continue;
                                    resultStateInfos.Add(state);
                                }

                                if (resultTransitionInfos.Any()) workflowXml.Transitions = resultTransitionInfos;
                                if (resultStateInfos.Any()) workflowXml.States = resultStateInfos;
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    return workflowXml;
                }
            }

            return workflowXml;
        }

        public List<Element> GetBpmnProperties(Element element)
        {
            return (from extensionsElements in GetElementsByLevel(element, x => string.Equals(x.Key, "extensionElements", StringComparison.CurrentCultureIgnoreCase)) from properties in GetElementsByLevel(extensionsElements, x => string.Equals(x.Key, "elements", StringComparison.CurrentCultureIgnoreCase)) from property in GetElementsByLevel(properties, x => string.Equals(x.Key, "elements", StringComparison.CurrentCultureIgnoreCase)) select property).ToList();
        }

        private List<string[]> searchRemoveTransitionsRecursive(string finalState, Dictionary<string, List<string[]>> transitions)
        {
            var result = new List<string[]>();
            if (!transitions.ContainsKey(finalState)) return result;
            if (transitions[finalState].All(x => x[2] != string.Empty)) return result;

            foreach (var initialStates in transitions[finalState].Where(x => x[2] == string.Empty))
            {
                initialStates[2] = "used";
                var anotherTransitions = searchRemoveTransitionsRecursive(initialStates[0], transitions.DeepClone());
                if (anotherTransitions.Count > 0)
                {
                    result = result.Union(anotherTransitions).ToList();
                }
                else
                {
                    result.Add(new[] { initialStates[0], initialStates[1] });
                }
            }

            return result;
        }

        private WorkflowGuard CheckAndCreateGuard(Element element, out bool back, out bool forward, out bool noconfirmation, out string iconPath, out int orderPriority, out string label)
        {
            back = false;
            forward = false;
            noconfirmation = false;
            iconPath = "";
            orderPriority = 100;
            label = string.Empty;

            var created = false;
            var result = new WorkflowGuard("", "", "", new List<WorkflowGuardParam>());

            foreach (var property in GetBpmnProperties(element))
            {
                if (ElementName(property) == "flowEditor_guard")
                {
                    created = true;
                    result.Name = ElementValue(property);
                }
                else if (ElementName(property) == "icon")
                {
                    iconPath = ElementValue(property);
                }
                else
                {
                    if (created)
                    {
                        result.WorkflowGuardParams.Add(new WorkflowGuardParam(ElementName(property),
                            ElementValue(property)));
                    }
                    else
                    {
                        switch (ElementName(property).ToLower())
                        {
                            case "typelane":
                                forward = ElementValue(property).ToLower() == "forwardway";
                                back = ElementValue(property).ToLower() == "backway";
                                break;
                            case "noconfirmation":
                                bool.TryParse(ElementValue(property).ToLower(), out noconfirmation);
                                break;
                            case "orderpriority":
                                int.TryParse(ElementValue(property).ToLower(), out orderPriority);
                                break;
                            case "label":
                                label = ElementValue(property);
                                break;
                        }
                    }
                }
            }
            return created ? result : null;
        }

        private List<WorkflowAction> CheckAndCreateActions(Element element, out List<RolePermissions> roles, out string label)
        {
            var result = new List<WorkflowAction>();
            roles = new List<RolePermissions>();
            WorkflowAction action = null;
            RolePermissions role = null;
            var findAction = false;
            label = "";

            foreach (var property in GetBpmnProperties(element))
            {
                if (ElementName(property) == "flowEditor_action" || (!findAction && ElementName(property) == "roleActivity"))
                {
                    if (action != null)
                    {
                        result.Add(action);
                        action = null;
                    }
                    if (role != null)
                    {
                        roles.Add(role);
                        role = null;
                    }
                    if (ElementName(property) == "flowEditor_action")
                    {
                        findAction = true;
                        action = new WorkflowAction()
                        {
                            Name = ElementValue(property),
                            WorkflowParams = new List<WorkflowActionParam>()
                        };
                    }
                    else
                    {
                        role = new RolePermissions()
                        {
                            Permissions = new List<string>()
                        };
                        var parse = ElementValue(property).Split('|');
                        if (parse.Length > 0)
                        {
                            if (parse.Length == 2)
                            {
                                switch (parse[0])
                                {
                                    case "u":
                                        role.Entity = "user";
                                        break;
                                    case "o":
                                        role.Entity = "organization";
                                        break;
                                    case "r":
                                        role.Entity = "role";
                                        break;
                                }
                                role.EntityCode = parse[1];
                            }
                            else
                            {
                                role.EntityCode = ElementValue(property);
                            }
                        }
                    }
                }
                else
                {
                    if (action != null)
                    {
                        action.WorkflowParams.Add(new WorkflowActionParam()
                        {
                            Name = ElementName(property),
                            Value = ElementValue(property)
                        });
                    }
                    else
                    {
                        if (role != null)
                        {
                            role.Permissions.Add(ElementValue(property));
                        }
                        else
                        {
                            switch (ElementName(property).ToLower())
                            {
                                case "label":
                                    label = ElementValue(property);
                                    break;
                            }
                        }
                    }
                }
            }

            if (action != null)
            {
                result.Add(action);
            }
            if (role != null)
            {
                roles.Add(role);
            }

            return result.Any() ? result : null;
        }

        private string ElementName(Element element)
        {
            if (element != null && element.Attributes.ContainsKey("name"))
                return element.Attributes["name"];
            else return "";
        }

        private string ElementID(Element element)
        {
            if (element != null && element.Attributes.ContainsKey("id"))
                return element.Attributes["id"];
            else return "";
        }

        private string ElementValue(Element element)
        {
            if (element != null && element.Attributes.ContainsKey("value"))
                return element.Attributes["value"];
            else if (element != null && element.Attributes.ContainsKey("Value"))
                return element.Attributes["Value"];
            else return "";
        }

        private string ElementProp(Element element, string prop)
        {
            if (element != null && element.Attributes.ContainsKey(prop))
                return element.Attributes[prop];
            else return "";
        }

        private List<Element> GetElementsByLevel(Element element, Func<KeyValuePair<string, List<Element>>, bool> comparer)
        {
            var result = new List<Element>();

            if (comparer == null)
            {
                result.AddRange(from bpmnElementsStruct in element.Elements where bpmnElementsStruct.Value != null from bpmnelements in bpmnElementsStruct.Value where bpmnelements.Elements != null && ElementProp(bpmnelements, "disable") != "true" select bpmnelements);
            }
            else
            {

                result.AddRange(from bpmnElementsStruct in element.Elements.Where(comparer) where bpmnElementsStruct.Value != null from bpmnelements in bpmnElementsStruct.Value where bpmnelements.Elements != null && ElementProp(bpmnelements, "disable") != "true" select bpmnelements);
            }

            return result;
        }

        public IList<TransitionInfo> GetWorkflowTransitions<T>(IPrincipal user, T item, WorkflowContextBase workflowContext) where T : IWorkflableContent
        {
            var workflowTransitions = new List<TransitionInfo>();

            var stateMachine = LoadWorkflow(item);

            if (stateMachine != null)
            {
                var transitions = stateMachine.AvailableTransitions;

                foreach (var transition in transitions)
                {
                    // Comprobamos si tiene permiso para ejecutar la transición
                    if (InformativeStateMachine.CheckExecutePermission(user, transition))
                    {
                        // Comprobamos si cumple la guarda (si tiene)
                        if (transition.Guard != null)
                        {
                            try
                            {
                                var instanceGuard = ServiceLocator.Current.GetInstance<IWorkflowGuard>(transition.Guard.Name + "Guard");

                                if (workflowContext == null)
                                {
                                    workflowContext = new WorkflowContextBase(transition.InitialStateName,
                                                                              transition.TransitionName, user)
                                                          {Content = item};
                                }
                                else if (workflowContext.InitialState == null)
                                {
                                    workflowContext.InitialState = transition.InitialStateName;

                                }
                                var result = instanceGuard.Execute(workflowContext, transition.Guard.WorkflowGuardParams);

                                transition.GuardFails = !result.IsSuccess;
                                transition.GuardFailMessage = result.Message;
                            }
                            catch (Exception ex)
                            {
                                transition.GuardFails = true;
                                transition.GuardFailMessage = ex.ToString();

                            }
                        }

                        workflowTransitions.Add(transition);
                    }
                }
            }

            return workflowTransitions;
        }


        public IList<TransitionInfo> GetWorkflowTransitionsWithoutValidatingPermission<T>(IPrincipal user, T item, WorkflowContextBase workflowContext) where T : IWorkflableContent
        {
            var workflowTransitions = new List<TransitionInfo>();

            var stateMachine = LoadWorkflow(item);

            if (stateMachine != null)
            {
                var transitions = stateMachine.AvailableTransitions;

                foreach (var transition in transitions)
                {
                    
                    // Comprobamos si cumple la guarda (si tiene)
                    if (transition.Guard != null)
                    {
                        try
                        {
                            var instanceGuard = ServiceLocator.Current.GetInstance<IWorkflowGuard>(transition.Guard.Name + "Guard");

                            if (workflowContext == null)
                            {
                                workflowContext = new WorkflowContextBase(transition.InitialStateName,
                                                                            transition.TransitionName, user)
                                { Content = item };
                            }

                            var result = instanceGuard.Execute(workflowContext, transition.Guard.WorkflowGuardParams);

                            transition.GuardFails = !result.IsSuccess;
                            transition.GuardFailMessage = result.Message;
                        }
                        catch (Exception ex)
                        {
                            transition.GuardFails = true;
                            transition.GuardFailMessage = ex.ToString();
                        }
                    }

                    workflowTransitions.Add(transition);
                    
                }
            }

            return workflowTransitions;
        }


        /// <summary>
        /// Ejecuta la transición del workflow indicada
        /// </summary>
        /// <param name="item"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        /// 

        public WorkflowResult ExecuteWorkflow<T>(T item, WorkflowContextBase context) where T : IHasWorkflow, IContent, ITypedNode
        {
          

                var wf = LoadWorkflow(item);

                if (wf == null)
                {
                    return new WorkflowResult(false, string.Format("El tipo {0} no tiene un workflow asociado", item.EntityType.Name));
                }

                if (context == null)
                {
                    return new WorkflowResult(false, string.Format("No existe un contexto válido para la ejecución del workflow. Consulte con el administrador."));
                }

                if (context.Content == null)
                {
                    context.Content = item as IWorkflableContent;
                }

                var transitionInfo = wf.GetTransitionInfo(context.Transition);

                // Añadido por david en la 2.7.4
                if (transitionInfo != null)
                {
                    context.FinalState = transitionInfo.FinalStateName;

                    if (item.WorkflowState != transitionInfo.InitialStateName)
                    {
                        return new WorkflowResult(false,
                                                  string.Format(
                                                      "No se puede ejecutar la transición \"{0}\" desde el estado actual de la entidad \"{1}\"",
                                                      context.Transition, item.Name));
                    }
                }

                // Comprobamos que el usario actual tenga un role con permisos
                if (InformativeStateMachine.CheckExecutePermission(context.User, transitionInfo))
                {
                    var contentTasks = TaskRepository.FindAll().Where(x => x.SourceId == item.Id && !x.IsArchived);

                    // Ejecutamos workflow
                    var wfParams = wf.GetParams(context);

                    wf.Send(transitionInfo.TransitionId, wfParams);

                    var auditableContent = item as IAuditable;
                    if (auditableContent != null)
                    {
                        auditableContent.Reason = string.Format("W_Se realizó la transición {0}", ((!string.IsNullOrEmpty(context.TransitionViewName)) ? context.TransitionViewName : context.Transition));
                    }

                    wf.Execute();

                    var stateInfo = wf.GetStateInfo(wf.CurrentStateID);

                    SetWorkflowPermissions(item, stateInfo);

                    var finalState = stateInfo.StateName;

                    // Archivamos las que se tienen que archivarse al llegar a un estado concreto
                    // No se puede hacer antes de ejecutar el cambio de estado ya que el item no tendría el estado correcto
                    if (item.Id != Guid.Empty)
                    {
                        var tasksToArchiveOnSpecificState = contentTasks.Where(x => x.SelfArchivedState != TaskSelfArchive.OnChangeState && x.SelfArchivedState != TaskSelfArchive.Never && x.SelfArchivedState != null && x.SelfArchivedState != string.Empty);

                        this.ArchiveAssociatedTasks(item, tasksToArchiveOnSpecificState);
                    }

                    var workflowResult = wfParams[1] as WorkflowResult;
                    if (!workflowResult.Message.ToLower().Contains("error en la guarda"))
                    {
                        // Guardamos log del cambio de estado
                        var workflowLog = new WorkflowLog
                        {
                            DateState = DateTime.Now.ToUniversalTime(),
                            PreviousState = transitionInfo.InitialStateName,
                            CurrentState = finalState,
                            TargetId = item.Id,
                            TransitionName = context.Transition,
                            UserName = context.User.Identity.Name,
                            Comments = context.Comments ?? new CultureString("es", string.Empty)
                        };

                        WorkflowLogRepository.SaveOrUpdate(workflowLog);
                    }
                    

                    if (item.Id != Guid.Empty)
                    {
                        var tasksToArchiveOnChangeState = contentTasks.Where(x => x.SourceState.ToLower() != item.WorkflowState.ToLower() && (x.SelfArchivedState == TaskSelfArchive.OnChangeState || x.SelfArchivedState == null || x.SelfArchivedState == string.Empty));

                        ArchiveAssociatedTasks(item, tasksToArchiveOnChangeState);
                    }

                    return wfParams[1] as WorkflowResult;
                }

                return new WorkflowResult(false, "No tiene permisos para realizar el cambio de estado");
            

        }

        /// <summary>
        /// Ejecuta la transición del workflow indicada [Para el Job de Traniciones masivas]
        /// </summary>
        /// <param name="item"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public WorkflowResult ExecuteWorkflowMasive<T>(T item, WorkflowContextBase context, string massiveUser) where T : IHasWorkflow, IContent, ITypedNode
        {
            var wf = LoadWorkflow(item);

            if (wf == null)
            {
                return new WorkflowResult(false, string.Format("El tipo {0} no tiene un workflow asociado", item.EntityType.Name));
            }

            if (context == null)
            {
                return new WorkflowResult(false, string.Format("No existe un contexto válido para la ejecución del workflow. Consulte con el administrador."));
            }

            if (context.Content == null)
            {
                context.Content = item as IWorkflableContent;
            }

            var transitionInfo = wf.GetTransitionInfo(context.Transition);

            // Añadido por david en la 2.7.4
            if (transitionInfo != null)
            {
                context.FinalState = transitionInfo.FinalStateName;

                if (item.WorkflowState != transitionInfo.InitialStateName)
                {
                    return new WorkflowResult(false,
                                              string.Format(
                                                  "No se puede ejecutar la transición \"{0}\" desde el estado actual de la entidad \"{1}\"",
                                                  context.Transition, item.Name));
                }
            }

            // Comprobamos que el usario actual tenga un role con permisos
            if (InformativeStateMachine.CheckExecutePermission(context.User, transitionInfo))
            {
                // Primero archivamos las que se tienen que archivar siempre que se cambia de estado
                // Ha de hacerse antes de que se ejecuten las acciones, pues hay acciones que crean tareas, y esas no queremos archivarlas
                var contentTasks = TaskRepository.FindAll().Where(x => x.SourceId == item.Id && !x.IsArchived);

                if (item.Id != Guid.Empty)
                {
                    var tasksToArchiveOnChangeState = contentTasks.Where(x => x.SelfArchivedState == TaskSelfArchive.OnChangeState || x.SelfArchivedState == null || x.SelfArchivedState == string.Empty);

                    ArchiveAssociatedTasks(item, tasksToArchiveOnChangeState);
                }

                
                if (!string.IsNullOrEmpty(massiveUser))
                {
                    IPrincipal user = new UserPrincipal(UserService.GetUser(massiveUser));
                    context.User = user;
                }

                // Ejecutamos workflow
                var wfParams = wf.GetParams(context);

                wf.Send(transitionInfo.TransitionId, wfParams);

                var auditableContent = item as IAuditable;
                if (auditableContent != null)
                {
                    auditableContent.Reason = string.Format("W_Se realizó la transición {0}", ((!string.IsNullOrEmpty(context.TransitionViewName)) ? context.TransitionViewName : context.Transition));
                }

                wf.Execute();

                var stateInfo = wf.GetStateInfo(wf.CurrentStateID);

                SetWorkflowPermissions(item, stateInfo);

                var finalState = stateInfo.StateName;

                // Archivamos las que se tienen que archivarse al llegar a un estado concreto
                // No se puede hacer antes de ejecutar el cambio de estado ya que el item no tendría el estado correcto
                if (item.Id != Guid.Empty)
                {
                    var tasksToArchiveOnSpecificState = contentTasks.Where(x => x.SelfArchivedState != TaskSelfArchive.OnChangeState && x.SelfArchivedState != TaskSelfArchive.Never && x.SelfArchivedState != null && x.SelfArchivedState != string.Empty);

                    this.ArchiveAssociatedTasks(item, tasksToArchiveOnSpecificState);
                }

                // Guardamos log del cambio de estado
                var workflowLog = new WorkflowLog
                {
                    DateState = DateTime.Now.ToUniversalTime(),
                    PreviousState = transitionInfo.InitialStateName,
                    CurrentState = finalState,
                    TargetId = item.Id,
                    TransitionName = context.Transition,
                    UserName = massiveUser,
                    Comments = context.Comments ?? new CultureString("es", string.Empty)
                };

                WorkflowLogRepository.SaveOrUpdate(workflowLog);

                return wfParams[1] as WorkflowResult;
            }

            return new WorkflowResult(false, "No tiene permisos para realizar el cambio de estado");
        }


        /// <summary>
        /// Ejecuta la transición del workflow indicada sin validar permisos
        /// </summary>
        /// <param name="item"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public WorkflowResult ExecuteWorkflowWithoutValidatingPermission<T>(T item, WorkflowContextBase context) where T : IHasWorkflow, IContent, ITypedNode
        {
            var wf = LoadWorkflow(item);

            if (wf == null)
            {
                return new WorkflowResult(false, string.Format("El tipo {0} no tiene un workflow asociado", item.EntityType.Name));
            }

            if (context == null)
            {
                return new WorkflowResult(false, string.Format("No existe un contexto válido para la ejecución del workflow. Consulte con el administrador."));
            }

            if (context.Content == null)
            {
                context.Content = item as IWorkflableContent;
            }

            var transitionInfo = wf.GetTransitionInfo(context.Transition);

            // Añadido por david en la 2.7.4
            if (transitionInfo != null)
            {
                context.FinalState = transitionInfo.FinalStateName;

                if (item.WorkflowState != transitionInfo.InitialStateName)
                {
                    return new WorkflowResult(false,
                                              string.Format(
                                                  "No se puede ejecutar la transición \"{0}\" desde el estado actual de la entidad \"{1}\"",
                                                  context.Transition, item.Name));
                }
            }

            
            // Primero archivamos las que se tienen que archivar siempre que se cambia de estado
            // Ha de hacerse antes de que se ejecuten las acciones, pues hay acciones que crean tareas, y esas no queremos archivarlas
            var contentTasks = TaskRepository.FindAll().Where(x => x.SourceId == item.Id && !x.IsArchived);

            if (item.Id != Guid.Empty)
            {
                var tasksToArchiveOnChangeState = contentTasks.Where(x => x.SelfArchivedState == TaskSelfArchive.OnChangeState || x.SelfArchivedState == null || x.SelfArchivedState == string.Empty);

                ArchiveAssociatedTasks(item, tasksToArchiveOnChangeState);
            }

            // Ejecutamos workflow
            var wfParams = wf.GetParams(context);

            wf.Send(transitionInfo.TransitionId, wfParams);

            var auditableContent = item as IAuditable;
            if (auditableContent != null)
            {
                auditableContent.Reason = string.Format("W_Se realizó la transición {0}", ((!string.IsNullOrEmpty(context.TransitionViewName)) ? context.TransitionViewName : context.Transition));
            }

            wf.Execute();

            var stateInfo = wf.GetStateInfo(wf.CurrentStateID);

            SetWorkflowPermissions(item, stateInfo);

            var finalState = stateInfo.StateName;

            // Archivamos las que se tienen que archivarse al llegar a un estado concreto
            // No se puede hacer antes de ejecutar el cambio de estado ya que el item no tendría el estado correcto
            if (item.Id != Guid.Empty)
            {
                var tasksToArchiveOnSpecificState = contentTasks.Where(x => x.SelfArchivedState != TaskSelfArchive.OnChangeState && x.SelfArchivedState != TaskSelfArchive.Never && x.SelfArchivedState != null && x.SelfArchivedState != string.Empty);

                this.ArchiveAssociatedTasks(item, tasksToArchiveOnSpecificState);
            }

            // Guardamos log del cambio de estado
            var workflowLog = new WorkflowLog
            {
                DateState = DateTime.Now.ToUniversalTime(),
                PreviousState = transitionInfo.InitialStateName,
                CurrentState = finalState,
                TargetId = item.Id,
                TransitionName = context.Transition,
                UserName = context.User.Identity.Name,
                Comments = context.Comments ?? new CultureString("es", string.Empty)
            };

            WorkflowLogRepository.SaveOrUpdate(workflowLog);

            return wfParams[1] as WorkflowResult;
        }


        /// <summary>
        /// Basándose en el valor del auto-archivado de cada tarea, las archiva si procede (y las marca como resueltas)
        /// </summary>
        /// 
        /// <param name="item">Entidad que tiene las tareas asociadas</param>
        /// <param name="tasksToArvhive">Tareas a archivar (si procede)</param>
        internal void ArchiveAssociatedTasks(IContent item, IEnumerable<Task> tasksToArvhive)
        {
            var tasksToArchiveOnChangeState = tasksToArvhive.Where(x => x.SelfArchivedState == null || x.SelfArchivedState == string.Empty || x.SelfArchivedState == TaskSelfArchive.OnChangeState);
                       
            foreach (var task in tasksToArchiveOnChangeState)
            {                    
                // El comportamiento por defecto para las tareas que no indican nada es archivar al cambiar de estado
                this.ArchiveTask(task);
            }

            var tasksToArchiveOnSpecificState = tasksToArvhive.Where(x => x.SelfArchivedState != TaskSelfArchive.OnChangeState && x.SelfArchivedState != TaskSelfArchive.Never);
           
            foreach (var task in tasksToArchiveOnSpecificState)
            {
                if (task.SelfArchivedState != TaskSelfArchive.OnChangeState && !string.IsNullOrEmpty(task.SelfArchivedState))
                {
                    var workflableItem = item as IWorkflableContent;

                    if (workflableItem != null)
                    {
                        var states = task.SelfArchivedState.Split(',');

                        foreach (var state in states)
                        {
                            if (workflableItem.WorkflowState.ToLowerInvariant() == state.Trim().ToLowerInvariant())
                            {
                                this.ArchiveTask(task);
                                break;
                            }
                        }
                    }
                }
            }
                        
        }

        private bool ArchiveTask(Task task)
        {
            var userName = HttpContext.Current != null ? HttpContext.Current.User.Identity.Name : string.Empty;

            task.UserArchive = userName;
            task.IsArchived = true;
            task.ArchivedTime = DateTime.Now.ToUniversalTime();

            // FIXME :: no está claro que en todos los casos se deba marcar como completa
            task.IsCompleted = true;

            if (task.CompletedTime == null)
            {
                task.CompletedTime = DateTime.Now.ToUniversalTime();
            }
            

            TaskRepository.SaveOrUpdate(task);

            return true;
        }

        /// <summary>
        /// Obtiene los posibles estados iniciales de un item
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public IList<StateInfo> GetAllPossibleInitialStates<T>(T item) where T : IHasWorkflow, ITypedNode
        {
            var workflow = LoadWorkflow(item);

            // TODO :: filtrar los posibles estados iniciales por rol

            if (workflow != null)
            {
                return workflow.InitialStates;
            }

            return new List<StateInfo>();
        }

        /// <summary>
        /// Obtiene la máquina de estados
        /// </summary>
        /// <param name="workflow"></param>
        /// <returns></returns>
        public XmlStateMachine GetStateMachine(Workflow workflow)
        {
            if (workflow == null || workflow.WorkflowFile == null)
            {
                return null;
            }

            var workflowRepository = this.RepositoryService.GetRepository(NetworkModule.WorkflowRepository);

            var xmlPath = workflowRepository.RootPath + workflow.WorkflowFile.Path;

            if (!System.IO.File.Exists(xmlPath))
            {
                return null; // Falta el fichero xml de configuración
            }

            return new XmlStateMachine(xmlPath);
        }

        /// <summary>
        /// Obtiene información de todos los estados de un Workflow
        /// </summary>
        /// <param name="workflow"></param>
        /// <returns></returns>
        public IList<StateInfo> GetAllStates(Workflow workflow)
        {
            var stateMachine = GetStateMachine(workflow);

            return stateMachine == null ? new List<StateInfo>() : stateMachine.StatesInfo;
        }

        /// <summary>
        /// Obtiene información de todos los estados de un Workflow que puede ver un usuario.
        /// </summary>
        /// <param name="workflow"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public IList<StateInfo> GetAllWorkflowStatesByUser(Workflow workflow, IPrincipal user)
        {
            var list = new List<StateInfo>();
            if (workflow != null && user != null)
            {
                var states = this.GetAllStates(workflow);

                foreach (var info in states)
                {
                    bool addtoList = false;

                    foreach (var permission in info.RolesPermissions)
                    {
                        if (user.IsInRole(permission.EntityCode))
                        {
                            addtoList = true;
                            break;
                        }
                    }

                    if (addtoList)
                    {
                        list.Add(info);
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// Establece los permisos de la entidad tras el cambio de estado
        /// </summary>
        /// <param name="stateInfo"></param>
        /// <param name="staticContent"></param>
        public void SetWorkflowPermissions(IContent staticContent, StateInfo stateInfo)
        {
            var sc = staticContent as StaticContent;

            if (stateInfo.RolesPermissions.Count <= 0) return;

            // Borramos la cache antes de asignarle nuevos permisos            
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            authorizationService.DeletePermissionCache(staticContent);

            var content = staticContent as StaticContent;

            // Asociar los permisos del estado definidos en el xml del workflow

            //Primero obtenemos todos los permisos ordenados por un determinado rol
            foreach (var rolePermissionCollection in stateInfo.RolesPermissions.GroupBy(x => x.EntityCode))
            {
                var role = new Role();
                bool levelPermission = true;
                var sPInfo = new StaticPermissionInfo();

                //Ahora le vamos a asignar/desasignar los permisos a ese deteminado rol
                foreach (var rolePermission in rolePermissionCollection)
                {
                    role = UserService.GetRoleEntity(rolePermission.Entity, rolePermission.EntityCode, true);

                    if (role != null)
                    {
                        // Borrar los permisos propios de la entidad (solo de los roles seleccionados)
                        var allPermissions =
                            ContentPermissionRepository.FindAll().Where(
                                p => p.StaticContent.Id == staticContent.Id && p.Role == role);

                        foreach (var p in allPermissions)
                        {
                            ContentPermissionRepository.Delete(p);
                        }

                        foreach (var permission in rolePermission.Permissions)
                        {
                            // Si no se ha indicado ningún permiso heredará los del padre...
                            if (string.IsNullOrEmpty(permission)) continue;

                            try
                            {
                                var level = (ContentPermissionLevel)Enum.Parse(typeof(ContentPermissionLevel), permission);

                                switch (level)
                                {
                                    case ContentPermissionLevel.None:
                                        AuthorizationService.SetStaticPermission(false, false, false, content, role);
                                        break;
                                    case ContentPermissionLevel.Access:
                                        AuthorizationService.SetStaticPermission(true, false, false, content, role);
                                        break;
                                    case ContentPermissionLevel.Modify:
                                        AuthorizationService.SetStaticPermission(true, true, false, content, role);
                                        break;
                                    case ContentPermissionLevel.Total:
                                        AuthorizationService.SetStaticPermission(true, true, true, content, role);
                                        break;
                                    case ContentPermissionLevel.Inherit:
                                        AuthorizationService.DeleteLocalStaticPermissions(content, role);
                                        break;
                                }
                            }
                            catch (ArgumentException)
                            {
                                levelPermission = false;

                                var permissionName = permission.TrimStart(new[] { '+', '-' });
                                var permissionAllow = !permission.StartsWith("-", StringComparison.Ordinal);

                                var permissionNameType = (ContentPermissionType)Enum.Parse(typeof(ContentPermissionType), permissionName, true);

                                switch (permissionNameType)
                                {
                                    case ContentPermissionType.Delete:
                                        sPInfo.Delete = permissionAllow;
                                        break;
                                    case ContentPermissionType.Edit:
                                        sPInfo.Edit = permissionAllow;
                                        break;
                                    default:
                                        sPInfo.View = permissionAllow;
                                        break;
                                }

                            }
                        }
                    }
                }

                if (!levelPermission)
                {
                    AuthorizationService.SetStaticPermission(sPInfo.View, sPInfo.Edit, sPInfo.Delete, content, role);
                }
            }

            if (sc != null)
            {
                //Vovemos a reconstruirle la cache despues de asignar los permisos.
                sc.AclEntries.Clear();
                authorizationService.RebuildPermissionCache(sc);
            }
        }

        public TransitionInfo GetTransitionWithCheckedGuard<T>(string transition, T item, WorkflowContextBase workflowContext) where T : IWorkflableContent
        {
            if (!string.IsNullOrEmpty(transition))
            {
                var wf = this.LoadWorkflow(item);

                if (wf != null)
                {
                    var transitionInfo = wf.GetTransitionInfo(transition);

                    if (transitionInfo != null)
                    {
                        if (transitionInfo.Guard == null)
                        {
                            // La transición no tiene guarda
                            return transitionInfo;
                        }

                        // Ejecutamos la guarda
                        try
                        {
                            var instanceGuard = ServiceLocator.Current.GetInstance<IWorkflowGuard>(transitionInfo.Guard.Name + "Guard");

                            if (workflowContext == null)
                            {
                                workflowContext = new WorkflowContextBase(transitionInfo.InitialStateName,
                                                                          transitionInfo.TransitionName,
                                                                          HttpContext.Current.User) {Content = item};
                            }

                            var guardResult = instanceGuard.Execute(workflowContext, transitionInfo.Guard.WorkflowGuardParams);

                            transitionInfo.GuardFails = !guardResult.IsSuccess;
                            transitionInfo.GuardFailMessage = guardResult.Message;
                        }
                        catch (Exception ex)
                        {
                            transitionInfo.GuardFails = true;
                            transitionInfo.GuardFailMessage = ex.ToString();
                        }

                        return transitionInfo;
                    }
                }
            }

            return null;
        }

        public WorkflowResult ValidateXml(string workflowPath)
        {
            // Validamos estructura
            var workflowRepository = RepositoryService.GetRepository(NetworkModule.WorkflowRepository);

            var xmlPath = Path.Combine(workflowRepository.RootPath, workflowPath);
            var xsdPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Content/Xsd/workflow.xsd");

            var result = XMLValidator.Validate(xmlPath, xsdPath, "urn:workflow-configuration");

            switch (result.Result)
            {
                case XmlValidationResult.Ok:

                    //Validamos contenidos
                    return ValidateXmlContent(xmlPath);

                case XmlValidationResult.Invalid:

                    return new WorkflowResult(false, result.Message);
            }

            return new WorkflowResult(false, result.Message);
        }


        public WorkflowResult ValidateXmlContent(string workflowPath)
        {
            if (string.IsNullOrEmpty(workflowPath) || !System.IO.File.Exists(workflowPath))
            {
                return new WorkflowResult(false, "No se encuentra el fichero xml");
            }

            XmlStateMachineConfiguration config;

            using (var stream = new FileStream(workflowPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var serializer = new XmlSerializer(typeof(XmlStateMachineConfiguration));
                var reader = XmlReader.Create(stream);

                try
                {
                    config = serializer.Deserialize(reader) as XmlStateMachineConfiguration;
                }
                catch (InvalidOperationException ex)
                {
                    return new WorkflowResult(false, ex.Message);
                }
            }

            // Validamos transiciones
            foreach (var transition in config.Transitions)
            {
                // Comprobamos que no hayan 2 transiciones con el mismo nombre
                if (config.Transitions.Count(x => x.TransitionName == transition.TransitionName) > 1)
                {
                    return new WorkflowResult(false, string.Format("Existe más de una transición con el nombre {0}", transition.TransitionName));
                }

                // Comprobamos que el estado inicial es un estado existente
                if (!config.States.Any(state => state.StateName == transition.InitialStateName))
                {
                    return new WorkflowResult(false,
                                                        string.Format(
                                                            "La transición \"{0}\" tiene un estado inicial no definido.",
                                                            transition.TransitionName));
                }

                // Comprobamos que el estado final es un estado existente
                if (!config.States.Any(state => state.StateName == transition.FinalStateName))
                {
                    return new WorkflowResult(false,
                                                        string.Format(
                                                            "La transición \"{0}\" tiene un estado final no definido.",
                                                            transition.TransitionName));
                }
            }

            bool someTransactionIsInitial = false;
            
            foreach (var state in config.States)
            {                
                foreach (var rolePermission in state.RolesPermissions)
                {
                    // Comprobamos que los códigos de los roles existen
                    var role = UserService.GetRoleEntity(rolePermission.Entity, rolePermission.EntityCode, true);

                    if (role == null)
                    {
                        return new WorkflowResult(false, string.Format("No existe ninguna entidad \"{0}\" con código \"{1}\" a la que se le puedan asociar permisos.", rolePermission.Entity ?? "rol", rolePermission.EntityCode));
                    }

                    // Validamos que el nombre del permiso exista en abox
                    foreach (var permission in rolePermission.Permissions)
                    {
                        if (string.IsNullOrEmpty(permission)) continue;

                        ContentPermissionType permissionType;
                        ContentPermissionLevel permissionLevel;
                        if (!Enum.TryParse(permission, out permissionLevel) && !Enum.TryParse(permission, out permissionType))
                        {
                            return new WorkflowResult(false, string.Format("Se ha indicado un nombre de permiso no reconocido por abox: {0}", permission));
                        }
                    }
                }

                if (state.IsInitial)
                {
                    someTransactionIsInitial = true;
                }
            }

            // Debe haber al menos un estado inicial
            if (!someTransactionIsInitial)
            {
                return new WorkflowResult(false, "No se ha declarado ningún estado inicial");
            }

            foreach (var transition in config.Transitions)
            {
                // Validamos roles de las transiciones
                foreach (var roleEntity in transition.EntityRoles)
                {
                    var role = UserService.GetRoleEntity(roleEntity.Entity, roleEntity.Code, true);

                    if (role == null)
                    {
                        return new WorkflowResult(false, string.Format("No existe ninguna entidad \"{0}\" con código \"{1}\" a la que se le puedan asociar permisos.", roleEntity.Entity ?? "rol", roleEntity.Code));
                    }
                }

                // Validamos las acciones
                foreach (var action in transition.Actions)
                {
                    try
                    {
                        var instanceMethod = ServiceLocator.Current.GetInstance<IWorkflowAction>(action.Name + "Action");

                        var result = instanceMethod.Validate(action);

                        if (!result.IsSuccess)
                        {

                            Match match = Regex.Match(result.Message, @"par[aá]metro\s*[""'.]*([\wÁÉÍÓÚÜÑáéíóúüñ\-]+)");

                            if (match.Success)
                            {
                                string parametro = match.Groups[1].Value;
                                var paramWorkflow = action.WorkflowParams.Where(x => x.Name.ToLower() == parametro.ToLower()).FirstOrDefault();
                                if (paramWorkflow != null && !string.IsNullOrEmpty(paramWorkflow.Value))
                                {
                                    result.Message += $"(TransitionName: {transition.TransitionName}) - Valor del parametro ({paramWorkflow.Value})";
                                }
                                else
                                {
                                    result.Message += $"(TransitionName: {transition.TransitionName})";
                                }

                            }
                            else
                            {
                                result.Message += $"(TransitionName: {transition.TransitionName})";
                            }

                            return new WorkflowResult(false, result.Message);
                        }

                    }
                    catch (ActivationException)
                    {
                        return new WorkflowResult(false,
                                                            string.Format(
                                                                "La acción \"{0}\" no se reconoce en el sistema.",
                                                                action.Name));
                    }
                }

                // Validamos la guarda
                if (transition.Guard != null)
                {
                    try
                    {
                        var instanceMethod = ServiceLocator.Current.GetInstance<IWorkflowGuard>(transition.Guard.Name + "Guard");

                        var result = instanceMethod.Validate(transition.Guard);

                        if (!result.IsSuccess)
                        {
                            Match match = Regex.Match(result.Message, @"par[aá]metro\s*[""'.]*([\wÁÉÍÓÚÜÑáéíóúüñ\-]+)");

                            if (match.Success)
                            {
                                string parametro = match.Groups[1].Value;
                                var paramWorkflow = transition.Guard.WorkflowGuardParams.Where(x => x.Name.ToLower() == parametro.ToLower()).FirstOrDefault();
                                if (paramWorkflow != null && !string.IsNullOrEmpty(paramWorkflow.Value))
                                {
                                    result.Message += $"(TransitionName: {transition.TransitionName}) - Valor del parametro ({paramWorkflow.Value})";
                                }
                                else
                                {
                                    result.Message += $"(TransitionName: {transition.TransitionName})";
                                }

                            }
                            else
                            {
                                result.Message += $"(TransitionName: {transition.TransitionName})";
                            }

                            return new WorkflowResult(false, result.Message);
                        }
                    }
                    catch (ActivationException)
                    {
                        return new WorkflowResult(false,
                                                            string.Format(
                                                                "La guarda \"{0}\" no se reconoce en el sistema.",
                                                                transition.Guard.Name));
                    }
                }
            }

            return new WorkflowResult(true);
        }

        public WorkflowResult OnCreateItemWithWorkflow<T>(T item, WorkflowContextBase context) where T : IContent, ITypedNode, IHasWorkflow
        {
            var result = new WorkflowResult();

            var workflow = this.LoadWorkflow(item);

            if (workflow != null)
            {
                var initialState = workflow.StatesInfo.FirstOrDefault(x => x.StateName == item.WorkflowState);

                if (initialState == null)
                {
                    result.IsSuccess = false;

                    return result;
                }

                var hasActions = false;

                // Si es un estado inicial comprobamos si hay alguna transición a ejecutar para este estado
                if (initialState.IsInitial)
                {
                    foreach (var transition in workflow.TransitionsInfo)
                    {
                        var initialStateTransition = workflow.GetStateInfo(transition.InitialStateId) == null
                                                         ? string.Empty
                                                         : workflow.GetStateInfo(transition.InitialStateId).StateName;
                        var finalStateTransition = workflow.GetStateInfo(transition.FinalStateId) == null
                                                       ? string.Empty
                                                       : workflow.GetStateInfo(transition.FinalStateId).StateName;

                        if (item.WorkflowState == finalStateTransition &&
                            Workflow.BeforeCreateState == initialStateTransition)
                        {
                            item.WorkflowState = workflow.GetStateInfo(transition.InitialStateId).StateName;

                            context.Transition = transition.TransitionName;
                            context.InitialState = item.WorkflowState;
                            context.FinalState = transition.FinalStateName;

                            result = this.ExecuteWorkflow(item, context);
                            hasActions = true;
                            break;
                        }
                    }
                }

                // Si no se ha ejecutado ninguna transición no se habrán asignado permisos
                // ni se habrá guardado el log
                if (!hasActions)
                {
                    // Asignamos permisos

                    SetWorkflowPermissions(item, initialState);

                    // Guardamos log del cambio de estado
                    var workflowLog = new WorkflowLog
                                          {
                                              DateState = DateTime.Now.ToUniversalTime(),
                                              PreviousState = null,
                                              CurrentState = initialState.StateName,
                                              TargetId = item.Id,
                                              TransitionName = string.Empty,
                                              UserName = context.User.Identity.Name,
                                              Comments = new CultureString("es-ES", "Estado inicial")
                                          };

                    this.SaveWorkflowLog(workflowLog);
                }
            }

            return result;
        }

        public bool IsValidState<T>(T item) where T : StaticContent, IHasWorkflow, ITypedNode
        {
            var workflow = LoadWorkflow(item);

            return IsValidState(item, workflow);
        }

        public bool IsValidState<T>(T item, XmlStateMachine workflow) where T : StaticContent, IHasWorkflow, ITypedNode
        {
            if (workflow != null)
            {
                foreach (var state in workflow.StatesInfo)
                {
                    if (item.WorkflowState == state.StateName)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public WorkflowKeyword GetWorkflowKeyword(WorkflowContextBase context, string keyword)
        {
            if (string.IsNullOrEmpty(keyword)) return null;

            keyword = keyword.TrimStart('[').TrimEnd(']');

            var instanceMethod = ServiceLocator.Current.GetInstance<IWorkflowKeyword>(keyword + "Keyword");

            var result = instanceMethod.GetValue(context);

            return result;
        }

        public IEnumerable<IWorkflowKeyword> FindAllWorkflowKeywords()
        {
            var workflowKeywords = ServiceLocator.Current.GetAllInstances<IWorkflowKeyword>();

            return workflowKeywords;
        }

        public bool IsWorkflowKeyword(string keyword)
        {
            if (string.IsNullOrEmpty(keyword)) return false;

            if (!keyword.StartsWith("[") || !keyword.EndsWith("]"))
            {
                return false;
            }

            keyword = keyword.TrimStart('[').TrimEnd(']');

            IWorkflowKeyword workflowKeyword;

            try
            {
                workflowKeyword = ServiceLocator.Current.GetInstance<IWorkflowKeyword>(keyword + "Keyword");
            }
            catch (ActivationException)
            {
                return false;
            }

            return workflowKeyword != null;

        }
        public void SaveImage(Workflow item, HttpPostedFileBase fileStream, string suffix)
        {
            SaveImage(item, fileStream, suffix, null, null);
        }

        public void SaveImage(Workflow item, HttpPostedFileBase fileStream, string suffix, string id, string code)
        {
            if (fileStream == null) return;
            var notWorkflow = !(string.IsNullOrEmpty(id) || string.IsNullOrEmpty(code));
            if (!notWorkflow)
            {
                if (item == null) return;
                id = item.Id.ToString();
                code = item.Code;
            }

            suffix = "_" + suffix;

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            var baseId = id + suffix;

            var image = contentService.GetFile(baseId);

            if (image != null)
            {
                contentService.DeleteFile(image.Id);
            }
            string repo;
            if(suffix == "_AboxReportLogo")
            {
                repo = FileRepository.ImageTypeRepository;
            }
            else
            {
                repo = NetworkModule.WorkflowImagesRepository;
            }
            var ext = Path.GetExtension(fileStream.FileName);
            var file = new Core.Contents.File
            {
                Name = code + suffix,
                Code = id + suffix,
                Path = (notWorkflow ? code : id) + suffix + ext,
                Size = fileStream.ContentLength,
                MimeType = fileStream.ContentType,
                RepositoryName = repo
            };

            repositoryService.GetRepository(repo).SaveContent(fileStream.InputStream, file);

            contentService.SaveFile(file);
        }

        public List<TransitionInfo> GetForwardOrBacKTransitionInfos(StaticContent origen, string suffixOfTransition,
            IPrincipal user)
        {
            var transitions = GetWorkflowTransitions(user, (IWorkflableContent)origen, null);
            if (transitions != null)
            {
                var transitionsForB =
                    transitions.Where(
                        x =>
                            x.TransitionName.EndsWith(suffixOfTransition) ||
                            x.TransitionName.EndsWith(suffixOfTransition + "@")).ToList();
                return transitionsForB;
            }
            return new List<TransitionInfo>();
        }


        public List<TransitionInfo> GetForwardOrBacKTransitionInfosWithoutValidatingPermission(StaticContent origen, string suffixOfTransition,
            IPrincipal user)
        {
            var transitions = GetWorkflowTransitionsWithoutValidatingPermission(user, (IWorkflableContent)origen, null);
            if (transitions != null)
            {
                var transitionsForB =
                    transitions.Where(
                        x =>
                            x.TransitionName.EndsWith(suffixOfTransition) ||
                            x.TransitionName.EndsWith(suffixOfTransition + "@")).ToList();
                return transitionsForB;
            }
            return new List<TransitionInfo>();
        }

        public WorkflowResult ExecuteGoForwardOrBacKToState(StaticContent origen, string suffixOfTransition, IPrincipal user)
        {
            var result = new WorkflowResult(false, "");

            var transitionsForward = GetForwardOrBacKTransitionInfos(origen, suffixOfTransition, user);
            if (!transitionsForward.Any()) return result;
            else
            {
                foreach (var transitionInfo in transitionsForward)
                {
                    if (!transitionInfo.GuardFails)
                    {
                        var context = new WorkflowContextBase(transitionInfo.InitialStateName, transitionInfo.FinalStateName, transitionInfo.TransitionName, user)
                        {
                            Comments = new CultureString("es-ES", string.Format("Estado {0} por acción masiva en listado de tareas.", suffixOfTransition.Equals(Workflow.GoForwardState) ? "avanzado" : "retrocedido"))
                        };
                        origen.DateModified = DateTime.Now.ToUniversalTime();
                        var workflowResult = ExecuteWorkflow((IWorkflableContent)origen, context);
                        if (workflowResult.IsSuccess)
                        {
                            result.Message = "StateOrigen-" + ((IWorkflableContent)origen).WorkflowState;
                        }
                        else
                        {
                            result.Message = origen.Code + " - " +
                                                workflowResult.Message.Replace("<br/><br/>", " ") + "</br>";
                        }
                        result.IsSuccess = true;
                        break;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(result.Message))
                            result.Message = origen.Code + " - " +
                                        transitionInfo.GuardFailMessage.Replace("<br/><br/>", " ") +
                                        "</br>";    
                    }
                }
            }
            
            
            return result;
        }


        public WorkflowResult ExecuteGoForwardOrBacKToStateWithoutValidatingPermission(StaticContent origen, string suffixOfTransition, IPrincipal user)
        {
            var result = new WorkflowResult(false, "");

            var transitionsForward = GetForwardOrBacKTransitionInfosWithoutValidatingPermission(origen, suffixOfTransition, user);
            if (!transitionsForward.Any()) return result;
            else
            {
                foreach (var transitionInfo in transitionsForward)
                {
                    if (!transitionInfo.GuardFails)
                    {
                        var context = new WorkflowContextBase(transitionInfo.InitialStateName, transitionInfo.FinalStateName, transitionInfo.TransitionName, user)
                        {
                            Comments = new CultureString("es-ES", string.Format("Estado {0} por acción masiva en listado de tareas.", suffixOfTransition.Equals(Workflow.GoForwardState) ? "avanzado" : "retrocedido"))
                        };
                        origen.DateModified = DateTime.Now.ToUniversalTime();
                        var workflowResult = ExecuteWorkflowWithoutValidatingPermission((IWorkflableContent)origen, context);
                        if (workflowResult.IsSuccess)
                        {
                            result.Message = "StateOrigen-" + ((IWorkflableContent)origen).WorkflowState;
                        }
                        else
                        {
                            result.Message = origen.Code + " - " +
                                                workflowResult.Message.Replace("<br/><br/>", " ") + "</br>";
                        }
                        result.IsSuccess = true;
                        break;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(result.Message))
                            result.Message = origen.Code + " - " +
                                        transitionInfo.GuardFailMessage.Replace("<br/><br/>", " ") +
                                        "</br>";
                    }
                }
            }


            return result;
        }

        public WorkflowResult ValidateTransitionsContent(StaticContent origen, string suffixOfTransition, IPrincipal user)
        {
            var result = new WorkflowResult(false, "");

            try
            {
                var transitions = GetForwardOrBacKTransitionInfos(origen, suffixOfTransition, user);

                if (transitions.Count > 0)
                {
                    result.IsSuccess = true;
                }
                else
                {
                    result.IsSuccess = false;
                }

                return result;
            }
            catch (Exception e)
            {
                result.IsSuccess = false;
                result.Message = e.Message;
                return result;
            }

        }

        public WorkflowResult ExecuteGoForwardOrBacKToStateMasive(StaticContent origen, string suffixOfTransition, IPrincipal user, string massiveUser)
        {
            var result = new WorkflowResult(false, "");

            var transitionsForward = GetForwardOrBacKTransitionInfos(origen, suffixOfTransition, user);
            if (!transitionsForward.Any()) return result;
            else
            {
                foreach (var transitionInfo in transitionsForward)
                {
                    if (!transitionInfo.GuardFails)
                    {
                        var context = new WorkflowContextBase(transitionInfo.InitialStateName, transitionInfo.FinalStateName, transitionInfo.TransitionName, user)
                        {
                            Comments = new CultureString("es-ES", string.Format("Estado {0} por acción masiva en listado de tareas.", suffixOfTransition.Equals(Workflow.GoForwardState) ? "avanzado" : "retrocedido"))
                        };
                        origen.DateModified = DateTime.Now.ToUniversalTime();
                        var workflowResult = ExecuteWorkflowMasive((IWorkflableContent)origen, context, massiveUser);
                        if (workflowResult.IsSuccess)
                        {
                            result.Message = workflowResult.Message +" StateOrigen-" + ((IWorkflableContent)origen).WorkflowState;
                            var items = transitionInfo.Actions.Select(x => x.Name);
                            result.IsSuccess = true;
                        }
                        else
                        {
                            var items = transitionInfo.Actions.Select(x => x.Name);
                           
                            result.Message = origen.Code + " - " +
                                                workflowResult.Message.Replace("<br/><br/>", " ") + "</br>";
                            if (items.Contains("SendCustomMail"))
                            {
                                result.Message = result.Message + " SendCustomMail";
                            }
                            result.IsSuccess = false;
                        }
                        
                        break;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(result.Message))
                            result.Message = origen.Code + " - " +
                                        transitionInfo.GuardFailMessage.Replace("<br/><br/>", " ") +
                                        "</br>";
                    }
                }
            }


            return result;
        }

        public WorkflowResult OnCreateItemWithWorkflowMassive<T>(T item, WorkflowContextBase context) where T : IContent, ITypedNode, IHasWorkflow
        {
            var result = new WorkflowResult();

            var workflow = this.LoadWorkflow(item);

            if (workflow != null)
            {
                var initialState = workflow.StatesInfo.FirstOrDefault(x => x.StateName == item.WorkflowState);

                if (initialState == null)
                {
                    result.IsSuccess = false;

                    return result;
                }

                // Si no se ha ejecutado ninguna transición no se habrán asignado permisos
                // ni se habrá guardado el log
                
                // Asignamos permisos
                SetWorkflowPermissions(item, initialState);

                // Guardamos log del cambio de estado
                var workflowLog = new WorkflowLog
                {
                    DateState = DateTime.Now.ToUniversalTime(),
                    PreviousState = null,
                    CurrentState = initialState.StateName,
                    TargetId = item.Id,
                    TransitionName = string.Empty,
                    UserName = context.User.Identity.Name,
                    Comments = new CultureString("es-ES", "Estado inicial")
                };

                this.SaveWorkflowLog(workflowLog);

                result.IsSuccess = true;
            }

            return result;
        }

        #region "Eventos"

        public static event EventHandler<SaveEventArgs> BeforeSavingWorkflow;

        public void OnBeforeSavingWorkflow(Workflow workflow, SaveEventArgs e)
        {
            if (BeforeSavingWorkflow != null)
            {
                BeforeSavingWorkflow(workflow, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterSavingWorkflow;

        public void OnAfterSavingWorkflow(Workflow workflow, SaveEventArgs e)
        {
            if (AfterSavingWorkflow != null)
            {
                AfterSavingWorkflow(workflow, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> DeletingWorkflowValidation;

        public void OnDeletingWorkflowValidation(Workflow workflow, DeleteEventArgs e)
        {
            if (DeletingWorkflowValidation != null)
            {
                DeletingWorkflowValidation(workflow, e);
            }
        }


        public static event EventHandler<DeleteEventArgs> BeforeDeletingWorkflow;

        public void OnBeforeDeletingWorkflow(Workflow workflow, DeleteEventArgs e)
        {
            if (BeforeDeletingWorkflow != null)
            {
                BeforeDeletingWorkflow(workflow, e);
            }
        }

        public static event EventHandler<EventArgs> BeforeExecuteMultipleTransition;

        public static void OnBeforeExecuteMultipleTransition(MultipleTransitionModel model, EventArgs e)
        {
            if (BeforeExecuteMultipleTransition != null)
            {
                BeforeExecuteMultipleTransition(model, e);
            }
        }

        public static event EventHandler<EventArgs> AfterExecuteMultipleTransition;

        public static void OnAfterExecuteMultipleTransition(IList<MultipleTransitionResult> results, EventArgs e)
        {
            if (AfterExecuteMultipleTransition != null)
            {
                AfterExecuteMultipleTransition(results, e);
            }
        }

        #endregion

    }
}
