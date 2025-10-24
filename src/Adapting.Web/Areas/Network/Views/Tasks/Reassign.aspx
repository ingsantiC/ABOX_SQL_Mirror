<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Web.Models.Tasks.TasksListViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
     <%=Html.Include().Scripts(new[] { "ListFunctions.js", "PopupsPermission.js" }).Join().Compress().Render()%>
    <%
        using (Html.BeginForm("Reassign", "Tasks", FormMethod.Post))
        {%>
    
    <div><br/><%= Html.Resource("Core, InfoReassignTask") %></div> <br/>    
    <br />
    <%= Html.Hidden("hUsers") %><a href="#" onclick="openDialogPopupUsers();return false;" style="background-color:lightgray;padding:10px; border-radius:5px;" ><%=Html.Resource("Core, SelectEntityPermissions",Html.Resource("Core, Users").ToLower()) %></a>

    <div id="Cselectorpermisos">  
        <div class="columnaselectorpermisos">    

        </div>
        <%--<div class="columnaselectorpermisos">
            <%= Html.Hidden("hRoles") %><a href="#" onclick="openDialogPopupRolesPermissions();return false;"><%=Html.Resource("Core, SelectEntityPermissions",Html.Resource("Core, Roles").ToLower()) %></a>
        </div>--%>

        <%--<div class="columnaselectorpermisos">
            <%= Html.Hidden("hOrganizations") %><a href="#" onclick="openDialogPopupOrganizations();return false;"><%=Html.Resource("Core, SelectEntityPermissions",Html.Resource("Core, Organizations").ToLower()) %></a>
        </div>--%>
    </div>
    <b>
    <%= Html.Resource("Core, Selected") %></b>
    <div id="Permisosseleccionados">
        <span id="picker-target-title"></span>
        <div style="min-height: 50px; min-width: 100px;" class="picker-target-list" id="picker-target-holder">
        </div>
        <%=Html.ValidationMessage("picker-target-holder")%>
    </div>

     <b><%= Html.Resource("Core, Tasks") %></b>
     <div id="TasksSelected" style="border: 1px solid; width: 96%; margin-bottom: 0.6em; min-height: 150px;">
        <ul><% foreach (var task in Model.Items)
           { %>
                <li><%= task.Name.SingleString %> (<%=task.SourceCode %>)</li>
           <% } %></ul>
    </div>
    <%if(Model.NotificationResults.Any()){%>
        <b>Resultado de las notificaciones: </b>
         <div id="NotificationResults" style="width: 96%; margin-bottom: 0.6em; min-height: 50px;">
            <ul>
             <% foreach (var result in Model.NotificationResults)
               { %>
                    <li><%= result %></li>
               <% } %>
              </ul>
        </div>
    <% } %>
    
    <p style="font-weight: bold;"><%=Html.CheckBox("notify", Model.Notify)%>   &nbsp; Notificar a nuevos usuarios.</p>

    <%= Html.Hidden("SelectedTaskCodes", Model.SelectedTaskCodes)%>
    <%= Html.SubmitButton("submitButton", Html.Resource("Core, Continue")) %>
    <%= Html.ActionLink(Html.Resource("Core, Cancel"),"List")%>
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
