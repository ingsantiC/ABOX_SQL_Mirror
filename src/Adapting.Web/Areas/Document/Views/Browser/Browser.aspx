<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/Site.Master" Inherits="System.Web.Mvc.ViewPage<BrowserViewModel>" %>

<asp:Content ID="BrowserHeader" ContentPlaceHolderID="MasterHead" runat="server">
  <%=Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js","adapting.common.js", "ListFunctions.js","adapting.common.listutils.js", "PopupSelectFolderLib.js", "BrowserFolderLib.js", "adapting.america.extensions.tab.js", "diff_match_patch.js"}).Join().Compress().Render()%>
    
    <% if (!Model.Item.IsClosed)
       { %>
            <%=Html.Include().Scripts(new[] {"DragAndDropBrowser.js"}).Join().Compress().Render()%>
    <% } %>

 <script type="text/javascript">

     var areYouSureMoveContent = "<%=Html.Resource("Messages, AreYouSureMoveContent")%>";

     function ChangeFolder() {
         $('#PopupFolderSelection').dialog("open");
     }

     function resetFilter() {
         window.location.href = '<%=Url.Action("ResetFilter", "Browser", new{ itemId = Model.Item.Id, searchIn = "documents", actionToReturn = "Explore"}) %>';
         return false;
     }

     var listUtils = adapting.common.listutils;
     $(document).ready(function () {
         

         $(".Subcarpetasacciones>.Subcarpetasaccionesmultiples").prepend('<input id="browser_check" type="checkbox" name="browser_check" onclick="listUtils.checkUncheckAll(\'Subcarpetaslistado\', this.checked)" style="margin-left: 4px;" title="<%=Html.Resource("Core, SelectAll") %>"> <label id="countCheckFolder" for="countCheckDocument">(0)</label> ');
     });
     
     $("#documentListContent").find('.grid').find('.item_check').live('click', function () {
         var a = $("#documentListContent").find('.grid').find('.item_check');
         var checkedCount = 0;

         $.each(a, function (i, val) {
             if (val.checked) {
                 checkedCount++;
             }
         });

         if (checkedCount > 1) {
             $('#moreMultipleActions option[value*="/Document/Documents/MultipleMoveToHolder"]').hide();
             $('#moreMultipleActions option[value*="/Document/Documents/MultipleCopyToHolder"]').hide();
         } else {
             $('#moreMultipleActions option[value*="/Document/Documents/MultipleMoveToHolder"]').show();
             $('#moreMultipleActions option[value*="/Document/Documents/MultipleCopyToHolder"]').show();
         }
     });

     $("#documentListContent").find('.grid').find('#toggle_check').live('click', function () {
         var a = $("#documentListContent").find('.grid').find('.item_check');
         var checkedCount = 0;

         $.each(a, function (i, val) {
             if (val.checked) {
                 checkedCount++;
             }
         });

         if (checkedCount > 1) {
             $('#moreMultipleActions option[value*="/Document/Documents/MultipleMoveToHolder"]').hide();
             $('#moreMultipleActions option[value*="/Document/Documents/MultipleCopyToHolder"]').hide();
         } else {
             $('#moreMultipleActions option[value*="/Document/Documents/MultipleMoveToHolder"]').show();
             $('#moreMultipleActions option[value*="/Document/Documents/MultipleCopyToHolder"]').show();
         }
     });
     
     $(document).ready(function () {
         
         var ajaxText = $("#ajax-indicator > span").text();
         $("div[dzone='dropzoneJsFoldersIcons']").dropzone({
             url: "<%=Url.Action("QuickSaveDragAndDropMultiple", "Documents", new {area = "Document"})%>",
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
                     formData.append('quickNew', 'true');
                     formData.append('hSaveAndContinue', 'false');
                     formData.append('mode', 'Normal');
                     formData.append('FolderDefined', 'true');
                     formData.append('hFolderId', $(file[0].previewElement).parent().attr('folderid'));
                     formData.append('hDocumentTypeId', 'RootDocumentType');
                     formData.append('author', '<%=this.ViewContext.HttpContext.User.Identity.Name%>');
                     formData.append('code', 'ddcode');
                     formData.append('versionTextBox', '1.0');
                 });
             },
             processingmultiple: function () {
                 $("#ajax-indicator > span").text("Creando documentos...");
                 $("#ajax-indicator").show();
             },
             successmultiple: function (file, result) {
                 if (!result.url || !result.url.trim()) {
                     alert(result.reason);
                     location.reload();
                 } else {
                     window.location = result.url;
                 }
             },
             errormultiple: function () {
                 $("#ajax-indicator > span").text(ajaxText);
                 $("#ajax-indicator").hide();
             }
         });
         var attributesFF = '<%=CustomFieldExtensions.GetColorAssignPermissions(Html, Model.Item)%>';
         //var attributesFF = '<%=CustomFieldExtensions.GetAttributesMetadataInfoRiskAssessment(Html, Model.Item)%>';
         if (attributesFF && JSON.parse(attributesFF)['style']) {
             $(".FF img").attr("style", JSON.parse(attributesFF)['style']+";border-radius: 15px;padding: 1px 0px 2px 2px");
         }

     });
     //contador de check
     function countChecked() {
         //para la lista de documentos
         var count = $(".ListContent input:checked").length;
         if ($("input[name='toggle_check']").is(':checked'))
         {
             count = $(".ListContent input:checked").length - 1;
         }
         
         $("#countCheckDocument").html("(" + count + ")");
         

         //para la lista de folders
         var countFolder = $("#Subcarpetaslistado input:checked").length;
         $("#countCheckFolder").html("(" + countFolder + ")");
         
     };
     
     $("input[type=checkbox]").live("click", countChecked);

     function validateCheckListDocuments(link) {
            var checkedDocs = $("#documentListContent table.grid .item_check:checkbox:visible:checked");
            var limit = <%=GlobalSettings.Current.CaseFolderVolumeSize > 0 ? (GlobalSettings.Current.CaseFolderVolumeSize/4) : 0%>;
            if (checkedDocs.length > 0 && checkedDocs.length > limit) {
                alert("<%=Html.Resource("Messages, MaximumNumberOfDocumentsToSendIs","{}")%>".replace("{}", limit));
                return true;
            }
            return false;
     }

     function TestToShowPopupExportCsv() {
         $("#PopupExportCsv").dialog({
             bgiframe: true,
             modal: true,
             open: loadPopupExportCsv(),
             autoOpen: false,
             height: 270,
             width: 480,
             position: "right",
             buttons: {
                 Aceptar: function () {
                     if ($(".Modified").is(":checked") || $(".Created").is(":checked")) {
                         $("#formExportCsvByDate").submit();
                         $(this).dialog("close");
                     }
                     else {
                         $(".field-validation-error").remove();
                         $("#Date").append("<span class= 'field-validation-error'> Debe seleccionar al menos una de las opciones </span>")
                         return false;
                     }
                 },
                 Cancelar: function () {
                     $(this).dialog('close');
                 }
             }
            
         });
     }

     function loadPopupExportCsv() {
         var url = AppConfig.baseUrl + "Document/Browser/ShowPopupExportCsv";
         $("#PopupExportCsv").load(url);
     }

     function openPopupExportCsv() {
         TestToShowPopupExportCsv();
         $("#PopupExportCsv").dialog("open");
     }


     function TestToShowPopupExportXml() {
         $("#PopupExportXml").dialog({
             bgiframe: true,
             modal: true,
             open: loadPopupExportXml(),
             autoOpen: false,
             height: 270,
             width: 480,
             position: "right",
             buttons: {
                 Aceptar: function () {
                     if ($(".Modified").is(":checked") || $(".Created").is(":checked")) {
                         $("#formExportXmlByDate").submit();
                         $(this).dialog("close");
                     }
                     else {
                         $(".field-validation-error").remove();
                         $("#Date").append("<span class= 'field-validation-error'> Debe seleccionar al menos una de las opciones </span>")
                         return false;
                     }
                 },
                 Cancelar: function () {
                     $(this).dialog('close');
                 }
             }

         });
     }

     function loadPopupExportXml() {
         var url = AppConfig.baseUrl + "Document/Browser/ShowPopupExportXml";
         $("#PopupExportXml").load(url);
     }

     function openPopupExportXml() {
         TestToShowPopupExportXml();
         $("#PopupExportXml").dialog("open");
     }
 </script>
