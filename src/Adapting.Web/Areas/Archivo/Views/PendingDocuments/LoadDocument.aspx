<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.PendingDocumentFormViewModel>" %>

<%@ Import Namespace="Adapting.Common.Util" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
    <%= Html.Include().Scripts(new[] { "ui.datepicker-es.js", "EditFunctions.js", "TabFunctions.js", "PopupLib.js", "ListFunctions.js", "SwfUploadFunctions.js" }).Join().Compress().Render()%>
<script type="text/javascript">

//function warningMessage() {
//     
//				$( "#popuploader" ).dialog( {
//                    height: 180,
//                    modal: true,
//                    open: function () {
//                        $("#Loader").show();
//                    } );
//                    $("#popuploader").parent().find(".ui-dialog-titlebar.ui-widget-header").hide();
//                $("#popuploader").dialog("open");
//		
//    
//     $('#form').submit();
//}

function ReloadPage() {
        $("#form").attr("action","<%= Url.Action("LoadDocuments", "PendingDocuments", new {area="Archivo"}) %>");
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
            entityType = $("#hCaseFolderTypeId").val();
        }
        else {
            entityType = entityTypeId;
        }

        $.ajax({
            type: "POST",
            url: AppConfig.baseUrl + "Archivo/PendingDocuments/ChangeCode",
            data: "folderId=" + folder + "&entityTypeId=" + entityType,
            success: function (data) {

                //Cambio de carpeta según el tipo documental
                $("#hFolderId").val(data[0].folderId);
                $("#txthFolderId").text(data[0].folderName);
                var imagen = document.getElementById("folderImg").firstChild;
                imagen.title = data[0].folderName;
                imagen.alt = data[0].folderName;

                //Cambio de workflow y sus estados.
                $("#workflowName").text(data[0].workflowName);

                
                var url = '<%=Url.Action("GetWorkflowStates","../Document/Browser") %>';
                $.ajax({
                    url: url,
                    type: 'post',
                    dataType: "json",
                    data: 'area=Document&idWorkflow=' + data[0].workflowId,
                    success: function (data) {

                        var selectText = '<%=Html.Resource("Core, SelectEntity", Html.Resource("Workflow, WorkflowState"))%>'

                        $("#workflowState").empty();
                        
                        $.each(data, function (i, val) {
                            $("#workflowState").append("<option value='" + val.Id + "'>" + val.Name + "</option>");
                        });
                    }
                });
                
            }
        });
       
        
    }
    
    </script>
</asp:Content>

