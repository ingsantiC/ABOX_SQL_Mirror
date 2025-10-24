<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Common.Util" %>

<asp:Content ContentPlaceHolderID="Head" runat="server" ID="documentHead">
     <%= Html.Include().Scripts(new[] { "TabFunctions.js", "PopupLib.js", "SwfUploadFunctions.js" }).Join().Compress().Render()%>   
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="LocationWrapper" runat="server">
    
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Folder, false) %>
    </div>
    
    <div id="Datosdocumento"></div>
    
</asp:Content>

<asp:Content ID="NewDocumentMainContent" ContentPlaceHolderID="MainContent" runat="server">            
    
    <div class="tabs">
        <ul>
            <li id="li0">
                <a id="atabContent0" class="selected" href="#">Selección tipo</a>
            </li>
        </ul>
    </div>      

    <% using (Html.BeginForm("New_Step1", "Documents", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
    {%>
    
    <%= Html.Hidden("hFolderId", Model.Item.Folder != null ? Model.Item.Folder.Id : Guid.Empty) %>
    <%= Html.Hidden("Holder", Model.Holder) %>
    <%= Html.Hidden("caseFolderId", Model.CaseFolderId) %>
    <%= Html.Hidden("caseFolderElementId", Model.CaseFolderElementId) %>
    <%= Html.Hidden("hasNotLinkedDocumentTypes", true)%>
    <%= Html.Hidden("customFolder",Model.CustomFolder) %>   
    <%= Html.Hidden("isDocumentTypeFixed", Model.IsDocumentTypeFixed)%>

    <div id="tabBasicData" class="tab-content">

        <table class="grid">    
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Label(Model.Item, "DocumentType", Html.Resource("Document, DocumentType"))%>
                </td>
                <td class="tcolumna2">
                    <%if (Model.IsDocumentTypeFixed && Model.Item.EntityType!=null && Model.Item.EntityType.Name!=null)
                      {%>
                      <%=Model.Item.EntityType.Name.SingleString%>
                      <%=Html.Hidden("hDocumentTypeId",Model.Item.EntityType.Id)%>
                      <%}else{%>
                    <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "DocumentTypes", new { id = ((Model.Item!=null && Model.Item.EntityType!=null && Model.Item.EntityType.Id!=Guid.Empty)?Model.Item.EntityType.Id.ToString():string.Empty), hasNotLinkedDocumentTypes = true }), Html.Resource("Core, SelectType"), Model.Item.EntityType, "730", "500")%>
                    <%}%>
                    <%=Html.ValidationMessage("hDocumentTypeId")%>
                    <%=Html.ValidationMessage("Holder")%>
                </td>
            </tr>
        </table>
        
       
        <% Html.RenderPartial("Document", "UploadFile", Model.UploadFileForm); %>
       <br />
        <%=Html.ValidationMessage("mainFile")%>     

         
    </div>    
    
    <div id="Caccionesficha">
           <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Button, string.Format("javaScript:SubmitFormWithSwfUpload(\'{0}\',this,\'{1}\',\'{2}\');", Url.Action("Explore", "Browser", new { Id = Model.Item.Folder.Id }), MessageType.Info, Html.Resource("Core, WaitUploadingFile")))%>
           <%= Html.ActionLink(Html.Resource("Core,Cancel"), "List", "Documents")%>
    </div>
    <%} // End Form %>  



</asp:Content>

