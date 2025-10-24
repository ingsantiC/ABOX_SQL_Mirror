<%@ Import Namespace="Adapting.Network.Models.Portal"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<SiteViewFilter>" %>
<fieldset id="Filtroscampos1">
    <%= Html.Hidden("pageSize", Model.PageSize) %>
    <table class="grid dosfields">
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
    <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
    
    <%if (Model.IsActive)
    {%>
        <%=Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button,"resetFilter();location.href='ResetFilter'")%>
    <%}%>
</fieldset>
