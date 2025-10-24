<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<BrowserFilter>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<fieldset id="Filtroscampos1">
    
    <%= Html.Hidden("pageSize") %>
    <table id="filterTable" <% if(Model.DocumentFilter.ShowFullFilter || Model.FolderFilter.ShowFullFilter){%>
        class="grid" <%} else{%> class="grid dosfields" <%}%>>
        <tbody>
            <tr>
                <td class="tcolumna1">
                    <label for="">
                        <%= Html.Resource("Core, Name")%> /<%= Html.Resource("Core, Code")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("filterString") %>
                </td>
            </tr>
 
               <% if (HttpContext.Current.User.IsInRole(Role.Admin) || HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner))
               { %>
            <tr class="trDocumentAdvancedFilter" <% if(!(Model.DocumentFilter.ShowFullFilter && Model.SearchIn=="documents")){%> style="display: block" <%} %>>
                <td class="tcolumna1">
                    <label for="state"><%= Html.Resource("Document, ViewArchived")%></label>
                </td>
                <td class="tcolumna2">
                     <%= Html.CheckBox("archived", false)%>
                </td>            
            </tr>
            <%} %>

        </tbody>
    </table>
    <%=Html.Button("Apply", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button)%>
    <%=Html.Button("Remove", Html.Resource("Core, ResetFilter"),HtmlButtonType.Button, "resetFilter();")%>

   
</fieldset>