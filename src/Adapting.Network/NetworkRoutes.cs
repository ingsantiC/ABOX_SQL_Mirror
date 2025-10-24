namespace Adapting.Network
{
    using System.Web.Mvc;

    public class NetworkRoutes : AreaRegistration
    {
        /// <summary>
        /// Prefijo utilizado para las rutas amigables. 
        /// TODO :: mover a una entrada de configuración o bien prescindir de él, identificando de otra forma si se trata de una url amigable o no
        /// </summary>
        public static string FriendlyPrefix = "cms";

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute("Core_Default",
                             "Core/{controller}/{action}/{id}",
                             new { controller = "Home", action = "Index", id = "" }).RouteHandler = new MvcRouteHandler();

         }

        public override string AreaName
        {
            get { return "Network"; }
        }
    }
}
