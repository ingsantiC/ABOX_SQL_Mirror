<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentTypeFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Workflow" %>
<%@ Import Namespace="Adapting.Core.Template" %>

<asp:Content ID="ContentTypeHead" ContentPlaceHolderID="head" runat="server">
    <%=Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js", "ListFunctions.js", "ui.datepicker-es.js","PopupLib.js", "jquery.bgiframe.min.js"}).Join().Compress().Render()%>
</asp:Content>

<asp:Content ID="FolderLocationContent" ContentPlaceHolderID="LocationWrapper" runat="server">
     <script type="text/javascript">

         $(document).ready(function () {
             var Classvalue =  "<%=Model.Item.Class != null && Model.Item.Class.Id != Guid.Empty ? Model.Item.Class.Id.ToString() : Guid.Empty.ToString() %>";
             

             $("#Class option[value='" + Classvalue  + "']").attr("selected", true);


             
             

         });


     </script>
    <% if (!Model.IsNew() && Model.Item.Parent != null)
       {%>
        <div id="Ubicacion">
            <label>
                Ubicación:</label>
            <%=Html.SmartBrowser("smartBrowser", Model.Item.Parent, true)%>
        </div>
    <%}%>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <% using (Html.BeginForm("Save", "DocumentTypes", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
       {
    %>
    <%= Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <%= Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <%= Html.HiddenFor(x => x.Id) %>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %>:
                </td>
                <td class="tcolumna2">
   
                       
                    <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "name", value = Model.Item.Name ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = Model.Cultures, hideOtherCultures = false }); %>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:
                </td>
                <td class="tcolumna2">
                    <% if (DocumentType.RootCode != Model.Item.Code)  {%>
                        <%=Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable"), new { size = 106 })%>
                        <%=Html.ValidationMessage("code")%>
                    <% } else { %>
                        <%=Model.Item.Code%>
                        <%= Html.Hidden("code", Model.Item.Code) %>
                    <% } %>
                </td>
            </tr>
              <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Class", Html.Resource("Core, Class")+ " *") %>:
                </td>
                <td class="tcolumna2">                 
                        <%=Html.DropDownList("Class",Model.Item.ListClasses,"seleccionar")%>
                        <%=Html.ValidationMessage("Class")%>
                
                  
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "IsLocked", Html.Resource("Document, Locked")) %>:
                </td>
                <td class="tcolumna2">
                    <%= Html.CheckBox("IsLocked", Model.Item.IsLocked)%>
                    <%= Html.HelpTooltip("DocumentLockedTypes", 0) %>
                </td>
            </tr>            
            <% if (DocumentSettings.Current.HasRecords){ %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Record", Html.Resource("Document, Record"))%>:
                </td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("record", Model.Item.Record)%>
                    <%= Html.HelpTooltip("DocumentTypeRecord", 0)%>
                </td>
            </tr>
            <%} %>
            <% if (DocumentSettings.Current.HasVersions)
               { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Versionable", Html.Resource("Document, Versionable"))%>:
                </td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("versionable", Model.Item.Versionable)%>
                    <%= Html.HelpTooltip("DocumentTypeVersionable", 0)%>
                </td>
            </tr>
            <%} %>
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner))
               { %>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Label(Model.Item, "IsProtected", Html.Resource("Core, Protected"))%>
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
                    <%=Html.Label(Model.Item, "OnlyForms", Html.Resource("Core, OnlyForms"))%>
                </td>
                <td class="tcolumna2">
                    <%= Html.CheckBox("onlyForms", Model.Item.OnlyForms) %>&nbsp;                  
                    <%= Html.HelpTooltip("OnlyFormsHelp", 0)%>                        
                </td>                
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>:
                </td>
                <td class="tcolumna2">
                    <%=Html.TextArea("description", Model.Item.Description ?? "", new{cols=103})%>
                    <%=Html.ValidationMessage("description")%>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "Folder", Html.Resource("Document, DefaultFolder")) %>
                </td>
                <td class="tcolumna2">
                    <%--<%=Html.ModalPopupWithUniqueResult<Folder, Guid>("hFolderId", Url.Action("ShowPopupFolderSelection", "Folders", new { selectedId = Model.Item.Id }), "Selección de carpeta", Model.Item.DefaultFolder ?? Model.RootFolder, "250", "400")%>--%>                    
                    <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelectionWithFilter", "Folders",
                                                                                      new { id = Model.Item.DefaultFolder == null ? Guid.Empty : Model.Item.DefaultFolder.Id, newMode = Model.IsNew(), popupHolderSelector = false, allowOnlyFolders = true, SimpleCaseFolderResult = true, prefix = "hFolderId", popupName = "hFolderId" }),
                                                                "Selección de carpeta", Model.Item.DefaultFolder ?? Model.RootFolder, "900", "400")%>
                </td>
            </tr>            
            <% if (Model.RootDocumentType!= Model.Item)
               { %>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, ParentType") %>
                </td>
                <td class="tcolumna2">
                    <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "DocumentTypes", new { selectedId = Model.Item.Id }), Html.Resource("Core, SelectType"), Model.Item.Parent ?? Model.RootDocumentType, "730", "500")%>
                    <%=Html.ValidationMessage("hDocumentTypeId")%>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Image", Html.Resource("Document, Icon")) %>
                </td>
                <td class="tcolumna2">
                <% if (Model.Item.Image == null || Model.Item.Image.Value == new Guid(DocumentType.DefaultDocTypeImageId))
                   { %>
                   <%= Html.ShowImage(Model.Item.Image, FileRepository.ImageTypeRepository, Model.Item.Name != null ? Model.Item.Name.SingleString : "Imagen por defecto", new Guid(DocumentType.DefaultDocTypeImageId)) %>
                <%} else {%>
                    <%= Html.ShowImageWithDeleteLink(Model.Item.Image, FileRepository.ImageTypeRepository, "DocumentTypes", "DeleteTypeImage", Model.Item.Id.ToString(), " " + Html.Resource("Core, Delete"), string.Empty, new Guid(DocumentType.DefaultDocTypeImageId), "Document", string.Empty)%>
                <% }%>
                    <input type="file" id="image" name="image" value="<%= Model.Item.Image %>" />
                    <%= Html.HelpTooltip("DocumentTypesIconHelp", 0) %>
                    <%=Html.ValidationMessage("Image")%>
                </td>
            </tr>
            
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Template", string.Format("{0}&nbsp;{1}",Html.Resource("Core, Template"),Html.Resource("Document, Document")))%>*:
                </td>
                <td class="tcolumna2">
                    <%=Html.RadioButton("templateOption", TemplateMode.OwnTemplate, Model.TemplateMode == TemplateMode.OwnTemplate, new { onclick = "$(\"#divSelectTemplate\").show();" })%>
                    <%=Html.Resource("News, OwnTemplate") %>&nbsp;
                    <%=Html.RadioButton("templateOption", TemplateMode.InheritTemplate, Model.TemplateMode == TemplateMode.InheritTemplate, new { onclick = "$(\"#divSelectTemplate\").hide();" })%>
                    <%=Html.Resource("News, InheritTemplate")%>
                    <% if (Model.Item.Parent != null && Model.Item.Parent.Template !=null)
                       {%>
                    (<%=Model.Item.Parent.Template.Name%>)
                    <%}%>
                    <div id="divSelectTemplate" <%if(Model.TemplateMode != TemplateMode.OwnTemplate) {%>style="display:none"
                        <%}%>>
                        <%=Html.DropDownList("template", Model.AllTemplates) %>
                        <%=Html.ValidationMessage("template") %>
                    </div>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Template", string.Format("{0}&nbsp;{1}",Html.Resource("News, Template"),Html.Resource("Core, MailingSummary")))%>*:
                </td>
                <td class="tcolumna2">
                    <%=Html.RadioButton("mailingSummaryTemplateOption", TemplateMode.OwnTemplate, Model.MailingSummaryTemplateMode == TemplateMode.OwnTemplate, new { onclick = "$(\"#divSelectMailingSummaryTemplate\").show();" })%>
                    <%=Html.Resource("News, OwnTemplate") %>&nbsp;
                    <%=Html.RadioButton("mailingSummaryTemplateOption", TemplateMode.InheritTemplate, Model.MailingSummaryTemplateMode == TemplateMode.InheritTemplate, new { onclick = "$(\"#divSelectMailingSummaryTemplate\").hide();" })%>
                    <%=Html.Resource("News, InheritTemplate")%>
                    <% if (Model.Item.Parent != null && Model.Item.Parent.MailingSummaryTemplate !=null)
                       {%>
                    (<%=Model.Item.Parent.MailingSummaryTemplate.Name%>)
                    <%}%>
                    <div id="divSelectSummaryTemplate" <%if(Model.MailingSummaryTemplateMode != TemplateMode.OwnTemplate) {%>style="display:none"
                        <%}%>>
                        <%=Html.DropDownList("mailingSummaryTemplate", Model.AllMailingSummaryTemplates) %>
                        <%=Html.ValidationMessage("mailingSummaryTemplate")%>
                    </div>
                </td>
            </tr>

             <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Template", string.Format("{0}&nbsp;{1}",Html.Resource("News, Template"),Html.Resource("Core, ListSummary")))%>*:
                </td>
                <td class="tcolumna2">
                    <%=Html.RadioButton("listSummaryTemplateOption", TemplateMode.OwnTemplate, Model.ListSummaryTemplateMode == TemplateMode.OwnTemplate, new { onclick = "$(\"#divSelectListSummaryTemplate\").show();" })%>
                    <%=Html.Resource("News, OwnTemplate") %>&nbsp;
                    <%=Html.RadioButton("listSummaryTemplateOption", TemplateMode.InheritTemplate, Model.ListSummaryTemplateMode == TemplateMode.InheritTemplate, new { onclick = "$(\"#divSelectListSummaryTemplate\").hide();" })%>
                    <%=Html.Resource("News, InheritTemplate")%>
                    <% if (Model.Item.Parent != null && Model.Item.Parent.ListSummaryTemplate != null)
                       {%>
                    (<%=Model.Item.Parent.ListSummaryTemplate.Name%>)
                    <%}%>
                    <div id="divSelectListSummaryTemplate" <%if(Model.ListSummaryTemplateMode != TemplateMode.OwnTemplate) {%>style="display:none"
                        <%}%>>
                        <%=Html.DropDownList("listSummaryTemplate", Model.AllListSummaryTemplates) %>
                        <%=Html.ValidationMessage("listSummaryTemplate")%>
                    </div>
                </td>
            </tr>

            <% if (DocumentSettings.Current.HasDocumentWorkflow)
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
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("params", "") %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, "saveCloseMethod('" + Url.Action("List",new { parentId = Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty}) + "')",new {id="saveCloseButton"})%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <%= Html.ActionLink(Html.Resource("Core, BackToList"), "List", "DocumentTypes", new { parentId = Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty }, null)%>
    </div>
    <%} %>
    <div id="PopupFolderSelection" title="Seleccione una carpeta" />
    
   
</asp:Content>
