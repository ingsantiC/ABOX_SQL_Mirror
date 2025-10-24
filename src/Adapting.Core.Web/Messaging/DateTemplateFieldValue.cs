
namespace Adapting.Core.Web.Messaging
{
    using System;
    using Common.Messaging;
    using Extensions.Helpers.Parsers;

    /// <summary>
    /// Valor de una etiqueta de tipo fecha. El valor de la fecha se convierte usando 
    /// <see cref="DateTimeParser"/>  para mostrar la fecha de forma agradable p ej ( "hace 2 horas")
    /// OJO: Crear un <see cref="TemplateFieldValue"/> de tipo <see cref="TemplateFieldType.Text"/> con la fecha convertida
    /// </summary>
    public class DateTemplateFieldValue : TemplateFieldValue
    {
        private DateTime datevalue;

        private DateTemplateFieldValue(string type, string code, string value)
            : base(type, code, value)
        {
        }

        /// <summary>
        /// Crea una etiqueta convirtiendo la fecha en un texto amigable
        /// </summary>
        /// <param name="code"></param>
        /// <param name="value"></param>
        public DateTemplateFieldValue(string code, DateTime value)
            : base(TemplateFieldType.Text, code, GetValue(value))
        {
            this.datevalue = value;
        }

        /// <summary>
        /// Crea una etiqueta convirtiendo la fecha en un texto amigable
        /// </summary>
        /// <param name="code"></param>
        /// <param name="value"></param>
        public DateTemplateFieldValue(string code, DateTime? value)
            : base(TemplateFieldType.Text, code, GetValueNullable(value))
        {
            if (value.HasValue)
            {
                this.datevalue = value.Value;
            }
            
        }

        private static string GetValueNullable(DateTime? value)
        {
            if (value.HasValue)
            {
                return new DateTimeParser().Parse(value.Value, DateTime.Now);
            }
            return string.Empty;
        }

        private static string GetValue(DateTime value)
        {
            return new DateTimeParser().Parse(value, DateTime.Now);
        }
    }
}
