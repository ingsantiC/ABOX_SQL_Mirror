<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.ToolsViewModel>" %>
<%@ Import Namespace="Adapting.Common.Providers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<!--%= Html.Include().Scripts(new[] { "jquery-1.6.1.min.js" }).Join().Compress().Render()%-->
<script type="text/javascript">
    //$(document).ready(function () {
        
        function updateMonitor(taskId, status, result) {
            $("#monitorsBatch_" + result).html(status);
        }

        function Import(init, batchSize, indexOf, complete, entity, object, fromDate, toDate, dateFieldCreated) {
            if (!complete) {
                $('#startIndex').val(init);
                $('#maxRows').val(batchSize);
                $('#fromDate').val(fromDate);
                //var formData = new FormData(data[0]);
                //formData.append("init", init);

                if (entity.toLowerCase() == "document" || entity.toLowerCase() == "casefolder" || entity.toLowerCase() == "folder" || entity.toLowerCase() == "container") {
                    $.post("RebuildEntityWithDate", { maxRows: batchSize, startIndex: init, numberOfIndex: indexOf, from: fromDate, to: toDate, entity: entity, dateFieldCreated: dateFieldCreated },
                        function(value) {
                            if (value.final) {
                                updateMonitor("", "Finalizado Lote #" + (value.initial - 1) + " registros promedios:" + ((value.initial - 1) * value.batchSizeValue), entity);
                                object.removeClass();
                            } else {
                                updateMonitor("", "Iniciando Lote #" + value.initial + " hasta " + (value.initial * value.batchSizeValue), entity);
                                //alert("Resultado: |" + value.initial + "||" + value.batchSizeValue + "||" + value.final + "||");
                                Import(value.initial, value.batchSizeValue, value.indexOf, value.final, entity, object, value.fromDate, toDate, dateFieldCreated);
                            }
                        });

                }
                else {
                    $.post("RebuildEntity", { maxRows: batchSize, startIndex: init, numberOfIndex: indexOf, entity: entity.toLowerCase() },
                        function (value) {
                            if (value.final) {
                                updateMonitor("", "Finalizado Lote #" + (value.initial - 1) + " expedientes promedio:" + ((value.initial - 1) * value.batchSizeValue), entity);
                                object.removeClass();
                            } else {
                                updateMonitor("", "Iniciando Lote #" + value.initial + " hasta " + (value.initial * value.batchSizeValue), entity);
                                //alert("Resultado: |" + value.initial + "||" + value.batchSizeValue + "||" + value.final + "||");
                                Import(value.initial, value.batchSizeValue, value.indexOf, value.final, entity, object, fromDate, toDate);
                            }
                        });
                }
            }
        }
        
        $(function () {

            $("a[id^=startBatch_]").click(function (e) {

                e.preventDefault();

                if ($(this).hasClass('disabled')) {
                    alert("Ya hay una reindexación en proceso en otro hilo, espere a que termine");
                    return false;
                }

                $(this).addClass('disabled');

                var targetLink = $(this);

                var entity = $(this).attr("id").replace(/^startBatch_/, "");

                var maxRows = $("#maxRows").val();

                var startIndex = $("#startIndex").val();
                
                var numberOfIndex = $("#numberOfIndex").val();

                var fromDate = $("#fromDate").val();

                var toDate = $("#toDate").val();

                var dateFieldCreated = $("#dateFieldCreated").is(":checked");

                if (entity.toLowerCase() != "document" && entity.toLowerCase() != "casefolder" && entity.toLowerCase() != "folder" && entity.toLowerCase() != "container") {
                    $.post("RebuildIndexesEntityBatch", { entidad: entity, maxRows: maxRows, startIndex: startIndex, numberOfIndex: numberOfIndex, id: "form", name: "form" }, function (taskId) {

                        // Inicializa el progreso
                        updateMonitor(taskId, "Indexación en progreso", entity);

                        // Actualiza el progreso periodicamente
                        var intervalId = setInterval(function () {

                            $.getJSON("Progress", { entidad: entity }, function (progress) {
                                $.each(progress, function (index, value) {
                                    if (value.error == "true" || value.error == "True" || value.error == true) {

                                        updateMonitor(taskId, "Error en lote " + value.currentNumBatch + " de " + value.totalNumBatch + " (" + value.percentage + "%). Mensaje: " + value.messageError, entity);
                                        targetLink.removeClass();
                                        clearInterval(intervalId);

                                    } else {

                                        if (value.totalNumBatch == 0) {

                                            if (value.hasTotal == true) {
                                                updateMonitor(taskId, "No hay lotes a procesar", entity);
                                                targetLink.removeClass();
                                                clearInterval(intervalId);
                                            } else {
                                                updateMonitor(taskId, "Calculando número de items a reindexar", entity);
                                            }

                                        } else {

                                            if (value.isOver == true) {
                                                if (value.percentage == 100) {
                                                    value.currentNumBatch = value.currentNumBatch - 1;
                                                }
                                                updateMonitor(taskId, "Reindexación completa. Lote " + (value.currentNumBatch) + " de " + value.totalNumBatch + " (" + value.percentage + "%)" + "- Tiempo de indexado último lote: " + value.elapsedTimeInLastBatch + " - Total indexación: " + value.elapsedTotalTime, entity);
                                                targetLink.removeClass();
                                                clearInterval(intervalId);

                                            } else {
                                                updateMonitor(taskId, "Lote " + value.currentNumBatch + " de " + value.totalNumBatch + " (" + value.percentage + "%)" + "- Tiempo de indexado último lote: " + value.elapsedTimeInLastBatch + " - Total indexación: " + value.elapsedTotalTime, entity);
                                            }
                                        }
                                    }
                                });

                            });

                        }, 10000);
                    });
                } else {
                    updateMonitor("", "Iniciando indexación...", entity);
                    if ($("#importOption").val().length > 0) {
                        // Importacion por lotes
                        Import(startIndex, maxRows, numberOfIndex, false, entity, $(this), null, null, dateFieldCreated);
                    } else {
                        //Importacion por fecha
                        Import(startIndex, maxRows, numberOfIndex, false, entity, $(this), fromDate, toDate, dateFieldCreated);
                    }
                    /*$.post("RebuildDocuments", { maxRows: 1, startIndex: 2, id: "form", name: "form" },
                    function (value) {
                        alert("Resultado: |" + value.initial + "||" + value.batchSizeValue + "||" + value.final + "||");
                        //Import(value.initial, value.batchSizeValue, value.final);
                    });*/
                }
                return false;
            });

        });
    //});

    function StartIndexation() {
        if (confirm("Va a reindexar todas las entidades, ¿está seguro?")) {
            $("#form").submit();
        }
    }

        $(document).ready(function() {
            $("#batchImport").hide();
            $("#importOption").change(function () {
                var value = this.value;
                if (value.length > 0) {
                    $("#batchImport").show();
                    $("#dateImport").hide();
                } else {
                    $("#dateImport").show();
                    $("#batchImport").hide();
                }
            });
        });

