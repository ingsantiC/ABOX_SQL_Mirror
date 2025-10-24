<%@ Import Namespace="Adapting.Network.Controllers"%>
<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Core.Contents"%>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentFormViewModel>" %>

<asp:Content ContentPlaceHolderID="ScriptSetup" ID="documentTypeScripts" runat="server">
<%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"), Url.Content("~/Content/Javascript/PopupLib.js"))%>
</asp:Content>

<asp:Content ContentPlaceHolderID="ContentBody" ID="FolderPopupBody" runat="server">
  <div id="Ccontenidocontenidopopup">
      
      <div id="Cvistaanexo">
        <%if (System.IO.File.Exists(this.ViewContext.HttpContext.Request.MapPath(string.Format("~/Data/Document/{0}", Model.Item.MainFile.Path))))
              {%>
              <iframe src="<%= Url.Content(string.Format("~/Data/Document/{0}", Model.Item.MainFile.Path)) %>" height="444" width="100%" frameborder="0" scrolling="auto"></iframe>
          <%}%>
      </div>
      
      <div id="Ctextocontenido" class="vistaanexo">
<%
    using (Html.BeginForm("Save", "Documents", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
    {
    %>
        <%= Html.HiddenFor(x => x.Id) %>
                
        <%= Html.Hidden("fileTempId", Model.FileTempId) %>        
        <%= Html.Hidden("fileTempName", Model.FileTempName) %>
                
        <%= Html.Hidden("versionSerieId", Model.Item.VersionSerieId) %>
        <%= Html.Hidden("versionLabel", Model.Item.VersionLabel) %>
        <%= Html.Hidden("versionDetail", Model.Item.VersionDetail) %>    
        <%= Html.Hidden("latestVersion", Model.Item.IsActiveVersion) %>     
        
        <%= Html.Hidden("Holder", Model.Holder) %>
        <%= Html.Hidden("caseFolderId", Model.CaseFolderId) %>
        <%= Html.Hidden("caseFolderElementId", Model.CaseFolderElementId) %>
        
        <%= Html.CustomFieldTabs(Model.Item.EntityType, Model.Item, true, "BasicDataPopUp", "MetadataPopUp")%>
        
        <% if (!Model.IsNew())
           { %>
            <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
        <%} %>
    
       <div id="tabBasicDataPopUp" class="tab-content">
            <table class="grid">         
                 
                <tr>
                    <td class="tcolumna1" style="width:100px"><%=Html.Label(Model.Item, "DocumentType", Html.Resource("Document, DocumentType"))%></td>
                    <td class="tcolumna2">
                    <% if (Model.Item.EntityType != null)
                       { %>
                        <%= Model.Item.EntityType.Name %>
                        <%= Html.Hidden("hDocumentTypeId", Model.Item.EntityType.Id) %>
                    <%} %>                    
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1" style="width: 100px;">
                        <%= Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>
                    </td>
                    <td class="tcolumna2">
                    <% if (Model.IsNew())
                       { %>
                        <%= Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "Documents", new { oldCode = Model.Item.Code ?? "" }))%>
                        <%=Html.ValidationMessage("code")%>
                    <%}else{ %>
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
                <tr>
                    <td class="tcolumna1"><%= Html.Label(Model.Item, "Folder", Html.Resource("Document, Folder")) %> </td>
                    <td class="tcolumna2">
                        <%--<span id="folderName"><%= Model.Item.Folder == null ? "Carpeta por defecto" : Model.Item.Folder.Name %></span>&nbsp;
                        <%= Html.Hidden("hFolderId", Model.Item.Folder == null ? "" : Model.Item.Folder.Id.ToString()) %>
                        (<a href="javascript:ChangeFolder();">Cambiar</a>)--%>
                        <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelection", "Folders", new { id = Model.Item.Folder.Id }), "Selección de carpeta padre", Model.Item.Folder)%>   
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "Title", Html.Resource("Document, Title")) %></td>
                    <td class="tcolumna2">
                    <% Html.RenderAction<DialogsController>(x => x.CreateLocalizationPopup("title", Model.Item.Title ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), Model.Cultures, false)); %>
                    <br />
                    <%=Html.ValidationMessage("title")%>                 
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1">
                        <%= Html.Label(Model.Item, "Keywords", Html.Resource("Document, Keywords")) %>
                    </td>
                    <td class="tcolumna2">
                        <%= Html.TextBox("keywords", Model.Item.Keywords) %>
                        <%= Html.ValidationMessage("keywords") %>
                    </td>
                </tr>
              
                
                <% if (!Model.IsNew()){ %>               
                <tr>
                    <td class="tcolumna1">Anexo principal</td>
                    <td class="tcolumna2">
                    <%        
                        if (Model.Item.MainFile != null) 
                        {%>
                            <%= Html.ActionLink<FileController>(x => x.GetFile(Model.Item.MainFile.Id.ToString(), Adapting.Document.DocumentModule.DocumentRepository), Model.Item.MainFile.Name)%>
                            <br />
                        <%} %>
                        <input type="file" id="mainFile" name="mainFile" value="<%= Model.Item.MainFile == null ? string.Empty : Model.Item.MainFile.Path %>"/></td>                                
                </tr>                
                <%} %>
                
            </table>
        </div>
    
    <%= Html.CustomFields(Model.Item.EntityType, Model.Item, true, "tabMetadataPopUp")%>
        <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action(Model.Item.Parent != null && Model.Item.Parent.GetType() == typeof(CaseFolder) ? "CaseFolderExplore" : "Explore", "Browser", new { Id = Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty })))%>
        <%= Html.Button("OCRButton", "Hacer OCR", HtmlButtonType.Button)%>

    </div>

    
<%} %>
    </div>
</div>
</asp:Content>


