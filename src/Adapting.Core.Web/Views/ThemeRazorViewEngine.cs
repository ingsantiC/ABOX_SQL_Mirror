namespace Adapting.Core.Web.Views
{
    using System.Web.Mvc;
    using Helpers;
    using Settings;

    public class ThemeRazorViewEngine : RazorViewEngine
    {
        public ThemeRazorViewEngine()
        {
            ViewLocationFormats = new[]
                {
                    "~/Themes/%1/Views/{1}/{0}.cshtml", 
                    "~/Themes/%1/Views/Shared/{0}.cshtml",
                    "~/Views/{1}/{0}.cshtml",
                    "~/Views/Shared/{0}.cshtml"
                };

            PartialViewLocationFormats = ViewLocationFormats;
            MasterLocationFormats = ViewLocationFormats;


            AreaViewLocationFormats = new[]
                {
                    "~/Themes/%1/Areas/{2}/Views/{1}/{0}.cshtml", 
                    "~/Themes/%1/Areas/{2}/Views/Shared/{0}.cshtml",
                    "~/Areas/{2}/Views/{1}/{0}.cshtml", 
                    "~/Areas/{2}/Views/Shared/{0}.cshtml"
                };


            AreaPartialViewLocationFormats = AreaViewLocationFormats;
            AreaMasterLocationFormats = AreaViewLocationFormats;

            this.FileExtensions = new [] { "cshtml" };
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
            var prueba = base.FileExists(controllerContext, virtualPath.Replace("%1", currentTheme));
            return prueba;
        }
    }
}