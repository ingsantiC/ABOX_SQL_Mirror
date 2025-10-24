function toggleElement(elem) {
    config = new Object();
    config.url = AppConfig.baseUrl + "Core/FileCategories/GetChilFileCategoriesBrowser";

    if ($(elem).hasClass("hasChildren")) {
        var childList = $(elem).removeClass("hasChildren").find("ul");
        childList.empty();
        load(config, $(elem).attr("id"), childList, $(elem));
    }
}