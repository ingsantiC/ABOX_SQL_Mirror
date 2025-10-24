<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.StaticContentCategoryFormViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Culture" %>

<asp:Content ID="Content2" ContentPlaceHolderID="Head" runat="server">
    <%= Html.Include().Scripts(new[] {"EditFunctions.js","PopupLib.js"}).Join().Compress().Render()%>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<%
   using (Html.BeginForm("Save", "Categories", FormMethod.Post, new { id = "form", name = "form"}))
   {%>
   <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <% if (!Model.IsNew())
       { %>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%} %>
    
    <div id="tabBasicData" class="tab-content">    
        <table class="grid" >
         <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:</td>
                <td class="tcolumna2">           
                     <%= Model.Item.Code %>
                     <%=Html.ValidationMessage("code")%>
                     <%= Html.Hidden("code", Model.Item.Code) %>
                </td>
            </tr> 
             <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Title", Html.Resource("Core, Name")) %>:</td>
                <td class="tcolumna2">           
                    <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "title", value = Model.Item.Title ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = Model.Cultures, hideOtherCultures = false }); %>
                    <br />
                    <%=Html.ValidationMessage("title")%>    
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Label(Model.Item, "Description", Html.Resource("Core, Description"))%></td>
                <td class="tcolumna2">
                     <%= Html.LocalizedContent("description", Model.Item.Description, Model.Cultures)%>                       
                     <%= Html.ValidationMessage("description")%>
                </td>
            </tr> 
        </table>                 
    </div>
    
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List")))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
	    <%= Html.ActionLink(Html.Resource("Core,Cancel"), "List", "Categories")%>
    </div>
<%} %>
</asp:Content>
