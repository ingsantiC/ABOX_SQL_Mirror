<%@ Import Namespace="Adapting.Network.Web.Models.Dialogs"%>
<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentFormViewModel>" %>

<asp:Content ContentPlaceHolderID="ScriptSetup" ID="documentTypeScripts" runat="server">
<%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"), Url.Content("~/Content/Javascript/PopupLib.js"))%>
</asp:Content>
<asp:Content ContentPlaceHolderID="ContentBody" ID="FolderPopupBody" runat="server">
  <div id="Ccontenidocontenidopopup"> 
        <%-- Etiqueta de solicitud --%>
     <span> <%=Html.Resource("Document, SolCodValDelete") %></span>
    <br />
        <%-- Botón de "Solicitar Código" --%>
    <button id="BtnSolCod" type="button" style="display:block; margin-bottom: 15px;"><%=Html.Resource("Document, BtnSolCodValDelete")%></button>
      
        <%-- Caja de texto para el código --%>
    <%= Html.TextBox("TxtCod",null ,new { style = "display:none; margin-bottom: 15px;" ,id="TxtCod"}) %>   
        <%-- Botón de "Validar Código" --%>
    <button id="BtnValCod" type="button" style="display:none; margin-bottom: 15px;"><%=Html.Resource("Document, BtnValCodValDelete")%></button>
    <div id="timerText" style="display:none"> <%=Html.Resource("Document, OKTimeToValDelete")%></div>
      <div id="timer" style="display:none"> 15:00</div>

       

    <br /> 
      <%-- Mensaje de respuesta" --%>
    <span id="errorCodeMessagge" style="display:none" class="field-validation-error"></span>
     
   </div>

      <div style="display: none;z-index=1003; width: 100%; text-align: center;" id="ajaxLoader">
        <br />
        <img src="<%= this.ResolveUrl("~/Content/Images/ajax-loader.gif") %>" alt="loading" />

     </div>       <div style="display: none; width: 100%; text-align: center;" id="ajaxLoadertwod">
        <br />
        <img src="<%= this.ResolveUrl("~/Content/Images/ajax-loader.gif") %>" alt="loading" />

     </div>


 <script type="text/javascript">
     // Define solo UNA VEZ este objeto global
     window.MyApp = window.MyApp || {};
     MyApp.Timer = MyApp.Timer || (function () {
         var countdown = null;
         var duration = 15 * 60 * 1000; // 15 minutos en ms
         var endTime = null;

         function start() {
             stop(); // Limpia cualquier anterior

             // Guardamos la hora exacta en la que debe terminar
             endTime = Date.now() + duration;
             tick(); // Mostrar inmediatamente

             countdown = setInterval(tick, 1000);
         }

         function stop() {
             if (countdown !== null) {
                 clearInterval(countdown);
                 countdown = null;
             }
         }

         function tick() {
             var timeLeft = Math.floor((endTime - Date.now()) / 1000);

             if (timeLeft < 0) {
                 stop();
                 $('#timer').text('<%=Html.Resource("Document, TimeOutValDelete")%>');
             } else {
                 updateDisplay(timeLeft);
             }
         }

         function updateDisplay(seconds) {
             var minutes = Math.floor(seconds / 60);
             var secs = seconds % 60;
             var text = (minutes < 10 ? '0' : '') + minutes + ':' + (secs < 10 ? '0' : '') + secs;
             $('#timer').text(text);
         }

         return {
             start: start,
             stop: stop
         };
     })();

     $(document).ready(function () {
         $(function () {

             $("#ajaxLoader").ajaxStart(function () {
                 $(this).show();
                
             });
             $("#ajaxLoader").ajaxStop(function () {
                 $(this).hide();
             });
         });
         

         $("#BtnSolCod").click(function () {
                var documentCode = $('#Code').val();
                 $(this).attr('disabled', 'disabled');
                 $(this).hide()
                 $.ajax({
                     url: AppConfig.baseUrl + "Document/ValidateDelete/SolCod",
                     data: "id=" + " <%= Model.Item.Id.ToString()%>" +"&userid=" +"<%= this.ViewContext.HttpContext.User.Identity.Name.ToString()%>",
                     type: "post",
                     success: function (data) {
                         if (data == "True") {
                             $("#timer").show()
                             $("#timerText").show()
                             MyApp.Timer.start();
                             $("#errorCodeMessagge").removeClass('field-validation-error');
                             $("#errorCodeMessagge").text('<%=Html.Resource("Document, OKSolCodValDelete")%>' + documentCode);
                             $("#errorCodeMessagge").show();
                             $("#TxtCod").show();
                             $("#BtnValCod").show()
                         } else {
                             $("#errorCodeMessagge").text('<%=Html.Resource("Document, ErrorSolCodValDelete")%>' );
                             $("#errorCodeMessagge").show();
                         }
                     }, error: function (e) {
                         $("#errorCodeMessagge").text('<%=Html.Resource("Document, ErrorSolCodValDelete")%>');
                         $("#errorCodeMessagge").show();
                     }
                 })
             })
             $("#BtnValCod").click(function () {
                 var Cod = $('#TxtCod').val();
                 if (Cod == null || Cod == "") {
                     alert("Codigo es obligatorio")
                 } else {
                     var iddoc = $("#id").val()
                     if (typeof iddoc === "undefined") {
                         iddoc = $("#itemId").val()
                     }
                     if (typeof iddoc === "undefined") {
                         iddoc = $("#ids_check").val()
                     }
                     $.ajax({
                         url: AppConfig.baseUrl + "Document/ValidateDelete/ValidateCod",
                         data: "cod=" + Cod + "&id=" + iddoc,
                         type: "post",
                         success: function (data) {
                             if (data != "True") {
                                 $("#errorCodeMessagge").addClass('field-validation-error');
                                 $("#errorCodeMessagge").text('<%=Html.Resource("Document, ErrorValCodValDelete")%>');
                                 $("#errorCodeMessagge").show();
                             } else {
                                 $("#ajaxLoadertwod").show();
                                 var documentCode = $('#Code').val();
                                 $("#errorCodeMessagge").removeClass('field-validation-error');
                                 $("#errorCodeMessagge").text('<%=Html.Resource("Document, OKValCodValDelete")%>' + documentCode);
                                 $("#errorCodeMessagge").show();
                                 $("#timer").hide();
                                 $("#timerText").hide();
                                 var action = AppConfig.baseUrl+"Document/Documents/Delete/" + documentCode + "";
                                 location.href = action;
                             }
                         }
                     });
                 }
              })
         });
 </script>


   
          
           
     
</asp:Content>


