<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.DownloadsPopupModel>" %>

<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.News" %>
<%@ Import Namespace="Adapting.Network" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<asp:Content ID="scripts" ContentPlaceHolderID="ScriptSetup" runat="server">
    <%= Html.Include().Scripts(new[] { "ListFunctions.js" }).Join().Compress().Render()%>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ItemList" runat="server">
    <div id="FileFiltros" class="Filtros">
              <fieldset id="Filtroscampos1">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('','Files','" + Url.Action("ShowGallery", "Downloads") + "')")%>
            
            <%=Html.Hidden("downloads",Model.Downloads.ToString())%>
            <% if (Model.Filter.IsActive)
               {%>
            <%=Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('','Files','" + Url.Action("ShowGallery", "Downloads", new {Downloads=true}) + "');$(\"#state\").val('enabled');")%>
            <%}%>
        </fieldset>
    </div>


    <div id="FilesPopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Files"), true, false, true, "FilesPopup", string.Empty)%>
        <%Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
        .Columns(column =>
                     {
                         column.For(p => Html.CheckBox("file_" + p.Id, Model.Selected.Contains(p), new { value = p.Id, Class = "item_check" }).ToString()).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                         column.For(p => Html.FileImageActionLink(p, "GetFile", "File", new { area = "Network", id = p.Id, repository = NewsModule.NewsRepository })).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
                         column.For(p => string.Format("<span id=\"line-file_{0}\">{1}</span>", p.Id, p.Name)).Named(Html.Resource("Core, Name")).Encode(false);
                         column.For(p => p.FileType == DownloadsType.Image ? Html.Image(p.Id, NetworkModule.DownloadsRepository).Titled(p.Alt.SingleString).MaxDimensions(50).Render() : MvcHtmlString.Create(string.Empty)).Named("");
                     })
                     .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFoundInDocument", Html.Resource("Core, Files").ToLower())))
                     .Render(); %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Files"), false, false, true, "FilesPopup", string.Empty)%>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="file-picker-target-list" class="picker-target-list">
        <% foreach (var file in Model.Selected)
           {%>  
        <span class="row" id="target-file_<%= file.Id %>">
            <%= file.Name%></span>
        <% } %>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript:resetselectedtargets();" value="Borrar selección" />
</asp:Content>
