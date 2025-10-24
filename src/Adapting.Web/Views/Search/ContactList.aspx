<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Web.Models" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" Inherits="System.Web.Mvc.ViewPage<SearchResultsModel<Contact, Guid>>" %>

<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
<div class="destacadodocument">
    <div class="vermasacciones">
        <% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
           {%>
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "Contact", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
        <%} %>
    </div>
    <h2>
        <%= Html.Resource("Core, Contacts")%></h2>
    <br />
    <%= Html.Resource("Core, Found") %>
    <strong>
        <%= this.Model.PagedItems.TotalItems %></strong>
    <%= Html.Resource("Core, Contacts")%>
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
        <%=Html.SimplePager(Model.PagedItems, Html.Resource("Core, Contacts"))%>
    </div>
    <%}%>
    <div id="Resultadosbusqueda">
        <ol>
            <%
           foreach (var contact in Model.PagedItems)
           { %>
            <li>
                <%= Html.ActionLink(string.Format("{0} {1}",contact.FirstName,contact.LastName), "Show", "Contact", new { Id = contact.Id, area="Network"}, null) %>
                <br />
                <p>
                    <%= contact.Email%></p>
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
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "Contact", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
    </div>
    <%} %>
</div>
