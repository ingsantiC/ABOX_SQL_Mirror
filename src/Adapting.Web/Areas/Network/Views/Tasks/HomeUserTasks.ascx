<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.Tasks.TasksListViewModel>" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>

<%
    Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
           .Columns(column =>
                        {
                            column.For(p => Html.Image("~/Content/Images/Tasks.png")).HeaderAttributes(new Hash(style => "width:3%")).Encode(false).Named("");
                            column.For(p => p.Name).Named(Html.Resource("Core, Name")).Encode(false);
                            column.For(p => Html.Resource("Core, " + p.Priority + "Priority")).Named(Html.Resource("Core, Priority"));
                            //column.For(p => Html.Resource("Core, " + p.State)).Named(Html.Resource("Core, TaskState"));
                            column.For(p => !string.IsNullOrEmpty(p.SourceCode) ? Html.ActionLink(p.SourceCode, "Show", p.SourceController, new { Id = p.SourceId, area = "Document" }, null) : MvcHtmlString.Create(Html.Resource("Core, Unassigned"))).Encode(false).Named(Html.Resource("Core, Source"));
                            column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.Resource("Core, DateCreated"));                            
                            column.For(p => p.ExpirationDate.HasValue ? Html.ParseDate(p.ExpirationDate.Value.ToLocalTime()) : Html.Resource("Core, Never")).Named(Html.Resource("Core, TaskExpirationDate"));
                            //column.For(p => p.Progress).Named(Html.Resource("Core, TaskProgress")).Encode(false);
                            column.For(p => p.ExpirationDate > DateTime.Now.AddDays(3) ? Html.Image("~/Content/Images/alarms.png", Html.Resource("Core, TaskExpirationAlarm", p.ExpirationDate.Value.ToLocalTime())).ToString() : string.Empty).Named(string.Empty).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                        })           
           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoTasks")))
           .Render(); %>
<br />