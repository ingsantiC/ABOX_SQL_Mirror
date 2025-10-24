<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.CaseFolderFormViewModel>" %>

<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>


<asp:Content ContentPlaceHolderID="LocationWrapper" ID="CaseFolderLocationContent" runat="server">
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Parent , false) %>
    </div>
    <% Html.RenderPartial("Document", "CaseFolderHeader", Model.Item); %>
</asp:Content>

<asp:Content ContentPlaceHolderID="Head" ID="Header" runat="server">
    <%= Html.Include().Scripts(new[] { "ui.datepicker-es.js", "EditFunctions.js", "TabFunctions.js", "PopupLib.js", "CommentsFunctions.js", "FormMetadataEvents.js" }).Join().Compress().Render()%>
    
    <script type="text/javascript" src="<%=Url.Content("~/Content/Javascript/jssocials/jssocials.min.js")%>"></script>
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/font-awesome/css/font-awesome.min.css") %>" type="text/css"/>
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/jssocials/jssocials.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/jssocials/jssocials-theme-flat.css") %>" type="text/css" />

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


        function ChangeCode(folderId, entityTypeId) {
            var folder;
            if (folderId == null || folderId == "") {
                 folder = $("#hFolderId").val();
            }
            else {
                 folder = folderId;
            }

            var entityType;
            if (entityTypeId == null || entityTypeId == "") {
                entityType = $("#caseFolderType").val();
            }
            else {
                entityType = entityTypeId;
            }
                 
            $.ajax({
                type: "POST",
                url: AppConfig.baseUrl + "Document/CaseFolders/ChangeCode",
                data: "folderId=" + folder + "&entityTypeId=" + entityType,
                success: function(data) {
                    $("#code").val(data);
                }
            });
        }

        var formSubmitted = false;

        $(document).ready(function () {
               <% if (ConfigurationManager.AppSettings["HideSaveButton"] != null && ConfigurationManager.AppSettings["HideSaveButton"].ToLower() == "true")
               {%>
                    $("[name='saveCloseButton']").hide();
                    $('#saveCloseButton').hide();

             <%}%>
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

            $.ajax({

                type: "POST",
                url: AppConfig.baseUrl + 'Document/CaseFolders/GetLastUpdate',
                data: "{code: '" + '<%= (Model.Item != null ? Model.Item.Code : "") %>' + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (response) {

                    $("#lastUpdate").val(response);
                }
            });
            <% if (Model.Item != null)
               { %>
                    $("#share").jsSocials({
                        showLabel: false,
                        showCount: false,
                        text: "<%= Html.Resource("Core, ContentSocialShareText").Replace("_twitter_", GlobalSettings.Current.TwitterUser).Replace("_title_", Html.Encode(Model.Item.Title != null ? Model.Item.Title.ToString(Thread.CurrentThread.CurrentCulture.Name) : "")) %>",
                        shareIn: "popup",
                        shares: ["email",
                        {
                            share: "twitter",           // name of share
                            label: "Tweet"             // share button text (optional)
                            //via: "artem_tabalin",       // custom twitter sharing param 'via' (optional)
                            //hashtags: "jquery,plugin"   // custom twitter sharing param 'hashtags' (optional)
                        }, "facebook", "googleplus", "linkedin", "pinterest", "stumbleupon"/*, "whatsapp"*/]
                    });
            <% } %>
 
            //drag&drop imagen

            var extensionSupportedAbox = ".png,.jpg,.jpeg,.gif,.bpm";

            //var Dropzone = require("dropzone");
            $("div#dropzoneJs").dropzone({
                url: "<%= Url.Action("UploadSwf", "SwfUploader", new {area = "Network"}) %>",
            maxFiles: 1,
            dictDefaultMessage: "Seleccione/Arrastre la imagen",
            dictFileTooBig: "El tamaño máximo es: {{maxFilesize}}MiB.",
            dictInvalidFileType: "Tipo de archivo invalido",
            autoProcessQueue: true,
            acceptedFiles: extensionSupportedAbox,
            init: function () {
                //Para reemplazar el archivo, que solo se pueda subir uno a la vez
                this.on("maxfilesexceeded", function (file) {
                    this.removeAllFiles();
                    this.addFile(file);
                });
            },
            success: function (file, result) {
                $("#fileTempId").val(result);
                $("#uploading").val("false");
                file.previewElement.classList.add("dz-success");
                file.previewElement.classList.remove("dz-processing");
            }
            });




            //Ocultar jerarquia de CaseFolderType

            $.ajax({
                url: AppConfig.baseUrl + "Document/CaseFolderTypes/DrawEntityTypeInheritanceBuilder/",
                type: 'post',
                data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=CaseFolderTypes' + '&urlBase=' + AppConfig.baseUrl + '&hiddenHierarchyDocumentType=false',
                cache: false,
                success: function (data) {
                    $("#textCaseFolderType").empty();
                    $("#textCaseFolderType").append(data);
                },
                error: function (error) {
                    console.log(error)
                }
            });

            $("#hideOrShowCaseFolderType").click(function (e) {
                e.preventDefault();
                // Obtener el texto actual del elemento <a>
                var textoHideOrShow = $("#hideOrShowCaseFolderType");
                if (textoHideOrShow.text() === "Mostrar") {
                    $.ajax({
                        url: AppConfig.baseUrl + "Document/CaseFolderTypes/DrawEntityTypeInheritanceBuilder/",
                        type: 'post',
                        data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=CaseFolderTypes' + '&urlBase=' + AppConfig.baseUrl + '&hiddenHierarchyDocumentType=true',
                        cache: false,
                        success: function (data) {
                            $("#textCaseFolderType").empty();
                            $("#textCaseFolderType").append(data);
                            textoHideOrShow.text("Ocultar"); // Cambiar el texto del enlace
                        },
                        error: function (error) {
                            console.log(error)
                        }
                    });

                }
                else {
                    $.ajax({
                        url: AppConfig.baseUrl + "Document/CaseFolderTypes/DrawEntityTypeInheritanceBuilder/",
                        type: 'post',
                        data: 'idContent=' + '<%=Model.Item.Id%>' + '&controller=CaseFolderTypes' + '&urlBase=' + AppConfig.baseUrl + '&hiddenHierarchyDocumentType=false',
                       cache: false,
                       success: function (data) {
                           $("#textCaseFolderType").empty();
                           $("#textCaseFolderType").append(data);
                           textoHideOrShow.text("Mostrar"); // Cambiar el texto del enlace
                       },
                       error: function (error) {
                           console.log(error)
                       }
                   });

               }
            });

            
        });
    </script>
	<script type="text/javascript">
        $(document).ready(function () {
            sizeMetadataEdit()
        });

        window.addEventListener("resize", function () {
            sizeMetadataEdit();
        });

        function sizeMetadataEdit() {

            if (window.innerWidth <= 920) {
                $(".tab-content .grid, .tab-content table").css("width", "63vw");
                $(".tab-content .grid, .tab-content table").css("overflow-y", "hidden");
                $(".tab-content .grid, .tab-content table").css("overflow", "auto");
                $(".tab-content .grid, .tab-content table").css("float", "left");
                $("caption").css("width", "62vw");
            }
            else if (window.innerWidth <= 960) {
                $("caption").css("width", "63vw");
                $(".schema_table").css("width", "63vw");
                $(".schema_table").css("float", "left");
                $(".schema_table").css("overflow", "auto");
            }
            else if (window.innerWidth <= 1097) {
                $("caption").css("width", "67vw");
                $(".schema_table").css("width", "63vw");
                $(".schema_table").css("float", "left");
                $(".schema_table").css("overflow", "auto");
            }
            else if (window.innerWidth <= 1242) {
                $("caption").css("width", "71vw");
                $(".schema_table").css("width", "67vw");
                $(".schema_table").css("float", "left");
                $(".schema_table").css("overflow", "auto");
            }
            else if (window.innerWidth <= 1280) {
                $("caption").css("width", "72vw");
                $(".schema_table").css("width", "71vw");
                $(".schema_table").css("float", "left");
                $(".schema_table").css("overflow", "auto");

            }
            else if (window.innerWidth <= 1366) {
                $("caption").css("width", "70vw");
                $(".schema_table").css("width", "70vw");
                $(".schema_table").css("float", "left");
                $(".schema_table").css("overflow", "auto");
            }
            else if (window.innerWidth <= 1536) {
                $("caption").css("width", "75vw");
                $(".schema_table").css("width", "75vw");
                $(".schema_table").css("float", "left");
                $(".schema_table").css("overflow", "auto");

            }
            else if (window.innerWidth <= 1745) {
                $("caption").css("width", "78vw");
            }
            else if (window.innerWidth <= 1920) {
                $("caption").css("width", "80vw");
            }
        }

    </script>
     <!--Add-->
   <!--Generar etiquetas de metadato OrganizationDataBaseLink-->
        <%if(!Model.IsNew())
          {%>
        <%=Html.DrawPopupLabelOptions("popupLabelMetadataOptions", "javaScript:fCreateLabelForMetadata();",
                                                      "function(){$('#popupLabelMetadataOptions').dialog('close');}", true,
                                                      true)%>
        <%=Html.Hidden("orgId")%>
         <%=Html.Hidden("code", Model.Item.Code)%>
         <% } %>
    <!--EndAdd-->

    <style>
        #localizationtabs-description{
            width: calc(85% - 2px - .2em*2);
        }
    </style>
