using System.Web.Mvc.Html;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Core.Web.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Text;
    using System.Threading;
    using System.Web.Mvc;
    using Common.Lucene;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using FluentNHibernate.Mapping;

    [FieldImpl("Date", Description = "Campo de tipo fecha", Searchable = true)]
    public class DateField : Field
    {
        public override string Type
        {
            get { return FieldType.Date; }
        }

        /// <summary>
        /// Gets or sets the minimum value. Can be the length for string fields, or the value for
        /// numeric fields.
        /// </summary>
        /// <value>The minimum value.</value>
        public virtual DateTime? MinDate
        {
            get
            {
                if (!string.IsNullOrEmpty(this.MinValue))
                {
                    DateTime result;

                    if (this.MinValue.Split('/').Length > 2 && DateTime.TryParse(this.MinValue, CultureInfo.CurrentCulture, DateTimeStyles.None, out result))
                    {
                        return result;
                    }
                }

                return null;
            }
        }

        /// <summary>
        /// Gets or sets the maximum value. Can be the length for string fields, or the value for
        /// numeric fields.
        /// </summary>
        /// <value>The maximum value.</value>
        public virtual DateTime? MaxDate
        {
            get
            {
                if (!string.IsNullOrEmpty(this.MaxValue))
                {
                    DateTime result;

                    if (this.MaxValue.Split('/').Length > 2 && DateTime.TryParse(this.MaxValue, CultureInfo.CurrentCulture, DateTimeStyles.None, out result))
                    {
                        return result;
                    }
                }

                return null;
            }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var results = new Dictionary<string, string>();

            var defaultDate = new DateTime();

            var hasDefault = DateTime.TryParse(this.DefaultValue, CultureInfo.CurrentCulture, DateTimeStyles.None, out defaultDate);
         
            if (!string.IsNullOrEmpty(this.DefaultValue) && !hasDefault)
            {
                results.Add("DefaultValue", "El valor por defecto debe ser una fecha.");
            }

            return results;
        }

        /// <summary>
        /// Valida el campo contra las reglas de negocio del tipo.
        /// </summary>
        /// <param name="attemptedValue">
        /// El valor que se quiere dar al campo. Estará en el formato de la fecha del Culture actual.
        /// </param>
        /// <returns>
        /// El mensaje a mostrar. Si está vacío es que no hay errores.
        /// </returns>
        public override string ValidateValue(string attemptedValue)
        {
            return Validate(attemptedValue, this.MinDate, this.MaxDate);
        }

        public override string ValidateValue(string attemptedValue, StaticContent content)
        {
            if (content == null) return ValidateValue(attemptedValue);

            var minMaxValueIsMetadata = hasMetadata();

            if (!minMaxValueIsMetadata[0] && !minMaxValueIsMetadata[1])
            {
                return ValidateValue(attemptedValue);
            }

            var minDate = this.MinDate;
            if (minMaxValueIsMetadata[0])
            {
                var result = GetDateFromMetadata(content, this.MinValue);
                if (result != null) minDate = result;
            }

            var maxDate = this.MaxDate;
            if (minMaxValueIsMetadata[1])
            {
                var result = GetDateFromMetadata(content, this.MaxValue);
                if (result != null) maxDate = result;             
            }         

            return Validate(attemptedValue, minDate, maxDate);
        }

        private DateTime? GetDateFromMetadata(StaticContent content, string metadataCode)
        {
            if (content == null) return null;

            var fieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            var fv = fieldService.GetFieldValueContent(content, metadataCode.Trim());
            if (fv != null)
            {
                var value = fv.Field.GetFieldRawValue(fv.RawValue, content);
                if (!string.IsNullOrWhiteSpace(value))
                {
                    string nvalue = value;
                    var type = fv.Field.GetFieldType(fv.RawValue, content);
                    if (type == FieldType.Date)
                    {
                        var svalue = value.Split('/');
                        if (svalue.Length > 2)
                        {
                            nvalue = svalue[1] + "/" + svalue[0] + "/" + svalue[2];
                        }
                    }
                    DateTime result;
                    if (DateTime.TryParse(nvalue, out result))
                    {
                        return result;
                    }
                }
            }

            return null;
        }

        private bool[] hasMetadata()
        {
            if (this.MinDate.HasValue && this.MaxDate.HasValue) return new bool[2] { false, false };

            if (!this.MinDate.HasValue && !this.MaxDate.HasValue && !string.IsNullOrWhiteSpace(this.MinValue) && !string.IsNullOrWhiteSpace(this.MaxValue)) return new bool[2] { true, true };

            if (this.MinDate.HasValue && !string.IsNullOrWhiteSpace(this.MinValue)) return new bool[2] { false, true };

            if (this.MaxDate.HasValue && !string.IsNullOrEmpty(this.MaxValue)) return new bool[2] { true, false };

            return new bool[2] { false, false };
        }

        private string Validate(string attemptedValue, DateTime? minDate, DateTime? maxDate)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "Introduzca una fecha";
            }

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }

            DateTime dateTimeValue;

            // Compruebo que el valor sea una fecha
            if (!DateTime.TryParse(attemptedValue, out dateTimeValue))
            {
                return "Introduzca una fecha válida.";
            }

            // Si es una fecha, compruebo que esta entre un máximo y un mínimo
            if (minDate.HasValue && maxDate.HasValue)
            {
                if (minDate > dateTimeValue || maxDate < dateTimeValue)
                {
                    return string.Format("La fecha debe estar entre {0} y {1}.", minDate, maxDate);
                }
            }

            return string.Empty;
        }

        public override object Clone()
        {
            var copy = new DateField();

            return this.CloneValues(copy);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            if (!string.IsNullOrEmpty(fieldValue.Value))
            {
                DateTime dateResult;

                DateTime.TryParse(fieldValue.Value, CultureInfo.CurrentCulture, DateTimeStyles.None, out dateResult);

                fieldValue.Value = dateResult.ToString(CultureInfo.CreateSpecificCulture(Thread.CurrentThread.CurrentCulture.Name));
            }

            return helper.DatePicker("field" + field.Id + "_" + field.Schema.Id, fieldValue.Value ?? "", new { size = "20" });
        }

        public override string StoreValue(string userValue)
        {
            if (string.IsNullOrWhiteSpace(userValue)) return string.Empty;

            DateTime dateResult;

            if (userValue.Split('/').Length > 2 && DateTime.TryParse(userValue, CultureInfo.CurrentCulture, DateTimeStyles.None, out dateResult))
            {
                return dateResult.ToString("G", CultureInfo.InvariantCulture);
            }

            return userValue.Trim();
        }

        public override string FormatValue(HtmlHelper helper, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;

            DateTime dateResult;

            if (value.Split('/').Length > 2 && DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateResult))
            {
                return dateResult.ToString("G", CultureInfo.CurrentCulture);
            }

            return value.Trim();
        }

        public override MvcHtmlString ViewDefaultValue(HtmlHelper helper, Field field)
        {
            var defaultValueText = field.DefaultValue.ToString(Thread.CurrentThread.CurrentCulture.DateTimeFormat);

            return MvcHtmlString.Create(defaultValueText);
        }
        
        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            // TODO :: falta traducir textos
            var sb = new StringBuilder();

            var minValue = field.MinValue.ToString(Thread.CurrentThread.CurrentCulture.DateTimeFormat);
            var maxValue = field.MaxValue.ToString(Thread.CurrentThread.CurrentCulture.DateTimeFormat);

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

            return MvcHtmlString.Create(sb.ToString());
        }

        public override MvcHtmlString DrawSearchHtml(HtmlHelper helper, Field field, Core.Search.MetadataCriteriaPair criteria, string name)
        {
            var sb = new StringBuilder();

            DateTime initDate;

            if (criteria.SelectedOperator != OperatorSearchType.Relative)
            {
                sb.Append(helper.DateTimePicker("value_" + criteria.Order + "_" + name,
                                                DateTime.TryParse(criteria.Value, out initDate)
                                                    ? initDate
                                                    : DateTime.Now.AddMonths(-1)));


                if (criteria.SelectedOperator == OperatorSearchType.Between)
                {
                    sb.Append(helper.Resource("Core, To"));

                    DateTime endate;
                    sb.Append(helper.DateTimePicker(string.Format("value_{1}_{0}_to", name, criteria.Order),
                                    DateTime.TryParse(criteria.ValueTo, out endate) ? endate : DateTime.Now));

                }
            }
            else
            {
                sb.Append(helper.DropDownList("operator_relative_" + criteria.Order + "_" + name, new SelectList(criteria.RelativeOperators ?? new Dictionary<OperatorRelativeSearchType, string>(), "Key", "Value", criteria.SelectedRelativeOperator), new { Class = "updateInput" }));
                if (criteria.SelectedRelativeOperator == OperatorRelativeSearchType.In ||
                      criteria.SelectedRelativeOperator == OperatorRelativeSearchType.DaysAgo ||
                      criteria.SelectedRelativeOperator == OperatorRelativeSearchType.InLessThan ||
                      criteria.SelectedRelativeOperator == OperatorRelativeSearchType.InMoreThan ||
                      criteria.SelectedRelativeOperator == OperatorRelativeSearchType.LessThanDaysAgo ||
                      criteria.SelectedRelativeOperator == OperatorRelativeSearchType.MoreThanDaysAgo)
                {
                    sb.Append(helper.NumberBox(string.Format("value_days_{0}_{1}", criteria.Order, name), criteria.Days, "$('#Buscar').click(function(e){if($('.numberBoxZone .input-validation-error').length){alert(\"" + helper.Resource("Core, NumberBoxButtonValidateMessage") + "\");e.preventDefault();}})"));
                    sb.Append(helper.Resource("Core, Days"));
                }
                else
                {
                    if (criteria.SelectedRelativeOperator == OperatorRelativeSearchType.Between)
                    {
                        sb.Append(helper.DropDownList("operator_between_relative_" + name,
                                                      new SelectList(
                                                          criteria.RelativeBetweenOperators ??
                                                          new Dictionary<OperatorRelativeSearchType, string>(), "Key",
                                                          "Value", criteria.SelectedRelativeBetweenOperator)));
                        sb.Append(helper.TimePicker(string.Format("value_time_{0}", name), criteria.InitTime != null ? criteria.InitTime.Value.ToString("HH:mm") : "00:00"));
                        sb.Append(helper.Resource("Core, To"));
                        sb.Append(helper.DropDownList("operator_between_to_relative_" + name, new SelectList(criteria.RelativeBetweenToOperators ?? new Dictionary<OperatorRelativeSearchType, string>(), "Key", "Value", criteria.SelectedRelativeBetweenToOperator), new { Class = "updateInput" }));
                        if (criteria.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.Today ||
                               criteria.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.Yesterday || criteria.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastMonday ||
                               criteria.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastTuesday || criteria.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastWednesday ||
                               criteria.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastThursday || criteria.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastFriday ||
                               criteria.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastSaturday || criteria.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastSunday)
                        {
                            sb.Append(helper.TimePicker(string.Format("value_time_{0}_to", name), criteria.EndTime != null ? criteria.EndTime.Value.ToString("HH:mm") : "23:59"));

                        }

                    }
                }

            }


            return MvcHtmlString.Create(sb.ToString());
        }

        public override string IndexedValue(string value)
        {
            DateTime date;

            if (DateTime.TryParse(value, out date))
            {
                return date.Date.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            }

            return value;
        }
    }

    public class DateFieldMap : SubclassMap<DateField>
    {
        public DateFieldMap()
        {
            DiscriminatorValue("Date");
        }
    }
}