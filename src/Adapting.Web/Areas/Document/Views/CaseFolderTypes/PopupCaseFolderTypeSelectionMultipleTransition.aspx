<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.CaseFolderTypeFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Common.Util" %>

<asp:Content ContentPlaceHolderID="ScriptSetup" ID="documentTypeScripts" runat="server">
   <%= Html.AddScript(Url.Content("~/Content/Javascript/jquery-ui-treeview.js"),
                      Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
                      Url.Content("~/Content/JavaScript/BrowserCaseFolderTypeLib.js"))%> 

    <script type="text/javascript">

        $("#popupbrowser a").live("click", function () {
            var id = $(this).parents("li").attr("id");
            var name = $(this).text();
            ClosePopup(id, name);
            return false;
        });

        function ClosePopup(typeId, typeName) {
            $("#hCaseFolderTypeId").val(typeId);
            $("#txthCaseFolderTypeId").empty();
            $("#txthCaseFolderTypeId").append(typeName);
            $('#uploadFileTable').attr("style", "diplay:block");
            $('#PopuphCaseFolderTypeId').dialog("close");

            fillDropDownTransitions(typeId);
            $("#transitions").show();
        }
    </script>
</asp:Content>

<asp:Content ContentPlaceHolderID="ContentBody" ID="ContentTypePopupBody" runat="server">
<%=Html.Hidden("ShowCaseFolderTypesCodeInTree",true) %>

<%= Html.CaseFolderTypeRenderTree("popupbrowser",
                                          "tipodoc", 
                                          "filetree treeview-famfamfam", 
                                          GlobalSettings.Current.ExplorerMaxLevelEntityType, 
                                          Model.SelectedItem, 
                                          Model.RootCaseFolderTypes, 
                                          c => ("<a href=\"javascript:ClosePopup('" + c.Id + "','" + c.Name.SingleString.RemoveQuotes() + "');\"> " + c.Name.SingleString + " - " + c.Code + "") + "</a>")%>   

</asp:Content>
