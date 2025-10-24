<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Core.Web.Models"%>
<%@ Import Namespace="Adapting.Document.Services"%>
<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation"%>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.VersionListViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">	
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),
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

            //DragAndDrop
            var ajaxText = $("#ajax-indicator > span").text();
            $("div[dzone='dropzoneJsVersions']").dropzone({
                url: "<%=Url.Action("QuickSaveDragAndDropMultiple", "DocumentVersions", new {area = "Document"})%>",
                maxFiles: 50,
                parallelUploads: 50,
                dictDefaultMessage: "Seleccione/Arrastre el fichero",
                dictFileTooBig: "El tamaño máximo es: {{maxFilesize}}MiB.",
                dictInvalidFileType: "Tipo de archivo invalido",
                dictMaxFilesExceeded: "Solo puede subir {{maxFiles}} documentos.",
                autoProcessQueue: true,
                uploadMultiple: true,
                clickable: false,
                previewTemplate: "<div></div>",
                //acceptedFiles: extensionSupportedAbox,
                //maxFilesize: maxFileSizeAbox,
                init: function () {
                    this.on('sendingmultiple', function (file, xhr, formData) {
                        //formData["__RequestAntiForgeryToken"] = $(document.getElementsByName("__RequestVerificationToken")).val();
                        formData.append('versionSerieId', '<%=Model.Document.VersionSerieId%>');
                        formData.append('versionType', 'minor');
                        formData.append('itemId', '<%=Model.Document.Code%>');
                    });
                },
                processingmultiple: function () {
                    $("#ajax-indicator > span").text("Creando documentos...");
                    $("#ajax-indicator").show();
                },
                successmultiple: function (file, result) {
                    /*if (result.error) {
                        alert(result.reason);
                        location.reload();
                    } else {*/
                    location.reload();
                    //}
                },
                errormultiple: function () {
                    $("#ajax-indicator > span").text(ajaxText);
                    $("#ajax-indicator").hide();
                }
            });

            //Cambiar el método del formulario al cliquear los botones de acciones añadidos. Tiquet #4816.
            $("#Caccionesficha button").on('mousedown', function () {$('#form').attr("method", "get"); });
        });
    </script>
    
     <!--Generar etiquetas-->
    <%= Html.DrawPopupLabelOptions("popupLabelOptions", 
        "(function(firstPosition,elementsAmount,printers){ "+
            "var action='"+Url.Action("CreateLabel", "CustomTags", new { area = "Network", Id = Model.Document.Code, entity = "document"})+"';"+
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


<asp:Content ID="ContentEditDocumentHeader" ContentPlaceHolderID="LocationWrapper" runat="server">   
      
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Document.Folder, false) %>
    </div>
    
    <% Html.RenderPartial("Document", "DocumentHeader", Model.Document); %>
    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
        <% if(((DocumentType)Model.Document.EntityType).FormTemplates.Count == 1 )
       {
           var firstOrDefault = ((DocumentType) Model.Document.EntityType).FormTemplates.FirstOrDefault();
           if (firstOrDefault != null)
               %>
               <%=Html.Hidden("DocumentFormTemplate", firstOrDefault.Id.ToString())%>
    <%}%>
   
    
    <div id="tabBasicData" class="tab-content">
    
    <%using (Html.BeginForm("MultipleDelete", "Versions", FormMethod.Post, new { id = "form", name = "form" }))
     {%>  
        <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
        <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
        <%= Html.Hidden("itemId", Model.Document.Code) %>
        <%= Html.Hidden("Code", Model.Document.Code)%>
        <%= Html.Hidden("hDocumentTypeId", Model.Document.EntityType != null ? Model.Document.EntityType.Id : Guid.Empty)%>
        <%= Html.Hidden("currentFolder", Model.Document.Folder.Id)%>
        <%= Html.Hidden("currentEnvironmentFolder", Model.Document.Parent == null ? Guid.Empty : Model.Document.Parent.Id)%>
        
        <%= Html.Hidden ("version", Model.Document.VersionLabel) %>
    
            <% if(Model.CanChangeDocumentTypeOnHolder)
            {%>
                 <%= Html.Hidden("messageToShowOnChangeTypeHolder",Html.Resource("Messages, ChangeTypeForHolder")) %> 
            <% }%>

            <% if(Model.CanChangeDocumentTypeOnHolder)
               {%>
                    <%= Html.Hidden("changeDocumentTypeFromHolder", true) %>
            <% }else
               { %>
                    <%= Html.Hidden("changeDocumentTypeFromHolder", false) %>
            <% } %>

        <%= Html.Hidden("hHoldersId")%>
        <%= Html.Hidden("hholdersReference")%>
        <%= Html.Hidden("destinationFolder","") %>
        
        

        <div id="ListContent" dzone="dropzoneJsVersions">
          <div class="listadoentabs">     
                <div class="Caccioneslistado">
                    
                    <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Versions.Count(), "Caccionesmultiples")%>
                    
                    <div class="Caccionesindependientes">
                      <% if (Model.CanVersionDocuments && !Model.Document.Folder.IsClosed && ((DocumentType)Model.Document.EntityType).Versionable && !Model.Document.IsLocked)
                         {%>
                            <%=Html.Button("newVersion", Html.Resource("Core, NewF") + " " + Html.Resource("Document, version").ToLower(), HtmlButtonType.Button, "location.href='New?versionSerieId=" + Model.Document.VersionSerieId + "'")%>
                      <%} %>
                    </div>
                </div> 
                
                <%Html.RenderPartial("DocumentVersionsGrid", Model); %>               
                
                <div class="Caccioneslistado">
                    
                    <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Versions.Count(), "Caccionesmultiples")%>
                    
                    <div class="Caccionesindependientes">
                      <%if (Model.CanVersionDocuments && !Model.Document.Folder.IsClosed && ((DocumentType)Model.Document.EntityType).Versionable && !Model.Document.IsLocked)
                        { %>
                            <%=Html.Button("newVersion", Html.Resource("Core, NewF") + " " + Html.Resource("Document, version").ToLower(), HtmlButtonType.Button, "location.href='New?versionSerieId=" + Model.Document.VersionSerieId + "'")%>
                      <%} %>                    
                    </div>
                </div> 
                <% if (Model.Versions.Count() > 0)
                   { %>                
                    <%=Html.ExtendedPager(Model.Versions.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Versions"), false, false)%>  
                <% } %>
            </div>
        </div>
    <%}%>
    </div> <!-- tab-content -->

    <!--Añadir botones de accion igual que en la vista de Datos Básicos. Tiquet #4816.-->
    <%  
        var actions = new List<ListAction>();
        var AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
        var DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>();

        // Si el documento no esta bloqueado, o el que lo ha bloqueado es el usuario actual Y tiene permiso para editar
        if ((!Model.Document.IsLocked || Model.Document.LockedBy == HttpContext.Current.User.Identity.Name || (HttpContext.Current.User.IsInRole(Role.Partner) || HttpContext.Current.User.IsInRole(Role.SuperUser)))
            && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Edit" }) && AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.Current.User, Model.Document)
            && (Model.Document.Parent != null && Model.Document.Parent as Folder != null && !(Model.Document.Parent as Folder).IsClosed)) // No pertenece a un expediente o carpeta cerrada
        {
            actions.Add(new ListAction("Edit", Html.Resource("Core, Edit"), new { Id = Model.Document.Code, version = Model.Document.VersionLabel, Controller = "Documents", area = "Document" }));

            var mainFileType = DocumentService.ShowViewAndEditButton(Model.Document);
        var actionToPerfom = string.Empty;

        switch (mainFileType)
        {
            case DocumentMainFileType.Swf:
                actionToPerfom = "ViewAndEditFlash";
                break;
            case DocumentMainFileType.Tif:
            case DocumentMainFileType.Mht:
            case DocumentMainFileType.Mail:
            case DocumentMainFileType.Pdf:
                actionToPerfom = "ViewAndEditPdf";
                break;
            case DocumentMainFileType.Image:
                actionToPerfom = "ViewAndEditImage";
                break;
            case DocumentMainFileType.PlainText:
                actionToPerfom = "ViewAndEditPlainText";
                break;
            //case DocumentMainFileType.Tif:
            //    actionToPerfom = "ViewAndEditTif";
            //    break;
            case DocumentMainFileType.Multimedia:
                actionToPerfom = "ViewAndEditMultimedia";
                break;
            case DocumentMainFileType.Document:
                actionToPerfom = "ViewAndEditDocument";
                break;
            default:
                actionToPerfom = "ViewAndEditImage";
                break;
        }
        if (actionToPerfom != string.Empty)
        {
            actions.Add(new ListAction(actionToPerfom, Html.Resource("Core, ViewAndEdit"), new { Id = Model.Document.Code, Controller = "Documents", area = "Document" }));
        }
        }

        if (/*!Model.Document.IsRecord &&*/ !Model.Document.Folder.IsClosed)
        {
            if (Model.Document.IsLocked && ((AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Unlock" }) || Model.Document.LockedBy == HttpContext.Current.User.Identity.Name || HttpContext.Current.User.IsInRole(Role.Admin)) || (HttpContext.Current.User.IsInRole(Role.Partner) || HttpContext.Current.User.IsInRole(Role.SuperUser))))
            {
                actions.Add(new ListAction("UnLock", Html.Resource("Document, UnLock"), new { Id = Model.Document.Code, Controller = "Documents", area = "Document" }));
            }
            else
            {
                if (!Model.Document.IsLocked && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Lock" })  && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Edit" }))
                {
                    actions.Add(new ListAction("Lock", Html.Resource("Document, Lock"), new { Id = Model.Document.Code, Controller = "Documents", area = "Document" }));
                }
            }
        }

        if (Adapting.Document.DocumentSettings.Current.HasRecords)
        {
            if (!Model.Document.IsRecord && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_ConvertToRecord" }))
            {
                if (((DocumentType)Model.Document.EntityType).Record && !Model.Document.IsDraft)
                {
                    actions.Add(new ListAction("DocumentToRecord", Html.Resource("Document, ConvertToRercord"), Html.Resource("Document, ConvertToRecordAlert"), new { Id = Model.Document.Code, Controller = "Documents", area = "Document" }));
                }
            }
            else
            {
                if (Model.Document.IsRecord && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Edit", "Document_AvoidRecord" }, AccessCheckOperators.And) && !Model.Document.Folder.IsClosed)
                {
                    actions.Add(new ListAction("RecordToDocument", Html.Resource("Document, AvoidRecord"), new { Id = Model.Document.Code, Controller = "Documents", area = "Document" }));
                }
            }
        }

        if (!Model.Document.IsDraft && !Model.Document.IsRecord && !Model.Document.IsArchived && !Model.Document.Folder.IsClosed &&
            (!Model.Document.IsLocked || (Model.Document.IsLocked && Model.Document.LockedBy == HttpContext.Current.User.Identity.Name))  // Y no esta bloqueado
            && (HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner)
                || HttpContext.Current.User.Identity.Name == Model.Document.Author || AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Edit"})))
        //&& AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_ConvertToDraft" }))  // Y tengo permiso                
        {
            actions.Add(new ListAction("ConvertToDraft", Html.Resource("Document, ConvertToDraft"), Html.Resource("Document, ConvertToDraftAlert"), new { Id = Model.Document.Code, Controller = "Documents", area = "Document" }));
        }

        if (HttpContext.Current.User.IsInRole(Role.SuperUser) || (!Model.Document.Folder.IsClosed && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Delete" }) && AuthorizationService.CheckStaticAccess("Delete", HttpContext.Current.User, Model.Document)))
        {
            actions.Add(new ListAction("Delete", Html.Resource("Core, Delete"), string.Format("{0} {1} {2}", Html.Resource("Core, AlertDelete"), Html.Resource("Document, AlertReferences"), Html.Resource("Core, AlertTasks")), new { Id = Model.Document.Code, Controller = "Documents", area = "Document" }));
        }
        if (Model.Document != null && Model.Document.Parent != null && typeof(CaseFolder).IsAssignableFrom(Model.Document.Parent.GetType()))
        {
            Model.CancelAction = new ListAction("Contents", Html.Resource("Core, BackTo", Html.Resource("Document, Browser").ToLower()), new { controller = "CaseFolders", Id = Model.Document.Parent != null ? Model.Document.Parent.Id : Guid.Empty });
        }
        else
        {
            Model.CancelAction = new ListAction("Explore", Html.Resource("Core, BackTo", Html.Resource("Document, Browser").ToLower()), new { controller = "Browser", Id = Model.Document.Parent != null ? Model.Document.Parent.Id : Guid.Empty });
        }
        Model.ButtonActions = actions;
           Html.RenderPartial("~/Areas/Document/Views/Documents/DocumentViewActions.cshtml", new DocumentFormViewModel(){ButtonActions = Model.ButtonActions ,Item =  Model.Document}); 
    %>
    <!--Fin añadir botones de accion igual que en la vista de Datos Básicos. Tiquet #4816.-->


<div id="PopupLink" title="<%= Html.Resource("Document, LinkToDocument") %>"></div>
<div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
<div id="PopupFolderSingleSelection" title="Buscar carpeta por codigo"></div>
<div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
<div id="PopupHolderSelection" title="Seleccione un documento esperado"></div>
<div id="PopupRebuildDocument" title="<%= Html.Resource("Document, RebuildDocFromTemplate") %>"></div>
    <div id="PopupMotiveAction" title="<%= Html.Resource("Core, MotiveAction") %>"></div>
</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions, Model.Document.Id.ToString(), Model.Document.IsLocked, Model.Document.LockedBy != null ?  Model.Document.LockedBy.ToString() : "")%>
</asp:Content>
