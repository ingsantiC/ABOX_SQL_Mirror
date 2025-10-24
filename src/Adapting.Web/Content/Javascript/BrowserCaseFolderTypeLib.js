function toggleElement(elem) {
    var hasNotLinkedCaseFolderTypes = $("#hasNotLinkedCaseFolderTypes").val();

    if (hasNotLinkedCaseFolderTypes == "" || hasNotLinkedCaseFolderTypes == null) {
        hasNotLinkedCaseFolderTypes = false;
    }

    var hasExcludedCaseFolderTypes = $("#hasExcludedCaseFolderTypes").val();

    if (hasExcludedCaseFolderTypes == "" || hasExcludedCaseFolderTypes == null) {
        hasExcludedCaseFolderTypes = false;
    }

    var caseFolderTypeId = $("#caseFolderTypeId").val();
    
    var config = new Object();
    config.url = AppConfig.baseUrl + "Document/CaseFolderTypes/GetChildCaseFolderTypeBrowser?hasNotLinkedCaseFolderTypes=" + hasNotLinkedCaseFolderTypes + "&hasExcludedCaseFolderTypes=" + hasExcludedCaseFolderTypes + "&caseFolderTypeId=" + caseFolderTypeId;
    var showCaseFolderTypesCodeInTree = $('#ShowCaseFolderTypesCodeInTree');

    if (showCaseFolderTypesCodeInTree.length > 0 && showCaseFolderTypesCodeInTree.val().toLowerCase() == "true") {
        config.url += "&showCaseFolderTypesCodeInTree=true";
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
        url: AppConfig.baseUrl + "Document/CaseFolderWorkflow/GetInitialState",
        data: "caseFolderTypeId=" + $("#hCaseFolderTypeId").val(),
        success: function (data) {
            $("#initialState").html(data.split(",")[0]);
            $("#state").val(data.split(",")[1]);
        }
    });
}