</asp:Content>

<asp:Content ID="BrowserContent" ContentPlaceHolderID="ContentWrapper" runat="server">
    
     <%= Html.DrawPopupLabelOptions("popupLabelOptionsDocument",
            "(function(firstPosition,elementsAmount){ " +
                        "tagUtil.actionToExectute('" + Url.Action("MultipleLabeled", "CustomTags", new { area = "Network", Id = "", entity = "document"}) + "');" +
                    "$('#popupLabelOptionsDocument').dialog('close');"+
        "})",
         "function(){$('#popupLabelOptionsDocument').dialog('close');}", true, true)%>

    <%=Html.Hidden("showArchive",Model.Filter.FolderFilter.IsArchived) %>
    <%= Html.Hidden("browserHasCaseFolders",false)%>
    <%=Html.Hidden("treeViewPage",1) %>
    <%=Html.Hidden("showSubFoldersList",Model.ShowSubFoldersList) %>
    <%=Html.Hidden("showDocumentList",Model.ShowDocumentList) %>
    <div id="Ccontenidocontenido2columnas" folderid="<%=Model.Id%>" dzone="dropzoneJsFoldersIcons">
        
        <% if (!Model.HideBrowser) {%>
        <div id="Cexplorador">            
            <h2><%=Html.Resource("Document, Browser") %></h2>
                <%= Html.RenderFolderTree("browser", "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.Roots, c => ("<a href='" + Url.Action("Explore", "Browser", new { area = "Document", Id = c.Code }) + "'>" + Html.Encode(c.Name) + "</a>"), Model.SelectedPathFolders, Model.ExcludeFolders)%>                
        </div>
        <%} %>

        <div id="Ctextocontenido" class="<%= Model.HideBrowser ? "explorador-expanded" : "explorador" %>">
            <%using (Html.BeginForm("Search", "Search", new { area="Network" }, FormMethod.Get))
              {%>
            <div id="Busqueda">
                <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module = "Document", entity = "Document" });%>
            </div>
            <%}%>
            <div id="Ubicacion">
                <%=Html.SmartBrowser("smartBrowser", Model.Item, false) %>
            </div>
            <h2 moredetails = "Document/Documents/GetMinFolderInfo">
                <%=Html.ActionLink(Model.Item.Name, "Show", "Folders", new{ Id = Model.Item.Code },new{}) %>
                <% if (!Model.Item.IsProtected && !Model.Item.IsClosed && Model.CanEditFolders && Model.CanEditContent)
                   { %>
                <%=Html.ImageActionLink(Url.Content("~/Content/Images/folder_edit_big.png"),Html.Resource("Core, Edit").ToLower(), "Edit", "Folders", Html.Resource("Core, Edit").ToLower(), new { Id = Model.Item.Code })%>
                <%} %>
                
                <%=Html.ImageActionLink(Url.Content("~/Content/Images/folder_info.gif"), "", "Show", "Folders","", new { Id = Model.Item.Code }, new {Id = Model.Item.Id, Class = "FF"})%>

                <%if (Model.Item.IsClosed){ %>
                    <%=Html.Image(Url.Content(string.Format("~/Content/Images/closed{0}.png", (Model.Item.IsRecord) ? "Certified" : "")), Html.Resource("Document, closed"))%>
                <%} %>
                
                <%if (Model.Item.IsArchived){ %>
                    <%=Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"))%>
                <%} %>
            </h2>
            <%if(Model.ShowDocumentList || Model.ShowSubFoldersList){%>
                <%using (Html.BeginForm("Explore", "Browser", new { Id = Model.Item.Id }, FormMethod.Get))
                  {%>
                    <div id="Filtros">
                        <%= Html.Partial("BrowserFilter", Model.Filter) %>
                    </div>
                <%} %>
             <%} %>
           
            <%  //Ocultar botones de ALTA EXPEDIENTE/ ALTA DOCUMENTO/ ALTA CARPETA cuando los metadatos de la carpeta padre NO permiten ninguna creación #4387
                var notPermitNewFolder = ViewData["NotPermitNewFolder"] != null && ViewData["NotPermitNewFolder"].Equals(true);
                var notPermitNewCaseFolder = ViewData["NotPermitNewCaseFolder"] != null && ViewData["NotPermitNewCaseFolder"].Equals(true);
                var notPermitNewDocument = ViewData["NotPermitNewDocument"] != null && ViewData["NotPermitNewDocument"].Equals(true);
                if (!Model.ShowSubFoldersList){%>
                 <div class="Subcarpetasaccionesindependientes">
                    <% if (!Model.Item.IsClosed && Model.CanNewFolder && !notPermitNewFolder)
                        { %>
                        <%= Html.Button("newFolder",
                                Html.Resource("Core, NewF") + " " + Html.Resource("Document, folder").ToLower(),
                                HtmlButtonType.Button,
                                string.Format("location.href=\"{0}\"",
                                            Url.Action("New_Step1", "Folders", new { parentId = Model.Item.Id })))%>
            
                    <%} %>

                    <% if (!Model.Item.IsClosed)
                    {%>
                <% if (DocumentSettings.Current.HasCaseFolders && Model.CanNewCaseFolder && !notPermitNewCaseFolder)
                            {%>
                        <%=Html.Button("newCaseFolder", Html.Resource("Core, New") + " " + Html.Resource("Document, CaseFolder").ToLower(), HtmlButtonType.Button, string.Format("location.href=\"{0}\"", Url.Action("QuickNew", "CaseFolders", new { hFolderId = Model.Item.Id, hCaseFolderTypeId = (Model.CurrentRelatedCaseFolderType != null) ? Model.CurrentRelatedCaseFolderType.Id.ToString() : "", isCaseFolderTypeFixed = (Model.CurrentRelatedCaseFolderType != null && Model.IsCurrentRelatedCasefolderTypeFixed) ? "true" : ""})))%>
                        <% } %>    
                    <%} %>
              <%if (!Model.ShowDocumentList)
                          { %>
                     <%if (!Model.Item.IsClosed && Model.CanNewDocument && !notPermitNewDocument)
                          { %>
                            <%if (Model.CurrentRelatedDocumentType != null)
                            { %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = Model.Item.Id, hDocumentTypeId =  Model.CurrentRelatedDocumentType.Id.ToString(), isDocumentTypeFixed=Model.IsCurrentRelatedDocumentTypeFixed, mode=Model.CurrentRelatedMode })))%>
                            <%}else{ %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = Model.Item.Id, mode=Model.CurrentRelatedMode })))%>
                            <%} %>
                        <%} %>
                     <% if (notPermitNewCaseFolder || (!Model.ShowDocumentList && notPermitNewDocument) || notPermitNewFolder) { %>
                            <%=Html.HelpTooltip(HttpUtility.HtmlEncode(Html.Resource("Core,NotPermitNewContentsBySpecialMetadata")), 0, false,"helpFieldHelp1",Html.Resource("Core,NotPermitNewContentsBySpecialMetadata"))%>
                            <%} %>
                       <div id="Subcarpetaslistado" style="width: 290%;">
                        <span class="tdempty"><%=Html.Resource("Document, NoEntityFound", string.Format("{0}/{1}/{2}", Html.Resource("Document, Folders").ToLower(), DocumentSettings.Current.HasCaseFolders ? Html.Resource("Document, CaseFolders").ToLower() : string.Empty, Html.Resource("Document, Documents").ToLower())) %></span>
                        </div>
            

                     <%} %>
                     
                      </div>
             <%} %>
            
                 
            <%using (Html.BeginForm("MultipleDelete", "Documents", FormMethod.Post, new { id = "form" }))
              {%>
            <%=Html.Hidden("currentFolder", Model.Item.Id)%>
            <%= Html.Hidden("currentEnvironmentFolder", Model.Item.Id)%>
            <div >
                <%if(Model.ShowSubFoldersList){%>
                <div id="Subcarpetas">
                    <h3><%=Html.Resource("Document, SubFolders")%></h3>
                    <div class="Subcarpetasacciones">
                        <%=Html.DrawMultipleActions(Url, Model.SubfolderButtonActions, Model.SubfolderDropDownActions, 1,
                                                                 "Subcarpetasaccionesmultiples", "Subcarpetas")%>
                        <div class="Subcarpetasaccionesindependientes">
                            <% if (!Model.Item.IsClosed && Model.CanNewFolder && !notPermitNewFolder)
                               { %>
                                <%= Html.Button("newFolder",
                                      Html.Resource("Core, NewF") + " " + Html.Resource("Document, folder").ToLower(),
                                      HtmlButtonType.Button,
                                      string.Format("location.href=\"{0}\"",
                                                    Url.Action("New_Step1", "Folders", new { parentId = Model.Item.Id })))%>
            
                            <%} %>

                            <% if (!Model.Item.IsClosed)
                            {%>
                    <% if (DocumentSettings.Current.HasCaseFolders && Model.CanNewCaseFolder && !notPermitNewCaseFolder)
                                   {%>
                                <%=Html.Button("newCaseFolder", Html.Resource("Core, New") + " " + Html.Resource("Document, CaseFolder").ToLower(), HtmlButtonType.Button, string.Format("location.href=\"{0}\"", Url.Action("QuickNew", "CaseFolders", new { hFolderId = Model.Item.Id, hCaseFolderTypeId = (Model.CurrentRelatedCaseFolderType != null) ? Model.CurrentRelatedCaseFolderType.Id.ToString() : "", isCaseFolderTypeFixed = (Model.CurrentRelatedCaseFolderType != null && Model.IsCurrentRelatedCasefolderTypeFixed) ? "true" : ""})))%>
                                <% } %>    
                            <%} %>
                            
                            <%if (!Model.ShowDocumentList && !Model.Item.IsClosed && Model.CanNewDocument && !notPermitNewDocument)
                          { %>
                            <%if (Model.CurrentRelatedDocumentType != null)
                            { %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = Model.Item.Id, hDocumentTypeId =  Model.CurrentRelatedDocumentType.Id.ToString(), isDocumentTypeFixed=Model.IsCurrentRelatedDocumentTypeFixed, mode=Model.CurrentRelatedMode })))%>
                            <%}else{ %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = Model.Item.Id, mode=Model.CurrentRelatedMode })))%>
                            <%} %>
                        <%} %>
                            <% if (notPermitNewCaseFolder || (!Model.ShowDocumentList && notPermitNewDocument) || notPermitNewFolder) { %>
                            <%=Html.HelpTooltip(HttpUtility.HtmlEncode(Html.Resource("Core,NotPermitNewContentsBySpecialMetadata")), 0, false,"helpFieldHelp2",Html.Resource("Core,NotPermitNewContentsBySpecialMetadata"))%>
                            <%} %>
                        </div>
                        <div style="float: left">
                            <%=Html.ImageActionLink(Url.Content("~/Content/Images/Content_list.png"), "", "List", "CaseFolders", "Ver en listado de expedientes",new { Id = Model.Item.Code, hFolderId = Model.Item.Id })%>
                        </div>
                        
                    </div>
                     <div class="topPagination" style="float:right; padding-right: 36px;">
                    <%=Html.SimplePager(Model.SubFoldersPaged,Html.Resource("Document , Folders"))%>
                     </div>
                    <% Html.RenderPartial("Document", "SubFolderList", Model); %>
                    <%=Html.ExtendedPager(Model.SubFoldersPaged, Html.Resource("Document, Folders"), false, Model.Filter.FolderFilter.IsActive, "folder")%>
                </div>
                 <%} %>
            </div>
            
            <%=Html.Hidden("destinationFolder")%>
            <%=Html.Hidden("hHoldersId")%>
            <%=Html.Hidden("hholdersReference")%>
            <%=Html.Hidden("changeDocumentTypeFromHolder",true)%>
            <%=Html.Hidden("usingDocFree",false)%>
            <%=Html.Hidden("newDocTypeToDocFree",string.Empty)%>
            
            <%if(Model.ShowDocumentList){%>
            <div id="documentListContent" class="ListContent">
                <h3><%= Html.Resource("Document, Documents") %></h3>
                <div class="Caccioneslistado">
                    <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, 1, "Caccionesmultiples", "documentListContent")%>
                    <div class="Caccionesindependientes">
                        <%if (!Model.Item.IsClosed && Model.CanNewDocument && !notPermitNewDocument)
                          { %>
                            <%if (Model.CurrentRelatedDocumentType != null)
                            { %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = Model.Item.Id, hDocumentTypeId =  Model.CurrentRelatedDocumentType.Id.ToString(), isDocumentTypeFixed=Model.IsCurrentRelatedDocumentTypeFixed, mode=Model.CurrentRelatedMode })))%>
                            <%}else{ %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = Model.Item.Id, mode=Model.CurrentRelatedMode })))%>
                            <%} %>
                        <%} %>
                        <% if (notPermitNewDocument) { %>
                            <%=Html.HelpTooltip(HttpUtility.HtmlEncode(Html.Resource("Core,NotPermitNewContentsBySpecialMetadata")), 0, false,"helpFieldHelp3",Html.Resource("Core,NotPermitNewContentsBySpecialMetadata"))%>
                        <%} %>
                    </div>
                </div>
                <%=Html.ExtendedPager(Model.DocumentsPaged, Html.Resource("Document, Documents"), true, Model.Filter.DocumentFilter.IsActive, "document")%>
                
                <% Html.RenderPartial("Document", "DocumentsGrid", new DocumentListViewModel { Items = Model.DocumentsPaged, ListInfo = Model.DocumentsListInfo, CanEditDocuments = Model.CanEditDocuments, CanLabel = Model.CanLabel}); %>
                
                 <div class="Caccioneslistado">
                    <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, 1, "Caccionesmultiples", "documentListContent")%>
                    <div class="Caccionesindependientes">
                        <% if (!Model.Item.IsClosed && Model.CanNewDocument && !notPermitNewDocument)
                           { %>
                              <%if (Model.CurrentRelatedDocumentType != null)
                              { %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = Model.Item.Id, hDocumentTypeId = Model.CurrentRelatedDocumentType.Id.ToString() })))%>
                            <%}else{ %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = Model.Item.Id })))%>
                            <%} %>
                        <%} %>
                    </div>
                </div>
                <%=Html.ExtendedPager(Model.DocumentsPaged, Html.Resource("Document, Documents"), false, Model.Filter.DocumentFilter.IsActive, "document")%>
            </div>
             <%} %>
            <%} %>
        </div>
    </div>
    <%-- titulo de los popup que se ejecutan en esta vista --%>
    <div id="dialog-confirm" title="<%=Html.Resource("Messages, ConfirmationRequired")%>"></div>
    <div id="popupLabelOptionsDocument" title="sleccione"></div>
    <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
    <div id="PopupHolderSelection" title="Seleccione un documento esperado"></div>
    <div id="PopupFolderSingleSelection" title="Buscar carpeta por codigo"></div>
    <div id="PopupExportCsv" title="Reporte en CSV"></div>
    <div id="PopupExportXml" title="Reporte en Xml"></div>
    <div id="PopupFolderVerifyRecord" title="Verificar Record"></div>
    <div id="PopupValidateToDeleteMultiple"></div>
</asp:Content>
