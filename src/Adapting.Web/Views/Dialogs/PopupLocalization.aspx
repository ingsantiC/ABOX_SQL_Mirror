<%@ Import Namespace="Adapting.Network.Web.Models.Dialogs"%>
<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<LocalizationPopupViewModel>" %>

<h3><%= Html.Resource("Core, AvailableLanguages") %>:</h3>

<script type="text/javascript">
    $(document).ready(function () {
        $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
        $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    });

</script>

<table width="100%">
    <%=Html.Hidden("FieldName", Model.LabelName)%>
        <tr>
            <td class="tcolumna1"><%=Model.DefaultLanguage.DisplayName %></td>
            <td class="tcolumna2"><b><%=Html.Resource("Core, DefaultLanguage") %></b><br />
                <%=Html.TextBox(Model.DefaultLanguage.Name, Model.Value.ToString(Model.DefaultLanguage.Name) ?? "", new { Class = "localizationValue" })%>
            </td>
        </tr>
        <%
        foreach (var culture in Model.Cultures)
        {
            if (culture.Name != Model.DefaultLanguage.Name)
            {%>
                 <tr>
                    <td class="tcolumna1"><%= culture.DisplayName %></td>
                    <td class="tcolumna2"><%= Html.TextBox(culture.Name, culture.Name != Model.UserLanguage && Model.Value.ToString(culture.Name) == Model.Value.ToString(Model.UserLanguage) ? string.Empty : Model.Value.ToString(culture.Name)?? string.Empty, new { Class = "localizationValue" })%></td>
                </tr>  
          <%}
        } %>
</table>