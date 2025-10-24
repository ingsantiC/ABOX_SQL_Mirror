using Adapting.Core.Web.Settings;

namespace Adapting.Document.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Application;
    using Core.Membership;
    using Core.Metadata;
    using Core.Tasks;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;
    using MvcContrib.UI.Html;
    using Network.Web.Helpers;

    public static class WorkflowHelpers
    {

        public static MvcHtmlString StateBoxes(this HtmlHelper helper, UrlHelper urlHelper, IList<WorkflowLog> workflowLogs, IList<RelatedAction> availableWorkflowActions)
        {
            return StateBoxes(helper, urlHelper, workflowLogs, availableWorkflowActions, false, false);
        }

        /// <summary>
        /// Pinta las cajas de estados por las que ha pasado un elemento
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="urlHelper"></param>
        /// <param name="workflowLogs"></param>
        /// <param name="availableWorkflowActions"></param>  
        /// <param name="closed">Indica si la carpeta del documento esta cerrada</param>      
        /// <param name="isDraft">Indica si el docuemnto es un borrador</param>
        /// <returns></returns>
        public static MvcHtmlString StateBoxes(this HtmlHelper helper, UrlHelper urlHelper, IList<WorkflowLog> workflowLogs, IList<RelatedAction> availableWorkflowActions, bool closed, bool isDraft)
        {
            var sb = new StringBuilder();

            if (workflowLogs != null)
            {
                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                sb.Append("<table><tr><td>");

                var count = 1;
                foreach (var workflowLog in workflowLogs)
                {
                    var user = userService.GetUser(workflowLog.UserName);

                    if (count < workflowLogs.Count)
                    {

                        sb.Append(HeaderBox(helper, workflowLog, 3, true, user));

                        sb.Append("</ul></div>");

                        sb.Append("<br/><br/><span title=\"" + workflowLogs[count].TransitionName + "\" class=\"workflowpaso\">" + helper.Resource("Workflow, " + workflowLogs[count].TransitionName).SanitizeWorkflow() + " &raquo;</span>");
                        
                        count++;

                        continue;
                    }

                    // Pintamos la caja con el estado actual (Estado, fecha y siguientes acciones)
                    sb.Append(HeaderBox(helper, workflowLog, 3, true, user));

                    foreach (var action in availableWorkflowActions)
                    {
                       sb.Append(helper.RelatedActionIcon(urlHelper, action, !closed));
                    }

                    sb.Append("</ul></div>");
                }

                sb.Append("</td></tr></table>");
            }

            return new MvcHtmlString(sb.ToString());
        }

        /// <summary>
        /// Pinta la parte superior de la caja de estado (nombre + fecha)
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="workflowLog"></param>
        /// <param name="classStyle">Posibles valores: 1, 2 o 3. Cada uno es un tono más oscuro</param>
        /// <param name="showTask">Indica si hay que mostrar información de la tarea en el caso de que tenga</param>
        /// <returns></returns>
        private static string HeaderBox(HtmlHelper helper, WorkflowLog workflowLog, int classStyle, bool showTask, User user)
        {            
            var sb = new StringBuilder();

            sb.AppendFormat("<div class=\"columnaworkflowestados columnaworkflowestado{0}\">", classStyle);

            sb.Append("<span>");

            sb.Append(helper.Resource("Workflow, " + workflowLog.CurrentState).SanitizeWorkflow());

            if (showTask)
            {
                var taskService = ServiceLocator.Current.GetInstance<ITaskService>();

                IQueryable<Task> tasks = null;

                if (taskService != null)
                {
                    tasks = taskService.FindAllTasks().Where(x => x.SourceId == workflowLog.TargetId && x.SourceState == workflowLog.CurrentState);
                }

                if (tasks != null)
                {
                    foreach (var task in tasks)
                    {
                        var taskImageName = "tasksOwn"; // Icono azul para tarea resuelta
                        var taskImageAlt = helper.Resource("Workflow, Resolved");
                        if (!task.IsCompleted)
                        {
                            taskImageName = "tasks"; // Icono rojo para tarea pendiente
                            taskImageAlt = helper.Resource("Workflow, Pending");
                        }
                        taskImageAlt = string.Format("{0} ({1})", task.Name.SingleString, taskImageAlt);
                        sb.Append(helper.ImageActionLink(string.Format("~/Content/Images/{0}.png", taskImageName), taskImageAlt, "Show", "Tasks", new { area = "Network", id = task.Id }));
                    }                    
                }
            }

            sb.Append("</span>");

            sb.Append("<ul><li><span class=\"workflowfecha\">");

            sb.Append(helper.ParseDate(workflowLog.DateState.ToLocalTime()));

            sb.Append("</span></li>");

            var fullName = user != null ? user.FullName : workflowLog.UserName;

            sb.Append("<li><span class=\"workflowfecha\">" + fullName + "</span></li>");

            return sb.ToString();
        }

        /// <summary>
        /// Pinta el histórico de estados en tablas
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="workflowLogs"></param>
        /// <returns></returns>
        public static MvcHtmlString StateLogs(this HtmlHelper helper, IList<WorkflowLog> workflowLogs)
        {
            var sb = new StringBuilder();

            if (workflowLogs != null)
            {                
                foreach (var log in workflowLogs)
                {
                    if (!string.IsNullOrEmpty(log.PreviousState))
                    {
                        sb.Append("<table class=\"grid\">");

                        var title = helper.Resource("Document, FromStateToState",
                                                    helper.Resource("Workflow, " + log.PreviousState).SanitizeWorkflow(),
                                                    helper.Resource("Workflow ," + log.CurrentState).SanitizeWorkflow());

                        sb.Append("<caption>" + title + "<a id=\"cap-" + log.Id + "\" href=\"javascript:DisplaySchema('" +
                                  log.Id + "');\" class=\"desplegado\"></a></caption>");

                        sb.Append("<tr><td>");

                        sb.Append("<table id=\"sec-table-" + log.Id + "\" class=\"schema_table visible_schema_table\">");

                        sb.AppendFormat("<tr><td class=\"tcolumna1\" style=\"width: 100px;\">{0}:</td>",
                                        helper.Resource("Workflow, Transition"));
                        sb.AppendFormat("<td class=\"tcolumna2\">{0}</td></tr>", helper.Resource("Workflow, " + log.TransitionName).SanitizeWorkflow());

                        sb.AppendFormat("<tr><td class=\"tcolumna1\" style=\"width: 100px;\">{0}:</td>",
                                        helper.Resource("Document, ModifiedBy"));
                        sb.AppendFormat("<td class=\"tcolumna2\">{0}</td></tr>", log.UserName);

                        sb.AppendFormat("<tr><td class=\"tcolumna1\">{0}:</td>", helper.Resource("Core, Date"));
                        sb.AppendFormat("<td class=\"tcolumna2\">{0}</td></tr>",
                                        helper.ParseDate(log.DateState.ToLocalTime()));

                        sb.AppendFormat("<tr><td class=\"tcolumna1\">{0}:</td>", helper.Resource("Core, Comments"));
                        sb.AppendFormat("<td class=\"tcolumna2\">{0}</td></tr>", HttpUtility.HtmlDecode(log.Comments.SingleString));

                        var taskService = ServiceLocator.Current.GetInstance<ITaskService>();

                        Task task = null;

                        if (taskService != null)
                        {
                            task = taskService.FindAllTasks().FirstOrDefault(x => x.SourceId == log.TargetId && x.TransitionName == log.TransitionName);
                        }

                        if (task != null)
                        {
                            sb.AppendFormat("<tr><td class=\"tcolumna1\">{0}:</td>", helper.Resource("Core, Task"));

                            var taskState = task.IsCompleted ? string.Format("{0}: {1}", helper.Resource("Core, Resolved"), task.CompletedTime.HasValue ? task.CompletedTime.Value.ToLocalTime().ToString() : string.Empty) : helper.Resource("Workflow, Pending");

                            sb.AppendFormat("<td class=\"tcolumna2\">{0} ({1})</td></tr>", task.Name.SingleString, taskState);
                        }

                        sb.Append("</table>");

                        sb.Append("</td></tr></table><br />");
                    }
                }
            }

            return new MvcHtmlString(sb.ToString());
        }

        private static string RelatedActionIcon(this HtmlHelper helper, UrlHelper urlHelper, RelatedAction action, bool hasLink)
        {
            var sb = new StringBuilder();

            sb.AppendFormat("<li class=\"{0}\">", hasLink ? action.CssClass : "nolink");

            if (hasLink)
            {
                sb.AppendFormat("<a href=\"{0}{1}\" {2}>",
                                urlHelper.Action(action.Action, action.Controller), action.Parameters,
                                action.LinkAttributes);
            }

            if (!string.IsNullOrEmpty(action.IconPath))
            {
                sb.AppendFormat(
                    "<span style=\"background-image: url({0});\" class=\"Caccionesico\"> </span>",
                    string.Format(helper.ResolveUrl("~/Content/Images/Workflow/{0}"), action.IconPath));
            }
            else
            {
                if (!string.IsNullOrEmpty(action.IconName))
                {
                    sb.AppendFormat(
                        "<span style=\"background-image: url({0});\" class=\"Caccionesico\"> </span>",
                        string.Format(helper.ResolveUrl("~/Content/Images/{0}.png"), action.IconName));
                }
            }

            sb.AppendFormat(hasLink ? "{0}</a></li>" : "{0}</li>",
                            helper.Resource(action.ActionName,
                                            helper.Resource(action.EntityName).ToLower()));

            return sb.ToString();
        }

        private static string GetPath()
        {
            var uri = HttpContext.Current.Request.Url;
            var url = uri.AbsoluteUri;

            string protocol = url.Split('/')[0];
            string host = url.Split('/')[2];
            string path = url.Split('/')[3];

            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? "/" : string.Format("/{0}/", path);

            return string.Format("{0}//{1}{2}", protocol, host, showPath);
        }

        public static MvcHtmlString GetWorkflowEntityTypes(this HtmlHelper helper, IList<EntityTypeBase> entityTypes, string entityName)
        {
            string path = GetPath();
            StringBuilder stringBuilder = new StringBuilder();

            for (int index = 0; index < entityTypes.Count; index++)
            {
                var entityTypeBase = entityTypes[index];

                switch (entityName.ToLower())
                {
                    case "document":
                        
                        if(index != entityTypes.Count() - 1)
                        {
                            stringBuilder.Append("<a href=\"" + path + "Document/DocumentTypes/Show/" + entityTypeBase.Id + "\">" + entityTypeBase.Code + "</a>, ");
                        }
                        else
                        {
                            stringBuilder.Append("<a href=\"" + path + "Document/DocumentTypes/Show/" + entityTypeBase.Id + "\">" + entityTypeBase.Code + "</a>");
                        }
                        
                        break;

                    case "casefolder":

                        if (index != entityTypes.Count() - 1)
                        {
                            stringBuilder.Append("<a href=\"" + path + "Document/CaseFolderTypes/Show/" + entityTypeBase.Id + "\">" + entityTypeBase.Code + "</a>, ");
                        }
                        else
                        {
                            stringBuilder.Append("<a href=\"" + path + "Document/CaseFolderTypes/Show/" + entityTypeBase.Id + "\">" + entityTypeBase.Code + "</a>");
                        }

                        break;

                    case "service":

                        if (index != entityTypes.Count() - 1)
                        {
                            stringBuilder.Append("<a href=\"" + path + "Archivo/ServiceTypes/Show/" + entityTypeBase.Id + "\">" + entityTypeBase.Code + "</a>, ");
                        }
                        else
                        {
                            stringBuilder.Append("<a href=\"" + path + "Archivo/ServiceTypes/Show/" + entityTypeBase.Id + "\">" + entityTypeBase.Code + "</a>");
                        }

                        break;
                }
            }

            return new MvcHtmlString(stringBuilder.ToString());
        }
    }
}