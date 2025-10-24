<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Network.Controllers"%>
<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Controllers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="System.Linq.Expressions" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.OrganizationTypeFormViewModel>" %>

<asp:Content ContentPlaceHolderID="Head" runat="server">



</asp:Content>
<asp:Content ContentPlaceHolderID="LocationWrapper" ID="OrganizationTypeLocationContent"
    runat="server">
    <div id="Ubicacion">
        
    </div>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

 <%=Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js" }).Join().Compress().Render()%>

    <%    
        using (Html.BeginForm("Save", "OrganizationTypes", FormMethod.Post, new { id = "form" }))
        {%>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="tabgrande selected">
                <%=Html.Resource("Core, BasicData")%></a></li></ul>
    </div>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <%= Html.HiddenFor(x => x.Id) %>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1" style="width: 100px;">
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
                    <%=Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable"), new { size = 106 })%>
                    <%=Html.ValidationMessage("code")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>:
                </td>
                <td class="tcolumna2">
                    <%=Html.TextArea("description", Model.Item.Description ?? "",new{cols=103})%>
                    <%=Html.ValidationMessage("description")%>
                </td>
            </tr>
                      
            <%=Html.Hidden("organizationType", Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty)%>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("cancel",Html.Resource("Core, Cancel")) %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List",Model.Item.Parent!=null? new { parentId=Model.Item.Parent.Id }: null)))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <%= Html.ActionLink(Html.Resource("Core,Cancel"), "List", "OrganizationTypes", Model.Item.Parent != null ? new { parentId = Model.Item.Parent.Id } : null,null)%>
    </div>
    <%} %>
    
</asp:Content>
