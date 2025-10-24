<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.SendMailTestModel>" %>

<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <title>Checks</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <p>
        Página para la comprobación del envío de correos:</p>
    <br />
    <%
        using (Html.BeginForm("SendMailTest", "Configuration", new { area = "Network" }, FormMethod.Post))
        {
    %>
    <table class="grid">
        <tr>
            <td class="tcolumna1">
                Servidor de correo:
            </td>
            <td class="tcolumna2">
                <%=Html.TextBox("mailServer", string.IsNullOrEmpty(Model.MailServer) ? MailSettings.Current.Server : Model.MailServer)%>
            </td>
        </tr>
         <tr>
            <td class="tcolumna1">
                Puerto:
            </td>
            <td class="tcolumna2">
                <%=Html.TextBox("port", Model.Port)%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                Seguridad SSL:
            </td>
            <td class="tcolumna2">
                <%=Html.CheckBox("IsEnableSsl", Model.EnableSslHasValue)%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                Usuario:
            </td>
            <td class="tcolumna2">
                <%=Html.TextBox("mailUser", string.IsNullOrEmpty(Model.MailUser) ? MailSettings.Current.UserName : Model.MailUser)%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                Contraseña:
            </td>
            <td class="tcolumna2">
                <%=Html.Password("mailPassword", string.IsNullOrEmpty(Model.MailPassword) ? MailSettings.Current.Password : Model.MailPassword)%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                Correo emisor:
            </td>
            <td class="tcolumna2">
                <%=Html.TextBox("mailFrom", string.IsNullOrEmpty(Model.MailFrom) ? MailSettings.Current.MailingMail : Model.MailFrom)%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                Correo destinatario:
            </td>
            <td class="tcolumna2">
                <%=Html.TextBox("mailTo", Model.MailTo)%>
            </td>
        </tr>
    </table>
    <br />
    <%= Html.SubmitButton("SubmitButton", "Enviar correo de prueba")%>
    <%}%>
</asp:Content>
