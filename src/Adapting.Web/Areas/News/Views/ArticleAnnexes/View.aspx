<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticleAnnexFormViewModel>" %>

<%@ Import Namespace="Adapting.News" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>

<asp:Content ID="ContentEditDocumentHeader" ContentPlaceHolderID="LocationWrapper" runat="server">
    <% Html.RenderPartial("News", "ArticleHeader", Model.Article); %>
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
                    <%= Html.FileImageActionLink(Model.Item, "GetFile", "File", new { id = Model.Item.Id, repository = NewsModule.NewsRepository, area="Network" })%>&nbsp;
                    <%= Html.ActionLink(Model.Item.Name, "GetFile", "File", new { id = Model.Item.Id, repository = NewsModule.NewsRepository, area = "Network" }, new { })%>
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
        </table>
    </div>
    
    <% Html.RenderPartial("ViewActions", Model); %>
    
</asp:Content>
