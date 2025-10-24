<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.Tasks.TaskFilter>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Core.Web.Models.Tasks" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<script type="text/javascript">
    $(document).ready(function () {
        $("#selectedRoleType").live("click", function () {
            if ($(this).val() == "UserRole") {
                $("#roleSelect").hide();
                $("#organizationSelect").hide();
                $("#userSelect").show();

                $("#role").val(null);
                $("#organization").val(null);
            }

            if ($(this).val() == "OrganizationRole") {
                $("#roleSelect").hide();
                $("#organizationSelect").show();
                $("#userSelect").hide();

                $("#role").val(null);
                $("#hUsers").val(null);
            }

            if ($(this).val() == "Role") {
                $("#roleSelect").show();
                $("#organizationSelect").hide();
                $("#userSelect").hide();

                $("#organization").val(null);
                $("#hUsers").val(null);
            }
        });
    });

</script>



<%= Html.Hidden("pageSize", Model.PageSize) %>
<%= Html.Hidden("showAll", Model.ShowAll) %>

    <table id="filterTable" <% if(!Model.ShowFullFilter){%> class="grid dosfields"<%} else {%> class="grid"<%} %>>
        <tbody>
        <tr>
            <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, Name")%></label></td>
            <td class="tcolumna2"><%= Html.TextBox("filterString") %></td>
            <td class="tcolumna1">
                <label for="state"><%= Html.Resource("Core, State")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DropDownList("state", new SelectList(Model.States,"key","value", Model.CurrentState))%>
            </td>
            
              
        </tr>     
        <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display:none"<%} %>>             
            <td class="tcolumna1"><label for="roles"><%= Html.Resource("Core, AssignedTo") %></label></td>
            <td class="tcolumna2">
                <%=Html.RadioButton("selectedRoleType",SelectedRoleType.Role,Model.SelectedRoleType==SelectedRoleType.Role) %><%=Html.Resource("Core, Role") %>
                <%=Html.RadioButton("selectedRoleType", SelectedRoleType.UserRole, Model.SelectedRoleType == SelectedRoleType.UserRole)%><%=Html.Resource("Core, User") %>
                
                <span id="roleSelect" style="display: <% if (Model.SelectedRoleType==SelectedRoleType.Role)
                                                         {%> block <% }else
                                                         {%>none<% }%>">
                    <%= Html.DropDownList("role", new SelectList(Model.Roles, "Id", "Name", Model.Role == null ? "" : Model.Role.Id.ToString()), Html.Resource("Core, AllRoles"))%>
                </span>
             

                <span id="userSelect" style="display: <% if (Model.SelectedRoleType==SelectedRoleType.UserRole)
                                                         {%> block <% }else
                                                         {%>none<% }%>">
                     <%=Html.ModalPopupWithUniqueResult<User, Guid>("hUsers", 
                     
                     Url.Action("ShowPopupUsers", "../Core/Users",new {singleResult= true}),
                                                              Html.Resource("Core, Users"),
                                                              Model.User, "800", "450")%>
                </span>
            </td>             
            
            <td class="tcolumna1">
                <label for="organization"><%= Html.Resource("Archivo, EntidadProductora")%></label>
            </td>
            <td class="tcolumna2">
                  <%= Html.TreeDropDownList(Model.Organizations, x => x.Id, x => x.Name, "organization", Model.Organization == null ? "" : Model.Organization.Id.ToString(), Html.Resource("Core, AllOrganizations"))%>               
            </td>
           
           
        </tr>
      
        <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display:none"<%} %>>
              <% if (Model.Categories.Count > 0)
           { %>
            <td class="tcolumna1"><label for="roles"><%= Html.Resource("Core, Category")%></label></td>
            <td class="tcolumna2"><%= Html.DropDownList("category", new SelectList(Model.Categories, "Id", "Name.SingleString", Model.CurrentCategory), "Seleccione una categoría...")%></td>            
             <%} %>
            
              <td class="tcolumna1"><label for="isExpired">Tareas vencidas</label></td>
            <td class="tcolumna2"><%= Html.CheckBox("isExpired", Model.IsExpired) %></td>
        </tr>
       
       </tbody>
    </table>       
    
    
      

