<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SinglePopupSelector.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.CaseFolderTypePopupViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>

<asp:Content ID="Content3" ContentPlaceHolderID="ItemList" runat="server">
    <div id="CaseFolderTypePopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, CaseFolderTypes"), true, Model.Filter.IsActive, true, "CaseFolderTypePopup")%>
        <%Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
        .Columns(column =>
                                     {
                                         column.For(
                                             p =>
                                             Html.CheckBox("caseFolderTypes_" + p.Id, Model.Selected.Contains(p),
                                                           new { value = p.Name.SingleString, Class = "item_check" }))
                                                            .Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToHtmlString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(
                                             p =>
                                             string.Format("<span id=\"line-caseFolderTypes_{0}\">{1}</span>", p.Id, p.Name.SingleString)).
                                             Named(Html.Resource("Core, Name")).Encode(false);
                                     })
                                    .Empty(Html.Resource("Core, NoEntityFound", Html.Resource("News, CaseFolderTypes").ToLower()))
                                    .Render(); %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, CaseFolderTypes"), false, Model.Filter.IsActive, true, "CaseFolderTypePopup")%>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="caseFolderType-picker-target-list" class="picker-target-list">
        <% foreach (var caseFolderType in Model.Selected)
           {%>
        <span class="row" id="target-caseFolderTypes_<%= caseFolderType.Id %>">
            <%= caseFolderType.Name.SingleString%></span>
        <% } %>
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="SelectedComands" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript:checkAll('caseFolderTypes', false)"
        value="Borrar selección" />
</asp:Content>
