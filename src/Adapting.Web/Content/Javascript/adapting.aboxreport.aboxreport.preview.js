function changeExportableValueToAll(url, urlForElement) {

    var isFiltering = ($("#searchInput").val() != null && $("#searchInput").val() != "") || ($("#showEmptyCols").is(":visible") && !$("#showEmptyCols").prop('checked'));

    if (!isFiltering) {

        var value = $('#exportableAll').val();

        if (value == "true") {
            $('#exportableAll').val("false");
        } else {
            $('#exportableAll').val("true");
        }

        $("#exportableAll").attr("onClick", "changeExportableValueToAll('" + url + "', '" + urlForElement + "')");

        var obj = $('input:checkbox');

        jQuery.each(obj, function(i, val) {

            var split = val.id.split("_");

            if (split[0] == "exportable") {


                if (value == "true") {
                    $('#exportable_' + split[1]).removeAttr('checked');
                    $('#exportable_' + split[1]).val("false");
                    $('#exportable_' + split[1]).attr("onClick", "changeExportableValue('" + split[1] + "', 'false', '" + urlForElement + "')");
                } else {
                    $('#exportable_' + split[1]).attr('checked', 'checked');
                    $('#exportable_' + split[1]).val("true");
                    $('#exportable_' + split[1]).attr("onClick", "changeExportableValue('" + split[1] + "', 'true', '" + urlForElement + "')");
                }
            }
        });

        $.ajax({
            type: "POST",
            url: url,
            data: "{value: '" + $('#exportableAll').val() + "', reportCode: '" + $('#reportCode').val() + "' }",
            contentType: "application/json; charset=utf-8",
            dataType: "json",

            success: function(response) {
                calculateSelected();
            }
        });
    } else {
        var checked = $('#exportableAll').prop('checked');;

        if (checked) {
            $('#exportableAll').prop('checked', false);
        } else {
            $('#exportableAll').prop('checked', true);
        }
        $("table[isDataBody='true'] > tbody > tr").find("td > input[name='exportable_checks']:visible").click();

        calculateSelected();
    }
}

function changeExportableValue(id, value, url) {

    var element = $('#exportable_' + id);    

    if (value.toLowerCase() == "false") {
        value = "true";
        $('#exportable_' + id).val(value);
        $("#exportable_" + id).attr("onClick", "changeExportableValue('" + id + "', '" + value + "', '" + url + "')");
    }      
    else {
        value = "false";
        $("#exportable_" + id).val(value);
        $("#exportable_" + id).attr("onClick", "changeExportableValue('" + id + "', '" + value + "', '" + url + "')");
    }

    $.ajax({

        type: "POST",
        url: url,
        data: "{id: '" + id + "', value: '" + value + "', reportCode: '" + $('#reportCode').val() + "' }",
        contentType: "application/json; charset=utf-8",
        dataType: "json",

        success: function (response) {
            calculateSelected();
        }
    });
}

function changeExportableValueForGroupToAll(url, urlForElement, numberOfGroup) {

    var value = $('#' + numberOfGroup + '-exportableAll').val();

    if (value == "true") {
        $('#' + numberOfGroup + '-exportableAll').val("false");
    }
    else {
        $('#' + numberOfGroup + '-exportableAll').val("true");
    }

    $('#' + numberOfGroup + '-exportableAll').attr("onClick", "changeExportableValueForGroupToAll('" + url + "', '" + urlForElement + "', '" + numberOfGroup + "')");

    var obj = $('input:checkbox');

    var group = numberOfGroup + "-exportable";

    jQuery.each(obj, function (i, val) {

        var split = val.id.split("_");

        if (split[0] == group) {

            if (value == "true") {
                $('#' + numberOfGroup + '-exportable_' + split[1]).removeAttr('checked');
                $('#' + numberOfGroup + '-exportable_' + split[1]).val("false");
                $('#' + numberOfGroup + '-exportable_' + split[1]).attr("onClick", "changeExportableValueForGroup('" + split[1] + "', 'false', '" + urlForElement + "', '" + numberOfGroup + "')");
            }
            else {
                $('#' + numberOfGroup + '-exportable_' + split[1]).attr('checked', 'checked');
                $('#' + numberOfGroup + '-exportable_' + split[1]).val("true");
                $('#' + numberOfGroup + '-exportable_' + split[1]).attr("onClick", "changeExportableValueForGroup('" + split[1] + "', 'true', '" + urlForElement + "', '" + numberOfGroup + "')");
            }
        }
    });

    $.ajax({

        type: "POST",
        url: url,
        data: "{numberOfGroup: '" + numberOfGroup + "', value: '" + $('#' + numberOfGroup + '-exportableAll').val() + "', reportCode: '" + $('#reportCode').val() + "' }",
        contentType: "application/json; charset=utf-8",
        dataType: "json",

        success: function (response) {

        }
    });
}

