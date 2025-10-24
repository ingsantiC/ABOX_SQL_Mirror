<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Membership.PermissionViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
     <%=Html.Include().Scripts(new[] { "ListFunctions.js", "PopupsPermission.js" }).Join().Compress().Render()%>
    <%
        using (Html.BeginForm("Step3", "Permissions", FormMethod.Post))
        {%>
    <div id="Criteriospermisos">        
        <% =Html.Resource("Core, Step2Permissions") %>
        <% foreach (var name in Model.SelectedEntitiesNames.Split(',').ToList())
           {
               if (!string.IsNullOrEmpty(name))
               {%>
        <span>
            <%= name %></span>
        <% }
                }
        %>
    </div>
    <div id="Cselectorpermisos">
        <div class="columnaselectorpermisos">
            <%= Html.Hidden("hRoles", Model.HiddenRoles) %><a href="#" onclick="openDialogPopupRolesPermissions();return false;"><%=Html.Resource("Core, SelectEntityPermissions",Html.Resource("Core, Roles").ToLower()) %></a>
        </div>
        <div class="columnaselectorpermisos">
            <%= Html.Hidden("hUsers",Model.HiddenUsers) %><a href="#" onclick="openDialogPopupUsers();return false;"><%=Html.Resource("Core, SelectEntityPermissions",Html.Resource("Core, Users").ToLower()) %></a>
        </div>
        <div class="columnaselectorpermisos">
            <%= Html.Hidden("hOrganizations",Model.HiddenOrganizations) %><a href="#" onclick="openDialogPopupOrganizations();return false;"><%=Html.Resource("Core, SelectEntityPermissions",Html.Resource("Core, Organizations").ToLower()) %></a>
        </div>
    </div>
    <b>
        <%= Html.Resource("Core, Selected") %></b>
    <div id="Permisosseleccionados">
        <%= Html.Hidden("selectedEntitiesNames", Model.SelectedEntitiesNames)%>
        <span id="picker-target-title"></span>
        <div style="min-height: 50px; min-width: 100px;" class="picker-target-list" id="picker-target-holder">
        </div>
        <%=Html.ValidationMessage("picker-target-holder")%>
    </div>
    <%= Html.Hidden("accept",Html.Resource("Core, Accept")) %>
    <%= Html.Hidden("cancel",Html.Resource("Core, Cancel")) %>
    <%= Html.SubmitButton("submitButton", Html.Resource("Core, Continue")) %>
    <%= Html.ActionLink(Html.Resource("Core, Cancel"),"Step1")%>
    <%} %>
    <div id="popupUsers" title="Users">
    </div>
    <div id="popupRolesPermissions" title="Roles">
    </div>
    <div id="PopuphOrganizations" title="Organizations">
    </div>

</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
