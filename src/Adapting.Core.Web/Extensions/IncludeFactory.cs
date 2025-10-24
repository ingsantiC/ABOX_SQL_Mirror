namespace Adapting.Core.Web.Extensions
{
    using System.Linq;

    /// <summary>
    /// Factory para crear elementos HTML con JavaScripts y CSS
    /// </summary>
    public class IncludeFactory
    {
        private const string DefaultJsPath = "~/Content/JavaScript/";
        private const string DefaultCssPath = "~/Content/Css/";

        private readonly string rootVirtualPath;
        private readonly string rootPath;

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="IncludeFactory" />.
        /// </summary>
        /// <param name="rootVirtualPath">Ruta virtual base de la aplicación.</param>
        /// <param name="rootPath">Ruta física base de la aplicación.</param>
        public IncludeFactory(string rootVirtualPath, string rootPath)
        {
            this.rootVirtualPath = rootVirtualPath;
            this.rootPath = rootPath;

            if (!this.rootVirtualPath.EndsWith("/"))
            {
                this.rootVirtualPath += "/";
            }

            if (!this.rootPath.EndsWith("\\"))
            {
                this.rootPath += "\\";
            }
        }

        /// <summary>
        /// Crera un elementos HTML para incluir los archivos JS indicados para la sección HEAD de HTML.
        /// </summary>
        /// <param name="scriptNames">Nombres de los scripts.</param>
        /// <returns>Include para poner en HTML.</returns>
        public ScriptManager Scripts(string[] scriptNames)
        {
            var relScripts = from s in scriptNames select DefaultJsPath + s;

            var manager = new ScriptManager(relScripts, this.rootVirtualPath, this.rootPath);

            return manager;
        }

        /// <summary>
        /// Crera un elementos HTML para incluir los archivos CSS indicados para la sección HEAD de HTML.
        /// </summary>
        /// <param name="cssNames">Nombres de las CSS.</param>
        /// <returns>Include para poner en HTML.</returns>
        public StyleManager Css(string[] cssNames)
        {
            var relCss = from s in cssNames select DefaultCssPath + s;

            var manager = new StyleManager(relCss, this.rootVirtualPath, this.rootPath);

            return manager;
        }
    }
}
