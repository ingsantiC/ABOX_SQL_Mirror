<%@ Import Namespace="Adapting.Core.Web.Extensions"%>
<%@ Import Namespace="Adapting.Core.Web.Models"%>
<%@ Import Namespace="Adapting.Network.Web.Controllers"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<BaseViewModel>" %>

<%--// TODO :: Esto no debería estar aquí, pero está por las traducciones --%>
<script type="text/javascript">
    function RequestActionConfirmation(message, action, notItemSelectedMessage) {
        if (CheckSelectedItems()) {
        
            if (confirm(message)) {
                SubmitFormAction(action);
            }
        }
        else {
            alert(notItemSelectedMessage);
        }       
    }

    function ExecuteAction(action, notItemSelectedMessage) {

        if (CheckSelectedItems()) {
        
            if (action.indexOf("CopyTo") != -1 || action.indexOf("MoveTo") != -1) {

                $("#form").attr("action", action);

                $('#PopupFolderSelection').dialog("open");


            }
            else {
                SubmitFormAction(action)
            }
        }
        else {
            $("select[id=moreMultipleActions]").val('');
            alert(notItemSelectedMessage);
        }
        
    }

    function SubmitFormAction(action) {
        $('#form').attr("action", action);
        $('#form').submit();
    }
</script>
<div>
     <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions)%>
</div>