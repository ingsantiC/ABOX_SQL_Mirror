<%@ Import Namespace="Adapting.Core.Web.Models"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<BaseViewModel>" %>

<script type="text/javascript">

    function RequestActionConfirmation(message, action, notItemSelectedMessage) {
        if (confirm(message)) {
            if ($('#form').length > 0) {
                SubmitFormAction(action);
            }
            else {
                location.href = action;
            }
        }
    }

    function ExecuteAction(action, notItemSelectedMessage) {
       if ($('#form').length > 0) {
            SubmitFormAction(action);
        }
        else {
            location.href = action;
        }        
    }
    
    function SubmitFormAction(action) {
        $('#form').attr("action", action);
        $('#form').submit();
    }    
</script>

<div id="Caccionesficha">
    <%= Html.Hidden("selectedTab", Model.SelectedTab)%>       
    <%=Html.DrawViewActions(Url, Model.ButtonActions)%>
    &nbsp;
    <% if (Model.CancelAction != null) {%>
        <%=Html.ActionLink(Model.CancelAction.ActionName, Model.CancelAction.Action, Model.CancelAction.RouteValues) %>
    <%} %>
</div>
