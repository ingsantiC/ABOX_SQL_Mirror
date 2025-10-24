<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.Portal.EventLogListViewModel>" %>
<%@ Import Namespace="Adapting.Network.Helpers"%>
<%@ Import Namespace="Adapting.Core.Application"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%
    Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
           .Columns(column =>
                        {                            
                            column.For(p => "<strong>" + Html.ActionLink(Html.Resource("Core, " + p.Action.ToString()), "Show", "EventLog", new { Id = p.Id }, null) + "</strong>").Encode(false);
                            column.For(p => Html.GetTargetName(p));
                            column.For(p => Html.GetEventLogLink(p)).Encode(false);
                            column.For(p => p.UserName.ToString()).Encode(false);
                            column.For(p => Html.ParseDate(p.Date.ToLocalTime())).Encode(false);
                        })
           .RenderUsing(new EventsTableGridRenderer<EventLog>(Html, Model.Title, new { filterString = this.ViewContext.HttpContext.User.Identity.Name }))
           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>",Html.Resource("Core, NoRegistredActions")))
           .Render(); %>


<br />