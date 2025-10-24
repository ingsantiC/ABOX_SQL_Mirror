var selectedId = [];
(function ($, adapting) {

    var fieldsNS = adapting.namespace("adapting.extensions.fields");
    fieldsNS.organizationDataBaseLinkForSearch = fieldsNS.organizationDataBaseLinkForSearch || {

        onReady: function (fieldName, url, orgType, orgParent, someone = false) {

         // Al presionar cualquier tecla sobre el metadato OrganizationDAtaBaseLink
            $("#visible" + fieldName).keyup(function (e) {
                // BackSpace || Delete
                if (e.keyCode == 8 || e.keyCode == 46) {
                    if ($("#visible" + fieldName).val() == "") {
                        $("#" + fieldName).val("");
                    }
                }
            });

            // Submit del formulario de la busqueda avanzada
            $("form").submit(function () {
                if ($("#visible" + fieldName).val() == "") {
                    if (!someone) {
                        $("#" + fieldName).val("");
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
                            orgParent: orgParent,
                            someone: someone
                        },

                        success: function (data) {

                            $(".ui-autocomplete").css('background-color', 'white');

                            // Si hay organizaciones que comiencen con la cadena digitada
                            if (data != "") {
                                response($.map(data, function (item) {

                                    /*var contact = "";

                                    if (typeof item.contactName != "undefined" && item.contactName != "") {
                                        contact = " (" + item.contactName + ")"
                                    }*/

                                    var labelText = "";
                                    if (item.enabled == true) {
                                        labelText = item.name + " (" + item.code + ")";
                                    }else {
                                        labelText = item.name + " (" + item.code + ") (Inactivo)";
                                    }

                                    return {

                                        label: labelText,
                                        value: item.name,
                                        val: item.id
                                    };
                                }));
                                // Si NO hay organizaciones que comiencen con la cadena digitada
                            } else {
                                $(".ui-autocomplete").hide();
                                if ($("#visible" + fieldName).val() != "") {
                                    $("#" + fieldName).val("");
                                }
                            }
                        }
                    });
                },

                // Al seleccionar una de las organizaciones
                select: function (event, ui) {
                    $(".ui-autocomplete").hide();
                    if ($("#visible" + fieldName).val() != "") {
                        if (!someone) {
                            $("#" + fieldName).val(ui.item.val);
                        }
                        else {
                            let label = ui.item.label;

                            updateDialog(ui.item.val, fieldName, label, fieldName);
                        }
                    }
                }
            });
        },
        deleteOrgElement: function (id, container, fieldName) {
            fillArrSelectedIds(fieldName);

            let findPos = selectedId.indexOf('o_' + id);

            if (findPos > -1) {
                selectedId.splice(findPos, 1);
                $('#target-' + container + '_' + id).remove();
                updateValueHiddenInput(selectedId.join(','), fieldName);
            }
            else {
                $('#target-' + container + '_' + id).remove();
            }
        }
    };

}(jQuery, adapting));

function updateDialog(id, mainFieldName, innerText, fieldName) {

    let idSpan = 'target-' + mainFieldName + '_' + id + '';
    let parameter = {
        id: "" + id + "",
        container: "" + mainFieldName + ""
    };

    fillArrSelectedIds(fieldName);

    if ($("#picker-target-holder-" + mainFieldName).find('#' + idSpan).length === 0) {
        selectedId.push('o_' + id);
        $("#picker-target-holder-" + mainFieldName).append('<span id="' + idSpan + '" class="row tagOrg" container=\"' + parameter.container + '\" paramId=\"' + parameter.id + '\" onclick="organizationDataBaseLinkFieldForSearch.deleteOrgElement(\'' + parameter.id + '\',\'' + parameter.container + '\', \'' + fieldName + '\');" >' + innerText + '</span>');
        updateValueHiddenInput(selectedId.join(','), fieldName);
    }
}


function updateValueHiddenInput(val, fieldName) {
    $('#' + fieldName).val(val);
    clearInput();
}

function clearInput(fieldName) {
    $("#clearFieldMetadata").click(function (e) {

        $("#visible" + fieldName).val("");
    });
}

function fillArrSelectedIds(fieldName) {
    let values = $('#picker-target-holder-' + fieldName);

    if (values.length >= 1) {

        let children = values[0].children;

        for (let i = 0; i < children.length; i++) {

            let val = children[i];
            let id = $(val).attr('paramid');
            if (selectedId.indexOf('o_' + id) === -1) {
                selectedId.push('o_' + id);
            }
        }
    }
}