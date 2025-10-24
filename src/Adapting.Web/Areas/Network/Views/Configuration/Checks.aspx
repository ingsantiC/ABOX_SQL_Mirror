<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.CheckBasicsModel>" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
	<title>Checks</title>
    <script type="text/javascript">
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
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <h2>Comprobando permiso de escritura en todos los repositorios:</h2><br />
    <p>Ruta de datos: <%= ConfigurationManager.AppSettings["dataPath"].IsNullOrEmpty() ? ConfigurationManager.AppSettings["UNCDataPath"] : ConfigurationManager.AppSettings["dataPath"] %></p>
    <ul>
    <% foreach (var repository in Model.RepositoryPermission) { %>
    <li>
        <%= Html.Image(repository.IsSuccess ? "~/Content/Images/approve.png" : "~/Content/Images/error.png")%><b><%= repository.RepositoryName%></b>:&nbsp;
        <%= repository.IsSuccess ? "Validación correcta" : repository.ErrorMessage %>
    </li>
    <% } %>
    </ul>
    
    <br />
    
    <h2>Comprobando si están instalados los filtros</h2>

    <ul>
    <% foreach (var info in Model.FilterInformation) { %>
    <li>
        <%= Html.Image(info.IsInstalled ? "~/Content/Images/approve.png" : "~/Content/Images/error.png")%><b>IFilter <%= info.Extension %></b>
        :&nbsp;<%= info.IsInstalled ? "Validación correcta" : "No se encuentra el filtro" %>
    </li>
    <% } %>
    </ul>

    <br />
    <%if (Model.SistemInformation != null)
             { %>
     <h2>Comprobando requerimientos del sistema</h2>
     <ul>         
        <li><%= Html.Image(Model.SistemInformation.IsCorrectFreeDiskSpace ? "~/Content/Images/approve.png" : "~/Content/Images/alert.png")%> <strong>Espacio libre en disco</strong><br/><br/>

        <div style="width: 600px;" id="progressbar"></div>
            
        </li>
                        <script type="text/javascript">
                            $(function () {
                                var isCorrectFreeDiskSpace = '<%=Model.SistemInformation.IsCorrectFreeDiskSpace%>'.toLowerCase();
                                var rawPer = '<%=Model.SistemInformation.FreeDiskSpacePercent %>';
                                var myperWithDot = rawPer.replace(',', '.');
                                var myPer = parseFloat(myperWithDot);
                                $("#progressbar").progressbar({
                                    value: myPer,
                                    width: 150
                                }).children('.ui-progressbar-value')
                                    .html(myPer.toPrecision(3) + '%')
                                    .css("display", "block");
                                if (isCorrectFreeDiskSpace=='false') {
                                    $('#progressbar > div').css({ 'background': 'orange' });
                                }

                            });
	    </script>        
        <%--<%= Html.Image(repository.IsSuccess ? "~/Content/Images/approve.png" : "~/Content/Images/error.png")%><b><%= repository.RepositoryName%></b>:&nbsp;
        <%= repository.IsSuccess ? "Validación correcta" : repository.ErrorMessage %>--%>

    </ul>

     <br />
    <%} %>
    <h2>Comprobando si existe alguna plantilla para notificaciones...</h2>
    
    <ul>
    <%if (Model.NotifyTemplateId.IsGuid())
      {
          %>
          <li><%= Html.Image("~/Content/Images/approve.png")%> Plantilla actual para notificaciones: <%= Html.ActionLink("Ir a plantilla", "Show", "Templates", new { Id = Model.NotifyTemplateId}, new { target="_blank" }) %></li>
          <li>Vista de plantilla: <br /> 
              <div id="templateHTML" style="display: inline-table;pointer-events: none"></div>
              <script type="text/javascript">
                $.post(AppConfig.baseUrl + "Core/Templates/GetTemplateContentOfLanguage/<%=Model.NotifyTemplateId%>?language=<%=Request.UserLanguages[0]%>", function (data) {
                    $("#templateHTML").html(data.replace(/{Url}/gi ,AppConfig.baseUrl.slice(0,-1)));
                });
              </script>
          </li>
          <%
      }else{%>
        <li><%= Html.Image("~/Content/Images/error.png")%> No se ha cargado ninguna plantilla para envio de notificaciones por email.</li>
      <%}%>
    </ul>
        
    <br />
    
    <h2>Previsualización de la página de error 500 (<%= Html.ActionLink("Previsualización", "TestError500", "Configuration", new { area = "Network" }, new { rel = "external" })%>)</h2>
    <br />
    <table>
    <tr>
        <td class="tcolumna1">Texto cuerpo: <%= Html.HelpTooltip("Error500BodyHelp", 0)%>
            
        </td>
        <td>
            <div class="warningtools">
            <div id="div.warning">
                
                <h1><%= Html.Resource("Core, Error500Body1") %></h1>
                             
                <p><%= Html.Resource("Core, Error500Body2_1") %> <%= Html.Mailto( Html.Resource("Core, Error500Body2_2"), @MailSettings.Current.ContactMail)%> <%= Html.Resource("Core, Error500Body2_3") %></p>

                <p><%= Html.Resource("Core, Error500Body3") %></p>

                <p><%= @Html.Resource("Core, Error500Body4")%></p>

            </div>
        </div>    
        </td>        
    </tr>
    <tr>
        <td class="tcolumna1">Imagen:
            <%= Html.HelpTooltip("Error500ImageHelp", 0)%>
        </td>
        <td>
            <% if (!string.IsNullOrEmpty(GlobalSettings.Current.Error500Image)){ %>
            <%= Html.Image(string.Format("~/Content/Images/{0}", GlobalSettings.Current.Error500Image), Html.Resource("Core, Error500")) %>
            <% } %>
        </td>
    </tr>
    </table>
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
