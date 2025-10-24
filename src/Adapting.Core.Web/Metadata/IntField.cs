namespace Adapting.Core.Web.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common.Lucene;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Core.Search;
    using Extensions;
    using FluentNHibernate.Mapping;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate;
    using NHibernate.Burrow;

    [FieldImpl("Int", Description = "Campo de tipo entero", Searchable = true)]
    public class IntField : Field
    {
        public override string Type
        {
            get { return FieldType.Int; }
        }

        public virtual int? MinInt
        {
            get
            {
                int value;

                if (int.TryParse(this.MinValue, NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
                {
                    return value;
                }

                return null;
            }
        }

        public virtual int? MaxInt
        {
            get
            {
                int value;

                if (int.TryParse(this.MaxValue.GetMaximumNumber(), NumberStyles.Integer, CultureInfo.CurrentCulture, out value))
                {
                    return value;
                }

                return null;
            }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var results = new Dictionary<string, string>();

            int minInt, maxInt, defaultInt;

            var hasMin = int.TryParse(this.MinValue, NumberStyles.Integer, CultureInfo.CurrentCulture, out minInt);
            
            var hasMax = int.TryParse(this.MaxValue.GetMaximumNumber(), NumberStyles.Integer, CultureInfo.CurrentCulture, out maxInt);
            
            var hasDefault = int.TryParse(this.DefaultValue, NumberStyles.Integer, CultureInfo.CurrentCulture, out defaultInt);

            if (!string.IsNullOrEmpty(this.MinValue) && !hasMin)
            {
                results.Add("MinValue", "El valor mínimo debe ser un número entero.");
            }

            if (!string.IsNullOrEmpty(this.MaxValue.GetMaximumNumber()) && !hasMax)
            {
                results.Add("MaxValue", "El valor máximo debe ser un número entero.");
            }

            if (!string.IsNullOrEmpty(this.DefaultValue) && !hasDefault)
            {
                results.Add("DefaultValue", "El valor por defecto debe ser un número entero");
            }

            if (hasMin && hasMax && this.MaxInt < this.MinInt)
            {
                results.Add("MaxValue", "El máximo debe ser mayor que el mínimo.");
            }
            else
            {
                if (hasMin && hasMax && hasDefault && ((defaultInt < minInt) || (defaultInt > maxInt)))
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

            int intValue;

            if (!int.TryParse(attemptedValue, out intValue))
            {
                return "El valor del campo debe ser un número entero";
            }

            if (this.MaxInt.HasValue && this.MinInt.HasValue)
            {
                if (this.MinInt > intValue || this.MaxInt < intValue)
                {
                    return string.Format("El valor del campo debe estar entre {0} y {1}.", this.MinValue, this.MaxValue.GetMaximumNumber());
                }
            }
            else
            {
                if (this.MaxInt.HasValue && this.MaxInt < intValue)
                {
                    return string.Format("El valor del campo deber ser menor de {0}", this.MaxValue.GetMaximumNumber());
                }

                if (this.MinInt.HasValue && this.MinInt > intValue)
                {
                    return string.Format("El valor del campo deber ser mayor de {0}", this.MinValue);
                }
            }

            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new IntField();

            return this.CloneValues(copy) as IntField;

        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            var sb = new StringBuilder();

            var minValue = field.MinValue;
            var maxValue = field.MaxValue.GetMaximumNumber();

            if (!string.IsNullOrEmpty(minValue) && !string.IsNullOrEmpty(maxValue))
            {
                sb.AppendFormat(" entre el {0} y el {1}", minValue, maxValue);
            }
            else
            {
                if (!string.IsNullOrEmpty(minValue))
                {
                    sb.AppendFormat(" mayor al {0}", minValue);
                }
                else
                {
                    sb.AppendFormat(" menor al {0}", maxValue);
                }
            }

            sb.AppendFormat($" <br/> Garantizar no repetición: {field.MaxValue.GetNoRepeat()}");

            return MvcHtmlString.Create(sb.ToString());
        }

        private string GetJavaScript()
        {
            string jv =
            @"<script type=""text/javascript"">
            $(document).ready(function () {
                const fun = function (e) {
                    e.preventDefault();
                }
                function setValue() {
                   $('#{ID_FIELD_INPUT}').val('');
                }
                $('#{ID_FIELD_INPUT}').on('change', function (event) {

                    var parentForm = $(this).closest('form');
                    parentForm.on('submit', fun);
                
                    $('button[name=""saveCloseButton""], button[name=""saveCloseAndGoButton""]').css('pointer-events', 'none');

                    $.ajax({
                        url: AppConfig.baseUrl + ""Core/Fields/CheckDuplicityIntField"",
                        type: 'GET',
                        data: { idField: ""{ID_FIELD}"", idContent: ""{ID_CONTENT}"", attemptedValue: $(this).val() },
                        success: function (respuesta) {
                            
                            if (respuesta.error) {

                                if (!confirm(respuesta.msg)) {
                                    setValue();
                                }
                            
                            }
                        },
                        error: function (er) {
                            alert('Error al validar el dato ingresado.');
                            console.error(er);
                        },
                        complete: function () {
                            $('button[name=""saveCloseButton""], button[name=""saveCloseAndGoButton""]').css('pointer-events', 'auto');
                            parentForm.off('submit', fun);
                            const idJQuery = parentForm.attr('id');
                            $('#'+idJQuery+' :submit, button').removeAttr('disabled');
                        }
                    });
                });
            });
            </script>";

            return jv;
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            var uri = ((System.Web.HttpRequestWrapper)((Controller)helper.ViewContext.Controller).Request).CurrentExecutionFilePath;
            bool isQuicknew = uri.ToLower().Contains("casefolders/quicknew");
            bool.TryParse(field.MaxValue.GetNoRepeat(), out bool rNoRepeat);

            var sb = new StringBuilder();
            
            int maxValueInt = int.TryParse(field.MaxValue.GetMaximumNumber(), out maxValueInt) ? maxValueInt : int.MaxValue;

            int maxLengthInt = maxValueInt.ToString().Length;

            string value = (isQuicknew && rNoRepeat) ? string.Empty :
                                        fieldValue.Value ?? string.Empty;

            sb.Append(helper.TextBox("field" + field.Id + "_" + field.Schema.Id, value, new { maxlength = maxLengthInt, size = maxLengthInt + 2 }));

            
            if (rNoRepeat && isQuicknew)
            {
                string jv = GetJavaScript();
                jv = jv.Replace("{ID_FIELD_INPUT}", "field" + field.Id + "_" + field.Schema.Id);
                jv = jv.Replace("{ID_FIELD}", field.Id.ToString());
                jv = jv.Replace("{ID_CONTENT}", $"{content.Id}");
                sb.Append(jv);
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        public override MvcHtmlString DrawSearchHtml(HtmlHelper helper, Field field, MetadataCriteriaPair criteria, string name)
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

        /// <summary>
        /// Esta función realiza la conversión del valor del metadato a un valor intermedio para ser almacenado en el índice.Esta función realiza la conversión 
        /// del valor del metadato a un valor intermedio para ser almacenado en el índice.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override string IndexedValue(string value)
        {
            int inval;
            if (int.TryParse(value, out inval))
            {
                //http://bitkickers.blogspot.com.es/2009/09/numeric-range-searches-in-lucene.html

                if (inval < 0)
                {
                    inval = inval * (-1);

                    var c = SearchUtils.InvertNegativeString(inval.ToString("0000000000"));

                    return string.Format("n{0}", c);
                }
                else
                {
                    var c = inval.ToString("0000000000");
                    
                    return string.Format("p{0}", c);
                }

            }

            return value;
        }
    }

    public class IntFieldMap : SubclassMap<IntField>
    {
        public IntFieldMap()
        {
            DiscriminatorValue("Int");
        }
    }

    public static class Help
    {
        public static string GetMaximumNumber(this string valueString)
        {
            if (string.IsNullOrEmpty(valueString))
                return string.Empty;

            var array = valueString.Split(',');

            if (array != null && array.Length >= 1)
                return array[0];

            return string.Empty;
        }
        public static string GetNoRepeat(this string valueString)
        {
            if (string.IsNullOrEmpty(valueString))
                return "false";

            var array = valueString.Split(',');

            if (array != null && array.Length >= 2)
                return array[1];

            return "false";
        }
    }
}