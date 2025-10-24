(function ($, adapting) {

    var fieldsNS = adapting.namespace("adapting.extensions.fields");
    fieldsNS.organizationDataBaseLink = fieldsNS.organizationDataBaseLink || {

        onReady: function (fieldName, url, orgType, orgParent) {

            // Al presionar cualquier tecla sobre el metadato OrganizationDAtaBaseLink
            $("#" + fieldName).keyup(function (e) {
                // BackSpace || Delete
                if (e.keyCode == 8 || e.keyCode == 46) {
                    if ($("#" + fieldName).val() == "") {

                        $("#" + fieldName + "orgForm").remove();
                        setVisibleActions(fieldName, true, false, false, false);
                    }
                }
            });

            // Submit del formulario del documento
            $("form").submit(function () {
                if ($("#" + fieldName).val() == "") {
                    $("#field" + fieldName).val("");
                }
                $("#" + fieldName + "orgForm").remove();
            });

            $("#" + fieldName).focus(function () {
                
                /*$(".ui-autocomplete").hide();

                if ($("#" + fieldName).val() != "") {

                    openOrgForm(fieldName, $("#" + fieldName).val(), orgType, orgParent);
                    $("#field" + fieldName).val($("#" + fieldName).val());

                    $("#" + fieldName + "view").empty();
                    $("#" + fieldName + "view").append("<a href='" + AppConfig.baseUrl + "Core/Organizations/Show/" + $("#" + fieldName).val() + "'>Ver</a>");

                    $("#" + fieldName + "print").empty();
                    $("#" + fieldName + "print").append("<a href=\"javaScript:generateTag('" + fieldName + "');\">Etiquetar</a>");

                    setVisibleActions(fieldName, true, false, true, true);
                }*/

                editOrganization(fieldName, orgType, orgParent);
            });

            // AutoCompletar del metadato OrganizationDataBaseLink
            $("#" + fieldName).autocomplete({

                // Carga el resultado de lo digitado en el metadato
                source: function (request, response) {

                    $("#" + fieldName + "orgForm").remove();

                    $.ajax({

                        url: url,
                        type: 'post',
                        dataType: "json",

                        data: {
                            orgName: $("#" + fieldName).val(),
                            orgType: orgType,
                            orgParent: orgParent
                        },

                        success: function (data) {

                            $(".ui-autocomplete").css('background-color', 'white');
                            setVisibleActions(fieldName, true, false, false, false);

                            // Si hay organizaciones que comiencen con la cadena digitada
                            if (data != "") {

                                response($.map(data, function (item) {

                                    /*var contact = "";

                                    if (typeof item.contactName != "undefined" && item.contactName != "") {
                                        contact = " (" + item.contactName + ")"
                                    }*/

                                    return {
                                        label: item.name + " (" + item.code + ")",
                                        value: item.name,
                                        val: item.id
                                    }
                                }));

                                // Si NO hay organizaciones que comiencen con la cadena digitada
                            } else {

                                $(".ui-autocomplete").hide();

                                if ($("#" + fieldName).val() != "") {

                                    $("#field" + fieldName).val("");
                                    //openOrgForm(fieldName, "", orgType, orgParent);
                                    setVisibleActions(fieldName, true, false, false, false);
                                }
                            }
                        }
                    });
                },

                // Al seleccionar uno de las organizaciones
                select: function (event, ui) {

                    $(".ui-autocomplete").hide();

                    if ($("#" + fieldName).val() != "") {

                        openOrgForm(fieldName, ui.item.val, orgType, orgParent);
                        $("#field" + fieldName).val(ui.item.val);

                        $("#" + fieldName + "view").empty();
                        $("#" + fieldName + "view").append("<a href='" + AppConfig.baseUrl + "Core/Organizations/Show/" + ui.item.val + "'>Ver</a>");

                        $("#" + fieldName + "print").empty();
                        $("#" + fieldName + "print").append("<a href=\"javaScript:generateTag('" + fieldName + "');\">Etiquetar</a>");

                        setVisibleActions(fieldName, true, false, true, true);
                    }
                },
                delay: 750,
                minLength: 3
            });
        },

        // Al guardar una organización
        saveOrganization: function (fieldName, orgId, orgType, orgParent) {

            var array = $("#" + fieldName + "orgForm :input").serializeArray();

            $.ajax({

                url: AppConfig.baseUrl + "Core/OrganizationDataBaseLink/ValidateRequiredFields",
                type: 'post',
                dataType: "json",

                data: {
                    fieldName: fieldName,
                    orgId: orgId,
                    orgType: orgType,
                    orgParent: orgParent,
                    array: JSON.stringify(array)
                },

                success: function (data) {

                    if (data) {
                        alert(data);
                    }
                    else {

                        $.ajax({

                            url: AppConfig.baseUrl + "Core/OrganizationDataBaseLink/ValidateOrganizationCode",
                            type: 'post',
                            dataType: "json",

                            data: {
                                orgId: orgId,
                                orgCode: $("#" + fieldName + "_code").val(),
                                codeGenerate: $("#" + fieldName + "generatedCode").val()
                            },

                            success: function (data) {

                                if (data == false) {
                                    alert("El código ya existe en abox debe modificarlo");
                                }
                                else {

                                    var codeGenerate = $("#" + fieldName + "generatedCode").val();

                                    $.ajax({

                                        url: AppConfig.baseUrl + "Core/OrganizationDataBaseLink/SaveOrganization",
                                        type: 'post',
                                        dataType: "json",

                                        data: {
                                            fieldName: fieldName,
                                            orgId: orgId,
                                            orgType: orgType,
                                            orgParent: orgParent,
                                            array: JSON.stringify(array),
                                            codeGenerate: codeGenerate
                                        },

                                        success: function (data) {

                                            if (data == false) {
                                                alert("El código ya existe en abox debe modificarlo");
                                            }
                                            else {
                                                var organization;

                                                $.map(data, function(item) {
                                                    organization = item;
                                                });

                                                $("#" + fieldName).val($("#" + fieldName + "_name").val());
                                                $("#field" + fieldName).val(organization.id);
                                                $("#" + fieldName + "orgForm").remove();

                                                $("#" + fieldName + "edit").empty();
                                                $("#" + fieldName + "edit").append("<a href=\"javaScript:editOrganization('" + fieldName + "', '" + orgType + "', '" + orgParent + "');\">Editar</a>");

                                                $("#" + fieldName + "view").empty();
                                                $("#" + fieldName + "view").append("<a href='" + AppConfig.baseUrl + "Core/Organizations/Show/" + organization.id + "'>Ver</a>");

                                                $("#" + fieldName + "print").empty();
                                                $("#" + fieldName + "print").append("<a href=\"javaScript:generateTag('" + fieldName + "');\">Etiquetar</a>");

                                                //////////////////////// se modifica enlace edit
                                                setVisibleActions(fieldName, true, false, true, true);
                                            }
                                        }

                                    });
                                }
                            }
                        });

                    }

                }

            });
        },

        // Al cancelar el guardado de una organización
        onCancelButtonClick: function (fieldName) {

            $("#" + fieldName + "orgForm").remove();

            if ($("#" + fieldName).val() == "") {
                $("#field" + fieldName).val("");
                setVisibleActions(fieldName, true, false, false, false);
            }
            else {

                if ($("#field" + fieldName).val() == "") {
                    setVisibleActions(fieldName, true, false, false, false);
                }
                else {
                    //////////////////////// se modifica enlace edit
                    setVisibleActions(fieldName, true, false, true, true);
                }
            }
        }
    };

} (jQuery, adapting));

