<%@ Import Namespace="Adapting.Network.Models.Search"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<SavedSearchFilter>" %>

<%= Html.Hidden("pageSize", Model.PageSize) %>
<table id="filterTable" class="grid dosfields">
    <tbody>
        <tr>
            <td class="tcolumna1">
                <label for=""><%=Html.Resource("Core, Name") %>/<%= Html.Resource("Core, Code")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("searchString",Model.SearchString) %>
            </td>            
            
            <% if (Model.Categories.Count > 0)
           { %>
             <tr class="trAdvancedFilter">
                <td class="tcolumna1"><label for="category"><%= Html.Resource("Core, Category")%></label></td>
                <td class="tcolumna2"><%= Html.DropDownList("category", new SelectList(Model.Categories, "Id", "Name.SingleString", Model.CurrentCategory), "Seleccione una categoría...")%>                    
                    <% if (Model.CanCreateCategory)
                       {%>
                        <%=Html.ActionLink(Html.Resource("Core, NewCategory"), "New", "SavedSearchCategories")%>
                    <%} %>
                </td>
                <td class="tcolumna1"></td>
                <td class="tcolumna2"></td>
             </tr>
          <%} %> 
       
        </tr>       
    </tbody>
</table>