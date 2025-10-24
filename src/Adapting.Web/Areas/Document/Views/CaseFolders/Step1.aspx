<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<CaseFolderFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>

<asp:Content ContentPlaceHolderID="LocationWrapper" ID="CaseFolderLocationContent" runat="server">
    <%if (!Model.IsNew())
      { %>
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Parent, false)%>
    </div>
    <%} %>
</asp:Content>

<asp:Content ContentPlaceHolderID="MainContent" ID="CaseFolderStep1Content" runat="server">
    
    <div class="tabs">
        <ul>
            <li id="li0">
                <a id="atabContent0" class="selected" href=""><%=Html.Resource("Core, SelectEntity", Html.Resource("Document, CaseFolderType").ToLower()) %></a>
            </li>
        </ul>
    </div>
    
    <div class="tabs1"></div>
    
    <% using (Html.BeginForm("New_Step1", "CaseFolders", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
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
                        <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hCaseFolderTypeId", Url.Action("ShowPopupCaseFolderTypeSelection", "CaseFolderTypes", new { id = Model.Item.EntityType != null? Model.Item.EntityType.Code: CaseFolderType.RootCode, hasExcludedCaseFolderTypes = true }), Html.Resource("Core, SelectType"), Model.Item.EntityType, "740", "500")%>
                        <%=Html.ValidationMessage("caseFolderType")%>
                    </td>
                </tr>
            </table>
        </div>  
        <div id="Caccionesficha">
            <%= Html.Hidden("actionToRedirect", string.Empty) %>
            <%= Html.Hidden("hSaveAndContinue", true) %>
            <%= Html.SubmitButton("continue", "Continuar") %>        
        </div>
    <%} %>
</asp:Content>