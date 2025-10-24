namespace Adapting.Mailing
{
    using System;
    using System.Web.Mvc;

    public class MailingRoutes : AreaRegistration
    {
        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute("Mailing_Default",
                             "Mailing/{controller}/{action}/{id}",
                             new { controller = "Home", action = "Index", id = "" });
        }

        public override string AreaName
        {
            get { return MailingModule.ModuleName; }
        }
    }
}
