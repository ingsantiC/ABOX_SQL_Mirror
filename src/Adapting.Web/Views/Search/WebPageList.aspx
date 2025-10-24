<%@ Page Title="" Language="C#" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.SearchResultsModel<Adapting.News.Domain.WebPage, Guid>>" %>

<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
<div class="destacadodocument">
    <div class="vermasacciones">
        <% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
           {%>
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "WebPage", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
        <%} %>
    </div>
    <h2>
        <%= Html.Resource("Core, WebPages")%></h2>
    <br />
    <%= Html.Resource("Core, Found") %>
    <strong>
        <%= this.Model.PagedItems.TotalItems %></strong>
    <%= Html.Resource("Core, WebPages")%>
    (<%= Model.Time %>s)
    <% if (Model.PagedItems.TotalItems > (Model.Page - 1) * Model.PagedItems.PageSize)
       {%>
    <%if (!Model.AllModuleResult)
      { %>
    <%=Html.ExtendedPager(Model.PagedItems, true, false)%>
    <%}
      else
      {%>
    <div class="pagination">
        <%=Html.SimplePager(Model.PagedItems, Html.Resource("Core, WebPages"))%>
    </div>
    <%}%>
    <div id="Resultadosbusqueda">
        <ol>
            <%
           foreach (var webPage in this.Model.PagedItems)
           { %>
            <li>
                <%= Html.ActionLink(webPage.Title.SingleString, "Show", "WebPages", new { Id = webPage.Id, area = "News" }, null)%>
                (<%= webPage.Code%>) 
            </li>
         <% } %>
        </ol>
    </div>
    <%if (!Model.AllModuleResult)
      { %>
    <%=Html.ExtendedPager(Model.PagedItems, false, false)%>
    <%}%>
    <%}%>
    <% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
       {%>
    <%--<div class="pagination">--%>
    <div class="vermasacciones">
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "WebPage", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
    </div>
    <%} %>
</div>
