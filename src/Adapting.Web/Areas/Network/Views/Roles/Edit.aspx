<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<RoleFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Network.Controllers"%>
<%@ Import Namespace="Adapting.Network.Models.Membership"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>

<asp:Content ID="ContentRoleHead" ContentPlaceHolderID="Head" runat="server">    
    <%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"))%>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<%
    using (Html.BeginForm("Save", ViewContext.RouteData.GetRequiredString("controller"), FormMethod.Post , new {id="form"} ))
    {%>    
    <%= Html.HiddenFor(x => x.Id) %>
    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="selected"><%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>
    
    <div id="tabBasicData" class="tab-content">    
        <table class="grid" >
            <tr>
                <td class="tcolumna1" style="width:100px;"><%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %>:</td>
                <td class="tcolumna2">
                    <%=Html.TextBox("name", Model.Item.Name, new { size=106})%>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:</td>
                <td class="tcolumna2">
                <%  if (Model.Item.Code != Role.Admin && Model.Item.Code != Role.All && Model.Item.Code != Role.Partner && Model.Item.Code != Role.Passive && Model.Item.Code != Role.Registered && Model.Item.Code != Role.SuperUser)
                    { %>
                        <%=Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable"), new { size = 106 })%>
                        <%=Html.ValidationMessage("code")%>
                        <%=Html.HelpTooltip("CodeRole", 0)%>   
                    <% } else { %>
                        <%=Html.Hidden("code", Model.Item.Code)%>
                        <%=Model.Item.Code%>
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
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>:</td>
                <td class="tcolumna2">
                    <%=Html.TextArea("description", Model.Item.Description, new{cols=103})%>
                    <%=Html.ValidationMessage("description")%>
                </td>
            </tr>
            <% if (!Model.IsNew())
               { %>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, NumEntity", Html.Resource("Core, Users"))%> :</td>
                <td class="tcolumna2">
                    <%= Html.ActionLink(Model.Item.Users.Count().ToString(), "List", "Users", new { role = Model.Item.Id.ToString() }, null)%>
                </td>
            </tr>
            <%} %>
            <% 
            if (GlobalSettings.Current.HasUserTypes)
            {%>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "UserTypes", Html.Resource("Core, UserTypes"))%>:                    
                </td>
                <td class="tcolumna2">          
                    <%=Html.HelpTooltip("RoleUserTypes", 0)%>&nbsp;          
                    <%=Html.ValidationMessage("UserTypes")%><br />
                    <%=Html.CheckBoxList("userTypes", Model.UserTypes, Model.Item.UserTypes)%>                    
                </td>
            </tr>
            <%}%>

        <%
        if (Model.IsNew())
        {%>
             <tr>
                 <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "RolePermissionsCopy", Html.Resource("Core, RolePermissionsCopy"))%>:                    
                </td>
                <td class="tcolumna2">          
                   <%= Html.DropDownList("roleCopy",new SelectList(Model.AllVisibleRoles,"Id","Name"),Html.Resource("Core, None")) %>                
                </td>
             </tr>   
        <%}%>

        </table> 
    </div>        
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List")))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
	    <%= Html.ActionLink<RolesController>(x => x.List(null),Html.Resource("Core,Cancel")) %>
    </div>
        
<%} %>
    <div id="PopupUsers" title="Users"></div>      
</asp:Content>
