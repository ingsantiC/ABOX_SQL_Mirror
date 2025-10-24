namespace Adapting.Common.Messaging
{
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Campo de metadatos de una plantilla
    /// </summary>
    public class TemplateFieldValue
    {
        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="TemplateFieldValue" />.
        /// </summary>
        /// <param name="type">Tipo de metadato.</param>
        /// <param name="code">Código del metadato.</param>
        /// <param name="value">Valor del metadato.</param>
        public TemplateFieldValue(string type, string code, string value)
        {
            this.Type = type;            
            this.Value = value;

            this.Code = code;            
        }

        /// <summary>
        /// Tipo del metadato.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods")]
        public string Type { get; private set; }

        /// <summary>
        /// Código del metadato.
        /// </summary>
        public string Code { get; private set; }

        /// <summary>
        /// Valor del metadato.
        /// </summary>
        public string Value { get; private set; }
    }
}
