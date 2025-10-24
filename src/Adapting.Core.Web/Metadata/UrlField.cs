namespace Adapting.Core.Web.Metadata
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common.Validation;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using FluentNHibernate.Mapping;

    [FieldImpl("Url", Description = "Campo de tipo url", Searchable = true)]
    public class UrlField : Field
    {
        public override string Type
        {
            get { return FieldType.Url; }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var results = new Dictionary<string, string>();

            string message;

            if (!string.IsNullOrEmpty(this.DefaultValue) && !ValidationHelpers.IsValidUrl(this.DefaultValue, out message))
            {
                results.Add("DefaultValue", message);
            }

            return results;
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "Introduzca un enlace";
            }

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }

            string message;

            if (!string.IsNullOrEmpty(attemptedValue) && !ValidationHelpers.IsValidUrl(attemptedValue, out message))
            {
                return message;
            }

            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new UrlField();

            return this.CloneValues(copy);
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value,StaticContent content)
        {
            if (!string.IsNullOrEmpty(value))
            {
                return MvcHtmlString.Create(string.Format("<a href=\"{0}\">{0}</a>", value));
            }

            return MvcHtmlString.Empty;
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            int maxSizeUrl = int.TryParse(field.MaxValue, out maxSizeUrl) ? maxSizeUrl + ((maxSizeUrl / 10)) : 60;

            var maxLengthUrl = string.IsNullOrEmpty(field.MaxValue) ? "255" : field.MaxValue;

            return helper.TextBox("field" + field.Id + "_" + field.Schema.Id, fieldValue.Value ?? "", new { maxlength = maxLengthUrl, size = maxSizeUrl });
        }

     }

    public class UrlFieldMap : SubclassMap<UrlField>
    {
        public UrlFieldMap()
        {
            DiscriminatorValue("Url");
        }
    }
}