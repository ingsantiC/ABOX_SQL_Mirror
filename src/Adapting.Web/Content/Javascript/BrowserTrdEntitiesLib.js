function toggleElement(elem) {

    var trdId = $(elem).attr("id");
    var notShowDocType = $("#notShowDocType").val();

    var config = new Object();
    config.url = AppConfig.baseUrl + "Document/TrdVersions/GetChildTrdsBrowser?hasExcludedTrds=False&trdId=" + trdId;
    var showCaseFolderTypesCodeInTree = $('#ShowtrdsCodeInTree');

    if (notShowDocType && notShowDocType === "true") {
        config.url += "&notShowDocType=true";
    }

    if (showCaseFolderTypesCodeInTree.length > 0 && showCaseFolderTypesCodeInTree.val().toLowerCase() == "true") {
        config.url += "&showTrdsCodeInTree=true";
    }
    if ($(elem).hasClass("hasChildren")) {
        var childList = $(elem).removeClass("hasChildren").find("ul");
        childList.empty();
        load(config, $(elem).attr("id"), childList, $(elem));
    }
}