<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.CaseFolderTypeFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Core.Workflow" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 <%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"),
               Url.Content("~/Content/Javascript/PopupLib.js"))%>    
   <%    
       using (Html.BeginForm("Save", "CaseFolderTypes", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
   {
    %>
    <%= Html.HiddenFor(x => x.Id) %>
    
    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="selected"><%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>
    
    <% if (!Model.IsNew()){ %>
        <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>    
    <%} %>
    
    <div id="tabBasicData" class="tab-content">    
        <table class="grid">
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %>:</td>
                <td class="tcolumna2">           
                    <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "name", value = Model.Item.Name ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = Model.Cultures, hideOtherCultures = false }); %>
                    
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:</td>
                <td class="tcolumna2">           
                    <%=Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable"), new { size = 106 })%>
                    <%=Html.ValidationMessage("code")%>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "IsLocked", Html.Resource("Document, Locked")) %>:
                </td>
                <td class="tcolumna2">
                    <%= Html.CheckBox("IsLocked", Model.Item.IsLocked)%>
                    <%= Html.HelpTooltip("CaseFolderLockedTypes", 0) %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "IsStorageType", Html.Resource("Document, StorageType")) %>:
                </td>
                <td class="tcolumna2">
                    <%= Html.CheckBox("IsStorageType", Model.Item.IsStorageType)%>
                    <%= Html.HelpTooltip("StorageTypeHelp", 0) %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "OrderChildrenByDate", Html.Resource("Document, OrderChildrenByDate")) %>
                </td>
                    <td class="tcolumna2">
                        <%= Html.CheckBox("orderChildrenByDate", Model.Item.OrderChildrenByDate) %>&nbsp;                  
                        <%= Html.HelpTooltip("OrderChildrenByDateHelp", 0)%>                        
                    </td>   
            </tr> 
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "AreHoldersBeforeDocuments", Html.Resource("Document, PlaceHoldersBeforeDocuments")) %>:
                </td>
                <td class="tcolumna2">
                    <%= Html.CheckBox("AreHoldersBeforeDocuments", Model.Item.AreHoldersBeforeDocuments)%>
                    <%= Html.HelpTooltip("PlaceHoldersBeforeDocumentsHelp", 0) %>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "Folder", Html.Resource("Document, DefaultFolder")) %>
                </td>
                <td class="tcolumna2">
                    <%--<%=Html.ModalPopupWithUniqueResult<Folder, Guid>("hFolderId", Url.Action("ShowPopupFolderSelection", "Folders", new { selectedId = Model.Item.Id }), "Selección de carpeta", Model.Item.DefaultFolder ?? Model.RootFolder, "250", "400")%>--%>                    
                    <%=Html.ModalPopupWithUniqueResult<Folder, Guid>("hFolderId", Url.Action("ShowPopupFolderSelectionWithFilter", "Folders",
                                                                                      new { id = Model.Item.DefaultFolder == null ? Guid.Empty : Model.Item.DefaultFolder.Id, newMode = Model.IsNew(), popupHolderSelector = false, allowOnlyFolders = true, SimpleCaseFolderResult = true, prefix = "hFolderId", popupName = "hFolderId" }),
                                                                "Selección de carpeta", Model.Item.DefaultFolder ?? Model.RootFolder, "900", "400")%>
                </td>
            </tr>
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner))
               { %>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Label(Model.Item, "IsProtected", Html.Resource("Core, Protected"))%>:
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
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "SmallFilledCaseFolderImage", Html.Resource("Document, SmallFilledFolderImage"))%>
                </td>
                <td class="tcolumna2">
                <%=Html.DrawTypeImageByData("smallFilledCaseFolderImage", "CaseFolderTypes", "DeleteTypeImage", "Document", (Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, CaseFolderType.SmallFilledCaseFolderImage, CaseFolderType.DefaultSmallFilledFolderImageSource, string.Empty)%>
                <%= Html.HelpTooltip("CaseFolderTypesSmallImageHelp", 0) %>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "LargeFilledCaseFolderImage", Html.Resource("Document, LargeFilledFolderImage"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.DrawTypeImageByData("largeFilledCaseFolderImage", "CaseFolderTypes", "DeleteTypeImage", "Document", (Model.Item != null) ? Model.Item.Id.ToString() : string.Empty,CaseFolderType.LargeFilledCaseFolderImage, CaseFolderType.DefaultLargeFilledFolderImageSource, string.Empty)%>
                    <%= Html.HelpTooltip("CaseFolderTypesLargeImageHelp", 0) %>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "SmallEmptyCaseFolderImage", Html.Resource("Document, SmallEmptyFolderImage"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.DrawTypeImageByData("smallEmptyCaseFolderImage", "CaseFolderTypes", "DeleteTypeImage", "Document", (Model.Item != null) ? Model.Item.Id.ToString() : string.Empty,CaseFolderType.SmallEmptyCaseFolderImage, CaseFolderType.DefaultSmallEmptyFolderImageSource, string.Empty)%>
                    <%= Html.HelpTooltip("CaseFolderTypesSmallImageHelp", 0,true,"vacia") %>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "LargeEmptyCaseFolderImage", Html.Resource("Document, LargeEmptyFolderImage"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.DrawTypeImageByData("largeEmptyCaseFolderImage", "CaseFolderTypes", "DeleteTypeImage", "Document", (Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, CaseFolderType.LargeEmptyCaseFolderImage, CaseFolderType.DefaultLargeEmptyFolderImageSource, "")%>
                    <%= Html.HelpTooltip("CaseFolderTypesLargeImageHelp", 0,true,"llena") %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>:</td>
                <td class="tcolumna2">           
                    <%=Html.TextArea("description", Model.Item.Description ?? "", new { cols = "106", rows = "4" })%>
                    <%=Html.ValidationMessage("description")%>
                </td>
            </tr> 
             <% if (Model.RootCaseFolderType!= Model.Item)
               { %>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Document, ParentSerie") %>
                </td>
                <td class="tcolumna2">
                    <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hCaseFolderTypeId", Url.Action("ShowPopupCaseFolderTypeSelection", "CaseFolderTypes", new { selectedId = Model.Item.Id }), Html.Resource("Core, SelectType"), Model.Item.Parent ?? Model.RootCaseFolderType, "740", "500")%>
                    <%=Html.ValidationMessage("hCaseFolderTypeId")%>
                </td>
            </tr>
            <%} %>
            <% if (DocumentSettings.Current.HasCaseFolderWorkflow)
               { %>
               <tr>
                    <td class="tcolumna1">
                        <%=Html.Label(Model.Item, "Workflow", Html.Resource("Document, Workflow"))%>
                    </td>
                    <td class="tcolumna2">                   
                        <%=Html.RadioButton("workflowOption", WorkflowMode.OwnWorkflow,  Model.WorkflowMode ==  WorkflowMode.OwnWorkflow, new { onclick = "$(\"#divSelectWorkflow\").show();" })%> <%= Html.Resource("Workflow, OwnWorkflow") %>&nbsp;
                        <%=Html.RadioButton("workflowOption", WorkflowMode.NoWorkflow, Model.WorkflowMode == WorkflowMode.NoWorkflow, new { onclick = "$(\"#divSelectWorkflow\").hide();" })%> <%= Html.Resource("Workflow, NoWorkflow")%> &nbsp;                    
                    
                        <% var hasAssociatedWorkflow = Model.Item.Parent != null && Model.Item.Parent.AssociatedWorkflow != null; %>

                        <% if (Model.IsNew() || hasAssociatedWorkflow)
                           { %>
                            <%=Html.RadioButton("workflowOption", WorkflowMode.InheritWorkflow, Model.WorkflowMode == WorkflowMode.InheritWorkflow, new { onclick = "$(\"#divSelectWorkflow\").hide();" })%> <%= Html.Resource("Workflow, InheritWorkflow")%>
                        <%}%>
                           
                        <% if (hasAssociatedWorkflow){%>
                             (<%= Model.Item.Parent.AssociatedWorkflow.Name.SingleString%>)
                        <%}%>      

                        <div id="divSelectWorkflow" <% if (Model.WorkflowMode != WorkflowMode.OwnWorkflow){%>style="display:none" <%}%>>
                            <%= Html.DropDownList("workflow", Model.Workflows) %>
                            <%= Html.ValidationMessage("workflow") %>
                        </div>
                    </td>
                </tr>
            <%} %>
           
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.Hidden("params", "") %>
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List", "CaseFolderTypes", new { parentId = Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty, entity = Model.Item.Entity})))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>        
	    <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", "CaseFolderTypes")%>
    </div>       
<%} %>

</asp:Content>