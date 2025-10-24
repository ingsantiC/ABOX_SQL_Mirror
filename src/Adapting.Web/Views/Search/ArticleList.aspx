<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.SearchResultsModel<Adapting.News.Domain.Article, Guid>>" %>

<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
<div class="destacadodocument">
    <div class="vermasacciones">
        <% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
           {%>
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "Article", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
        <%} %>
    </div>
    <h2>
        <%= Html.Resource("News, Articles")%></h2>
    <br />
    <%= Html.Resource("Core, Found") %>
    <strong>
        <%= this.Model.PagedItems.TotalItems %></strong>
    <%= Html.Resource("News, Articles")%>
    (<%= Model.Time %>s)
    <% if (Model.PagedItems.TotalItems > (Model.Page - 1) * Model.PagedItems.PageSize)
       {%>
   <%if (!Model.AllModuleResult)
    { %> 
            <%=Html.ExtendedPager(Model.PagedItems, true, false)%>
    <%} else {%>
           <div class="pagination">
                <%=Html.SimplePager(Model.PagedItems, Html.Resource("News, Articles"))%>
           </div>
      <%}%>
  <div id="Resultadosbusqueda">
    <ol>
        <%
           foreach (var article in this.Model.PagedItems)
            { %>
        <li>
            <%= Html.ActionLink(article.Title.SingleString, "Show", "Articles", new { Id = article.Id, area = "News" }, null)%>
            (<%= article.Code %>) 
            
            <span style="margin-left: 5px; margin-top: 1px;">
                <%= Html.ActionLink(article.Category.Name, "Show", "Categories", new { Id = article.Category.Id, area = "News" }, new { style = "font-weight: normal;" })%>
            </span>
            
            <br/>
            <%= article.Summary.SingleString %> 
        </li>
        <%
           } %>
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
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "Article", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
    </div>
    <%} %>
</div>
