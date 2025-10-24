<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Web.Models" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" Inherits="System.Web.Mvc.ViewPage<SearchResultsModel<Adapting.Core.Membership.BaseContact, Guid>>" %>

<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
<div class="destacadodocument">
    <div class="vermasacciones">
        <!--<% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
           {%>
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "User", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
        <%} %>-->
    </div>

    <h2><%= Html.Resource("Core, ContactDataBaseLink")%></h2>

    <br />

    <%= Html.Resource("Core, Found") %>

    <strong><%= this.Model.PagedItems.TotalItems %></strong>

    <%= Html.Resource("Core, ContactDataBaseLink")%>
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
                        <%=Html.SimplePager(Model.PagedItems, Html.Resource("Core, ContactDataBaseLink"))%>
                    </div>
            <%}%>

            <div id="Resultadosbusqueda">
                <ol>
                    <%  var y = Model.PagedItems.GetType().GetProperty("Query").GetValue(Model.PagedItems, null);
                        var l = y as IEnumerable<BaseContact>;
                        foreach (var contact in l.ToList())
                        { %>
                                <li>
                                    <%= Html.ActionLink(contact.Name, "Show", contact.GetType().Name , new { Id = contact.Id, area=contact.GetType().Name}, null) %>
                                    (<%= contact.Code.ToString() %>)
                            
                                    <br />

                                    <p> <%= contact.Email.ToString() %></p>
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
    
    <%} %>
</div>
