namespace Adapting.TRD
{
    using System.Web.Mvc;

    public class TRDRoutes : AreaRegistration
    {
        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute("TRD_Default", "TRD/{controller}/{action}/{id}", new { controller = "TRD", action = "Upload", id = "" });
        }

        public override string AreaName
        {
            get { return TRDModule.ModuleName; }
        }
    }
}