<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticleAnnexFormViewModel>" %>

<%@ Import Namespace="Adapting.News" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Common.Util" %>


<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
<%= Html.Include().Scripts(new[] { "SwfUploadFunctions.js" }).Join().Compress().Render()%>
</asp:Content>

<asp:Content ID="ContentEditDocumentHeader" ContentPlaceHolderID="LocationWrapper" runat="server">
    <% Html.RenderPartial("News", "ArticleHeader", Model.Article); %>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>

    <%using (Html.BeginForm("Save", "ArticleAnnexes", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
      {          
          %>      
          <%= Html.HiddenFor(x => x.Id) %>
          <%= Html.Hidden("itemId", Model.Article.Code) %>
        <div id="tabBasicData" class="tab-content">
        
        <table class="grid" id="uploadFileTable" style="display:block">
            <caption><%= Html.Resource("Core, New") %>&nbsp;<%= Html.Resource("Document, Annex") %></caption>
            <tr>
                <td width="70%">
                    <table>
                        <tr>
                            <td class="tcolumna1"><%= Html.Resource("Core, File") %>*</td>
                            <td class="tcolumna2">
                            <% if (!Model.IsNew()){ %>
                                <%= Html.FileImageActionLink(Model.Item, "GetFile", "File", new { id = Model.Item.Id, repository = NewsModule.NewsRepository, area="Network" })%>&nbsp;
                                <%= Html.ActionLink(Model.Item.Name, "GetFile", "File", new { id = Model.Item.Id, repository = NewsModule.NewsRepository, area = "Network" }, new { })%>
		                        <br />
		                    <%} %>
<%--                                <input id="mainFile" type="file" size="50" name="mainFile"/><br />--%>
                                <% Html.RenderPartial("SwfUploader", Model.UploadFileForm); %>
                                <%=Html.ValidationMessage("mainFile")%>
                            </td>
                        </tr>
                        <tr>
                            <td class="tcolumna1"><%= Html.Label(Model.Item, "Name", Html.Resource("Core, Name"))%></td>
                            <td class="tcolumna2">
                                <%= Html.TextBox("fileName", Model.Item.Name, new { size = "50", maxlength = "250" })%>
                                <%= Html.ValidationMessage("fileName") %>
                            </td>
                        </tr>  
                        <tr>
                            <td class="tcolumna1"><%= Html.Label(Model.Item, "Language", Html.Resource("Core, Language")) %></td>
                            <td class="tcolumna2">
                                <%= Html.DropDownList("language", Model.AvailableLanguages, Html.Resource("Core, SelectLanguage"))%>
                            </td>
                        </tr>  
                        <tr>
                            <td class="tcolumna1"><%= Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %></td>
                            <td class="tcolumna2">                                
                                <%=Html.TextArea("description", Model.Item.Description, new { cols = "80" })%>
                            </td>
                        </tr>                    
                    </table>
                </td>
                <td width="30%">
                    <b><%= Html.Resource("Document, MaxFileSize") %>:</b>
                    <br/>
                    <%= Model.MaxFileSize %> MB
                    <br/><br/>
                    <b><%= Html.Resource("Document, SupportedExtensions") %>:</b><br/>
                    <%= Model.SupportedExtensions %>
                </td>
            </tr>
        </table>
        
        </div>
        
        <div id="Caccionesficha">
            <%= Html.AntiForgeryToken() %>
            <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Button, string.Format("javaScript:SubmitFormWithSwfUpload(\'{0}\',this,\'{1}\',\'{2}\');", string.Empty, MessageType.Info, Html.Resource("Core, WaitUploadingFile")))%>

            <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", "ArticleAnnexes", new { itemId = Model.Article.Code }, null)%>
        </div>
    <%} %>    

</asp:Content>
