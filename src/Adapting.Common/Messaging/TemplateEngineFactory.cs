namespace Adapting.Common.Messaging
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using Impl;

    /// <summary>
    /// Factory para obtener el motor de plantillas adecuado para la exensión de fichero especificada
    /// </summary>
    public static class TemplateEngineFactory
    {
        private static readonly IList<ITemplateEngine> Engines = new List<ITemplateEngine>()
                                                                     {
                                                                         new HtmlTemplateEngine(),
                                                                         new DocxTemplateEngine(),
                                                                         new XlsxTemplateEngine(),
                                                                         new PdfTemplateEngine()
                                                                     };

        /// <summary>
        /// Obtiene el motor de plantillas a partir de una extensión
        /// </summary>
        /// <param name="templateExtension">Extensión del fichero con o sin punto.</param>
        /// <returns>Un motor de plantillas</returns>
        /// <exception cref="ArgumentOutOfRangeException">Si no hay ningún motor adecuado.</exception>
        public static ITemplateEngine GetTemplateEngine(string templateExtension)
        {
            if (templateExtension.StartsWith(".", StringComparison.OrdinalIgnoreCase))
            {
                templateExtension = templateExtension.Substring(1);
            }

            var engine = (from e in Engines
                          where e.InputExtension.Equals(templateExtension, StringComparison.OrdinalIgnoreCase)
                          select e).FirstOrDefault();

            if (engine == null)
            {
                throw new ArgumentOutOfRangeException(nameof(templateExtension),
                                                      string.Format(CultureInfo.InvariantCulture,
                                                                    "No hay ningún TemplateEngine para la extensión {0} especificada.",
                                                                    templateExtension));
            }

            return engine;
        }

        /// <summary>
        /// Obtiene el motor de plantillas a partir de una extensión de entrada y una de salida
        /// </summary>
        /// <param name="templateExtension">Extensión del fichero con o sin punto.</param>
        /// <param name="outputExtension">Extensión del fichero de salida con o sin punto.</param>
        /// <returns>Un motor de plantillas</returns>
        /// <exception cref="ArgumentOutOfRangeException">Si no hay ningún motor adecuado.</exception>
        public static ITemplateEngine GetTemplateEngine(string templateExtension, string outputExtension)
        {
            if (templateExtension.StartsWith(".", StringComparison.OrdinalIgnoreCase))
            {
                templateExtension = templateExtension.Substring(1);
            }

            if (outputExtension.StartsWith(".", StringComparison.OrdinalIgnoreCase))
            {
                outputExtension = outputExtension.Substring(1);
            }

            var engine =
                (from e in Engines
                 where e.InputExtension.Equals(templateExtension, StringComparison.OrdinalIgnoreCase) && e.OutputExtension.Equals(outputExtension, StringComparison.OrdinalIgnoreCase)
                 select e).FirstOrDefault();

            if (engine == null)
            {
                throw new ArgumentOutOfRangeException(nameof(templateExtension),
                                                      string.Format(CultureInfo.InvariantCulture,
                                                                    "No hay ningún TemplateEngine para la extensión {0} especificada.",
                                                                    templateExtension));
            }

            return engine;
        }
    }
}
