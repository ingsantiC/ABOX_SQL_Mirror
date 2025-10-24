<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Core.Contents"%>
<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<FolderFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<asp:Content ID="FolderLocationContent" ContentPlaceHolderID="LocationWrapper" runat="server">
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.IsNew() || !ViewData.ModelState.IsValid ? Model.Item.Parent : Model.Item, false,true) %>
    </div>

    <% Html.RenderPartial("Document", "FolderHeader", Model.Item); %>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"), Url.Content("~/Content/Javascript/PopupLib.js"),Url.Content("~/Content/Javascript/TabFunctions.js"),Url.Content("~/Content/Javascript/ListFunctions.js"))%>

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


    var blockF5 = false;

    //Funcion que evita que el F5 recarge el proceso evitando que se creen registros duplicados
    document.onkeydown = function (e) {
        tecla = (document.all) ? e.keyCode : e.which;
        if (blockF5) {
            if (tecla === 116) {
                alert("Opcion Deshabilitado mientras exista un proceso en ejecucion");
                return false;
            }
        }

    }
    function ChangeCode(folderId) {
        $.ajax({
            type: "POST",
            url: AppConfig.baseUrl + "Document/Folders/ChangeCode",
            data: "folderId=" + folderId,
            success: function(data) {
                $("#code").val(data);
            }
        });
    }

    var formSubmitted = false;

    $(document).ready(function () {

        //BorrarCmenu1
        $("#Cmenu1").css("display", "none");
        $('.OnSubmit').on('submit', function (e) {
            blockF5 = true;
        });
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
            url: AppConfig.baseUrl + 'Document/Folders/GetLastUpdate',
            data: "{code: '" + '<%= (Model.Item != null ? Model.Item.Code : "") %>' + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (response) {

                    $("#lastUpdate").val(response);
                }
            });
            });
