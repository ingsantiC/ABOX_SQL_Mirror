<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Portal.StaticContentLogFilter>" %>

<%= Html.Hidden("pageSize", Model.PageSize) %>


    <table class="grid">
        <tbody>
        <tr>
            <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, Name")%>/<%= Html.Resource("Core, Code")%></label></td>
            <td class="tcolumna2"><%= Html.TextBox("filterString") %></td>
            
            <td class="tcolumna1"><label for="entity"><%= Html.Resource("Core, Entity")%></label></td>
            <td class="tcolumna2"><%= Html.DropDownList("entity", new SelectList(Model.Entities, "key", "value", Model.Entity), "Todas") %></td>
        </tr>  
        <tr>
            <td class="tcolumna1"><label for="StartDate"><%= Html.Resource("Core, StartDate")%></label></td>
            <td class="tcolumna2">
               <%= Html.DateTimePicker("StartDate", Model.StartDate)%> &nbsp;                                     
            </td>
            <td class="tcolumna1"><label for="EndDate"><%= Html.Resource("Core, EndDate")%></label></td>
            <td class="tcolumna2">
                <%= Html.DateTimePicker("EndDate", Model.EndDate)%> &nbsp; 
            </td>             
        </tr>    
        </tbody>
    </table>


