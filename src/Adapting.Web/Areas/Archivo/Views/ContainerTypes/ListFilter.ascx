<%@ Import Namespace="Adapting.Archivo.Models" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<ContainerTypeFilter>" %>

<fieldset id="Filtroscampos1">
    <legend><%= Html.Resource("Core, Filters")%></legend>
    <%= Html.Hidden("pageSize") %>
    <table id="filterTable" class="grid dosfields">
        <tr>
            <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, Name")%></label></td>
            <td class="tcolumna2"><%= Html.TextBox("filterString") %></td>            
        </tr>
    </table>
    

    <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
    
    <%if (Model.IsActive)
    {%>
        <%=Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button,"resetFilter();location.href='ContainerType/ResetFilter'")%>
    <%}%>
    
</fieldset>

