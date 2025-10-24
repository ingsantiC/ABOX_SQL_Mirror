var formDataSave = null;

function CanInport() {
    debugger
    var result = false;

    $.ajax({
        url: AppConfig.baseUrl + 'Document/TrdVersions/CanImport',
        dataType: 'json',
        type: 'POST',
        data: { versionId: $("#id").val() },
        timeout: 300000,
        async: false,
        success: function (value) {
            if (value) {
                result = value.status;
            }
            else {
                result = false;
            }
        },
        error: function (error) {
            console.log(error);
            result = false;
        }
    });

    return result;
}

$(document).ready(function () {
    $('#trdversion__import').hide();
    loadTree();

    function loadTree() {
        let value = $("#id").val();

        $(".trdversion__tree")
            .load(AppConfig.baseUrl + 'Document/TrdVersions/ShowTrdTree?selectTrdversion=' + value, function () { });
    }

    var numReload = 1;
    $('#init').val(1);
    $('#batchSize').val(1);

    function Import(init, batchSize, data, complete) {
        if (!complete) {

            $('#init').val(init);
            $('#batchSize').val(batchSize);

            let formData = new FormData(data[0]);

            if (formDataSave === null) {
                formDataSave = formData;
            }
            
            $.ajax({
                url: AppConfig.baseUrl + 'Document/TrdVersions/Import',
                dataType: 'json',
                type: 'POST',
                data: formData,
                timeout: 300000,
                //async: false,
                success: function (value) {
                    numReload = 1;
                    ShowResultMessage(value.message, value.final, $('#isTest').val());
                    if (value.state) {
                        Import(value.initial, value.batchSizeValue, data, value.final);
                    }
                    else {
                        $('#init').val(1);
                        $('#batchSize').val(1);
                        $('#trdversion__import').removeAttr('disabled');
                       // $('#trdversion__delete').removeAttr('disabled');
                        $('#trdversion__viewtree').removeAttr('disabled');
                    }
                },
                error: function (x, t, m) {
                    if (numReload < 120) {
                        $("#trdverison__resultMessages").append(" " + (new Date()).toLocaleString() + "Recarga #" + numReload + "(" + m + ")</p > ");
                        numReload++;
                        if (numReload > 15) {
                            setTimeout(function () { Import(init, batchSize, data, false); }, 300000);
                        } else {
                            Import(init, batchSize, data, false);
                        }
                    } else {
                        $("#trdverison__resultMessages").append("<p>" + (new Date()).toLocaleString() + "Fin Recarga #" + numReload + "</p>");
                    }
                    $('#trdversion__import').html("importar")
                    //$('#trdversion__delete').removeAttr('disabled');
                   // $('#trdversion__delete').show();
                },
                cache: false,
                contentType: false,
                processData: false
            });
        }
        else {

            var canImport = CanInport();

            $(".download_trd").show();
            $(".import_trd").hide();

            $('#trdversion__import').hide();
            $('#delete_inputTrd').hide();
           // $('#trdversion__delete').removeAttr('disabled');
            //$('#trdversion__delete').show();
            $('#trdversion__viewtree').removeAttr('disabled');
            $('#trdversion__viewtree').show();
            $('#trdversion__rebuildtree').show();

            $('#init').val(1);
            $('#batchSize').val(1);

            return false;
        }
    }


    function Validate(init, batchSize, data, complete) {
        if (!complete) {

            $('#init').val(init);
            $('#batchSize').val(batchSize);

            let formData = new FormData(data[0]);

            if (formDataSave === null) {
                formDataSave = formData;
            }

            $.ajax({
                url: AppConfig.baseUrl + 'Document/TrdVersions/Validate',
                dataType: 'json',
                type: 'POST',
                data: formData,
                timeout: 300000,
                //async: false,
                success: function (value) {
                    debugger
                    numReload = 1;
                    ShowResultMessage(value.message, value.final, $('#isTest').val());
                    if (value.state) {
                        Validate(value.initial, value.batchSizeValue, data, value.final);
                    }
                    else {
                        $('#init').val(1);
                        $('#batchSize').val(1);
                        $('#trdversion__validate').removeAttr('disabled');
                        $('#trdversion__validate').html('Validar');
                        $('#xmlFile').css('pointer-events', '').css('opacity', '');
                    }
                },
                error: function (x, t, m) {
                    if (numReload < 120) {
                        $("#trdverison__resultMessages").append(" " + (new Date()).toLocaleString() + "Recarga #" + numReload + "(" + m + ")</p > ");
                        numReload++;
                        if (numReload > 15) {
                            setTimeout(function () { Import(init, batchSize, data, false); }, 300000);
                        } else {
                            Import(init, batchSize, data, false);
                        }
                    } else {
                        $("#trdverison__resultMessages").append("<p>" + (new Date()).toLocaleString() + "Fin Recarga #" + numReload + "</p>");
                    }
                    $('#trdversion__validate').html("validar")
                    //$('#trdversion__delete').removeAttr('disabled');
                    // $('#trdversion__delete').show();
                },
                cache: false,
                contentType: false,
                processData: false
            });
        }
        else {
            $(".download_trd").show();
            $(".import_trd").hide();

            $('#trdversion__validate').hide();
            $('#trdversion__import').show();
            $('#delete_inputTrd').hide();

            $('#init').val(1);
            $('#batchSize').val(1);

            return false;
        }
    }

    $("#trdversion__import").click(function (event) {
        //event.preventDefault();
        var canImport = CanInport();

        if (canImport) {
            $('#trdversion__import').html('Importando...');
            $('#delete_inputTrd').css('pointer-events', 'none');
            $('#trdversion__import').prop('disabled', true);
            $('#trdverison__resultMessages').html("");
            $('#isTest').val('false');
            submitAction = 'import';
            $("form#formTrd").submit();
            //return false;
            $("#trdverison__resultMessages").show();
            $("#trdverison__resultMessages").append("<p>" + (new Date()).toLocaleString() + "  Iniciando Proceso de carga" + " </p>");
        }
        else {
            alert("No puede importar la tvd ya pose datos");
        }
    });

    $("#trdversion__validate").click(function (event) {
        var input = document.getElementById('xmlFile');
        if (!input.files.length) {
            alert('Por favor, seleccione un archivo antes de enviar.');
            return false; // Previene el envío del formulario
        }

        event.preventDefault();
        $('#xmlFile').css('pointer-events', 'none').css('opacity', '0.6');

        $('#trdversion__validate').html('Validando...');
        $('#delete_inputTrd').css('pointer-events', 'none');
        $('#trdversion__validate').prop('disabled', true);
        $('#trdverison__resultMessages').html("");
        $('#isTest').val('true');

        submitAction = 'validate';

        $("form#formTrd").submit();
        //return false;
        $("#trdverison__resultMessages").show();
        $("#trdverison__resultMessages").append("<p>" + (new Date()).toLocaleString() + "  Iniciando Proceso de carga: Validación..." + " </p>");
    });

    $("form#formTrd").submit(function (e) {

        e.preventDefault(); 

        let submit = $(this);
        formDataSave = null;
        if (submitAction === 'validate') {
            Validate($('#init').val(), $('#batchSize').val(), submit, false);

        }
        else if (submitAction === 'import') {
            // Acción cuando el botón import fue clickeado
            Import($('#init').val(), $('#batchSize').val(), submit, false);
        }
        // Reinicia el flag después de usarlo
        submitAction = null;
        return false;
    });

    $("#trdversion__viewtree").click(function (e) {
        e.preventDefault();

        $("#trdverison__resultMessages").html("");
        $("#trdverison__resultMessages").hide();
        $(".trdversion__tree").show();

        loadTree();
        // Recargar la página
        location.reload();
    });

    $("#trdversion__delete").click(function (e) {
        e.preventDefault();
     
        $.ajax({
            url: AppConfig.baseUrl + 'Document/TrdVersions/DeleteAllTrd',
            dataType: 'json',
            type: 'POST',
            data: { versionId: $("#id").val() },
            timeout: 300000,
            //async: false,
            success: function (value) {
                if (value.status) {
                    alert("Se han borrado los datos ");
                    location.reload();
                }
            },
            error: function (error) {
                console.log(error);
                alert("Ha ocurrido un error o no posee permisos para eliminar");
            }
        });
        
    });

    $("#trdversion__rebuildtree").click(function (e) {
        e.preventDefault();

        $.ajax({
            url: AppConfig.baseUrl + 'Document/TrdVersions/RebuildTree',
            dataType: 'json',
            type: 'POST',
            data: { versionId: $("#id").val() },
            timeout: 300000,
            //async: false,
            success: function (value) {
                if (value) {
                    alert("Se han reordenado los datos");
                    location.reload();
                }
            },
            error: function (error) {
                console.log(error);
            }
        });
    });

    $("span.Trd").live("click", function () {
        let parent = this.parentElement;
        
        if (parent) {
            let trdId = parent.id;
            let url = AppConfig.baseUrl + 'Document/TrdVersions/GetTrd?trdId=' + trdId;

            var result = GetDateTrd(url);
            console.log(result);
            if (result) {
                if (result.AG !== null || result.AC !== null || result.CT !== null || result.E !== null) {
                    $("#Ctextocontenido").append('<div id="popup_trd" title="[' + result.Code + '] ' + result.Title + '"></div>');

                    $("#popup_trd").dialog({
                        bgiframe: true,
                        modal: true,
                        open: function () { openPopupDialog_trd(result); },
                        autoOpen: false,
                        height: 400,
                        width: 400,
                        close: function () { deletePopup_trd(this); },
                        buttons: {
                            Ok: function () {
                                $(this).dialog('close');
                            }
                        }
                    });

                    $("#popup_trd").dialog("open");
                }
            }
        }
    });
});

