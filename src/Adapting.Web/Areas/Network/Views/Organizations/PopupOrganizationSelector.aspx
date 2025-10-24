<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.OrganizationFormViewModel>" %>

<asp:Content ContentPlaceHolderID="ScriptSetup" ID="documentTypeScripts" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/jquery-ui-treeview.js"),
                      Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
                      Url.Content("~/Content/JavaScript/BrowserOrganizationLib.js"))%>
    <script type="text/javascript">
        $("#popupbrowser a").live("click", function () {
            var id = $(this).parents("li").attr("id");
            var name = $(this).text();
            ClosePopup(id, name);
            return false;
        });

        function ClosePopup(typeId, typeName) {
            $("#parentId").val(typeId);
            $("#txtparentId").empty();
            $("#txtparentId").append(typeName);
            $('#uploadFileTable').attr("style", "diplay:block");
            $('#PopupparentId').dialog("close");
        }
    </script>
</asp:Content>
<asp:Content ContentPlaceHolderID="ContentBody" ID="ContentTypePopupBody" runat="server">
    <%=Html.Hidden("excludedOrganizationId", Model.SelectedItem!=null? Model.SelectedItem.Id:Guid.Empty)%>
    <%= Html.RenderTree<Organization, Guid>("popupbrowser", "tipodoc", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.SelectedItem, Model.RootOrganizations, c => ("<a href=\"javascript:ClosePopup('" + c.Id + "','" + c.Name.RemoveQuotes() + "');\">" + c.Name) + "</a>")%>
</asp:Content>
