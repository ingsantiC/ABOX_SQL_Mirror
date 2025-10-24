<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentTypeFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Common.Util"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<asp:Content ContentPlaceHolderID="ScriptSetup" ID="documentTypeScripts" runat="server">

    <%=Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "BrowserDocumentTypeLib.js" }).Join().Compress().Render()%>

    <script type="text/javascript">

        $("#popupbrowser a").live("click", function () {
            
            var id = $(this).parents("li").attr("id");
            var name = $(this).text();
            ClosePopup(id, name);
            
            return false;
            
        });

        function getParameterByName(name) {
            name = name.replace(/[\[]/, "\\[").replace(/[\]]/, "\\]");
            var regex = new RegExp("[\\?&]" + name + "=([^&#]*)"),
                results = regex.exec(window.location.href);
            return results == null ? "" : results[1].replace(/\+/g, " ");
        }

        function ClosePopup(typeId, typeName) {
            $("#hDocumentTypeId").val(typeId);
            $("#txthDocumentTypeId").empty();
            $("#txthDocumentTypeId").append(typeName);
            $('#uploadFileTable').attr("style", "diplay:block");
            $('#PopuphDocumentTypeId').dialog("close");
            
            if ($("#OldDocumentTypeId").val() != $("#hDocumentTypeId").val()) {
                if ($("#quickNew").val() == "True") {
                    var url = window.location.pathname;
                    var param = window.location.search;

                    if (url.endsWith("QuickSave"))
                    {
                        url = url.replace("QuickSave", "QuickNew");
                    }
                    if ($("#hDocumentTypeId").val() != null) {
                        url = url + "?hDocumentTypeId=" + $("#hDocumentTypeId").val();
                    }

                    if ($('#hFolderId').val()) {
                        url = url + "&hFolderId=" + $('#hFolderId').val();
                    }

                    if ($('#mode').val()) {
                        url = url + "&mode=" + $('#mode').val();
                    }
                    
                    if ($("#Holder").val() != null) {
                        url = url + "&Holder=" + $("#Holder").val();
                    }
                    
                    if ($("#caseFolderId").val() != null) {
                        url = url + "&caseFolderId=" + $("#caseFolderId").val();
                    }
                    
                    if ($("#caseFolderElementId").val() != null) {
                        url = url + "&caseFolderElementId=" + $("#caseFolderElementId").val();
                    }
                    
                    if ($("#GoUrl").val() != null) {
                        url = url + "&GoUrl=" + getParameterByName('GoUrl');
                    }

                    if ($("#multipleCreate").val() != null) {
                        url = url + "&multipleCreate=" + $("#multipleCreate").val();
                    }

                    if (param != "") {
                        var array = param.split('&');
                        urlParam = "";
                        let field = array.filter(e => e.includes("field")).toString();
                        if (field != "") {
                            var re = /,/g;
                            field = field.replace(re, "&")
                            window.location = url + "&" + field;
                        }
                        else {
                            window.location = url;
                        }
                    }
                    else {
                        window.location = url;
                    }
                    
                } else {


//Se quita el refrescar por ajax ya que algunos metadatos contienen scripts que no se ejecutan al cambiar dinamicamente los metadatos por ajax

                    var completePath = AppConfig.baseUrl + "Document/Documents/OnChangeType/";

                    $.ajax({
                        type: 'post',
                        url: completePath,
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        data: '{ entityTypeId: "' + $("#hDocumentTypeId").val() + '", registryMode: "' + $('#mode').val() + '", folderId: "' + $('#hFolderId').val() + '", entityTypeName: "' + $('#entityTypeName').val() + '"}',

                        success: function(data) {
                            $("input[name*='title'][type='text']").val(data.entityTypeName);
                            $("#docCode").text(data.code);
                            $("#code").val(data.code);

                            if (data.onlyForms == true) {
                                $("#selectFile").hide();
                                $("#message").text("El anexo principal no es requerido o será generado a través de un formulario");
                            } else {
                                $("#selectFile").show();
                                $("#message").text("");
                            }

                            if (data.isVersionable == true) {
                                $("#versionTr").show();
                                $("#versionTextBox").attr('value', '1.0');
                            } else {
                                $("#versionTextBox").attr('value', '');
                                $("#versionTr").hide();
                            }

                            $("#formMetadata").html(data.mandatoryMetadatas);
                        }
                    });

                    $("#OldDocumentTypeId").val($("#hDocumentTypeId").val());
                }
            }
        }

    </script>

</asp:Content>

<asp:Content ContentPlaceHolderID="ContentBody" ID="ContentTypePopupBody" runat="server">
    <%=Html.Hidden("hasExcludedDocumentTypes", true)%>
    <%=Html.Hidden("ShowDocumentTypesCodeInTree",true) %>


    <%=Html.DocumentTypeRenderTree("popupbrowser", 
                                    "tipodoc", 
                                    "filetree treeview-famfamfam", 
                                    GlobalSettings.Current.ExplorerMaxLevelEntityType, 
                                    Model.SelectedItem, 
                                    Model.RootDocumentTypes, 
                                    c => ("<a href=\"javascript:ClosePopup('" + c.Id + "','" + c.Name.SingleString.RemoveQuotes() + "');\"> " + c.Name.SingleString + " - " + c.Code + "") + "</a>", 
                                    Model.LockedDocumentTypes, 
                                    e => (string.Format("{0} - {1}", e.Name.SingleString, e.Code)), 
                                    Model.ModeType)%>

</asp:Content>
