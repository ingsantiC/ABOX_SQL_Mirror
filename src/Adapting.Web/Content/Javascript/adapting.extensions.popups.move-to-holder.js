(function ($) {
    var popupsExtensions = adapting.namespace("adapting.extensions.popups");
    var moveToHolderPopup = popupsExtensions["move-to-holder"] = popupsExtensions["move-to-holder"] || {
        deleteSelectedItem: function (p) {
            var thisId = $(p).attr("Id");
            var Id = thisId.substring(7, thisId.length);
            $("#" + thisId).attr("checked", false);
            $(p).parents("#Ccontenidocontenidopopup").find("#" + Id).attr("checked", false);
            $(p).parents("#Ccontenidocontenidopopup").find("#check_all").attr('checked', false);
            $(p).remove();
        },
        exploreResouce: function (prefixVal, simpleresult) {
            return function () {
                var url = $(this).attr("href");
                url = url.replace('/CaseFolders/Contents/', '/Browser/CaseFolderExplore/');
                var docId = $('#form').attr("action").split('/').slice(-1).pop();
                var popupContents = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");

                var popupContent;

                var holderSelector = $(this).parents("#Ccontenidocontenidopopup").find("#holderSelectorPopup").val();
                //var prefixVal = '<%=Model.Prefix%>';

                if (popupContents.length > 0) {
                    popupContent = popupContents[0];
                }
                else {
                    popupContent = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");
                }

                //var simpleresult = '<%=Model.SimpleCaseFolderResult %>';

                var operatorval = "?";

                if (url.indexOf("?") != -1) {

                    operatorval = "&";
                }

                url = url + operatorval + "popupHolderSelector=" + holderSelector + "&prefix=" + prefixVal + "&docId=" + docId;

                $(popupContent).load(url + " #popupContent", { popupCaseFolderMultiResult: true, simpleCaseFolderResult: simpleresult, relationsPopup: true, selectedDocument: $("#Id").val() }, function () {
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
					if(typeof  smartBrowserCaseFolderToBrowser === 'function'){ smartBrowserCaseFolderToBrowser()};
                });

                return false;
            };
        },
        clickSelectedElement: function () {
            var that = this;
            return function () {
                that.deleteSelectedItem(this);
            };
        }
    };

    moveToHolderPopup["folder-tree"] = moveToHolderPopup["folder-tree"] || {
        events: {
            itemClick: function (prefixVal) {
                return function () {
                    var url = $(this).attr("href");

                    var popupContents = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");

                    var popupContent;


                    var holderSelector = $("#holderSelectorPopup").val();
                    //var prefixVal = '<%=Model.Prefix%>';

                    if (popupContents.length > 0) {
                        popupContent = popupContents[0];
                    }
                    else {
                        popupContent = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");
                    }

                    var operatorval = "?";

                    if (url.indexOf("?") != -1) {

                        operatorval = "&";
                    }

                    url = url + operatorval + "popupHolderSelector=" + holderSelector + "&prefix=" + prefixVal;

                    $(popupContent).load(url + " #popupContent", { popupCaseFolderMultiResult: true, relationsPopup: true, prefix: prefixVal }, function() {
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
                }
            }
        }
    };

    moveToHolderPopup["holders-container"] = moveToHolderPopup["holders-container"] || {
        events: {
            checkHolder: function (mainPopup, simpleresult) {
                return function () {
                    var checked = $(this).attr("checked");
                    var chkId = $(this).attr("value");

                    var simpleresult = '<%=Model.SimpleCaseFolderResult %>';

                    var selectedsdiv = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list");

                    if (checked) {
                        if (simpleresult == 'True') {

                            selectedsdiv.empty();

                            mainPopup.attr("checked", false);
                        }

                        $(this).attr("checked", true);

                        selectedsdiv.append('<span class="row" id="' + chkId + '" >' + $("#line-" + chkId).text() + ' </span> ');
                    }
                    else {
                        selectedsdiv.find("#" + chkId).remove();
                    }
                }
            }
        }
    };

} (jQuery));