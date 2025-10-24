<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticleTypePopupViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>

<asp:Content ID="Content3" ContentPlaceHolderID="ItemList" runat="server">
    <div id="ArticleTypePopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, ArticleTypes"), true, Model.Filter.IsActive, true, "ArticleTypePopup")%>
        <%Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
        .Columns(column =>
                                     {
                                         column.For(
                                             p =>
                                             Html.CheckBox("articlesTypes_" + p.Id, Model.Selected.Contains(p),
                                                           new { value = p.Name.SingleString, Class = "item_check" }))
                                                            .Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToHtmlString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(
                                             p =>
                                             string.Format("<span id=\"line-articleTypes_{0}\">{1}</span>", p.Id, p.Name.SingleString)).
                                             Named(Html.Resource("Core, Name")).Encode(false);
                                     })
                                    .Empty(Html.Resource("Core, NoEntityFound", Html.Resource("News, ArticleTypes").ToLower()))
                                    .Render(); %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, ArticleTypes"), false, Model.Filter.IsActive, true, "ArticleTypePopup")%>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="articleTypes-picker-target-list" class="picker-target-list">
        <% foreach (var articleType in Model.Selected)
           {%>
        <span class="row" id="target-articleTypes_<%= articleType.Id %>">
            <%= articleType.Name.SingleString%></span>
        <% } %>
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="SelectedComands" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript:checkAll('articleTypes', false)"
        value="Borrar selección" />
</asp:Content>