</asp:Content>
<asp:Content ID="CaseFolderEditContent" ContentPlaceHolderID="MainContent" runat="server">


   <%    
   using (Html.BeginForm("Save", "CaseFolders", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
   {
    %>
    <%= Html.HiddenFor(x => x.Id) %>   
    <%= Html.Hidden("lastUpdate") %>
    <%= Html.Hidden("exceptionFolder",Model.Id)%>
    <%= Html.Hidden("currentParentFolder", Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty)%>
    <%= Html.Hidden("hSaveAndContinue") %> 
    <%= Html.Hidden("currentFolder",Model.Item.Parent!=null ? Model.Item.Parent.Id : Guid.Empty) %>
    <%= Html.CustomFieldTabsWithComments(Model.Item.EntityType, Model.Item, true) %>
    <% if (!Model.IsNew()) {%>
        <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>  
    <%} %>
    
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
             <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:</td>
                <td class="tcolumna2">           
                    <% if (Model.IsNew() && Model.IsCodeEditable)
                       { %>
                        <%= Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "CaseFolders", new { oldCode = Model.Item.Code ?? "" }))%>                        
                    <%}else{ %>
                        <%= Model.Item.Code %>
                        <%= Html.Hidden("code", Model.Item.Code) %>
                    <%} %>
                    <%= Html.Hidden("generatedCode", Model.Item.Code) %>
                    <%=Html.ValidationMessage("code")%>
                </td>
            </tr> 
            <tr>
                <td class="tcolumna1" style="width:100px;"><%=Html.Label(Model.Item, "CaseFolderType", Html.Resource("Document, CaseFolderType")) %>:</td>
                <td class="tcolumna2">
                        <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.EntityType.Id.ToString(): string.Empty,CaseFolderType.SmallEmptyCaseFolderImage, FileRepository.ImageTypeRepository, CaseFolderType.DefaultSmallEmptyFolderImageSource, string.Empty, "style='margin-right: 5px;'")%>
                              <div id="textCaseFolderType" style="display: contents">  </div>
                             <%=Html.Hidden("caseFolderType", Model.Item.EntityType.Id) %>
                     
                    <%if (Model.Item.EntityType != null && Model.Item.EntityType.IsLocked)
                    { %>
                    <%=Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, BlockedCasefolderType"))%>
                    <%} %>
               
                    <%if (Model.Item.EntityType != null)
                    { %>
                    <div style="display: contents" moredetails="Document/Documents/GetMinCaseFolderTypeInfo">
                    <%=Html.Image("~/Content/Images/help.png",new {Id = Model.Item.EntityType.Id})%>
                    </div>
                    <%} %>
                    <%=Html.ValidationMessage("caseFolderType")%>  
                     <%--Mostrar o ocultar jerarquia--%>
                    <div style="display: inline-block">
                        <a href="#" id="hideOrShowCaseFolderType">Mostrar</a>
                    </div>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Title", Html.Resource("Core, Name")) %>:</td>
                <td class="tcolumna2">           
                    <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "title", value = Model.Item.Title ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = Model.Cultures, hideOtherCultures = false }); %>
                    <br />
                    <%=Html.ValidationMessage("title")%>    
                </td>
            </tr>
           
            <tr>
                <td class="tcolumna1"><%= Html.Label(Model.Item, "Author", Html.Resource("Document, Author")) %>: </td>
                <td class="tcolumna2" moredetails="Document/Documents/GetMinUserInfo">
                    <%= Html.ActionLink(Model.AuthorName + " ["+ Model.Item.Author + "]","Show", "Users", new { Id = Model.Item.Author, Area = "Network" }, null) %>   
                    <%= Html.Hidden("author", Model.Item.Author) %>  
                    <%=Html.Image("~/Content/Images/help.png",new {Id = Model.Item.Author})%>                      
                </td>
            </tr>
           
            <% if (DocumentSettings.Current.HasCaseFolderWorkflow && Model.IsNew() && Model.InitialStates.Count() > 0)
               { %>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Core, State") %>:
                    </td>
                    <td>
                        <% if (Model.InitialStates.Count() == 1)
                            {%>
                                <%= Model.InitialStates.ToList()[0].Text %>
                                <%= Html.Hidden("state", Model.InitialStates.ToList()[0].Value)%>
                            <%}else
                            {%>
                                <%=Html.DropDownList("state", Model.InitialStates)%> 
                            <%}%>
                    </td>
                </tr>                
                <%}else{%>
                    <%= Html.Hidden("state", Model.Item.WorkflowState) %>
                <%} %>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, ParentFolder") %>: </td>
                <td class="tcolumna2" moredetails="true">
                    <% if (Model.Item.Parent != null)
                       {
                           var userName = HttpContext.Current.User.Identity.Name;
                           if (userName == "partner" || userName == "super")
                           { %>
                                <%= Html.ImageActionLink(Html.FolderSmallImage(Model.Item.Parent ?? Model.RootFolder).ToString(), Model.Item.Parent == null ? Model.RootFolder.Name : Model.Item.Parent.Name, Model.Item.Parent as CaseFolder != null ? "CaseFolderExplore" : "Explore", "Browser", Model.FolderHierarchy, new {Id = Model.Item.Parent != null ? Model.Item.Parent.Code : string.Empty, area = "Document"}) %>               
                                <%= Html.ModalPopupWithUniqueResult<Folder, Guid>("hFolderId", Url.Action("ShowPopupFolderSelectionWithFilter", "Folders", new {id = Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id, newMode = Model.IsNew(), popupHolderSelector = false, allowOnlyFolders = true, SimpleCaseFolderResult = true, prefix = "hFolderId", popupName = "hFolderId", exceptionFolder = Model.Id}), "Selección de carpeta padre", Model.Item.Parent, "900", "400") %>
                                <%= Html.ValidationMessage("parentFolder") %>
                                <%=Html.SubfolderInformationImage(Model.Item.Parent, true, Model.Item.Folder is CaseFolder) %>

                         <%}else
                           {%>
                                
                                <%=Html.SubfolderInformationImage(Model.Item.Parent, true, Model.Item.Folder is CaseFolder) %>
                                <%= Html.Hidden("hFolderId", Model.Item.Parent.Id) %>
                         <%}%>
                    <% }else
                       { %>
                        <%= Html.ImageActionLink(Html.FolderSmallImage(Model.Item.Parent ?? Model.RootFolder).ToString(), Model.Item.Parent == null ? Model.RootFolder.Name : Model.Item.Parent.Name, Model.Item.Parent as CaseFolder != null ? "CaseFolderExplore" : "Explore", "Browser", Model.FolderHierarchy, new { Id = Model.Item.Parent != null ? Model.Item.Parent.Code : string.Empty, area = "Document" })%>                
                        <%= Html.ModalPopupWithUniqueResult<Folder, Guid>("hFolderId", Url.Action("ShowPopupFolderSelectionWithFilter", "Folders", new {id = Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id, newMode = Model.IsNew(), popupHolderSelector = false, allowOnlyFolders = true, SimpleCaseFolderResult = true, prefix = "hFolderId", popupName = "hFolderId", exceptionFolder = Model.Id}),"Selección de carpeta padre", Model.Item.Parent, "900", "400") %>
                        <%= Html.ValidationMessage("parentFolder") %>
                    <% } %>
                </td>
            </tr>
             <tr>
                    <td class="tcolumna1">
                        <%= Html.Label(Model.Item, "Keywords", Html.Resource("Document, Keywords")) %>:
                    </td>
                    <td class="tcolumna2">                                             
                        <%= Html.ModalPopup<Keyword, Guid>("keywords", Url.Action("ShowKeywordsPopup", "Keywords", new { entityTypeCode = Model.Item.EntityType.Code}), Html.Resource("Document, Keywords"), Model.Item.Keywords)%>
                        <%= Html.ValidationMessage("keywords") %>
                    </td>
                </tr>    
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>:<br />
                        <%= Html.HelpTooltip(Html.Resource("Core,DescriptionHelp"), 50, false,"helpFieldHelp",Html.Resource("Core,DescriptionHelp"))%></td>
                <td class="tcolumna2">           
                   <%= Html.LocalizedContent("description", Model.Item.Description, Model.Cultures)%>
                    <%=Html.ValidationMessage("description")%>
                </td>
            </tr> 
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, CaseFolderCover")%></td>
                <td class="tcolumna2"><div class="dz-document-edit">
                    <div id ="dropzoneJs" class="dropzone"></div>
                    <%=Html.Hidden("fileTempId", Model.ImageTempId)%>
                    <%=Html.Hidden("uploading")%>
                    <%=Html.Hidden("submited") %>
                    </div>
                    <%= Html.ActionLink(string.Format("{0} {1}",Html.Resource("Core, Delete"),Html.Resource("Document, CaseFolderCover")).ToLower(),"DeleteCoverCaseFolder","CaseFolders",new {caseFolderId = Model.Item.Id},null) %>
                </td>
            </tr>
        </table>        
    </div>
     <%= Html.CustomFields(Model.Item.EntityType, Model.Item, true, "tabMetadata", Model.Item.WorkflowState)%>
     
    <% if (GlobalSettings.Current.HasUserComments){%>
        <div id="tabComments" class="tab-content hidden_tabcontent">
            <div id="share" <% if (GlobalSettings.Current.TwitterUser.IsNullOrEmpty()) { %>style="display: none" <% } %>></div>
             <%=Html.DrawCommentList(Url, User, Model.Item)%>
        </div>
    <% } %>

    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", string.Empty) %>
        <%= Html.Hidden("selectedTab", Model.SelectedTab)%>
        
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Button, string.Format("javaScript:saveCloseMethodAndDisable(\'{0}\',this);", Url.Action(Model.Item.Parent != null && Model.Item.Parent.GetType() == typeof(CaseFolder) ? "CaseFolderExplore" : "Explore", "Browser", new { Id = Model.Item.Parent != null ? Model.Item.Parent.Code : string.Empty })))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue"), new { onclick = "$(this).attr(\'disabled\', true);$(\"#hSaveAndContinue\").val(\"true\");$(\"#form\").submit()" })%>
        
        <% if (!Model.IsNew())
           { %>
        <%= Html.Button("CancelEdit", Html.Resource("Core, Cancel"), HtmlButtonType.Button, "window.location='" + Url.Action("Show", new { Id = Model.Item.Code }) + "';")%>
        <%} %>
                
	    <%= Html.ActionLink(Html.Resource("Core,BackTo", Html.Resource("Document, Browser").ToLower()), Model.Item.Parent is CaseFolder? "CaseFolderExplore": "Explore", "Browser", new { Id = Model.Item.Parent == null ? string.Empty : Model.Item.Parent.Code }, new { })%>
    </div>    

<%} %>

</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions, Model.Item.Id.ToString())%>
</asp:Content>