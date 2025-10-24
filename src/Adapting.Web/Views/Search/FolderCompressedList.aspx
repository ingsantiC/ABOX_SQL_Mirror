<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Models" %>
<%@ Import Namespace=" Adapting.Document.Domain.Compress" %>

<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<SearchResultsModel<FolderCompressed,Guid>>" %>

<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>

<div class="destacadodocument">
    <div class="vermasacciones">
       <% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
       {%>
            <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "Folder", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
      <%} %>
    </div>
    <h2>
        <%= Html.Resource("Document, FolderCompresseds")%></h2>
    <br />
    <%= Html.Resource("Core, Found") %>
    <strong>
        <%= this.Model.PagedItems.TotalItems %></strong>
    <%= Html.Resource("Document, FolderCompresseds")%>
    (<%= Model.Time %>s)
    <% if (Model.PagedItems.TotalItems > (Model.Page - 1) * Model.PagedItems.PageSize)
       {%>
   <%if (!Model.AllModuleResult)
    { %> 
            <%=Html.ExtendedPager(Model.PagedItems, true, false)%>
    <%} else {%>
           <div class="pagination">
                <%=Html.SimplePager(Model.PagedItems, Html.Resource("Document, Folders"))%>
           </div>
      <%}%>
    <div id="Resultadosbusqueda">
        <ol>
            <%
           foreach (var folder in this.Model.PagedItems)
                { %>
            <li>
                <%=Html.ImageActionLink(Url.Content("~/Content/Images/emptyfolder_small.png"), string.Empty, "Explore", "Browser", Html.Resource("Document, FolderCompresseds"), new { area = "Document", Id = folder.Code }, new { })%>
                 Html.SubfolderInformationLink(folder)
                (<%= folder.Code%>)
                
                <p style="display: -webkit-inline-box; -webkit-line-clamp: 1; -webkit-box-orient: vertical; overflow: hidden; vertical-align: text-top; height: 0px;">
                    <%=(HttpUtility.HtmlDecode(folder.Description.ToString())).StripHtml()%>
                </p>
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
            <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "Folder", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
        </div>
    <%} %>
</div>

