namespace Adapting.Core.Web.Metadata
{
    using System.Globalization;
    using System.Text;
    using Common.Lucene;
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using Models;
    using FluentNHibernate.Mapping;
    using Membership;
    using System.Linq;
    using Microsoft.Practices.ServiceLocation;

    [FieldImpl("AdvancedDate", Description = "Fecha avanzada", Searchable = true)]
    public class AdvancedDateField : Field
    {
        /*
         * Configuración:
         * 
         * MaxValue = [(true/false)||(before/after)]
         * 
         * La primera parte (true/false) indica si tiene valor por defecto anterior o posterior a la fecha de creación del contenido
         * La segunda parte (before/after) indica si el valor por defecto es anterior o posterior a la fecha de creación del contenido
         * 
         * MinValue = [(short/long)||(without/short/long)]
         * 
         * La primera parte (short/long) indica formato fecha
         * La segunda parte (without/short/long) indica formato hora
         * 
         * DefaultValue = puede estar vacio, tener una fecha o tener un formato como el siguiente
         * 
        
         * formato 2 = "0||||0"  (dia||||año)
         * formato 3 = "||0||0"  (||mes||año)
         * formato 4 = "0||0||"  (dia||mes||)
         * formato 5 = "||||"    (||||)
         * 
         */

        private const int DaysIndex = 0;
        private const int MonthsIndex = 1;
        private const int YearsIndex = 2;

        private const int HourFormatIndex = 1;
        private const int DateFormatIndex = 0;

        #region View Components

        // Formato fecha -> corto o extendido
        public static MvcHtmlString DropDownDateFormats(HtmlHelper helper, String code)
        {
            var formats = new Dictionary<string, string> { { "short", "Corto" }, { "long", "Extendida" } };
            return helper.DropDownList(code, new SelectList(formats, "key", "Value"), new { @style = "width:150px;" });
        }

        // Formato hora -> sin hora, corto o extendido
        public static MvcHtmlString DropDownHourFormats(HtmlHelper helper, String code)
        {
            var formats = new Dictionary<string, string> { { "without", "Sin hora" }, { "short", "Corto" }, { "long", "Extendida" } };
            return helper.DropDownList(code, new SelectList(formats, "key", "Value"), new { @style = "width:150px;" });
        }

        // Valor por defecto -> tiempo antes de hoy o tiempo después de hoy
        public static MvcHtmlString DropDownTimeModeOptions(HtmlHelper helper, String code)
        {
            var wayTimeOptions = new Dictionary<string, string> { { "before", "Tiempo antes de hoy:" }, { "after", "Tiempo después de hoy:" } };
            return helper.DropDownList(code, new SelectList(wayTimeOptions, "key", "Value"), new { @style = "width:150px;" });
        }

        #endregion

        #region public basic methods

        public override string Type
        {
            get { return "AdvancedDate"; }
        }

        public override object Clone()
        {
            var advancedDate = new AdvancedDateField();
            return CloneValues(advancedDate);
        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            return MvcHtmlString.Empty;
        }

        public override string IndexedValue(string value)
        {
            DateTime date;

            if (DateTime.TryParse(value, out date))
            {
                return date.Date.ToUniversalTime().ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            }

            return value;
        }

        #endregion

        #region Private Methods

        private bool IsQuantifyDateTime()
        {
            var configValues = MaxValue.Split(new[] { "||" }, StringSplitOptions.None);

            if (configValues.Length > 1)
            {
                var isQuntifyDateTimeTmp = configValues[0];
                bool isQuntifyDateTime;
                Boolean.TryParse(isQuntifyDateTimeTmp, out isQuntifyDateTime);
                return isQuntifyDateTime;
            }

            return false;
        }

        private static bool IsUnsetValue(String value)
        {
            return value == "0||0||0" || value == "0||||0" || value == "||0||0" || value == "0||0||" || value == "||||";
        }

        private static DateTime? GetContentCreationDate(HtmlHelper helper)
        {
            DateTime? creationDate = null;
            var staticContentModel = helper.ViewData.Model as FormViewModel<StaticContent, Guid>;

            if (staticContentModel == null)
            {
                var userModel = helper.ViewData.Model as FormViewModel<User, Guid>;

                if (userModel == null)
                {
                    var organizationModel = helper.ViewData.Model as FormViewModel<Organization, Guid>;

                    if (organizationModel != null)
                    {
                        creationDate = organizationModel.Item.DateCreated;
                    }
                }
                else
                {
                    creationDate = userModel.Item.DateCreated;
                }
            }
            else
            {
                creationDate = staticContentModel.Item.DateCreated;
            }

            return creationDate;
        }

