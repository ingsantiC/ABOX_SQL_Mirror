namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using Helpers;
    using Microsoft.Practices.ServiceLocation;
    using Portal;
    using Settings;

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class SetMenuAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.IsChildAction)
            {
                return;
            }
            
            // Primero se establecen datos generales de contexto
            var siteView = SiteViewHelpers.GetSiteViewFromUrl(context.HttpContext);

            if (siteView == null)
            {
                throw new NullReferenceException("No se ha encontrado el SiteView.");
            }

            context.HttpContext.Items[HttpContextKeys.SiteView] = siteView;
            context.HttpContext.Items[HttpContextKeys.Theme] = siteView.Theme;
                
            CoreSettings.Current.MenuCode = GetMenuCode(context, siteView);            
        }

        private static string GetMenuCode(ActionExecutingContext context, SiteView siteView)
        {
            var menuCode = string.Empty;

            // 1 - Mirar el request
            if (!string.IsNullOrEmpty(context.HttpContext.Request["menuCode"]))
            {
                menuCode = context.HttpContext.Request["menuCode"];
            }

            // 2 - Mirar la sesión
            if (string.IsNullOrEmpty(menuCode))
            {
                menuCode = CoreSettings.Current.MenuCode;
            }

            // 3 - Mirar la cookie
            if (string.IsNullOrEmpty(menuCode))
            {
                menuCode = CoreSettings.Current.ProductConfig;
            }

            // 4 - Determinar uno por defecto
            if (string.IsNullOrEmpty(menuCode))
            {
                menuCode = (from m in siteView.Menus
                            orderby m.Position ascending
                            select m.Code).FirstOrDefault();
            }

            // 5 - Un valor por defecto, por si lo demás falla
            if (string.IsNullOrEmpty(menuCode))
            {
                menuCode = "Core";
            }

            return menuCode;
        }
    }
}