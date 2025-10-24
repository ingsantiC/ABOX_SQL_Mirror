<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<KeywordFilter>" %>
<%= Html.Hidden("pageSize", Model.PageSize) %>

<style>
    .ac_over strong {
        color: inherit;;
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
            
            <td class="tcolumna1">
                <label for=""> <%= string.Format("{0} de {1}", Html.Resource("Core, entityType"), Html.Resource("Core, Entity")) %></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("typeFilterCode", Model.EntityTypeFilter) %>
            </td>  
        </tr>       
    </tbody>
</table>