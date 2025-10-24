<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.MultipleTransitionModel<WebPage,Guid>>" %>
<%@ Import Namespace="Adapting.News.Domain" %>
<div id="ListContent">
    <%
        if (Model.Items != null)
        {%>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, WebPages"), true, false)%>
    <div class="Caccioneslistado">
        <div class="Caccionesmultiples">
            <%=Html.Button("RunSelectedTransitions", Html.Resource("Workflow, RunSelectedTransitions"), HtmlButtonType.Button, "javascript:ExecuteTransitions('true');")%>
          <%=Html.Button("RunAllTransitions", Html.Resource("Workflow, RunAllTransitions"), HtmlButtonType.Button, "javascript:ExecuteTransitions('false');")%>
        </div>
        <div class="Caccionesindependientes">
        </div>
    </div>
    <%
        Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
           .Columns(column =>
                    {
                        column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                        column.For(p => Html.ActionLink(p.Title.SingleString.Shorten(50), "Show", "WebPages", new { Id = p.Id, area = "News" }, new { })).Encode(false).Named(Html.OrderbyLink<WebPage>(Html.Resource("News, Title"), x => x.Title.SingleString));
                        column.For(p => p.EntityType.Name.SingleString).Named(Html.Resource("Core, Type"));
                        column.For(p => Html.Resource("Workflow, " + p.WorkflowState)).Named(Html.Resource("Core, State"));
                        column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));                        
                    })
           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("News, WebPages").ToLower())))
           .Render();
    %>
    <div class="Caccioneslistado">
        <div class="Caccionesmultiples">
            <%=Html.Button("RunSelectedTransitions", Html.Resource("Workflow, RunSelectedTransitions"), HtmlButtonType.Button, "javascript:ExecuteTransitions('true');")%>
          <%=Html.Button("RunAllTransitions", Html.Resource("Workflow, RunAllTransitions"), HtmlButtonType.Button, "javascript:ExecuteTransitions('false');")%>
        </div>
        <div class="Caccionesindependientes">
        </div>
    </div>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, WebPages"), false, false)%>
    <%} %>
</div>
<br />

