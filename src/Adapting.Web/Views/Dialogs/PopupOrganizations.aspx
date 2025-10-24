<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<DialogViewModel<Organization>>" %>
<%@ Import Namespace="Adapting.Network.Models.Dialogs"%>

<asp:Content ID="scripts" ContentPlaceHolderID="ScriptSetup" runat="server">
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="PopupHeader" runat="server">
<%=Html.Resource("Core,SelectListOrganizations") %>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ItemList" runat="server">
<%
    Html.Grid(Model.All).Columns(column=>
                                     {
                                         column.For(p => Html.CheckBox("organizations_" + p.Id, Model.Selected.Contains(p),
                                                                       new
                                                                           {
                                                                               value = p.Name,
                                                                               Class = "item_check"
                                                                           })).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                        column.For(
                                             p =>
                                             string.Format("<span id=\"line-organizations_{0}\">{1}</span>", p.Id, p.Name)).
                                             Named(Html.Resource("Core, Name")).Encode(false);
                                     }).Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, Organizations").ToLower()))
                                    .Render();
     %>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="organizations-picker-target-list" class="picker-target-list">
    <% foreach (var organization in Model.Selected) { %>
        <span class="row" id="target-organizations_<%= organization.Id %>" ><%= organization.Name%></span>
    <%}%>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript:resetselectedtargets()" value="Borrar selección" />
</asp:Content>