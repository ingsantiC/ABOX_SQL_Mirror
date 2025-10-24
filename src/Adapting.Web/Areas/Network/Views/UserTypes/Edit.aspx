<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Network.Controllers"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.UserTypeFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<asp:Content ID="ContentUserHead" ContentPlaceHolderID="Head" runat="server">
    
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),
                       Url.Content("~/Content/Javascript/EditFunctions.js"),
                       Url.Content("~/Content/Javascript/TabFunctions.js"),
                       Url.Content("~/Content/Javascript/PopupLib.js"))%>    
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <%
        using (Html.BeginForm("Save", "UserTypes", FormMethod.Post, new { id = "form", name = "form" }))
        {
    %>
    <%= Html.Hidden("IsPassivePreviousMode", Model.IsPassivePreviousMode) %>
    <%= Html.HiddenFor(x => x.Id) %>  
    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="tabgrande selected"><%=Html.Resource("Core, BasicData")%></a></li></ul>
    </div>    
    
    <% if (!Model.IsNew()){ %>
        <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%} %>
    
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name"))%>
                </td>
                <td class="tcolumna2">
                    <% Html.RenderAction<DialogsController>(x => x.CreateLocalizationPopup("name", Model.Item.Name ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), Model.Cultures, false)); %>
                    <%=Html.ValidationMessage("Name")%>
                </td>                
            </tr>
            
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.UniqueCodeTextbox("Code", Model.Item.Code ?? "", Url.Action("IsCodeAvailable", "UserTypes", new { oldCode = Model.Item.Code ?? "" }), Html.S("InvalidCode"), new { size = "80" })%>
                    <%=Html.ValidationMessage("Code", new { id = "errorMsg" })%>
                </td>                
            </tr>
            
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Modo", Html.Resource("Core, Mode"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.RadioButton("mode", "active", Model.IsNew() ? true : !Model.Item.IsPassive) %> <%= Html.Resource("Core, Active") %>
                    <%=Html.RadioButton("mode", "passive", Model.IsNew() ? false : Model.Item.IsPassive)%> <%= Html.Resource("Core, Passive") %>
                    <%= Html.HelpTooltip("UserTypeModeHelp", 0) %>
                    <%=Html.ValidationMessage("mode")%>
                </td>                
            </tr>
            
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner))
               { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "IsProtected", Html.Resource("Core, Protected"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.RadioButton("isProtected", "yes", Model.IsNew() ? false : Model.Item.IsProtected)%> <%= Html.Resource("Core, Yes")%>
                    <%=Html.RadioButton("isProtected", "no", Model.IsNew() ? true : !Model.Item.IsProtected)%> <%= Html.Resource("Core, No")%>
                    <%= Html.HelpTooltip("IsProtectedHelp", 0)%>
                    <%=Html.ValidationMessage("isProtected")%>
                </td>                
            </tr>
            <%} else {%>
                <%= Html.Hidden("isProtected", Model.Item.IsProtected) %>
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
        <%= Html.ActionLink<UserTypesController>(x => x.List(null), Html.Resource("Core, Cancel"))%>
    </div>
    <%}%>
</asp:Content>
