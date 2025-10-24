<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.FolderFormViewModel>" %>

<asp:Content ContentPlaceHolderID="ScriptSetup" ID="ScriptSetup" runat="server">
    <%=Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "BrowserFolderLib.js" }).Join().Compress().Render()%>
</asp:Content>
<asp:Content ContentPlaceHolderID="ContentBody" ID="ContentBody" runat="server">
    <script type="text/javascript">
        var labelName = '<%=Model.LabelName %>';

        $("#popupbrowser" + labelName + " a").live("click", function () {
            var id = $(this).parents("li").attr("id");
            var name = $(this).text();
            ClosePopup(id, name);
            return false;
        });

        function ClosePopup(folderId, folderName) {



            $("#" + labelName).val(folderId);
            $("#txt" + labelName).empty();
            $("#txt" + labelName).append(folderName);
            $('#Popup' + labelName).dialog("close");
        }
    </script>
    <%= Html.RenderFolderTree("popupbrowser"+Model.LabelName, "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.RootFolders, c => ("<a href=\"javaScript:ClosePopup('" + c.Id + "','" + c.Name.RemoveQuotes() + "'); \">" + c.Name + "</a>"), Model.UnlinkedFolders, n => (n.Name), Model.ExcludeFolders, Model.Item, c => c.Name)%>
    <%=Html.Hidden("browserHasCaseFolders", true)%>
</asp:Content>
