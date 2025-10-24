<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SinglePopupSelector.Master"
    Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.DownloadsPopupModel>" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Network" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.News" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models.Contents" %>

<asp:Content ID="scripts" ContentPlaceHolderID="SpecificScriptSetup" runat="server"> 
    <%= Html.Include().Scripts(new[] { "ListFunctions.js", "SwfUploadFunctions.js" }).Join().Compress().Render()%>
    <script src="<%= Url.Content("~/Content/swfupload/js/handlers.js") %>" type="text/javascript"></script>
    <script src="<%= Url.Content("~/Content/swfupload/js/swfupload.js") %>" type="text/javascript"></script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ItemList" runat="server">
        <div id="FilesFiltros" class="Filtros">
            <fieldset id="Filtroscampos1">
                <%= Html.RenderDownloadFilesTableFilter((DownloadsFilter)Model.Filter) %>
                <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('','Files','" + Url.Action("ShowGallery", "Downloads") + "')")%>
            
                <%=Html.Hidden("downloads",Model.Downloads.ToString())%>
                <% if (Model.Filter.IsActive)
                   {%>
                <%=Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('','Images','" + Url.Action("ShowGallery", "Downloads") + "');$(\"#state\").val('enabled');")%>
                <%}%>
            </fieldset>
        </div>
        <br />
        <%=Html.Button("addDownload", Html.Resource("Core, NewFile"), HtmlButtonType.Button, "javascript:LoadDownload('File','PopupDowloads','"+Html.Resource("Core, SelectFile")+"');", new { Class = "buttonAdd" })%>
        <div id="FilesPopupListContent">
            <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Files"), true, false, true, "FilesPopup", string.Empty)%>
            <%Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
            .Columns(column =>
                         {
                             column.For(p => Html.CheckBox("Gallery_" + p.Id, Model.Selected.Contains(p), new { value = p.Id, Class = "item_check" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                             column.For(p => Html.FileImageActionLink(p, "GetFile", "File", new { area = "Network", id = p.Id, repository = NewsModule.NewsRepository })).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
                             column.For(p => string.Format("<span id=\"line-Gallery_{0}\">{1}</span>", p.Id, p.Name)).Named(Html.Resource("Core, Name")).Encode(false);
                             column.For(p => p.FileType == DownloadsType.Image ? Html.Image(p.Id, NetworkModule.DownloadsRepository).Titled(p.Alt.SingleString).MaxDimensions(50).Render() : MvcHtmlString.Create(string.Empty)).Named("");
                         })
                         .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFoundInDocument", Html.Resource("Core, Files").ToLower())))
                         .Render(); %>
            <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Files"), false, false, true, "FilesPopup", string.Empty)%>
        </div>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="Gallery-picker-target-list" class="picker-target-list">
    </div>
</asp:Content>
