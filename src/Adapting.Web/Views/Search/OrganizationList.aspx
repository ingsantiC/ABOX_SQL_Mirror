<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Models" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<SearchResultsModel<Organization, Guid>>" %>

   
<div class="destacadodocument">
    <div class="vermasacciones">
       <% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
       {%>
            <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "Organization", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
      <%} %>
    </div>
    <h2>
        <%= Html.Resource("Core, Organizations")%></h2>
    <br />
    <%= Html.Resource("Core, Found") %>
    <strong>
        <%= this.Model.PagedItems.TotalItems %></strong>
    <%= Html.Resource("Core, Organizations")%>
    (<%= Model.Time %>s)
    <% if (Model.PagedItems.TotalItems > (Model.Page - 1) * Model.PagedItems.PageSize)
       {%>
   <%if (!Model.AllModuleResult)
    { %> 
            <%=Html.ExtendedPager(Model.PagedItems, true, false)%>
    <%} else {%>
           <div class="pagination">
                <%=Html.SimplePager(Model.PagedItems, Html.Resource("Core, Organizations"))%>
           </div>
      <%}%>
   <div id="Resultadosbusqueda">
        <ol>
            <%
                foreach (var organization in Model.PagedItems)
                { %>
            <li>
                <%= Html.ActionLink(organization.Name, "Show", "Organizations", new { Id = organization.Id , area="Network"}, null)%>
                <br />
                <p>
                    <%= organization.Description%></p>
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
            <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "Organization", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
    </div>
    <%} %>
</div>
