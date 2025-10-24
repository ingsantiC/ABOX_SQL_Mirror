namespace Adapting.CustomTransmilenio.Metadata
{
    using Adapting.Core.Attributes;
    using Adapting.Core.Contents;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Metadata;
    using FluentNHibernate.Mapping;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;

    [FieldImpl("LicensePlate", Description = "Placa vehicular Regex")]
    public class LicensePlateField : Field
    {
        public override string Type
        {
            get { return "LicensePlate"; }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            return Validate(DefaultValue, MinValue, MaxValue);
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "El campo es obligatorio";
            }

            var validateValue = String.Join("", Validate(attemptedValue, MinValue, MaxValue).Values);

            return validateValue ?? string.Empty;
        }

        public override object Clone()
        {
            var copy = new LicensePlateField();

            return this.CloneValues(copy);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            var scripts = string.Empty;
            var htmlResult = new StringBuilder();
            var urlHelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            var nameField = field.Id + "_" + field.Schema.Id;
            var nameFieldValue = "value_{0}_" + nameField;

            scripts += helper.AddScript(urlHelper.Content("~/Content/Javascript/adapting.extensions.fields.LicensePlate.js"));
            scripts += "<script type=\"text/javascript\"> \n" +
                           "var LicensePlateField = adapting.extensions.fields.LicensePlate;\n" +
                           "$(document).ready(function () {\n\t" +
                                "LicensePlateField.documentReady(\""+ nameField + "\", \"" + field.MinValue + "\", \"" + field.MaxValue + "\");\n" +
                           "});" +
                "</script>";

            
            htmlResult.Append(helper.TextBox(string.Format(nameFieldValue, 1), GetPosition(fieldValue.Value, 0), new { style = "width:25px", onkeyup = "LicensePlateField.updateLicensePlateValue('" + nameField + "')" }) + " - " +
                              helper.TextBox(string.Format(nameFieldValue, 2), GetPosition(fieldValue.Value, 1), new { style = "width:50px", onkeyup = "LicensePlateField.updateLicensePlateValue('" + nameField + "')" }));
            htmlResult.Append(helper.Hidden("field" + nameField, fieldValue.Value ?? string.Empty));

            return new MvcHtmlString(scripts + htmlResult);
        }
        public static string GetPosition(string value, int pos)
        {
            return !string.IsNullOrEmpty(value) && value.Split('-').Length > pos ? value.Split('-')[pos] : "";
        }

        public static IDictionary<string, string> Validate(string value, string minValue, string maxValue)
        {
            var results = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(value))
            {
                if (!string.IsNullOrEmpty(minValue))
                {
                    Regex exp = new Regex(minValue);
                    if (!exp.IsMatch(GetPosition(value, 0)))
                    {
                        results.Add("DefaultValue1", HttpContext.Current.Resource("Messages, ErrorMessageLicensePlateMetadata"));
                    }
                }

                if (!string.IsNullOrEmpty(maxValue))
                {
                    Regex exp = new Regex(maxValue);
                    if (!exp.IsMatch(GetPosition(value, 1)))
                    {
                        results.Add("DefaultValue2", results.Any() ? " " : HttpContext.Current.Resource("Messages, ErrorMessageLicensePlateMetadata"));
                    }
                }
            }

            return results;
        }

        public class LicensePlateFieldMap : SubclassMap<LicensePlateField>
        {
            public LicensePlateFieldMap()
            {
                DiscriminatorValue("LicensePlate");
            }
        }
    }
}
