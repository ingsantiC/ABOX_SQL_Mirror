// Javascript para el popup de schemas de metadatos (Asocia esquemas desde la gestión del tipo)
$(document).ready(function() {

    $("#PopupSchemas").dialog({
        modal: true,
        open: LoadPopupSchemas,
        autoOpen: false,
        height: 666,
        width: 913,
        buttons: {
            cancel: function() {
                $(this).dialog('close');
            },
            accept: function () {
                var obj = $("#PopupSchemas .row");
                var id;
                var ids = "";
                jQuery.each(obj, function (i, val) {
                    id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                    ids += id + ",";
                });

                $("#ListContent").load(AppConfig.baseUrl + controller + "/SaveSchemas #ListContent", { Id: $("#hEntityTypeId").val(), hSelectedSchemasIds: ids });

                $(this).dialog('close');
            }
        }
    });
});

function LoadPopupSchemas() {
    $.get(AppConfig.baseUrl + "Core/Schemas/ShowSchemasPopup", { entityTypeId: $("#hEntityTypeId").val(), entity: $("#entity").val() }, function(data) {
        $("#PopupSchemas").html(data);
    });

}

function SelectSchema(action) {

    $("#form").attr("action", action);
    $('.ui-dialog-buttonpane button:contains(cancel)').html($("#cancel").val());
    $('.ui-dialog-buttonpane button:contains(accept)').html($("#accept").val());
    
    $('#PopupSchemas').dialog("open");

}    