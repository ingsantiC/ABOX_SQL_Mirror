<%@ Import Namespace="Adapting.Network.Models" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<AuthorizedUserPopupViewModel>" %>

<asp:Content ID="scripts" ContentPlaceHolderID="ScriptSetup" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ItemList" runat="server">

    <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <%=Html.Hidden("content", Model.Content != null ? Model.Content.Id : Guid.Empty) %>
            <%Html.RenderPartial("AuthorizedUserListFilter", Model.Filter); %>
            
            <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('" + Model.SelectedIds + "','UserPopup','" + Url.Action("ShowAuthorizedUsersPopup", "AdvancedDialogs") + "')")%>
            <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('" + Model.SelectedIds + "','UserPopup','" + Url.Action("ShowAuthorizedUsersPopup", "AdvancedDialogs") + "');")%>
        </fieldset>
    </div>
    
    <div id="UserPopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Users"), true, Model.Filter.IsActive, true, "UserPopup")%>
        <%Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
        .Columns(column =>
                                     {
                                         column.For(
                                             p =>
                                             Html.CheckBox("users_" + p.Id, Model.Selected.Contains(p),
                                                           new { value = p.UserName, Class = "item_check" }))
                                                            .Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(
                                             p =>
                                             string.Format("<span id=\"line-users_{0}\">{1}</span>", p.Id, p.FullName)).
                                             Named(Html.Resource("Core, Name")).Encode(false);
                                     })
                                    .Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, Users").ToLower()))
                                    .Render(); %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Users"), false, Model.Filter.IsActive, true, "UserPopup")%>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="hUsers-picker-target-list" class="picker-target-list">
        <% foreach (var user in Model.Selected)
           {%>
        <span class="row" id="target-users_<%= user.Id %>">
            <%= user.FullName %></span>
        <% } %>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript:checkAll('users', false)"
        value="Borrar selección" />
</asp:Content>
