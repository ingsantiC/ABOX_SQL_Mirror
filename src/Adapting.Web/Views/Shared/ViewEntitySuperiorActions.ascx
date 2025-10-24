<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.BaseViewModel>" %>
<!-- Pinta acciones que se ejecutan en otro controlador -->
<script type="text/javascript">

    function RequestExternalActionConfirmation(message, action) {
        if (confirm(message)) {
            ExecuteExternalAction(action);
        }
    }

    function ExecuteExternalAction(action) {
        location.href = action;
    }
</script>

<div id="Caccionesficha">       
    <%= Html.DrawViewActions(Url, Model.EntitySuperiorButtonActions) %>
    &nbsp;
    <% if (Model.CancelAction != null) {%>
        <%=Html.ActionLink(Model.CancelAction.ActionName, Model.CancelAction.Action, Model.CancelAction.RouteValues) %>
    <%} %>
</div>

