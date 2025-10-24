<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ImportCsvModel>" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">
   <script type="text/javascript">

       $(document).ready(function () {

           function Import(init, batchSize, data, complete, numLineas) {
               if (!complete) {
                   $('#init').val(init);
                   $('#batchSize').val(batchSize);
                   $('#numLineas').val(numLineas);
                   var formData = new FormData(data[0]);
                   //formData.append("init", init);

                   $.ajax({
                       url: AppConfig.baseUrl + 'Archivo/Containers/ImportMovements',
                       dataType: 'json',
                       type: 'POST',
                       data: formData,
                       async: false,
                       success: function (value) {
                           Import(value.initial, value.batchSizeValue, data, value.final, value.numLineas);
                       },
                       cache: false,
                       contentType: false,
                       processData: false
                   });
               }
           }

           $("#validateImport").click(function (event) {
               //event.preventDefault();
               $('#validateImport').val('Validando...');
               $('#validateImport').prop('disabled', true);
               $('#resultMessages').html("");
               $('#isTest').val('true');
               $("form#form").submit();
               //return false;
           });

           $("#import").click(function (event) {
               //event.preventDefault();
               $('#import').val('Importando...');
               $('#import').prop('disabled', true);
               $('#resultMessages').html("");
               $('#isTest').val('false');
               $("form#form").submit();
               //return false;
           });

           $("form#form").submit(function () {
               Import($('#init').val(), $('#batchSize').val(), $(this), false, 0);
               return false;
           });

       });

       $(function () {
           var proxy = $.connection.hubSerializer;

           proxy.client.receiveNotification = function (message, last, test) {
               if (!$('#import').is(':disabled') || !$('#validateImport').is(':disabled')) {
                   $('#import').prop('disabled', true);
                   $('#validateImport').prop('disabled', true);

                   if (test) {
                       $('#validateImport').val('Validando...');
                   } else {
                       $('#import').val('Importando...');
                   }
               }

               $("#resultMessages").append(message);

               if (last) {
                   $('#validateImport').prop('disabled', false);
                   $('#validateImport').val('Validar Importación');
                   $('#import').prop('disabled', false);
                   $('#import').val('Importar');
               }
           };

           $.connection.hub.start();
       });
   </script>
</asp:Content>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
       <%
        using (Html.BeginForm("ImportMovements", "Containers", FormMethod.Post, new { Id = "form", name = "form", enctype = "multipart/form-data" }))
        {
            
    %>
    <%=Html.Hidden("numLineas", 0) %>
    <%=Html.Hidden("selected") %>
    <%=Html.Hidden("isTest", "false") %>
    <div>
     <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <table id="filterTable" class="grid">
                <tbody>
                    <tr>
                        <td class="tcolumna1">
                            <%=Html.Resource("Archivo, CsvFile")%>:
                        </td>
                        <td class="tcolumna2">
                            <input id="csvFile" type="file" size="70" name="csvFile" />
                            <%=Html.ValidationMessage("csvFile")%>
                        </td>
                    </tr>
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
                </tbody>
            </table>
             <%=Html.SubmitButton("validateImport", Html.Resource("Core, ValidateImportation"))%> &nbsp;
            <%= Html.SubmitButton("import", Html.Resource("Core, Import")) %>  
          </fieldset>
        </div>        
    </div>
    <%} %>

     <br /><br />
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