// Nueva organización
function newOrganization(fieldName, orgType, orgParent) {

    $("#" + fieldName + "orgForm").remove();
    $("#field" + fieldName).val("");

    if ($("#" + fieldName).val() != "") {
        $(".ui-autocomplete").hide();
    }

    setVisibleActions(fieldName, true, false, false, false);
    openOrgForm(fieldName, "", orgType, orgParent);    
}

// Editar organización
function editOrganization(fieldName, orgType, orgParent) {

    $("#" + fieldName + "orgForm").remove();

    if ($("#" + fieldName).val() != "") {
        $(".ui-autocomplete").hide();
        setVisibleActions(fieldName, true, false, true, true);
        openOrgForm(fieldName, $("#field" + fieldName).val(), orgType, orgParent);        
    }
}

// Abrir formulario de organización en capa debajo del metadato
function openOrgForm(fieldName, id, orgType, orgParent) {    
    $("#tdfield" + fieldName).append("<div id='" + fieldName + "orgForm' style='no-repeat; height:auto; width:400px; border: 1px solid #d0d0d0; display: none;'></div>");
    $("#" + fieldName + "orgForm").load(AppConfig.baseUrl + "Core/OrganizationDataBaseLink/GetOrgForm", { id: id, orgType: orgType, orgParent: orgParent, fieldName: fieldName, name: $("#" + fieldName).val() }, function () {
        //$("#" + fieldName + "orgForm").show();
    });
}

