<%@ Import Namespace="Adapting.Network.Models.Template" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<TemplateFilter>" %>
<%= Html.Hidden("pageSize", Model.PageSize) %>
<table id="filterTable" class="grid dosfields">
    <tbody>
        <tr>
            <td class="tcolumna1">
                <label for="">
                    <%=Html.Resource("Core, Code") %>/<%=Html.Resource("Core, Name") %></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("filterString") %>
            </td>
            <td class="tcolumna1">
                <%=Html.Resource("Core, Type") %>
            </td>
            <td class="tcolumna2">
                <%= Html.DropDownList("type", new SelectList(Model.AllTemplatesTypes, "Id", "Name", Model.Type))%>
            </td>
             <td class="tcolumna1">
                <%=Html.Resource("Core, Entity") %>
            </td>
            <td class="tcolumna2">
                <%= Html.DropDownList("entity", new SelectList(Model.AllTemplateEntities, "Id", "Name", Model.AllTemplateEntities))%>
            </td>
        </tr>
    </tbody>
</table>
