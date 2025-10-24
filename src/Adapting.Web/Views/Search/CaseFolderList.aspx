<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Models" %>
<%@ Import Namespace="Adapting.Document.Domain" %>

<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<SearchResultsModel<CaseFolder,Guid>>" %>

<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
<div class="destacadodocument caseFolderSearchResultArea">
<%=Html.Hidden("entityController","CaseFolders") %>
<%=Html.Hidden("entityArea","Document") %>
    <div class="vermasacciones">
        <% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
           {%>
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "Search", new { entitySelected = "CaseFolder", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
        <%} %>
    </div>
    <h2>
        <%= Html.Resource("Document, CaseFolders")%></h2>

    <br />
    <%= Html.Resource("Core, Found") %>
    <strong>
        <%= this.Model.PagedItems.TotalItems %></strong>
    <%= Html.Resource("Document, CaseFolders")%>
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
        <%=Html.SimplePager(Model.PagedItems, Html.Resource("Document, CaseFolders"))%>
    </div>
    <%}%>
    <div id="Resultadosbusqueda">
        <ol>
            <%
           foreach (var casefolder in this.Model.PagedItems)
           { %>
            <li>
                <%=Html.ImageActionLink(Url.Content("~/Content/Images/emptycasefolder_small.png"), string.Empty, "CaseFolderExplore", "Browser", Html.Resource("Document, CaseFolder"), new { area = "Document", Id = casefolder.Code }, new { id = casefolder.Id, Class = "item_search_result" })%>
                <%= Html.SubfolderInformationLink(casefolder)%>
                (<%= casefolder.Code%>)

                <%
//FIXME:Quitar los estilos puestos a piñón
                %>
                <span style="margin-left: 5px; margin-top: 1px;">
                    <%
               if (typeof(CaseFolder).IsAssignableFrom(casefolder.Parent.GetType()))
               {%>
                    <%=
                                            Html.ImageActionLink(
                                                Url.Content("~/Content/Images/emptycasefolder_small.png"), string.Empty,
                                                "Contents", "CaseFolders", casefolder.Folder.Code,
                                                                   new { area = "Document", Id = casefolder.Folder.Id }, new { })%>
                    <%=Html.ActionLink(casefolder.Folder.Title.SingleString,
                                                                          "Contents", "CaseFolders",
                                                                          new
                                                                              {
                                                                                  area = "Document",
                                                                                  Id = casefolder.Folder.Id
                                                                              },
                                                                          new {style = "font-weight:normal;"})%>
                    <%
                    }
                    else
                    {%>
                    <%=
                                            Html.ImageActionLink(Url.Content("~/Content/Images/emptyfolder_small.png"),
                                                                 string.Empty, "Explore", "Browser",
                                                                 casefolder.Folder.Code,
                                                                                         new { area = "Document", Id = casefolder.Folder.Id },
                                                                 new {})%>
                    <%=Html.ActionLink(casefolder.Folder.Title.SingleString, "Explore",
                                                                          "Browser",
                                                                          new
                                                                              {
                                                                                  area = "Document",
                                                                                  Id = casefolder.Folder.Id
                                                                              },
                                                                          new {style = "font-weight:normal;"})%>
                    <%
                        }%>
                </span>&nbsp;
                
                
                <p style="display: -webkit-inline-box; -webkit-line-clamp: 1; -webkit-box-orient: vertical; overflow: hidden; vertical-align: text-top; height: 0px;">
                    <%=(HttpUtility.HtmlDecode(casefolder.Description.ToString())).StripHtml()%>
                </p>
                <p>
                    <%=Html.Resource("Core, Modified")%>:
                    <%=Html.ParseDate(casefolder.DateModified.ToLocalTime())%>
                </p>
            </li>
            <%  } %>
        </ol>
    </div>
    <%if (!Model.AllModuleResult)
      { %>
        <%=Html.ExtendedPager(Model.PagedItems, false, false)%>
    <%}else
       {%>
              <a href="javascript:void(0);" onclick="adapting.common.search.listutils.exportResultAsListClickEvent('caseFolderSearchResultArea','<%=Html.GetExportListAsResultBaseUrl()%>')"><%=Html.Resource("Core, WorkWithSearchResults")%></a>     
    <%}%>
    <%}%>
       
    <% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
       {%>
    <%--<div class="pagination">--%>
    <div class="vermasacciones">
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "Search", new { entitySelected = "CaseFolder", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
    </div>
    <%} %>
</div>
