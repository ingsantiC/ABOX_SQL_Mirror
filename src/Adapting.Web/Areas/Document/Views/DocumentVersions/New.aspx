<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.VersionFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
	<%= Html.Include().Scripts(new[] { "SwfUploadFunctions.js" }).Join().Compress().Render()%>
    <script type="text/javascript">

        $(document).ready(function () {
            $("#versionTextBox").attr("disabled", "disabled");
            $('input#checkSelectFromExistentDocument').change(function () {
                if ($(this).attr('checked')) {
                    $('#divFileProgressContainer').empty();
                    $('#selectFromExistentFileArea').show();
                    $('#uploadFileArea').hide();
                }
                else {
                    $('#selectFromExistentFileArea').hide();
                    $('#existentDocumentId').val('');
                    $('#selectedExistentDocument').html('');
                    $('#uploadFileArea').show();
                    $('#Cencabezadocontenido>#message.message-version-warning').remove();
                }
            }).trigger('change');
        });

        function okPopupSelectDocumentToVersion(currentPopup) {
            var selectedElements = currentPopup.find('.picker-target-list .row'),
                            selectedElement,
                            selectedRawElement,
                            selectedElementRawId,
                            selectedElementId,
                            createVersionFromExistingDo;
            if (selectedElements && selectedElements.length > 0) {
                selectedElement = $(selectedElements[0]);
                selectedElementRawId = selectedElement.attr('id');
                if (selectedElementRawId) {
                    selectedElementId = selectedElementRawId.replace(/^target-DocumentSingleSelection_/g, '');
                    $('#existentDocumentId').val(selectedElementId);
                    $('#selectedExistentDocument').html('(<a href="/Document/Documents/Show/' + selectedElementId + '">' + selectedElement.html() + '</a>)');
                    $('#Cencabezadocontenido>#message').remove();
                    var message = '<%=Html.Resource("Messages, DocumentReferenciaVersionDataWillBeLost",new object[]{"_word_"}) %>';
                    message=message.replace('_word_', selectedElement.html());
                    $('#Cencabezadocontenido').prepend('<div style="" id="message" class="warning Cmessage message-version-warning">' + message + '</div>');   
                }
            }
        }

        function DisableVersionType(value) {
            if (value != "manual") {
                $("#versionTextBox").attr("disabled", "disabled");
            } else {
                $("#versionTextBox").removeAttr("disabled");
            }
        }
    </script>
    <style>        
        td.tcolumna1{
            width: 90px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="LocationWrapper" runat="server">
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.LatestVersion.Folder, false) %>
    </div>
    
    <% Html.RenderPartial("Document", "DocumentHeader", Model.LatestVersion); %>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>

    <%using (Html.BeginForm("Save", "DocumentVersions", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
      {%>      
    <div id="tabBasicData" class="tab-content">            
        <%= Html.Hidden("versionSerieId", Model.LatestVersion.VersionSerieId)%>       
        
        <table>  
            <tr>
                <th colspan="2"><%= Html.Resource("Core, NewF") %> <%= Html.Resource("Document, Version") %></th>
            </tr>
            <tr>
                <td class="tcolumna2" colspan="2">
                    <%= Html.RadioButton("versionType", "minor",true,new {@onchange="DisableVersionType(this.value)"}) %> <strong><%= Html.Resource("Document, minorVersion") %> (0.1, 0.2...)</strong>
                </td>
            </tr>
            <tr>
                <td class="tcolumna2" colspan="2">
                   <%= Html.RadioButton("versionType", "major",new {@onchange="DisableVersionType(this.value)"}) %> <strong><%= Html.Resource("Document, majorVersion") %> (1.0, 2.0...)</strong>
                </td>
            </tr>
            <tr>
                <td class="tcolumna2" colspan="2">
                   <%= Html.RadioButton("versionType", "anonimo",new {@onchange="DisableVersionType(this.value)"}) %> <strong><%= Html.Resource("Document, AnonimoVersion") %> (1, 2...)</strong>
                    <%= Html.HelpTooltip("AnonimoVersionTip", 0)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.RadioButton("versionType", "manual", false, new { style = "float: left;margin-top: 4px;", @onchange="DisableVersionType(this.value)" })%><%= Html.Resource("Document, version")%>                    
                    <%= Html.HelpTooltip("WrongVersion", 0)%>
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("versionTextBox")%>
                    <%=Html.ValidationMessage("version")%> 
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Description") %></td>
                <td class="tcolumna2"><%= Html.TextArea("versionDetail", new { cols = "40"})%></td>
            </tr>
        </table>                               
        
        <br />

        <table>
            <tr>
                <td>
                <%=Html.CheckBox("checkSelectFromExistentDocument", Model.IsExistentDocument, new { style = "margin-right: 5px;" })%> <strong>Documento Existente</strong>
                </td>
            </tr>
            <tr>
                <td>
                    <span id="selectFromExistentFileArea" style="display:none;">
                    <%=Html.Hidden("existentDocumentId") %>
                    <%=Html.SimplePopUp("popupSelectDocument", Html.Button("newVersion2", "Documento existente", HtmlButtonType.Button, "simplePopup.open('popupSelectDocument')")
                                                 , new
                                                       {
                                                           Height = 600,
                                                           Width = 900,
                                                           Title = Html.Resource("Document, SelectDocumentToVersion"),
                                                           Modal=false,
                                                           UrlToLoad =
                                                       Url.Action("Explore",
                                                                        "Browser", new { prefix = "DocumentSingleSelection", popupMultiResult = false, relationsPopup = false, popupResult=true }),
                                                           OkFunction = "okPopupSelectDocumentToVersion(currentPopup);"
                                                       })%>
                        <span id="selectedExistentDocument"></span>
                        <%= Html.ValidationMessage("errorMsgExistentDocument") %>
                    </span>
                </td>
             </tr>
        </table>
        
        <div id="uploadFileArea">
        <%= Html.ValidationMessage("errorMsg") %>
            <% Html.RenderPartial("Document", "UploadFile", Model.UploadFileForm); %>
        </div>    

    </div>
        
    <div id="Caccionesficha">
         <%= Html.AntiForgeryToken() %>
         <%= Html.SubmitButton("submit", Html.Resource("Core, Save")) %>            
         <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", "DocumentVersions", new { itemId = Model.LatestVersion.Code }, null)%>
    </div>

    <%} %>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
