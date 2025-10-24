<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<CaseFolderBrowserFilter>" %>

<fieldset id="Filtroscampos1">
    <%= Html.Hidden("pageSize") %>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#checkArchived").on('change', function () {
                if ($(this).is(':checked')) {
                    $("#archived").val("true");
                } else {
                    $("#archived").val("false");
                }
            });
        });
    </script>
    <table id="filterTable" class="grid dosfields">
        <tbody>
            <tr>
	            <td class="tcolumna1">
		            <label for=""><%= Html.Resource("Core, Name")%>/<%= Html.Resource("Core, Code")%></label>
	            </td>
	            <td class="tcolumna2" style="width:23%">
		            <%= Html.TextBox("filterString") %>
	            </td>
	            <td class="tcolumna1">
		           <label for="">Ocultar incompletos</label>
	            </td>
	            <td class="tcolumna2" style="width:23%">
		            <%= Html.CheckBox("showOnlyLinked")%>
	            </td>
                <% if (HttpContext.Current.User.IsInRole(Role.Admin) || HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner) || Model.CanViewArchived)
                   { %>
                 <td class="tcolumna1">
                    <label for="state"><%= Html.Resource("Document, ViewArchived")%></label>
                </td>
                <td class="tcolumna2">
                    <input id="checkArchived" type="checkbox" <%= Model.IsArchived != null ? Model.IsArchived.Value ? "checked='checked'" : "" : "" %>/>
                    <input id="archived" name="archived" type="hidden" value="<%= Model.IsArchived != null ? Model.IsArchived.Value ? "true" : "false" : "" %>" />
                </td>
                <%} %>
            </tr>
        </tbody>
    </table>
	
 <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
 
 <%if (Model.IsActive)
 {%>
    <%=Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "resetFilter();")%>
 <%}%>
 

</fieldset>