<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<CaseFolderTypeFilter>" %>
<fieldset id="Filtroscampos1">
    <%= Html.Hidden("pageSize", Model.PageSize) %>
    <table class="grid dosfields">
        <tbody>
            <tr>
                <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, Name")%></label></td>
                <td class="tcolumna2"><%= Html.TextBox("filterString") %></td>
                <td class="tcolumna1"><label for="code"><%= Html.Resource("Core, Code")%></label></td>
                <td class="tcolumna2"><%= Html.TextBox("code") %></td>
            </tr>
        </tbody>
    </table>
    <% if (Model.Parent != null) %>
    <%{ %>
        <%= Html.Hidden("parent", Model.Parent.Id)%>
    <%} %>
    
    <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
    
    <%if (Model.IsActive)
      { %>
        <%= Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "resetFilter();location.href='ResetFilter'")%>
    <%} %>
</fieldset>
