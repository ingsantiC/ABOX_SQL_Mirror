namespace Adapting.Common.Messaging.Impl
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Threading;

    /// <summary>
    /// Clase base para implementar ITemplateEngine.
    /// </summary>
    public abstract class TemplateEngineBase : ITemplateEngine
    {
        /// <summary>
        /// extensión de entrada
        /// </summary>
        public abstract string InputExtension { get; }

        /// <summary>
        /// extensión de salida
        /// </summary>
        public abstract string OutputExtension { get; }

        /// <summary>
        /// Trae la lista de codigos de metadatos insertados en la plantilla.
        /// </summary>
        public abstract string[] GetMetadataCodes(string templateFile);

        /// <summary>
        /// Aplica la plantilla
        /// </summary>
        public abstract void ApplyTemplate(string templateFile, string outputFile, IList<TemplateFieldValue> fieldValues);

        /// <summary>
        /// Aplica la plantilla
        /// </summary>
        public abstract void ApplyTemplate(string templateFile, string outputFile, IDictionary<Guid, TemplateFieldValue> fieldValues);

       /// <summary>
        /// Dependiendo del tipo de valor que sea, devuelve el valor en el correcto
        /// formato en el idioma que estés
        /// </summary>
        protected static string SetValue(string type, string value)
        {
            string valueReturn;

            if (type == TemplateFieldType.Date)
            {
                valueReturn = DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime resultDate) ? resultDate.ToShortDateString() : "";
            } else if (type == TemplateFieldType.Coin)
            {
                valueReturn = decimal.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal resultCurrency) ? decimal.Round(resultCurrency, 2).ToString(Thread.CurrentThread.CurrentCulture) : "";
            } else if (type == TemplateFieldType.Decimal)
            {;
                valueReturn = decimal.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal resultDecimal) ? resultDecimal.ToString(Thread.CurrentThread.CurrentCulture) : "";
            }
            else
            {
                valueReturn = value;
            }
            return valueReturn;
        }
    }
}
