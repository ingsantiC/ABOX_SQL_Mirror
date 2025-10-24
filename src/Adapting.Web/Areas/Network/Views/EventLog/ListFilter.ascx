<%@ Import Namespace="Adapting.Network.Web.Models.Portal" %>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<EventLogFilter>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<script type="text/javascript">
    var entitiesURL = '<%= Url.Action("GetEntities","Permissions") %>';
</script>

<%= Html.Hidden("pageSize", Model.PageSize) %>
<table class="grid">
    <tbody>
        <tr>
            <td class="tcolumna1">
                <label for="filterString">
                    <%= Html.Resource("Core, User")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("filterString") %>
            </td>
            <td class="tcolumna1">
                <label for="startDate">
                    <%= Html.Resource("Core, StartDate")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DateTimePicker("startDate", Model.StartDate)%>
                &nbsp;
            </td>
            <td class="tcolumna1">
                <label for="endDate">
                    <%= Html.Resource("Core, EndDate")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DateTimePicker("endDate", Model.EndDate)%>
                &nbsp;
            </td>
        </tr>
        <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none"
            <%} %>>
              <!-- // Esta es una forma de comentar el filtro por Roles, ya que se ha quitado pero en un futuro se podra implementar nuevamente
            <td class="tcolumna1">
                <label for="role">
                    <%= Html.Resource("Core, Role")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DropDownList("role", new SelectList(Model.Roles, "Id", "Name", Model.Role == null ? "" : Model.Role.Id.ToString()), Html.Resource("Core, Allroles"))%>
            </td>
            -->
            <!-- // Esta es una forma de comentar el filtro por Organizaciones, ya que se ha quitado pero en un futuro se podra implementar nuevamente
            <%if (Model.HasOrganizations)
              { %>
            <td class="tcolumna1">
                <label for="organization">
                    <%= Html.Resource("Core, Organization")%></label>
            </td>
            <td class="tcolumna2">
                <% if (GlobalSettings.Current.ShowOrganizationsTreeDropDownList)
                   {%>
                <%= Html.DropDownList("organization", new SelectList(Model.Organizations, "Id", "Name", Model.Organization == null ? "" : Model.Organization.Id.ToString()), Html.Resource("Core, Allorganizations"))%>
                <%}
                   else
                   {%>
                <%= Html.ModalPopup<Organization, Guid>("organization", Url.Action("ShowPopupOrganizations", "Organizations", new { labelName = "organization", singleResult = true }), Html.Resource("Core, organizations"), Model.Organization != null ? new List<Organization>() { Model.Organization } : new List<Organization>())%>
                <%}%>
            </td>
            <%} %>
            -->
            <%if (Model.UserGroups.Count > 0 && Model.HasUserGroups)
              { %>
            <td class="tcolumna1">
                <label for="userGroup">
                    <%= Html.Resource("Core, UserGroup")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DropDownList("userGroup", new SelectList(Model.UserGroups, "Id", "Name", Model.UserGroup == null ? "" : Model.UserGroup.Id.ToString()), Html.Resource("Core, Allusergroups"))%>
            </td>
            <%} %>
        </tr>
        <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none"
            <%} %>>
            <td class="tcolumna1">
                <label for="module">
                    <%= Html.Resource("Core, Module")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DropDownList("moduleFilter", new SelectList(Model.Modules, "Key", "Value", string.IsNullOrEmpty(Model.Module) ? "" : Model.Module), "Todos los módulos")%>
            </td>
            <td class="tcolumna1">
                <label for="entity">
                    <%= Html.Resource("Core, Entity")%></label>
            </td>
            <td class="tcolumna2">             
                <%=Html.DropDownList("entityFilter",Model.Entities,Html.Resource("Core, SelectTemplateEntity"))%>
            </td>
            <td class="tcolumna1">
                <label for="entity">
                    <%= Html.Resource("Core, Action") %></label>
            </td>
            <td class="tcolumna2">             
                <%=Html.DropDownList("actionFilter", Model.Actions, Html.Resource("Core, SelectAction"))%>
            </td>
        </tr>
    </tbody>
</table>