<asp:Content ID="ContentEditDocument" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("CreateDocuments", "PendingDocuments", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
    {
    %>
    <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.CustomFieldTabs(Model.Item.EntityType, Model.Item, true) %>
    <%= Html.Hidden("hasNotLinkedDocumentTypes", true)%>
    
    <%=Html.Hidden("uploading")%>
    <%=Html.Hidden("submited") %>
     <div id="popuploader">
         <div style="display: none; width: 100%; text-align: center;" id="Loader">               
                 <img id="loading" src="<%= this.ResolveUrl("~/Content/Images/ajax-loader1.gif") %>" alt="loading" />               
           </div>
        </div>
    <div id="tabBasicData" class="tab-content">
        <table id="uploadFileTable">
            <tbody>
               <tr>
                    <td class="tcolumna1" style="width: 100px;">
                        <%= Html.Resource("Document, DocumentType")%>*
                    </td>
                    <td class="tcolumna2">
                        <%= Html.ShowImage(Model.Item.EntityType.Image, FileRepository.ImageTypeRepository, Model.Item.EntityType.Name.SingleString, new Guid(DocumentType.DefaultDocTypeImageId)) %>
                        <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "../Document/DocumentTypes", new {newMode = true, hasNotLinkedDocumentTypes = true }), Model.Item.WorkflowState, Model.Item.EntityType, "900", "400")%>
                                <%=Html.ValidationMessage("hDocumentTypeId")%>
                    </td>
               </tr>
               <tr>
                    <td class="tcolumna1"><%= Html.Label(Model.Item, "Author", Html.Resource("Document, Author")) %></td>
                    <td class="tcolumna2">
                        <%= Model.Item.Author %>   
                        <%= Html.Hidden("author", Model.Item.Author) %>                     
                    </td>
                </tr>
               <%-- <tr>
                    <td class="tcolumna1"><%= Html.Resource("Document, Folder")%>*
                    </td>
                    <td class="tcolumna2">
                    <span id="folderImg"><%= Html.FolderImage(Model.Item) %></span>
                        <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelection", "../Document/Folders", new { id = Model.Item.Folder.Id, newMode = Model.IsNew() ? true : false }), "Selección la carpeta donde se guardarán", Model.Item.Folder, "450", "400")%>   
                        <%= Html.ValidationMessage("hFolderId")%>
                    </td>
                </tr>--%>
                <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, ParentFolder") %>: </td>
                <td class="tcolumna2">
                    <%-- borrar despues de la version 2.8<%=Html.ModalPopupWithUniqueResult<Folder, Guid>("hFolderId", Url.Action("ShowPopupFolderSelection", "Folders", new { selectedId = string.Empty, newMode= Model.IsNew() }), "Selección de carpeta", Model.Item.Parent ?? Model.RootFolder, "250", "400")%>--%>
                            <%=Html.ModalPopupWithUniqueResult<Folder, Guid>("hFolderId", Url.Action("ShowPopupFolderSelectionWithFilter", "../Document/Folders",
                                                                 new { id = Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id, newMode = Model.IsNew(), popupHolderSelector = false, allowOnlyFolders = false, SimpleCaseFolderResult = true, prefix = "hFolderId", popupName = "hFolderId", exceptionFolder = Model.Id }), 
                                          "Selección de carpeta padre", (Folder)Model.Item.Parent, "900", "400")%>
                <%= Html.ValidationMessage("hFolderId")%>
                </td>
            </tr>

                <tr>
                    <td class="tcolumna1">
                        <%= Html.Label(Model.Item, "Keywords", Html.Resource("Document, Keywords")) %>
                    </td>
                    <td class="tcolumna2">                                             
                        <%= Html.ModalPopup<Keyword, Guid>("keywords", Url.Action("ShowKeywordsPopup", "../Document/Keywords"), Html.Resource("Document, Keywords"), Model.Item.Keywords)%>
                        <%= Html.ValidationMessage("keywords")%>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1"><%=Html.Label(Model.Item, "language", Html.Resource("Core, language"))%>:</td>
                    <td class="tcolumna2">
                        <%= Html.DropDownList("language", Model.AvailableLanguages)%>
                    </td>
                </tr>
                <%if (Model.Item.EntityType.Workflow != null)
                { %>
                <tr>
                      <td class="tcolumna1">
                    <label for="">
                        <%=Html.Resource("Workflow, DocumentWorkflow")%></label>
                </td>
                <td class="tcolumna2">
                        <label id="workflowName"><%=Model.Item.EntityType.Workflow.Name.ToString()%></label> 
                </td>

                </tr>
                 <tr>
                      <td class="tcolumna1">
                    <label for="">
                        <%=Html.Resource("Archivo, WorkflowStateCurrent")%></label>
                </td>
                <td class="tcolumna2">
<%--$("#workflowState").append("<option value='" + val.Id + "'>" + val.Name + "</option>");--%>
                        <%=Html.DropDownList("workflowState",
                                        new SelectList(Model.WorksflowsStates, "Value.StateName", "Key"))%>
                      <%=Html.HelpTooltip("estadoWork", 0, true, "workflowsta", Html.Resource("Archivo, workflowState"))%>
                   
                </td>
                

                </tr>
                <% } %>
                
                <tr>
                    <td class="tcolumna1"><%= Html.Label(Model.Item, "Description", Html.Resource("Core, Description"))%></td>
                    <td class="tcolumna2">
                        <%= Html.LocalizedContent("description", Model.Item.Description, Model.Cultures)%>                       
                        <%= Html.ValidationMessage("description")%>
                    </td>
                </tr> 
                
                <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, Cantidad") %>*
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("cantidad",1)%>
                    <%=Html.ValidationMessage("cantidad")%>
                </td>
            </tr>

             <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Prefix") %>*
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("prefijo", "")%>
                    <%=Html.ValidationMessage("prefijo")%>
                     <%=Html.HelpTooltip("prefijo", 0, true, "prefix", Html.Resource("Archivo, PrefixDocument"))%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, Separador") %>
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("separador", "")%>
                    <%=Html.ValidationMessage("separador")%>
                     <%=Html.HelpTooltip("separador", 0, true, "separa", Html.Resource("Archivo, SimboloSeparador"))%>
                </td>
            </tr>
             <tr>
                 <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "prefix", Html.Resource("Archivo, Digits"))%>:
                </td>
                <td class="tcolumna2">
                  <%=Html.DropDownList("numdigito", new SelectList(Model.Digitos, "Key", "Value"))%>
                </td>
            </tr>
           
                <tr>
                    <td class="tcolumna1"><%=Html.Resource("Document, MainAnnex") %></td>
                    <td class="tcolumna2">
                    <%        
                        if (Model.Item.MainFile != null) 
                        {%>
                            <%= Model.Item.MainFile.Name%>
                            <br />
                        <%} %>
