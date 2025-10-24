<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.Contents.StaticContentCategoryFilter>" %>
<%= Html.Hidden("pageSize", Model.PageSize) %>
<table id="filterTable" class="grid dosfields">
    <tbody>
        <tr>
            <td class="tcolumna1">
                <label for=""><%=Html.Resource("Core, Name") %></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("filterString") %>
            </td>             
        </tr>       
    </tbody>
</table>

