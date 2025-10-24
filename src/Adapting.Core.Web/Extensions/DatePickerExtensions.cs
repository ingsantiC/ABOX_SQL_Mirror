namespace Adapting.Core.Web.Extensions
{
    using System;
    using System.Text;
    using System.Threading;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Models;
    using Web.Helpers;

    public static class DatePickerExtensions
    {

        public static MvcHtmlString DatePicker(this HtmlHelper helper, string name)
        {
            return DatePicker(helper, name, null, null);
        }
        public static MvcHtmlString DatePicker(this HtmlHelper helper, string name, string scriptContainerKey)
        {
            return DatePicker(helper, name, null, null, scriptContainerKey);
        }

        public static MvcHtmlString DatePicker(this HtmlHelper helper, string name, object value)
        {
            return DatePicker(helper, name, value, null);
        }

        public static MvcHtmlString DatePicker(this HtmlHelper helper, string name, object value, string scriptContainerKey)
        {
            return DatePicker(helper, name, value, null, scriptContainerKey);
        }

        public static MvcHtmlString DatePicker(this HtmlHelper helper, string name, object value, object htmlAttributes)
        {
            return DatePicker(helper, name, value, htmlAttributes, null);
        }

        public static MvcHtmlString DatePicker(this HtmlHelper helper, string name, object value, object htmlAttributes, string scriptContainerKey)
        {
            var sb = new StringBuilder();

            ScriptContainer scriptContainer = string.IsNullOrEmpty(scriptContainerKey)
                                                  ? new ScriptContainer(helper.ViewContext.HttpContext)
                                                  : new ScriptContainer(helper.ViewContext.HttpContext,
                                                                        scriptContainerKey);



            sb.AppendFormat("$(\"#{0}\").datepicker(", name);

            sb.Append("{ ");

            sb.Append("showOn: 'both',");
            sb.AppendFormat("buttonImage: '{0}Content/Images/calendar.png',", BaseUrlHelper.GetBaseUrl(helper.ViewContext.HttpContext));
            //sb.Append("changeYear: \"true\","); // con esta opción muestra un combo con los años
            sb.Append("buttonImageOnly: true");

            sb.Append(" });");

            scriptContainer.Add(sb.ToString());

            var output = new StringBuilder();

            output.AppendLine(
                helper.AddScript(
                    string.Format(
                        "~/Content/Javascript/ui.datepicker-{0}.js",
                        Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName)).ToString());

            output.AppendLine(helper.TextBox(name, value, htmlAttributes).ToString());

            return MvcHtmlString.Create(output.ToString());
        }

        public static MvcHtmlString DateTimePicker(this HtmlHelper helper, string name, object value, object htmlAttributes)
        {
            var sb = new StringBuilder();
            var output = new StringBuilder();     
            
            var scriptContainer = new ScriptContainer(helper.ViewContext.HttpContext);

            sb.AppendFormat("$(\"#{0}\").datetimepicker(", name);

            sb.Append("{ ");

            sb.Append("showOn: 'both',");
            sb.AppendFormat("buttonImage: '{0}Content/Images/calendar.png',", BaseUrlHelper.GetBaseUrl(helper.ViewContext.HttpContext));
            sb.Append("buttonImageOnly: true,");

            DateTime date;
            if (value!=null && DateTime.TryParse(value.ToString(), out date))
            {
                sb.AppendFormat("hour: '{0}',", date.Hour);
                sb.AppendFormat("minute: '{0}'", date.Minute);
            }

            sb.Append(" });");

            scriptContainer.Add(sb.ToString());

            output.AppendLine(GenerateTimepickerCss(helper));

            output.AppendLine(helper.AddScript("~/Content/Javascript/jquery-timepicker-addon.js").ToString());

            // Localización de la parte de la hora. Localizaciones disponibles en https://github.com/trentrichardson/jQuery-Timepicker-Addon/tree/dev/localization
            output.AppendLine(
                helper.AddScript(
                    string.Format(
                        "~/Content/Javascript/ui.timepicker-{0}.js",
                        Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName)).ToString());

            // Localizción de la parte del calendario (se comparte con DatePicker)
            output.AppendLine(
                helper.AddScript(
                    string.Format(
                        "~/Content/Javascript/ui.datepicker-{0}.js",
                        Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName)).ToString());

            output.AppendLine(helper.TextBox(name, value, htmlAttributes).ToString());
            return MvcHtmlString.Create(output.ToString());
        }

        public static MvcHtmlString TimePicker(this HtmlHelper helper, string name, object value, object htmlAttributes)
        {
            var sb = new StringBuilder();

            ScriptContainer scriptContainer = new ScriptContainer(helper.ViewContext.HttpContext);

            sb.AppendFormat("$(\"#{0}\").timepicker(", name);

            sb.Append("{ ");

            sb.Append("showOn: 'both',");
            sb.AppendFormat("buttonImage: '{0}Content/Images/time.png',", BaseUrlHelper.GetBaseUrl(helper.ViewContext.HttpContext));
            //sb.Append("changeYear: \"true\","); // con esta opción muestra un combo con los años
            sb.Append("buttonImageOnly: true");

            DateTime date;
            if (value != null && DateTime.TryParse(value.ToString(), out date))
            {
                sb.AppendFormat(", hour: '{0}', ", date.Hour);
                sb.AppendFormat("minute: '{0}'", date.Minute);
            }

            sb.Append(" });");

            scriptContainer.Add(sb.ToString());

            var output = new StringBuilder();

            output.AppendLine(GenerateTimepickerCss(helper));

            output.AppendLine(helper.AddScript("~/Content/Javascript/jquery-timepicker-addon.js").ToString());

            output.AppendLine(
                helper.AddScript(
                    string.Format(
                        "~/Content/Javascript/ui.timepicker-{0}.js",
                        Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName)).ToString());

            output.AppendLine(helper.TextBox(name, value, htmlAttributes).ToString());

            return MvcHtmlString.Create(output.ToString());
        }

        private static string GenerateTimepickerCss(HtmlHelper helper)
        {
            var css = string.Empty;
            try
            {
                var urlhelper = new UrlHelper(helper.ViewContext.HttpContext.Request.RequestContext);
                css = "<link href=\"" + urlhelper.Content("~/Content/Css/adapting.ui.timepicker.css") + "\" rel=\"stylesheet\" type=\"text/css\" />";
            }
            catch (Exception)
            {
                //Código para capturar excepción
            }
            return css;
        }

        public static MvcHtmlString DateTimePicker(this HtmlHelper helper, string name)
        {
            return DateTimePicker(helper, name, null, null);
        }

        public static MvcHtmlString DateTimePicker(this HtmlHelper helper, string name, object value)
        {
            return DateTimePicker(helper, name, value, null);
        }

        public static MvcHtmlString TimePicker(this HtmlHelper helper, string name, object value)
        {
            return TimePicker(helper, name, value, null);
        }
    }
}
