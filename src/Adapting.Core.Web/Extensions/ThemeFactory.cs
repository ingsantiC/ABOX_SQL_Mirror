namespace Adapting.Core.Web.Extensions
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;

    using Adapting.Core.Portal;
    using Adapting.Core.Web.Settings;

    using Web.Helpers;

    /// <summary>
    /// Factory para crear recursos contenidos en los temas, usando el tema actual automáticamente.
    /// </summary>
    public class ThemeFactory
    {
        private const string ThemeUrlTemplate = "{0}Themes/{1}/";
        private const string LinkTemplate = "<link href=\"{0}{1}\" rel=\"stylesheet\" type=\"text/css\" />";

        private const string ImageTemplate = "{0}Content/Images/{1}";
        private const string ThemeImageTemplate = "{0}Themes/{2}/Images/{1}";

        private string virtualPath;
        private string rootPath;

        private string VirtualPath
        {
            get { return virtualPath; }
            set
            {
                this.virtualPath = value;

                if (!this.virtualPath.EndsWith("/"))
                {
                    this.virtualPath += "/";
                }
            }
        }

        private string RootPath
        {
            get { return rootPath; }
            set { this.rootPath = value; }
        }

        public HttpContextBase HttpContext { get; set; }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="ThemeFactory" />.
        /// </summary>
        /// <param name="virtualPath">Ruta virtual base de la aplicación.</param>
        /// <param name="rootPath">Ruta física base de la aplicación.</param>
        public ThemeFactory(string virtualPath, string rootPath)
        {
            this.VirtualPath = virtualPath;
            this.RootPath = rootPath;
        }

        /// <summary>
        /// Obtiene una cadena con la lista de CSS registradas en el tema para incluir en la sección HEAD
        /// del HTML.
        /// </summary>
        /// <returns>Cadena HTML con las CSS del tema.</returns>
        public MvcHtmlString ThemeCSS()
        {
            var themeName = this.GetCurrentThemeName();
            var themeUrl = GetThemeUrl(themeName);

            var themePhysicalPath = string.Format(ThemeUrlTemplate, new[] {this.RootPath, themeName}).Replace("/", "\\");

            var cssNames = from f in System.IO.Directory.GetFiles(themePhysicalPath, "*.css")
                           where !f.Contains("color-template.css")
                           select System.IO.Path.GetFileName(f);

            var sb = new StringBuilder();

            foreach (var css in cssNames)
            {
                sb.AppendLine(string.Format(LinkTemplate, themeUrl, css));
            }

            return new MvcHtmlString(sb.ToString());
        }

        /// <summary>
        /// Devuelve la URL base del tema actual
        /// </summary>
        /// <returns>URL del tema.</returns>
        public string ThemeUrl()
        {
            return GetCurrentThemeUrl();
        }

        /// <summary>
        /// Devuelve el nombre del tema actual.
        /// </summary>
        /// <returns>Nombre del tema.</returns>
        public string ThemeName()
        {
            return this.GetCurrentThemeName();
        }

        /// <summary>
        /// Obtiene la URL a una imagen contenida en el tema actual y si no se encuentra, la obtiene
        /// de las imágenes comunes a todos los temas.
        /// </summary>
        /// <param name="image">Nombre de la imagen.</param>
        /// <returns>URL de la imagen.</returns>
        public string Image(string image)
        {
            var themeName = GetCurrentThemeName();

            var themeImagePath = string.Format(ThemeImageTemplate, new[] {this.RootPath, image, themeName});

            if (System.IO.File.Exists(themeImagePath.Replace("/", "\\")))
            {
                return string.Format(ThemeImageTemplate, new[] {this.VirtualPath, image, themeName});
            }
            
            return string.Format(ImageTemplate, new[] {this.VirtualPath, image});
        }

        private string GetCurrentThemeUrl()
        {
            var themeName = GetCurrentThemeName();

            return this.GetThemeUrl(themeName);
        }

        private string GetThemeUrl(string themeName)
        {
            return string.Format(ThemeUrlTemplate, this.VirtualPath, themeName);
        }

        private string GetCurrentThemeName()
        {
            if (this.HttpContext == null)
            {
                throw new NullReferenceException("No se ha especificado el HttpContextBase actual");
            }

            if (HttpContext.Items[HttpContextKeys.Theme] != null)
            {
                return HttpContext.Items[HttpContextKeys.Theme].ToString();
            }

            var currentSiteView = HttpContext.Items[HttpContextKeys.SiteView] as SiteView ?? SiteViewHelpers.GetSiteViewFromUrl(this.HttpContext);

            return currentSiteView.Theme;
        }
    }
}
