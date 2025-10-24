//Intenter utilizar el metodo en adapting.extensions.popups.organization.custom-selection.organizations-tree.events.toggleItem
function toggleElement(elem) {
    config = new Object();



    config.url = AppConfig.baseUrl + "Core/Organizations/GetChildOrganizationBrowser?excludedOrganizationId=" + $("#excludedOrganizationId").val();

    if ($(elem).hasClass("hasChildren")) {
        var childList = $(elem).removeClass("hasChildren").find("ul");
        childList.empty();
        load(config, $(elem).attr("id"), childList, $(elem));
    }
}