function deletePopup_trd(popup) {
    $(popup).dialog("destroy");
    $(popup).remove();
}

function openPopupDialog_trd(data) {

    let htmlResult = "<div class='result_trdA'>";

    if (data.AG !== null || data.AC !== null) {
        htmlResult += "<div>";
        htmlResult += "<span><strong>Retención en años</strong>:</span>";

        if (data.AG !== null) {
            htmlResult += "<div>";
            htmlResult += "<span>Archivo de Gestión (AG) = " + data.AG + "</span>";
            htmlResult += "</div>";
        }

        if (data.AC !== null) {
            htmlResult += "<div>";
            htmlResult += "<span>Archivo Central (AC) = " + data.AC + "</span>";
            htmlResult += "</div>";
        }

        htmlResult += "</div>";
    }

    if (data.F !== null || data.EL !== null) {
        htmlResult += "<div>";
        htmlResult += "<span><strong>Soporte</strong>:</span>";

        if (data.F !== null) {
            let formatVal = !data.F ? "No" : "Sí";
            htmlResult += "<div>";
            htmlResult += "<span>Físico (F) = " + formatVal +"</span>";
            htmlResult += "</div>";
        }

        if (data.EL !== null) {
            let formatVal = !data.EL ? "No" : "Sí" ;
            htmlResult += "<div>";
            htmlResult += "<span>Electrónico (EL) = " + formatVal   +"</span>";
            htmlResult += "</div>";
        }

        htmlResult += "</div>";
    }

    if (data.CT !== null || data.E !== null || data.S !== null || data.MD !== null) {
        htmlResult += "<div>";
        htmlResult += "<span><strong>Disposición final</strong>:</span>";

        if (data.CT !== null) {
            let formatVal = !data.CT ? "No" : "Sí";
            htmlResult += "<div>";
            htmlResult += "<span>Conservación total (CT) = " + formatVal +"</span>";
            htmlResult += "</div>";
        }

        if (data.E !== null) {
            let formatVal = !data.E ? "No" : "Sí" ;
            htmlResult += "<div>";
            htmlResult += "<span>Eliminación (E) = " + formatVal +"</span>";
            htmlResult += "</div>";
        }

        if (data.S !== null) {
            let formatVal = !data.S ? "No" : "Sí";
            htmlResult += "<div>";
            htmlResult += "<span>Selección (S) = " + formatVal +"</span>";
            htmlResult += "</div>";
        }

        if (data.MD !== null) {
            let formatVal = !data.MD ? "No" : "Sí";
            htmlResult += "<div>";
            htmlResult += "<span>Medio magnético/digital (M/D) = " + formatVal +"</span>";
            htmlResult += "</div>";
        }

        htmlResult += "</div>";
    }

    if (data.Proced) {
        htmlResult += "<div>";
        htmlResult += "<span><strong>Procedimiento</strong>:</span>";

        htmlResult += "<div>";
        htmlResult += "<textarea cols='50' rows='10' readonly>" + data.Proced + "</textarea>";
        htmlResult += "</div>";

        htmlResult += "</div>";
    }

    let htmlTotal = "";
    htmlTotal += "<div>";

    htmlTotal += "<div>";
    htmlTotal += "<span><strong>" + data.labelActive + ":</strong> " + data.totalActive + "</span>";
    htmlTotal += "</div>";

    htmlTotal += "<div>";
    htmlTotal += "<span><strong>" + data.labelInactive + ":</strong> " + data.totalInactive + "</span>";
    htmlTotal += "</div>";

    if (data.canDeleted) {
        htmlTotal += "<div style='margin-top: 1em;'>";
        htmlTotal += "<a href='#' url='" + data.urlAction+"' id='deleteTrd_nodo' idTrd='"+data.Id+"'>" + data.titleButton+"</a>";
        htmlTotal += "</div>";
    }

    htmlTotal += "</div>";

    $("#popup_trd").html("<div style='display:flex;'>" + htmlResult + "</div>");
    $("#popup_trd").append(htmlTotal);
}

