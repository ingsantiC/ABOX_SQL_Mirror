<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.Core.Web.Models"%>
<%@ Import Namespace="Adapting.Document.Services"%>
<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation"%>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentRelationListViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">	
   <%= Html.Include().Scripts(new[] { "ListFunctions.js", "jquery-ui-treeview.js", "jquery.treeview.async.js", "ListFunctions.js", "PopupLib.js", "PopupLinkLib.js", "PopupSelectFolderLib.js", "workflow-tooltip.js", "PopupRebuildDocumentLib.js" }).Join().Compress().Render()%>    
</asp:Content>


<asp:Content ID="ContentEditDocumentHeader" ContentPlaceHolderID="LocationWrapper" runat="server">   
      
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Folder, false) %>
    </div>
    
    <% Html.RenderPartial("Document", "DocumentHeader", Model.Item); %>
    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">   
    
    <script type="text/javascript">

        $(document).ready(function() {

            $("#PopupDocumentMultipleSelection").dialog({
                bgiframe: true,
                modal: true,
                open: LoadDocumentMultipleSelector,
                autoOpen: false,
                height: 600,
                width: 900,
                buttons: {
                    Cancel: function() {
                        $(this).dialog('close');
                    },
                    Ok: function() {
                        var obj = $("#PopupDocumentMultipleSelection .row");
                        var id;
                        var ids = "";
                        jQuery.each(obj, function(i, val) {
                            id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                            ids += id + ",";
                        });

                        $("#bidirectional").val($("#hBidirectional").val());
                        $("#targetDocument").val(ids);

                        $('#form').submit();
                    }                    
                }
            });
            
            //Generar etiquetas
            var a = $('#Cmenu1>div[class=Cacciones]').find('a[href*="/Tags/CreateLabel/"]');
            a.click(function (e) {
                e.preventDefault();
                $("#popupLabelOptions").dialog("open");
                document.getElementById('ui-dialog-title-popupLabelOptions').innerHTML = 'Etiqueta nuevo radicado';
            });
            //Fin generar etiquetas

            //Cambiar el método del formulario al cliquear los botones de acciones añadidos. Tiquet #4816.
            $("#Caccionesficha button").on('mousedown', function () {$('#form').attr("method", "get"); });
        });
        

        function SelectDocument(action) {
            $("#form").attr("action", action);
            $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
            $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());   
            $('#PopupDocumentMultipleSelection').dialog("open");
        }
        
        function LoadDocumentMultipleSelector() {
            $("#PopupDocumentMultipleSelection").load(AppConfig.baseUrl + "Document/Browser/Explore", { prefix: "DocumentMultipleSelection", popupMultiResult: true, relationsPopup: true, selectedDocument: $("#Id").val(), id:"<%=Model.Item != null ? Model.Item.Parent.Id.ToString() : string.Empty%>" });
        }

        function changeForContentRelation() {
            $('div#PopupDocumentMultipleSelection div#relationTypesGroupDiv').show();
            $('#relationTypeGroup').val($('#relationTypesGroup option:first').val());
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
    

    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    
    
    <div id="tabBasicData" class="tab-content">
            <% if(((DocumentType)Model.Item.EntityType).FormTemplates.Count == 1 )
       {
           var firstOrDefault = ((DocumentType) Model.Item.EntityType).FormTemplates.FirstOrDefault();
           if (firstOrDefault != null)
               %>
               <%=Html.Hidden("DocumentFormTemplate", firstOrDefault.Id.ToString())%>
    <%}%>
    
    <%using (Html.BeginForm("MultipleDelete", "DocumentRelations", FormMethod.Post, new { id = "form", name = "form" }))
     {%>  
          <%= Html.Hidden("itemId", Model.Item.Code) %>
          <%= Html.Hidden ("version", Model.Item.VersionLabel) %>
          <%= Html.Hidden("Id", Model.Item.Id) %>
          <%= Html.Hidden("Code", Model.Item.Code)%>
         <%= Html.Hidden("hDocumentTypeId", Model.Item.EntityType != null ? Model.Item.EntityType.Id : Guid.Empty)%>
          <%= Html.Hidden("destinationFolder","") %>
          <%= Html.Hidden("currentFolder", Model.Item.Folder.Id)%>
          <%= Html.Hidden("ids_check", Model.Item.Id)%>
          <%= Html.Hidden("currentEnvironmentFolder", Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id)%>
          <%= Html.Hidden("targetDocument")%>
          <%= Html.Hidden("bidirectional")%>
          <%= Html.Hidden("relationTypeGroup")%>
          <%= Html.Hidden("accept", Html.Resource("Core, Accept")) %>
          <%= Html.Hidden("cancel", Html.Resource("Core, Cancel")) %>
            
         <%var AuthService = ServiceLocator.Current.GetInstance<IAuthorizationService>(); %>
        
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

          <%= Html.AntiForgeryToken() %>
          <%= Html.ValidationMessage("targetDocument")%>
          <div id="ListContent">
          <div class="listadoentabs">     
                <div class="Caccioneslistado">
                      
                    <%if (AuthService.CheckStaticAccess("Edit", HttpContext.Current.User, Model.Item))
                      { %>
                            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                    <%} %>

                    <div class="Caccionesindependientes">
                        <% if (!Model.Item.Folder.IsClosed && AuthService.CheckStaticAccess("Edit", HttpContext.Current.User, Model.Item))
                           { %>
                                <%= Html.Button("newRelation",
                                  Html.Resource("Core, NewF") + " " + Html.Resource("Document, relation").ToLower(),
                                  HtmlButtonType.Button, string.Format("SelectDocument('{0}')", Url.Action("Save", "DocumentRelations"))) %>
                        <% } %>
                    </div>
                </div> 
                
                <%Html.RenderPartial("DocumentRelationsGrid", Model); %>
                
                <div class="Caccioneslistado">
                    <%if (AuthService.CheckStaticAccess("Edit", HttpContext.Current.User, Model.Item))
                      { %>
                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                    <%} %>

                    <div class="Caccionesindependientes">
                        <% if (!Model.Item.Folder.IsClosed && AuthService.CheckStaticAccess("Edit", HttpContext.Current.User, Model.Item))
                           { %>
                                <%= Html.Button("newRelation",
                                        Html.Resource("Core, NewF") + " " + Html.Resource("Document, relation").ToLower(),
                                        HtmlButtonType.Button, string.Format("SelectDocument('{0}')", Url.Action("Save", "DocumentRelations"))) %>
                        <% } %>
                    </div>
                </div> 
                <% if (Model.Items.Count() > 0)
                   { %>                
                    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Relations"), false, false)%>  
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
        if ((!Model.Item.IsLocked || Model.Item.LockedBy == HttpContext.Current.User.Identity.Name || (HttpContext.Current.User.IsInRole(Role.Partner) || HttpContext.Current.User.IsInRole(Role.SuperUser)))
            && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Edit" }) && AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.Current.User, Model.Item)
            && (Model.Item.Parent != null && Model.Item.Parent as Folder != null && !(Model.Item.Parent as Folder).IsClosed)) // No pertenece a un expediente o carpeta cerrada
        {
            actions.Add(new ListAction("Edit", Html.Resource("Core, Edit"), new { Id = Model.Item.Code, version = Model.Item.VersionLabel, Controller = "Documents", area = "Document" }));

            var mainFileType = DocumentService.ShowViewAndEditButton(Model.Item);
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
            actions.Add(new ListAction(actionToPerfom, Html.Resource("Core, ViewAndEdit"), new { Id = Model.Item.Code, Controller = "Documents", area = "Document" }));
        }
        }

        if (/*!Model.Document.IsRecord &&*/ !Model.Item.Folder.IsClosed)
        {
            if (Model.Item.IsLocked && ((AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Unlock" }) || Model.Item.LockedBy == HttpContext.Current.User.Identity.Name || HttpContext.Current.User.IsInRole(Role.Admin)) || (HttpContext.Current.User.IsInRole(Role.Partner) || HttpContext.Current.User.IsInRole(Role.SuperUser))))
            {
                actions.Add(new ListAction("UnLock", Html.Resource("Document, UnLock"), new { Id = Model.Item.Code, Controller = "Documents", area = "Document" }));
            }
            else
            {
                if (!Model.Item.IsLocked && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Lock" })  && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Edit" }))
                {
                    actions.Add(new ListAction("Lock", Html.Resource("Document, Lock"), new { Id = Model.Item.Code, Controller = "Documents", area = "Document" }));
                }
            }
        }

        if (Adapting.Document.DocumentSettings.Current.HasRecords)
        {
            if (!Model.Item.IsRecord && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_ConvertToRecord" }))
            {
                if (((DocumentType)Model.Item.EntityType).Record && !Model.Item.IsDraft)
                {
                    actions.Add(new ListAction("DocumentToRecord", Html.Resource("Document, ConvertToRercord"), Html.Resource("Document, ConvertToRecordAlert"), new { Id = Model.Item.Code, Controller = "Documents", area = "Document" }));
                }
            }
            else
            {
                if (Model.Item.IsRecord && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Edit", "Document_AvoidRecord" }, AccessCheckOperators.And) && !Model.Item.Folder.IsClosed)
                {
                    actions.Add(new ListAction("RecordToDocument", Html.Resource("Document, AvoidRecord"), new { Id = Model.Item.Code, Controller = "Documents", area = "Document" }));
                }
            }
        }

        if (!Model.Item.IsDraft && !Model.Item.IsRecord && !Model.Item.IsArchived && !Model.Item.Folder.IsClosed &&
            (!Model.Item.IsLocked || (Model.Item.IsLocked && Model.Item.LockedBy == HttpContext.Current.User.Identity.Name))  // Y no esta bloqueado
            && (HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner)
                || HttpContext.Current.User.Identity.Name == Model.Item.Author || AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Edit"})))
        //&& AuthorizationService.CheckAccess(HttpContext.User, new[] { "Document_ConvertToDraft" }))  // Y tengo permiso                
        {
            actions.Add(new ListAction("ConvertToDraft", Html.Resource("Document, ConvertToDraft"), Html.Resource("Document, ConvertToDraftAlert"), new { Id = Model.Item.Code, Controller = "Documents", area = "Document" }));
        }

        if (HttpContext.Current.User.IsInRole(Role.SuperUser) || (!Model.Item.Folder.IsClosed && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Delete" }) && AuthorizationService.CheckStaticAccess("Delete", HttpContext.Current.User, Model.Item)))
        {
            actions.Add(new ListAction("Delete", Html.Resource("Core, Delete"), string.Format("{0} {1} {2}", Html.Resource("Core, AlertDelete"), Html.Resource("Document, AlertReferences"), Html.Resource("Core, AlertTasks")), new { Id = Model.Item.Code, Controller = "Documents", area = "Document" }));
        }
        if (Model.Item != null && Model.Item.Parent != null && typeof(CaseFolder).IsAssignableFrom(Model.Item.Parent.GetType()))
        {
            Model.CancelAction = new ListAction("Contents", Html.Resource("Core, BackTo", Html.Resource("Document, Browser").ToLower()), new { controller = "CaseFolders", Id = Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty });
        }
        else
        {
            Model.CancelAction = new ListAction("Explore", Html.Resource("Core, BackTo", Html.Resource("Document, Browser").ToLower()), new { controller = "Browser", Id = Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty });
        }
        Model.ButtonActions = actions;
        Html.RenderPartial("~/Areas/Document/Views/Documents/DocumentViewActions.cshtml", new DocumentFormViewModel(){ButtonActions = Model.ButtonActions ,Item =  Model.Item});
    %> 
    <!--Fin añadir botones de accion igual que en la vista de Datos Básicos. Tiquet #4816.-->

    <div id="PopupDocumentMultipleSelection" title="Seleccione los documentos a relacionar"></div>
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