function changeExportableValueForGroup(id, value, url, numberOfGroup) {

    var element = $('#' + numberOfGroup + '-exportable_' + id);

    if (value.toLowerCase() == "false") {
        value = "true";
        $('#' + numberOfGroup + '-exportable_' + id).val(value);
        $('#' + numberOfGroup + '-exportable_' + id).attr("onClick", "changeExportableValueForGroup('" + id + "', '" + value + "', '" + url + "', '" + numberOfGroup + "')");
    }
    else {
        value = "false";
        $('#' + numberOfGroup + '-exportable_' + id).val(value);
        $('#' + numberOfGroup + '-exportable_' + id).attr("onClick", "changeExportableValueForGroup('" + id + "', '" + value + "', '" + url + "', '" + numberOfGroup + "')");
    }

    $.ajax({

        type: "POST",
        url: url,
        data: "{id: '" + id + "', value: '" + value + "', reportCode: '" + $('#reportCode').val() + "' }",
        contentType: "application/json; charset=utf-8",
        dataType: "json",

        success: function (response) {

        }
    });
}

function saveReportAsDocumentMessage(url, message, exportType) {

    $("#message").remove();

    var response = confirm(message);

    if (response) {

        $.ajax({

            type: "POST",
            url: url,
            data: "{type: '" + exportType + "', reportCode: '" + $('#reportCode').val() + "' }",
            contentType: "application/json; charset=utf-8",
            dataType: "json",

            success: function (response) {

                //$("#message").remove();
                
                if (response.match(/^Error/)) {
                    $("#Cencabezadocontenido").append("<div id='message' class='error Cmessage' style=''>" +
                                                response +
                                                "</div>");
                }
                else {
                    if (response != false) {
                        $("#Cencabezadocontenido").append("<div id='message' class='success Cmessage' style=''>" +
                                                    "Puede consultar el documento " +
                                                    "<a href='" + response + "'>Aquí</a>" +
                                                    "</div>");
                        if (!confirm('¿Desea generar un nuevo informe a partir de los resultados actuales?')) {
                            var urlJson = AppConfig.baseUrl + "AboxReport/AboxReports/DeleteReportFromMemoryJson";
                            $.ajax({
                                type: "POST",
                                url: urlJson,
                                data: "{ reportCode: '" + $('#reportCode').val() + "'}",
                                contentType: "application/json; charset=utf-8",
                                dataType: "json",
                                success: function (aux) {
                                    if (aux) {
                                        window.location.replace(AppConfig.baseUrl);
                                    } else {
                                        alert("Usuario fuera de session");
                                    }
                                }
                            });
                        }
                    }
                    else {
                        alert("No tiene contenidos seleccionados");
                    }
                }

            }
        });
    }
}

