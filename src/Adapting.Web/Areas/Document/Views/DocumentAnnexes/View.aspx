<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentAnnexFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">

</asp:Content>

<asp:Content ID="Content9" ContentPlaceHolderID="LocationWrapper" runat="server">
   <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Document.Folder, false) %>
    </div>
    
    <% Html.RenderPartial("Document", "DocumentHeader", Model.Document); %>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    
           <div id="tabBasicData" class="tab-content">
        
        <table class="grid" id="uploadFileTable" style="display:block">
            <caption><%= Html.Resource("Document, Annex") %></caption>
            <tr>                
                <td class="tcolumna1"><%= Html.Resource("Core, File") %></td>
                <td class="tcolumna2">
                    <%= Html.FileImageActionLink(Model.Item, "ViewAndEditDocument", "DocumentAnnexes", new { area = "Document", id = Model.Item.Id, itemId = Model.Document.Id })%>&nbsp;
                    <%= Html.ActionLink(Model.Item.Name, "GetFile", "DocumentAnnexes", new { area = "Document", id = Model.Item.Id, itemId = Model.Document.Code, version = Model.Document.VersionLabel}, null)%>
                    <%=Html.ImageActionLink(Url.Content("~/Content/Images/downloadv.png"),"descarga","GetFile","File",new { area = "Network", id = Model.Id, repository = Model.Item.RepositoryName })%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, Author")%></td>
                <td class="tcolumna2">
                    <%= Model.Item.AuthorName %>                   
                </td>
            </tr> 
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Size")%></td>
                <td class="tcolumna2">
                    <%= Model.Item.Size.ParseFileSize() %>                   
                </td>
            </tr>    
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, MimeType") %></td>
                <td class="tcolumna2">
                    <%= Model.Item.MimeType %>
                </td>
            </tr>        
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Language") %></td>
                <td class="tcolumna2">
                    <%= Html.DisplayLanguageName(Model.Item.Language) %>
                </td>
            </tr>  
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Description") %></td>
                <td class="tcolumna2">                                
                    <%= Model.Item.Description %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "NumberOfPages", Html.Resource("Document, NumberOfPages")) %>
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.NumberOfPages %>
                </td>
            </tr>
        </table>
    </div>
    
    <% Html.RenderPartial("ViewActions", Model); %>
    
</asp:Content>