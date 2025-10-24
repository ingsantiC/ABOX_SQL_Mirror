using System.Web.Mvc;

namespace Adapting.Archivo
{
    public class ArchivoRoutes : AreaRegistration
    {
        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute("Archivo_Default","Archivo/{controller}/{action}/{id}", new { controller = "Archivo", action = "List", id = "" });
        }

        public override string AreaName
        {
            get { return ArchivoModule.ModuleName; }
        }
    }
}
