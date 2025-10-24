$(document).ready(function () {

    $("#ContactPopup").dialog({
        bgiframe: true,
        modal: true,
        open: LoadContactPopup,
        autoOpen: false,
        height: 480,
        width: 600,
        buttons: {
            OK: function () {
                $("#ContactPopup").load(AppConfig.baseUrl + "Core/Contact/SendContact", $("#contactForm").serializeArray(), function () {

                });
            },
            Cancel: function () {
                $(this).dialog('close');
            }
        }
    });
});


function OpenContactPopup() {
    $('.ui-dialog-buttonpane button:contains(OK)').html($("#accept").val());
    $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    $('#ContactPopup').dialog("open");
}

function LoadContactPopup() {
    $("#ContactPopup").load(AppConfig.baseUrl + "Core/Contact/Contact");
}    