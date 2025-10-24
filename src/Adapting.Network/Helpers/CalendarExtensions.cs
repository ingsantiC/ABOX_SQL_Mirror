namespace Adapting.Network.Web.Helpers
{
    using System.Web.Mvc;
    using System.Text;
    using Core.Web.Helpers;

    public static class CalendarExtensions
    {
        public static string RenderEventsCalendar(this HtmlHelper htmlhelper, string name)
        {
            var sb = new StringBuilder();
            sb.Append("monthEvents = data;");
            sb.AppendFormat("$('#{0}').datepicker({1});",name,"{beforeShowDay: isEventDay, showStatus: true, onSelect: openEventDay, statusForDate: showEvent }");

            string strStript = sb.ToString();
            var sbJson = new StringBuilder();

            string str2 = string.Format("{0}Events/GetEventsCalendar", BaseUrlHelper.GetBaseUrl(htmlhelper.ViewContext.HttpContext));

            sbJson.AppendFormat("$.getJSON('{0}', null, function(data){1});", str2, "{" + strStript + "}");

            string strJson = sbJson.ToString();

            var sbCalendar = new StringBuilder();

            sbCalendar.AppendFormat("<div id='{0}'></div><script type='text/javascript'>{1}</script>", name, strJson);

            return sbCalendar.ToString();      
        }
    }

}