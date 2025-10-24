(function ($, adapting) {

    var fieldsNs = adapting.namespace("adapting.extensions.fields");
    fieldsNs.masterList = fieldsNs.masterList || {
        createAutocomplete: function (selector, url, filter, masterListCode, showChild, isNew = false, isOtherUser = true, fieldSearch = "") {
            createAutocompleteFun(selector, url, filter, masterListCode, showChild, isNew, isOtherUser, fieldSearch);
        }
    };

    function createAutocompleteFun(selector, url, filter, masterListCode, showChild, isNew = false, isOtherUSer = true, fieldSearch = "") {

        var input = $("#" + selector);
        if (input.length !== 0) {
            input.autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: url,
                        type: "post",
                        dataType: "json",

                        data: {
                            masterListId: masterListCode,
                            query: $("#" + selector).val(),
                            filter: filter
                        },

                        success: function (data) {
                            if (data !== "") {
                                response($.map(data, function (item) {
                                    if (isOtherUSer) {

                                        if (!item.isInactive) {
                                            return {
                                                label: item.value,
                                                value: item.value,
                                                val: item.id,
                                                hasChild: item.hasChild,
                                                codeMasterList: item.codeMasterList,
                                                nameMasterList: item.nameMasterList,
                                                isInactive: item.isInactive
                                            };
                                        }
                                        else {
                                            if (!isNew) {
                                                return {
                                                    label: item.value,
                                                    value: null,
                                                    val: item.id,
                                                    hasChild: item.hasChild,
                                                    codeMasterList: item.codeMasterList,
                                                    nameMasterList: item.nameMasterList,
                                                    isInactive: item.isInactive
                                                };
                                            }
                                        }
                                    }
                                    else {
                                        return {
                                            label: item.value,
                                            value: item.value,
                                            val: item.id,
                                            hasChild: item.hasChild,
                                            codeMasterList: item.codeMasterList,
                                            nameMasterList: item.nameMasterList,
                                            isInactive: item.isInactive
                                        };
                                    }
                                }));
                            }
                        }
                    });
                },
                select: function (event, ui) {
                    if (!ui.item.isInactive && isOtherUSer || !isOtherUSer) {
                        cleanLastInput(event.target.getAttribute("id"));
                        var fieldSearchId = $("#" + event.target.getAttribute("id")).siblings("input[id*='SpecificMetadata']").first().attr('id');
                        updateFieldValue(event.target.getAttribute("id"), ui.item.val, fieldSearchId);
                        if (ui.item.hasChild && showChild.toLowerCase() === "true") {
                            var fieldName = event.target.getAttribute("id");
                            var fieldIdBase = "";
                            var lastIndex = fieldName.lastIndexOf("_");
                            if (lastIndex > 0) {
                                fieldIdBase = fieldName.substring(0, lastIndex);
                            }
                            var index = $("#container_" + fieldIdBase).find("input[id^='" + fieldIdBase + "']:visible")
                                .length + 1;
                            $("#container_" + fieldIdBase).append("<input id=\"" + fieldIdBase + "_" + index + "\"/ type=\"text\" placeholder=\"" + ui.item.nameMasterList + "\">");
                            $("#container_" + fieldIdBase).append("<input id=\"" + fieldIdBase + "_" + index + "_Value\" type=\"hidden\"/>");
                            $("#" + fieldIdBase.substring(1, fieldIdBase.length)).val($("#" + fieldIdBase.substring(1, fieldIdBase.length)).val() + ",");
                            if (fieldSearchId && fieldSearchId != "") {
                                $("#" + fieldSearchId).val($("#" + fieldSearchId).val() + ",");
                            }

                            createAutocompleteFun("" + fieldIdBase + "_" + index + "",
                                url,
                                filter,
                                ui.item.codeMasterList,
                                showChild, isNew, isOtherUSer);
                        }
                        $(".ui-autocomplete").hide();
                    }
                }, minLength: 0,
                close: function (event, ui) {
                    if ($(this).val() === "") {
                        cleanLastInput(event.target.getAttribute("id"));
                        updateFieldValue(event.target.getAttribute("id"), "", fieldSearch);
                    }
                }
            }).focus(function (event, ui) {
                //if ($(this).val() === "") {
                //    $(this).autocomplete("search");
                //}
            });
        }

    }
    function cleanLastInput(fieldName) {
        var fieldIdBase = "";
        var lastIndex = fieldName.lastIndexOf("_");
        if (lastIndex > 0) {
            fieldIdBase = fieldName.substring(0, lastIndex);
        }
        var inputs = $("#container_" + fieldIdBase).find("input[id^='" + fieldIdBase + "']:visible");
        var remove = false;
        inputs.each(function (index, input) {
            if (remove) {
                $("#" + input.getAttribute("id") + "_Value").remove();
                input.remove();
            }
            if (input.getAttribute("id") === fieldName) {
                remove = true;
            }
        });
    }
    function updateFieldValue(fieldName,newValue,fieldSearch = "") {
        var fieldIdBase = "";
        var lastIndex = fieldName.lastIndexOf("_");
        if (lastIndex > 0) {
            fieldIdBase = fieldName.substring(0, lastIndex);
        }

        $("#" + fieldName + "_Value").val(newValue);

        var inputs = $("#container_" + fieldIdBase).find("input[id$='_Value']:hidden");
        var result = "";
        inputs.each(function (index, input) {
            if (index === 0) {
                result = input.getAttribute("value");
            } else {
                result = result + "," + input.getAttribute("value");
            }
        });
        $("#" + fieldIdBase.substring(1, fieldIdBase.length)).val(result);

        if (fieldSearch && fieldSearch != "") {
            $("#" + fieldSearch).val(result);
        }
    }
}(jQuery, adapting));