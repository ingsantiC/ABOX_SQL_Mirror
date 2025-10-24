<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<BrowserViewModel>" %>

<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>


<asp:Content ContentPlaceHolderID="ScriptSetup" ID="ScriptSetup" runat="server">
    
    <%=Html.Include().Scripts(new[] { "BrowserFolderLib.js", 
                                      "ListFunctions.js",
                                      "adapting.common.js", 
                                      "adapting.extensions.popups.folder-selection-with-filter.js" 
                                    }).Join().Compress().Render()%>  

 <script type="text/javascript">
    function addFolderByCode() {
            
            var documentExactCode = $('#exactFolderCode').val();
            
            $.ajax({
                
                type: "POST",
                url: AppConfig.baseUrl + "Document/Folders/GetSimpleFolder",
                data: "code=" + documentExactCode,
                
                success: function (data) {
                    var chkId = data.id,
                            selectedsdiv,
                            chkIdSelector = $('#' + chkId);
                    if (data != "") {
                        if ($('#FolderSelection_' + chkId).length == 0) {
                            chkIdSelector.attr("checked", true);
                            chkIdSelector.closest("tr").addClass("gridrow_selected");
                            selectedsdiv = $('#Single-picker-target-list');
                                selectedsdiv.empty();
                                selectedsdiv.append('<span class="row" id="' + chkId + '" >' + data.name + ' </span> ');
                            }
                        }
                    }
                });
    }
 </script>
</asp:Content>

<asp:Content ContentPlaceHolderID="ContentBody" ID="BodyContent" runat="server">
    <div id="Ccontenidocontenidopopup">
        <div id="Ctextocontenido">
            <h5>Escribir codigo de carpeta</h5>
        </div>
        <div>
             <%=Html.TextBox("exactFolderCode", "", new {style = "margin-left: 8px;", placeholder = "Codigo de carpeta"})%>
            <%=Html.HelpTooltip("Sensible a mayusculas",200,false,"popuptooltip","texto del popup") %>
        <input type="submit" name="addExactCode" onclick="javaScript: addFolderByCode();" class="ui-button ui-widget ui-state-default ui-corner-all ui-button-text-only" value="Buscar"/> 
         </div>
    </div>
    </br>
    <div id="Popupseleccionados">
                <div id="Single-picker-target-list" class="picker-target-list">
                    <% if (Model.folderMetaDefault.Any()){%>
                    <span class="row" id="_<%=Model.folderMetaDefault.FirstOrDefault().Key %>" > <%=Model.folderMetaDefault.FirstOrDefault().Value%>  </span>
                    <%}%>
                </div>
            </div>
</asp:Content>
