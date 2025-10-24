<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.PendingDocumentFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Common.Util" %>

<asp:Content ContentPlaceHolderID="Head" runat="server" ID="documentHead">
     <%= Html.Include().Scripts(new[] { "TabFunctions.js", "PopupLib.js", "SwfUploadFunctions.js" }).Join().Compress().Render()%>   
</asp:Content>


<asp:Content ID="NewDocumentMainContent" ContentPlaceHolderID="MainContent" runat="server">            
    
    <div class="tabs">
        <ul>
            <li id="li0">
                <a id="atabContent0" class="selected" href="#">Selección tipo</a>
            </li>
        </ul>
    </div>      

    <% using (Html.BeginForm("LoadDocuments", "PendingDocuments", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
    {%>
    
       
    <%= Html.Hidden("hasNotLinkedDocumentTypes", true)%>
    


    <div id="tabBasicData" class="tab-content">

        <table class="grid">    
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Label("DocumentType", Html.Resource("Document, DocumentType"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "../Document/DocumentTypes", new { hasNotLinkedDocumentTypes = true }), "Selección de Tipo", Model.Item.EntityType, "250", "400")%>
                    <%=Html.ValidationMessage("hDocumentTypeId")%>
                    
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
                        </td>                                

                </tr>    

        </table>
        
       
       

         
    </div>    
    
    <div id="Caccionesficha">
           <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Button, string.Format("javaScript:SubmitFormWithSwfUpload(\'{0}\',this,\'{1}\',\'{2}\');", Url.Action("Explore", "Containers"), MessageType.Info, Html.Resource("Core, WaitUploadingFile")))%>
           
    </div>
    <%} // End Form %>  



</asp:Content>

