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
        
        function getParameterByName(name) {
            name = name.replace(/[\[]/, "\\[").replace(/[\]]/, "\\]");
            var regex = new RegExp("[\\?&]" + name + "=([^&#]*)"),
                results = regex.exec(window.location.href);
            return results == null ? "" : results[1].replace(/\+/g, " ");
        }

        function ClosePopup(typeId, typeName) {
            $("#hCaseFolderTypeId").val(typeId);
            $("#txthCaseFolderTypeId").empty();
            $("#txthCaseFolderTypeId").append(typeName);
            $('#uploadFileTable').attr("style", "diplay:block");
            $('#PopuphCaseFolderTypeId').dialog("close");

            if ($("#OldCaseFolderTypeId").val() != $("#hCaseFolderTypeId").val()) {

                if ($("#quickNew").val() == "True") {

                    var url = window.location.pathname;
                    var param = window.location.search;

                    if (url.endsWith("QuickSave")) {
                        url = url.replace("QuickSave", "QuickNew");
                    }

                    if ($("#hCaseFolderTypeId").val() != null) {
                        url = url + "?hCaseFolderTypeId=" + $("#hCaseFolderTypeId").val();
                    }

                    if ($('#hFolderId').val()) {
                        url = url + "&hFolderId=" + $('#hFolderId').val();
                    }

                    if ($("#GoUrl").val() != null) {
                        url = url + "&GoUrl=" + getParameterByName('GoUrl');
                    }

                    if ($("#hDocumentToMoveId").val() != null) {
                        url = url + "&hDocumentToMoveId=" + getParameterByName('hDocumentToMoveId');
                    }

                    if (param != "") {
                        var array = param.split('&');
                        urlParam = "";
                        let field = array.filter(e => e.includes("field")).toString();
                        if (field != "") {
                            var re = /,/g;
                            field = field.replace(re, "&")
                            alert(field)

                            window.location = url + "&" + field;
                        }
                        else {
                            window.location = url;
                        }
                    }
                    else {
                        window.location = url;
                    }
                    window.location = url;
                } else {


                    var completePath = AppConfig.baseUrl + "Document/CaseFolders/OnChangeType/";

                    $.ajax({
                        type: 'post',
                        url: completePath,
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        data: '{ entityTypeId: "' + $("#hCaseFolderTypeId").val() + '", folderId: "' + $('#hFolderId').val() + '", entityTypeName: "' + $('#entityTypeName').val() + '"}',

                        success: function(data) {
                            $("input[name*='title'][type='text']").val(data.entityTypeName);
                            $("#cfCode").text(data.code);
                            $("#code").val(data.code);

                            $("#formMetadata").html(data.mandatoryMetadatas);
                        }
                    });


                    $("#OldCaseFolderTypeId").val($("#hCaseFolderTypeId").val());
                }
            }
            
            if ($("#quickNew").length == 0 || $("#quickNew").val() == "False" || $("#quickNew").val() == false) {
                ChangeCode(null, typeId);
                SetInitialState();   
            }
        }
    </script>
</asp:Content>

<asp:Content ContentPlaceHolderID="ContentBody" ID="ContentTypePopupBody" runat="server">

<%= Html.CaseFolderTypeRenderTree("popupbrowser", 
                                          "tipodoc", 
                                          "filetree treeview-famfamfam", 
                                          GlobalSettings.Current.ExplorerMaxLevelEntityType, 
                                          Model.SelectedItem, 
                                          Model.RootCaseFolderTypes, 
                                          c => ("<a href=\"javascript:ClosePopup('" + c.Id + "','" + c.Name.SingleString.RemoveQuotes() + "');\">" + c.Name.SingleString) + "</a>")%>   

</asp:Content>
