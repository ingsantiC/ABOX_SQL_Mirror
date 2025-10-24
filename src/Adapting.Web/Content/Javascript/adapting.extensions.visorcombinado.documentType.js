
function createAutocompleteFun(selector, masterListCode, url) {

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
                        filter: ""
                    },

                    success: function (data) {
                        if (data !== "") {
                            response($.map(data, function (item) {

                                return {
                                    label: item.value+ " ["+item.code+"]",
                                    value: item.value + " [" + item.code + "]",
                                    val: item.code,
                                    hasChild: item.hasChild,
                                    codeMasterList: item.codeMasterList,
                                    nameMasterList: item.nameMasterList,
                                    isInactive: item.isInactive
                                };
                            }));
                        }
                    }
                });
            },
            select: function (event, ui) {
                $("#docType").val(ui.item.val)
                                .trigger('change');
                $(".ui-autocomplete").hide();
            }, minLength: 0,
            close: function (event, ui) {
                if ($(this).val() === "") {
                    $("#docType").val("")
                                    .trigger('change');
                }
            }
        }).focus(function (event, ui) {
            if ($(this).val() === "") {
                $(this).autocomplete("search");
            }
        });
    }
}



//function createAutocompleteTrdFun(selector, subserieId, versionId, url) {

//    var input= $("#" + selector).val();
//    if (input.length !== 0) {
//        input.autocomplete({
//            source: function (request, response) {
//                $.ajax({
//                    url: url,
//                    type: "post",
//                    dataType: "json",

//                    data: {
//                        versionId: versionId,
//                        subserie: subserieId,
//                        query: input.val(),
//                        filter: ""
//                    },

//                    success: function (data) {
//                        if (data !== "") {
//                            response($.map(data, function (item) {

//                                return {
//                                    label: item.value + " [" + item.code + "]",
//                                    value: item.value + " [" + item.code + "]",
//                                    val: item.code
//                                };
//                            }));
//                        }
//                    }
//                });
//            },
//            select: function (event, ui) {
//                $("#docType").val(ui.item.val)
//                    .trigger('change');
//                $(".ui-autocomplete").hide();
//            }, minLength: 0,
//            close: function (event, ui) {
//                if ($(this).val() === "") {
//                    $("#docType").val("")
//                        .trigger('change');
//                }
//            }
//        }).focus(function (event, ui) {
//            if ($(this).val() === "") {
//                $(this).autocomplete("search");
//            }
//        });
//    }
//}

function createAutocompleteTrdFun(selector,data) {

    var input = $("#" + selector);
    if (input.length !== 0) {
        input.autocomplete({
            source: function (request, response) {
                if (data !== "") {
                    response($.map(data, function (item) {

                        return {
                            label: item.value + " [" + item.code + "]",
                            value: item.value + " [" + item.code + "]",
                            val: item.code
                        };
                    }));
                }
                
            },
            select: function (event, ui) {
                $("#docType").val(ui.item.val)
                    .trigger('change');
                $(".ui-autocomplete").hide();
            }, minLength: 0,
            close: function (event, ui) {
                if ($(this).val() === "") {
                    $("#docType").val("")
                        .trigger('change');
                }
            }
        }).focus(function (event, ui) {
            if ($(this).val() === "") {
                $(this).autocomplete("search");
            }
        });
    }
}

