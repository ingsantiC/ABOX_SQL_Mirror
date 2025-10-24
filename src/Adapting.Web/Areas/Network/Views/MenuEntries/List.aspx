<%@ Import Namespace="Adapting.Core.Portal"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Web.Controllers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Portal.MenuEntryViewModel>" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h3>Listado de entradas de menú</h3>
    <table>
        <tr>                
            <th><%=Html.Resource("Core, Name") %></th>  
            <th><%=Html.Resource("Core, Actions") %></th>              
        </tr>
      <% foreach (MenuEntry menuEntry in Model.Items)
         { %>    
        <tr id="<%= Html.AttributeEncode(menuEntry.Name) %>">
            <td><%= Html.ActionLink<MenuEntriesController>(x => x.Show(menuEntry.Id), menuEntry.Name.SingleString)%></td>                
            <td>
                <%= Html.ImageActionLink("~/Content/Images/ico_edit.gif", Html.Resource("Core, Modify"), "Edit", "MenuEntries", new { id = menuEntry.Id })%>
            </td>
        </tr>    
      <% } %>                     
    </table>   

    <br />
    <br />
    <%= Html.ActionLink<MenuEntriesController>(x => x.New(),
                Html.Resource("Core, NewEntity",Html.Resource("Core, MenuEntry").ToLower())) %>
</asp:Content>
