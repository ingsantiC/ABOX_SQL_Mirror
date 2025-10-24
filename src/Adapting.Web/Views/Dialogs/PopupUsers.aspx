<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Adapting.Network.Web.Models.Dialogs"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.UI.Pager"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="MvcContrib"%>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>
<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<DialogViewModel<User>>" %>
<%@ Import Namespace="Adapting.Network.Models.Dialogs"%>

<asp:Content ID="scripts" ContentPlaceHolderID="ScriptSetup" runat="server">
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="PopupHeader" runat="server">
<%=Html.Resource("Core,SelectListUser") %>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ItemList" runat="server">
<%Html.Grid(Model.All).Columns(column=>
                                     {
                                         column.For(
                                             p =>
                                             Html.CheckBox("users_" + p.Id, Model.Selected.Contains(p),
                                                           new{value = p.UserName,Class = "item_check"}))
                                                            .Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(
                                             p =>
                                             string.Format("<span id=\"line-users_{0}\">{1}</span>", p.Id, p.FullName)).
                                             Named(Html.Resource("Core, Name")).Encode(false);
                                    })
                                    .Empty(Html.Resource("Core, NoEntityFound",Html.Resource("Core, Users").ToLower()))
                                    .Render(); %>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="SelectedList" runat="server">

<div id="users-picker-target-list" class="picker-target-list">
<% foreach (var user in Model.Selected) {%>
    <span class="row" id="target-users_<%= user.Id %>"><%= user.FullName %></span>
<% } %>
</div>
</asp:Content>

<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript:checkAll('users', false)" value="Borrar selección" />
</asp:Content>
