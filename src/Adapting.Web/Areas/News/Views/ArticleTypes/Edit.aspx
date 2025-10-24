<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticleTypeFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.News" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.News.Domain" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Template" %>
<%@ Import Namespace="Adapting.Core.Workflow" %>

<asp:Content ID="ContentUserHead" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),
                       Url.Content("~/Content/Javascript/EditFunctions.js"),
                       Url.Content("~/Content/Javascript/TabFunctions.js"),
                       Url.Content("~/Content/Javascript/PopupLib.js"))%>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%using (Html.BeginForm("Save", "ArticleTypes", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
      {
    %>
    <%= Html.HiddenFor(x => x.Id) %>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="tabgrande selected">
                <%=Html.Resource("Core, BasicData")%></a></li></ul>
    </div>
    <% if (!Model.IsNew())
       { %>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%} %>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Code")%>
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.Code %>
                    <%=Html.ValidationMessage("code")%>
                    <%=Html.Hidden("code", Model.Item.Code) %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name"))%>
                </td>
                <td class="tcolumna2">
                    <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "name", value = Model.Item.Name ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = Model.Cultures, hideOtherCultures = false }); %>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner))
               { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "IsProtected", Html.Resource("Core, Protected"))%>
                </td>
                <td class="tcolumna2">
                    <%= Html.RadioButton("isProtected", "yes", !Model.IsNew() && Model.Item.IsProtected)%>
                    <%= Html.Resource("Core, Yes")%>
                    <%= Html.RadioButton("isProtected", "no", Model.IsNew() || !Model.Item.IsProtected)%>
                    <%= Html.Resource("Core, No")%>
                    <%= Html.HelpTooltip("IsProtectedHelp", 0)%>
                    <%= Html.ValidationMessage("isProtected")%>
                </td>
            </tr>
            <%}
               else
               {%>
            <%= Html.Hidden("isProtected", Model.Item.IsProtected) %>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "IsLocked", Html.Resource("News, Locked")) %>:
                </td>
                <td class="tcolumna2">
                    <%= Html.CheckBox("IsLocked", Model.Item.IsLocked)%>
                    <%= Html.HelpTooltip("ArticleLockedTypes", 0) %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "Image", Html.Resource("Document, Icon")) %>
                </td>
                <td class="tcolumna2">
                    <% if (Model.Item.Image == null || Model.Item.Image.Value == new Guid(ArticleType.DefaultArticleTypeImageId))
                       { %>
                    <%= Html.ShowImage(Model.Item.Image, FileRepository.ImageTypeRepository, Model.Item.Name != null ? Model.Item.Name.SingleString : "Imagen por defecto", new Guid(ArticleType.DefaultArticleTypeImageId))%>
                    <%}
                       else
                       {%>
                    <%= Html.ShowImageWithDeleteLink(Model.Item.Image, FileRepository.ImageTypeRepository, "ArticleTypes", "DeleteArticleTypeImage", Model.Item.Id.ToString(), " " + Html.Resource("Core, Delete"), string.Empty, new Guid(ArticleType.DefaultArticleTypeImageId), "News", string.Empty)%>
                    <% }%>
                    <input type="file" id="image" name="image" value="<%= Model.Item.Image %>" />
                    <%= Html.ValidationMessage("Image")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Template", Html.Resource("News, Article"))%>*:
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
                    <%=Html.Label(Model.Item, "Template", Html.Resource("Core, MailingSummary"))%>*:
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
                    <%=Html.Label(Model.Item, "Template", Html.Resource("Core, ListSummary"))%>*:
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

            <% if (NewsSettings.Current.HasArticleWorkflow)
               { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Workflow", Html.Resource("Document, Workflow"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.RadioButton("workflowOption", WorkflowMode.OwnWorkflow,  Model.WorkflowMode ==  WorkflowMode.OwnWorkflow, new { onclick = "$(\"#divSelectWorkflow\").show();" })%>
                    <%= Html.Resource("Workflow, OwnWorkflow") %>&nbsp;
                    <%=Html.RadioButton("workflowOption", WorkflowMode.NoWorkflow, Model.WorkflowMode == WorkflowMode.NoWorkflow, new { onclick = "$(\"#divSelectWorkflow\").hide();" })%>
                    <%= Html.Resource("Workflow, NoWorkflow")%>
                    &nbsp;
                    <% var hasAssociatedWorkflow = Model.Item.Parent != null && Model.Item.Parent.AssociatedWorkflow != null; %>
                    <% if (Model.IsNew() || hasAssociatedWorkflow)
                       { %>
                    <%=Html.RadioButton("workflowOption", WorkflowMode.InheritWorkflow, Model.WorkflowMode == WorkflowMode.InheritWorkflow, new { onclick = "$(\"#divSelectWorkflow\").hide();" })%>
                    <%= Html.Resource("Workflow, InheritWorkflow")%>
                    <%}%>
                    <% if (hasAssociatedWorkflow)
                       {%>
                    (<%= Model.Item.Parent.AssociatedWorkflow.Name.SingleString%>)
                    <%}%>
                    <div id="divSelectWorkflow" <% if (Model.WorkflowMode != WorkflowMode.OwnWorkflow){%>style="display:none"
                        <%}%>>
                        <%= Html.DropDownList("workflow", Model.Workflows) %>
                        <%= Html.ValidationMessage("workflow") %>
                    </div>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>
                </td>
                <td class="tcolumna2">
                    <%=Html.TextArea("description", Model.Item.Description ?? "", new { cols = "80", rows = "3" })%>
                    <%=Html.ValidationMessage("description")%>
                </td>
            </tr>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("selectedTab", Model.SelectedTab)%>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List")))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <%=Html.ActionLink(Html.Resource("Core, Cancel"),"List","ArticleTypes")%>
    </div>
    <%}%>
</asp:Content>
