namespace Adapting.Document
{
    using System;
    using System.Web.Mvc;

    public class DocumentRoutes : AreaRegistration
    {
        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute("Document_Default",
                             "Document/{controller}/{action}/{id}",
                             new {controller = "Home", action = "Index", id = ""});
        }

        public override string AreaName
        {
            get { return DocumentModule.ModuleName; }
        }
    }
}
