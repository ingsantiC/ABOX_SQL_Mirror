namespace Adapting.Network.Controllers
{
    using System;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using Adapting.Core.Application;
    using Adapting.Core.Web.Extensions;
    using Common.Attributes;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Models.Contents;
    using Models.Membership;
    using MvcContrib.Pagination;
    using NHibernate;

    [Area("Network")]
    [IsProtected]
    [ValidateInput(false)]
    public class NetworkStatsController : Controller
    {
        public IUserService UserService { get; set; }
        public IContentService ContentService { get; set; }
        public IAuditService AuditService { get; set; }

        [RequiresPermission("")]
        public ActionResult HomeStats()
        {
            var model = new NetworkStatsViewModel();

            // Users
            var users = UserService.GetUsers(false).ToList();

            model.Last7DaysUsers = users.Where(x => x.DateCreated > DateTime.Now.AddDays(-7)).Count();

            model.Last30DaysUsers = users.Where(x => x.DateCreated > DateTime.Now.AddDays(-30)).Count();

            model.TotalUsers = users.Count();

            // Roles
            var roles = UserService.FindAllRoles(false);

            model.Last7DaysRoles = roles.Where(x => x.DateCreated > DateTime.Now.AddDays(-7)).Count();
            
            model.Last30DaysRoles = roles.Where(x => x.DateCreated > DateTime.Now.AddDays(-30)).Count();

            model.TotalRoles = roles.Count();

            // Organizations
            var organizations = UserService.FindAllOrganizations();

            model.Last7DaysOrganizations = organizations.Where(x => x.DateCreated > DateTime.Now.AddDays(-7)).Count();

            model.Last30DaysOrganizations = organizations.Where(x => x.DateCreated > DateTime.Now.AddDays(-30)).Count();

            model.TotalOrganizations = organizations.Count();

            return View("HomeStats", model);
        }

        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult ViewStats(string contentId)
        {
            var sb = new StringBuilder();
            IPagination<StaticContentLog> query = null;

            var guidContent = Guid.Parse(contentId);
            IQueryOver<StaticContentLog, StaticContentLog> queryStaticContentLog = ContentService.FindAllContentLogsQO().Where(x => x.StaticContent.Id == guidContent);
            query = queryStaticContentLog.AsPagination(1, queryStaticContentLog.TotalCount());

            #region Construir Tabla

            bool estilo = false;
            sb.Append("<table class=\"grid\">");
            sb.Append("<thead>");
            sb.Append("<tr>");
            sb.Append("<th> " + this.Resource("Core, User") + "</th>");
            sb.Append("<th> " + this.Resource("Core, Date") + "</th>");
            sb.Append("<th> "  + "Ip" + "</th>");
            sb.Append("</tr>");
            sb.Append("</thead>");
            sb.Append("<tbody>");
            foreach (var contentLog in query.Reverse())
            {
                if (estilo)
                {
                    sb.Append("<tr class=\"gridrow_alternate\">");
                    estilo = false;
                }
                else
                {
                    sb.Append("<tr class=\"gridrow\">");
                    estilo = true;
                }

                string userFullName = contentLog.User != null ? contentLog.User.FullName : this.Resource("Core, Anonymous");
                sb.Append("<td> " + userFullName + "</td>");
                sb.Append("<td> " + contentLog.Date.ToLocalTime().ToString() + "</td>");
                sb.Append("<td> " + contentLog.Ip + "</td>");

                sb.Append("</tr>");
            }
            sb.Append("</tbody>");
            sb.Append("</table>");

            #endregion


            return Json(sb.ToString());

        }

        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult TrdVersionViewStats(string contentId)
        {
            if(!Guid.TryParse(contentId, out Guid id))
                return Json("");

            var sb = new StringBuilder();
            IQueryable<TrdVersionLog> elemet = AuditService.GetTrdVersionTimesVisited(id);

            #region Construir Tabla

            bool estilo = false;
            sb.Append("<table class=\"grid\">");
            sb.Append("<thead>");
            sb.Append("<tr>");
            sb.Append("<th> " + this.Resource("Core, User") + "</th>");
            sb.Append("<th> " + this.Resource("Core, Date") + "</th>");
            sb.Append("<th> " + "Ip" + "</th>");
            sb.Append("</tr>");
            sb.Append("</thead>");
            sb.Append("<tbody>");
            foreach (var contentLog in elemet.OrderByDescending(x=> x.Date))
            {
                if (estilo)
                {
                    sb.Append("<tr class=\"gridrow_alternate\">");
                    estilo = false;
                }
                else
                {
                    sb.Append("<tr class=\"gridrow\">");
                    estilo = true;
                }

                string userFullName = contentLog.User != null ? contentLog.User.FullName : this.Resource("Core, Anonymous");
                sb.Append("<td> " + userFullName + "</td>");
                sb.Append("<td> " + contentLog.Date.ToLocalTime().ToString() + "</td>");
                sb.Append("<td> " + contentLog.Ip + "</td>");

                sb.Append("</tr>");
            }
            sb.Append("</tbody>");
            sb.Append("</table>");

            #endregion


            return Json(sb.ToString());

        }
    }
}
