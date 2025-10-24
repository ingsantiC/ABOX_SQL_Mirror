<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Membership.PermissionViewModel>" %>

<fieldset id="Filtroscampos1">
    
    <table id="filterTable" class="grid dosfields">
        <tbody>
        <tr>            
            <td class="tcolumna1"><label for="module"><%= Html.Resource("Core, Module")%></label></td>
            <td class="tcolumna2"><%= Html.DropDownList("moduleFilter", new SelectList(Model.Modules, "Key", "Value", string.IsNullOrEmpty(Model.Filter.Module) ? "" : Model.Filter.Module), "Todos los módulos")%></td>
        </tr>
        </tbody>
    </table>


    <%= Html.Button("Apply", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, "")%>

    <%= Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "resetFilter();location.href='ResetFilter'")%>

</fieldset>

