namespace Adapting.Core.Web.Metadata
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;
    using System.Threading;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common.Lucene;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using FluentNHibernate.Mapping;

    [FieldImpl("Decimal", Description = "Campo de tipo decimal", Searchable = true)]
    public class DecimalField : Field
    {
        private const NumberStyles DecimalNumberStyles = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;

        public override string Type
        {
            get { return FieldType.Decimal; }
        }

        public virtual decimal? MinDecimal
        {
            get
            {
                decimal value;

                if (decimal.TryParse(this.MinValue, DecimalNumberStyles, CultureInfo.CurrentCulture, out value))
                {
                    return value;
                }

                return null;
            }
        }

        public virtual decimal? MaxDecimal
        {
            get
            {
                decimal value;

                if (decimal.TryParse(this.MaxValue, DecimalNumberStyles, CultureInfo.CurrentCulture, out value))
                {
                    return value;
                }

                return null;
            }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var results = new Dictionary<string, string>();

            decimal minDecimal, maxDecimal, defaultDecimal;

            var hasMin = decimal.TryParse(this.MinValue, DecimalNumberStyles, CultureInfo.CurrentCulture, out minDecimal);
            var hasMax = decimal.TryParse(this.MaxValue, DecimalNumberStyles, CultureInfo.CurrentCulture, out maxDecimal);
            var hasDefault = decimal.TryParse(this.DefaultValue, DecimalNumberStyles, CultureInfo.CurrentCulture, out defaultDecimal);

            if (!string.IsNullOrEmpty(this.MinValue) && !hasMin)
            {
                results.Add("MinValue", "El valor mínimo debe ser un número decimal.");
            }

            if (!string.IsNullOrEmpty(this.MaxValue) && !hasMax)
            {
                results.Add("MaxValue", "El valor máximo debe ser un número decimal.");
            }

            if (!string.IsNullOrEmpty(this.DefaultValue) && !hasDefault)
            {
                results.Add("DefaultValue", "El valor por defecto debe ser un número decimal.");
            }

            if (hasMin && hasMax && this.MaxDecimal < this.MinDecimal)
            {
                results.Add("MaxValue", "El máximo debe ser mayor que el mínimo.");
            }
            else
            {
                if (hasMin && hasMax && hasDefault && ((defaultDecimal < minDecimal) || (defaultDecimal > maxDecimal)))
                {
                    results.Add("DefaultValue", "El valor por defecto debe estar dentro del rango de valores.");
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

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }

            decimal decimalValue;

            if (!decimal.TryParse(attemptedValue, DecimalNumberStyles, CultureInfo.CurrentCulture, out decimalValue))
            {
                return "El valor del campo debe ser un número decimal.";
            }

            if (this.MinDecimal.HasValue && this.MaxDecimal.HasValue)
            {
                if (this.MinDecimal > decimalValue || this.MaxDecimal < decimalValue)
                {
                    return string.Format("El valor del campo debe estar entre {0} y {1}.", this.MinValue, this.MaxValue);
                }
            }
            else
            {
                if (this.MaxDecimal.HasValue && this.MaxDecimal < decimalValue)
                {
                    return string.Format("El valor del campo deber ser menor de {0}", this.MaxValue);
                }

                if (this.MinDecimal.HasValue && this.MinDecimal > decimalValue)
                {
                    return string.Format("El valor del campo deber ser mayor de {0}", this.MinValue);
                }
            }

            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new DecimalField();
            return this.CloneValues(copy);
        }

        public override string StoreValue(string userValue)
        {
            if (string.IsNullOrEmpty(userValue))
            {
                return string.Empty;
            }

            decimal d;

            if (decimal.TryParse(userValue, DecimalNumberStyles, CultureInfo.CurrentCulture, out d))
            {
                return d.ToString(CultureInfo.InvariantCulture);
            }

            return string.Empty;
        }

        public override string FormatValue(HtmlHelper helper, string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return value;
            }

            decimal result;

            if (decimal.TryParse(value, DecimalNumberStyles, CultureInfo.InvariantCulture, out result))
            {
                return result.ToString(CultureInfo.CurrentCulture);
            }

            return null;
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            decimal maxValueDecimal = decimal.TryParse(field.MaxValue, out maxValueDecimal) ? maxValueDecimal : decimal.MaxValue;

            decimal maxLengthDecimal = maxValueDecimal.ToString().Length + 4;

            if (!string.IsNullOrEmpty(fieldValue.Value))
            {
                decimal result;

                decimal.TryParse(fieldValue.Value, DecimalNumberStyles, CultureInfo.CurrentCulture, out result);

                fieldValue.Value = result.ToString(Thread.CurrentThread.CurrentCulture);
            }

            return helper.TextBox("field" + field.Id + "_" + field.Schema.Id, fieldValue.Value ?? "", new { maxlength = maxLengthDecimal, size = maxLengthDecimal + 2 });
        }

        public override MvcHtmlString DrawSearchHtml(HtmlHelper helper, Field field, Core.Search.MetadataCriteriaPair criteria, string name)
        {
            var sb = new StringBuilder();


            sb.Append(helper.TextBox("value_" + criteria.Order + "_" + name));

            if (criteria.SelectedOperator == OperatorSearchType.Between)
            {
                sb.Append(helper.Resource("Core, To"));

                sb.Append(helper.TextBox(string.Format("value_{1}_{0}_to", name, criteria.Order)));
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        public override string IndexedValue(string value)
        {
            decimal inval;
            if (decimal.TryParse(value, out inval))
            {
                //http://bitkickers.blogspot.com.es/2009/09/numeric-range-searches-in-lucene.html

                var indexedVal = string.Empty;
                if (inval < 0)
                {
                    inval = inval * (-1);

                    var c = SearchUtils.InvertNegativeString(inval.ToString("00000000000000000000000000000.0000"));
                    
                    indexedVal= string.Format("n{0}", c);
                }
                else
                {
                    var c = inval.ToString("00000000000000000000000000000.0000");

                    indexedVal= string.Format("p{0}", c);
                }

                return indexedVal.Replace(",", "d");
            }

            return value;
        }
    }

    public class DecimalFieldMap : SubclassMap<DecimalField>
    {
        public DecimalFieldMap()
        {
            DiscriminatorValue("Decimal");
        }
    }
}