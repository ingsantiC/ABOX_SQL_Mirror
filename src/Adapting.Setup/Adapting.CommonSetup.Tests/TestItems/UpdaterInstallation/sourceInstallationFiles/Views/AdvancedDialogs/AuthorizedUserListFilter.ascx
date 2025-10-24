<%@ Import Namespace="Adapting.Network.Models" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<AuthorizedUserPopupFilter>" %>


<table id="filterTable" class="grid">
    <tbody>
        <tr>
            <td class="tcolumna1">
                <label for="filterString">
                    <%= Html.Resource("Core, Name")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("filterString") %>
            </td>
        </tr>
    </tbody>
</table>
