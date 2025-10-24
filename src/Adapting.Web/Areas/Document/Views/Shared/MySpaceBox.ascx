<%@ Import Namespace="Adapting.Network.Models.Search" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Tasks" %>
<%@ Import Namespace="System.Web.Mvc.Ajax" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<HomeDocumentViewModel>" %>


<script type="text/javascript">
    $(document).ready(function () {
        //Nov
        $("#UserDocumentNoveltiesPaged").text("(" + <%= Model.UserDocumentNoveltiesPagedCount %> +")");
        $("#UserDocumentNoveltiesPagedIn").text("(" + <%= Model.UserDocumentNoveltiesPagedInCount %> +")");
        $("#UserDocumentNoveltiesPagedOut").text("(" + <%= Model.UserDocumentNoveltiesPagedOutCount %> +")");
        $("#UserDocumentNoveltiesPagedNormal").text("(" + <%= Model.UserDocumentNoveltiesPagedNormalCount %> +")");


        // docs
        $("#UserDocumentsPaged").text("(" + <%= Model.UserDocumentsPagedCount %> +")");
        $("#UserDocumentsPagedIn").text("(" + <%= Model.UserDocumentsPagedInCount %> +")");
        $("#UserDocumentsPagedOut").text("(" + (<%= Model.UserDocumentsPagedOutCount %>) +")");
        $("#UserDocumentsPagedNormal").text("(" + <%= Model.UserDocumentsPagedNormalCount %> +")");

        //exp
        $("#UserCaseFoldersPaged").text("(" + <%= Model.UserCaseFoldersPagedCount %> +")");
        $("#UserCaseFoldersLastPaged").text("(" + <%= Model.UserCaseFoldersLastPagedCount %> +")");

        //search
        $("#UserSearchs").text("(" + <%= Model.UserSearchsCount %> +")");
    });
</script>


