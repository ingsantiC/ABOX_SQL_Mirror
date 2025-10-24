<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.StaticContentPermissionsFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <%= Html.Include().Scripts(new[] { "PopupSelectFolderLib.js", "PopupLinkFolderLib.js", "TabFunctions.js", "workflow-tooltip.js" }).Join().Compress().Render()%>

     <script type="text/javascript">
         
         $(document).ready(function () {
             // propagar permisos a los hijos
             $("#notAssignPermissionChildrenCheck").attr("checked", true);
             $('#notAssignPermissionChildren').val('True')
             var name = $('button').attr('name')
             if (name == "NotInheritPermissionsButton") {
                 var mainButon = $("button[name='NotInheritPermissionsButton']");
                 mainButon.after(" | ");
                 mainButon.after($("#notAssignPermissionChildrenCheck"));
                 $("#notAssignPermissionChildrenCheck").after($("#NotAssignChildrenHelp"))
                 $("#notAssignPermissionChildrenCheck").after("<%=Html.Resource("Core, NotAssignChildren")%>")
             }
             else if (name == "InheritPermissionsButton") {
                 var mainButon = $("button[name='InheritPermissionsButton']");
                 mainButon.after(" | ");
                 mainButon.after($("#notAssignPermissionChildrenCheck"));
                 $("#notAssignPermissionChildrenCheck").after($("#NotAssignChildrenHelp"))
                 $("#notAssignPermissionChildrenCheck").after("<%=Html.Resource("Core, NotAssignChildren")%>")

             }
             else {
                $("#NotAssignChildrenHelp").css("display", "none");
                $("#notAssignPermissionChildrenCheck").css("display", "none");
             }
             
             //Generar etiquetas
             var a = $('#Cmenu1>div[class=Cacciones]').find('a[href*="/Tags/CreateLabel/"]');
             a.click(function (e) {
                 e.preventDefault();
                 $("#popupLabelOptions").dialog("open");
                 document.getElementById('ui-dialog-title-popupLabelOptions').innerHTML = 'Etiqueta nuevo radicado';
             });
             //Fin Generar etiquetas

             //Se añade separador para distingir los botones propios de la vista permisos y los de Datos básicos.
             //$("button[name='InheritPermissionsButton'],button[name='NotInheritPermissionsButton']").after(" | ");

             //Cambiar el método del formulario al cliquear los botones de acciones añadidos. Tiquet #4816.
             $("#Caccionesficha button").on('mousedown', function () { $('#form').attr("method", "get"); });
         });
         
         
     </script>
    
    <!--Generar etiquetas-->
    <%= Html.DrawPopupLabelOptions("popupLabelOptions", 
        "(function(firstPosition,elementsAmount,printers){ "+
            "var action='"+Url.Action("CreateLabel", "CustomTags", new { area = "Network", Id = Model.Item.StaticContent.Code, entity = "document"})+"';"+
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
            <%= Html.SmartBrowser("smartBrowser", Model.Item.StaticContent.Parent, false)%>
        </div>
        <% Html.RenderPartial("Document", "CaseFolderHeader", Model.Item.StaticContent); %>                
</asp:Content>

<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%= Html.Hidden("id", Model.Id) %>
    <%var folder = Model.Item.StaticContent as Folder;%>
    <%var IsClosed = (folder!=null)? folder.IsClosed : false; %>
            <% Html.RenderPartial("LevelRiskPermission", Model.LevelRiskPermissionViewModel); %>
    <%using (Html.BeginForm("View", "CaseFolders", FormMethod.Post, new { id = "form", name = "form" })){%>   
        <%=Html.Hidden("destinationFolder", "")%>
        <%=Html.Hidden("currentFolder", Model.Item.StaticContent.Parent.Id)%>
        <%= Html.Hidden("currentEnvironmentFolder", Model.Item.StaticContent.Parent == null ? Guid.Empty : Model.Item.StaticContent.Parent.Id)%>
        <%=Html.Hidden("ids_check", Model.Item.StaticContent.Id)%>
        <%=Html.Hidden("Code", Model.Item.StaticContent.Code)%>
        <div id="tabBasicData" class="tab-content">                      
            <br/>
            <% Html.RenderPartial("ViewPermissions", Model.PermissionsViewModel); %>        
            <br/>  
            <%if(Model.CanAssignPermissions){%>
                <%=Html.ImageActionLink("~/Content/Images/Assign.png", Html.Resource("Core, AssignPermissions"), "Step1", "StaticPermissions", Html.Resource("Core, AssignPermissions"), new { staticId = Model.Item.StaticContent.Id })%>  
                <%= Html.ActionLink(Html.Resource("Core, AssignPermissions"), "Step1", "StaticPermissions", new { staticId = Model.Item.StaticContent.Id, area = "Network" }, new { })%>
            <%}%>     
        </div>
             <% Html.RenderPartial("ViewActions", Model); %> 
      
                <%=Html.Hidden("notAssignPermissionChildren", Model.NotAssignPermissionChildren) %>
                <%=Html.CheckBox("notAssignPermissionChildrenCheck",Model.NotAssignPermissionChildren, new { onclick = "if(this.checked) {$('#notAssignPermissionChildren').val('True')}else{$('#notAssignPermissionChildren').val('False')}", style = "vertical-align:text-bottom"}) %>
                <%=Html.HelpTooltip("NotAssignChildrenHelp", 0)%>&nbsp;&nbsp;
    <%}%>
      <div id="PopupFolderSelection" title="Seleccione una carpeta"></div> 
      <div id="PopupFolderSingleSelection" title="Buscar carpeta por codigo"></div>
      <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div> 
      <div id="PopupLink" title="<%= Html.Resource("Document, LinkToCaseFolder") %>"></div>

</asp:Content>
        
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions, Model.Item.StaticContent.Id.ToString())%>
</asp:Content>
