namespace Adapting.Network.Web.Helpers
{
    using System;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Adapting.Core.Application;
    using Common.Providers;
    using Core.Web.Extensions;
    using Parsers;

    public static class EventLogExtensions
    {
        public static string ParseEvent(this HtmlHelper helper, EventLog log)
        {
            return new EventLogParser().Parse(log);
        }

        public static string ParseEventParams(this HtmlHelper helper, EventLog log)
        {
            return new EventLogParser().ParseParams(log);
        }

        public static string GetTargetName(this HtmlHelper helper, EventLog log)
        {
           
           
            try
            {
                var t = Type.GetType(log.Target,true);
                var name = t.Name;

                if(t.BaseType.Name.Contains("Field"))
                {
                    var entity = log.TargetName.Split('|').Length > 2 ? log.TargetName.Split('|')[2] : "";
                    return helper.Resource(log.Module + ", Metadata") + (!entity.IsNullOrEmpty() ? " " + helper.Resource(log.Module +","+ entity) : "");
                }

                return helper.Resource(log.Module+ "," + name);
            }
            catch (Exception)
            {

                return helper.Resource("Core, Unassigned");
            }
        }

        public static MvcHtmlString GetEventLogLink(this HtmlHelper helper, EventLog log)
        {      
            try
            {

                var entity = Type.GetType(log.Target, true);

                var module = (log.Module != null && log.Module.ToLower() == "core") ? "network" : log.Module;

                if (entity.BaseType.Name.Contains("Field"))
                {
                    var arrName = log.TargetName.Split('|');
                    var id = arrName.Length > 1 ? arrName[1] : "";
                    var entityType = entity.Name.Substring(0, entity.Name.LastIndexOf("Field"));
                    return log.Action.ToString() != "Delete" && !id.IsNullOrEmpty() ? MvcHtmlString.Create(helper.ActionLink(arrName[0], "Show", "Fields", new {Id = id }, null) + " ("+ helper.Resource("Core, "+entityType) + ")") : MvcHtmlString.Create(arrName[0]);
                }
                if (entity.Name.Contains("ContentPermission"))
                {
                    var arrName = log.TargetName.Split('|');
                    var id = arrName.Length > 1 ? arrName[1] : "";
                    var controller = arrName.Length > 2 ? arrName[2] : "";
                    return !id.IsNullOrEmpty() && !controller.IsNullOrEmpty() ? helper.ActionLink(arrName[0],
                        controller == "CaseFolder"? "Contents" : "Show", Common.Util.Inflector.Pluralize(controller),
                        new {Id = id, Area = "Document"}, null) : MvcHtmlString.Create(arrName[0]);
                }

                return log.Action.ToString() != "Delete" && log.TargetId != Guid.Empty && !string.IsNullOrEmpty(log.TargetName)
                ? entity.Name.ToLower() != "file" ? helper.ActionLink(log.TargetName, "Show", entity.Name.ToLower() == "workflow" ? entity.Name : Adapting.Common.Util.Inflector.Pluralize(entity.Name),
                                    new { Id = log.TargetId, Area = module }, null) : MvcHtmlString.Create(log.TargetName)
                : MvcHtmlString.Create(log.TargetName);
            }
            catch (Exception)
            {
                return new MvcHtmlString(helper.Resource("Core, Unassigned"));
            }


        }

    }
}
