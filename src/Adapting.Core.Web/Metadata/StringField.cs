namespace Adapting.Core.Web.Metadata
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using FluentNHibernate.Mapping;

    [FieldImpl("String", Description = "Campo de tipo texto corto", Searchable = true)]
    public class StringField : Field
    {
        public override string Type
        {
            get { return FieldType.String; }            
        }

        public virtual int? MinLength
        {
            get
            {
                if (!string.IsNullOrEmpty(this.MinValue))
                {
                    int val;

                    if (int.TryParse(this.MinValue, NumberStyles.Integer, CultureInfo.CurrentCulture, out val))
                    {
                        return val;
                    }
                }

                return null;
            }
        }

        public virtual int? MaxLength
        {
            get
            {
                if (!string.IsNullOrEmpty(this.MaxValue))
                {
                    int val;

                    if (int.TryParse(this.MaxValue, NumberStyles.Integer, CultureInfo.CurrentCulture, out val))
                    {
                        return val;
                    }
                }

                return null;
            }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var results = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(this.MinValue) && !this.MinLength.HasValue)
            {
                results.Add("MinValue", "La longitud mínima especificada no es válida.");
            }

            if (!string.IsNullOrEmpty(this.MaxValue) && !this.MaxLength.HasValue)
            {
                results.Add("MaxValue", "La longitud máxima especificada no es válida.");
            }

            if (this.MinLength.HasValue && this.MinLength < 0)
            {
                results.Add("MinValue", "El valor mínimo debe ser un número positivo.");
            }

            if (this.MaxLength.HasValue && this.MaxLength <= 0)
            {
                results.Add("MaxValue", "El valor máximo debe ser un número positivo mayor que 0.");
            }

            if (this.MinLength.HasValue && this.MaxLength.HasValue)
            {
                if (this.MaxLength < this.MinLength)
                {
                    results.Add("MaxValue", "El valor máximo debe ser mayor que el valor mínimo.");
                }
            }

            if (!string.IsNullOrEmpty(this.DefaultValue))
            {
                if (!string.IsNullOrEmpty(MinValue) && this.MinLength.HasValue)
                {
                    if (this.DefaultValue.Length < this.MinLength.Value)
                    {
                        results.Add("DefaultValue", "La longitud del valor es menor la longitud mínima.");
                    }
                }

                if (!string.IsNullOrEmpty(MaxValue) && this.MaxLength.HasValue)
                {
                    if (this.DefaultValue.Length > this.MaxLength.Value)
                    {
                        results.Add("DefaultValue", "La longitud del valor sobrepasa la longitud máxima.");
                    }
                }
            }

            return results;
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "El campo es obligatorio";
            }

            if (this.MinLength.HasValue && this.MaxLength.HasValue)
            {
                if (attemptedValue.Length < this.MinLength || attemptedValue.Length > this.MaxLength)
                {
                    return string.Format("La longitud del campo debe estar entre {0} y {1} caracteres.", this.MinLength, this.MaxLength);
                }
            }

            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new StringField();

            return this.CloneValues(copy);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            int maxSize = int.TryParse(field.MaxValue, out maxSize) ? maxSize + ((maxSize / 10)) : 60;

            var maxLength = string.IsNullOrEmpty(field.MaxValue) ? "255" : field.MaxValue;

            return helper.TextBox("field" + field.Id + "_" + field.Schema.Id, fieldValue.Value ?? string.Empty, new { maxlength = maxLength, size = maxSize });
        }

        public class StringFieldMap : SubclassMap<StringField>
        {
            public StringFieldMap()
            {
                DiscriminatorValue("String");
            }
        }
    }
}