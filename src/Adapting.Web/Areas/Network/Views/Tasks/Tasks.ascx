<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.Tasks.TasksListViewModel>" %>
<%@ Import Namespace="Adapting.Core.Tasks"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>

<%
    Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
           .Columns(column =>
                        {
                            column.For(p => Html.Image("~/Content/Images/Tasks.png")).HeaderAttributes(new Hash(style => "width:3%")).Encode(false).Named("");
                            column.For(p => Html.ActionLink(p.Name.SingleString, "Show", "Tasks", new { area = "Network", Id = p.Id }, null)).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name")).Encode(false);
                            column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                            column.For(p => p.ExpirationDate.HasValue ? Html.ParseDate(p.ExpirationDate.Value.ToLocalTime()) : Html.Resource("Core, Never")).Named(Html.OrderbyLink(Html.Resource("Core, ExpirationDate"), "ExpirationDate"));
                            column.For(p => Html.Image("~/Content/Images/alarms.png", Html.Resource("Core, TaskExpirationAlarm", p.ExpirationDate.Value.ToLocalTime())).ToString()).Named(string.Empty).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(p => p.ExpirationDate.HasValue && p.AlarmDate <= DateTime.Now && p.AlarmDate <= p.ExpirationDate);
                            column.For(p => !string.IsNullOrEmpty(p.SourceCode) && !string.IsNullOrEmpty(p.SourceName)
                                   ? Html.ImageActionLink(Url.Content("~/Content/images/documentlink.png"), "link text", "Show", p.SourceController, string.Format("{0} ({1})", p.SourceName, p.SourceCode), new { Id = p.SourceCode, area = "Document" }, null)
                                   : MvcHtmlString.Create(Html.Resource("Core, Unassigned"))).Encode(false).Named(Html.Resource("Core, Source"));
                        })
           .RenderUsing(new TasksTableGridRenderer<Task>(Html, Model.Title, new { filterString = this.ViewContext.HttpContext.User.Identity.Name }))
           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoTasks")))
           .Render(); %>
<br />