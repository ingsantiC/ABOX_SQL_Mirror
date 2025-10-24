namespace Adapting.Core.Workflow
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using Common.Interfaces;
    using Membership;
    using Microsoft.Practices.ServiceLocation;
    using Sanford.StateMachineToolkit;

    /// <summary>
    /// Extensión de la máquina pasiva para proveer información sobre su propio estado y los
    /// estados adyacentes.
    /// </summary>
    public abstract class InformativeStateMachine : PassiveStateMachine
    {
        private IHasWorkflow workflow;

        private readonly IList<TransitionInfo> transitionsInfo;
        private readonly IList<StateInfo> statesInfo;

        /// <summary>
        /// Obtiene información sobre los estados del worklow
        /// </summary>
        public IList<StateInfo> StatesInfo { get { return this.statesInfo; } }

        /// <summary>
        /// Contiene un listado con la información disponible de todas las transiciones del workflow
        /// </summary>
        public IList<TransitionInfo> TransitionsInfo { get { return this.transitionsInfo; } }


        private static IUserService userService;

        public static IUserService UserService
        {
            get { return userService ?? (userService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InformativeStateMachine"/> class.
        /// </summary>
        /// <param name="workflow">An entity that has workflow.</param>
        protected InformativeStateMachine(IHasWorkflow workflow)
        {
            this.workflow = workflow;
            
            this.statesInfo = new List<StateInfo>();
            this.transitionsInfo= new List<TransitionInfo>();
        }

        protected InformativeStateMachine()
        {
            this.statesInfo = new List<StateInfo>();
            this.transitionsInfo = new List<TransitionInfo>();
        }

        /// <summary>
        /// Gets or sets the content associated to the workflow.
        /// </summary>
        /// <value>The content of the workflow.</value>
        protected IHasWorkflow WorkflowContent
        {
            get
            {
                return this.workflow;
            }
        }

        /// <summary>
        /// Obtiene información del estado a partir del id
        /// </summary>
        /// <param name="stateId"></param>
        /// <returns></returns>
        public StateInfo GetStateInfo(int stateId)
        {
            return (from stateInfo in StatesInfo
                    where stateInfo.StateId == stateId
                    select stateInfo).SingleOrDefault();
        }

        /// <summary>
        /// Obtiene información del estado a partir del nombre
        /// </summary>
        /// <param name="stateName">Nombre del estado</param>
        /// <returns></returns>
        public StateInfo GetStateInfo(string stateName)
        {
            return (from stateInfo in StatesInfo
                    where stateInfo.StateName == stateName
                    select stateInfo).SingleOrDefault();
        }

        /// <summary>
        /// Listado con los estados iniciales del workflow
        /// </summary>
        public IList<StateInfo> InitialStates
        {
            get
            {
                return (from stateInfo in StatesInfo
                        where stateInfo.IsInitial
                        select stateInfo).ToList();
            }
        }

            /// <summary>
        /// Obtiene información de la transición a partir del id
        /// </summary>
        /// <param name="transitionId">Nombre de la transición</param>
        /// <returns></returns>
        public TransitionInfo GetTransitionInfo(int transitionId)
        {
            return (from transitionInfo in TransitionsInfo
                    where transitionInfo.TransitionId == transitionId
                    select transitionInfo).SingleOrDefault();
        }

        /// <summary>
        /// Obtiene información de la transición a partir del nombre
        /// </summary>
        /// <param name="transitionName">Nobmre de la transición</param>
        /// <returns></returns>
        public TransitionInfo GetTransitionInfo(string transitionName)
        {
            return (from transitionInfo in TransitionsInfo
                    where transitionInfo.TransitionName == transitionName
                    select transitionInfo).SingleOrDefault();
        }

        /// <summary>
        /// Obtiene las transiciones disponibles a partir del estado actual del workflow
        /// </summary>
        /// <returns>Listado de transiciones.</returns>
        public abstract IList<TransitionInfo> AvailableTransitions { get; }

        /// <summary>
        /// Determina si un usuario tiene permiso para ejecutar una transición del workflow,
        /// si no se han definido roles en la transición todos los usuarios tienen permiso
        /// </summary>
        /// <param name="transition"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public static bool CheckExecutePermission(IPrincipal user, TransitionInfo transition)
        {
            if (transition != null && user != null)
            {
                if (transition.EntityRoles.Count == 0)
                {
                    return true;
                }

                if (user.IsInRole("__PART__") || user.IsInRole("__SUP__"))
                {
                    return true;
                }

                var allRoles = new List<string>();

                foreach (var entityRole in transition.EntityRoles)
                {
                    switch (entityRole.Entity)
                    {
                        case "user":
                        case "organization":
                        
                            var role = UserService.GetRoleEntity(entityRole.Entity, entityRole.Code, false);
                            
                            if (role != null)
                            {
                                allRoles.Add(role.Code);
                            }

                            break;
                                                    
                        default:

                            allRoles.Add(entityRole.Code);

                            break;
                    }
                }

                foreach (var role in allRoles)
                {
                    if (user.IsInRole(role) || role == "__ALL__")
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}