<%--                        <input type="file" id="mainFile" name="mainFile" value="<%= Model.Item.MainFile == null ? string.Empty : Model.Item.MainFile.Path %>"/>
--%>                     
                        <% Html.RenderPartial("SwfUploader", Model.UploadFileForm); %>
                        <%=Html.ValidationMessage("mainFile")%>
                        <%=Html.ValidationMessage("fileName")%>
                        </td>                                

                </tr>   
                 <tr>
                <td class="tcolumna1">
                   <%= Html.Resource("Archivo, Box")%>
                </td>
                <td class="tcolumna2" id="parent">
                    <%= Html.ImageActionLink(Html.ContainerSmallImage(new Container()).ToString(), string.Empty, "Explore", "Containers", "Explorar contenedor", new { area = "Archivo" })%>
                    <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hContainerId", Url.Action("ShowPopupContainerSelection", "Containers", new { loadFullMode = "True" }), "Selección de contenedor", Model.Container, "800", "500")%>
                    <%=Html.HelpTooltip("hContainerId", 0, true, "metadatosCont", Html.Resource("Archivo, MetadatosCont"))%>
                    <%= Html.ValidationMessage("hContainerId")%>
                </td>
            </tr>    
            
            <tr id="closeBox" <%if(Model.Container==null || (Model.Container!=null && !((Adapting.Archivo.Domain.ContainerType)Model.Container.EntityType).AllowsDocuments)){ %>style="display: none"<% } %>>
                <td class="tcolumna1">
                    <%= Html.Resource("Archivo, CloseContainer") %>
                </td>
                <td class="tcolumna2" >
                 <%= Html.CheckBox("closeBoxCheck")%>
                </td>
            </tr>  
            
            </tbody>
        </table>
    </div>
    <%= Html.CustomFields(Model.Item.EntityType, Model.Item, true)%>
    <script type="text/javascript">

function warningMessage() {
    $("#popuploader").dialog({
        height: 180,
        modal: true,
        open: function () {
            $("#Loader").show();
        } 
    });
                    $("#popuploader").parent().find(".ui-dialog-titlebar.ui-widget-header").hide();
                $("#popuploader").dialog("open");
		
    
     $('#form').submit();
}
</script>
    <div id="Caccionesficha">
       <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("selectedTab",Model.SelectedTab)%>
               <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Button, string.Format("javaScript:warningMessage();"))%>
        </div>
    <%} %>
</asp:Content>
