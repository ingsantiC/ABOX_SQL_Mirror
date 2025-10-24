(function ($, adapting) {

    var fieldsNs = adapting.namespace("adapting.extensions.fields");
    fieldsNs.masterList = fieldsNs.masterList || {
        createAutocomplete: function (selector, url, filter, masterListCode, showChild) {
            createAutocompleteFun(selector, url, filter, masterListCode, showChild);
        }
    };

    function createAutocompleteFun(selector, url, filter, masterListCode, showChild) {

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
                                    return {
                                        label: item.value,
                                        value: item.value, 
                                        val: item.id,
                                        code: item.code,
                                        hasChild: item.hasChild,
                                        codeMasterList: item.codeMasterList,
                                        nameMasterList: item.nameMasterList
                                    };
                                }));
                            }
                        }
                    });
                },
                select: function (event, ui) {
                    cleanLastInput(event.target.getAttribute("id"));
                    updateFieldValue(event.target.getAttribute("id"), "{'id': '" + ui.item.val + "','code': '" + ui.item.code + "'}");
                    if (ui.item.hasChild && showChild.toLowerCase() === "true") {
                        var fieldName = event.target.getAttribute("id");
                        var fieldIdBase = "";
                        var lastIndex = fieldName.lastIndexOf("_");
                        if (lastIndex > 0) {
                            fieldIdBase = fieldName.substring(0, lastIndex);
                        }
                        var index = $("#container_" + fieldIdBase).find("input[id^='" + fieldIdBase + "']:visible")
                            .length + 1;
                        $("#container_" + fieldIdBase).append("<input id=\"" + fieldIdBase + "_" + index + "\"/ type=\"text\" placeholder=\""+ui.item.nameMasterList+"\">");
                        $("#container_" + fieldIdBase).append("<input id=\"" + fieldIdBase + "_" + index + "_Value\" type=\"hidden\"/>");
                        
                        createAutocompleteFun("" + fieldIdBase + "_" + index + "",
                            url,
                            filter,
                            ui.item.codeMasterList,
                            showChild);
                    }
                    $(".ui-autocomplete").hide();
                }, minLength: 0,
                close: function (event, ui) {
                    if ($(this).val() === "") {
                        cleanLastInput(event.target.getAttribute("id"));
                        updateFieldValue(event.target.getAttribute("id"),"");
                    }
                }
            }).focus(function (event, ui) {
                if ($(this).val() === "") {
                    $(this).autocomplete("search");
                }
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
    function updateFieldValue(fieldName,newValue) {
        var fieldIdBase = "";
        var lastIndex = fieldName.lastIndexOf("_");
        if (lastIndex > 0) {
            fieldIdBase = fieldName.substring(0, lastIndex);
        }

        $("#" + fieldName + "_Value").val(newValue);
        $("#" + fieldName + "_ForCompress").val($("#" + fieldName + "_Value").val());

        var inputs = $("#container_" + fieldIdBase).find("input[id$='_Value']:hidden");
        var result = "";
        inputs.each(function (index, input) {
            if (index === 0) {
                result = input.getAttribute("value");
            } else {
                result = result + "," + input.getAttribute("value");
            }
        });
        $("#" + fieldIdBase.substring(1,fieldIdBase.length)).val(result);
    }
}(jQuery, adapting));