<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SinglePopupSelector.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.StaticContentCategoryPopupViewModel>" %>

<%@ Import Namespace="Adapting.News.Models" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Models.Contents" %>



<asp:Content ContentPlaceHolderID="ItemList" ID="UserListContent" runat="server">
<%= Html.Include().Scripts(new[] { "ListFunctions.js" }).Join().Compress().Render()%>
    <div id="UserFiltros" class="Filtros">
        <fieldset id="Filtroscampos1">
            <%Html.RenderPartial("ListFilter", Model.Filter); %>
            
            <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('" + Model.SelectedIds + "','Category','" + Url.Action("ShowPopupCategories", "Categories") + "')")%>
            
            <% if (!string.IsNullOrEmpty(((StaticContentCategoryFilter)Model.Filter).FilterString))
               {%>
                    <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('" + Model.SelectedIds + "','Category','" + Url.Action("ShowPopupCategories", "Categories") + "');$(\"#state\").val('enabled');")%>
            <%} %>

        </fieldset>
    </div>

    <div id="CategoryPopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Categories"), true, Model.Filter.IsActive, true, "categoryPopup", string.Empty)%>
        <%Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
        .Columns(column =>
                                     {
                                         column.For(
                                             p =>
                                             Html.CheckBox("category_" + p.Id, Model.Selected.Contains(p),
                                                           new { value = p.Title.SingleString, Class = "item_check" }))
                                                            .Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(
                                             p =>
                                             string.Format("<span id=\"line-category_{0}\">{1}</span>", p.Id, p.Title.SingleString)).
                                             Named(Html.Resource("Core, Name")).Encode(false);
                                     })
                                    .Empty(Html.Resource("Core, NoEntityFound", Html.Resource("News, Categories").ToLower()))
                                    .Render(); %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, Categories"), false, Model.Filter.IsActive, true, "categoryPopup", string.Empty)%>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedList" ID="SelectedUserContent" runat="server">
    <div id="category-picker-target-list" class="picker-target-list">
        <% foreach (var category in Model.Selected)
           {%>
        <span class="row" id="target-category<%= category.Id %>">
            <%= category.Title.SingleString %></span>
        <% } %>
    </div>
</asp:Content>
