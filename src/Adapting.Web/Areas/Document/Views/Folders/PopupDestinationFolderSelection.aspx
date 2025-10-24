<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<FolderFormViewModel>" %>

<asp:Content ContentPlaceHolderID="ContentBody" ID="FolderPopupBody" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/jquery-ui-treeview.js"),
                     Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
                     Url.Content("~/Content/JavaScript/BrowserFolderLib.js"))%>
    <script type="text/javascript">

        $("#popupbrowser a").live("click", function() {
            var id = $(this).parents("li").attr("id");
            var name = $(this).text();
            ClosePopup(id, name);
            return false;
        });

        function ClosePopup(folderId, folderName) {
            $("#destinationFolder").val(folderId);
            $("#form").submit();

            $("#popupbrowser a").click(function() {
                //Protección para clicks repetidos.
                return false;
            });
        }
    </script>
    <%= Html.RenderFolderTree("popupbrowser", "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.RootFolders, c => ("<a href=\"javaScript:ClosePopup('" + c.Id + "','" + c.Name.RemoveQuotes() + "'); \">" + c.Name + "</a>"), Model.UnlinkedFolders, e => (e.Name), Model.ExcludeFolders, Model.Item, c=>c.Name, true)%>
    <%=Html.Hidden("browserHasCaseFolders", true)%>
</asp:Content>
