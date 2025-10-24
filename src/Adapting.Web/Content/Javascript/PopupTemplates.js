// Javascript para el popup de schemas de metadatos (Asocia esquemas desde la gestión del tipo)
$(document).ready(function () {

    $("#PopupTemplates").dialog({
        modal: true,
        open: LoadPopupTemplates,
        autoOpen: false,
        height: 666,
        width: 913,
        buttons: {
            cancel: function () {
                $(this).dialog('close');
            },
            accept: function () {
                var obj = $("#PopupTemplates .row");
                var id;
                var ids = "";
                jQuery.each(obj, function (i, val) {
                    id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                    ids += id + ",";
                });

                $("#ListContent").load(AppConfig.baseUrl + "Document/DocumentTypes/SaveTemplates #ListContent", { Id: $("#formId").val(), hSelectedTemplatesIds: ids });

                $(this).dialog('close');
            }
        }
    });
});

function LoadPopupTemplates() {
    $.get(AppConfig.baseUrl + "Core/Templates/ShowTemplatesPopup", { formId: $("#formId").val(), templateEntity: $("#templateEntity").val() }, function (data) {
        $("#PopupTemplates").html(data);
    });

}

function SelectTemplate(action) {

    $("#form").attr("action", action);
    $('.ui-dialog-buttonpane button:contains(cancel)').html($("#cancel").val());
    $('.ui-dialog-buttonpane button:contains(accept)').html($("#accept").val());

    $('#PopupTemplates').dialog("open");

}  