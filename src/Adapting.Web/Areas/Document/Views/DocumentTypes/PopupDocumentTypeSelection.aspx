<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentTypeFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Common.Util"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<asp:Content ContentPlaceHolderID="ScriptSetup" ID="documentTypeScripts" runat="server">
<%=Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "BrowserDocumentTypeLib.js" }).Join().Compress().Render()%>
    
    <script type="text/javascript">
        $("#popupbrowserdoctype a").live("click", function () {
            var id = $(this).parents("li").attr("id");
            var name = $(this).text();
            ClosePopup(id, name);
            return false;
        });

        function GetFolderId() {
            $.ajax({
                url: AppConfig.baseUrl + 'Document/DocumentTypes/GetFolderId',
                type: 'post',
                dataType: 'json',
                data: 'typeId=' + $("#hDocumentTypeId").val(),
                success: function (data) {
                    $("#hFolderId").val(data);
                }
            });
        }

        function ClosePopup(typeId, typeName) {
            $("#hDocumentTypeId").val(typeId);
            $("#txthDocumentTypeId").empty();
            $("#txthDocumentTypeId").append(typeName);
            $('#uploadFileTable').attr("style", "diplay:block");
            $('#PopuphDocumentTypeId').dialog("close");

            if ($("#folderInURL").val() == 'False') {
                GetFolderId();
            }

            SetInitialState();

            $('#value_EntityType').val(typeId);
            
            var completePath = AppConfig.baseUrl + "Document/DocumentTypes/GetDocumentType/";
            var codeDocType = "";
                var promise = $.ajax({
                type: 'post',
                url: completePath,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: '{ docTypeId: "' + typeId + '"}',

                success: function (data) {
                    if (data != "") {
                        if (data.isLocked != true) {
                            $("#imgLocked").hide();
                        } else {
                            $("#imgLocked").show();
                        }
                        if ($("#casefolderElementEdit").length != 0) {
                            $("#name").val(data.name);
                            codeDocType = data.code;
                            $("#description").val(data.description);
                        }
                        
                        if ($("#NewDocumentTypeImage").length != 0) {
                            $("#NewDocumentTypeImage").empty();
                            if (data.image != null) {
                                $("#NewDocumentTypeImage").append('<img src="' + AppConfig.baseUrl + 'File/GetFile/' + data.image + '?repository=' + data.repository + '" alt="' + data.name + '" title="' + data.name + '" id="' + data.image + '" width="16">');
                            } 
                        }
                    }
                }
                });
                promise.then(function () {
                    if(codeDocType != "") {
                        $.ajax({
                            type: 'post',
                            url: AppConfig.baseUrl + "Document/CaseFolderElements/GetNewCodeForDocumentType/",
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            data: '{ documentTypeCode: "' + codeDocType + '"}',

                            success: function (data) {
                                if (data != "") {
                                    if ($("#casefolderElementEdit").length != 0) {
                                        $("#code").val(data);
                                    }
                                }
                            }
                        });
                    }
            });
        }

    </script>

</asp:Content>

<asp:Content ContentPlaceHolderID="ContentBody" ID="ContentTypePopupBody" runat="server">
    <%=Html.Hidden("hasExcludedDocumentTypes", true)%>
    <%=Html.Hidden("documentTypeId",Model.SelectedItem!=null ? Model.SelectedItem.Id.ToString() : string.Empty)%>
    <%=Html.Hidden("ShowDocumentTypesCodeInTree",true) %>

    <%=Html.DocumentTypeRenderTree("popupbrowserdoctype",
                                    "tipodoc", 
                                    "filetree treeview-famfamfam", 
                                    GlobalSettings.Current.ExplorerMaxLevelEntityType, 
                                    Model.SelectedItem, 
                                    Model.RootDocumentTypes, 
                                    c => ("<a href=\"javascript:ClosePopup('" + c.Id + "','" + c.Name.SingleString.RemoveQuotes() + "');\"> " + c.Name.SingleString + " - " + c.Code + "") + "</a>", 
                                    Model.LockedDocumentTypes, 
                                    e => (string.Format("{0} - {1}", e.Name.SingleString, e.Code)),Model.ModeType)%>

</asp:Content>
