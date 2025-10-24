<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master"  %>

<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>



<asp:Content ContentPlaceHolderID="ContentBody" ID="BodyContent" runat="server">
    <script type="text/javascript">
	    $(document).ready(function() {
            var x_e = document.getElementById("Description").length;
            console.log(x_e);
            if (x_e >= 2) {
                var j = $("#Description option[value='Error']").text();
                if (!j == "") {
                    $("#Description").hide();
                    document.getElementById('Msg_Description').innerHTML = j;
                    $("#Msg_Description").hide();
                }
            } else {
                $("#Description").hide();
            }
        });
        function CargarComentario(val) {
            $('#msgAudit').val(val);
        }
    </script>
    <% var ListOptions=DocumentWorkflowController.ReadDescriptions(); %>
    <div id="Ccontenidocontenidopopup">
        <%=Html.DropDownList("Description", ListOptions, "Seleccionar",new { @class="form-control", @onchange="CargarComentario(this.value)" })%>
            <span id="Msg_Description" style='color:red;'></span>
        <%=Html.TextArea("msgAudit", "",new {rows = "4", style = "width: 80%"})%>
        <%=Html.HelpTooltip(Html.Resource("Helps,MotiveActionHelp"),200,false,"popuptooltip","texto del popup") %>
    </div>
</asp:Content>