        private static DateTime ParseValueToDateTime(string dateTime, string maxValue, DateTime creationDate)
        {
            if (IsUnsetValue(dateTime)) return DateTime.MinValue;

            var dateTimeResult = DateTime.Now;
            const int addMode = 0;
            const int subtractMode = 1;

            try
            {
                dateTimeResult = Convert.ToDateTime(dateTime);
            }
            catch (FormatException)
            {
                if (!string.IsNullOrWhiteSpace(dateTime))
                {
                    var days = "0";
                    var months = "0";
                    var years = "0";

                    var quantifyTime = dateTime.Split(new[] { "||" }, StringSplitOptions.None);
                    var configValues = maxValue.Split(new[] { "||" }, StringSplitOptions.None);

                    int orientation = addMode;

                    if (configValues.Length > 1)
                    {
                        orientation = (configValues[1] == "before") ? subtractMode : addMode;
                    }

                    if (quantifyTime.Length == 3)
                    {
                        days = quantifyTime[DaysIndex];
                        months = quantifyTime[MonthsIndex];
                        years = quantifyTime[YearsIndex];
                    }
                    else if (quantifyTime.Length == 2)
                    {
                        days = quantifyTime[DaysIndex];
                        months = quantifyTime[MonthsIndex];
                    }
                    else
                    {
                        if (quantifyTime.Length == 1)
                        {
                            days = quantifyTime[DaysIndex];
                        }
                    }

                    short daysValue;
                    var isSomeThingAdded = false;
                    var dateTimeTmp = creationDate == DateTime.MinValue ? DateTime.Now : creationDate;

                    if (Int16.TryParse(days, out daysValue))
                    {
                        if (orientation == subtractMode)
                        {
                            daysValue = (short)(daysValue * -1);
                        }
                        dateTimeTmp = dateTimeTmp.AddDays(daysValue);
                        isSomeThingAdded = true;
                    }

                    short monthsValue;
                    if (Int16.TryParse(months, out monthsValue))
                    {
                        if (orientation == subtractMode)
                        {
                            monthsValue = (short)(monthsValue * -1);
                        }
                        dateTimeTmp = dateTimeTmp.AddMonths(monthsValue);
                        isSomeThingAdded = true;
                    }

                    short yearsValue;
                    if (Int16.TryParse(years, out yearsValue))
                    {
                        if (orientation == subtractMode)
                        {
                            yearsValue = (short)(yearsValue * -1);
                        }
                        dateTimeTmp = dateTimeTmp.AddYears(yearsValue);
                        isSomeThingAdded = true;
                    }

                    if (isSomeThingAdded)
                    {
                        dateTimeResult = dateTimeTmp;
                    }
                }
            }

            return dateTimeResult;
        }

        private static string FormatTime(DateTime dateTime, string dateFormat, string hourFormat)
        {
            var timeResult = "";

            if (dateFormat == "short")
            {
                if (hourFormat == "without")
                {
                    timeResult = string.Format("{0:d}", dateTime);
                }

                if (hourFormat == "short")
                {
                    timeResult = string.Format("{0:g}", dateTime);
                }

                if (hourFormat == "long")
                {
                    timeResult = string.Format("{0:G}", dateTime);
                }
            }

            if (dateFormat == "long")
            {
                if (hourFormat == "without")
                {
                    timeResult = string.Format("{0:D}", dateTime);
                }

                if (hourFormat == "short")
                {
                    timeResult = string.Format("{0:f}", dateTime);
                }

                if (hourFormat == "long")
                {
                    timeResult = string.Format("{0:F}", dateTime);
                }
            }

            return timeResult;
        }
        
        private static MvcHtmlString GetEmptyDatePicker(string[] timeFormats, Field field, HtmlHelper helper)
        {
            // Según formato hora.
            if (timeFormats.Length > 1)
            {
                var htmlResult = timeFormats[HourFormatIndex] == "without"
                    // fecha sin hora
                    ? helper.DatePicker("field" + field.Id + "_" + field.Schema.Id, "")
                    // fecha con hora
                    : helper.DateTimePicker("field" + field.Id + "_" + field.Schema.Id, "");

                return MvcHtmlString.Create(htmlResult.ToHtmlString());
            }
            else
            {
                // fecha sin hora
                var htmlResult = helper.DatePicker("field" + field.Id + "_" + field.Schema.Id, "");
                return MvcHtmlString.Create(htmlResult.ToHtmlString());
            }
        }

        #endregion

