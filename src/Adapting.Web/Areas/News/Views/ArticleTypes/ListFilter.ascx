<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.News.Models.ArticleTypeFilter>" %>

<fieldset id="Filtroscampos1">
    
    <%= Html.Hidden("pageSize", Model.PageSize) %>
    <table class="grid dosfields">
        <tbody>
            <tr>
                <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, Name")%></label></td>
                <td class="tcolumna2"><%= Html.TextBox("filterString",Model.FilterString) %></td>

            </tr>
        </tbody>
    </table>
    
    <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
    
    <% if (Model.IsActive)
    { %>
        <%= Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "resetFilter();location.href='ArticleTypes/ResetFilter'")%>
    <%} %>
    
</fieldset>

