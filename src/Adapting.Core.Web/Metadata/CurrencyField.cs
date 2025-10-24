namespace Adapting.Core.Web.Metadata
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common.Lucene;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using FluentNHibernate.Mapping;
    using Settings;

    [FieldImpl("Currency", Description = "Campo de tipo moneda", Searchable = true)]
    public class CurrencyField : Field
    {
        private const NumberStyles CurrencyNumberStyles =
            NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign |
            NumberStyles.AllowCurrencySymbol;

        public override string Type
        {
            get { return "Currency"; }            
        }

        public virtual decimal? MinCurrency
        {
            get
            {
                decimal value;

                if (decimal.TryParse(this.MinValue, CurrencyNumberStyles, CultureInfo.CurrentCulture, out value))
                {
                    return value;
                }

                return null;
            }
        }

        public virtual decimal? MaxCurrency
        {
            get
            {
                decimal value;

                if (decimal.TryParse(this.MaxValue, CurrencyNumberStyles, CultureInfo.CurrentCulture, out value))
                {
                    return value;
                }

                return null;
            }
        }        

        public override IDictionary<string, string> ValidateDefinition()
        {
            var results = new Dictionary<string, string>();

            decimal minCurrency, maxCurrency, defaultCurrency;

            var hasMin = decimal.TryParse(this.MinValue, CurrencyNumberStyles, CultureInfo.CurrentCulture, out minCurrency);
            var hasMax = decimal.TryParse(this.MaxValue, CurrencyNumberStyles, CultureInfo.CurrentCulture, out maxCurrency);
            var hasDefault = decimal.TryParse(this.DefaultValue, CurrencyNumberStyles, CultureInfo.CurrentCulture, out defaultCurrency);

            const string messageWrongValue = "El importe indicado no tiene el formato correcto.";

            if (!string.IsNullOrEmpty(this.MinValue) && !hasMin)
            {
                results.Add("MinValue", messageWrongValue);
            }

            if (!string.IsNullOrEmpty(this.MaxValue) && !hasMax)
            {
                results.Add("MaxValue", messageWrongValue);
            }

            if (!string.IsNullOrEmpty(this.DefaultValue) && !hasDefault)
            {
                results.Add("DefaultValue", messageWrongValue);
            }

            if (hasMin && hasMax && this.MaxCurrency < this.MinCurrency)
            {
                results.Add("MaxValue", "El máximo debe ser mayor que el mínimo.");
            }
            else
            {
                if (hasMin && hasMax && hasDefault && ((defaultCurrency < minCurrency) || (defaultCurrency > maxCurrency)))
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

            decimal currencyValue;

            if (!decimal.TryParse(attemptedValue, CurrencyNumberStyles, CultureInfo.CurrentCulture, out currencyValue))
            {
                return "El importe no es correcto.";
            }

            if (this.MinCurrency.HasValue && this.MaxCurrency.HasValue)
            {
                if (this.MinCurrency > currencyValue || this.MaxCurrency < currencyValue)
                {
                    return string.Format("El importe debe estar entre {0} y {1}.", FormatValue(null, MinValue), FormatValue(null, MaxValue));
                }
            }
            else
            {
                if (this.MaxCurrency.HasValue && this.MaxCurrency < currencyValue)
                {
                    return string.Format("El importe deber ser menor de {0}", FormatValue(null, MaxValue));
                }

                if (this.MinCurrency.HasValue && this.MinCurrency > currencyValue)
                {
                    return string.Format("El importe deber ser mayor de {0}", FormatValue(null, MinValue));
                }
            }

            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new CurrencyField();

            return this.CloneValues(copy);
        }

        public override string StoreValue(string userValue)
        {
            if (string.IsNullOrEmpty(userValue))
            {
                return string.Empty;
            }

            decimal d;

            if (decimal.TryParse(userValue, CurrencyNumberStyles, CultureInfo.CurrentCulture, out d))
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

            if (decimal.TryParse(value, CurrencyNumberStyles, CultureInfo.InvariantCulture, out result))
            {
                return result.ToString(CultureInfo.CurrentCulture);
            }

            return null;
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent content)
        {
            decimal result;

            if (decimal.TryParse(value, CurrencyNumberStyles, CultureInfo.CurrentCulture, out result))
            {
                var currencyFormat = new CultureInfo(GlobalSettings.Current.CurrencyCulture).NumberFormat;

                return MvcHtmlString.Create(string.Format(currencyFormat, "{0:c}", result).Trim());
            }

            return MvcHtmlString.Create(value);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            decimal maxValueDecimal = decimal.TryParse(field.MaxValue, out maxValueDecimal) ? maxValueDecimal : decimal.MaxValue;

            decimal maxLengthDecimal = maxValueDecimal.ToString().Length + 4;

            var sb = new StringBuilder();            

            var textBox = helper.TextBox("field" + field.Id + "_" + field.Schema.Id, fieldValue.Value ?? "", new { maxlength = maxLengthDecimal, size = maxLengthDecimal + 2 });

            var symbol = new CultureInfo(GlobalSettings.Current.CurrencyCulture).NumberFormat.CurrencySymbol;

            sb.Append(textBox + " " + symbol);

            return MvcHtmlString.Create(sb.ToString());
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

        public virtual string FormatValueWithoutSymbol(string value)
        {            
            decimal result;

            if (decimal.TryParse(value, NumberStyles.Currency, CultureInfo.CurrentCulture, out result))
            {
                var currencyFormat = new CultureInfo(GlobalSettings.Current.CurrencyCulture).NumberFormat;

                currencyFormat.CurrencySymbol = string.Empty;

                return string.Format(currencyFormat, "{0:c}", result).Trim();
            }

            return value;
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

                    indexedVal = string.Format("n{0}", c);
                }
                else
                {
                    var c = inval.ToString("00000000000000000000000000000.0000");

                    indexedVal = string.Format("p{0}", c);
                }

                return indexedVal.Replace(",", "d");
            }

            return value;
        }
    }

    public class CurrencyFieldMap : SubclassMap<CurrencyField>
    {
        public CurrencyFieldMap()
        {
            DiscriminatorValue("Currency");
        }
    }
}
