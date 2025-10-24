namespace Adapting.Core.Workflow
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using System.Xml.Serialization;
    using Common.Interfaces;
    using Guards;
    using Interfaces;
    using Actions;
    using Microsoft.Practices.ServiceLocation;
    using Sanford.StateMachineToolkit;
    using Adapting.Common.Providers;
    using System.Web;

    /// <summary>
    /// Máquina de estados de publicación de notícias.
    /// </summary>
    public class XmlStateMachine : InformativeStateMachine
    {
        /// <summary>
        /// Contienet los estados de la máquina de estados
        /// </summary>
        public IList<string> WorkflowStates { get; private set; }

        /// <summary>
        /// Contiene las transiciones de la máquina de estados
        /// </summary>
        public IList<string> TransitionNames { get; private set; }

        /// <summary>
        /// Obtiene o establece las acciones posibles a ejecutar por el workflow
        /// </summary>
        /// <value>The workflow items.</value>
        public IList<WorkflowAction> WorkflowActions { get; private set; }

        /// <summary>
        /// Obtiene o establece las guardas a comprobar
        /// </summary>
        /// <value>The workflow items.</value>
        public IList<WorkflowGuard> WorkflowGuards { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PostStateMachine"/> class.
        /// </summary>
        /// <param name="workflow">Una entidad que tiene workflow.</param>
        /// <param name="workflowPath">Ruta donde se encuentra la configuración del workflow</param>
        public XmlStateMachine(IHasWorkflow workflow, string workflowPath): base(workflow)
        {
            this.WorkflowActions = new List<WorkflowAction>();
            this.WorkflowGuards = new List<WorkflowGuard>();
            this.WorkflowStates = new List<string>();
            this.TransitionNames = new List<string>();
            
            this.SetupStateMachine(workflowPath);

            var stateInfo = GetStateInfo(workflow.WorkflowState);
            this.Initialize(stateInfo == null ? 0 : stateInfo.StateId);
        }

        ///<summary>
        ///</summary>
        ///<param name="workflowPath"></param>
        public XmlStateMachine(string workflowPath)
        {
            this.WorkflowActions = new List<WorkflowAction>();
            this.WorkflowGuards = new List<WorkflowGuard>();
            this.WorkflowStates = new List<string>();
            this.TransitionNames = new List<string>();

            this.SetupStateMachine(workflowPath);
        }

        /// <summary>
        /// Obtiene las transiciones disponibles a partir del estado actual del workflow
        /// </summary>
        /// <returns>Listado de transiciones.</returns>
        public override IList<TransitionInfo> AvailableTransitions
        {
            get
            {
                var transitions = new List<TransitionInfo>();

                foreach (var transition in this.TransitionsInfo)
                {
                    if (this.CurrentStateID == transition.InitialStateId)
                    {
                        transitions.Add(transition);                        
                    }
                }

                return transitions;
            }
        }

        /// <summary>
        /// Inicializa la máquina de estados a partir del xml de configuración
        /// </summary>
        private void SetupStateMachine(string workflowPath)
        {
            XmlStateMachineConfiguration config;

            using(var stream = new FileStream(workflowPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var serializer = new XmlSerializer(typeof(XmlStateMachineConfiguration));
                var reader = XmlReader.Create(stream);

                try
                {
                    config = serializer.Deserialize(reader) as XmlStateMachineConfiguration;
                }
                catch(InvalidOperationException)
                {
                    // Worklflow inválido - seguramente por alguna etiqueta mal cerrada
                    return;
                }
            }
            
            // Load state names
            var stateIndex = 0;

            if (config != null)
            {
                foreach(var state in config.States)
                {
                    state.StateId = stateIndex;
                
                    StatesInfo.Add(state);
                    WorkflowStates.Add(state.StateName);

                    stateIndex++;
                }

                foreach (var transition in config.Transitions)
                {
                    this.TransitionNames.Add(transition.TransitionName);

                    // Un manejador ejecutará todas las acciones definidas que tenga la transición
                    var actionHandlers = new ActionHandler[1];
                    if (transition.Actions.Count() > 0)
                    {
                        actionHandlers[0] = (ActionHandler)Delegate.CreateDelegate(typeof(ActionHandler), this, "ExecuteAction");
                    }

                    WorkflowGuard workflowGuard = null;

                    if (transition.Guard != null)
                    {
                        workflowGuard = new WorkflowGuard(transition.InitialStateName, transition.TransitionName,
                                                          transition.Guard.Name, transition.Guard.WorkflowGuardParams);

                        this.WorkflowGuards.Add(workflowGuard);

                        // Creamos manejador para la guarda (precondición de la transición)              
                        var guardHandler = (GuardHandler)Delegate.CreateDelegate(typeof(GuardHandler), this, "CheckGuard");

                        // Añadimos transición con guarda
                        this.AddTransition(this.WorkflowStates.IndexOf(transition.InitialStateName), this.TransitionNames.IndexOf(transition.TransitionName), guardHandler, this.WorkflowStates.IndexOf(transition.FinalStateName), actionHandlers);
                    }
                    else
                    {
                        // Añadimos transición sin guarda
                        this.AddTransition(this.WorkflowStates.IndexOf(transition.InitialStateName), this.TransitionNames.IndexOf(transition.TransitionName), this.WorkflowStates.IndexOf(transition.FinalStateName), actionHandlers);
                    }

                    foreach (var action in transition.Actions)
                    {                    

                        action.StateName = transition.InitialStateName;
                        action.Transition = transition.TransitionName;

                        this.WorkflowActions.Add(action);
                    }

                    transition.FinalStateId = this.WorkflowStates.IndexOf(transition.FinalStateName);
                    transition.Guard = workflowGuard;
                    transition.InitialStateId = this.WorkflowStates.IndexOf(transition.InitialStateName);
                    transition.TransitionId = this.TransitionNames.IndexOf(transition.TransitionName);

                    this.TransitionsInfo.Add(transition);
                }
            }

            this.TransitionCompleted += this.UpdateState;
        }

        /// <summary>
        /// Método encargado de ejecutar la acción que corresponda
        /// </summary>
        /// <param name="workflowActions">El primer objeto de esta array es el Context, los demás contienen las posibles acciones del wf</param>
        [SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Se usa como delegado")]
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "No se sabe qué excepción lanzan las acciones.")]
        public void ExecuteAction(object[] workflowActions)
        {
            if (workflowActions != null && workflowActions.Count() > 2)
            {
                var workflowContext = workflowActions[0] as WorkflowContextBase;
                var partialMessage = string.Empty;

                for (var i = 2; i < workflowActions.Count(); i++)
                {
                    if (((WorkflowResult) workflowActions[1]).IsExceptionThrown)
                    {
                        // Si en alguna acción previa ha fallado algo, no continúo ejecutando
                        break;
                    }

                    var workflowItem = workflowActions[i] as WorkflowAction;

                    if (workflowItem != null)
                    {
                        try
                        {
                            ErrorLogAction(workflowContext, workflowItem.Name + "Action", $"Ejecutando accion {workflowItem.Name}Action");

                            var instanceMethod = ServiceLocator.Current.GetInstance<IWorkflowAction>(workflowItem.Name + "Action");

                            var result = instanceMethod.Execute(workflowContext, workflowItem.WorkflowParams);

                            // Concatenamos los mensajes de respuesta de todas las acciones que se ejecutan
                            if (!string.IsNullOrEmpty(result.Message))
                            {                                
                                partialMessage = !string.IsNullOrEmpty(partialMessage)
                                    ? string.Format("{0}<br/>{1}", partialMessage, result.Message)
                                    : result.Message;

                                result.Message = partialMessage;
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(partialMessage))
                                {
                                    result.Message = partialMessage;
                                }
                            }

                            ErrorLogAction(workflowContext, workflowItem.Name + "Action", $"Mesaje retornado por la accion: {result.Message}");

                            if (workflowItem?.Name == "CreateTaskRolesMetadataConditional" && !result.IsSuccess)
                            {
                                workflowActions[1] = new WorkflowResult
                                {
                                    ActionToRedirect = "CreateTaskRolesMetadataConditional",
                                    IsExceptionThrown = true,
                                    Message = $"{result.Message} - Ha habido un error en alguna acción tras el cambio de estado: accion CreateTaskRolesMetadataConditional"
                                };

                                ErrorLogAction(workflowContext, workflowItem.Name + "Action", $"Ha habido un error en la accion {workflowItem.Name}Action");
                            }
                            else if(workflowItem?.Name == "CreateResponseCaseFolder")
                            {
                                var sc = workflowContext.Content as Contents.StaticContent;
                                ErrorLogAction(workflowContext, workflowItem.Name + "Action", $"Parent actual de la entidad {sc.Parent.Id} - ({sc.Parent.Name})");
                            }
                            else
                            {
                                workflowActions[1] = result;
                            }

                            ErrorLogAction(workflowContext, workflowItem.Name + "Action", $"Finalizando ejecucion de accion {workflowItem.Name}Action --> resultado de la ejecucion: {result.IsSuccess}");
                        }                        
                        catch (Exception ex)
                        {
                            ErrorLogAction(workflowContext, workflowItem.Name + "Action", $"Ha habido un error en la accion {workflowItem.Name}Action --> {ex.Message}");
                            workflowActions[1] = new WorkflowResult
                                                     {
                                                         IsExceptionThrown = true,
                                                         Exception = ex,
                                                         Message = "Ha habido un error en alguna acción tras el cambio de estado: " + ex.Message
                                                     };
                        }
                    }
                }
            }
        }

        private void ErrorLogAction(WorkflowContextBase WorkflowContextBase, string NameAction, string errorMsg)
        {
            try
            {
                string machineName = HttpContext.Current?.Server?.MachineName ?? Environment.MachineName;
                string userName = HttpContext.Current?.User?.Identity?.Name ?? "Anonymous";
                string parameters = $"({machineName}) - ({userName}) - {DateTime.Now}";

                var DirectoryApp = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"),
                $@"Logs\Transiciones\{WorkflowContextBase.Transition}\Actions\{NameAction}\{DateTime.Now.Year.ToString("0000")}\{DateTime.Now.Month.ToString("00")}\{DateTime.Now.Day.ToString("00")}");

                if (!Directory.Exists(DirectoryApp))
                    Directory.CreateDirectory(DirectoryApp);

                using (var globalLog = new StreamWriter($"{DirectoryApp}/{NameAction}.log", true))
                {
                    errorMsg = $"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.fffffff")} => {parameters} - {WorkflowContextBase.Content.Id} => {WorkflowContextBase.Content.Code} ==> {errorMsg} \n ";
                    globalLog.WriteLine(errorMsg);
                }
            }
            catch (Exception e)
            {
            }
        }


        /// <summary>
        /// Método genérico para la ejecución de guardas
        /// </summary>
        /// <param name="workflowGuards"></param>
        [SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Se usa como delegado")]
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "No se sabe que excepción lanza la guarda.")]
        public bool CheckGuard(object[] workflowGuards)
        {
            if (workflowGuards != null && workflowGuards.Count() > 2)
            {
                var workflowContext = workflowGuards[0] as WorkflowContextBase;

                for (var i = 1; i < workflowGuards.Count(); i++)
                {
                    var workflowGuard = workflowGuards[i] as WorkflowGuard;

                    if (workflowGuard != null)
                    {
                        try
                        {
                            var instanceGuard = ServiceLocator.Current.GetInstance<IWorkflowGuard>(workflowGuard.Name + "Guard");

                            var result = instanceGuard.Execute(workflowContext, workflowGuard.WorkflowGuardParams);

                            workflowGuards[1] = result;

                            if (!result.IsSuccess)
                            {
                                // Si la guarda ya no se cumple, termino la ejecución
                                return false;
                            }
                        }
                        catch (Exception ex)
                        {
                            workflowGuards[1] = new WorkflowResult
                            {
                                IsExceptionThrown = true,
                                Exception = ex
                            };
                        }
                    }
                }

                return true;
            }

            return false;
        }

        private void UpdateState(object sender, TransitionCompletedEventArgs<int, int> ev)
        {
            bool changeState = true;
            var listEventArgs = ev.EventArgs.AsQueryable();
            var filteredResults = listEventArgs.OfType<WorkflowResult>().ToList();
            foreach (var eventArgs in filteredResults)
            {
                if (!string.IsNullOrEmpty(eventArgs.ActionToRedirect) && eventArgs.ActionToRedirect.ToLower() == "createtaskrolesmetadataconditional" &&
                    (!eventArgs.IsSuccess || eventArgs.IsExceptionThrown))
                {
                    changeState = false;
                }
            }

            if (changeState)
            {
                var newState = this.GetStateInfo(ev.TargetStateID).StateName;
                if (this.WorkflowContent.WorkflowState != newState)
                {
                    this.WorkflowContent.WorkflowStateDate = DateTime.Now.ToUniversalTime();
                }

                this.WorkflowContent.WorkflowState = newState;

            }
            
        }

        /// <summary>
        /// Obtiene todos los parámetros necesarios a partir de un estado y una transición
        /// </summary>
        /// <returns>Devuelve en un array el context (posición 0) y todos los parámetros (puede que la transición realice varias acciones o tener una guarda)</returns>
        public object[] GetParams(WorkflowContextBase context)
        {
            return this.GetParams(context, new WorkflowResult());
        }

        /// <summary>
        /// Obtiene todos los parámetros necesarios a partir de un estado y una transición
        /// </summary>
        /// <returns>Devuelve en un array el context (posición 0) y todos los parámetros (puede que la transición realice varias acciones o tener una guarda)</returns>
        [Obsolete("No pasar el result vacío como parámetro.")]
        public object[] GetParams(WorkflowContextBase context, WorkflowResult result)
        {
            // FIXME: validar si el nombre de transición es único, en tal caso, ¿por qué se filtra también por estado?
            var actions = (from p in this.WorkflowActions
                         where p.StateName == context.InitialState && p.Transition == context.Transition
                         select p).ToList();

            var guards = (from p in this.WorkflowGuards
                          where p.StateName == context.InitialState && p.Transition == context.Transition
                              select p).ToList();


            var workflowItems = new object[actions.Count + guards.Count + 2];

            workflowItems[0] = context;

            if (actions.Count == 0)
            {
                result.IsSuccess = true;
            }

            workflowItems[1] = result;

            var count = 2;
                          
            foreach (var action in actions)
            {
                workflowItems[count] = action;
                count++;
            }                           

            foreach (var guard in guards)
            {
                workflowItems[count] = guard;
                count++;
            }                            

            return workflowItems;
        }
    }
}