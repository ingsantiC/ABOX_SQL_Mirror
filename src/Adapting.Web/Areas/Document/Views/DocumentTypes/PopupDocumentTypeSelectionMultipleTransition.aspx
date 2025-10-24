<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentTypeFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Common.Util"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<asp:Content ContentPlaceHolderID="ScriptSetup" ID="documentTypeScripts" runat="server">

    <%=Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "BrowserDocumentTypeLib.js" }).Join().Compress().Render()%>

    <script type="text/javascript">

        $("#popupbrowser a").live("click", function () {
            var id = $(this).parents("li").attr("id");
            var name = $(this).text();
            ClosePopup(id, name);
            return false;
        });

        function ClosePopup(typeId, typeName) {
            $("#hDocumentTypeId").val(typeId);
            $("#txthDocumentTypeId").empty();
            $("#txthDocumentTypeId").append(typeName);
            $('#uploadFileTable').attr("style", "diplay:block");
            $('#PopuphDocumentTypeId').dialog("close");

            fillDropDownTransitions(typeId);
            $("#transitions").show();
        }
    </script>

</asp:Content>

<asp:Content ContentPlaceHolderID="ContentBody" ID="ContentTypePopupBody" runat="server">
    <%=Html.Hidden("ShowDocumentTypesCodeInTree",true) %>

    <%=Html.DocumentTypeRenderTree("popupbrowser", 
                                    "tipodoc", 
                                    "filetree treeview-famfamfam", 
                                    GlobalSettings.Current.ExplorerMaxLevelEntityType, 
                                    Model.SelectedItem, 
                                    Model.RootDocumentTypes, 
                                    c => ("<a href=\"javascript:ClosePopup('" + c.Id + "','" + c.Name.SingleString.RemoveQuotes() + "');\"> " + c.Name.SingleString + " - " + c.Code + "") + "</a>")%>       

</asp:Content>