        public override IDictionary<string, string> ValidateDefinition()
        {
            var result = new Dictionary<string, string>();

            if (!IsQuantifyDateTime() && !string.IsNullOrEmpty(DefaultValue))
            {
                try
                {
                    Convert.ToDateTime(DefaultValue);
                }
                catch (FormatException)
                {
                    result.Add("DefaultValue", "La definición de la fecha es incorrecta.");
                }
            }

            return result;
        }
        public override string ValidateValue(string attemptedValue)
        {
            if (Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "El campo es obligatorio";
            }

            DateTime dateTimeValue = DateTime.MinValue;

            if (!string.IsNullOrEmpty(attemptedValue))
            {
                try
                {
                    dateTimeValue = Convert.ToDateTime(attemptedValue);
                }
                catch (FormatException)
                {
                    return "La definición de la fecha es incorrecta.";
                }
            }
            return string.Empty;
        }
        public override string ValidateValue(string attemptedValue, StaticContent content)
        {
            if (string.IsNullOrEmpty(attemptedValue))
            {
                return Compulsory ? "El campo es obligatorio" : string.Empty;
            }

            DateTime dateTimeValue = DateTime.MinValue;

            if (!string.IsNullOrEmpty(attemptedValue))
            {
                try
                {
                    dateTimeValue = Convert.ToDateTime(attemptedValue);
                }
                catch (FormatException)
                {
                    return "La definición de la fecha es incorrecta.";
                }
            }

            var result = string.Empty;
            var date = DateTime.Now;

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            content = contentService.GetContentByCode(content.Code);
            if(content != null)
            {
                var field = content.GetFieldValue(this.Code);
                date = content.DateCreated;
            }

            if (IsActiveLimitedUp())
            {
                var metadataCode = GetMetadataCodeLimitedUp();
                if (!string.IsNullOrEmpty(metadataCode))
                {
                    //esto me toca hablarlo con noly
                }
                else
                {                    
                    var compare = date.ToLocalTime().AddDays(GetDayLimitedUp()).AddMonths(GetMonthLimitedUp()).AddYears(GetYearLimitedUp());
                    if (dateTimeValue.Date > compare.Date)
                    {
                        result = $"La fecha debe ser inferior a {compare.Date.ToShortDateString()}";
                    }
                }
            }
            if (IsActiveLimitedDown())
            {
                var metadataCode = GetMetadataCodeLimitedDown();
                if (!string.IsNullOrEmpty(metadataCode))
                {
                    //esto me toca hablarlo con noly
                }
                else
                {
                    var compare = date.ToLocalTime().AddDays(-GetDayLimitedDown()).AddMonths(-GetMonthLimitedDown()).AddYears(-GetYearLimitedDown());
                    if (dateTimeValue.Date < compare.Date)
                    {
                        result = string.IsNullOrEmpty(result) ? $"La fecha debe ser superior a {compare.Date.ToShortDateString()}" : result + $" e superior a {compare.Date.ToShortDateString()}";
                    }
                }
            }

            return result;
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            var timeFormats = GetFormatDateAndHour().Split(new[] { "||" }, StringSplitOptions.None);

            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            var dateTime = ParseValueToDateTime(value, MaxValue, content != null ? content.DateCreated : DateTime.MinValue);

            if (dateTime == DateTime.MinValue)
                dateTime = DateTime.Now;

            var timeResult = FormatTime(dateTime, timeFormats[DateFormatIndex], timeFormats[HourFormatIndex]);
            return timeResult;
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent content)
        {
            var timeFormats = GetFormatDateAndHour().Split(new[] { "||" }, StringSplitOptions.None);
            
            if (string.IsNullOrWhiteSpace(value))
                return MvcHtmlString.Empty;
            
            var dateTime = ParseValueToDateTime(value, MaxValue, content != null ? content.DateCreated : DateTime.MinValue);
            
            if (dateTime == DateTime.MinValue)
                dateTime = DateTime.Now;

            var timeResult = FormatTime(dateTime, timeFormats[DateFormatIndex], timeFormats[HourFormatIndex]);
            return MvcHtmlString.Create(timeResult);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            var config = MaxValue.Split(new[] { "||" }, StringSplitOptions.None);
            var timeFormats = GetFormatDateAndHour().Split(new[] { "||" }, StringSplitOptions.None);
            
            if (fieldValue == null || /* Si fieldValue es null*/
                string.IsNullOrEmpty(fieldValue.Value) || /* El valor del fieldValue es null*/
                (content != null && content.DateCreated == DateTime.MinValue && config[0] == "false" && string.IsNullOrEmpty(fieldValue.Value))) /* Si es nuevo y no tiene valor por defecto */
                return GetEmptyDatePicker(timeFormats, field, helper);
            
            var dateTime = ParseValueToDateTime(fieldValue.Value, MaxValue, content.DateCreated);

            if (dateTime == DateTime.MinValue)
                dateTime = DateTime.Now;

            if (timeFormats.Length > 1)
            {
                var htmlResult = timeFormats[HourFormatIndex] == "without"
                                    // fecha sin hora
                                        ? helper.DatePicker("field" + field.Id + "_" + field.Schema.Id, (object) string.Format("{0:d}", dateTime.ToString("dd/MM/yyyy HH:mm")))
                                    // fecha con hora
                                        : helper.DateTimePicker("field" + field.Id + "_" + field.Schema.Id, dateTime.ToString("dd/MM/yyyy HH:mm"));

                return MvcHtmlString.Create(htmlResult.ToHtmlString());
            }
            else
            {
                // fecha sin hora
                var htmlResult = helper.DatePicker("field" + field.Id + "_" + field.Schema.Id, (object) string.Format("{0:d}", dateTime.ToString("dd/MM/yyyy HH:mm")));
                return MvcHtmlString.Create(htmlResult.ToHtmlString());
            }
        }

