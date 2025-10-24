<%@ Import Namespace="Adapting.Network.Models.Membership"%>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<RoleFilter>" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>

<%= Html.Hidden("pageSize", Model.PageSize) %>
<%= Html.Hidden("idRoles",Model.RolesForFilter == null ? string.Empty : string.Join(";",Model.RolesForFilter.Select(x=> x.Id.ToString()))) %>
    <table id="filterTable" class="grid dosfields">
        <tbody>
        <tr>
            <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, Name")%>/<%= Html.Resource("Core, Code")%></label></td>
            <td class="tcolumna2"><%= Html.TextBox("filterString") %></td>
        <% if (GlobalSettings.Current.HasUserTypes)
           { %>
            <td class="tcolumna1"><label for="filterString"><%=Html.Resource("Core, Type")%></label></td>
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
                <%=Html.DropDownList("userType",
                                                   new SelectList(Model.UserTypes, "Id", "Name.SingleString",
                                                                  Model.UserType == null
                                                                      ? string.Empty
                                                                      : Model.UserType.Id.ToString()),
                                                                Html.Resource("Core, Alltypes"),attributes)%>
            </td>
            <% } %>
        </tr>            
       </tbody>
    </table>       
    
    
      

