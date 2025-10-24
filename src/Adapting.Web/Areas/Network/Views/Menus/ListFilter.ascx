<%@ Import Namespace="Adapting.Network.Models.Portal"%>
<%@ Import Namespace="Adapting.Network.Models.Membership"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<MenuFilter>" %>
<fieldset id="Filtroscampos1">
<%= Html.Hidden("pageSize", Model.PageSize) %>
    <table class="grid dosfields">
        <tbody>
            <tr>
                <td class="tcolumna1"><label for="siteView"><%= Html.Resource("Core, SiteView")%></label></td>
                <td class="tcolumna2"><%= Html.DropDownList("siteView", Model.SiteViews) %></td>                
            </tr>
        </tbody>
    </table>
    <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
    <%= Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "resetFilter();location.href='ResetFilter'")%>

</fieldset>