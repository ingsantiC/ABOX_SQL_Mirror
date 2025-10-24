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
        $("#popupbrowser a").live("click", function() {
            var id = $(this).parents("li").attr("id");
            var name = $(this).text();            
            ClosePopup(id, name);
            return false;
        });

        function GetFolderId() {
            $.ajax({
                url: AppConfig.baseUrl + 'Document/CaseFolderTypes/GetFolderId',
                type: 'post',
                dataType: 'json',
                data: 'typeId=' + $("#hCaseFolderTypeId").val(),
                success: function (data) {
                    $("#hFolderId").val(data);
                }
            });
        }

        function ClosePopup(typeId, typeName) {
            $("#hCaseFolderTypeId").val(typeId);
            $("#txthCaseFolderTypeId").empty();
            $("#txthCaseFolderTypeId").append(typeName);
            $('#uploadFileTable').attr("style", "diplay:block");
            $('#PopuphCaseFolderTypeId').dialog("close");
            if ($("#folderInURL").val() == 'False') {
                GetFolderId();
            }

            SetInitialState();

            $('#value_EntityType').val(typeId);

            
            var completePath = AppConfig.baseUrl + "Document/CaseFolderTypes/GetCaseFolderType/";

            $.ajax({
                type: 'post',
                url: completePath,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: '{ casefolderTypeId: "' + typeId + '"}',

                success: function (data) {
                    if (data != "") {
                        if (data.isLocked != true) {
                            $("#imgLocked").hide();
                        } else {
                            $("#imgLocked").show();
                        }

                        if ($("#NewCaseFolderTypeImage").length != 0) {
                            $("#NewCaseFolderTypeImage").empty();
                            if (data.image != null) {
                                $("#NewCaseFolderTypeImage").append('<img src="' + AppConfig.baseUrl + 'File/GetFile/' + data.image + '?repository=' + data.repository + '" alt="' + data.name + '" title="' + data.name + '" id="' + data.image + '" width="16">');
                            } else {
                                $("#NewCaseFolderTypeImage").append("<img src=\"/Content/Images/emptycasefolder_small.png\" alt=\"" + data.name + "\" title=\"" + data.name + "\" width=\"16\">");
                            }
                        }
                    }
                }
            });
        }

    </script>
</asp:Content>

<asp:Content ContentPlaceHolderID="ContentBody" ID="ContentTypePopupBody" runat="server">
    <%=Html.Hidden("hasExcludedCaseFolderTypes", true)%>
    <%=Html.Hidden("caseFolderTypeId", Model.SelectedItem == null ? Guid.Empty : Model.SelectedItem.Id)%>
    <%=Html.Hidden("ShowCaseFolderTypesCodeInTree",true) %>

    <%= Html.CaseFolderTypeRenderTree("popupbrowser",
                                              "tipodoc",
                                              "filetree treeview-famfamfam",
                                              GlobalSettings.Current.ExplorerMaxLevelEntityType,
                                              Model.SelectedItem, 
                                              Model.RootCaseFolderTypes, 
                                              c=>("<a href=\"javascript:ClosePopup('" + c.Id + "','" + c.Name.SingleString.RemoveQuotes() + "');\"> " + c.Name.SingleString + " - "+ c.Code + "") + "</a>",
                                              Model.LockedCaseFolderTypes,
                                              e => (string.Format("{0} - {1}", e.Name.SingleString, e.Code)))%>
</asp:Content>
