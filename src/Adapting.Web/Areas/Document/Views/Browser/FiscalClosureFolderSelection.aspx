<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Common.Util"%>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<FolderFormViewModel>" %>
    
<asp:Content ContentPlaceHolderID="ContentBody" ID="FolderPopupBody" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/jquery-ui-treeview.js"),
                    Url.Content("~/Content/JavaScript/jquery.treeview.async.js")
                    )%>
    
    <script type="text/javascript">
        function toggleElement(elem) {
            config = new Object();
            config.url = AppConfig.baseUrl + "Document/Browser/GetChildFiscalClosureBrowser?browserHasCaseFolders=false";

            if ($(elem).hasClass("hasChildren")) {
                var childList = $(elem).removeClass("hasChildren").find("ul");
                childList.empty();
                
                load(config, $(elem).attr("id"), childList, $(elem));
            }
        }

        $("#popupbrowser a").live("click", function () {            
            var id = $(this).parents("li").attr("id");
            var name = $(this).text();
            ClosePopup(id, name);
            $("#popupbrowser a").die();
            return false;
        });
                
        function ClosePopup(folderId, folderName) {
            var selected = false;
            
            elems = $("#folders").val();
            velems = elems.split(",");

            jQuery.each(velems, function (i, val) {
                
                if (val == folderId) {
                    selected = true;
                }
            });

            if (!selected) {
                var selectedsdiv = $("#Permisosseleccionados").find(".picker-target-list");

                var out = [];
                out[0] = '<span ';
                out[1] = 'id="target-' + folderId;
                out[2] = '" class="row" >' + folderName + ' </span> ';

                var selectedIds = $("#folders").val();

                selectedIds = selectedIds + folderId + ",";

                $("#folders").val(selectedIds);

                selectedsdiv.append(out.join(''));

            }
            else {
                var message = '<%=Html.Resource("Document, FolderIsAlreadySelected") %>';

                alert(message);
            }

            $('#PopupFolderSelection').dialog("close");
        }
    </script>
    
    <%= Html.RenderFolderTree("popupbrowser", "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.RootFolders, c => ("<a href=\"javaScript:ClosePopup('" + c.Id + "','" + c.Name.RemoveQuotes() + "'); \">" + c.Name + "</a>"), Model.UnlinkedFolders, e => (e.Name))%>   
    
</asp:Content>