</script>

 <% if (Model.EntitiesTypes != null)
   {%>         
    Indexar por: <%=Html.DropDownList("importOption",new SelectList( new[] { "Lotes" }), "Fecha Creación/Modificación") %>
    <div id="batchImport">
        <%= Html.Resource("Core, ElementsByBatch") %>: <%=Html.TextBox("maxRows", 200) %>
        Empezar desde el lote: <%=Html.TextBox("startIndex", 2)%>
        <%=Html.ValidationMessage("startIndex")%>
        Cantidad de lotes: <%=Html.TextBox("numberOfIndex", 0)%>
        <%=Html.ValidationMessage("numberOfIndex")%>
    </div>
    <div id="dateImport">
        Fecha: <%=Html.DateTimePicker("fromDate", new DateTime(DateTime.Now.ToLocalTime().Year,DateTime.Now.ToLocalTime().Month,DateTime.Now.ToLocalTime().Day,0,0,0))%>
        hasta: <%=Html.DateTimePicker("toDate", new DateTime(DateTime.Now.ToLocalTime().Year,DateTime.Now.ToLocalTime().Month,DateTime.Now.ToLocalTime().Day,DateTime.Now.ToLocalTime().Hour,0,0))%>
        Fecha de creación?<%=Html.HelpTooltip("RebuildIndexesDateCriteria")%>: <%=Html.CheckBox("dateFieldCreated",true) %>
    </div>
        
       <%foreach (var entityType in Model.EntitiesTypes)
       {%>
<div>
   
  
  <a href="#" id="startBatch_<%=entityType.Name%>">Reindexar Lotes <%=entityType.Name%> &hellip;</a>

  <span id="monitorsBatch_<%=entityType.Name%>"></span>
</div>
<%
       }
   }%>

<div id="monitors"></div>

    <%using (Html.BeginForm("RebuildIndexes","Tools",new {},FormMethod.Post, new {id="form", name="form"} ))
       {%>
           <br/>
            
           <p>El proceso de reindexación es un proceso costoso según la cantidad de contenidos a indexar, el proceso puede tardar varias horas.</p>
           
           <%=Html.Button("confirmRebuildIndexes", "Reindexar todo", HtmlButtonType.Button, "StartIndexation()") %>
            
            <br/><br/>
            <p>En el servidor ("<%= FileRepositoryRegistry.GetFullRepositoryPath("Data")%>Temp") se pueden encontrar los logs de la indexación por lotes para cada uno de los hilos en ejecución</p>

       <%} %>  
        
</asp:Content>