</script>
<%
    using (Html.BeginForm("Save", "Folders", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data", Class ="OnSubmit" }))
    {
    %>
    <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.Hidden("lastUpdate") %>
    <%= Html.Hidden("exceptionFolder",Model.Id)%>
    <%= Html.CustomFieldTabs(Model.Item.EntityType, Model.Item, true) %>
    <% if (!Model.IsNew())
           { %>
            <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
        <%} %> 
        
    <%= Html.Hidden("hSaveAndContinue") %>
    <%= Html.Hidden("isNew", Model.IsNew()? 1:0)%>
    <%= Html.Hidden("currentParentFolder", Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty)%>
    <div id="tabBasicData" class="tab-content">    
        <table class="grid" >
             <tr>
                <td class="tcolumna1" style="width:100px;"><%=Html.Label(Model.Item, "FolderType", Html.Resource("Document, FolderType")) %>:</td>
                <td>
                
                    <%= Model.Item.EntityType != null ?
                        Model.Item.EntityType.Name.SingleString + Html.Hidden("FolderType", Model.Item.EntityType.Id) :
                        Html.DropDownList("folderType", new SelectList(Model.AllFolderTypes,"Id", "Name.SingleString",
                                                      Model.Item.EntityType == null
                                                          ? Guid.Empty
                                                          : Model.Item.EntityType.Id)).ToString() %>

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
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:</td>
                <td class="tcolumna2">
                <% if (Model.Item.Code != Folder.InboxCode && Model.Item.Code != Folder.RootCode)
                   {%>
                    <%=Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "Folders", new { oldCode = Model.Item.Code ?? string.Empty }))%>                    
                    <%=Html.ValidationMessage("code")%>
                <%} else {%>
                    <%= Model.Item.Code %>
                    <%= Html.Hidden("code", Model.Item.Code) %>
                <%} %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Label(Model.Item, "Author", Html.Resource("Document, Author")) %></td>
                <td class="tcolumna2">
                    <%= Model.Item.Author %>   
                    <%= Html.Hidden("author", Model.Item.Author) %>                     
                </td>
            </tr>
                <% if (Model.Item.Parent != null || Model.IsNew())
                   { %>
              <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, ParentFolder")%></td>
                 <td class="tcolumna2" moredetails="true">
                    <% if (Model.Item.Parent != null && !Model.IsNew())
                       {
                           var userName = HttpContext.Current.User.Identity.Name;
                           if (userName == "partner" || userName == "super")
                           { %>
                                 <%= Html.ImageActionLink(Html.FolderSmallImage(Model.Item.Parent).ToString(), string.Empty, Model.Item.Parent as CaseFolder != null ? "CaseFolderExplore" : "Explore", "Browser", Model.FolderHierarchy, new { Id = Model.Item.Parent.Code, area = "Document" })%>
                                 <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelectionWithFilter", "Folders",
                                        new { id = Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id, newMode = Model.IsNew(), popupHolderSelector = false, allowOnlyFolders = true, SimpleCaseFolderResult = true, prefix = "hFolderId", popupName = "hFolderId", exceptionFolder = Model.Id }),
                                        "Selección de carpeta padre", Model.Item.Parent, "900", "400")%>
                                 <%= Html.ValidationMessage("parentFolder")%>
                                 <%=Html.SubfolderInformationImage(Model.Item.Parent, true) %>
                         <%}else
                           {%>
                                <%=Html.DrawFolderInheritance((Model.Item!=null)?Model.Item.Parent:null, "Browser")%>
                                <%=Html.SubfolderInformationImage(Model.Item.Parent, true) %>
                                <%= Html.Hidden("hFolderId", Model.Item.Parent.Id) %>
                         <%}%>
                    <% }else
                       { %>
                             <%= Html.ImageActionLink(Html.FolderSmallImage(Model.Item.Parent).ToString(), string.Empty, Model.Item.Parent as CaseFolder != null ? "CaseFolderExplore" : "Explore", "Browser", Model.FolderHierarchy, new { Id = Model.Item.Parent.Code, area = "Document" })%>
                             <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelectionWithFilter", "Folders",
                                    new { id = Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id, newMode = Model.IsNew(), popupHolderSelector = false, allowOnlyFolders = true, SimpleCaseFolderResult = true, prefix = "hFolderId", popupName = "hFolderId", exceptionFolder = Model.Id }),
                                    "Selección de carpeta padre", Model.Item.Parent, "900", "400")%>
                             <%= Html.ValidationMessage("parentFolder")%>
                    <% } %>
                </td>
            </tr>
            <%} %>

            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "Keywords", Html.Resource("Document, Keywords")) %>
                </td>
                <td class="tcolumna2">                                             
                    <%= Html.ModalPopup<Keyword, Guid>("keywords", Url.Action("ShowKeywordsPopup", "Keywords", new { entityTypeCode = Model.Item.EntityType.Code}), Html.Resource("Document, Keywords"), Model.Item.Keywords)%>
                    <%= Html.ValidationMessage("keywords") %>
                </td>
            </tr>
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner))
               { %>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Label(Model.Item, "IsProtected", Html.Resource("Core, Protected"))%>
                    </td>
                    <td class="tcolumna2">
                        <%= Html.CheckBox("isProtected", Model.Item.IsProtected) %>&nbsp;                  
                        <%= Html.HelpTooltip("IsProtectedHelp", 0)%>                        
                    </td>                
                </tr>
                <%} else {%>
                    <%= Html.Hidden("isProtected", Model.Item.IsProtected) %>
                <%} %>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>:</td>
                <td class="tcolumna2">
                    <%= Html.LocalizedContent("description", Model.Item.Description, Model.Cultures)%>
                    <%=Html.ValidationMessage("description")%>
                </td>
            </tr>
           
    </table>         
    <br />
    </div>

    <%= Html.CustomFields(Model.Item.EntityType, Model.Item, true)%>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
                
        <%= Html.SubmitButton("saveCloseButton", Html.Resource("Core, Save"), new {onclick="javaScript:saveCloseMethodAndDisable('"+ Model.ActionToRedirect +"', this);"} )%>        
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue"), new { onclick = "$(this).attr(\'disabled\', true);$(\"#hSaveAndContinue\").val(\"true\");$(\"#form\").submit()" })%>
        
         <% if (!Model.IsNew())
         { %>
        <%= Html.Button("CancelEdit", Html.Resource("Core, Cancel"), HtmlButtonType.Button, "window.location='" + Url.Action("Show", new { Id = Model.Item.Code }) + "';")%>
        <%} %>
               
        <%= Html.ActionLink(Html.Resource("Core,BackTo", Html.Resource("Document, Browser").ToLower()),Model.Item.Parent!=null&& Model.Item.Parent.GetType()==typeof(CaseFolder)?"CaseFolderExplore": "Explore", "Browser", new { Id = Model.Item.Parent != null ? Model.Item.Parent.Code : string.Empty }, new { })%>
    
    </div>
	<script type="text/javascript">

				$(document).ready(function () {

					$(".schema_table").css("width", "170vh");
					$(".schema_table").css("position", "relative");
					$(".schema_table").css("overflow", "auto");
					
				});

	</script>
<%} %>

<div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
<div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>

</asp:Content>
