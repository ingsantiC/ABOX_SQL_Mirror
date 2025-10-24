(function ($) {
    var urlUtils = adapting.common.url.utils;
    var organizationPopups = adapting.namespace("adapting.extensions.popups.organization"),
        customSelectionPopup = organizationPopups["custom-selection"] = organizationPopups["custom-selection"] || {
            deleteTarget: function (p) {
                var thisId = $(p).attr("Id");

                var Id = thisId.substring(7, thisId.length);
                //$(/*"#check-" + */thisId).attr("checked", false);
                $(p).parents("#Ccontenidocontenidopopup").find("#check-" + Id).attr("checked", false);
                $(p).parents("#Ccontenidocontenidopopup").find("#check_all").attr('checked', false);
                $(p).remove();
            },
            resetselectedtargets: function () {
                var that = this;
                $(".picker-target-list > .row").each(function () {
                    that.deleteTarget(this);
                });
            },
            getSelectedIds: function (mainPopup) {
                var objs = mainPopup.find(".picker-target-list > .row"),
                    ids = "";

                jQuery.each(objs, function (i, val) {

                    //Crea un string con los items q estan seleccionados
                    var id = val.id.substr(val.id.lastIndexOf('_') + 1, val.id.length - val.id.lastIndexOf('_') - 1);

                    if (i > 0) {
                        ids += ',';
                    }

                    ids += id;
                });
                return ids;
            }
        };

    customSelectionPopup["organization-explorer"] = customSelectionPopup["organization-explorer"] || {
        events: {
            itemCheck: function (prefixVal, mainPopup, simpleresult) {
                return function () {
                    var checked = $(this).attr("checked");
                    var chkId = $(this).attr("value");

                    var selectedsdiv = mainPopup.find(".picker-target-list");

                    if (checked) {
                        if (simpleresult == true) {

                            selectedsdiv.empty();

                            mainPopup.find(".item_check").attr("checked", false);
                        }

                        $(this).attr("checked", true);

                        selectedsdiv.append('<span class="row" id="target-' + chkId + '" >' + $("#line-" + chkId).text() + ' </span> ');
                    }
                    else {
                        selectedsdiv.find("#target-" + chkId).remove();
                    }
                };
            }
        }
    };

    customSelectionPopup["organizations-tree"] = customSelectionPopup["organizations-tree"] || {
        events: {
            toggleItem: function (elem) {
                config = new Object();

                config.url = AppConfig.baseUrl + "Core/Organizations/GetChildOrganizationBrowser?excludedOrganizationId=" + $("#excludedOrganizationId").val();

                if ($(elem).hasClass("hasChildren")) {
                    var childList = $(elem).removeClass("hasChildren").find("ul");
                    childList.empty();
                    load(config, $(elem).attr("id"), childList, $(elem));
                }
            },
            itemClick: function (labelName, mainPopup) {
                return function (e) {

                    var params = jQuery.param($("#" + labelName + "Filtros input, #" + labelName + "Filtros select"));

                    e.preventDefault();

                    var url = $(this).attr("href");
                    var url = url.replace('/List?', '/ListFrag?');

                    var popupContents = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");

                    var popupContent;


                    if (popupContents.length > 0) {
                        popupContent = popupContents[0];
                    }
                    else {
                        popupContent = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");
                    }

                    var operatorval = urlUtils.getNextQuerySeparatorByUrl(url);

                    url = url + operatorval + params + "&labelName=" + labelName;

                    var selectedIds = customSelectionPopup.getSelectedIds(mainPopup);

                    $('#' + labelName + '-listFrag').load(url, { selectedIds: selectedIds });

                    var idUrl = $(this).attr("href");

                    if (labelName == "parentId") {
                        if ($("#" + labelName + "-picker-target-list").size() > 0) {
                            $("#" + labelName + "-picker-target-list").empty();
                        }
                        $("#" + labelName + "-picker-target-list").append('<span class="row" id="target-' + labelName + '_' + idUrl.split('=')[1] + '">' + $(this).text() + '</span>');
                    }
                    else {

                        var isSelected = false;

                        $("#" + labelName + "-picker-target-list span").each(function (index) {
                            var id = $(this).attr('id');
                            var realId = id.split('_')[1];

                            if (realId == idUrl.split('=')[1]) {
                                isSelected = true;
                            }
                        })

                        if (isSelected == false) {
                            $("#" + labelName + "-picker-target-list").append('<span class="row" id="target-' + labelName + '_' + idUrl.split('=')[1] + '">' + $(this).text() + '</span>');
                        }
                                               
                    }
                };

            }
        }
    };

    customSelectionPopup["organization-filter"] = customSelectionPopup["organization-filter"] || {
        clear: function (mainPopup) {
            mainPopup.find('#Filtros #filterString').val('');
            mainPopup.find('#Filtros [name="Remove"]').hide();
            mainPopup.find('#Filtros #archived').attr('checked', false);
        },
        events: {
            applyFilter: function (prefixVal, mainPopup, url) {

                var params = jQuery.param($("#" + prefixVal + "Filtros input, #" + prefixVal + "Filtros select"));

                var completeUrl;

                var selectedIds = customSelectionPopup.getSelectedIds(mainPopup);

                url = url.replace(/([?|&]parentId=)[^\&]+/, '');

                if (url.indexOf('?') == -1) {
                    completeUrl = url + "?" + params + "&selectedIds=" + selectedIds + "&labelName=" + prefixVal;
                }
                else {
                    completeUrl = url + "&" + params + "&selectedIds=" + selectedIds + "&labelName=" + prefixVal;
                }

                $("#" + prefixVal + "Filtros").load(completeUrl + " #" + prefixVal + "Filtros", function () {
                    $(".listContentTemp").show();
                });

                $("#" + prefixVal + "PopupListContent").load(completeUrl + " #" + prefixVal + "PopupListContent", function () {
                    $(".listContentTemp").show();
                    countChecked();
                });
                
            },
            resetFilter: function (prefixVal, mainPopup, url) {
                $("#" + prefixVal + "Filtros input, #" + prefixVal + "Filtros select").not(".Except").each(function () {
                    $(this).val("");
                });

                var completeUrl;

                var params = jQuery.param($("#" + prefixVal + "Filtros input, #" + prefixVal + "Filtros select"));

                var selectedIds = customSelectionPopup.getSelectedIds(mainPopup);

                if (url.indexOf('?') == -1) {
                    completeUrl = url + "?" + params + "&selectedIds=" + selectedIds + "&labelName=" + prefixVal;

                }
                else {
                    completeUrl = url + "&" + params + "&selectedIds=" + selectedIds + "&labelName=" + prefixVal;
                }

                $("#" + prefixVal + "Filtros").load(completeUrl + " #" + prefixVal + "Filtros", function () {
                    $(".listContentTemp").show();
                });

                $("#" + prefixVal + "PopupListContent").load(completeUrl + " #" + prefixVal + "PopupListContent", function () {
                    $(".listContentTemp").show();
                });
            }
        }
    };
    customSelectionPopup["organization-paginator"] = customSelectionPopup["organization-paginator"] || {
        events: {
            itemClick: function (prefixVal, mainPopup, parameters) {
                return function () {
                    var url = $(this).attr("href");

                    var aClass = $(this).attr("class");

                    var prefix = aClass.substring("prefixListContent_".length, aClass.length);

                    var listContentId = prefix + "ListContent";

                    var isPopupList = $(this).parents("#Ccontenidocontenidopopup");

                    if (isPopupList.length > 0) {
                        //En el caso que sea un listado de un popup, se le tiene q pasar los ids seleccionados.

                        var selectedIdsIndex = url.indexOf("selectedIds=");

                        var nexampIndex = url.indexOf("&", selectedIdsIndex);

                        if (selectedIdsIndex != -1 && nexampIndex != -1) {

                            //Elimina de la ruta actual el parametro selectedIds;

                            var selectedidsStr = url.substring(selectedIdsIndex - 1, nexampIndex);

                            var urlWithoutSelectedIds = url.replace(selectedidsStr, "");

                            var objs = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list > .row");

                            var ids = "";

                            jQuery.each(objs, function (i, val) {

                                //Crea un string con los items q estan seleccionados
                                var id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);

                                if (i > 0) {
                                    ids += ',';
                                }

                                ids += id;
                            });

                            //Reconstruye la url antes de paguinar.
                            var newUrl = urlWithoutSelectedIds + "&selectedIds=" + ids;

                            url = newUrl;
                        }

                    }

                    // Busca el div donde se debe recargar el contenido del listado despues de paginar, esto se hace para que en los popups recarge
                    // en el contenido que toca.
                    var listContentwrapper = $(this).parents("#" + listContentId);

                    if (listContentwrapper.length > 0) {
                        $(listContentwrapper).load(url + " #" + listContentId, function () {
                            $(".listContentTemp").show();
                        });
                        return false;
                    }
                };

            }
        }
    };
} (jQuery));