<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Core.Contents"%>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<DocumentFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>

<script type="text/javascript">
    // Detecta navegación desde atrás incluso antes del DOM
    if (!window.name || !window.name.startsWith("session-id:")) {
        window.name = "session-id:" + Date.now();
    } else {
        const navType = performance.getEntriesByType("navigation")[0]?.type;
        if (navType === "back_forward") {
            setTimeout(() => location.reload(), 1);
        }
    }

    function ReloadPage() {
        $("#form").attr("action","<%= Url.Action("New_step1", "Documents", new {area="Document"}) %>");
    }

    function ChangeCode(folderId, entityTypeId) {
        if (folderId == null || folderId == "") {
            var folder = $("#hFolderId").val();
        }
        else {
            var folder = folderId;
        }

        var entityTypeId = "";
        if (entityTypeId == null || entityTypeId == "") {
            entityType = $("#hDocumentTypeId").val();
        }
        else {
            entityType = entityTypeId;
        }

        $.ajax({
            type: "POST",
            url: AppConfig.baseUrl + "Document/Documents/ChangeCode",
            data: "folderId=" + folder + "&entityTypeId=" + entityType,
            success: function(data) {
                $("#code").val(data);
            }
        });

    }

    var formSubmitted = false;

    $(document).ready(function () {

        var selector = 'input[name!=lastUpdate][name!=actionToRedirect][name!=__RequestVerificationToken][name!=selectedTab]';
        var customSelector = "textarea, select";
        var customOriginalDataUrl = "";
        var formOriginalData = $(selector, $('#form')).serialize();
        

        $('#form').find(customSelector).each(function () {
            customOriginalDataUrl += this.value;
        });

        window.addEventListener("beforeunload", function (e) {
            var toreturn = null;
            var s = "You have unsaved changes. Really leave?";

            var customActualDataUrl = "";

            $('#form').find(customSelector).each(function () {
                customActualDataUrl += this.value;
            });

            if (!formSubmitted && ($(selector, $('#form')).serialize() !== formOriginalData || customOriginalDataUrl !== customActualDataUrl)) {
                toreturn = s;
            }
            if (toreturn != null) {
                (e || window.event).returnValue = null;
                return null;
            }
        });

        $("form").submit(function () {
            formSubmitted = true;
        });

        $("#hDocumentTypeId-link").click(function () {
            alert('<%=Html.Resource("Document, ChangeDocumentTypeAction") %>');
                
        });

        //valida si esta en la vista Ver y Editar para hacer ajuste en el ancho del titulo y no scrolear el contenedor. Tiquet #4811.
        if ("<%= HttpContext.Current.Request.Path.Contains("ViewAndEdit") ? "isViewAndEdit" : ""%>" == "isViewAndEdit") {
            $("#Localizationtitle input").not("input[type='hidden']").css({ "width": "98%" });
            $("#tabBasicData").css({ "overflow": "auto" });
        }

        $("#relatedAction-ReferenciaMultiple").click(function () {
            var action = AppConfig.baseUrl +"Document/Documents/MultipleReferences/?Code<%=Model.Item.Code%>";
            $("#form").attr("action", action);
            $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
            $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
            $('#PopupCaseFolderMultipleSelection').dialog("open");
            return false;
        });

        $("#PopupCaseFolderMultipleSelection").dialog({
            bgiframe: true,
            modal: true,
            open: LoadDocumentMultipleSelector,
            autoOpen: false,
            height: 600,
            width: 900,
            buttons: {
                Cancel: function () {
                    $(this).dialog('close');
                },
                Ok: function () {
                    var obj = $("#PopupCaseFolderMultipleSelection .row");
                    var id;
                    var ids = "";
                    jQuery.each(obj, function (i, val) {

                        id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                        ids += id + ",";
                    });

                    $("#directional").val($("#hBidirectional").val());
                    $("#targetCaseFolder").val(ids);

                    $('#form').submit();
                }
            }
        });

        //Ocultar jerarquia de DocumentType

        $.ajax({
            url: AppConfig.baseUrl + "Document/DocumentTypes/DrawEntityTypeInheritanceBuilder/",
            type: 'post',
            data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=DocumentTypes' + '&urlBase=' + AppConfig.baseUrl + '&hiddenHierarchyDocumentType=false',
               cache: false,
               success: function (data) {
                   $("#textDocumentType").empty();
                   $("#textDocumentType").append(data);
               },
               error: function (error) {
                   console.log(error)
               }
           });

        $("#hideOrShowDocumentType").click(function (e) {
            e.preventDefault();
            // Obtener el texto actual del elemento <a>
            var textoHideOrShow = $("#hideOrShowDocumentType");
            if (textoHideOrShow.text() === "Mostrar") {
                $.ajax({
                    url: AppConfig.baseUrl + "Document/DocumentTypes/DrawEntityTypeInheritanceBuilder/",
                    type: 'post',
                    data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=DocumentTypes' + '&urlBase=' + AppConfig.baseUrl + '&hiddenHierarchyDocumentType=true',
                    cache: false,
                       cache: false,
                       success: function (data) {
                          $("#textDocumentType").empty();
                          $("#textDocumentType").append(data);
                           textoHideOrShow.text("Ocultar"); // Cambiar el texto del enlace
                       },
                       error: function (error) {
                          console.log(error)
                       }
                  });
                
               }
               else {
                   $.ajax({
                       url: AppConfig.baseUrl + "Document/DocumentTypes/DrawEntityTypeInheritanceBuilder/",
                       type: 'post',
                       data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=DocumentTypes' + '&urlBase=' + AppConfig.baseUrl + '&hiddenHierarchyDocumentType=false',
                       cache: false,
                       success: function (data) {
                           $("#textDocumentType").empty();
                           $("#textDocumentType").append(data);
                           textoHideOrShow.text("Mostrar"); // Cambiar el texto del enlace
                       },
                       error: function (error) {
                           console.log(error)
                       }
                   });

               }
        });

        //Ocultar jerarquia de Parent

        $.ajax({
            url: AppConfig.baseUrl + "Document/Documents/DrawFolderInheritanceBuilder/",
            type: 'post',
            data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=Browser' + '&urlBase=' + AppConfig.baseUrl + '&showFolderImages=true&hiddenHierarchyFolder=true',
               cache: false,
               success: function (data) {
                   $("#textParent").empty();
                   $("#textParent").append(data);
               },
               error: function (error) {
                   console.log(error)
               }
           });

        $("#hideOrShowParent").click(function (e) {
            e.preventDefault();
            // Obtener el texto actual del elemento <a>
            var textoHideOrShow = $("#hideOrShowParent");
            if (textoHideOrShow.text() === "Mostrar") {
                $.ajax({
                    url: AppConfig.baseUrl + "Document/Documents/DrawFolderInheritanceBuilder/",
                    type: 'post',
                    data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=Browser' + '&urlBase=' + AppConfig.baseUrl + '&showFolderImages=true',
                       cache: false,
                       success: function (data) {
                           $("#textParent").empty();
                           $("#textParent").append(data);
                           textoHideOrShow.text("Ocultar"); // Cambiar el texto del enlace
                           $("#hidePopup").css("display", "none");
                       },
                       error: function (error) {
                          console.log(error)
                       }
                  });
                
               }
               else {
                   $.ajax({
                       url: AppConfig.baseUrl + "Document/Documents/DrawFolderInheritanceBuilder/",
                       type: 'post',
                       data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=Browser' + '&urlBase=' + AppConfig.baseUrl + '&showFolderImages=true&hiddenHierarchyFolder=true',
                       cache: false,
                       success: function (data) {
                           $("#textParent").empty();
                           $("#textParent").append(data);
                           textoHideOrShow.text("Mostrar"); // Cambiar el texto del enlace
                           $("#hidePopup").css("display", "contents");
                       },
                       error: function (error) {
                           console.log(error)
                       }
                   });

               }
           });

    });

    function LoadDocumentMultipleSelector() {
        var targetCaseFolder = $("#targetCaseFolder").val();
        var id = $("#Id").val();
        $("#PopupCaseFolderMultipleSelection").load(
            AppConfig.baseUrl + "Document/Browser/Explore",
            {
                prefix: "CaseFolderMultipleSelection",
                popupCaseFolderMultiResult: true,
                relationsPopup: true,
                popupSelectedCaseFolders: targetCaseFolder,
                selectedFolder: id,
                id: "<%=Model.Item != null ? Model.Item.Parent.Id.ToString() : string.Empty%>"
            }
        );
    }

    function validateNumber(e) {
        const pattern = /^[0-9]$/;

        return pattern.test(e.key)
    }

    window.addEventListener('DOMContentLoaded', (event) => {

        $("#class").change(function () {

            var FolderCode ="<%= (Model.Item.Folder.Code) %>"
            var EntityTypeCode = "<%= (Model.Item.EntityType.Code) %>"
            var ClassCode = $("#class").val();
            var URLD = window.location.host;
            var urlP = location.protocol;

            // Se realizo en contigencia, para no llamar el generador de codigo.
            if (true) {
                                                
                document.getElementById("DocCode").innerHTML = '<a href="#" id="ppp" onclick="CalculeCode()">Pendiente por asignar... </a> \n <input id="code" name="code" type="hidden" value="' + "<%=Model.Item.Code%>" + '"> \n <input id="generatedCode" name="generatedCode" type="hidden" value="' + "<%=Model.Item.Code%>"+ '">';

            }
            else {

                $.ajax({
                    type: "post",
                    url: urlP + "//" + URLD + "/Document/Documents/GetCode",
                    dataType: "json",
                    data: {
                        folderCode: FolderCode,
                        entityTypeCode: EntityTypeCode,
                        classCode: ClassCode
                    },
                    success: function (response) {
                        var html = document.getElementById("DocCode");
                        var code = html.textContent;
                        if (response != null || response != "" || code != "") {

                            code = code.replace(/ /g, "").replace(/(\r\n|\n|\r)/gm, "");
                            var data = html.innerHTML.replace(code, response);

                            if (code != response) {
                                document.getElementById("DocCode").innerHTML = data;
                                document.getElementById("code").innerHTML = "<%=Model.Item.Code%>";
                            }

                        }
                    }
                });

            }
            
        });
    });

    function CalculeCode() {
        $.ajax({
            type: "post",
            url: AppConfig.baseUrl + "Document/Documents/GetCode",
            dataType: "json",
            data: { folderCode: "<%= (Model.Item.Folder.Code) %>", entityTypeCode: "<%= (Model.Item.EntityType.Code) %>", classCode: $("#class").val() },
            success: function (result) {
                document.getElementById("ppp").remove();
                const a = document.createElement('a');
                a.setAttribute("id", "ppp");
                a.textContent = result;
                document.getElementById("DocCode").appendChild(a);
            },
            error: function (ee) {
                console.log(ee);
            }
        })
    }

