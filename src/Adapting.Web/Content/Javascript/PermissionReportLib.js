function toggleElement(elem) {
    config = new Object();

    var entityName = $("#entityName").val();
    var entityId = $("#entityId").val();

    config.url = AppConfig.baseUrl + "Document/PermissionReport/GetChildContentsPermissionsReport?entityName=" + entityName + "&entityId=" + entityId;

    if ($(elem).hasClass("hasChildren")) {
        var childList = $(elem).removeClass("hasChildren").find("ul");
        childList.empty();
        load(config, $(elem).attr("id"), childList, $(elem));
    }
}