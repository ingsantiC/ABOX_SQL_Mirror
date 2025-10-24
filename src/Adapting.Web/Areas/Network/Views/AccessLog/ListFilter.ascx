<%@ Import Namespace="Adapting.Network.Web.Models.Portal" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<AccessLogFilter>" %>
<fieldset id="Filtroscampos1">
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
                    <%= Html.DateTimePicker("startDate", Model.StartDate/*, new { size = "18" }*/)%>
                    &nbsp;
                </td>
                <td class="tcolumna1">
                    <label for="endDate">
                        <%= Html.Resource("Core, EndDate")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.DateTimePicker("endDate", Model.EndDate/*, new { size = "18" }*/)%>
                    &nbsp;
                </td>
            </tr>
            <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none"
                <%} %>>
                <td class="tcolumna1">
                    <label for="role">
                        <%= Html.Resource("Core, Role")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.DropDownList("role", new SelectList(Model.Roles, "Id", "Name", Model.Role == null ? "" : Model.Role.Id.ToString()), Html.Resource("Core, Allroles"))%>
                </td>

                <td class="tcolumna1">
                    <label for="organization">
                        <%= Html.Resource("Core, Organization")%></label>
                </td>
                <td class="tcolumna2">
                   <%-- <%= Html.DropDownList("organization", new SelectList(Model.Organizations, "Id", "Name", Model.Organization == null ? "" : Model.Organization.Id.ToString()), Html.Resource("Core, Allorganizations"))%>--%>
                     <%= Html.TextBox("organizationFilter"+string.Empty, Model.Organization, new {id = "organizationFilter"+string.Empty})%>
                        <%= Html.Hidden("organization"+string.Empty,"") %>
                </td>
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
        </tbody>
    </table>
    <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
    
    <%if (Model.IsActive)
    {%>
        <%= Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "resetFilter();location.href='ResetFilter'")%>
    <%} %>

    <a href="javascript:;" id="showFilters" class="vermas" <% if(Model.ShowFullFilter){%> style="display: none" <%} %>><%= Html.Resource("Core, MoreFilters") %></a> 
    <a href="javascript:;" id="hideFilters" class="vermenos" <% if(!Model.ShowFullFilter){%> style="display: none" <%} %>><%= Html.Resource("Core, HideFilters") %></a>

    <script type="text/javascript">
        $(document).ready(function() {
            $('#showFilters').click(function() { $('#trAdvancedFilter').show(); $('#showFilters').hide(); $('#hideFilters').show(); });
            $('#hideFilters').click(function() { $('#trAdvancedFilter').hide(); $('#showFilters').show(); $('#hideFilters').hide(); });

        });

        function resetFilter() {
        }
    </script>
</fieldset>
