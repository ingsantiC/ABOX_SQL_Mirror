(function ($) {
    var popupsExtensions = adapting.namespace("adapting.extensions.popups");
    var folderSelectionWithFilter = popupsExtensions["folder-selection-with-filter"] = popupsExtensions["folder-selection-with-filter"] || {
        utils: {
            getNextQuerySeparatorByUrl: function (url) {
                var operatorval = "?";

                if (url.indexOf("?") != -1) {

                    operatorval = "&";
                }
                return operatorval;
            }
        },
        deleteTarget: function (p) {
            var thisId = $(p).attr("Id");
            var Id = thisId.substring(7, thisId.length);
            $("#" + thisId).attr("checked", false);
            $(p).parents("#Ccontenidocontenidopopup").find("#" + Id).attr("checked", false);
            $(p).parents("#Ccontenidocontenidopopup").find("#check_all").attr('checked', false);
            $(p).remove();
        },
        applyShowArchived: function (mainPopup) {
            return mainPopup.find('#Filtros [name="Remove"]').is(':visible') && mainPopup.find('#Filtros #archived').is(':checked');
        },
        exploreResouce: function (simpleresult, prefixVal, allowOnlyFolders, mainPopup, preventSelectClosedFolders, parameters) {
            var that = this;
            return function () {
                parameters = parameters || {};
                parameters.allowSelectOnlyCaseFolders = parameters.allowSelectOnlyCaseFolders || false;

                var url = $(this).attr("href");
                var isCurrentCaseFolder = url.indexOf("/Browser/CaseFolderExplore/") != -1;
                url = url.replace('/Browser/CaseFolderExplore/', '/Browser/Explore/');
                var popupContents = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");

                var popupContent;

                var holderSelector = $(this).parents("#Ccontenidocontenidopopup").find("#holderSelectorPopup").val();

                if (popupContents.length > 0) {
                    popupContent = popupContents[0];
                }
                else {
                    popupContent = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");
                }

                var operatorval = that.utils.getNextQuerySeparatorByUrl(url);
                var mustSelectCurrent = that.mustSelectCurrentFolder(mainPopup);
                url = url + operatorval + "popupHolderSelector=" + holderSelector + "&prefix=" + prefixVal + "&allowOnlyFolders=" + allowOnlyFolders;
                var exceptionFolderId = $(this).parents("#Ccontenidocontenidopopup").find("#exceptionFolder").val();
                var caseFolderTypeId = $(this).parents("#Ccontenidocontenidopopup").find("#CaseFolderType").val();
                
                $(popupContent).load(url + " #popupContent", { popupCaseFolderMultiResult: true, simpleCaseFolderResult: simpleresult, relationsPopup: true, selectedDocument: $("#Id").val(), exceptionFolder: exceptionFolderId, preventSelectClosedFolders: preventSelectClosedFolders, allowSelectOnlyCaseFolders: parameters.allowSelectOnlyCaseFolders, CaseFolderType: caseFolderTypeId }, function () {
                    //if (mustSelectCurrent) {
                    var selectedsdiv = mainPopup.find("#Ccontenidocontenidopopup").find(".picker-target-list");

                    var smartBrowserSelectedLink = mainPopup.find('#Ubicacion .liactivo .ajaxExplore');
                    var chkId = smartBrowserSelectedLink.parent('li').attr('id');
                    selectedsdiv.empty();                    
                    if ((!parameters.allowSelectOnlyCaseFolders && !allowOnlyFolders) || (allowOnlyFolders && !isCurrentCaseFolder) || (parameters.allowSelectOnlyCaseFolders && isCurrentCaseFolder)/*!parameters.allowSelectOnlyCaseFolders*/) {
                        selectedsdiv.append('<span class="row" id="' + prefixVal + '_' + chkId + '" >' + smartBrowserSelectedLink.text() + ' </span> ');
                    }

                    //Mas información en carpetas y expedientes del explorador, para que funcione debe tener un atributo llamado "moredetails"
                    $("[moredetails] > a[Id] > img").parent().tooltipster({
                        animation: "fade",
                        delay: 500,
                        theme: "my-custom-theme",
                        position: "top-right",
                        content: $("<strong> Cargando...<strong>"),
                        functionBefore: function (origin, continueTooltip) {

                            // we'll make this function asynchronous and allow the tooltip to go ahead and show the loading notification while fetching our data
                            continueTooltip();

                            var id = origin.attr("Id");

                            if (id.indexOf("_") > -1) {
                                id = id.split("_")[1];
                            }

                            // next, we want to check if our data has already been cached
                            if (origin.data("ajax") !== "cached") {
                                $.ajax({
                                    type: "POST",
                                    url: AppConfig.baseUrl + "Document/Documents/GetMinFolderInfo",
                                    data: "Id=" + id,
                                    dataType: "json",
                                    success: function (data) {
                                        origin.tooltipster("content", $(data.reason)).data("ajax", "cached");
                                    }
                                });
                            }
                        }
                    });
                    //}
					if(typeof smartBrowserFolderToBrowser === 'function'){smartBrowserFolderToBrowser()};
                });

                that["folder-filter"].clear(mainPopup);
                return false;
            };

        },
        mustSelectCurrentFolder: function (mainPopup) {
            var currentFolderId = mainPopup.find('#Ubicacion .liactivo .ajaxExplore').parent('li').attr('id');
            var selectedFolders = mainPopup.find('#Popupseleccionados .row');
            var mustSelectCurrent = false;
            if (selectedFolders == null || selectedFolders.length == 0) {
                mustSelectCurrent = true;
            } else if (selectedFolders.length == 1) {
                var first = $(selectedFolders[0]).attr('id').split('_');
                var selectedId = first[first.length - 1];
                if (currentFolderId == selectedId) {
                    mustSelectCurrent = true;
                }
            }
            return mustSelectCurrent;
        },
        resetselectedtargets: function resetselectedtargets() {
            var that = this;
            $(".picker-target-list > .row").each(function () {
                that.deleteTarget(this);
            });
        }
    };

    folderSelectionWithFilter["folder-explorer"] = folderSelectionWithFilter["folder-explorer"] || {
        events: {
            itemClick: function (simpleresult, prefixVal, mainPopup) {
                return function () {
					
                    var checked = $(this).attr("checked");
                    var chkId = $(this).attr("value");
                    var selectedsdiv = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list");

                    if (checked) {
                        if (simpleresult == 'True') {

                            selectedsdiv.empty();

                            mainPopup.find(".item_check").attr("checked", false);
                        }

                        $(this).attr("checked", true);

                        selectedsdiv.append('<span class="row" id="' + chkId + '" >' + $("#line-" + chkId).text() + ' </span> ');
                    }
                    else {
                        selectedsdiv.find("#" + chkId).remove();
                        var selectedsdiv = mainPopup.find("#Ccontenidocontenidopopup").find(".picker-target-list");
                        var smartBrowserSelectedLink = mainPopup.find('#Ubicacion .liactivo .ajaxExplore');
                        var chkId = smartBrowserSelectedLink.parent('li').attr('id');
                        selectedsdiv.append('<span class="row" id="' + prefixVal + '_' + chkId + '" >' + smartBrowserSelectedLink.text() + ' </span> ');
                    }
                };
            }
        }
    };

    folderSelectionWithFilter["folder-filter"] = folderSelectionWithFilter["folder-filter"] || {
        clear: function (mainPopup) {
            mainPopup.find('#Filtros #filterString').val('');
            mainPopup.find('#Filtros [name="Remove"]').hide();
            mainPopup.find('#Filtros #archived').attr('checked', false);
        },
        events: {
            applyFilter: function (simpleresult, prefixVal, allowOnlyFolders, mainPopup, preventSelectClosedFolders, parameters) {
                return function () {
                    parameters = parameters || {};
                    parameters.allowSelectOnlyCaseFolders = parameters.allowSelectOnlyCaseFolders || false;

                    var filterString = mainPopup.find('#Filtros #filterString').val(),
                        showArchived = mainPopup.find('#Filtros #archived').is(':checked'),
                        filterResetButtonSelector = mainPopup.find('#Filtros [name="Remove"]');
                    var url = mainPopup.find('#Ubicacion .liactivo .ajaxExplore').attr("href");

                    var popupContents = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");

                    var popupContent;

                    var holderSelector = $(this).parents("#Ccontenidocontenidopopup").find("#holderSelectorPopup").val();

                    if (popupContents.length > 0) {
                        popupContent = popupContents[0];
                    }
                    else {
                        popupContent = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");
                    }

                    var operatorval = folderSelectionWithFilter.utils.getNextQuerySeparatorByUrl(url);

                    url = url + operatorval + "popupHolderSelector=" + holderSelector + "&prefix=" + prefixVal + "&allowOnlyFolders=" + allowOnlyFolders;

                    var exceptionFolderId = $(this).parents("#Ccontenidocontenidopopup").find("#exceptionFolder").val();

                    $(popupContent).load(url + " #popupContent", { popupCaseFolderMultiResult: true, simpleCaseFolderResult: simpleresult, relationsPopup: true, exceptionFolder: exceptionFolderId, filterString: filterString, searchIn: "folders", state: "all", folderArchived: showArchived, preventSelectClosedFolders: preventSelectClosedFolders, allowSelectOnlyCaseFolders: parameters.allowSelectOnlyCaseFolders }, function () {
                        mainPopup.find('#Subcarpetas').find('.prefixListContent_folder').each(function () {
                            var currentUrl = $(this).attr("href");
                            var operatorval = folderSelectionWithFilter.utils.getNextQuerySeparatorByUrl(url);
                            currentUrl = currentUrl + operatorval + "filterString=" + filterString + "&searchIn=folders&state=all"
                            $(this).attr("href", currentUrl);
                        });
                        filterResetButtonSelector.show();
                    });

                    return false;
                };
            },
            resetFilter: function (simpleresult, prefixVal, allowOnlyFolders, mainPopup, preventSelectClosedFolders, parameters) {
                return function () {
                    parameters = parameters || {};
                    parameters.allowSelectOnlyCaseFolders = parameters.allowSelectOnlyCaseFolders || false;

                    var url = mainPopup.find('#Ubicacion .liactivo .ajaxExplore').attr("href");

                    var popupContents = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");

                    var popupContent;

                    var holderSelector = $(this).parents("#Ccontenidocontenidopopup").find("#holderSelectorPopup").val();

                    mainPopup.find('#Filtros #filterString').val('');
                    mainPopup.find('#Filtros #archived').attr('checked', false);

                    if (popupContents.length > 0) {
                        popupContent = popupContents[0];
                    }
                    else {
                        popupContent = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");
                    }

                    var operatorval = folderSelectionWithFilter.utils.getNextQuerySeparatorByUrl(url);

                    url = url + operatorval + "popupHolderSelector=" + holderSelector + "&prefix=" + prefixVal + "&allowOnlyFolders=" + allowOnlyFolders;
                    var exceptionFolderId = $(this).parents("#Ccontenidocontenidopopup").find("#exceptionFolder").val();
                    $(popupContent).load(url + " #popupContent", { popupCaseFolderMultiResult: true, simpleCaseFolderResult: simpleresult, exceptionFolder: exceptionFolderId, preventSelectClosedFolders: preventSelectClosedFolders, allowSelectOnlyCaseFolders: parameters.allowSelectOnlyCaseFolders });
                    $(this).hide();
                    return false;
                };
            }
        }
    };

    folderSelectionWithFilter["folder-tree"] = folderSelectionWithFilter["folder-tree"] || {
        events: {
            itemClick: function (prefixVal, allowOnlyFolders, mainPopup, preventSelectClosedFolders, parameters) {
                return function () {
                    parameters = parameters || {};
                    parameters.allowSelectOnlyCaseFolders = parameters.allowSelectOnlyCaseFolders || false;

                    var url = $(this).attr("href");

                    var popupContents = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");

                    var popupContent;

                    var holderSelector = $(this).parents("#Ccontenidocontenidopopup").find("#holderSelectorPopup").val();

                    if (popupContents.length > 0) {
                        popupContent = popupContents[0];
                    }
                    else {
                        popupContent = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");
                    }

                    var operatorval = folderSelectionWithFilter.utils.getNextQuerySeparatorByUrl(url);
                    var caseFolderTypeId = $("#CaseFolderType").val();
                    url = url + operatorval + "popupHolderSelector=" + holderSelector + "&prefix=" + prefixVal + "&allowOnlyFolders=" + allowOnlyFolders;
                    var mustSelectCurrent = folderSelectionWithFilter.mustSelectCurrentFolder(mainPopup);

                    var exceptionFolderId = $(this).parents("#Ccontenidocontenidopopup").find("#exceptionFolder").val();
                    $(popupContent).load(url + " #popupContent", { popupCaseFolderMultiResult: true, relationsPopup: true, prefix: prefixVal, exceptionFolder: exceptionFolderId, preventSelectClosedFolders: preventSelectClosedFolders, allowSelectOnlyCaseFolders: parameters.allowSelectOnlyCaseFolders, CaseFolderType: caseFolderTypeId }, function () {
                        if (mustSelectCurrent) {
                            var selectedsdiv = mainPopup.find("#Ccontenidocontenidopopup").find(".picker-target-list");

                            var smartBrowserSelectedLink = mainPopup.find('#Ubicacion .liactivo .ajaxExplore');
                            var chkId = smartBrowserSelectedLink.parent('li').attr('id');

                            if (!parameters.allowSelectOnlyCaseFolders) {
                                selectedsdiv.empty();
                                selectedsdiv.append('<span class="row" id="' + prefixVal + '_' + chkId + '" >' + smartBrowserSelectedLink.text() + ' </span> ');
                            }
                        }

                        //Mas información en carpetas y expedientes del explorador, para que funcione debe tener un atributo llamado "moredetails"
                        $("[moredetails] > a[Id] > img").parent().tooltipster({
                            animation: "fade",
                            delay: 500,
                            theme: "my-custom-theme",
                            position: "top-right",
                            content: $("<strong> Cargando...<strong>"),
                            functionBefore: function (origin, continueTooltip) {

                                // we'll make this function asynchronous and allow the tooltip to go ahead and show the loading notification while fetching our data
                                continueTooltip();

                                var id = origin.attr("Id");

                                if (id.indexOf("_") > -1) {
                                    id = id.split("_")[1];
                                }

                                // next, we want to check if our data has already been cached
                                if (origin.data("ajax") !== "cached") {
                                    $.ajax({
                                        type: "POST",
                                        url: AppConfig.baseUrl + "Document/Documents/GetMinFolderInfo",
                                        data: "Id=" + id,
                                        dataType: "json",
                                        success: function (data) {
                                            origin.tooltipster("content", $(data.reason)).data("ajax", "cached");
                                        }
                                    });
                                }
                            }
                        });
						if(typeof smartBrowserFolderToBrowser === 'function'){smartBrowserFolderToBrowser()};
                    });
                    var folderFilter = adapting.extensions.popups["folder-selection-with-filter"]["folder-filter"];
                    folderFilter.clear(mainPopup);
                    return false;
                };

            }
        }
    };

    folderSelectionWithFilter["folder-paginator"] = folderSelectionWithFilter["folder-paginator"] || {
        events: {
            itemClick: function (prefixVal, mainPopup, parameters) {
                return function () {
                    parameters = parameters || {};
                    parameters.allowSelectOnlyCaseFolders = parameters.allowSelectOnlyCaseFolders || false;

                    var url = $(this).attr("href");

                    var filterString = mainPopup.find('#Filtros #filterString').val();

                    var popupContents = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");

                    var popupContent;

                    var holderSelector = $(this).parents("#Ccontenidocontenidopopup").find("#holderSelectorPopup").val();

                    if (popupContents.length > 0) {
                        popupContent = popupContents[0];
                    }
                    else {
                        popupContent = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");
                    }
                    var folderSelectionWithFilter = adapting.extensions.popups["folder-selection-with-filter"];
                    var applyShowArchived = folderSelectionWithFilter.applyShowArchived(mainPopup);
                    if (applyShowArchived) {
                        var operatorval = folderSelectionWithFilter.utils.getNextQuerySeparatorByUrl(url);
                        url += operatorval + "folderArchived=true";
                    }

                    var exceptionFolderId = $(this).parents("#Ccontenidocontenidopopup").find("#exceptionFolder").val();
                    $(popupContent).load(url + " #popupContent", { popupCaseFolderMultiResult: true, exceptionFolder: exceptionFolderId, allowSelectOnlyCaseFolders: parameters.allowSelectOnlyCaseFolders/*, filterString: filterString, searchIn: "folders", state: "all"*/ }, function () {
                        //Mas información en carpetas y expedientes del explorador, para que funcione debe tener un atributo llamado "moredetails"
                        $("[moredetails] > a[Id] > img").parent().tooltipster({
                            animation: "fade",
                            delay: 500,
                            theme: "my-custom-theme",
                            position: "top-right",
                            content: $("<strong> Cargando...<strong>"),
                            functionBefore: function (origin, continueTooltip) {

                                // we'll make this function asynchronous and allow the tooltip to go ahead and show the loading notification while fetching our data
                                continueTooltip();

                                var id = origin.attr("Id");

                                if (id.indexOf("_") > -1) {
                                    id = id.split("_")[1];
                                }

                                // next, we want to check if our data has already been cached
                                if (origin.data("ajax") !== "cached") {
                                    $.ajax({
                                        type: "POST",
                                        url: AppConfig.baseUrl + "Document/Documents/GetMinFolderInfo",
                                        data: "Id=" + id,
                                        dataType: "json",
                                        success: function (data) {
                                            origin.tooltipster("content", $(data.reason)).data("ajax", "cached");
                                        }
                                    });
                                }
                            }
                        });
                    });

                    return false;
                };

            }
        }
    };
} (jQuery));