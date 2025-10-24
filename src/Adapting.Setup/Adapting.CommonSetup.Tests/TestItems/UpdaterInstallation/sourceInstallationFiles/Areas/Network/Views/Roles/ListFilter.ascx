<%@ Import Namespace="Adapting.Network.Models.Membership"%>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<RoleFilter>" %>

   <%= Html.Hidden("pageSize", Model.PageSize) %>
    <table id="filterTable" class="grid dosfields">
        <tbody>
        <tr>
            <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, Name")%></label></td>
            <td class="tcolumna2"><%= Html.TextBox("filterString") %></td>
        
            <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, Type")%></label></td>
            <td class="tcolumna2">
                <%= Html.DropDownList("userType", new SelectList(Model.UserTypes, "Id", "Name.SingleString", Model.UserType == null ? "" : Model.UserType.Id.ToString()), Html.Resource("Core, Alltypes"))%>
            </td>
        </tr>            
       </tbody>
    </table>       
    
    
      

