// Funciones comunes para todos los formularios de edición

function isValidCode(inputId, validationUrl, message) {
    $.ajax({
        url: validationUrl,
        type: 'post',
        dataType: "json",
        data: 'code=' + $("#" + inputId).val() + '&actualId=' + $("#Id").val(),
        success: function (data) {
            $("#" + inputId).removeClass("input-validation-error");
            $("#errorMsg").remove();
            if (data == false) {
                $("#" + inputId).addClass("input-validation-error");                
                var errorCode = "<span class=\"field-validation-error\" id=\"errorMsg\">Código no válido</span>";
                $(errorCode).insertAfter("#" + inputId);
            }
        }
    });
}

function saveCloseMethod(Url) {
    $("#actionToRedirect").val(Url);
}

function saveCloseMethodAndDisable(Url, elem) {
    $(elem).attr("disabled", true);
    $("#actionToRedirect").val(Url);
    $("#form").submit();
    return false;
}

function ChangeType(DropDownId, Url) {
    if ($("#"+DropDownId).val() != "") {
        $("#form").attr("action", Url);
        $("#form").submit();
    }
}

$(".Clear").live("click", function () {

    var strNone = '<%=Html.Resource("Core, None") %>';

    var prefix = this.attr("name");

    $("#txt"+prefix).text(strNone);
    $("#h"+prefix).val("");

    return false;
});

// AutoCompletar el tipo documental
function AutocompleteDocumentType() {

    $("#hDocumentTypeIdT").autocomplete({

        // Carga el resultado de lo digitado en el metadato
        source: function (request, response) {

            $.ajax({

                url: AppConfig.baseUrl + "Document/Documents/GetDocumentsTypes",
                type: 'post',
                dataType: "json",

                data: {
                    documentType: $("#hDocumentTypeIdT").val(),
                    hFolderId: $("#hFolderId").val(),
                    hDocumentTypeId: $("#copyDocumentTypeId").val(),
                    mode: $("#mode").val()
                },

                success: function (data) {

                    $(".ui-autocomplete").css('background-color', 'white');

                    // Si hay tipos documentales que contengan con la cadena digitada
                    if (data != "") {

                        response($.map(data, function (item) {
                            return {
                                label: item.code + " - " + item.name,
                                value: item.code + " - " + item.name,
                                val: item.id
                            };
                        }));

                        // Si NO tipos documentales que contengan con la cadena digitada
                    } else {

                        $(".ui-autocomplete").hide();

                        if ($("#hDocumentTypeIdT").val() != "") {
                           $("#hDocumentTypeId").val("");
                        }
                    }
                }
            });
        },

        // Al seleccionar uno de los tipos
        select: function (event, ui) {

            $(".ui-autocomplete").hide();

            if ($("#hDocumentTypeIdT").val() != "") {
                $("#hDocumentTypeIdT").val(ui.item.label);
                $("#hDocumentTypeId").val(ui.item.val);

                //Se actualiza el código, nombre y versión (Si lo permite)
                if ($("#OldDocumentTypeId").val() != $("#hDocumentTypeId").val()) {

                    var completePath = AppConfig.baseUrl + "Document/Documents/OnChangeType/";

                    $.ajax({

                        type: 'post',
                        url: completePath,
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        data: '{ entityTypeId: "' + $("#hDocumentTypeId").val() + '", registryMode: "' + $('#mode').val() + '", folderId: "' + $('#hFolderId').val() + '", entityTypeName: "' + $('#entityTypeName').val() + '"}',

                        success: function (data) {
                            $("input[name*='title'][type='text']").val(data.entityTypeName);
                            $("#docCode").text(data.code);
                            $("#code").val(data.code);

                            if (data.onlyForms == true) {
                                $("#selectFile").hide();
                                $("#message").text("El anexo principal no es requerido o será generado a través de un formulario");
                            }
                            else {
                                $("#selectFile").show();
                                $("#message").text("");
                            }

                            if (data.isVersionable == true) {
                                $("#versionTr").show();
                                $("#versionTextBox").attr('value', '1.0');
                            }
                            else {
                                $("#versionTextBox").attr('value', '');
                                $("#versionTr").hide();
                            }
                        }
                    });

                    $("#OldDocumentTypeId").val($("#hDocumentTypeId").val());
                }
            }
        }
    });
}