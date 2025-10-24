<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.CaseFolderArchiveFormViewModel>" %>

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

    <% using (Html.BeginForm("LoadCaseFolder", "CaseFolderArchive", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
    {%>
    
   <%= Html.Hidden("hFolderId", Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty)%>
     <%= Html.Hidden("hasExcludedCaseFolderTypes", true)%>
        <div id="tabContent0" class="tab-content">
            <table class="grid">    
                <tr>
                    <td class="tcolumna1" style="width: 100px;">
                        <%=Html.Label(Model.Item, "CaseFolderType", Html.Resource("Document, CaseFolderType"))%>
                    </td>
                    <td class="tcolumna2">
                        <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hCaseFolderTypeId", Url.Action("ShowPopupCaseFolderTypeSelection", "../Document/CaseFolderTypes", new { hasExcludedCaseFolderTypes = true }), Html.Resource("Core, SelectType"), Model.Item.EntityType, "250", "400")%>
                        <%=Html.ValidationMessage("hCaseFolderTypeId")%>
                    </td>
                </tr>
            </table>
        </div>  
        <div id="Caccionesficha">
            <%= Html.Hidden("actionToRedirect", string.Empty) %>
            <%= Html.SubmitButton("continue", "Continuar") %>        
        </div>
    <%} // End Form %>  



</asp:Content>

