<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.CheckBasicsModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
	<title>Checks</title>
    <script type="text/javascript">
        if (top != self) {
            window.location.href = "https://www.google.com.co";
        }
        function sendTestMail() {
            var mailTo = $("#mailTo").val();

            if (mailTo != null && mailTo != "") {
                $.ajax({
                    type: "POST",
                    url: AppConfig.baseUrl + "Core/Configuration/SendMailTestAjax",
                    data: "mailTo=" + mailTo,
                    success: function (data) {
                        if (data.error) {
                            $("#mailTo").attr("class", "input-validation-error");
                            $("#mailSuccessImage").hide();
                            $("#mailErrorImage").show();
                            $("#mailToError").empty();
                            $("#mailToError").append(data.reason);
                            $("#mailToError").show();
                        } else {
                            $("#mailTo").attr("class", "LocalizationValue");
                            $("#mailSuccessImage").show();
                            $("#mailErrorImage").hide();
                            $("#mailToError").empty();
                            $("#mailToError").hide();
                        }
                    }
                });
            } else {
                $("#mailTo").attr("class", "input-validation-error");
                $("#mailToError").empty();
                $("#mailSuccessImage").hide();
                $("#mailErrorImage").show();
                $("#mailToError").append('Debe escribir un correo de destino');
                $("#mailToError").show();
            }
        }
    </script>
	<script type="text/javascript">

        $(document).ready(function () {
		
            $("#Ccontenido").css("margin", "0 -163px");
		
        });

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <h2>Pruebas minimas para el usuario:</h2><br />
    <ul>
    <% foreach (var checks in Model.UserChecks) { %>
    <li>
        <%= Html.Image(checks.IsSuccess ? "~/Content/Images/approve.png" : "~/Content/Images/error.png")%><b><%= checks.CheckName%></b>:&nbsp;
        <%= checks.IsSuccess ? "Validación correcta" : checks.ErrorMessage %>
    </li>
    <% } %>
    </ul>     
    <br />
    <h2>Envío de correo de pruebas:</h2><br />
    <table class="grid">
        <tr>
            <td class="tcolumna1">
                Correo destinatario:
            </td>
            <td class="tcolumna2">
                <%=Html.TextBox("mailTo", "")%>
                <%= Html.Image("~/Content/Images/approve.png", new { id="mailSuccessImage", style="display : none" })%>
                <%= Html.Image("~/Content/Images/error.png", new { id="mailErrorImage", style="display : none" })%>
                <span id ="mailToError" style="display : none" class="field-validation-error"></span>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                
            </td>
            <td class="tcolumna2">
                <%= Html.Button("checkButton", "Enviar correo de prueba", HtmlButtonType.Button, "javaScript:sendTestMail();")%>
            </td>
        </tr> 
    </table>   
</asp:Content>
