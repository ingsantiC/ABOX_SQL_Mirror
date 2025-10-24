(function ($, adapting) {

    var fieldsNS = adapting.namespace("adapting.extensions.fields");
    fieldsNS.organizationDataBaseLinkForCompress = fieldsNS.organizationDataBaseLinkForCompress || {

        onReady: function (fieldName, hiddenName, url, orgType, orgParent) {

            // Al presionar cualquier tecla sobre el metadato OrganizationDAtaBaseLink
            $("#visible" + fieldName).keyup(function (e) {
                // BackSpace || Delete
                if (e.keyCode == 8 || e.keyCode == 46) {
                    if ($("#visible" + fieldName).val() == "") {
                        $("#" + hiddenName).val("");
                    }
                }
            });
            
            // AutoCompletar del metadato OrganizationDataBaseLink
            $("#visible" + fieldName).autocomplete({

                // Carga el resultado de lo digitado en el metadato
                source: function (request, response) {

                    $.ajax({

                        url: url,
                        type: 'post',
                        dataType: "json",

                        data: {
                            orgName: $("#visible" + fieldName).val(),
                            orgType: orgType,
                            orgParent: orgParent
                        },

                        success: function (data) {

                            $(".ui-autocomplete").css('background-color', 'white');

                            // Si hay organizaciones que comiencen con la cadena digitada
                            if (data != "") {
                                response($.map(data, function (item) {

                                    return {
                                        label: item.name + " (" + item.code + ")",
                                        value: item.name,
                                        val: item.id,
                                        code: item.code
                                    }
                                }));
                                // Si NO hay organizaciones que comiencen con la cadena digitada
                            } else {
                                $(".ui-autocomplete").hide();
                                if ($("#visible" + fieldName).val() != "") {
                                    $("#" + hiddenName).val("");
                                }
                            }
                        }
                    });
                },

                // Al seleccionar una de las organizaciones
                select: function (event, ui) {
                    $(".ui-autocomplete").hide();
                    if ($("#visible" + fieldName).val() != "") {
                        $("#" + hiddenName).val("{'id': '" + ui.item.val + "','code': '" + ui.item.code + "'}");
                    }
                }
            });
        }
    };

} (jQuery, adapting));