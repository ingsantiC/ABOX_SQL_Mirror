function toggleElement(elem) {
    config = new Object();
    var hasCaseFolders = false;
    var specialRenderActual = true;
    var copyMode = false;
    var showArchive = false;
    var showClosedFolders = true;
    var ispopup = false;

    if ($(elem).parents(".ui-dialog").length > 0) {
        // Si el navegador esta dentro de un popup muestra los expedientes.
        ispopup = true;
    }
    if ($("#browserHasCaseFolders").val() == null || $("#browserHasCaseFolders").val() == "" || $("#browserHasCaseFolders").val() == "True") {
        hasCaseFolders = true;
    }

    if ($("#browserCopyFolders").val() != null && $("#browserCopyFolders").val() != "") {
        copyMode = true;
    }

    if ($("#browserSpecialRenderActual").val() != null && $("#browserSpecialRenderActual").val() != "") {
        specialRenderActual = false;
    }

    if ($("#showArchive").val() != null && $("#showArchive").val() != "") {
        showArchive = $("#showArchive").val();
    }

    if ($("#showClosedFolders").val() != null && $("#showClosedFolders").val() != "") {
        showClosedFolders = $("#showClosedFolders").val();
    }

    config.url = AppConfig.baseUrl + "Document/Browser/GetChildContentsBrowserPaged?browserHasCaseFolders=" + hasCaseFolders + "&browserSpecialRenderActual=" + specialRenderActual + "&folderId=" + $("#currentFolder").val() + "&copyMode=" + copyMode + "&showArchive=" + showArchive + "&showClosedFolders=" + showClosedFolders + "&ispopup=" + ispopup + "&page=1";

    var exceptionFolderId = $("#exceptionFolder").val();
    if (exceptionFolderId != null) {
        config.url += "&exceptionFolder=" + exceptionFolderId;
    }

    if ($(elem).hasClass("hasChildren")) {
        var childList = $(elem).removeClass("hasChildren").find("ul");
        childList.empty();
        
        load(config, $(elem).attr("id"), childList, $(elem));
    }
}

function loadMoreFolders(elem) {
    var hasCaseFolders = false;
    var specialRenderActual = true;
    var copyMode = false;
    var showArchive = false;
    var showClosedFolders = true;
    var ispopup = false;

    config = new Object();

    var wrapperElement = $(elem).parents(".foldertreewrapper");
    
    var elementId = $(elem).attr("id");

    var elementidarr = elementId.split("_");

    var id = elementidarr[1];
    
    var pageNum = $("#largepage_" + id).val();

    pageNum = parseInt(pageNum) + 1;

    $("#largepage_" + id).val(pageNum);

    if ($(elem).parents(".ui-dialog").length > 0) {
        // Si el navegador esta dentro de un popup muestra los expedientes.
        ispopup = true;
    }
    if ($("#browserHasCaseFolders").val() == null || $("#browserHasCaseFolders").val() == "" || $("#browserHasCaseFolders").val() == "True") {
        hasCaseFolders = true;
    }

    if ($("#browserCopyFolders").val() != null && $("#browserCopyFolders").val() != "") {
        copyMode = true;
    }

    if ($("#browserSpecialRenderActual").val() != null && $("#browserSpecialRenderActual").val() != "") {
        specialRenderActual = false;
    }

    if ($("#showArchive").val() != null && $("#showArchive").val() != "") {
        showArchive = $("#showArchive").val();
    }

    if ($("#showClosedFolders").val() != null && $("#showClosedFolders").val() != "") {
        showClosedFolders = $("#showClosedFolders").val();
    }

    var url = AppConfig.baseUrl + "Document/Browser/GetChildContentsBrowserPaged?browserHasCaseFolders=" + hasCaseFolders + "&browserSpecialRenderActual=" + specialRenderActual + "&folderId=" + $("#currentFolder").val() + "&copyMode=" + copyMode + "&showArchive=" + showArchive + "&showClosedFolders=" + showClosedFolders + "&ispopup=" + ispopup;

    url = url + "&page=" + pageNum;

    config.url = url;

    var childList = $(elem).find("ul");

    childList.empty();

    var relement = wrapperElement.find("#" + id);

    loadInCurrentFolder(config, relement);

}