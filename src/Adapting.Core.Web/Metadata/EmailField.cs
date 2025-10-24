namespace Adapting.Core.Web.Metadata
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Adapting.Common.Validation;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using FluentNHibernate.Mapping;

    [FieldImpl("Email", Description = "Campo de tipo email", Searchable = true)]
    public class EmailField : Field
    {
        public override string Type
        {
            get { return FieldType.Email; }
        }

        public virtual int? MinLength
        {
            get
            {
                int value;

                if (!string.IsNullOrEmpty(this.MinValue) &&
                    int.TryParse(this.MinValue, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                {
                    return value;
                }

                return null;
            }
        }

        public virtual int? MaxLength
        {
            get
            {
                int value;

                if (!string.IsNullOrEmpty(this.MaxValue) &&
                    int.TryParse(this.MaxValue, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                {
                    return value;
                }

                return null;
            }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var results = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(this.DefaultValue) && !ValidationHelpers.IsEmail(this.DefaultValue))
            {
                results.Add("DefaultValue", "Introduzca un email válido");
            }

            if (this.MinLength.HasValue && this.MinLength < 0)
            {
                results.Add("MinLength", "El valor mínimo debe ser un número positivo.");
            }

            if (this.MaxLength.HasValue && this.MaxLength <= 0)
            {
                results.Add("MaxValue", "El valor máximo debe ser un número positivo mayor que 0.");
            }

            if (this.MinLength.HasValue && this.MinLength.HasValue)
            {
                if (this.MaxLength < this.MinLength)
                {
                    results.Add("MaxValue", "El valor máximo debe ser mayor que el valor mínimo.");
                }
            }

            return results;
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "El campo es obligatorio.";
            }

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }

            if (!ValidationHelpers.IsEmail(attemptedValue))
            {
                return "Introduzca un email válido.";
            }

            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new EmailField();

            return this.CloneValues(copy);

        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (!string.IsNullOrEmpty(value))
            {
                return MvcHtmlString.Create(string.Format("<a href=\"mailto:{0}\">{0}</a>", value));
            }

            return MvcHtmlString.Empty;
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            int maxSizeEmail = int.TryParse(field.MaxValue, out maxSizeEmail) ? maxSizeEmail + ((maxSizeEmail / 10)) : 60;

            var maxLengthEmail = string.IsNullOrEmpty(field.MaxValue) ? "255" : field.MaxValue;

            return helper.TextBox("field" + field.Id + "_" + field.Schema.Id, fieldValue.Value ?? "", new { maxlength = maxLengthEmail, size = maxSizeEmail });
        }
    }

    public class EmailFieldMap : SubclassMap<EmailField>
    {
        public EmailFieldMap()
        {
            DiscriminatorValue("Email");
        }
    }
}