$("#deleteTrd_nodo").live("click", function () {
    let url = $("#deleteTrd_nodo").attr("url");
    let trdId = $("#deleteTrd_nodo").attr("idTrd");

    $.ajax({
        url: url,
        dataType: 'json',
        type: 'POST',
        timeout: 300000,
        async: false,
        data: { trdId: trdId },
        success: function (value) {
            if (value) {
                if (!value.status) {
                    alert(value.message)
                } else {
                    location.reload();
                }
            }
        },
        error: function (error) {
            console.log(error);
            alert("Ha ocurrido un error ");
        }
    });
});

function GetDateTrd(url) {
    let result = null;

    $.ajax({
        url: url,
        dataType: 'json',
        type: 'GET',
        timeout: 300000,
        async: false,
        success: function (value) {
            result = value;
        },
        error: function (error) {
            console.log(error);
            alert("Ha ocurrido un error ");
        }
    });

    return result;
}

function ShowResultMessage(message, last, test) {  
   
    if (!$('#trdversion__import').is(':disabled') || !$('#validateImport').is(':disabled')) {
        $('#trdversion__import').prop('disabled', true);

        if (!test) {
            $('#trdversion__import').val('Importando...');
        }
    }

    $("#trdverison__resultMessages").append(message);
    $("#trdverison__resultMessages").scrollTop($("#trdverison__resultMessages")[0].scrollHeight);

    if (last) {
        $('#trdversion__import').removeAttr('disabled');
        $('#trdversion__import').val('Importar');
    }          

};

function GoTo(url) {
    window.location.replace(url);
}


//Report TrdVersion

function openPopupReport() {
    TestToShowPopupReport();
    $("#PopupReport").dialog("open");
}

function TestToShowPopupReport() {
    $("#PopupReport").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupReport(),
        autoOpen: false,
        height: 320,
        width: 480,
        position: "right",
        buttons: {
            Aceptar: function () {
                ValidateReport($('#formReport'));
            },
            Cancelar: function () {
                $(this).dialog('close');
            }
        }
    });
}

function loadPopupReport() {
    var url = AppConfig.baseUrl + "Document/TrdVersions/ShowPopupReport";
    $("#PopupReport").load(url);
}