/*$(document).ready(function () {
    $("#PopupLink").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupLink(),
        autoOpen: false,
        height: 200,
        width: 480,
        position: "right"
    });    
});*/

function Test() {
    $("#PopupLink").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupLink(),
        autoOpen: false,
        height: 200,
        width: 480,
        position: "right"
    });    
}

function loadPopupLink() {
    var code = $("#Code").val();
    var url = AppConfig.baseUrl + "Document/CaseFolders/ShowPopupLink";
    $("#PopupLink").load(url, { Id: code });

}


function openPopupLink() {
    Test();
    $("#PopupLink").dialog("open");
    $("#PopupLink").dialog('option', 'buttons', { "Cancelar": function () { $(this).dialog("close"); } });
    $("#link").select();
}