function TestToShowPopupCreateZip() {
    $("#PopupCreateZip").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupCreateZip(),
        autoOpen: false,
        height: 240,
        width: 480,
        position: "right",
        buttons: {
            Aceptar: function () {
                ValidateDateAndSize($('#formCreateZip'));
            },
            Cancelar: function () {
                $(this).dialog('close');
            }
        }
    });
}

function loadPopupCreateZip() {
    var url = AppConfig.baseUrl + "Document/Folders/ShowPopupCreateZip";
    $("#PopupCreateZip").load(url);
}

function openPopupCreateZip() {
    TestToShowPopupCreateZip();
    $("#PopupCreateZip").dialog("open");
}
