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
function TestToShowPopupExportToXml() {
    $("#PopupExportToXml").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupExportToXml(),
        autoOpen: false,
        height: 240,
        width: 480,
        position: "right",
        buttons: {
            Aceptar: function () {
                ValidateDateAExportXml($('#formExportToXml'));
            },
            Cancelar: function () {
                $(this).dialog('close');
            }
        }
    });
}

function loadPopupCreateZip() {
    var url = AppConfig.baseUrl + "Document/CaseFolders/ShowPopupCreateZip";
    $("#PopupCreateZip").load(url);
}

function loadPopupExportToXml() {
    var url = AppConfig.baseUrl + "Document/CaseFolders/ShowPopupExportToXml";
    $("#PopupExportToXml").load(url);
}

function openPopupCreateZip() {
    TestToShowPopupCreateZip();
    $("#PopupCreateZip").dialog("open");
}

function openPopupExportToXml() {
    TestToShowPopupExportToXml();
    $("#PopupExportToXml").dialog("open");
}
