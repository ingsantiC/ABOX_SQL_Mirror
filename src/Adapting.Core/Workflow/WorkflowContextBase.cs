namespace Adapting.Core.Workflow
{
    using System.Security.Principal;
    using System.Web;
    using Common.Culture;
    using Interfaces;

    /// <summary>
    /// Representa el contexto que se le pasa a las acciones del workflow
    /// </summary>
    public class WorkflowContextBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WorkflowContextBase"/> class.
        /// </summary>
        public WorkflowContextBase()
        {
        }

        /// <summary>        
        /// Crea una nueva instancia de la clase <see cref="WorkflowContextBase"/>.
        /// </summary>
        /// <param name="initialState">
        /// Nombre del estado
        /// </param>
        /// <param name="transition">
        /// Nombre de la transición
        /// </param>
        public WorkflowContextBase(string initialState, string transition)
        {
            this.Transition = transition;
            this.InitialState = initialState;
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="WorkflowContextBase" />.
        /// </summary>
        /// <param name="initialState">Nombre del estado</param>
        /// <param name="transition">Nombre de la transición</param>
        /// <param name="httpContext">httpContext</param>
        public WorkflowContextBase(string initialState, string transition, HttpContextBase httpContext)
        {
            this.Transition = transition;
            this.InitialState = initialState;
            this.HttpContext = httpContext;
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="WorkflowContextBase" />.
        /// </summary>
        /// <param name="initialState"></param>
        /// <param name="transition"></param>
        /// <param name="user"></param>
        public WorkflowContextBase(string initialState, string transition, IPrincipal user)
        {
            this.Transition = transition;
            this.InitialState = initialState;
            this.User = user;
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="WorkflowContextBase" />.
        /// </summary>
        /// <param name="initialState"></param>
        /// <param name="transition"></param>
        /// <param name="user"></param>
        /// <param name="httpContext"></param>
        public WorkflowContextBase(string initialState, string transition, IPrincipal user, HttpContextBase httpContext)
        {
            this.Transition = transition;
            this.InitialState = initialState;
            this.User = user;
            this.HttpContext = httpContext;
        }



        public WorkflowContextBase(string initialState, string finalState, string transition, IPrincipal user)
        {
            this.Transition = transition;
            this.InitialState = initialState;
            this.FinalState = finalState;
            this.User = user;
        }

        public WorkflowContextBase(string initialState, string finalState, string transition, IPrincipal user, HttpContextBase httpContext)
        {
            this.Transition = transition;
            this.InitialState = initialState;
            this.FinalState = finalState;
            this.User = user;
            this.HttpContext = httpContext;
        }   

        /// <summary>
        /// Obtiene o establece el nombre de la transición
        /// </summary>
        public string Transition { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre amigable de la transición
        /// </summary>
        public string TransitionViewName { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del estado inicial
        /// </summary>
        public string InitialState { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del estado final
        /// </summary>
        public string FinalState { get; set; }

        /// <summary>
        /// Obtiene o establece comentarios realizados en el cambio de estado
        /// </summary>
        public CultureString Comments { get; set; }

        /// <summary>
        /// Obtiene o establece el usuario que esta ejecutando el workflow
        /// </summary>
        public IPrincipal User { get; set; }

        /// <summary>
        /// Representa la entidad que está ejecutando el workflow
        /// </summary>
        public IWorkflableContent Content { get; set; }

        /// <summary>
        /// Representa el contexto http, para poder saber, por ejemplo, el idioma del sitio web
        /// </summary>
        public HttpContextBase HttpContext { get; set; }
    }
}
