<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Common.Util"%>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.FolderFormViewModel>" %>

<%@ Import Namespace="Adapting.Document.Helpers" %>

<asp:Content ContentPlaceHolderID="ContentBody" ID="Content1" runat="server">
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
            $("#hFolderId").val(folderId);
            $("#txthFolderId").empty();
            $("#txthFolderId").append(folderName);
            $('#PopuphFolderId').dialog("close");
            ChangeCode(folderId, "");
        }
    </script>

    <%= Html.RenderFolderTree("popupbrowser", "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.RootFolders, c => ("<a href=\"javaScript:ClosePopup('" + c.Id + "','" + c.Name.RemoveQuotes() + "'); \">" + c.Name + "</a>"), Model.UnlinkedFolders, n => (n.Name), Model.ExcludeFolders, Model.Item, e=> e.Name)%>
    <%=Html.Hidden("browserHasCaseFolders", true)%>
</asp:Content>
