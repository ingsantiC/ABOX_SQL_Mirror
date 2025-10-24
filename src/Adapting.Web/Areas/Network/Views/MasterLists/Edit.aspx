<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.MasterListFormViewModel>" %>
<%@ Import Namespace="Adapting.Network.Controllers.CustomFields" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Network.Controllers" %>
<%@ Import Namespace="System.Threading" %>

<asp:Content ID="ContentMasterListHead" ContentPlaceHolderID="Head" runat="server">    
    <%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"),
                       Url.Content("~/Content/Javascript/PopupLib.js"))%>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<%
    using (Html.BeginForm("Save", ViewContext.RouteData.GetRequiredString("controller"), FormMethod.Post , new {id="form"} ))
    {%>
    <%= Html.HiddenFor(x => x.Id) %>    
    
    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="tabgrande selected"><%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>

    <% if (!Model.IsNew())
{%>
    <% =Html.Tabs(Model.RigthTabsActions, "tabs1")%>  
    <%
}%>

    <div id="tabBasicData" class="tab-content">    
        <table class="grid" >
            <tr>
                <td class="tcolumna1" style="width:100px;"><%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %></td>
                <td class="tcolumna2">
                    <%=Html.TextBox("name", Model.Item.Name, new { size=106})%>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %></td>
                <td class="tcolumna2">
                    <% if (!Model.IsNew())
                       {
                           if (Model.Item.IsProtected && !(User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner)))
                           { %>
                            <%= Model.Item.Code %>
                            <%= Html.Hidden("code", Model.Item.Code) %>
                         <%}
                           else
                           {%>
                            <%=Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable"), new { size = 106 })%>
                            <%= Html.ValidationMessage("code")%>  
                         <%}%>
                    <% }else{ %>
                         <%=Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable"), new { size = 106 })%>
                         <%= Html.ValidationMessage("code")%>                                 
                    <% } %>                
                </td>
            </tr>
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
        </table>
    </div>      
  <br />
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List")))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
	    <%= Html.ActionLink<MasterListsController>(x => x.List(null),Html.Resource("Core,Cancel")) %>
    </div>
        
<%} %>

</asp:Content>
