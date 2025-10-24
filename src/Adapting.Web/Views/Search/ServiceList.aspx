<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>


<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Models" %>

<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<SearchResultsModel<Adapting.Archivo.Domain.Service,Guid>>" %>

<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
<%= Html.AddScript(Url.Content("~/Content/Javascript/adapting.common.search.listutils.js"))%>
<div class="destacadodocument serviceSearchResultArea">
    <div class="vermasacciones">
               <%=Html.Hidden("entities", "Service")%>
               <%=Html.Hidden("entityController","Services") %>
               <%=Html.Hidden("entityArea","Archivo") %>
                
        <% var totalPagedItems = Model.PagedItems.Where(x => x.IsArchived == false).Count();
           if (Model.AllModuleResult && totalPagedItems > Model.PageSize)
           {%> 
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { entities = "Service", selectedEntity = "Service", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
        <%} %>

    </div>
    <h2>
        <%= Html.Resource("Archivo, Services")%></h2>
    <br />
     <%= Html.Resource("Core, Found") %>
    <strong>
        <%= totalPagedItems%></strong>
    <%= Html.Resource("Archivo, Services")%>
    (<%= Model.Time %>s)
   <% if (Model.PagedItems.TotalItems > (Model.Page - 1) * Model.PagedItems.PageSize)
       {%>
    <%
           if (!Model.AllModuleResult)
           {%>
    <%=Html.ExtendedPager(Model.PagedItems, true, false)%>
    <%}
           else
           {%>
    <div class="pagination">
        <%=Html.SimplePager(Model.PagedItems, Html.Resource("Archivo, Services"))%>
    </div>
    <%}%>
    <div id="Resultadosbusqueda">
        <ol>
            <%
           foreach (var service in Model.PagedItems)
           { %>
            <li>
                <%= Html.ActionLink(service.Name, "Show", "Services", new { Id = service.Id, area = "Archivo" }, new { id = service.Id, Class = "item_search_result" })%>
                (<%= service.Code %>)
                <br />
                <p>
                    <%= Html.GetInfoService(service)%> 
                    </p>

                   <%-- <%= string.Format("({0}/{1} docs)", service.CountDocumentosPrestados(), service.ServiceDocumentStatesQO.Count())%> 
                    <%= string.Format("({0}/{1} conts)", service.CountContenedoresPrestados(), service.ServiceContainerStatesQO.Count())%> </p>--%>

            </li>
            <%
           } %>
        </ol>
    </div>
    <%if (!Model.AllModuleResult)
      { %>
    <%=Html.ExtendedPager(Model.PagedItems, false, false)%>
    <%}
    }%>
    <% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
       {%>
    <%--<div class="pagination">--%>
    <div class="vermasacciones">
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { entities = "Container",  selectedEntity = "Container", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
    </div>
    <%} %>
    <a href="javascript:void(0);" onclick="adapting.common.search.listutils.exportResultAsListClickEvent('serviceSearchResultArea', '<%=Html.GetExportListAsResultBaseUrl()%>')"><%=Html.Resource("Core, WorkWithSearchResults")%></a>     
   <%-- <%if (!Model.AllModuleResult)
      { %>
    <%=Html.ExtendedPager(Model.PagedItems, false, false)%>
    <%}%>
    <%}%>
    <% if (Model.AllModuleResult && totalPagedItems > Model.PageSize)
       {%>
    <div class="pagination">
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "Document", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
    </div>
    <%} %>--%>
</div>

