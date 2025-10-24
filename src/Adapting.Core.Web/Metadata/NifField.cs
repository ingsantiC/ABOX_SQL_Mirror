namespace Adapting.Core.Web.Metadata
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Attributes;
    using Common.Validation;
    using Core.Contents;
    using Core.Metadata;
    using FluentNHibernate.Mapping;

    [FieldImpl("Nif", Description = "Campo de tipo dni/nif", Searchable = true)]
    public class NifField : Field
    {                
        public override string Type
        {
            get { return "Nif"; }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {            
            return new Dictionary<string, string>();
        }

        public override string ValidateValue(string attemptedValue)
        {
            var nif = attemptedValue;

            if (this.Compulsory && string.IsNullOrEmpty(nif))
            {
                return "El campo es obligatorio";
            }

            if (!string.IsNullOrEmpty(nif) && !ValidationHelpers.IsValidNif(nif))
            {
                return "Nif no válido";
            }

            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new NifField();
            return this.CloneValues(copy);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            return helper.TextBox("field" + field.Id + "_" + field.Schema.Id, fieldValue.Value ?? string.Empty, new { maxlength = "12", size = "20" });
        }        

        public override MvcHtmlString ViewDefaultValue(HtmlHelper helper, Field field)
        {
            // No tiene valor por defecto
            return MvcHtmlString.Empty;
        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            // No tiene valores máximo o mínimo
            return MvcHtmlString.Empty;
        }

        public class NifFieldMap : SubclassMap<NifField>
        {
            public NifFieldMap()
            {
                DiscriminatorValue("Nif");
            }
        }
    }
}
