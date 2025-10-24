function toggleElement(elem) {

    var hasNotLinkedDocumentTypes = $("#hasNotLinkedDocumentTypes").val();

    if (hasNotLinkedDocumentTypes == "" || hasNotLinkedDocumentTypes == null) {
        hasNotLinkedDocumentTypes = false;
    }

    var hasExcludedDocumentTypes = $("#hasExcludedDocumentTypes").val();

    if (hasExcludedDocumentTypes == "" || hasExcludedDocumentTypes == null) {
        hasExcludedDocumentTypes = false;
    }

    var documentTypeId = $("#documentTypeId").val();
    var mode = $("#mode").val();
    
    var config = new Object();
    config.url = AppConfig.baseUrl + "Document/DocumentTypes/GetChildDocumentTypeBrowserWithMode?hasNotLinkedDocumentTypes=" + hasNotLinkedDocumentTypes + "&hasExcludedDocumentTypes=" + hasExcludedDocumentTypes + "&documentTypeId=" + documentTypeId + "&mode=" + mode;

    var showDocumentTypesCodeInTree = $('#ShowDocumentTypesCodeInTree');

    if (showDocumentTypesCodeInTree.length > 0 && showDocumentTypesCodeInTree.val().toLowerCase() == "true") {
        config.url += "&showDocumentTypesCodeInTree=true";
    }

    if ($(elem).hasClass("hasChildren")) {
        var childList = $(elem).removeClass("hasChildren").find("ul");
        childList.empty();
        load(config, $(elem).attr("id"), childList, $(elem));
    }
}

// Asigna un estado inicial válido para el tipo documental
function SetInitialState() {
    $.ajax({
        type: "POST",
        url: AppConfig.baseUrl + "Document/DocumentWorkflow/GetInitialState",
        data: "documentTypeId=" + $("#hDocumentTypeId").val(),
        success: function (data) {
            $("#initialState").html(data.split(",")[0]);
            $("#state").val(data.split(",")[1]);
        }
    });
}