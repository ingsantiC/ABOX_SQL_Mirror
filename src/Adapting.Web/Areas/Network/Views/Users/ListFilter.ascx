<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Network.Web.Models.Membership" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<UserFilter>" %>

<%= Html.Hidden("pageSize", Model.PageSize) %>
<%= Html.Hidden("idRoles",Model.RolesForFilter == null ? string.Empty : string.Join(";",Model.RolesForFilter.Select(x=> x.Id.ToString()))) %>
<table id="filterTable" <% if(!Model.ShowFullFilter){%> class="grid dosfields" <%} else {%>
    class="grid" <%} %>>
    <tbody>
        <tr>
            <td class="tcolumna1">
                <label for="filterString">
                    <%= Html.Resource("Core, Name")%>/<%= Html.Resource("Core, Code")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("filterString") %>
            </td>
            <td class="tcolumna1">
                <label for="state">
                    <%= Html.Resource("Core, State")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DropDownList("state", Model.States) %>
            </td>
            <td class="tcolumna1">
                <label for="filterEmail"><%= Html.Resource("Core, Email")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("filterEmail") %>
            </td>
        </tr>
        <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none"<%} %>>
            <% if (Model.RolesForFilter == null)
               { %>
            <td class="tcolumna1">
                <label for="role">
                    <%= Html.Resource("Core, Role") %></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DropDownList("role", new SelectList(Model.Roles, "Id", "Name", Model.Role == null ? Guid.Empty : Model.Role.Id), Html.Resource("Core, Allroles")) %>
            </td>
                <% } %>
            <% if (GlobalSettings.Current.HasOrganizations)
               { %>
            <td class="tcolumna1">
                <label for="organization">
                    <%= Html.Resource("Core, Organization")%></label>
            </td>
            <td class="tcolumna2">
                <% if (GlobalSettings.Current.ShowOrganizationsTreeDropDownList)
                   {%>
                <%
                    if (!string.IsNullOrEmpty(Model.LabelName) && Model.LabelName.ToLower().Contains("field") && Model.Organization != null && Model.DefaultOrganization)
                    {%>
                        <%= Html.TextBox("organizationFilter"+Model.LabelName, Model.Organization, new {id = "organizationFilter"+Model.LabelName, disabled = "", @class = "Except"})%>
                        <%= Html.Hidden("organization"+Model.LabelName,Model.Organization.Id.ToString(),new {@class = "Except"}) %>
                    <%}
                    else
                    {%>
                        <%= Html.TextBox("organizationFilter"+Model.LabelName, Model.Organization, new {id = "organizationFilter"+Model.LabelName})%>
                        <%= Html.Hidden("organization"+Model.LabelName,"") %>
                    <%} %>
                
                <%--<%= Html.TreeDropDownList(Model.Organizations, x => x.Id, x => x.Name, "organization", Model.Organization == null ? "" : Model.Organization.Id.ToString(), Html.Resource("Core, AllOrganizations"))%>--%>
                <%}
                   else
                   {%>
                <%= Html.ModalPopup<Organization, Guid>("organization", Url.Action("ShowPopupOrganizations", "Organizations", new { labelName = "organization", singleResult = true }), Html.Resource("Core, organizations"), Model.Organization != null ? new List<Organization>() { Model.Organization } : new List<Organization>())%>
                <%}%>
            </td>
            <%} %>
            <% if (GlobalSettings.Current.HasUserGroups)
               { %>
            <td class="tcolumna1">
                <label for="userGroup">
                    <%= Html.Resource("Core, UserGroups")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DropDownList("userGroup", new SelectList(Model.UserGroups, "Id", "Name", Model.UserGroup == null ? "" : Model.UserGroup.Id.ToString()), Html.Resource("Core, Allusergroups"))%>
            </td>
            <%} %>
        </tr>
        <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none"
            <%} %>>
            <% if (GlobalSettings.Current.HasUserTypes)
               { %>
            <td class="tcolumna1">
                <label for="userType">
                    <%= Html.Resource("Core, Type")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.Hidden("defaultUserType", Model.DefaultUserType) %>
                <%
                    var attributes = new Dictionary<string, object>();
                    if(Model.DefaultUserType)
                    {
                        attributes.Add("disabled", "disabled");
                        attributes.Add("class", "Except");
                    }
                %>
                <%= Html.DropDownList("userType", new SelectList(Model.UserTypes, "Id", "Name.SingleString", Model.UserType == null ? "" : Model.UserType.Id.ToString()), Html.Resource("Core, Alltypes"),attributes)%>
            </td>
            <%} %>
        </tr>
    <%
        if (!string.IsNullOrEmpty(Model.LabelName) && Model.LabelName.ToLower().Contains("field") && !Model.RoleLinkFilter.IsNullOrEmpty())
        {%>
    
        <%= Html.Hidden("roleLinkFilter", Model.RoleLinkFilter) %>
    <%}
                    else
                    {%>
     
        <%= Html.Hidden("roleLinkFilter","") %>
    <%} %>
    </tbody>
</table>
