<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation"%>
<%@ Import Namespace="Adapting.Core.Membership"%>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentFormViewModel>" %>

<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
    <%= Html.Include().Scripts(new[] { "ui.datepicker-es.js", 
                                        "EditFunctions.js", 
                                        "TabFunctions.js", 
                                        "PopupLib.js", 
                                        "ListFunctions.js", 
                                        "SwfUploadFunctions.js", 
                                        "PopupRebuildDocumentLib.js",
                                        
                                        "PopupLinkLib.js",
                                        "PopupSelectFolderLib.js",
                                        "workflow-tooltip.js",
                                        "CommentsFunctions.js",
                                        "FormMetadataEvents.js"}).Join().Compress().Render()%>
    
    <script type="text/javascript" src="<%=Url.Content("~/Content/Javascript/jssocials/jssocials.min.js")%>"></script>
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/font-awesome/css/font-awesome.min.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/jssocials/jssocials.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/jssocials/jssocials-theme-flat.css") %>" type="text/css" />

    <script type="text/javascript">

        function RequestActionConfirmationExternal(message, action, notItemSelectedMessage) {
            if (confirm(message)) {
                if ($('#form').length > 0) {
                    $("#form").attr("method", "get");
                    $("#tabMetadata input, #tabMetadata select").attr('disabled','disabled');
                    $("#tabBasicData textarea[id*='description']").attr('disabled', 'disabled');
                    $("input[value='']").attr('disabled','disabled');
                    $("#GoUrl").val("<%=Url.Action("Edit", new { Id = Model.Item.Code, Version = Model.Item.VersionLabel }) %>");
                    viewAndEditMethod(action)
                }
                else {
                    location.href = action;
                }
            }
        }
        
        function viewAndEditMethod(url) {
            $("#form").attr("action", url);
            $("#form").submit();
        }

        function SaveAndPreview() {
            $("#Preview").val(true);
            
            SubmitFormWithSwfUpload('',this,'<%=MessageType.Info %>','<%= Html.Resource("Core, WaitUploadingFile")%>');
        }

        function validateChangeRegistryModeAndSubmitFormWithSwfUpload(oldRegistryMode, actionToRedirect, originalAction) {

            if (originalAction) {
                $("#form").attr("action", $("#orginalFormAction").val());
            }

            if (oldRegistryMode != "" && typeof $("#mode:checked").val() != "undefined" && oldRegistryMode != $("#mode:checked").val()) {

                var response = confirm('<%= Html.Resource("Document, ChangeRegistryModeConfirmation")%>');

                if (response) {

                    SubmitFormWithSwfUpload(actionToRedirect, this, '<%=MessageType.Info %>', '<%= Html.Resource("Core, WaitUploadingFile")%>');
                    //$("#form").submit();

                }
            }
            else {
                SubmitFormWithSwfUpload(actionToRedirect, this, '<%=MessageType.Info %>', '<%= Html.Resource("Core, WaitUploadingFile")%>');
                //$("#form").submit();
            }
        }

        function validateChangeRegistryModeAndSubmitFormWithSwfUploadInSaveAndContinue(oldRegistryMode, originalAction) {

            if (originalAction) {
                $("#form").attr("action", $("#orginalFormAction").val());
            }

            if (oldRegistryMode != "" && typeof $("#mode:checked").val() != "undefined" && oldRegistryMode != $("#mode:checked").val()) {

                var response = confirm('<%= Html.Resource("Document, ChangeRegistryModeConfirmation")%>');

                if (response) {

                    $(this).attr('disabled', true);
                    $("#hSaveAndContinue").val("true");
                    $("#Preview").val("false");

                    SubmitFormWithSwfUpload('', this, '<%=MessageType.Info %>', '<%= Html.Resource("Core, WaitUploadingFile")%>');
                    //$("#form").submit();
                }
            }
            else {
                $(this).attr('disabled', true);
                $("#hSaveAndContinue").val("true");
                $("#Preview").val("false");

                SubmitFormWithSwfUpload('', this, '<%=MessageType.Info %>', '<%= Html.Resource("Core, WaitUploadingFile")%>');
                //$("#form").submit();
            }           
        }
        
        $(document).ready(function () {

             <% if (ConfigurationManager.AppSettings["HideSaveButton"] != null && ConfigurationManager.AppSettings["HideSaveButton"].ToLower() == "true")
               {%>
                    $("[name='saveCloseButton']").hide();
                    $('#saveCloseButton').hide();

             <%}%>

            

            $.ajax({

                type: "POST",
                url: AppConfig.baseUrl + 'Document/Documents/GetLastUpdate',
                data: "{id: '" + '<%= (Model.Item != null ? Model.Item.Id.ToString() : "") %>' + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (response) {

                    $("#lastUpdate").val(response);
                }
            });

            //Cambia el CSS del cajetín de otros documentos
            var currentDocument = document.getElementById("CurrentDocument");
            if (currentDocument != null) currentDocument.style.fontWeight = "bold";
            var otherDocuments = document.getElementsByName("DocsViewAndEdit");

            var index;
            for (index = 0; index < otherDocuments.length; index++) {
                otherDocuments[index].style.fontSize = "60%";
                otherDocuments[index].style.paddingTop = "3px";
                otherDocuments[index].style.paddingBottom = "2px";
            }

            //Generar etiquetas
            var a = $('#Cmenu1>div[class=Cacciones]').find('a[href*="/Tags/CreateLabel/"]');
            a.click(function (e) {
                e.preventDefault();
                $("#popupLabelOptions").dialog("open");
                document.getElementById('ui-dialog-title-popupLabelOptions').innerHTML = 'Etiqueta nuevo radicado';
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
            <% }%>

}
        );

    </script>
    <!--Add-->
    <!--Generar etiquetas del documento-->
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

   <!--Generar etiquetas de metadatos OrganizationDataBaseLink-->
        <%if(!Model.IsNew())
          {%>
        <%=Html.DrawPopupLabelOptions("popupLabelMetadataOptions", "javaScript:fCreateLabelForMetadata();",
                                                      "function(){$('#popupLabelMetadataOptions').dialog('close');}", true,
                                                      true)%>
        <%=Html.Hidden("orgId")%>
         <%=Html.Hidden("code", Model.Item.Code)%>
         <% } %>
    <!--EndAdd-->

</asp:Content>
<asp:Content ID="ContentEditDocumentHeader" ContentPlaceHolderID="LocationWrapper"
    runat="server">
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Folder, false) %>
    </div>
    <% if (Model.IsNew())
       {
           Html.RenderPartial("Document", "DocumentNewHeader", Model);
       }
       else
       { %> 
           <%Html.RenderPartial("Document", "DocumentHeader", Model.Item);
       }%>