<div id="miespaciolist">
    <%
        switch (Model.Selected)
        {
            case MySpaceSelector.MySearches: %> <!-- Busquedas-->
                <h3>
                    <%=Html.Resource("Document, MySearches")%></h3>
                <div class="vermasacciones">
                    <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "List", "SavedSearches", new { author = this.ViewContext.HttpContext.User.Identity.Name, area = "Network" }, new { Class = "vermas" })%>
                </div>
                <div id="searchListContent">
                    <%Html.RenderPartial("Network", "SavedSearchesList", new SavedSearchListViewModel { Items = Model.UserSearchs.ToList(), ListInfo = Model.SearchListInfo, IsSelectable = false });%>
                    <%=Html.ExtendedPager(Model.UserSearchs.AsPagination(Model.SearchListInfo.Page, Model.SearchListInfo.PageSize), Html.Resource("Core, SavedSearches"), true, false, "search")%>
                </div>
                <%break;
                case MySpaceSelector.MyCaseFolders:%><!-- Mis Expedientes-->
                <h3>
                    <%=Html.Resource("Document, MyCaseFolders")%></h3>
                <div class="vermasacciones">
                    <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "List", "CaseFolders", new { author = this.ViewContext.HttpContext.User.Identity.Name }, new { Class = "vermas" })%>
                </div>
                <div id="folderListContent">
                    
                        <% Html.RenderPartial("Document", "SubCaseFolderList", new BrowserViewModel { SubCaseFoldersPaged = Model.UserCaseFoldersPaged, SubFoldersListInfo = Model.CaseFoldersLastListInfo, IsSelectable = false });%>
                        <%= Html.ExtendedPager(Model.UserCaseFoldersPaged, Html.Resource("Document, CaseFolders"), true, false, "folder")%>

                </div>
                <%break;
                case MySpaceSelector.MyLastCaseFolders:%><!-- Mis Expedientes-->
                <h3>
                    <%=Html.Resource("Document, MyLastCaseFolders")%></h3><!-- Ultimos Expedientes Expedientes-->
                <div class="vermasacciones">
                    <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "List", "CaseFolders", new { author = this.ViewContext.HttpContext.User.Identity.Name }, new { Class = "vermas" })%>
                </div>
                <div id="folderListContent">
                    
                        <% Html.RenderPartial("Document", "SubCaseFolderList", new BrowserViewModel { SubCaseFoldersPaged = Model.UserLastCaseFolders, SubFoldersListInfo = Model.CaseFoldersListInfo, IsSelectable = false });%>
                        <%= Html.ExtendedPager(Model.UserCaseFoldersLastPaged, Html.Resource("Document, CaseFolders"), true, false, "folder")%>

                </div>
                <%break;
                case MySpaceSelector.MyDocuments:%><!-- Mis Documentos-->
                <h3>
                    <%=Html.Resource("Document, MyDocuments")%></h3>
                <div class="vermasacciones">
                    <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "List", "Documents", new { author = this.ViewContext.HttpContext.User.Identity.Name }, new { Class = "vermas" })%>
                </div>
                <div id="documentListContent">
                    <%Html.RenderPartial("Document", "DocumentsGrid", new DocumentListViewModel { Items = Model.UserDocumentsPaged, ListInfo = Model.DocumentsListInfo, IsSelectable = false });%>                    
                    <%=Html.ExtendedPager(Model.UserDocumentsPaged, Html.Resource("Document, Documents"), true, false, "document")%>
                </div>
                <%break;
                case MySpaceSelector.MyDocumentsIn: %><!-- Mis Documentos Internos-->
                <h3>
                    <%=Html.Resource("Document, MyDocuments")%></h3>
                <div class="vermasacciones">
                    <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "List", "Documents", new { author = this.ViewContext.HttpContext.User.Identity.Name }, new { Class = "vermas" })%>
                </div>
                <div id="documentListContent">
                    <%Html.RenderPartial("Document", "DocumentsGrid", new DocumentListViewModel { Items = Model.UserDocumentsPagedIn, ListInfo = Model.DocumentsInListInfo, IsSelectable = false });%>                    
                    <%=Html.ExtendedPager(Model.UserDocumentsPagedIn, Html.Resource("Document, Documents"), true, false, "document")%>
                </div>
                <%break;
                case MySpaceSelector.MyDocumentsOut: %><!-- Mis Documentos Salidas-->
                <h3>
                    <%=Html.Resource("Document, MyDocuments")%></h3>
                <div class="vermasacciones">
                    <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "List", "Documents", new { author = this.ViewContext.HttpContext.User.Identity.Name }, new { Class = "vermas" })%>
                </div>
                <div id="documentListContent">
                    <%Html.RenderPartial("Document", "DocumentsGrid", new DocumentListViewModel { Items = Model.UserDocumentsPagedOut, ListInfo = Model.DocumentsOutListInfo, IsSelectable = false });%>                    
                    <%=Html.ExtendedPager(Model.UserDocumentsPagedOut, Html.Resource("Document, Documents"), true, false, "document")%>
                </div>
                <%break;
                case MySpaceSelector.MyDocumentsNormal: %><!-- Mis Documentos Internos-->
                <h3>
                    <%=Html.Resource("Document, MyDocuments")%></h3>
                <div class="vermasacciones">
                    <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "List", "Documents", new { author = this.ViewContext.HttpContext.User.Identity.Name }, new { Class = "vermas" })%>
                </div>
                <div id="documentListContent">
                    <%Html.RenderPartial("Document", "DocumentsGrid", new DocumentListViewModel { Items = Model.UserDocumentsPagedNormal, ListInfo = Model.DocumentsListNormalInfo, IsSelectable = false });%>                    
                    <%=Html.ExtendedPager(Model.UserDocumentsPagedNormal, Html.Resource("Document, Documents"), true, false, "document")%>
                </div>
                <%break;
                case MySpaceSelector.MyNoveltiesIn: %><!-- Mis Novedades Entrada-->
                <h3>
                    <%= Html.Resource("Document, MyNovelties") %></h3>
                <div class="vermasacciones">
                    <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "List", "Documents", new { author = this.ViewContext.HttpContext.User.Identity.Name, isNovelty = true }, new { Class = "vermas" })%>
                </div>
                <div id="innovationsListContent">
                    <%Html.RenderPartial("Document", "DocumentsGrid", new DocumentListViewModel { Items = Model.UserDocumentNoveltiesPagedIn, ListInfo = Model.InnovationsInListInfo, IsSelectable = false });%>
                    <%=Html.ExtendedPager(Model.UserDocumentNoveltiesPagedIn, Html.Resource("Document, Documents"), true, false, "innovations")%>
                </div>
                <%break;
                case MySpaceSelector.MyNoveltiesOut: %><!-- Mis Novedades Salidas-->
                <h3>
                    <%= Html.Resource("Document, MyNovelties") %></h3>
                <div class="vermasacciones">
                    <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "List", "Documents", new { author = this.ViewContext.HttpContext.User.Identity.Name, isNovelty = true }, new { Class = "vermas" })%>
                </div>
                <div id="innovationsListContent">
                    <%Html.RenderPartial("Document", "DocumentsGrid", new DocumentListViewModel { Items = Model.UserDocumentNoveltiesPagedOut, ListInfo = Model.InnovationsOutListInfo, IsSelectable = false });%>
                    <%=Html.ExtendedPager(Model.UserDocumentNoveltiesPagedOut, Html.Resource("Document, Documents"), true, false, "innovations")%>
                </div>
                <%break;
                case MySpaceSelector.MyNoveltiesNormal: %><!-- Mis Novedades Internas-->
                <h3>
                    <%= Html.Resource("Document, MyNovelties") %></h3>
                <div class="vermasacciones">
                    <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "List", "Documents", new { author = this.ViewContext.HttpContext.User.Identity.Name, isNovelty = true }, new { Class = "vermas" })%>
                </div>
                <div id="innovationsListContent">
                    <%Html.RenderPartial("Document", "DocumentsGrid", new DocumentListViewModel { Items = Model.UserDocumentNoveltiesPagedNormal, ListInfo = Model.InnovationsNormalListInfo, IsSelectable = false });%>
                    <%=Html.ExtendedPager(Model.UserDocumentNoveltiesPagedNormal, Html.Resource("Document, Documents"), true, false, "innovations")%>
                </div>
                <%break;
                default:%><!-- Mis Novedades-->
                <h3>
                    <%= Html.Resource("Document, MyNovelties") %></h3>
                <div class="vermasacciones">
                    <%= Html.ActionLink(Html.Resource("Core, SeeMore"), "List", "Documents", new { author = this.ViewContext.HttpContext.User.Identity.Name, isNovelty = true }, new { Class = "vermas" })%>
                </div>
                <div id="innovationsListContent">
                    <%Html.RenderPartial("Document", "DocumentsGrid", new DocumentListViewModel { Items = Model.UserDocumentNoveltiesPaged, ListInfo = Model.InnovationsListInfo, IsSelectable = false });%>
                    <%=Html.ExtendedPager(Model.UserDocumentNoveltiesPaged, Html.Resource("Document, Documents"), true, false, "innovations")%>
                </div>
                <% break;
        }
                      
   %>
</div>

