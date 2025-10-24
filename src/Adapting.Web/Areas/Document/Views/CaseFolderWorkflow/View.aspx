<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation"%>
<%@ Import Namespace="Adapting.Core.Tasks"%>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<CaseFolderWorkflowFormViewModel>" %>

<%@ Import Namespace="Adapting.Common.Util" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
	<%= Html.AddScript(Url.Content("~/Content/Javascript/TabFunctions.js"),
            Url.Content("~/Content/Javascript/PopupLinkCaseFolderLib.js"),
            Url.Content("~/Content/Javascript/PopupSelectFolderLib.js"),
            Url.Content("~/Content/Javascript/workflow-tooltip.js"))%>
    
    
    <script type="text/javascript">
        $(document).ready(function () {
            //Generar etiquetas
            var a = $('#Cmenu1>div[class=Cacciones]').find('a[href*="/Tags/CreateLabel/"]');
            a.click(function (e) {
                e.preventDefault();
                $("#popupLabelOptions").dialog("open");
                document.getElementById('ui-dialog-title-popupLabelOptions').innerHTML = 'Etiqueta nuevo radicado';
            });
            //Fin Generar etiquetas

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
         "function(){$('#popupLabelOptions').dialog('close');}", true, true)
     %>
    <!--Fin Generar etiquetas-->
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="LocationWrapper" runat="server">           
        <div id="Ubicacion">
            <label><%= Html.Resource("Document, Location") %>: </label>
            <%= Html.SmartBrowser("smartBrowser", Model.Item.Parent, false)%>
        </div>
        <% Html.RenderPartial("Document", "CaseFolderHeader", Model.Item); %>                
</asp:Content>

<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">

    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>

<div id="tabBasicData" class="tab-content">
 <%using (Html.BeginForm("View", "CaseFolderWorkflow", FormMethod.Get, new { id = "form", name = "form" }))
   {%> 
    <%=Html.Hidden("destinationFolder", "")%>
        <%=Html.Hidden("currentFolder", Model.Item.Id)%>
    <%= Html.Hidden("currentEnvironmentFolder", Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id)%>
        <%=Html.Hidden("ids_check", Model.Item.Id)%>
        <%=Html.Hidden("Code", Model.Item.Code) %>
           
     <% if (Model.Item != null)
        { %>
     <table class="grid">
        <% if (!string.IsNullOrEmpty(Model.WorkflowName))
           { %>
        <tr>
            <td class="tcolumna1" style="width: 100px;"><%= Html.Resource("Core, Name")%>:</td>
            <td class="tcolumna2">
             <% if (Model.Workflow!= null && Model.Workflow.WorkflowFile != null)
                    { %>
                        <%=Html.ActionLink(Model.Workflow.WorkflowFile.Name, "Show", "Workflow", new { area = "Network", Id = Model.Workflow.Id }, new { })%>
            <% } else { %>
                <%= string.Empty %>
            
            <% } %>
            </td>
        </tr> 
        <%} %> 
        <% if (!string.IsNullOrEmpty(Model.Item.WorkflowState))
           { %>          
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, State")%>:</td>
            <td class="tcolumna2"><strong><%= Html.Resource("Workflow, " + Model.Item.WorkflowState).SanitizeWorkflow()%></strong> <%= Html.ParseDate(Model.Item.WorkflowStateDate.ToLocalTime())%></td>
        </tr> 
        <%} %> 
         <%var taskService = ServiceLocator.Current.GetInstance<ITaskService>();
             if (Model.Item.Id != Guid.Empty && taskService.FindAllTasksQO().Where(x => x.SourceId == Model.Item.Id).RowCount() > 0)
            {%>
         <tr>
            <td class="tcolumna1"><%=Html.Image("~/Content/Images/exportcsv.png")%></td>
            <td class="tcolumna2"><%=Html.ActionLink(Html.Resource("Core, ContentTaskReport"), "List", "Tasks", new { area = "Network", pageSize = 0, showAll = true, state = "AllStates", sourceId = Model.Item.Id.ToString(), orderBy = "DateCreated,true", format ="text/plain"}, new { })%></td>
        </tr>
         <%} %>
      </table> 
     <%} %>
      <br />
    
        <div id="SimulationContainer" style="width:99.5%; height:600px; border: solid 2px #52B415;">
            <%Html.RenderPartial("SimulationBpmnView", Model); %>
       </div>
    
        <div id="Workflowestados">              
          <% // Diagrama de estados %>                 
          <%= Html.StateBoxes(Url, Model.WorkflowLogs, Model.AvailableWorkflowActions, false, false) %>
       </div>   
         
      <% // Histórico de estados %>
      <%= Html.StateLogs(Model.WorkflowLogs)%>
      
      <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
      <div id="PopupFolderSingleSelection" title="Buscar carpeta por codigo"></div>   
      <div id="PopupLink" title="<%= Html.Resource("Document, LinkToCaseFolder") %>"></div>
      <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
</div>

<% Html.RenderPartial("ViewActions", Model); %>
<%} %>
</asp:Content>


<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions,  Model.Item.Id.ToString())%>
</asp:Content>