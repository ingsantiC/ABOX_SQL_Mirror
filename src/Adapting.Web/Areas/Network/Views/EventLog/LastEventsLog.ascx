<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.Portal.EventLogListViewModel>" %>
<%@ Import Namespace="Adapting.Network.Helpers"%>
<%@ Import Namespace="Adapting.Core.Application"%>

<%
    
    Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
           .Columns(column =>
                        {                            
                            column.For(p => "<strong>" + Html.ActionLink(Html.Resource("Core, " + p.Action.ToString()), "Show", "EventLog", new { Id = p.Id }, null) + "</strong>").Encode(false);
                            column.For(p => Html.GetTargetName(p));
                            column.For(p => Html.GetEventLogLink(p)).Encode(false);
                            column.For(p => p.UserName == "Web service" ? p.UserName : Html.ActionLink(p.UserName, "Show", "Users", new { Id = p.UserName }, null).ToHtmlString()).Encode(false);
                            column.For(p => Html.ParseDate(p.Date.ToLocalTime())).Encode(false);
                        })
           .RenderUsing(new EventsTableGridRenderer<EventLog>(Html, Model.Title,new {}))
           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>",Html.Resource("Core, NoRegistredActions")))
           .Render(); %>
<br />
