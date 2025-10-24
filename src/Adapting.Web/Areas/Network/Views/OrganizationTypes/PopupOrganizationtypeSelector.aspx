<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Common.Util"%>
<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.OrganizationTypeFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>


<asp:Content ContentPlaceHolderID="ScriptSetup" ID="documentTypeScripts" runat="server">    
    <%= Html.AddScript(Url.Content("~/Content/Javascript/jquery-ui-treeview.js")) %> 
    <script type="text/javascript">
        $(document).ready(function() {
            $("#PopuporganizationType").treeview({ animated: "fast" });
    });

    function ClosePopup(organizationTypeId, organizationTypeName) {
        $("#organizationType").val(organizationTypeId);
        $("#txtorganizationType").empty();
        $("#txtorganizationType").append(organizationTypeName);
        $('#uploadFileTable').attr("style", "diplay:block");
        $('#PopuporganizationType').dialog("close");
    }
    </script>
</asp:Content>


<asp:Content ContentPlaceHolderID="ContentBody" ID="ContentTypePopupBody" runat="server">
     <%= Html.RenderTree<EntityTypeBase, Guid>("browser", "tipoorg", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.SelectedOrganizationType, Model.RootParents, c => ("<a href=\"javascript:ClosePopup('" + c.Id + "','" + c.Name.SingleString.RemoveQuotes() + "');\">" + c.Name.SingleString + "</a>"))%>   
</asp:Content>

