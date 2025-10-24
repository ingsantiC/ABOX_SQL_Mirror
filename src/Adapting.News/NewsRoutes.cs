namespace Adapting.News
{
    using System.Web.Mvc;

    using Adapting.Network;

    using Core.Web.ActionFilters;

    public class NewsRoutes : AreaRegistration
    {
        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute("News_Default",
                             "News/{controller}/{action}/{id}",
                             new {controller = "Articles", action = "HomeList", id = ""}).RouteHandler = new MvcRouteHandler();


            context.Routes.MapRoute("Render_Default", NetworkRoutes.FriendlyPrefix + "/{*FriendlyUrl}", new { controller = "Home", action = "Index", id = string.Empty, area = "Network" }).RouteHandler = new FriendlyUrlRouteHandler();                        
        }

        public override string AreaName
        {
            get { return NewsModule.ModuleName; }
        }
    }
}
