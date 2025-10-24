/*$(document).ready(function() {
    $("#PopupLink").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupLink(),
        autoOpen: false,
        height: 240,
        width: 480,
        position: "right"
    });

});*/

function TestToShowPopupLink() {
    $("#PopupLink").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupLink(),
        autoOpen: false,
        height: 240,
        width: 480,
        position: "right"
    });
}

function loadPopupLink() {
    var code = $("#Code").val();
    var version = $("#version").val();
    var url = AppConfig.baseUrl + "Document/Documents/ShowPopupLink";
    $("#PopupLink").load(url, { Id: code, Version: version });

}
function openPopupLink() {
    TestToShowPopupLink();
    $("#PopupLink").dialog("open");
    $("#PopupLink").dialog('option', 'buttons', { "Cancelar": function() { $(this).dialog("close"); } });
    $("#link").select();
}
