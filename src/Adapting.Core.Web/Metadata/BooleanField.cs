using System;

namespace Adapting.Core.Web.Metadata
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using FluentNHibernate.Mapping;
    using Microsoft.Web.Mvc;

    using iTextSharp.text;

    [FieldImpl("Boolean", Description = "Campo de tipo booleano", Searchable = true)]
    public class BooleanField : Field
    {
        public override string Type
        {
            get { return FieldType.Boolean; }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var results = new Dictionary<string, string>();

            bool value;

            if (this.DefaultValue != string.Empty && !bool.TryParse(this.DefaultValue, out value) && this.DefaultValue != "no" && this.DefaultValue != "yes")
            {
                results.Add("DefaultValue", "El valor del campo debe ser booleano.");
            }

            return results;
        }

        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "El campo es obligatorio";
            }

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }

            bool boolValue;


            switch (attemptedValue.ToLower())
            {
                case "1":
                case "si":
                case "sí":
                case "true":
                    attemptedValue = "true";
                    break;
                case "0":
                case "no":
                case "false":
                    attemptedValue = "false";
                    break;
                default:
                    attemptedValue = string.Empty;
                    break;
            }

            if (!bool.TryParse(attemptedValue, out boolValue))
            {
                return "El valor del campo debe ser un valor (1, sí, si, true o 0, no, false).";
            }

            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new BooleanField();
            return this.CloneValues(copy);
        }

        /// <summary>
        /// Esta función es la usada al mostrar el valor del campo en una vista que no es de edición,
        /// aquí se puede poner formateado especial para el campo, como un enlace html o similar.
        /// </summary>
        /// <param name="helper">El helper actual.</param>
        /// <param name="value">Valor del parámetro a mostrar, por defecto se envia el html de la imagen. Si se desea el texto se debe adjuntar '_' antes del valor</param>
        /// <returns>Una cadena no vacía que puede contener HTML.</returns>
        public override MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent content)
        {
           if (!string.IsNullOrEmpty(value))
           {
               if (!value.StartsWith("_"))
               {
                   bool isboolean;
                   //Validamos 1 y 0 para el caso de los documentos creados desde formularios
                   value = value == "1" ? "true" : value == "0" ? "false" : value;
                   if (Boolean.TryParse(value, out isboolean))
                       return helper.Image(isboolean ? "~/Content/Images/approve.png" : "~/Content/Images/reject.png");
               }
               else
               {
                   bool isboolean;
                   //Validamos 1 y 0 para el caso de los documentos creados desde formularios
                   value = value.Substring(1) == "1" ? "true" : value.Substring(1) == "0" ? "false" : value.Substring(1);
                   if (Boolean.TryParse(value, out isboolean))
                   {
                       if(isboolean)
                       {
                           return MvcHtmlString.Create(helper.Resource("Core, Yes"));
                       }
                       else
                       {
                           return  MvcHtmlString.Create(helper.Resource("Core, No"));
                       }
                   }
               }
           }
           return MvcHtmlString.Create(helper.Resource("Core, Empty", string.Empty).ToLower());
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            var sb = new StringBuilder();

            sb.Append(helper.RadioButton("field" + field.Id + "_" + field.Schema.Id, "yes", fieldValue.Value == "true"));
            sb.Append(helper.Resource("Core, Yes") + "&nbsp;");
            sb.Append(helper.RadioButton("field" + field.Id + "_" + field.Schema.Id, "no", fieldValue.Value == "false"));
            sb.Append(helper.Resource("Core, No"));
            return MvcHtmlString.Create(sb.ToString());
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            bool isboolean;
            //Validamos 1 y 0 para el caso de los documentos creados desde formularios
            value = value == "1" ? "true" : value == "0" ? "false" : value;
            if (Boolean.TryParse(value, out isboolean))
            {
                if (isboolean)
                {
                    return helper.Resource("Core, Yes");
                }
                else
                {
                    return helper.Resource("Core, No");
                }
            }
            return helper.Resource("Core, Empty");
        }

        public override string StoreValue(string userValue)
        {
            if (string.IsNullOrEmpty(userValue))
            {
                return string.Empty;
            }

            switch (userValue.ToLower())
            {
                case "1":
                case "si":
                case "sí":
                case "true":
                    userValue = "true";
                    break;
                case "0":
                case "no":
                case "false":
                    userValue = "false";
                    break;
            }

            return userValue;
        }


        public override string FormatValue(HtmlHelper helper, string value)
        {
            switch (value)
            {
                case "1":
                case "true":
                    value = "true";
                    break;
                case "0":
                case "false":
                    value = "false";
                    break;
            }

            return value;
        }

        public override MvcHtmlString ViewDefaultValue(HtmlHelper helper, Field field)
        {
            var defaultValueText = field.DefaultValue == "true" || field.DefaultValue == "1" ? helper.Resource("Core, Yes") : field.DefaultValue == "false" || field.DefaultValue == "0" ? helper.Resource("Core, No"): string.Empty;

            return MvcHtmlString.Create(defaultValueText);
        }

        public override MvcHtmlString DrawSearchHtml(HtmlHelper helper, Field field, Core.Search.MetadataCriteriaPair criteria, string name)
        {
            var sb = new StringBuilder();

            var values = new Dictionary<string, string>() { { "true", helper.Resource("Core, Yes") }, { "false", helper.Resource("Core, No") } };

            sb.Append(helper.DropDownList("value_" + criteria.Order + "_" + name, new SelectList(values, "key", "value", criteria.Value), "----"));

            return MvcHtmlString.Create(sb.ToString());
        }

        public override string IndexedValue(string value)
        {
            return string.IsNullOrEmpty(value) ? FieldType.BooleanEmptyIndex : value;
        }

        

    }

    public class BooleanFieldMap : SubclassMap<BooleanField>
    {
        public BooleanFieldMap()
        {
            DiscriminatorValue("Boolean");
        }
    }
}