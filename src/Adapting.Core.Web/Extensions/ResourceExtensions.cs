namespace Adapting.Core.Web.Extensions
{
    using System.Globalization;
    using System.Web;
    using System.Web.Compilation;
    using System.Web.Mvc;

    using Adapting.Common.Logging;

    using Common.Exceptions;

    /// <summary>
    /// Extensiones para proporcionar recursos en las vistas y los controladores.
    /// http://blog.eworldui.net/post/2008/10/ASPNET-MVC-Simplified-Localization-via-ViewEngines.aspx
    /// </summary>
    public static class ResourceExtensions
    {
        public static string S(this HtmlHelper helper, string msgid, params object[] args)
        {
            return S(helper, msgid, "Core", args);
        }

        public static string S(this Controller controller, string msgid, params object[] args)
        {
            return S(controller, msgid, "Core", args);
        }
        
        public static string S(this HtmlHelper helper, string msgid, string module, params object[] args)
        {
            var expression = string.Format("{0}, {1}", module, msgid);

            return Resource(helper, expression, args);
        }

        public static string S(this Controller controller, string msgid, string module, params object[] args)
        {
            var expression = string.Format("{0}, {1}", module, msgid);

            return Resource(controller, expression, args);
        }

        /// <summary>
        /// Busca en los recursos locales y globales para localizar una etiqueta. 
        /// </summary>
        /// <param name="htmlHelper">Helper actual</param>
        /// <param name="expression">Expresión del recurso, de la forma ResourceFile, Resource.</param>
        /// <param name="args">Argumentos para dar formato al recurso</param>
        /// <returns>Contenido formateado del recurso.</returns>
        public static string Resource(this HtmlHelper htmlHelper, string expression, params object[] args)
        {
            // Esto es porque hay cierta mezcla Core-Network
            expression = expression.Replace("Network,", "Core,");
            expression = expression.Replace("System,", "Core,");

            var view = htmlHelper.ViewContext.View as BuildManagerCompiledView;

            var path = "~/";

            if (view != null)
            {
                path = view.ViewPath;    
            }            

            try
            {
                ResourceExpressionFields fields = GetResourceFields(expression, path);

                if (!string.IsNullOrEmpty(fields.ClassKey))
                {
                    return GetGlobalResource(fields, args);
                }

                return GetLocalResource(path, fields, args);
            }
            catch (HttpException)
            {
#if DEBUG
                var localizationException = new LocalizationNotFoundException(expression);

                // Envío de correos por Elmah
                // Elmah.ErrorSignal.FromCurrentContext().Raise(localizationException);

                // Registrar la cadena no encontrada en el log de la aplicación
                var log = LogService.GetLogger(typeof(LocalizationNotFoundException));

                log.Error(localizationException.ToString());
#endif
                return expression;
            }
        }

        /// <summary>
        /// Busca en los recursos locales y globales para localizar una etiqueta. 
        /// </summary>
        /// <param name="controller">Controlador actual</param>
        /// <param name="expression">Expresión del recurso, de la forma ResourceFile, Resource.</param>
        /// <param name="args">Argumentos para dar formato al recurso</param>
        /// <returns>Contenido formateado del recurso.</returns>
        public static string Resource(this Controller controller, string expression, params object[] args)
        {
            // FIXME :: Esto es porque hay cierta mezcla Core-Network
            expression = expression.Replace("Network,", "Core,");
            expression = expression.Replace("System,", "Core,");

            // FIXME :: Algunos cambios manuales para evitar problemas
            if (expression == "Core, Core" || expression == "Core,Core")
            {
                expression = "Core, Network";
            }

            if (controller.HttpContext == null || controller.HttpContext.Request.PhysicalApplicationPath == null)
            {
                return expression;
            }

            try
            {
                ResourceExpressionFields fields = GetResourceFields(expression, "~/");

                return GetGlobalResource(fields, args);
            }
            catch (HttpException)
            {
#if DEBUG
                var localizationException = new LocalizationNotFoundException(expression);
                
                // Envío de correos por Elmah
                // Elmah.ErrorSignal.FromCurrentContext().Raise(localizationException);
                
                // Registrar la cadena no encontrada en el log de la aplicación
                var log = LogService.GetLogger(typeof(LocalizationNotFoundException));
                
                log.Error(localizationException.ToString());
#endif
                return expression;
            }
        }

        public static string Resource(this HttpContext httpContext,  string expression, params object[] args)
        {
            // FIXME :: Esto es porque hay cierta mezcla Core-Network
            expression = expression.Replace("Network,", "Core,");
            expression = expression.Replace("System,", "Core,");

            // FIXME :: Algunos cambios manuales para evitar problemas
            if (expression == "Core, Core" || expression == "Core,Core")
            {
                expression = "Core, Network";
            }

            if (httpContext == null || httpContext.Request.PhysicalApplicationPath == null)
            {
                return expression;
            }

            try
            {
                ResourceExpressionFields fields = GetResourceFields(expression, "~/");

                return GetGlobalResource(fields, args);
            }
            catch (HttpException)
            {
#if DEBUG
                var localizationException = new LocalizationNotFoundException(expression);

                // TODO :: Registrar la cadena no encontrada en el log de la aplicación
                Elmah.ErrorSignal.FromCurrentContext().Raise(localizationException);
#endif
                return expression;
            }
        }

        private static string GetLocalResource(string path, ResourceExpressionFields fields, object[] args)
        {
            var localResourceObject = HttpContext.GetLocalResourceObject(path, fields.ResourceKey, CultureInfo.CurrentUICulture);
            
            if (localResourceObject != null)
            {
                return string.Format(localResourceObject.ToString(), args);
            }

            return string.Empty;
        }

        private static string GetGlobalResource(ResourceExpressionFields fields, object[] args)
        {
            var globalResourceObject = HttpContext.GetGlobalResourceObject(fields.ClassKey, fields.ResourceKey, CultureInfo.CurrentUICulture);
            
            if (globalResourceObject != null)
            {
                return string.Format(globalResourceObject.ToString(), args);
            }

            return string.Empty;
        }

        private static ResourceExpressionFields GetResourceFields(string expression, string virtualPath)
        {
            var context = new ExpressionBuilderContext(virtualPath);
            var builder = new ResourceExpressionBuilder();

            return (ResourceExpressionFields) builder.ParseExpression(expression, typeof(string), context);
        }
    }
}