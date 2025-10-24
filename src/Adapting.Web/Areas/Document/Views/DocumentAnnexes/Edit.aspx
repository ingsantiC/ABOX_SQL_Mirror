<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Models"%>
<%@ Import Namespace="Adapting.Document.Services"%>
<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation"%>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentAnnexFormViewModel>" %>

<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <%= Html.Include().Scripts(new[] { "SwfUploadFunctions.js" }).Join().Compress().Render()%>
   
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),
             Url.Content("~/Content/Javascript/PopupLib.js")  ,
             Url.Content("~/Content/Javascript/PopupLinkLib.js"),
             Url.Content("~/Content/Javascript/PopupSelectFolderLib.js"),
             Url.Content("~/Content/Javascript/workflow-tooltip.js"),
             
             Url.Content("~/Content/Javascript/TabFunctions.js"),
             Url.Content("~/Content/Javascript/CommentsFunctions.js"),
             Url.Content("~/Content/Javascript/PopupRebuildDocumentLib.js")
	    )%>

        <script type="text/javascript">
            $(document).ready(function () {
               <%if(Model.Items!=null && Model.Items.Count() > 0)
                 { %>
                    $('#formNew').hide();
                    $('#showNew').show();
                    $('#hideNew').hide();
                    $("#vermas").css("height","20px");
                <%}else
                 {%>
                    $('#formNew').show();
                    $('#showNew').hide();
                    $('#hideNew').show();
                <% } %>

                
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

            function mostrarNuevo() {
                $('#formNew').show();
                $('#showNew').hide();
                $('#hideNew').show();
                document.location.href = "#formNew";
                $("#vermas").css("height","initial");
            }
            function ocultarNuevo() {
                $('#formNew').hide();
                $('#showNew').show();
                $('#hideNew').hide();
                $("#vermas").css("height","20px");
            }            
            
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

<asp:Content ID="Content9" ContentPlaceHolderID="LocationWrapper" runat="server">
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Document.Folder, false) %>
    </div>
    <% Html.RenderPartial("Document", "DocumentHeader", Model.Document); %>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>

    <%if(Model.Items!=null) %>
     <% Html.RenderPartial("DocumentAnnexesGridInNew", Model); %>
 <% if (Model.CanEditDocument && !Model.Document.Folder.IsClosed && !Model.Document.IsLocked && !Model.Document.IsRecord)
{ %>
     <div id="vermas">
     <a href="javascript:mostrarNuevo();" id="showNew" class="vermas"><%= Html.Resource("Document, CreateNewAnnexe")%></a> 
     <a href="javascript:ocultarNuevo();" id="hideNew" class="vermenos" ><%= Html.Resource("Document, HideCreateNewAnnexe")%></a>
     <br/><br/> <br/>
     </div> 
     

     <div id="formNew">
    <%using (Html.BeginForm("Save", "DocumentAnnexes", FormMethod.Post, new { id = "form2", name = "form2", enctype = "multipart/form-data" }))
      {          
    %>
    <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.Hidden("itemId", Model.Document.Code) %>
    <%= Html.Hidden("hDocumentTypeId", Model.Document.EntityType != null ? Model.Document.EntityType.Id : Guid.Empty)%>
    <%= Html.Hidden("version", Model.Document.IsActiveVersion ? string.Empty : Model.Document.VersionLabel) %>
    
         <% if (((DocumentType)Model.Document.EntityType).FormTemplates.Count == 1)
       {
           var firstOrDefault = ((DocumentType)Model.Document.EntityType).FormTemplates.FirstOrDefault();
           if (firstOrDefault != null)
               %>
               <%=Html.Hidden("DocumentFormTemplate", firstOrDefault.Id.ToString())%>
    <%
       }%>

    <div id="tabBasicData" class="tab-content">
        <table class="grid" id="uploadFileTable" style="display: block">
            <caption>
                <%= Html.Resource("Core, New") %>&nbsp;<%= Html.Resource("Document, Annex") %></caption>
            <tr>
                <td width="70%">
                    <table>
                        <tr>
                            <td class="tcolumna1">
                                <%= Html.Label(Model.Item, "Name", Html.Resource("Core, Name"))%>
                            </td>
                            <td class="tcolumna2">
                                <%= Html.TextBox("fileName", Model.Item.Name, new { size = "50", maxlength = "250" })%>
                                <%= Html.ValidationMessage("fileName") %>
                            </td>
                            <td class="tcolumna1">
                                <%= Html.Label(Model.Item, "Language", Html.Resource("Core, Language")) %>
                            </td>
                            <td class="tcolumna2">
                                <%= Html.DropDownList("language", Model.AvailableLanguages, Html.Resource("Core, SelectLanguage"))%>
                            </td>
                        </tr>
                        <tr>
                            <td class="tcolumna1">
                                <%= Html.Resource("Core, File") %>*
                            </td>
                            <td class="tcolumna2">
                                <% if (!Model.IsNew())
                                   { %>
                                        <%= Html.FileImageActionLink(Model.Item, "GetFile", "DocumentAnnexes", new { area = "Document", id = Model.Item.Id, itemId = Model.Document.Code, version = Model.Document.VersionLabel })%>&nbsp;
                                        <%= Html.ActionLink(Model.Item.Name, "GetFile", "DocumentAnnexes", new { area = "Document", id = Model.Item.Id, itemId = Model.Document.Code, version = Model.Document.VersionLabel}, null)%>
                                    <br />
                                 <%} %>
                                <%--                                <input id="mainFile" type="file" size="50" name="mainFile"/><br />--%>
                                <% Html.RenderPartial("DragAndDropUploader", Model.UploadFileForm); %>
                                <%=Html.ValidationMessage("mainFile")%>
                            </td>
                            <td class="tcolumna1">
                                <%= Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>
                            </td>
                            <td class="tcolumna2">
                                <%=Html.TextArea("description", Model.Item.Description, new { cols = "80" })%>
                            </td>
                        </tr>
                        <tr>
                            <td class="tcolumna1">
                                <%=Html.Label(Model.Item, "NumberOfPages", Html.Resource("Document, NumberOfPages")) %>
                            </td>
                            <td class="tcolumna2">
                                <input type="number" id="NumberOfPages" name="NumberOfPages" value="<%=Model.Item.NumberOfPages %>" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <b>
                                    <%= Html.Resource("Document, MaxFileSize") %>:</b>
                                <br />
                            </td>
                            <td>
                                <%= Model.MaxFileSize %>
                                MB
                            </td>
                            <td>
                                <b>
                                    <%= Html.Resource("Document, SupportedExtensions") %>:</b><br />
                            </td>
                            <td>
                                <%= Model.SupportedExtensions %>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        </div>
    <div id="CaccionesfichaNuevoAnexo">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Button, string.Format("javaScript:SubmitFormWithSwfUploadWithName(\'{0}\',this,\'{1}\',\'{2}\', 'form2');", string.Empty, MessageType.Info, Html.Resource("Core, WaitUploadingFile")))%>
        <%if (Model.Document.IsActiveVersion)
          {%>
            <%=Html.ActionLink(Html.Resource("Core, Cancel"), "New", "DocumentAnnexes", new { itemId = Model.Document.Code}, null)%>
        <% }
          else
        { %>
            <%=Html.ActionLink(Html.Resource("Core, Cancel"), "New", "DocumentAnnexes", new { itemId = Model.Document.Code, version = Model.Document.VersionLabel }, null)%>
        <% } %>
    </div>
    <%} %>
    </div>

<%} %>
    <br />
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
                if (!Model.Document.IsLocked && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Lock" }) && AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Document_Edit" }))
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
                || HttpContext.Current.User.Identity.Name == Model.Document.Author || AuthorizationService.CheckAccess(HttpContext.Current.User, new[] {"Document_Edit"})))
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

    <div id="PopupRebuildDocument" title="<%= Html.Resource("Document, RebuildDocFromTemplate") %>"></div>
    <div id="PopupMotiveAction" title="<%= Html.Resource("Core, MotiveAction") %>"></div>

</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions, Model.Document.Id.ToString(), Model.Document.IsLocked, Model.Document.LockedBy != null ?  Model.Document.LockedBy.ToString() : "")%>
</asp:Content>

