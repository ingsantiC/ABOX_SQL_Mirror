<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master"
    Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.UserTypePopupViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ScriptSetup" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="SearchContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ItemList" runat="server">
    <div id="UserTypePopupListContent">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, UserTypes"), true, Model.Filter.IsActive, true, "UserTypePopup")%>
        <%Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
        .Columns(column =>
                                     {
                                         column.For(
                                             p =>
                                             Html.CheckBox("userTypes_" + p.Id, Model.Selected.Contains(p),
                                                           new { value = p.Name.SingleString, Class = "item_check" }))
                                                            .Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToHtmlString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(
                                             p =>
                                             string.Format("<span id=\"line-userTypes_{0}\">{1}</span>", p.Id, p.Name.SingleString)).
                                             Named(Html.Resource("Core, Name")).Encode(false);
                                     })
                                    .Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, UserTypes").ToLower()))
                                    .Render(); %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, UserTypes"), false, Model.Filter.IsActive, true, "UserTypePopup")%>
    </div>
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="userTypes-picker-target-list" class="picker-target-list">
        <% foreach (var userType in Model.Selected)
           {%>
        <span class="row" id="target-userTypes_<%= userType.Id %>">
            <%= userType.Name.SingleString%></span>
        <% } %>
    </div>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="SelectedComands" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript:checkAll('userTypes', false)"
        value="Borrar selección" />
</asp:Content>