        public override MvcHtmlString DrawSearchHtml(HtmlHelper helper, Field field, Core.Search.MetadataCriteriaPair criteria, string name)
        {
            var sb = new StringBuilder();

            if (criteria.SelectedOperator != OperatorSearchType.Relative)
            {
                DateTime initDate;
                var initDateTime = DateTime.TryParse(criteria.Value, out initDate) ? initDate : DateTime.Now.AddMonths(-1);
                var initName = "value_" + criteria.Order + "_" + name;

                sb.Append(GetDateTimePicker(helper, initName, initDateTime));

                if (criteria.SelectedOperator == OperatorSearchType.Between)
                {
                    sb.Append(helper.Resource("Core, To"));

                    DateTime endate;
                    var endDateTime = DateTime.TryParse(criteria.ValueTo, out endate) ? endate : DateTime.Now;
                    var endName = string.Format("value_{1}_{0}_to", name, criteria.Order);

                    sb.Append(GetDateTimePicker(helper,endName,endDateTime));
                }
            }
            else
            {
                sb.Append(helper.DropDownList("operator_relative_" + criteria.Order + "_" + name, 
                    new SelectList(criteria.RelativeOperators ??
                    new Dictionary<OperatorRelativeSearchType, string>(), "Key", "Value", criteria.SelectedRelativeOperator), new { Class = "updateInput" }));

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

        private MvcHtmlString GetDateTimePicker(HtmlHelper helper, string name, DateTime datetime)
        {
            var timeFormats = GetFormatDateAndHour().Split(new[] { "||" }, StringSplitOptions.None);
            if (timeFormats.Length > 1)
            {
                return timeFormats[HourFormatIndex] == "without"
                                        // fecha sin hora
                                        ? helper.DatePicker(name, (object)string.Format("{0:d}", datetime))
                                        // fecha con hora
                                        : helper.DateTimePicker(name,datetime);

            }
            else
            {
                // fecha sin hora
                return helper.DatePicker(name, (object)string.Format("{0:d}",datetime));
            }
        }

        public virtual string GetFormatDateAndHour()
        {
            var result = this.MinValue;
            if (result.Contains(","))
            {
                result = result.Split(',')[0];
            }

            return result;
        }

        public virtual bool IsActiveLimitedUp()
        {
            return GatValueFromIndex("up",0).ToLower() == "true";
        }

        public virtual bool IsActiveLimitedDown()
        {
            return GatValueFromIndex("down",0).ToLower() == "true";
        }
        public virtual string GetMetadataCodeLimitedDown()
        {
            return GatValueFromIndex("down",1);
        }
        public virtual string GetMetadataCodeLimitedUp()
        {
            return GatValueFromIndex("up",1);
        }

        public virtual int GetDayLimitedUp()
        {
            int.TryParse(GatValueFromIndex("up", 2), out var result);
            return result;
        }
        public virtual int GetDayLimitedDown()
        {
            int.TryParse(GatValueFromIndex("down", 2), out var result);
            return result;
        }
        public virtual int GetMonthLimitedUp()
        {
            int.TryParse(GatValueFromIndex("up", 3), out var result);
            return result;
        }
        public virtual int GetMonthLimitedDown()
        {
            int.TryParse(GatValueFromIndex("down", 3), out var result);
            return result;
        }
        public virtual int GetYearLimitedUp()
        {
            int.TryParse(GatValueFromIndex("up", 4), out var result);
            return result;
        }
        public virtual int GetYearLimitedDown()
        {
            int.TryParse(GatValueFromIndex("down", 4), out var result);
            return result;
        }
        private string GatValueFromIndex(string upOrDown,int index)
        {
            var result = string.Empty;
            if (this.MinValue.Contains(",") && !string.IsNullOrEmpty(upOrDown))
            {
                var array = this.MinValue.Split(',');
                //index 1 limited UP and 2 Down
                var i = upOrDown.ToLower() == "up" ? 1 : 2;
                if (array[i].Contains("||"))
                {
                    var split = array[i].Split(new[] { "||" }, StringSplitOptions.None);
                    result = split[index];
                }
            }
            return result;
        }
    }

    public class AdvancedDateFieldMap : SubclassMap<AdvancedDateField>
    {
        public AdvancedDateFieldMap()
        {
            DiscriminatorValue("AdvancedDate");
        }
    }
}
