<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Models" %>
<%@ Import Namespace="Adapting.Document.Domain" %>

<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<SearchResultsModel<Document,Guid>>" %>

<%@ Import Namespace="Adapting.Common.Util" %>
<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
<%= Html.AddScript(Url.Content("~/Content/Javascript/adapting.common.search.listutils.js"))%>

<div class="destacadodocument documentSearchResultArea">
<%=Html.Hidden("entityController","Documents") %>
<%=Html.Hidden("entityArea","Document") %>
    
    <div class="vermasacciones">
        <% if (Model.AllModuleResult && Model.PagedItems.TotalItems > Model.PagedItems.PageSize)
           {%>
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "Search", new { entitySelected = "Document", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
        <%} %>
    </div>
    <h2><%= Html.Resource("Document, Documents") %></h2>
    <br />
    <%= Html.Resource("Core, Found") %>
    <strong><%= this.Model.PagedItems.TotalItems %></strong>
    <%= Html.Resource("Document, Documents") %>
    (<%= Model.Time %>)
    <% if (Model.PagedItems.TotalItems > (Model.Page - 1) * Model.PagedItems.PageSize)
       {%>
    <%
           if (!Model.AllModuleResult)
           {%>
                <%-- here --%>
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
            <li>
                <% if (document.IsLocked)
                   {%>
                <%= Html.Image(MimeHelper.MimeTypeImageSource(document.MainFile != null ? document.MainFile.MimeType : string.Empty, true), document.MainFile != null ? document.MainFile.Name : string.Empty)%>
                <% }
                   else
                   {%>
                <%= Html.FileImageActionLink(document.MainFile, "GetFile", "Documents", new { id = document.MainFile == null ? string.Empty : document.Code, version=document.VersionLabel,area ="Document", repository = DocumentModule.DocumentRepository })%>
                <% } %>
                <%= Html.ActionLink(document.Title.ToString(Thread.CurrentThread.CurrentCulture.Name), "Show", "Documents", new {area = "Document", Id = document.Id}, new {id=document.Id,Class="item_search_result"})%>
                (<%=document.Code%>) &nbsp;
                <%
//FIXME:Quitar los estilos puestos a piñón
                %>
                <span style="margin-left: 5px; margin-top: 1px;">
                    <%
               if (typeof(CaseFolder).IsAssignableFrom(document.Parent.GetType()))
               {%>
                    <%=
                                            Html.ImageActionLink(
                                                Url.Content("~/Content/Images/emptycasefolder_small.png"), string.Empty,
                                                "Contents", "CaseFolders", document.Folder.Code,
                                                new {area = "Document", Id = document.Folder.Id}, new {})%>
                    <%=Html.ActionLink(document.Folder.Title.SingleString,
                                                                          "Contents", "CaseFolders",
                                                                          new
                                                                              {
                                                                                  area = "Document",
                                                                                  Id = document.Folder.Id
                                                                              },
                                                                          new {style = "font-weight:normal;"})%>
                    <%
                    }
                    else
                    {%>
                    <%=
                                            Html.ImageActionLink(Url.Content("~/Content/Images/emptyfolder_small.png"),
                                                                 string.Empty, "Explore", "Browser",
                                                                 document.Folder.Code,
                                                                 new {area = "Document", Id = document.Folder.Id},
                                                                 new {})%>
                    <%=Html.ActionLink(document.Folder.Title.SingleString, "Explore",
                                                                          "Browser",
                                                                          new
                                                                              {
                                                                                  area = "Document",
                                                                                  Id = document.Folder.Id
                                                                              },
                                                                          new {style = "font-weight:normal;"})%>
                    <%
                        }%>
                </span>&nbsp;
                <%
               if (document.IsRecord)
               {%>
                &nbsp;<%= Html.Image(Url.Content("~/Content/Images/record.png"), Html.Resource("Document, Record")) %>
                <%
                    }%>
                <%
               if (DocumentSettings.Current.HasVersions && document.IsDocumentTypeVersionable)
               {%>
                <%if(document.IsActiveVersion)
                    {%>
                        &nbsp;<%= Html.Image(Url.Content("~/Content/Images/version.png"), string.Format("{0}  ({1})", Html.Resource("Document, ActiveVersion"), document.VersionLabel)) %>
                    <%}%>
                    <%= string.Format("(v{0})", document.VersionLabel) %>
                <%
                    }%>
                <%
               if (document.IsArchived)
               {%>
                &nbsp;<%= Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Workflow, Archived")) %>
                <%
                    }%>
                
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
        <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "Search", new { entitySelected = "Document", query = Model.Query, module = Model.Module }, new { Class = "vermas" })%>
    </div>
    <%} %>
</div>
