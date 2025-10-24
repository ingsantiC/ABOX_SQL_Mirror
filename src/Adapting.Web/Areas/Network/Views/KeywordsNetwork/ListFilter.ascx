<%@ Import Namespace="Adapting.Network.Models"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<KeywordNetworkFilter>" %>
<%= Html.Hidden("pageSize", Model.PageSize) %>

<style>
    .ac_over strong {
        color: inherit;
    }
</style>

<table id="filterTable" class="grid dosfields">
    <tbody>
        <tr>
            <td class="tcolumna1">
                <label for=""><%=Html.Resource("Core, Name") %></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("filterString") %>
            </td>            
            
            <td class="tcolumna1">
                <label for=""><%=Html.Resource("Core, Definition") %></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("definition") %>
            </td>  
        </tr>       
    </tbody>
</table>