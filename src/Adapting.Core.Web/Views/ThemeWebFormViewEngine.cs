namespace Adapting.Core.Web.Views
{
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;

    using Adapting.Common.Logging;
    using Adapting.Core.Web.Helpers;
    using Adapting.Core.Web.Settings;

    /// <summary>
    /// Representa el motor de vistas de páginas web aspx modificado para que busque las vistas primero en los temas
    /// </summary>
    public class ThemeWebFormViewEngine : WebFormViewEngine
    {        
        public ThemeWebFormViewEngine()
        {
            var viewLocationFormats = new[]
                {                    
                    "~/Themes/%1/Views/{1}/{0}.aspx", 
                    "~/Themes/%1/Views/{1}/{0}.ascx",
                    "~/Themes/%1/Views/Shared/{0}.aspx",
                    "~/Themes/%1/Views/Shared/{0}.ascx"
                };

            this.ViewLocationFormats = viewLocationFormats.Concat(base.ViewLocationFormats).ToArray();

            PartialViewLocationFormats = ViewLocationFormats;

            var masterLocationFormats = new[]
                {
                    "~/Themes/%1/Views/{1}/{0}.master", 
                    "~/Themes/%1/Views/Shared/{0}.master"
                };

            this.MasterLocationFormats = masterLocationFormats.Concat(base.MasterLocationFormats).ToArray();

            var areaViewLocationFormats = new[]
                {
                    "~/Themes/%1/Areas/{2}/Views/{1}/{0}.aspx", 
                    "~/Themes/%1/Areas/{2}/Views/{1}/{0}.ascx", 
                    "~/Themes/%1/Areas/{2}/Views/Shared/{0}.aspx",
                    "~/Themes/%1/Areas/{2}/Views/Shared/{0}.ascx"
                };

            this.AreaViewLocationFormats = areaViewLocationFormats.Concat(base.AreaViewLocationFormats).ToArray();

            AreaPartialViewLocationFormats = AreaViewLocationFormats;

            var areaMasterLocationFormats = new[]
                {
                    "~/Themes/%1/Areas/{2}/Views/{1}/{0}.master", 
                    "~/Themes/%1/Areas/{2}/Views/Shared/{0}.master"
                };

            this.AreaMasterLocationFormats = areaMasterLocationFormats.Concat(base.AreaMasterLocationFormats).ToArray();
        }

        protected override IView CreatePartialView(ControllerContext controllerContext, string partialPath)
        {
            return base.CreatePartialView(controllerContext, partialPath.Replace("%1", controllerContext.HttpContext.Items[HttpContextKeys.Theme].ToString()));
        }

        protected override IView CreateView(ControllerContext controllerContext, string viewPath, string masterPath)
        {
            return base.CreateView(
                controllerContext,
                viewPath.Replace("%1", controllerContext.HttpContext.Items[HttpContextKeys.Theme].ToString()),
                masterPath.Replace("%1", controllerContext.HttpContext.Items[HttpContextKeys.Theme].ToString()));
        }

        protected override bool FileExists(ControllerContext controllerContext, string virtualPath)
        {
            var currentTheme = controllerContext.HttpContext.Items[HttpContextKeys.Theme] as string;

            if (string.IsNullOrEmpty(currentTheme))
            {
                // Aquí solo debe entrar la primera vez que se inicializa la aplicación
                var currentSiteView = SiteViewHelpers.GetSiteViewFromUrl(controllerContext.HttpContext);

                if (currentSiteView == null) return false;

                controllerContext.HttpContext.Items.Add(HttpContextKeys.SiteView, currentSiteView);
                controllerContext.HttpContext.Items.Add(HttpContextKeys.Theme, currentSiteView.Theme);
                
                currentTheme = currentSiteView.Theme;
            }

            var themeVirtualPath = virtualPath.Replace("%1", currentTheme);

            return base.FileExists(controllerContext, themeVirtualPath);
        }
    }
}
