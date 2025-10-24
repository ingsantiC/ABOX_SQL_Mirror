<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.AdvancedImportValidateModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
  <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"))%>
  
    <script type="text/javascript">
        $(document).ready(function () {
            $('#init').val(1);
            if (window.history.replaceState) { // verificamos disponibilidad
                window.history.replaceState(null, null, window.location.href);
            }
            var numReload = 1;
            $("#Import").hide();
            $("#ValidateImport").hide();
            
            $("#Import").click(function () {
                var Import = AppConfig.baseUrl + "Core/DataImporter/Import?entity=document";
                location.href = Import;
            });
            $("#ValidateImport").click(function () {
                
                var NewImport = AppConfig.baseUrl + "Document/AdvancedImporter/AdvancedImport";
                location.href = NewImport;
            });
            $("#validateAdvancedImport").click(function (event) {
                if ($("#id").val() == "") {
                    $(".field-validation-error").remove();
                    $("#validateAdvancedImport").after("<span class= 'field-validation-error'> Los campos no pueden estar vacios </span>");
                    event.preventDefault();
                } else {
                    
                    $("form#form").submit();
                    $("#Import").prop('disabled', false);
                    $("#ValidateImport").prop('disabled', false);
                }
                
            });
            function AdvancedImport(data, complete, init, batchSize, IsValid, error) {
                debugger;
                if (!complete || error) {
                    $('#init').val(init);
                    $('#batchSize').val(batchSize);
                    $('#importvalid').val(IsValid);
                    var formData = new FormData(data[0]);
                    $.ajax({
                        url: AppConfig.baseUrl + 'Document/AdvancedImporterValidate/AdvancedImportValidate',
                        dataType: 'json',
                        type: 'POST',
                        data: formData,
                        timeout: 600000,
                        //async: false,
                        success: function (value) {
                            debugger;
                            numReload = 1;
                            MessageAndValidate(value.message);
                            AdvancedImport(data, value.final, value.initial, value.batchSizeValue, value.IsValid, false);

                        },
                        error: function (x, t, m) {

                            if (numReload < 5) {
                                $("#resultMessages").append("<p>(" + (new Date()).toLocaleString() + ") Error: " + x.status + " - " + x.statusText + " ,Se reiniciara la validacion dentro de 30 segundos</p>");
                                numReload++;
                                setTimeout(function () {
                                    AdvancedImport(data, false, $('#init').val(), $('#batchSize').val(), $('#importvalid').val(), false);
                                }, 30000);

                            } else {
                                if (numReload == 5) {
                                    numReload++;
                                    $("#resultMessages").append("<p>(" + (new Date()).toLocaleString() + ") Se finalizo la importación debido a un bloqueo en BD.</p>");
                                }

                                //AdvancedImport(data, true, $('#init').val(), $('#batchSize').val(), $('#importvalid').val(),true);

                            }


                        },
                        cache: false,
                        contentType: false,
                        processData: false
                    });
                } else {
                    $("#resultMessages").append("<p>(" + (new Date()).toLocaleString() + ") Fin Importacion.</p>");
                }
            }

            function MessageAndValidate(message) {
                //Guardar mensajes en input para el fichero de log de las importaciones que se almacena en abox
                $("#resultMessages").append(message);
                if ($("#totalResultMessages").val()) {
                    $("#totalResultMessages").val($("#totalResultMessages").val() + "|" + message);
                } else {
                    $("#totalResultMessages").val(message);
                }
            };
            $("form#form").submit(function (event) {
                //AdvancedImport($(this), false);
                AdvancedImport($(this), false, 1, 1, $('#importvalid').val(), false);
                event.preventDefault();
                
            });
            
        });
        
    </script>
<input type="hidden" id="clean_document_total" value="0"/>
<input type="hidden" id="clean_document_deleted" value="0"/>
<input type="hidden" id="clean_document_errors" value="0"/>
     

<%
     using (Html.BeginForm("AdvancedImportValidate", "AdvancedImporterValidate", FormMethod.Post, new { Id = "form", name = "form", enctype = "multipart/form-data" }))
     {
%>
     <%= Html.Hidden("importvalid",Model.IsImportValid ) %>
    <%= Html.Hidden("init",Model.init ) %>
     <fieldset>
     <legend ><%=Html.Resource("Core, Validacion") %></legend>
                 <table class="grid" id="grid1">
                        <tr class="ajaxFields">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, XmlFile") %>:
                        </td>
                        <td class="tcolumna2">
                            <input id="xmlFile" type="file" size="70" name="xmlFile" />
                            <%= Html.ValidationMessage("xmlFile") %>
                        </td>
                    </tr>
                     <tr>
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, ImportId") %> :
                        </td>
                        <td class="tcolumna2">
                            <input id="id" type="text" size="70" name="idImport" />
                        </td>
                    </tr>
                 </table>
                

     </fieldset>
     <%=Html.SubmitButton("validateAdvancedImport", Html.Resource("Core, ValidateImportation"))%> &nbsp;
 <% } %>  
    <ul id="resultMessages">
        <% if (Model.ResultMessages != null && Model.ResultMessages.Count > 0)
           {
               foreach (var message in Model.ResultMessages)
               { %>
                    <li><%= message %></li>
             <% }
           } %>
        </ul>
    <div>
         <input  id="Import" type="submit" value="<%= Html.Resource("Core, ImportNormal") %>"></input>
         <input  id="ValidateImport" type="submit" value="<%= Html.Resource("Core, ImportAdvanced") %>"></input>
    </div>
       
</asp:Content>



