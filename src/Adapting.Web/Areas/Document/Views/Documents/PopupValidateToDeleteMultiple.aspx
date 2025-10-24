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
      <button id="BtnValCod" type="button" style="display:none; margin-bottom: 15px;"><%=Html.Resource("Document, BtnValCodValDelete")%></button>
     <div id="timerText" style="display:none"> <%=Html.Resource("Document, OKTimeToValDelete")%></div>
      <div id="timer" style="display:none"> </div>

        <%-- Botón de "Validar Código" --%>

    <br /> 
      <%-- Mensaje de respuesta" --%>
    <span id="errorCodeMessagge" style="display:none" class="field-validation-error"></span>
     
      

     <%-- <%= Html.Label("Se solicita el codigo para eliminar el documento ",new {style= "font-weight:bold;" })%> <br />
      <button id="BtnSolCod"  type="button">Solicitar Codigo</button> <br /><br />
      <%= Html.TextBox("TxtCod")%>
      <button id="BtnValCod"  type="button">Validar Codigo</button>--%>
     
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
      

         


         

         function GetSelectedItems() {
             var codigosSeleccionados = [];
             $('#Doc-grid tr').each(function () {
                 var checkbox = $(this).find('input[type=checkbox]');

                 if (checkbox.length && checkbox.prop('checked')) {
                     var codigo = $(this).find('#code').text().trim();
                     if (codigo != "") {
                         codigosSeleccionados.push(codigo);
                     }

                 }


             });
             return codigosSeleccionados
         }

             $("#BtnSolCod").click(function () {
                 $(this).hide()
                 var userId = '<%= this.ViewContext.HttpContext.User.Identity.Name.ToString() %>';
                 var ItemSelect = GetSelectedItems();                 
                 $.ajax({
                     type: 'POST',
                     url: AppConfig.baseUrl + "Document/ValidateDelete/SolCod",
                     data: {
                     id: 'Multiple',
                     userid: userId,
                     codigos: ItemSelect // se envía como codigos=ABC123&codigos=DEF456
                     },
                     traditional: true,  
                     success: function (data) {
                         if (data == "True") {
                             $("#timer").show()
                             $("#timerText").show()                             
                             MyApp.Timer.start();
                             $("#errorCodeMessagge").removeClass('field-validation-error');
                             $("#errorCodeMessagge").text('<%=Html.Resource("Document, OKSolCodValDelete")%>' + ItemSelect );
                             $("#errorCodeMessagge").show();
                             $("#TxtCod").show();
                             $("#BtnValCod").show()
                         } else {
                             $("#errorCodeMessagge").text('<%=Html.Resource("Document, ErrorSolCodValDelete")%>' );
                             $("#errorCodeMessagge").show();
                         }
                     }, error: function (e) {
                         $("#errorCodeMessagge").text('<%=Html.Resource("Document, ErrorSolCodValDelete")%>' );
                         $("#errorCodeMessagge").show();
                     }
                 })
             })
             $("#BtnValCod").click(function () {
                 var Cod = $('#TxtCod').val();
                 if (Cod == null || Cod == "") {
                     alert("Codigo es obligatorio")
                 } else {
                     var ItemSelect = GetSelectedItems();
                     $.ajax({
                         url: AppConfig.baseUrl + "Document/ValidateDelete/ValidateCodMultiple",
                         data: {
                             cod:Cod,
                             codigos: ItemSelect // se envía como codigos=ABC123&codigos=DEF456
                         },                        
                         type: "post",
                         traditional: true,
                         success: function (data) {
                             if (data != "True") {
                                 $("#errorCodeMessagge").addClass('field-validation-error');
                                 $("#errorCodeMessagge").text('<%=Html.Resource("Document, ErrorValCodValDelete")%>');
                                 $("#errorCodeMessagge").show();
                             } else {
                                 $("#ajaxLoadertwod").show();
                                 var action = AppConfig.baseUrl +"Document/Documents/MultipleDelete";
                                 $("#errorCodeMessagge").removeClass('field-validation-error');
                                 var ItemSelect = GetSelectedItems();
                                 $("#errorCodeMessagge").text('<%=Html.Resource("Document, OKValCodValDelete")%>:' + ItemSelect);
                                 $("#errorCodeMessagge").show();
                                
                                 $("#timer").hide();
                                 $("#timerText").hide();
                                 SubmitFormAction(action);
                                 
                              
                             }
                         }
                     });
                 }
              })
         });
     function SubmitFormAction(action) {
         $('#form').attr("action", action);
         $('#form').submit();
         
     }
 </script>


       
          
           
     <div style="display: none; width: 100%; text-align: center;" id="ajaxLoader">
        <br />
        <img src="<%= this.ResolveUrl("~/Content/Images/ajax-loader.gif") %>" alt="loading" />

     </div>
       <div style="display: none; width: 100%; text-align: center;" id="ajaxLoadertwod">
        <br />
        <img src="<%= this.ResolveUrl("~/Content/Images/ajax-loader.gif") %>" alt="loading" />

     </div>

</asp:Content>


