namespace Adapting.CustomAmerica
{
    using System.Web.Mvc;

    public class CustomAmericaRoutes : AreaRegistration
    {
        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute("CustomAmerica_Default",
               "CustomAmerica/{controller}/{action}/{id}",
               new { controller = "Home", action = "Index", id = "" });
        }

        public override string AreaName
        {
            get { return CustomAmericaModule.ModuleName; }
        }
    }
}
