function toggleElement(elem) {
    config = new Object();
    var hasCaseFolders = false;
    var specialRenderActual = true;
    var copyMode = false;
    var showArchive = false;
    var ispopup = false;
    var fullarchive = false;

    if ($(elem).parents(".ui-dialog").length > 0) {
        // Si el navegador esta dentro de un popup muestra los expedientes.
        ispopup = true;
    }


    if ($("#browserCopyContainers").val() != null && $("#browserCopyContainers").val() != "") {
        copyMode = true;
    }

    if ($("#browserSpecialRenderActual").val() != null && $("#browserSpecialRenderActual").val() != "") {
        specialRenderActual = false;
    }

    if ($("#showArchive").val() != null && $("#showArchive").val() != "") {
        showArchive = $("#showArchive").val();
    }
    if ($("#full").val() != null && $("#full").val() != "") {
        fullarchive = $("#full").val();
    }

    config.url = AppConfig.baseUrl + "Archivo/Containers/GetChildConteinersBrowser?browserHasCaseFolders=" + fullarchive + "&browserSpecialRenderActual=" + specialRenderActual + "&containerId=" + $("#currentContainer").val() + "&copyMode=" + copyMode + "&showArchive=" + showArchive + "&ispopup=" + ispopup + "&mode=" + $("#mode").val();
    if ($(elem).hasClass("hasChildren")) {
        var childList = $(elem).removeClass("hasChildren").find("ul");
        childList.empty();
        load(config, $(elem).attr("id"), childList, $(elem));
    }
    
    
}