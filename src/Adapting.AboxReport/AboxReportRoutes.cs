namespace Adapting.AboxReport
{
    using System.Web.Mvc;

    public class AboxReportRoutes : AreaRegistration
    {
        public override string AreaName
        {
            get { return AboxReportModule.ModuleName; }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute("AboxReports_Default",
                             "AboxReport/{controller}/{action}/{id}",
                             new {controller = "Home", action = "Index", id = ""});
        }
    }
}