namespace Adapting.Network.Providers
{
    using System.Security.Principal;
    using System.Threading;
    using System.Web;
    using Core.Membership;
    using Microsoft.Practices.ServiceLocation;

    public class BasicPermissionModule : IHttpModule
    {
        private IUserService userService;

        private IUserService UserService
        {
            get
            {
                // Se comprueba el servicelocator porque en IIS se hace una llamada previa a
                // la inicialización y no está disponible.
                if (this.userService == null && ServiceLocator.Current != null)
                {
                    this.userService = ServiceLocator.Current.GetInstance<IUserService>();
                }

                return this.userService;
            }
        }

        public void Init(HttpApplication context)
        {
            context.PostAuthenticateRequest += this.ContextPostAuthenticateRequest;
        }

        public void Dispose()
        {
            // do nothing?
        }

        private void ContextPostAuthenticateRequest(object sender, System.EventArgs e)
        {
            var app = (HttpApplication) sender;

            if (app.User == null || !app.User.Identity.IsAuthenticated)
            {
                return;
            }

            var currentPrincipal = app.Application["ecm_" + app.User.Identity.Name] as IPrincipal;

            if (currentPrincipal != null)
            {
                HttpContext.Current.User = currentPrincipal;
                Thread.CurrentPrincipal = currentPrincipal;

                return;
            }

            // En caso de que no se haya podido inicializar, no se hace nada. Esto solamente
            // debería ocurrir al inicializarse el proyecto en IIS
            if (this.UserService == null)
            {
                return;
            }

            // TODO :: Esto no es ni de lejos óptimo, aun así funciona, probar con un profiler
            var framework = new NHibernate.Burrow.BurrowFramework();

            framework.InitWorkSpace();

            var currentUser = this.UserService.GetUser(app.User.Identity.Name);

            if (currentUser != null)
            {
                var principal = new UserPrincipal(currentUser);

                HttpContext.Current.User = principal;
                Thread.CurrentPrincipal = principal;

                // Cacheamos el principal en la aplicacion para evitar cargarla cada vez
                app.Application["ecm_" + app.User.Identity.Name] = principal;
            }

            framework.CloseWorkSpace();
        }
    }
}