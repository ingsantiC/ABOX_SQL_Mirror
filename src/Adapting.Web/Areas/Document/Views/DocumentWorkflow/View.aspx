<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<DocumentWorkflowFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
	<%= Html.AddScript(Url.Content("~/Content/Javascript/TabFunctions.js"),
             Url.Content("~/Content/Javascript/PopupLib.js"),
             Url.Content("~/Content/Javascript/PopupLinkLib.js"),
             Url.Content("~/Content/Javascript/PopupSelectFolderLib.js"),
             Url.Content("~/Content/Javascript/workflow-tooltip.js"),
             Url.Content("~/Content/Javascript/PopupRebuildDocumentLib.js"))%>
    
     <script type="text/javascript">
         $(document).ready(function () {
             //Generar etiquetas
             var a = $('#Cmenu1>div[class=Cacciones]').find('a[href*="/Tags/CreateLabel/"]');
             a.click(function (e) {
                 e.preventDefault();
                 $("#popupLabelOptions").dialog("open");
                 document.getElementById('ui-dialog-title-popupLabelOptions').innerHTML = 'Etiqueta nuevo radicado';
             });
             //Fin generar etiquetas

             //Se añade separador para distingir los botones propios de la vista workflow y los de Datos básicos.
             var mainButon = $("button[name='ResetWorkflowButton']");
             if (mainButon.length > 0) { mainButon.after(" | ") };

             function detectIEEdge() {
                 var ua = window.navigator.userAgent;

                 var msie = ua.indexOf('MSIE ');
                 if (msie > 0) {
                     // IE 10 or older => return version number
                     return parseInt(ua.substring(msie + 5, ua.indexOf('.', msie)), 10);
                 }

                 var trident = ua.indexOf('Trident/');
                 if (trident > 0) {
                     // IE 11 => return version number
                     var rv = ua.indexOf('rv:');
                     return parseInt(ua.substring(rv + 3, ua.indexOf('.', rv)), 10);
                 }

                 var edge = ua.indexOf('Edge/');
                 if (edge > 0) {
                     // Edge => return version number
                     return parseInt(ua.substring(edge + 5, ua.indexOf('.', edge)), 10);
                 }

                 // other browser
                 return false;
             }

             if (detectIEEdge()) {
                 var container = document.querySelector("#SimulationContainer");
                 if (container) {
                     container.style.display = 'none';
                 }
             }
         });
     </script>

    <!--Generar etiquetas-->
    <%= Html.DrawPopupLabelOptions("popupLabelOptions", 
        "(function(firstPosition,elementsAmount,printers){ "+
            "var action='"+Url.Action("CreateLabel", "CustomTags", new { area = "Network", Id = Model.Item.Code, entity = "document"})+"';"+
            "if(action.indexOf(\"?\")!=-1){"+
                    "action+=\"&firstPosition=\"+firstPosition+\"&elementsAmount=\"+elementsAmount+\"&printers=\"+printers" +
            "}else{"+
                    "action+=\"?firstPosition=\"+firstPosition+\"&elementsAmount=\"+elementsAmount+\"&printers=\"+printers" +
            "}"+
            "window.location.href = action;"+
             "$('#popupLabelOptions').dialog('close');" +
            "return true;"+
        "})",
         "function(){$('#popupLabelOptions').dialog('close');}", true, true)%>
    <!--Fin generar etiquetas -->

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="LocationWrapper" runat="server">           
       
        <div id="Ubicacion">
            <label><%= Html.Resource("Document, Location") %>: </label>
            <%= Html.SmartBrowser("smartBrowser", Model.Item.Folder, false)%>
        </div>
        <% Html.RenderPartial("Document", "DocumentHeader", Model.Item); %>
                    
</asp:Content>

<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">
        <% if(((DocumentType)Model.Item.EntityType).FormTemplates.Count == 1 )
       {
           var firstOrDefault = ((DocumentType) Model.Item.EntityType).FormTemplates.FirstOrDefault();
           if (firstOrDefault != null)
               %>
               <%=Html.Hidden("DocumentFormTemplate", firstOrDefault.Id.ToString())%>
    <%}%>

    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%= Html.Hidden("Code", Model.DocumentCode)%>
    <%= Html.Hidden("hDocumentTypeId", Model.Item.EntityType != null ? Model.Item.EntityType.Id : Guid.Empty)%>
    <%= Html.Hidden("version", Model.Item.VersionLabel)%>
    <%= Html.Hidden("currentFolder", Model.Item.Folder.Id)%>
    
<div id="tabBasicData" class="tab-content">
<%using (Html.BeginForm("View", "DocumentWorkflow", FormMethod.Get, new { id = "form", name = "form" }))
{%>           
        <%= Html.Hidden("destinationFolder", "") %>
        <%= Html.Hidden("currentFolder", Model.Item.Folder.Id)%>
        <%= Html.Hidden("ids_check", Model.Item.Id)%>
    
    <%= Html.Hidden("currentEnvironmentFolder", Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id)%>
    
                      <% if (Model.CanChangeDocumentTypeOnHolder)
                                                {%>
                    <%= Html.Hidden("changeDocumentTypeFromHolder", true) %>
            <% } else
                                                { %>
                    <%= Html.Hidden("changeDocumentTypeFromHolder", false) %>
            <% } %>

            <%= Html.Hidden("hHoldersId")%>
            <%= Html.Hidden("hholdersReference")%>
    
    <div id="SimulationContainer" style="width:99.5%; height:600px; border: solid 2px #52B415;">
        <%Html.RenderPartial("SimulationBpmnView", Model); %>
    </div>

     <%Html.RenderPartial("DocumentWorkflowView", Model); %>
      
</div>

  <% Html.RenderPartial("~/Areas/Document/Views/Documents/DocumentViewActions.cshtml", new DocumentFormViewModel(){ButtonActions = Model.ButtonActions ,Item =  Model.Item}); %> 

<%} %>
 
<div id="PopupLink" title="<%= Html.Resource("Document, LinkToDocument") %>"></div>
<div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
<div id="PopupFolderSingleSelection" title="Buscar carpeta por codigo"></div>
<div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
<div id="PopupHolderSelection" title="Seleccione un documento esperado"></div>
<div id="PopupRebuildDocument" title="<%= Html.Resource("Document, RebuildDocFromTemplate") %>"></div>
    <div id="PopupMotiveAction" title="<%= Html.Resource("Core, MotiveAction") %>"></div>
</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions, Model.Item.Id.ToString(), Model.Item.IsLocked, Model.Item.LockedBy != null ? Model.Item.LockedBy.ToString():"")%>
</asp:Content>