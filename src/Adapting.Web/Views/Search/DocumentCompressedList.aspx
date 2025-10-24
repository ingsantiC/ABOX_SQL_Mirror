<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Models" %>
<%@ Import Namespace="Adapting.Document.Domain.Compress" %>

<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<SearchResultsModel<DocumentCompressed,Guid>>" %>

<%@ Import Namespace="Adapting.Common.Util" %>
<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
<%= Html.AddScript(Url.Content("~/Content/Javascript/adapting.common.search.listutils.js"))%>

<div class="destacadodocument documentSearchResultArea">
<%=Html.Hidden("entityController","Documents") %>
<%=Html.Hidden("entityArea","Document") %>
    
    <div class="vermasacciones">
        <% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
           {%>
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "Document", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
        <%} %>
    </div>
    <h2><%= Html.Resource("Document, DocumentCompresseds") %></h2>
    <br />
    <%= Html.Resource("Core, Found") %>
    <strong>
        <%= this.Model.PagedItems.TotalItems %></strong>
    <%= Html.Resource("Document, Documents") %>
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
        <%=Html.SimplePager(Model.PagedItems, Html.Resource("Document, Documents"))%>
    </div>
    <%}%>
    <div id="Resultadosbusqueda">
        <ol>
            <%
           foreach (var document in Model.PagedItems)
           {
            %>
            <li>        (<%=document.Code%>) &nbsp;<%=document.Name %>   
                <span style="font-weight: normal; background: none; display: -webkit-inline-box; -webkit-line-clamp: 1; -webkit-box-orient: vertical; overflow: hidden; vertical-align: text-top; height: calc(1rem - 1px);">
                    <%=
                                        (HttpUtility.HtmlDecode(
                                            document.Description.ToString(Thread.CurrentThread.CurrentCulture.Name))).
                                            StripHtml()%>
                </span>
                <p>
                    <%=Html.Resource("Core, Modified")%>:
                    <%=Html.ParseDate(document.DateModified.ToLocalTime())%>
                </p>
            </li>
            <%}%>
        </ol>
    </div>
    <%if (!Model.AllModuleResult)
      { %>
    <%=Html.ExtendedPager(Model.PagedItems, false, false)%>
    <%}else{%>
              <a href="javascript:void(0);" onclick="adapting.common.search.listutils.exportResultAsListClickEvent('documentSearchResultArea', '<%=Html.GetExportListAsResultBaseUrl()%>')"><%=Html.Resource("Core, WorkWithSearchResults")%></a>     
    <%}%>
    <%}%>
    <% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
       {%>
    <%--<div class="pagination">--%>
    <div class="vermasacciones">
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "SimpleSearch", new { selectedEntity = "Document", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
    </div>
    <%} %>
</div>

