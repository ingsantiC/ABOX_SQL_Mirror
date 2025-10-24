<%@ Import Namespace="Adapting.Network.Models.Membership" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<BaseContactFilter>" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<script type="text/javascript">
    $(document).ready(function () {
    });

</script>

<table id="filterTable" class="grid dosfields">
    <tbody>
        <tr>
                <td class="tcolumna1">
                    <label for=""><%=Html.Resource("Core, Name") %>/<%= Html.Resource("Core, Code")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("filterString") %>
                </td>

                <td class="tcolumna1">
                    <label for="organizationType"><%=Html.Resource("Core, BaseContactsTypes")%></label>
                </td>
                <td>
                    <%= Html.DropDownList("baseContactType", new SelectList(Model.AllOrigenTypes, "", "", ""), Html.Resource("Core, Alltypes"), null)%>
                </td>
            
        </tr>
    </tbody>
</table>

