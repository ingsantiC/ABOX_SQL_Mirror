namespace Adapting.Common.Messaging.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Web;

    /// <summary>
    /// Motor de plantillas de tipo HTML
    /// </summary>
    public class HtmlTemplateEngine : TemplateEngineBase
    {
        /// <summary>
        /// Extensión del archivo de entrada.
        /// </summary>
        public override string InputExtension
        {
            get { return "html"; }
        }

        /// <summary>
        /// Extensión del archivo de salida.
        /// </summary>
        public override string OutputExtension
        {
            get { return "html"; }
        }

        /// <summary>
        /// Trae la lista de codigos de metadatos insertados en la plantilla.
        /// </summary>
        public override string[] GetMetadataCodes(string templateFile)
        {
            return new string[] { };
        }

        /// <summary>
        /// Aplica una plantilla sin crear un fichero de salida sino que devuelve una cadena
        /// </summary>
        /// <param name="templateFile">Ruta del fichero de plantilla.</param>
        /// <param name="fieldValues">Valores de los campos a sustituir.</param>
        /// <returns>Cadena con el HTML resultado de la aplicación de la plantilla.</returns>
        public static string ApplyTemplate(string templateFile, IList<TemplateFieldValue> fieldValues)
        {
            return GetTemplateText(templateFile, fieldValues);
        }
 
        /// <summary>
        /// Aplica la plantilla
        /// </summary>
        /// <param name="templateFile"></param>
        /// <param name="outputFile"></param>
        /// <param name="fieldValues"></param>
        public override void ApplyTemplate(string templateFile, string outputFile, IList<TemplateFieldValue> fieldValues)
        {
            var templateText = GetTemplateText(templateFile, fieldValues);

            using (var streamWriter = File.CreateText(outputFile))
            {
                streamWriter.Write(templateText);
            }
        }

        /// <summary>
        /// Aplica la plantilla
        /// </summary>
        /// <param name="templateFile"></param>
        /// <param name="outputFile"></param>
        /// <param name="fieldValues"></param>
        public override void ApplyTemplate(string templateFile, string outputFile, IDictionary<Guid, TemplateFieldValue> fieldValues)
        {
            var values = fieldValues.Select(value => value.Value).ToList();

            ApplyTemplate(templateFile, outputFile, values);
        }

        private static string GetTemplateText(string templateFile, IEnumerable<TemplateFieldValue> fieldValues)
        {
            string templateText;

            try
            {
                using (var streamReader = new StreamReader(templateFile, Encoding.UTF8))
                {
                    templateText = streamReader.ReadToEnd();
                }
            }
            catch (FileNotFoundException)
            {
                // Si no se ha encontrado la plantilla
                return string.Empty;                
            }
            
            foreach (var value in fieldValues)
            {
                if (value.Type == TemplateFieldType.Image)
                {
                    templateText = string.IsNullOrEmpty(value.Value) ? templateText.Replace(string.Format(CultureInfo.InvariantCulture, "{{{0}}}", value.Code), string.Empty) : templateText.Replace(string.Format(CultureInfo.InvariantCulture, "{{{0}}}", value.Code), string.Format(CultureInfo.InvariantCulture, "<img src='{0}' class=\"imagennoticia\">", value.Value));
                }
                else
                {
                    templateText = string.IsNullOrEmpty(value.Value) ? templateText.Replace(string.Format(CultureInfo.InvariantCulture, "{{{0}}}", value.Code), string.Empty) : templateText.Replace(string.Format(CultureInfo.InvariantCulture, "{{{0}}}", value.Code), SetValue(value.Type, HttpUtility.HtmlDecode(value.Value)));
                }
            }

            return templateText;
        }
    }
}