</asp:Content>
<asp:Content ID="ContentEditDocument" ContentPlaceHolderID="MainContent" runat="server">
    
    <% if(Model.CanChangeDocumentTypeOnHolder)
        {%>
            <%= Html.Hidden("messageToShowOnChangeTypeHolder",Html.Resource("Messages, ChangeTypeForHolder")) %> 
     <% }%>

    <%
        using (Html.BeginForm("Save", "Documents", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {
    %>
    <%= Html.HiddenFor(x => x.Id) %>
    
    <%= Html.Hidden("lastUpdate") %>
    <%= Html.Hidden("destinationFolder","") %>
    <%= Html.Hidden("hHoldersId")%>
    <%=Html.Hidden("ids_check",Model.Item.Id)%>
	<% if(Model.CanChangeDocumentTypeOnHolder)
       {%>
            <%= Html.Hidden("changeDocumentTypeFromHolder", true) %>
    <% }else
       { %>
            <%= Html.Hidden("changeDocumentTypeFromHolder", false) %>
    <% } %>
    <%=Html.Hidden("usingDocFree",false)%>
    <%=Html.Hidden("newDocTypeToDocFree",string.Empty)%>
    <%= Html.Hidden("filesAnnexsTempId", Model.FileTempToAnnexes != null ? string.Join(",",Model.FileTempToAnnexes) : "")%>
    <%= Html.Hidden("version", Model.Item.VersionLabel)%>
    <%= Html.Hidden("currentFolder", Model.Item.Folder != null ? Model.Item.Folder.Id : Guid.Empty) %>
    <%= Html.Hidden("fileTempName", Model.FileTempName) %>
    <%= Html.Hidden("quickNew", Model.IsQuickNew) %>
    <%= Html.Hidden("FolderDefined", Model.IsFolderDefined)%>
    <%= Html.Hidden("versionSerieId", Model.Item.VersionSerieId) %>
    <%= Html.Hidden("versionLabel", Model.Item.VersionLabel) %>
    <%= Html.Hidden("versionDetail", Model.Item.VersionDetail) %>
    <%= Html.Hidden("latestVersion", Model.Item.IsActiveVersion) %>
    <%= Html.Hidden("isDraft", Model.Item.IsDraft) %>
    <!--%= Html.Hidden("Holder", string.IsNullOrEmpty(Model.Holder) ? Model.Holder.Id.ToString() : "") %-->
    <%= Html.Hidden("Holder", Model.Holder) %>
    <%= Html.Hidden("caseFolderId", Model.CaseFolderId) %>
    <%= Html.Hidden("caseFolderElementId", Model.CaseFolderElementId) %>
    <%= Html.Hidden("formNew", Model.IsFormNew) %>
    <%= Html.Hidden("hSaveAndContinue") %>
    <%= Html.Hidden("Preview",false) %>   
    <%= Html.Hidden("SiteViewUrl", Model.SiteViewUrl)   %>
    <%= Html.Hidden("currentEnvironmentFolder", Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id)%>
    <%= Html.Hidden("orginalFormAction", Url.Action("Save"))%>
   
    <%= Html.CustomFieldTabsWithComments(Model.Item.EntityType, Model.Item, true) %>
    <% if (!Model.IsNew())
       { %>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%} %>
    <%  Html.RenderPartial("DocumentEdit", Model); %>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("selectedTab",Model.SelectedTab)%>
        <%= Html.Hidden("GoUrl",Model.GoUrl)%>
        
        <%=Html.SubmitButton("saveCloseButton", Html.Resource("Core, Save"), new { onclick = "javaScript:validateChangeRegistryModeAndSubmitFormWithSwfUpload(\'" + Model.OldRegistryMode + "\', \'" + Model.ActionToRedirect + "\', true); return false;" })%>
        
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue"), new { onclick = "javaScript:validateChangeRegistryModeAndSubmitFormWithSwfUploadInSaveAndContinue(\'" + Model.OldRegistryMode + "\', true); return false;" })%>
        
        <% if (!Model.IsNew())
           {
               switch (Model.ShowViewAndEdit)
               {
                   case DocumentMainFileType.Swf:%>
                       <%= Html.Button("ViewAndEdit", Html.Resource("Core, ViewAndEdit"), HtmlButtonType.Button, string.Format("javaScript:viewAndEditMethod(\'{0}\');", Url.Action("ViewAndEditFlash", new { Id = Model.Item.Code })))%>
                    <% break;
                   case DocumentMainFileType.Image:%>
                       <%= Html.Button("ViewAndEdit", Html.Resource("Core, ViewAndEdit"), HtmlButtonType.Button, string.Format("javaScript:viewAndEditMethod(\'{0}\');", Url.Action("ViewAndEditImage", new { Id = Model.Item.Code })))%>
                    <% break;
                   case DocumentMainFileType.Mht:
                   case DocumentMainFileType.Mail:
                   case DocumentMainFileType.Pdf:%>
                       <%= Html.Button("ViewAndEdit", Html.Resource("Core, ViewAndEdit"), HtmlButtonType.Button, string.Format("javaScript:viewAndEditMethod(\'{0}\');", Url.Action("ViewAndEditPdf", new { Id = Model.Item.Code })))%>
                    <% break;
                   case DocumentMainFileType.Tif:%>
                       <%= Html.Button("ViewAndEdit", Html.Resource("Core, ViewAndEdit"), HtmlButtonType.Button, string.Format("javaScript:viewAndEditMethod(\'{0}\');", Url.Action("ViewAndEditTif", new { Id = Model.Item.Code })))%>
                    <% break;
                    case DocumentMainFileType.Multimedia:%>
                       <%= Html.Button("ViewAndEdit", Html.Resource("Core, ViewAndEdit"), HtmlButtonType.Button, string.Format("javaScript:viewAndEditMethod(\'{0}\');", Url.Action("ViewAndEditMultimedia", new { Id = Model.Item.Code })))%>
                    <% break;
                    case DocumentMainFileType.Document:%>
                       <%= Html.Button("ViewAndEdit", Html.Resource("Core, ViewAndEdit"), HtmlButtonType.Button, string.Format("javaScript:viewAndEditMethod(\'{0}\');", Url.Action("ViewAndEditDocument", new { Id = Model.Item.Code })))%>
                    <% break;
               }
           } %>
        <% if (!Model.IsNew() && !Model.Item.IsDraft && !Model.Item.IsRecord && !Model.Item.IsArchived && !Model.Item.Folder.IsClosed &&
                (!Model.Item.IsLocked || (Model.Item.IsLocked && Model.Item.LockedBy == HttpContext.Current.User.Identity.Name))  // Y no esta bloqueado
                && (HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner)
                    || HttpContext.Current.User.Identity.Name == Model.Item.Author || ServiceLocator.Current.GetInstance<IAuthorizationService>().CheckAccess(HttpContext.Current.User, new[] { "Document_Edit", "Document_Delete" })))
            { %>               
                <%= Html.Button("ConvertToDraft", Html.Resource("Document, ConvertToDraft"), HtmlButtonType.Button, string.Format("javaScript:RequestActionConfirmationExternal(\'{0}\',\'{1}\');", Html.Resource("Document, ConvertToDraftAlert"), Url.Action("ConvertToDraft", new { Id = Model.Item.Code }))) %>
           <% } %>
        <% if (!Model.IsNew())
           { %>
        <%= Html.Button("CancelEdit", Html.Resource("Core, Cancel"), HtmlButtonType.Button, "window.location='" + Url.Action("Show", new { Id = Model.Item.Code, Version = Model.Item.VersionLabel }) + "';")%>
        <%} %>

        <%= Html.ActionLink(Html.Resource("Core,BackTo", Html.Resource("Document, Browser").ToLower()),Model.Item.Parent!=null&& Model.Item.Parent.GetType()==typeof(CaseFolder)?"CaseFolderExplore": "Explore", "Browser", new { Id = Model.Item.Parent != null ? ((StaticContent)Model.Item.Parent).Code : string.Empty }, new { })%>
        
        <br/>
        <%if(DocumentSettings.Current.ShowDocumentRenderViewFormOptions){%>
            <br/>

            <%= Html.Resource("Core, SaveAndPreview") %>
            <%=Html.DropDownList("siteView", new SelectList(Model.SiteViews, "Id", "Name", Model.SiteView))%>
            <%= Html.SubmitButton("saveAndViewButton", Html.Resource("Core, Accept"), new {id = "saveAndViewButton", Class = "saveAndViewButton", onclick = "$(this).attr(\'disabled\', true);$(\"#hSaveAndContinue\").val(\"true\");$(\"#Preview\").val(\"true\");" + string.Format("SubmitFormWithSwfUpload(\'{0}\',this,\'{1}\',\'{2}\');", string.Empty, MessageType.Info, Html.Resource("Core, WaitUploadingFile")) })%>
        <%} %>
         <%if (Model.Preview && ViewData.ModelState.IsValid)
         {%>
            <script type="text/javascript">
                $(document).ready(function () {
                    window.open($("#SiteViewUrl").val());
                });
            </script>
         <%}%>
    </div>
    <%} %>
    <div id="PopupFolderSelection" title="Seleccione una carpeta">
    </div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta">
    </div>
    <div id="PopupViewAndEdit" title="Edite el documento">
    </div>
    
    <div id="PopupHolderSelection" title="Seleccione un documento esperado"></div>
    <div id="PopupFolderSingleSelection" title="Buscar carpeta por codigo"></div>
    <div id="PopupRebuildDocument" title="<%= Html.Resource("Document, RebuildDocFromTemplate") %>"></div>

    <script type="text/javascript">

        $(document).ready(function () {
            $('#Popupkeywords').bind('dialogopen', function () {
                $("#Popupkeywords").dialog('option', 'width', 450);
                $('#Popupkeywords').dialog('option', 'position', 'center');
            });
			$("#caption-112 i.schema_table visible_schema_table").css("background-color", "black");
			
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
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions, Model.Item.Id.ToString(), Model.Item.IsLocked, Model.Item.LockedBy != null ? Model.Item.LockedBy.ToString() : "")%>
</asp:Content>
