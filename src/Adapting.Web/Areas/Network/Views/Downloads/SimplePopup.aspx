<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SinglePopupSelector.Master"
    Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.DownloadsPopupModel>" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Network" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.News" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<asp:Content ContentPlaceHolderID="ItemList" runat="server">
    <div id="ImagesPopupFiltros" class="Filtros">
        <fieldset id="Filtroscampos1">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('','Gallery','" + Url.Action("ShowGallery", "Gallery") + "')")%>
            <% if (Model.Filter.IsActive)
               {%>
            <%=Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('','Gallery','" + Url.Action("ShowGallery", "Gallery") + "');$(\"#state\").val('enabled');")%>
            <%}%>
        </fieldset>
    </div>
    <br />
    <div id="ImagesPopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, Images"), true, false, true, "ImagesPopup", string.Empty)%>
        <%Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
        .Columns(column =>
                     {
                         column.For(p => Html.CheckBox("image_" + p.Id, Model.Selected.Contains(p), new { value = p.Id, Class = "item_check" }).ToString()).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                         column.For(p => Html.FileImageActionLink(p, "GetFile", "File", new { area = "Network", id = p.Id, repository = NewsModule.NewsRepository })).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
                         column.For(p => string.Format("<span id=\"line-image_{0}\">{1}</span>", p.Id, p.Name)).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Name")).Encode(false);
                         column.For(p => p.FileType == DownloadsType.Image ? Html.Image(p.Id, NetworkModule.DownloadsRepository).Titled(string.IsNullOrEmpty(p.Alt.SingleString) ? p.Name : p.Alt.SingleString).MaxDimensions(50).Render() : MvcHtmlString.Create(string.Empty)).Named("");
                     })
                     .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFoundInDocument", Html.Resource("News, Images").ToLower())))
                     .Render(); %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, Images"), true, false, true, "ImagesPopup", string.Empty)%>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedList" runat="server">
    <div id="image-picker-target-list" class="picker-target-list">
    </div>
</asp:Content>
