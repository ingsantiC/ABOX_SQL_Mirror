<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ServiceFormViewModel>" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">
   <script type="text/javascript">

       $(document).ready(function () {
           
           function ReturnContainers(init, batchSize, data, complete) {
                if (!complete) {
                    $('#init').val(init);
                    $('#batchSize').val(batchSize);
                    var formData = new FormData(data[0]);
                    //formData.append("init", init);
                   
                    $.ajax({
                        url: AppConfig.baseUrl + 'Archivo/Services/MassiveReturnContainers',
                        dataType: 'json',
                        type: 'POST',
                        data: formData,
                        timeout: 300000,
                        //async: false,
                        success: function (value) {
                            ReturnContainers(value.initial, value.batchSizeValue, data, value.final);
                        },
                        error: function () {
                            alert("Error");
                        },
                        cache: false,
                        contentType: false,
                        processData: false
                    });
                }
            }
           $("form#form").submit(function () {
               ReturnContainers($('#init').val(), $('#batchSize').val(), $(this), false);
               return false;
            });

        });

       $(function () {
           var proxy = $.connection.hubSerializer;

           proxy.client.receiveNotification = function (message, last) {
              
               $("#resultMessages").append(message);

               if (last) {
                   $('#returnContainers').prop('disabled', false);
                   $('#returnContainers').val('Devolver');
               }
           };

           $.connection.hub.start();
       });
    </script>
</asp:Content>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
       <%
           using (Html.BeginForm("MassiveReturnContainers", "Services", FormMethod.Post, new { Id = "form", name = "form", enctype = "multipart/form-data" }))
        {
            
    %>
    <div>
   
     <div id="Filtros">
    <fieldset id="Fieldset1">
    
     <strong>Tener en cuenta:</strong>
    <ul>
    <li>Se reciben solo códigos de contenedores.</li>
    <li>Un contenedor por línea.</li>
    <li>Si se ingresa el código de una caja, se asumirá que está completa y por tanto todos sus hijos serán marcados como devueltos. </li>
    </ul>
        
     </fieldset>
        <fieldset id="Filtroscampos1">
            <table id="filterTable" class="grid">
                <tbody>
                     <tr>
                    <td class="tcolumna1">
                            <%= Html.Resource("Core, StartsWith") %>:
                        </td>
                        <td class="tcolumna2">
                            <input id="init" type="number" size="5" name="init" value="1" />
                        </td>
                    </tr>
                    <tr>
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, ElementsByBatch") %>:
                        </td>
                        <td class="tcolumna2">
                            <input id="batchSize" type="number" size="5" name="batchSize" value="5" />
                        </td>
                    </tr>
                    <tr>
                        <td class="tcolumna1">
                            <%=Html.Resource("Archivo , Codes")%>:
                        </td>
                        <td class="tcolumna2">
                            <%=Html.TextArea("codigos", Model.ContainersCode, new{cols=60, rows = 20})%>
                        </td>
                    </tr>
                </tbody>
            </table>
            <%=Html.SubmitButton("returnContainers", Html.Resource("Archivo, Return"), new Dictionary<string, object>() { { "onclick", "$('#returnContainers').val('Devolviendo...');$('#returnContainers').prop('disabled', true);" } })%> 
            
          </fieldset>
        </div>        
    </div>
    <%} %>

        
   <ul id="resultMessages">
        <% if (Model.ResultMessages != null && Model.ResultMessages.Count > 0)
           {
               foreach (var message in Model.ResultMessages)
               { %>
            <li><%= message %></li>
             <% }
           } %>
        </ul>

</asp:Content>