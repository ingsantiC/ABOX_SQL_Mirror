namespace Adapting.CustomTransmilenio
{
    using System.Web.Mvc;

    public class CustomTransmilenioRoutes : AreaRegistration
    {
        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute("CustomAmerica_Default",
               "CustomTransmilenio/{controller}/{action}/{id}",
               new { controller = "Home", action = "Index", id = "" });
        }

        public override string AreaName
        {
            get { return CustomTransmilenioModule.ModuleName; }
        }
    }
}
