<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="Adapting.Archivo.Models" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Core.Workflow" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<ServiceTypeFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"),
               Url.Content("~/Content/Javascript/PopupLib.js"),
                    Url.Content("~/Content/Javascript/TabFunctions.js"))%>
    <%    
        using (Html.BeginForm("Save", "ServiceTypes", FormMethod.Post, new { id = "form", name = "form" }))
        {
    %>
    <%= Html.HiddenFor(x => x.Id) %>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>
    <% if (!Model.IsNew())
       { %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <%} %>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code"))%>:
                </td>
                <td class="tcolumna2">                    
                    <%=Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "ServiceTypes", new { oldCode = Model.Item.Code ?? string.Empty }))%>
                    <%=Html.ValidationMessage("code")%>
                  
            </tr>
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
                        <%=Html.Label(Model.Item, "Workflow", Html.Resource("Document, Workflow"))%>
                    
                    
                 </td>
                 <td class="tcolumna2">  
                 <%= Html.DropDownList("workflow", Model.Workflows,"Seleccione un workflow") %>
                 <%= Html.ValidationMessage("workflow") %>
                 </td>
                 </tr>
                 <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>:
                </td>
                <td class="tcolumna2">
                    <%=Html.TextArea("description", Model.Item.Description ?? "", new { cols = "106", rows = "4" })%>
                    <%=Html.ValidationMessage("description")%>
                </td>
            </tr>
        
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.Hidden("params", "") %>
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List", "ServiceTypes", new { entity = Model.Item.Entity })))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", "ServiceTypes")%>
    </div>
    <%} %>
</asp:Content>
