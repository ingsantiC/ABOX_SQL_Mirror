namespace Adapting.Network.Web.Helpers.Parsers
{
    using System.Text;
    using System.Xml.Linq;
    using Core.Application;
    using Common.Interfaces;
    using Network.Helpers.Parsers;

    public class EventLogParser : IParser<EventLog>
    {
        public string Parse(EventLog data)
        {
            return string.Format("{0} ({1})", new StringParser().Parse(data.TargetName, 135), data.Action);
        }

        public string ParseParams(EventLog data)
        {
            if (data.Parameters == null || string.IsNullOrEmpty(data.Parameters.ToString()))
            {
                return string.Empty;
            }

            var sb = new StringBuilder();

            var p = data.Parameters.ToXml();

            if (p.Elements(XName.Get("data")) != null)
            {
                var items = p.Elements(XName.Get("data")).Elements(XName.Get("item"));

                foreach (var item in items)
                {
                    var fieldId = item.Element(XName.Get("fieldId"));
                    var name = item.Element(XName.Get("name"));
                    var oldValues = item.Element(XName.Get("oldValue"));
                    var newValues = item.Element(XName.Get("value"));
                    var typeField = item.Element(XName.Get("type"));

                    var type = typeField != null ? typeField.Value : string.Empty;

                    if (name != null && !string.IsNullOrEmpty(name.Value) && oldValues != null && newValues != null)
                    {
                        var oldValueParse= name.Value.ToLower() == "code" || name.Value.ToLower() == "parent"  || (name.Value.ToLower().Contains("rawvalue") || (!string.IsNullOrEmpty(data.Description) && data.Description.ToLower().Contains("metadato"))) ? oldValues.Value : new ValueParser().Parse(oldValues.Value);

                        var newValueParse = name.Value.ToLower() == "code" || name.Value.ToLower() == "parent" || (name.Value.ToLower().Contains("rawvalue") || (!string.IsNullOrEmpty(data.Description) && data.Description.ToLower().Contains("metadato"))) ? newValues.Value : new ValueParser().Parse(newValues.Value);

                        var title = string.Format("{0} ({1})", data.TargetName, data.Action);

                        sb.AppendFormat("<a href=\"\" fieldId=\"{1}\" valOld=\"{2}\" valNew=\"{3}\" staticcontentid=\"{4}\" class=\"fieldparam\" title=\"{5}\" typeField=\"{6}\"><strong>{0}</strong>:<br/></a>", name.Value, fieldId != null ? fieldId.Value : "", oldValueParse, newValueParse, data.TargetId, title, type);

                        sb.AppendFormat("<div class='event-content'>{0} &rarr; {1}<br/></div>", oldValueParse, newValueParse);
                    }
                }
            }

            return sb.ToString();
        }

    }
}
