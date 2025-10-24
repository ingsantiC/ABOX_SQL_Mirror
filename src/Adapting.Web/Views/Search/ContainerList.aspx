<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Core.Contents" %>

<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>


<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Models" %>

<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<SearchResultsModel<Adapting.Archivo.Domain.Container,Guid>>" %>


<%@ Import Namespace="Adapting.Common.Util" %>
<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
<%= Html.AddScript(Url.Content("~/Content/Javascript/adapting.common.search.listutils.js"))%>
<div class="destacadodocument containerSearchResultArea">
    <div class="vermasacciones">
               <%=Html.Hidden("entities", "Container")%>
               <%=Html.Hidden("entityController","Containers") %>
               <%=Html.Hidden("entityArea","Archivo") %>
                
        <% var totalPagedItems = Model.PagedItems.Where(x => x.IsArchived == false).Count();
           if (Model.AllModuleResult && totalPagedItems > Model.PageSize)
           {%> 
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { entities = "Container",  selectedEntity = "Container", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
        <%} %>

    </div>
    <h2>
        <%= Html.Resource("Archivo, Containers")%></h2>
    <br />
     <%= Html.Resource("Core, Found") %>
    <strong>
        <%= totalPagedItems%></strong>
    <%= Html.Resource("Archivo, Containers")%>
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
        <%=Html.SimplePager(Model.PagedItems, Html.Resource("Archivo, Containers"))%>
    </div>
    <%}%>
    <div id="Resultadosbusqueda">
        <ol>
            <%
           foreach (var container in Model.PagedItems.Where(x=>x.IsArchived==false))
           {
            %>
            <li> 
               <%=Html.ShowImageByEntity(container.EntityType.Id.ToString(), Adapting.Archivo.Domain.ContainerType.SmallFilledContainerImage, FileRepository.ImageTypeRepository, Adapting.Archivo.Domain.ContainerType.DefaultSmallFilledContainerImageSource, string.Empty, string.Empty) %>
             
              <%--  <%=Html.ImageActionLink(Url.Content("~/Content/Images/caja_cerrada.png"), string.Empty,
                                           "Explore", "Containers", Html.Resource("Archivo, Containers"),
                                           new {area = "Archivo", Id = container.Id}, new {})%>--%>
                <%--<%=Html.SubcontainerInformationLink(container,"")%>--%>
                <%= Html.ActionLink(container.Title.ToString(Thread.CurrentThread.CurrentCulture.Name), "Show", "Containers", new {area = "Archivo", Id = container.Id}, new {id=container.Id,Class="item_search_result"})%>
                (<%=container.Code%>)
                <br />
                <p>
                    <%=container.Description%></p>
            </li>
            <%}%>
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

      <a href="javascript:void(0);" onclick="adapting.common.search.listutils.exportResultAsListClickEvent('containerSearchResultArea', '<%=Html.GetExportListAsResultBaseUrl()%>')"><%=Html.Resource("Core, WorkWithSearchResults")%></a>     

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

