<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<DocumentPermissionsFormViewModel>" %>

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

            //Se añade separador para distingir los botones propios de la vista permisos y los de Datos básicos.
            var mainButon = $("button[name='InheritPermissionsButton'],button[name='NotInheritPermissionsButton']");
            if (mainButon.length > 0) { mainButon.after(" | ") };

            //Cambiar el método del formulario al cliquear los botones de acciones añadidos. Tiquet #4816.
            $("#Caccionesficha button").on('mousedown', function () { $('#form').attr("method", "get"); });
            
        });
        function CallController(val) {
            var URLdomain = window.location.host;
            var urlprotocol = location.protocol;
            var base = AppConfig.baseUrl;
            $.ajax({
                url: urlprotocol + "//" + URLdomain + base + "Core/StaticPermissions/AssignPermission",
                type: "post",
                dataType: "json",
                data: { Id: val, IsInheritChecks: 'False' },
                success: function (data) {
                    if (data == "False") {
                        alert("No se han Asignado Permisos");
                    } else {
                        alert(data);
                        location.reload();
                    }
                },
                error: function (response) {
                }
            });

        }
        function HashExpired(Execute, Assign) {
            var Level = $("#RiskLevelInformation option:selected").text();
            var LevelAction = $("#ListOptions").text();
            if (Level.toLowerCase().includes("reservada") || LevelAction.toLowerCase().includes("reservada")) {
                if (Assign == 'True' && Execute == 'True') {
                    $('#ExpiryDateRiskInformation').show();
                    $('.DateRisk').show();
                    $('#DateExpiryReserved').hide();
                    $('#DateExpiryReserved').prop("disabled", true);
                    $('.DateExpired').hide();
                    return;
                } else if (Assign == 'True' && Execute == 'False') {
                    $('#ExpiryDateRiskInformation').hide();
                    $('#DateExpiryReserved').show();
                    $('#DateExpiryReserved').prop("disabled", false);
                    $('.DateExpired').show();
                    $('.DateRisk').hide();
                    return;
                } else if (Assign == 'False' && Execute == 'False') {
                    $('#ExpiryDateRiskInformation').hide();
                    $('#DateExpiryReserved').show();
                    $('#DateExpiryReserved').prop("disabled", false);
                    $('.DateExpired').show();
                    $('.DateRisk').hide();
                    return;
                }
            } else {
                $('#DateExpiryReserved').hide();
                $('.DateExpired').hide();
                $('#DateExpiryReserved').prop("disabled", true);
                $('#ExpiryDateRiskInformation').show();
                $('.DateRisk').show();
                return;
            }
        }
        function InheritLevelRisk(val) {
            var URLdomain = window.location.host;
            var urlprotocol = location.protocol;
            var base = AppConfig.baseUrl;
            $.ajax({
                url: urlprotocol + "//" + URLdomain + base + "Core/StaticPermissions/InheritLevelRisk",
                type: "post",
                dataType: "json",
                data: { Id: val },
                success: function (data) {
                    location.reload();
                },
                error: function (response) {
                }
            });
        }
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
            <%= Html.SmartBrowser("smartBrowser", Model.Item.Folder, false)%>
        </div>
        <% Html.RenderPartial("Document", "DocumentHeader", Model.Item); %>                
</asp:Content>

<asp:Content ID="ContentAnnexes" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%= Html.Hidden("id", Model.Item.Id) %>
    <br />
    <% Html.RenderPartial("LevelRiskPermission", Model.LevelRiskPermissionViewModel); %>

      <%using (Html.BeginForm("MultipleDelete", "Documents", FormMethod.Post, new { id = "form", name = "form" }))
          {%>
        <% if(((DocumentType)Model.Item.EntityType).FormTemplates.Count == 1 )
       {
           var firstOrDefault = ((DocumentType) Model.Item.EntityType).FormTemplates.FirstOrDefault();
           if (firstOrDefault != null)
               %>
               <%=Html.Hidden("DocumentFormTemplate", firstOrDefault.Id.ToString())%>
            <%}%>
                <%=Html.Hidden("id", Model.Item.Id)%>
                <%= Html.Hidden("Code", Model.Item.Code) %>
                <%= Html.Hidden("hDocumentTypeId", Model.Item.EntityType != null ? Model.Item.EntityType.Id : Guid.Empty)%>
                <%= Html.Hidden("version", Model.Item.VersionLabel)%>
                <%= Html.Hidden("destinationFolder","") %>
                <%= Html.Hidden("currentFolder", Model.Item.Folder.Id)%>
                <%= Html.Hidden("currentEnvironmentFolder", Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id)%>
                <%= Html.Hidden("ids_check", Model.Item.Id)%>
    
                  <% if(Model.CanChangeDocumentTypeOnHolder)
               {%>
                    <%= Html.Hidden("changeDocumentTypeFromHolder", true) %>
            <% }else
               { %>
                    <%= Html.Hidden("changeDocumentTypeFromHolder", false) %>
            <% } %>
            <%=Html.Hidden("usingDocFree",false)%>
            <%= Html.Hidden("hHoldersId")%>
            <%= Html.Hidden("hholdersReference")%>
    
    <div id="tabBasicData" class="tab-content">                      

        <% Html.RenderPartial("ViewPermissions", Model.PermissionsViewModel); %>        
    
        <br /> <br />    
   
   <%if (Model.CanAssignPermissions){ %>
        <%= Html.ImageActionLink("~/Content/Images/Assign.png", Html.Resource("Core, AssignPermissions"), "Step1", "StaticPermissions", Html.Resource("Core, AssignPermissions"), new { staticId = Model.Item.Id.ToString(), version = Model.Item.VersionLabel })%>  
        <%= Html.ActionLink(Html.Resource("Core, AssignPermissions"), "Step1", "StaticPermissions", new { staticId = Model.Item.Id.ToString(), version = Model.Item.VersionLabel, area = "Network" }, new { })%>
    <%} %>
    </div>
    
    <% Html.RenderPartial("~/Areas/Document/Views/Documents/DocumentViewActions.cshtml", new DocumentFormViewModel(){ButtonActions = Model.ButtonActions ,Item =  Model.Item}); %> 

    <%}%>
    
    <div id="PopupLink" title="<%= Html.Resource("Document, LinkToDocument") %>"></div>
    <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
    <div id="PopupFolderSingleSelection" title="Buscar carpeta por codigo"></div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
    <div id="PopupHolderSelection" title="Seleccione un documento esperado"></div>
    <div id="PopupRebuildDocument" title="<%= Html.Resource("Document, RebuildDocFromTemplate") %>"></div>
        <div id="PopupMotiveAction" title="<%= Html.Resource("Core, MotiveAction") %>"></div>
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions, Model.Item.Id.ToString(), Model.Item.IsLocked, Model.Item.LockedBy != null ? Model.Item.LockedBy.ToString() : "")%>   
</asp:Content>