// Generar etiqueta
function generateTag(fieldName) {

    if ($("#field" + fieldName).val() == "") {
        alert("Debe seleccionar una organización válida");
        return;
    }
    //Plugin etiquetado masivo
    $('#orgId').val($('#field' + fieldName).val());
    $("#popupLabelMetadataOptions").dialog("open");
    document.getElementById('ui-dialog-title-popupLabelMetadataOptions').innerHTML = 'Etiqueta organización';
    //--- fin
    //Antes era así
    //$.fileDownload(AppConfig.baseUrl + "Core/OrganizationDataBaseLink/GenerateTag", { httpMethod: "GET", data: { orgId: $('#field' + fieldName).val(), documentCode: $('#hdocumentCode').val() }});
}

// Generar etiqueta en modo ver del documento
function generateTagInViewMode(orgId) {
    //Plugin etiquetado masivo de metadato
    $('#orgId').val(orgId);
    $("#popupLabelMetadataOptions").dialog("open");
    document.getElementById('ui-dialog-title-popupLabelMetadataOptions').innerHTML = 'Etiqueta organización';
    //--- fin
    //Antes era así
   // $.fileDownload(AppConfig.baseUrl + "Core/OrganizationDataBaseLink/GenerateTag", { httpMethod: "GET", data: { orgId: orgId, documentCode: $('#Code').val() }});
}
//Plugin etiquetado masivo de metadato
function fCreateLabelForMetadata() {
    $.fileDownload(AppConfig.baseUrl + "Core/CustomTags/CreateLabelForMetadata", { httpMethod: "GET", data: { Id: $('#code').val(), orgId: $('#orgId').val(), firstPosition: popupLabelMetadataOptionsfirstPosition.value, elementsAmount: popupLabelMetadataOptionselementsAmount.value, printers: popupLabelMetadataOptionsprinters.value} });
    $('#popupLabelMetadataOptions').dialog('close');
   }

// Mostar/Ocultar acciones
function setVisibleActions(fieldName, newVisible, editVisible, viewVisible, printVisible) {

    if (newVisible == true) {
        $("#" + fieldName + "new").show();
    }
    else {
        $("#" + fieldName + "new").hide();
    }

    if (editVisible == true) {
        $("#" + fieldName + "edit").show();
    }
    else {
        $("#" + fieldName + "edit").hide();
    }

    if (viewVisible == true) {
        $("#" + fieldName + "view").show();
    }
    else {
        $("#" + fieldName + "view").hide();
    }

    if (printVisible == true) {
        $("#" + fieldName + "print").show();
    }
    else {
        $("#" + fieldName + "print").hide();
    }
}