function validateExportation(validationUrl, url, exportType) {
    
            if ($('#allowSelection').val() == "False") {
                $.fileDownload(AppConfig.baseUrl + "AboxReport/AboxReports/ExportReport", { httpMethod: "GET", data: { exportType: exportType, reportCode: $('#reportCode').val() } });
                return;
            }
            
            $.ajax({
                type: "POST",
                url: validationUrl,
                data: "{ reportCode: '" + $('#reportCode').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function(response) {

                    if (response == false) {
                        alert("No tiene contenidos seleccionados");
                    } else {
                        $.fileDownload(AppConfig.baseUrl + "AboxReport/AboxReports/ExportReport",
                            {
                            httpMethod: "POST",
                            data: { exportType: exportType, reportCode: $('#reportCode').val() },
                            successCallback: function (fileResponse) {
                                if (!confirm('¿Desea generar un nuevo informe a partir de los resultados actuales?')) {
                                    var urlJson = AppConfig.baseUrl + "AboxReport/AboxReports/DeleteReportFromMemoryJson";
                                    $.ajax({
                                        type: "POST",
                                        url: urlJson,
                                        data: "{ reportCode: '" + $('#reportCode').val() + "'}",
                                        contentType: "application/json; charset=utf-8",
                                        dataType: "json",
                                        success: function (aux) {
                                            if (aux) {
                                                window.location.replace(AppConfig.baseUrl);
                                            } else {
                                                alert("Usuario fuera de session");
                                            }
                                        }
                                    });
                                }
                            },
                            failCallback: function (fileResponse) {
                                alert("Error al descargar");
                            }
                        });
                           
                    }
                }
            });
    
}

function selectAll(url, urlForElement, amountOfGroup) {

    var value = $('#exportableCheckSelectAll').val();    

    for (var i = 0; i < amountOfGroup; i++) {      
        
        if (value == "true") {
            $('#' + i + '-exportableAll').removeAttr('checked');            
            $('#' + i + '-exportableAll').val("false");
        }
        else {
            $('#' + i + '-exportableAll').attr('checked', 'checked');        
            $('#' + i + '-exportableAll').val("true");
        }

        $('#' + i + '-exportableAll').attr("onClick", "changeExportableValueForGroupToAll('" + url + "', '" + urlForElement + "', '" + i + "')");

        var obj = $('input:checkbox');

        var group = i + "-exportable";

        jQuery.each(obj, function (j, val) {

            var split = val.id.split("_");

            if (split[0] == group) {

                if (value == "true") {
                    $('#' + i + '-exportable_' + split[1]).removeAttr('checked');
                    $('#' + i + '-exportable_' + split[1]).val("false");
                    $('#' + i + '-exportable_' + split[1]).attr("onClick", "changeExportableValueForGroup('" + split[1] + "', 'false', '" + urlForElement + "', '" + i + "')");
                }
                else {
                    $('#' + i + '-exportable_' + split[1]).attr('checked', 'checked');
                    $('#' + i + '-exportable_' + split[1]).val("true");
                    $('#' + i + '-exportable_' + split[1]).attr("onClick", "changeExportableValueForGroup('" + split[1] + "', 'true', '" + urlForElement + "', '" + i + "')");
                }
            }
        });

        $.ajax({

            type: "POST",
            url: url,
            data: "{numberOfGroup: '" + i + "', value: '" + $('#' + i + '-exportableAll').val() + "', reportCode: '" + $('#reportCode').val() + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",

            success: function (response) {

            }
        });
    }

    if (value == "true") {
        $('#exportableCheckSelectAll').val("false");
    }
    else {
        $('#exportableCheckSelectAll').val("true");
    }
}

function calculateSelected() {
    var contentSelected = $("input[name='exportable_checks'][value='true']:not([id='exportableAll'])").length;
    switch (contentSelected) {
        case 0:
            $("#contentsSelected").text("No se han seleccionado contenidos.");
            break;
        case 1:
            $("#contentsSelected").text(" " + contentSelected + " Contenido seleccionado.");
            break;
        default:
            $("#contentsSelected").text(" " + contentSelected + " Contenidos seleccionados.");
            break;
    }
}