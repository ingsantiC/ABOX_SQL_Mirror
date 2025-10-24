<%@ Import Namespace="Adapting.Archivo.Models" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<ServiceTypeFilter>" %>

<fieldset id="Filtroscampos1">
    <legend><%= Html.Resource("Core, Filters")%></legend>
    <%= Html.Hidden("pageSize") %>
    <table id="filterTable" class="grid dosfields">
        <tr>
            <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, Name")%></label></td>
            <td class="tcolumna2"><%= Html.TextBox("filterString")%></td>
            <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, code")%></label></td>
            <td class="tcolumna2"><%= Html.TextBox("code") %></td>
        </tr>
    </table>
    

    <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
    
    <%if (Model.IsActive)
    {%>
        <%=Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button,"resetFilter();location.href='ServiceTypes/ResetFilter'")%>
    <%}%>
    
</fieldset>

