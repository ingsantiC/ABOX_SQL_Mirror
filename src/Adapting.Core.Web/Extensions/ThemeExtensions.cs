namespace Adapting.Core.Web.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Web;
    using System.Web.Mvc;
    using System.Xml;

    using Adapting.Core.Web.Themes;

    /// <summary>
    /// Conjunto de extensiones para localizar automáticamente recursos de los temas
    /// y los includes.
    /// </summary>
    public static class ThemeExtensions
    {
        public static readonly string Key = typeof(ThemeFactory).AssemblyQualifiedName;
        public static readonly string IncludeKey = typeof(IncludeFactory).AssemblyQualifiedName;

        /// <summary>
        /// Crea un <see cref="ThemeFactory" /> para poder incluir recursos de los temas.
        /// </summary>
        /// <param name="helper">Helper actual de la vista.</param>
        /// <returns>Un <see cref="ThemeFactory" /> válido para el contexto.</returns>
        public static ThemeFactory Theming(this HtmlHelper helper)
        {
            return helper.ViewContext.HttpContext.Theming();
        }

        /// <summary>
        /// Crea un <see cref="ThemeFactory" /> para poder incluir recursos de los temas.
        /// </summary>
        /// <param name="httpContext">Contexto HTTP actual.</param>
        /// <returns>Un <see cref="ThemeFactory" /> válido para el contexto.</returns>
        public static ThemeFactory Theming(this HttpContextBase httpContext)
        {
            var factory = httpContext.Items[Key] as ThemeFactory;

            if (factory == null)
            {
                factory = new ThemeFactory(HttpRuntime.AppDomainAppVirtualPath, HttpRuntime.AppDomainAppPath);

                httpContext.Items[Key] = factory;
            }

            factory.HttpContext = httpContext;

            return factory;
        }

        /// <summary>
        /// Crea un <see cref="IncludeFactory" /> para poder incluir ficheros de varios tipos.
        /// </summary>
        /// <param name="helper">Helper actual de la vista.</param>
        /// <returns>Un <see cref="IncludeFactory" /> válido para el contexto.</returns>
        public static IncludeFactory Include(this HtmlHelper helper)
        {
            return helper.ViewContext.HttpContext.Include();
        }

        /// <summary>
        /// Crea un <see cref="IncludeFactory" /> para poder incluir ficheros de varios tipos.
        /// </summary>
        /// <param name="httpContext">Contexto HTTP actual.</param>
        /// <returns>Un <see cref="IncludeFactory" /> válido para el contexto.</returns>
        public static IncludeFactory Include(this HttpContextBase httpContext)
        {
            var factory = httpContext.Items[IncludeKey] as IncludeFactory;

            if (factory == null)
            {
                factory = new IncludeFactory(HttpRuntime.AppDomainAppVirtualPath, HttpRuntime.AppDomainAppPath);

                httpContext.Items[IncludeKey] = factory;
            }

            return factory;
        }

        /// <summary>
        /// Obtiene inforamción de todos los temas disponibles
        /// </summary>
        /// <returns></returns>
        internal static IList<ThemeInfo> GetThemeCollection()
        {
            var themes = new List<ThemeInfo>();

            var themePaths = Directory.GetDirectories(GetThemesPath());

            foreach (var themePath in themePaths)
            {
                if (!themePath.StartsWith("."))
                {
                    var name = themePath.Substring(themePath.LastIndexOf("\\", StringComparison.Ordinal) + 1, themePath.Length - themePath.LastIndexOf("\\", StringComparison.Ordinal) - 1);

                    var themeInfo = new ThemeInfo() { Name = name, DisplayName = name };

                    themes.Add(themeInfo);
                }
            }

            return themes;
        }

        /// <summary>
        /// Obtiene el path donde se encuentran los temas de abox
        /// </summary>
        /// <returns></returns>
        internal static string GetThemesPath()
        {
            var themesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Themes");
            
            #if DEBUG
                // Si no existe el path de los temas será porque estoy en entorno de test y los temas para los test se encuentran en otro sitio...
                if (!Directory.Exists(themesPath))
                {
                    themesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestItems\\Themes");
                }
            #endif

            return themesPath;
        }

        /// <summary>
        /// Obtiene el path a partir del nombre del tema
        /// </summary>        
        internal static string GetThemePath(string themeName)
        {
            return Path.Combine(GetThemesPath(), themeName);
        }

        /// <summary>
        /// Obtiene el path a partir del nombre del tema, si existe
        /// </summary>        
        internal static string GetThemeColorTemplatePath(string themeName)
        {
            var templatePath = Path.Combine(GetThemePath(themeName), "color-template.css");

            return File.Exists(templatePath) ? templatePath : string.Empty;
        }

        /// <summary>
        /// Obtiene el valor del tema obtenida a partir de su fichero de configuración
        /// </summary>
        /// <param name="themePath">Ruta física del tema</param>
        /// <param name="themeEntry">Entrada de configuración del tema</param>
        /// <returns>Valor de la entrada de configuración indicada</returns>
        internal static string GetThemeConfigurationEntry(string themePath, string themeEntry)
        {            
            if (!Directory.Exists(themePath))
            {
                return null;
            }

            var themeConfigPath = Path.Combine(themePath, "theme.config");

            if (!File.Exists(themeConfigPath))
            {
                return null;
            }

            // Obtengo número de degradados a aplicar
            var themeConfigXml = new XmlDocument();

            themeConfigXml.XmlResolver = null;

            themeConfigXml.Load(themeConfigPath);

            var rootNode = themeConfigXml.DocumentElement;

            if (rootNode == null) return null;

            var node = rootNode.SelectSingleNode("//theme//" + themeEntry);

            return node != null ? node.InnerText : null;
        }

        /// <summary>
        /// Establece un valor en la configuración del tema
        /// </summary>
        /// <param name="themePath">Ruta física del tema</param>
        /// <param name="name">Nombre de la entrada de configuración</param>
        /// <param name="value">Valor de la entrada de configuración</param>
        /// <returns></returns>
        internal static bool SetThemeConfigurationEntry(string themePath, string name, string value)
        {            
            if (!Directory.Exists(themePath))
            {
                return false;
            }

            var themeConfigPath = Path.Combine(themePath, "theme.config");

            if (!File.Exists(themeConfigPath))
            {
                return false;
            }

            // Obtengo número de degradados a aplicar
            var themeConfigXml = new XmlDocument();

            themeConfigXml.XmlResolver = null;

            themeConfigXml.Load(themeConfigPath);

            var rootNode = themeConfigXml.DocumentElement;

            if (rootNode == null) return false;

            var node = rootNode.SelectSingleNode("//theme//" + name);

            if (node == null) return false;

            node.InnerText = value;

            themeConfigXml.Save(themeConfigPath);

            return true;
        }
    }
}