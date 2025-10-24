<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Models" %>

<%@ Page Title="" Language="C#" Inherits="System.Web.Mvc.ViewPage<SearchResultsModel<UserGroup, Guid>>" %>
<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>

<div class="destacadodocument">
    <div class="vermasacciones">
       <% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
       {%>
            <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "UserGroup", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
      <%} %>
    </div>
    <h2>
        <%= Html.Resource("Core, UserGroup")%></h2>
    <br />
    <%= Html.Resource("Core, Found") %>
    <strong>
        <%= this.Model.PagedItems.TotalItems %></strong>
    <%= Html.Resource("Core, UserGroup")%>
    (<%= Model.Time %>s)
    <% if (Model.PagedItems.TotalItems > (Model.Page - 1) * Model.PagedItems.PageSize)
       {%>
   <%if (!Model.AllModuleResult)
    { %> 
            <%=Html.ExtendedPager(Model.PagedItems, true, false)%>
    <%} else {%>
           <div class="pagination">
                <%=Html.SimplePager(Model.PagedItems, Html.Resource("Core, UserGroup"))%>
           </div>
      <%}%>
   <div id="Resultadosbusqueda">
    <ol>
        <%
            foreach (var usergroup in Model.PagedItems)
            { %>
        <li>
            <%= Html.ActionLink(usergroup.Name, "Show", "UserGroups", new { Id = usergroup.Id, area="Network" }, null)%>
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
            <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "UserGroup", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
    </div>
    <%} %>
</div>