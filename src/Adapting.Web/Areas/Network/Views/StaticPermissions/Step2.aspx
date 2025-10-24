<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Contents" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Contents.StaticPermissionsViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<asp:Content ContentPlaceHolderID="MainContent" ID="PermissionsContent" runat="server">

    <script>
        $(document).ready(function () {
            // propagar permisos a los hijos
            $("#notAssignChildrenCheck").attr("checked", true);
            $('#notAssignChildren').val('True');

        });
    </script>
    <% using (Html.BeginForm("Set", "StaticPermissions", new { area = "Network" }, FormMethod.Post, new { id = "form", name = "form" }))
       {       
    %>
    <%= Html.Hidden("staticContentsIds", Model.StaticContentsIds) %>
    <%= Html.Hidden("hUsers", Model.UsersIds) %>
    <%= Html.Hidden("hRoles", Model.RolesIds) %>
    <%= Html.Hidden("hOrganizations", Model.OrganizationsIds) %>
    <%= Html.Hidden("urlReferer", Model.UrlReferer) %>
    <div id="Asignacionpermisos">
        <table class="grid">
            <thead>
                <tr>
                    <th scope="col">
                    </th>
                    <th scope="col">
                    </th>
                    <th>
                        <%=Html.Resource("Core, PermissionsInherit") %>
                    </th>
                    <th>
                        <%=Html.Resource("Core, PermissionsNone")%>
                    </th>
                    <th>
                        <%=Html.Resource("Core, PermissionsAccess")%>
                    </th>
                    <th>
                        <%=Html.Resource("Core, PermissionsModify")%>
                    </th>
                    <th>
                        <%=Html.Resource("Core, PermissionsTotal")%>
                    </th>
                </tr>
            </thead>
            <tbody>
                <%
           if (Model.StaticContents.Count > 0)
           {
               foreach (var entity in Model.StaticContents)
               {


                   var firstRole = true;

                   foreach (var user in Model.SelectedUsers)
                   {
                       if (user.StaticContent == entity)
                       {    %>
                <tr class="<% if (Model.StaticContents.IndexOf(entity) % 2 == 0 ){%> gridrow <%}else{%> gridrow_alternate <%}%>">
                    <%if (firstRole)
                      {%>
                    <td rowspan="<%=(Model.SelectedOrganizations.Where(x=>x.StaticContent==entity).ToList().Count + Model.SelectedRoles.Where(x=>x.StaticContent==entity).ToList().Count +
                                                                  Model.SelectedUsers.Where(x=>x.StaticContent==entity).ToList().Count)%>">
                        <b>
                            <%=entity.Name%></b>
                    </td>
                    <%
                          firstRole = false;
                      }%>
                    <td>
                        <% var userName = ((User)(user.Entity)).FullName; %>
                        <%if(!((User)(user.Entity)).Enabled)
                          {%>
                        <%= Html.Image(Url.Content("~/Content/Images/error.png"),Html.Resource("Core, Inactive") )%>      
                          <%} %>
                        <%= Html.Image(Url.Content("~/Content/Images/user.png"), userName)%>
                        <%= userName %>
                    </td>
                    <td>
                        
                        <%= Html.RadioButton(entity.Id + "_u_" + user.Entity.Id, ContentPermissionLevel.Inherit, user.Permission == ContentPermissionLevel.Inherit)%>
                        <% if (Model.InheritedPermissions.ContainsKey("u" + ((User)user.Entity).Id))
                           { %>
                        (<%=Html.Resource(string.Format("Core, Permissions{0}", Html.StaticPermissionName(Model.InheritedPermissions["u"+((User)user.Entity).Id].PermissionInfo)))%>)
                        <%} %>
                        <% if (entity.Parent == null)
                           { %>
                           <%= Html.HelpTooltip("InheritPermissions", 0, true, string.Format("u{0}", ((User)user.Entity).Id), Html.Resource("Helps, InheritPermissions"))%>
                        <%} %>
                    </td>
                    <td>
                        <%= Html.RadioButton(entity.Id + "_u_" + user.Entity.Id, ContentPermissionLevel.None, user.Permission == ContentPermissionLevel.None)%>
                    </td>
                    <td>
                        <%= Html.RadioButton(entity.Id + "_u_" + user.Entity.Id, ContentPermissionLevel.Access, user.Permission == ContentPermissionLevel.Access)%>
                    </td>
                    <td>
                        <%= Html.RadioButton(entity.Id + "_u_" + user.Entity.Id, ContentPermissionLevel.Modify, user.Permission == ContentPermissionLevel.Modify)%>
                    </td>
                    <td>
                        <%= Html.RadioButton(entity.Id + "_u_" + user.Entity.Id, ContentPermissionLevel.Total, user.Permission == ContentPermissionLevel.Total)%>
                    </td>
                </tr>
                <%} %>
                <%} %>
                <% foreach (var role in Model.SelectedRoles)
                   {
                       if (role.StaticContent == entity)
                       {    %>
                <tr class="<% if (Model.StaticContents.IndexOf(entity) % 2 == 0 ){%> gridrow <%}else{%> gridrow_alternate <%}%>">
                    <%if (firstRole)
                      {%>
                    <td rowspan="<%=(Model.SelectedOrganizations.Where(x=>x.StaticContent==entity).ToList().Count + Model.SelectedRoles.Where(x=>x.StaticContent==entity).ToList().Count +
                                                          Model.SelectedUsers.Where(x=>x.StaticContent==entity).ToList().Count)%>">
                        <b>
                            <%=entity.Name%></b>
                    </td>
                    <%
                          firstRole = false;
                      }%>
                    <td>
                        <% var roleName = ((Role)(role.Entity)).Name; %>
                        <%= Html.Image(Url.Content("~/Content/Images/roles_16x16.png"), roleName)%>
                        <%= roleName %>
                    </td>
                    <td>
                        <%= Html.RadioButton(entity.Id + "_r_" + role.Entity.Id, ContentPermissionLevel.Inherit, role.Permission == ContentPermissionLevel.Inherit)%>
                        <% if (Model.InheritedPermissions.ContainsKey(((Role)role.Entity).Code))
                           { %>
                        (<%=Html.Resource(string.Format("Core, Permissions{0}", Html.StaticPermissionName(Model.InheritedPermissions[((Role)role.Entity).Code].PermissionInfo)))%>)
                        <%} %>
                        <% if (entity.Parent == null)
                           { %>
                            <%= Html.HelpTooltip("InheritPermissions", 0, true, string.Format("r{0}", ((Role)role.Entity).Code), Html.Resource("Helps, InheritPermissions"))%>
                        <% } %>
                    </td>
                    <td>
                        <%= Html.RadioButton(entity.Id + "_r_" + role.Entity.Id, ContentPermissionLevel.None, role.Permission == ContentPermissionLevel.None)%>
                    </td>
                    <td>
                        <%= Html.RadioButton(entity.Id + "_r_" + role.Entity.Id, ContentPermissionLevel.Access, role.Permission == ContentPermissionLevel.Access)%>
                    </td>
                    <td>
                        <%if (((Role)(role.Entity)).Code != Role.Passive && ((Role)(role.Entity)).Code != Role.All)
                          { %>
                        <%= Html.RadioButton(entity.Id + "_r_" + role.Entity.Id, ContentPermissionLevel.Modify, role.Permission == ContentPermissionLevel.Modify)%>
                        <%} %>
                    </td>
                    <td>
                        <%if (((Role)(role.Entity)).Code != Role.Passive && ((Role)(role.Entity)).Code != Role.All)
                          { %>
                        <%= Html.RadioButton(entity.Id + "_r_" + role.Entity.Id, ContentPermissionLevel.Total, role.Permission == ContentPermissionLevel.Total)%>
                        <%} %>
                    </td>
                </tr>
                <%} %>
                <%} %>
                <% foreach (var organization in Model.SelectedOrganizations)
                   {
                       if (organization.StaticContent == entity)
                       {%>
                <tr class="<% if (Model.StaticContents.IndexOf(entity) % 2 == 0 ){%> gridrow <%}else{%> gridrow_alternate <%}%>">
                    <%if (firstRole)
                      {%>
                    <td rowspan="<%=(Model.SelectedOrganizations.Where(x=>x.StaticContent==entity).ToList().Count + Model.SelectedRoles.Where(x=>x.StaticContent==entity).ToList().Count +
                                                          Model.SelectedUsers.Where(x=>x.StaticContent==entity).ToList().Count)%>">
                        <b>
                            <%=entity.Name%></b>
                    </td>
                    <%
                          firstRole = false;
                      }%>
                    <td>
                        <% var organizationName = ((Organization)organization.Entity).Name; %>
                        <%if(!((Organization)organization.Entity).Enabled)
                          {%>
                        <%= Html.Image(Url.Content("~/Content/Images/error.png"),Html.Resource("Core, Inactive") )%>      
                          <%} %>
                        <%= Html.Image(Url.Content("~/Content/Images/organizations_16x16.png"), organizationName) %>
                        <%= organizationName %>
                    </td>
                    <td>
                        <%= Html.RadioButton(entity.Id + "_o_" + organization.Entity.Id, ContentPermissionLevel.Inherit, organization.Permission == ContentPermissionLevel.Inherit)%>
                        <% if (Model.InheritedPermissions.ContainsKey("o" + ((Organization)organization.Entity).Id))
                           { %>
                        (<%=Html.Resource(string.Format("Core, Permissions{0}", Html.StaticPermissionName(Model.InheritedPermissions["o"+((Organization)organization.Entity).Id].PermissionInfo)))%>)
                        <%} %>

                         <% if (entity.Parent == null)
                           { %>
                            <%= Html.HelpTooltip("InheritPermissions", 0, true, string.Format("o{0}", ((Organization)organization.Entity).Id), Html.Resource("Helps, InheritPermissions"))%>
                        <% } %>
                        
                    </td>
                    <td>
                        <%= Html.RadioButton(entity.Id + "_o_" + organization.Entity.Id, ContentPermissionLevel.None, organization.Permission == ContentPermissionLevel.None)%>
                    </td>
                    <td>
                        <%= Html.RadioButton(entity.Id + "_o_" + organization.Entity.Id, ContentPermissionLevel.Access, organization.Permission == ContentPermissionLevel.Access)%>
                    </td>
                    <td>
                        <%= Html.RadioButton(entity.Id + "_o_" + organization.Entity.Id, ContentPermissionLevel.Modify, organization.Permission == ContentPermissionLevel.Modify)%>
                    </td>
                    <td>
                        <%= Html.RadioButton(entity.Id + "_o_" + organization.Entity.Id, ContentPermissionLevel.Total, organization.Permission == ContentPermissionLevel.Total)%>
                    </td>
                </tr>
                <%} %>
                <%} %>
                <% }
           }%>
            </tbody>
        </table>
    </div>
    <br />
    <%=Html.SubmitButton("submitButton", Html.Resource("Core, AssignPermissions"))%>
    <%if (Model.StaticContents[0].GetType().Name == "Folder" || Model.StaticContents[0].GetType().Name == "CaseFolder")
        {
    %>        
        <%=Html.Hidden("notAssignChildren", Model.NotAssignChildren) %>
        <%=Html.CheckBox("notAssignChildrenCheck", Model.NotAssignChildren, new { onclick = "if(this.checked) {$('#notAssignChildren').val('True')}else{$('#notAssignChildren').val('False')}", style = "vertical-align:text-bottom"}) %>
        <%=Html.HelpTooltip("NotAssignChildrenHelp", 0)%>
        <%=Html.Resource("Core, NotAssignChildren")%>&nbsp;&nbsp;
    <%}
    else
    { %>
        <%= Html.Hidden("notAssignChildren", false) %>
    <%} %>
    <%= Html.ActionLink(Html.Resource("Core, Cancel"), "Step1", "StaticPermissions", new { staticId = Model.StaticContents[0].Id.ToString(), urlReferer= Model.UrlReferer },new {})%>
    <% } %>
</asp:Content>