</script>

    <style>
        #localizationtabs-description{
            width : calc(85% - 2px - .2em*2);
        }
    </style>

<div id="tabBasicData" class="tab-content">
<%= Html.Hidden("hasNotLinkedDocumentTypes", true)%>
<%= Html.Hidden("customFolder",Model.CustomFolder) %>
<%= Html.Hidden("targetCaseFolder")%>
<%= Html.Hidden("bidirectional")%>
            <table class="grid">
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Label(Model.Item, "DocumentType", Html.Resource("Document, DocumentType"))%>
                    </td>
                    <td class="tcolumna2"> 
                     <%=Html.ShowImageLink(Model.Item.EntityType.Image, FileRepository.ImageTypeRepository,
                                         Model.Item.EntityType.Name.SingleString,
                                         new Guid(DocumentType.DefaultDocTypeImageId), "width='16'",
                                         Url.Action("Show", "DocumentTypes",
                                                    new {area = "Document", id = Model.Item.EntityType.Id}, null))%>                                                                 
                        <% if (Model.IsNew())
                           {%>
                           <%if (Model.IsDocumentTypeFixed && Model.Item.EntityType!=null && Model.Item.EntityType.Name!=null){%>
                                <%=Model.Item.EntityType.Name.SingleString%>
                                <%=Html.Hidden("hDocumentTypeId",Model.Item.EntityType.Id)%>
                            <%}else{%>
                                <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "DocumentTypes", new { id = Model.Item.EntityType.Id, newMode = Model.IsNew(), hasNotLinkedDocumentTypes = true }), Html.Resource("Core, SelectType"), Model.Item.EntityType, "720", "500")%>
                             <%}%>
                             <%=Html.ValidationMessage("hDocumentTypeId")%>
                        <% } else { %>
                            <%--Draw Jerarquia tipos documentales--%>
                            <div id="textDocumentType" style="display: contents">  </div>                    
                                <%= Html.Hidden("hDocumentTypeId", Model.Item.EntityType != null ? Model.Item.EntityType.Id : Guid.Empty)%>
                        <% } %>

                        <%if (Model.Item.EntityType != null && Model.Item.EntityType.IsLocked)
                        { %>
                        <%=Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, BlockedDocumentType"))%>
                        <%} %>

                        <%if (Model.CaseFolderHolder != null && !Model.IsNew())
                        { %>
                            <div style="display: inline-block" moredetails = "Document/Documents/GetMinCaseFolderHolderInfo">
                                <%=Html.Image(Url.Content("~/Content/Images/Check-Verde.png"), new { Id = Model.CaseFolderHolder.Id })%>
                            </div>
                        <%} %>
                        <%if (Model.Item.EntityType != null && !Model.IsNew())
                        { %>
                        <div style="display: inline-block" moredetails = "Document/Documents/GetMinDocumentTypeInfo">
                            <%=Html.Image("~/Content/Images/help.png",new {Id = Model.Item.EntityType.Id})%>
                         </div>
                        <%} %>
                        <%--Mostrar o ocultar jerarquia--%>
                        <div style="display: inline-block">
                            <a href="#" id="hideOrShowDocumentType">Mostrar</a>
                        </div>
                    </td>
                </tr>
                <tr>
                 <% if (Model.Item.Class!=null){ %>

                    <td class="tcolumna1"><%=Html.Resource("Core, Class")%>:</td>
                    <td class="tcolumna2">
                    <% var list = Model.GetClassByMode(Model.Item.Class.Mode.ToString(),Html);%>  
                                <%if (list.Count != 1){  %>

                                        <%if(Model.Item.IsRecord){%>

                                            <%=Html.Label(String.Format("{0} ({1})", Model.Item.Class.Name.ToString(), Model.Item.Class.Mode.ToString())) %>
                                            <%=Html.Hidden("class",Model.Item.Class.Id) %>

                                        <%} else { %>
                                    
                                            <%=Html.DropDownList("class", list) %>                

                                        <%} %>

                                    <%}else{ %>

                                        <%=Html.Label(list.FirstOrDefault().Text) %>
                                        <%= Html.Hidden("class",list.FirstOrDefault().Value) %>
                             
                                    <%}%>
                        </td>
                <%} %>
            </tr>
                <tr>
                    <td class="tcolumna1">
                        <%= Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>
                    </td>
                    <td class="tcolumna2" id="DocCode">
                    <% if (Model.IsNew() && Model.IsCodeEditable)
                       { %>
                        <%= Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "Documents", new { oldCode = Model.Item.Code ?? "" }), new { maxlength = 50 })%>
                    <%}else{ %>
                        <%= Model.Item.Code %>
                        <%= Html.Hidden("code", Model.Item.Code) %>
                    <%} %>
                    <%= Html.ValidationMessage("code") %>
                    <%= Html.Hidden("generatedCode", Model.Item.Code) %>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1"><%= Html.Label(Model.Item, "Author", Html.Resource("Document, Author")) %></td>
                    <td class="tcolumna2"  moredetails="Document/Documents/GetMinUserInfo">
                        <%= Html.ActionLink(Model.AuthorName + " ["+ Model.Item.Author + "]","Show", "Users", new { Id = Model.Item.Author, Area = "Network" }, null) %>
                        <%= Html.Hidden("author", Model.Item.Author) %>   
                        <%= Html.Image("~/Content/Images/help.png",new {Id = Model.Item.Author})%>                  
                    </td>
                </tr>
                
                <tr>
                <td class="tcolumna1">
                <%
                    if (Model.Item.Folder is CaseFolder)
                    {%>
                    <%=Html.Resource("Document, CaseFolder")%>:
                <%
                    }
                    else
                    {%>
                    <%=Html.Resource("Document, ParentFolder")%>:
                <%
                    }%>
                </td>
                <td class="tcolumna2" moredetails="true">
                    <%--Draw jerarquia de padres--%>
                      <div id="textParent" style="display: contents">  </div>
                    <% if (!Model.IsQuickNew)
                           {%>
                                <% if (Model.Item.Parent != null && !Model.IsNew())
                               {
                                   var userName = HttpContext.Current.User.Identity.Name;
                                   if (userName == "partner" || userName == "super")
                                   { %>
                                        <% var actionL = Model.Item.Parent as CaseFolder != null ? "CaseFolderExplore" : "Explore"; %>
                                         <div id="hidePopup" style="display: contents">
                                                  <%=Html.ModalPopupWithUniqueResultWithoutLabel<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelectionWithFilter", "Folders",
                                               new { id = Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id, newMode = Model.IsNew() ? true : false, popupHolderSelector = false, allowOnlyFolders = true, SimpleCaseFolderResult = true, prefix = "hFolderId", popupName = "hFolderId" }), 
                                               "Selección de carpeta padre", Model.Item.Parent, "900", "400")%>
                                         </div>
                                   
                                                <%=Html.SubfolderInformationImage(Model.Item.Parent, true, Model.Item.Folder is CaseFolder) %>
                                 <%}else
                                   {%>
                                        <%=Html.SubfolderInformationImage(Model.Item.Parent, true, Model.Item.Folder is CaseFolder) %>
                                        <%= Html.Hidden("hFolderId", Model.Item.Parent.Id) %>                         
                                
                                 <%}%>
                            <% }else
                               { %>
                                    <% var actionL = Model.Item.Parent as CaseFolder != null ? "CaseFolderExplore" : "Explore"; %>
                                    <div id="hidePopup" style="display: contents">
                                    <%=Html.ModalPopupWithUniqueResultWithoutLabel<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelectionWithFilter", "Folders",
                                           new { id = Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id, newMode = Model.IsNew() ? true : false, popupHolderSelector = false, allowOnlyFolders = true, SimpleCaseFolderResult = true, prefix = "hFolderId", popupName = "hFolderId" }), 
                                           "Selección de carpeta padre", Model.Item.Parent, "900", "400")%>
                                        </div>
                            <% } %>
                            
                        <% }else
                           {%>
                            <%= Model.Item.Folder %>
                            <%= Html.Hidden("hFolderId", Model.Item.Folder.Id)%>
                        <% }%>
                        <%=Html.ValidationMessage("hFolderId")%>
                         <%--Mostrar o ocultar jerarquia--%>
                        <div style="display: inline-block">
                            <a href="#" id="hideOrShowParent">Mostrar</a>
                        </div>
                </td>
            </tr> 
                <tr>
                    <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "Title", Html.Resource("Document, Title")) %></td>
                    <td class="tcolumna2">
                    <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "title", value = Model.Item.Title ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = Model.Cultures, hideOtherCultures = false}); %>
                    <br />
                    <%=Html.ValidationMessage("title")%>                 
                    </td>
                </tr>
                
                  <tr id="versionTr" style="<%=Html.ShowVersionRow(Model)%>">
                    <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "Version", Html.Resource("Document, Version")) %>
                      <%=Html.HelpTooltip("WrongVersion", 0) %>
                        </td>
                    <td class="tcolumna2">
                    <%=Html.TextBox("versionTextBox", Html.GetVersion(Model))%>
                    <%=Html.ValidationMessage("version")%>                 
                    </td>
                </tr>

                <tr>
                    <td class="tcolumna1">
                        <%= Html.Label(Model.Item, "Keywords", Html.Resource("Document, Keywords")) %>
                    </td>
                    <td class="tcolumna2">                                             
                        <%= Html.ModalPopup<Keyword, Guid>("keywords", Url.Action("ShowKeywordsPopup", "Keywords", new { entityTypeCode = Model.Item.EntityType.Code}), Html.Resource("Document, Keywords"), Model.Item.Keywords)%>
                        <%= Html.ValidationMessage("keywords") %>
                    </td>
                </tr>
                      <%= Html.Hidden("oldRegistryMode", Model.OldRegistryMode)%>
                <%//if (DocumentSettings.Current.IsDocumentRegistryEnabled && (Model.IsNew() || (!Model.IsNew() && !Model.Item.IsRegistered)))%>
                      <%= Html.Hidden("canChangeRegistryMode", Model.CanChangeRegistryMode)%>
                    <%if (DocumentSettings.Current.IsDocumentRegistryEnabled && (Model.IsNew() || (!Model.IsNew() && Model.CanChangeRegistryMode)))
                   { %>
                <!-- Se oculta porque no se quiere mostrar en esta vista (#4727), modificado tras reasignación -->
                 <tr>
                    <td class="tcolumna1" hidden="true">
                        <%= Html.Label(Model.Item, "IsRegistered", Html.Resource("Document, Mode"))%>
                    </td>
                    <td class="tcolumna2" hidden="true">                                                                 
                        <%= Html.RadioButton("mode", DocumentRegistryMode.Normal, Model.Item.Mode == DocumentRegistryMode.Normal)%> <%=Html.Resource("Document, Normal")%>
                        <%= Html.RadioButton("mode", DocumentRegistryMode.In, Model.Item.Mode == DocumentRegistryMode.In)%> <%=Html.Resource("Document, In")%>
                        <%= Html.RadioButton("mode", DocumentRegistryMode.Out, Model.Item.Mode == DocumentRegistryMode.Out)%> <%=Html.Resource("Document, Out")%>                    
                        <%= Html.HelpTooltip("DocumentMode", 0)%>
                    </td>
                </tr>
                <% } else {%>               
                    <%= Html.Hidden("mode", Model.Item.Mode) %>
                <% } %>
                
                <% if (DocumentSettings.Current.HasDocumentWorkflow && Model.IsNew() && Model.InitialStates.Count() > 0)
                   { %>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Core, State") %>
                    </td>
                    <td class="tcolumna2">
                        <% if (Model.InitialStates.Count() == 1)
                            {%>
                                <span id="initialState"><%= Model.InitialStates.ToList()[0].Text %></span>
                                <%= Html.Hidden("state", Model.InitialStates.ToList()[0].Value)%>
                            <%}else
                            {%>
                                <%= Html.DropDownList("state", Model.InitialStates) %>
                            <%}%>                            
                    </td>
                </tr>
                <%}else{%>
                    <%= Html.Hidden("state", Model.Item.WorkflowState) %>
                <%} %>
                
                <%= Html.Hidden("stateDate", Model.Item.WorkflowStateDate) %>
                
                <% if (Model.AvailableLanguages != null && Model.AvailableLanguages.Count() > 1)
                   {%>
                <tr>
                    <td class="tcolumna1"><%=Html.Label(Model.Item, "language", Html.Resource("Core, language"))%>:</td>
                    <td class="tcolumna2">
                        <%= Html.DropDownList("language", Model.AvailableLanguages)%>
                    </td>
                </tr>   
                  <%} %>
                 <%if (GlobalSettings.Current.ShowGenerateStikertCaseFolders) {%> 

                     <%--Uso de TMSA--%><tr style ="display:none">
                        <td class="tcolumna1"><%=Html.Label(Model.Item, "DateAnnexCreated", Html.Resource("Document, OfficialDateDocument"))%>:</td>
                        <td class="tcolumna2">
                            <% if (Model.Item.OfficialDate.HasValue)
                           {%>
                                <%= Html.DateTimePicker("officialDate", Model.Item.OfficialDate.Value.ToLocalTime()) %> 
                          <%}else{ %>
                                <%= Html.DateTimePicker("officialDate") %> 
                            <%}%>                 
                        </td>
                    </tr>
                    
               
                     <%} %>
                 <%else{ %>
                
                     <%if (GlobalSettings.Current.ShowOfficialDate) {%> 
                    <tr>
                        <td class="tcolumna1"><%=Html.Label(Model.Item, "DateAnnexCreated", Html.Resource("Document, OfficialDateDocument"))%>:</td>
                        <td class="tcolumna2">
                            <% if (Model.Item.OfficialDate.HasValue)
                           {%>
                                <%= Html.DateTimePicker("officialDate", Model.Item.OfficialDate.Value.ToLocalTime()) %> 
                          <%}else{ %>
                                <%= Html.DateTimePicker("officialDate") %> 
                            <%}%>                 
                        </td>
                    </tr>
                    <%} %>
                  <%} %>
        
                <tr>
                    <td colspan="1" class="tcolumna1" >
                        <strong><%= Html.Label(Model.Item, "Description", Html.Resource("Core, Description"))%>:</strong><br />
                        <%= Html.HelpTooltip(Html.Resource("Core,DescriptionHelp"), 50, false,"helpFieldHelp",Html.Resource("Core,DescriptionHelp"))%>
                    </td>
                    <td  colspan="2" class="tcolumna2">
                        <%= Html.LocalizedContent("description", Model.Item.Description, Model.Cultures)%>                       
                        <%= Html.ValidationMessage("description")%>
                    </td>
                </tr>

                <% if (!Model.Item.IsRecord && !(Model.Item.EntityType as DocumentType).OnlyForms){ %>       
                <tr>
                    <td class="tcolumna1"><%=Html.Resource("Document, NumberOfPages") %></td>
                    <td class="tcolumna2">
                        <%=Html.TextBox("numberOfPages", Model.NumberOfPages, new { onkeypress="return validateNumber(event)" }) %>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1"><%=Html.Resource("Document, MainAnnex") %></td>
                    <td class="tcolumna2">
                    <%        
                        if (Model.Item.MainFile != null) 
                        {%>
                            <%= Html.ActionLink(Model.Item.MainFile.Name, "GetFile", "Documents", new { area = "Document", id = Model.Item.Code, version=Model.Item.VersionLabel }, null)%>
                            <br />
                        <%} %>
<%--                        <input type="file" id="mainFile" name="mainFile" value="<%= Model.Item.MainFile == null ? string.Empty : Model.Item.MainFile.Path %>"/>
--%>                     
                        <!-- Html.RenderPartial("SwfUploader", Model.UploadFileForm); %-->
                        <% Html.RenderPartial("DragAndDropUploader", Model.UploadFileForm); %>
                        <%=Html.ValidationMessage("mainFile")%>
                        <%=Html.ValidationMessage("fileName")%>
                        </td>                                

                </tr>                
                <%} %>
                
            </table>
        </div>
        
    <%= Html.CustomFields(Model.Item.EntityType, Model.Item, true, "tabMetadata", Model.Item.WorkflowState)%>

    <% if (GlobalSettings.Current.HasUserComments){%>
        <div id="tabComments" class="tab-content hidden_tabcontent">
            <div id="share" <% if (GlobalSettings.Current.TwitterUser.IsNullOrEmpty()) { %>style="display: none" <% } %>></div>
            <% if(Model.Item != null){ %>
               <%=Html.DrawCommentList(Url, HttpContext.Current.User, Model.Item)%>
            <%} %>
        </div>
    <% } %>

<% if(((DocumentType)Model.Item.EntityType).FormTemplates.Count == 1 )
       {
           var firstOrDefault = ((DocumentType) Model.Item.EntityType).FormTemplates.FirstOrDefault();
           if (firstOrDefault != null)
               %>
               <%=Html.Hidden("DocumentFormTemplate", firstOrDefault.Id.ToString())%>
    <%
       }%>

<div id="PopupCaseFolderMultipleSelection" title="Seleccione los expedientes a relacionar"></div>
