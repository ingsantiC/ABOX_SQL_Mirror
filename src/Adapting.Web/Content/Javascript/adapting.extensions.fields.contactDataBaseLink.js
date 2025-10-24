var selectedId = [];
(function ($, adapting) {

    var fieldsNS = adapting.namespace("adapting.extensions.fields");
    fieldsNS.contactDataBaseLink = fieldsNS.contactDataBaseLink || {

        onReady: function (fieldName, url, contactType, allowEdit, advancendSearch = false) {

            // Al presionar cualquier tecla sobre el metadato 
            $("#" + fieldName).keyup(function (e) {
                // BackSpace || Delete
                if (e.keyCode == 8 || e.keyCode == 46) {
                    if ($("#" + fieldName).val() == "") {

                        $("#" + fieldName + "contactForm").remove();
                        setVisibleActions(fieldName, true, false, false, false);
                    }
                }
               //PRIMERA MEJORA SSPD CONTACT #25005 El campo es alfanumérico
                var regex = /^[a-zA-Z0-9 ]+$/;
                if (!regex.test($("#" + fieldName).val())) {
                    $("#" + fieldName).val($("#" + fieldName).val().slice(0, -1));
                    alert("Solo se permiten caracteres Alfanuméricos, se borrara el ultimo caracter digitado.");
                } 
            });

            // Submit del formulario del documento
            $("form").submit(function () {
                if ($("#" + fieldName).val() == "") {
                    $("#field" + fieldName).val("");
                }
                $("#" + fieldName + "contactForm").remove();
            });
           

            // AutoCompletar del metadato ContactDataBaseLink
            $("#" + fieldName).autocomplete({
                
                // Carga el resultado de lo digitado en el metadato
                source: function (request, response) {
                    $("#" + fieldName + "contactForm").remove();

                    $.ajax({

                        url: url,
                        type: 'post',
                        dataType: "json",

                        data: {
                            stringFilter: $("#" + fieldName).val(),
                            contactType: contactType                           
                        },

                        success: function (data) {

                            $(".ui-autocomplete").css('background-color', 'white');
                            setVisibleActions(fieldName, true, false, false, false);

                            // Si hay baseContacts que comiencen con la cadena digitada
                            if (data != "") {

                                response($.map(data, function (item) {

                                    return {
                                        label: item.name + " (" + item.code + ") - " + " (" + item.email + ") - " + item.type,
                                        value: item.name,
                                        val: item.id,
                                        typeCode: item.typeCode 
                                    }
                                }));

                                // Si NO hay baseContacts que comiencen con la cadena digitada
                            } else {

                                $(".ui-autocomplete").hide();

                                if ($("#" + fieldName).val() != "") {

                                    $("#field" + fieldName).val("");    
                                    setVisibleActions(fieldName, true, false, false, false);
                                }
                            }
                        }
                    });
                },

                // Al seleccionar uno de los contactos
                select: function (event, ui) {
                    $(".ui-autocomplete").hide();

                    if ($("#" + fieldName).val() != "") {

                        //openContactForm(fieldName, ui.item.val, ui.item.typeCode, ui.item.typeCode, allowEdit);                     
                        $("#field" + fieldName).val(ui.item.val);

                        if (String(advancendSearch).toLowerCase() == "true") {

                            try {
                                updateDialog(ui.item.val, "value_0_SpecificMetadata", ui.item.label, fieldName);
                            }
                            catch (e) {
                                console.log(e);
                            }

                        } else {
                            
                            $("#" + fieldName + "view").empty();
                            $("#" + fieldName + "view").append("<a href='" + AppConfig.baseUrl + ui.item.typeCode + "/" + ui.item.typeCode + "/Show/" + ui.item.val + "'>Ver</a>");
                            $("#" + fieldName + "typeSelected").val(ui.item.typeCode);

                            $("#" + fieldName + "edit a").attr("href", "javaScript:editContact('" + fieldName + "', '" + ui.item.typeCode + "', '" + allowEdit + "');");
                            //$("#" + fieldName + "edit").show();
                            //esto se hace para no permitir edidar el contacto NO ASIGNADO
                            var codeC = ui.item.label.split("(")[1].split(")")[0];
                            if (codeC.toLowerCase() == "cronos_noasignado" || codeC == "999999999") {
                                setVisibleActions(fieldName, true, false, false, true);
                            }
                            else {
                                setVisibleActions(fieldName, true, true, true, true);
                            }
                        }

                    }
                },
                //PRIMERA MEJORA SSPD CONTACT #25005 minLength cantidad limite para comensar a buscar
                delay: 750,
                minLength: 5
            });
        },

        // Al guardar un contacto
        saveContact: function (fieldName, contactId, contactType, allowEdit) {

            id = document.getElementById("ids_check");
            var array = $("#" + fieldName + "contactForm :input").serializeArray();
			var code = "";
			var iten = array.filter(e=> e.name.includes("_code"));
			code = iten !=null ? iten[0].value : "";

            $.ajax({

                url: AppConfig.baseUrl + contactType + "/" + contactType + "/ValidateRequiredFields",
                type: 'post',
                dataType: "json",

                data: {
                    fieldName: fieldName,
                    contactId: contactId,
                    contactType: contactType,                  
                    array: JSON.stringify(array)
                },

                success: function (data) {

                    if (data) {
                        alert(data);
                    }
                    else {

                        $.ajax({

                            url: AppConfig.baseUrl + contactType + "/" + contactType + "/ValidateContactCode",
                            type: 'post',
                            dataType: "json",

                            data: {
                                contactId: contactId,
                                contactCode: $("#" + fieldName + "_code").val()                             
                            },

                            success: function (data) {

                                if (data == false) {
                                    alert("Ocurrio un error al validar el contacto");
                                }
                                else {                                   

                                    $.ajax({

                                        url: AppConfig.baseUrl + contactType + "/" + contactType + "/SaveContact",
                                        type: 'post',
                                        dataType: "json",

                                        data: {
                                            ContentId: id != null && id != undefined ? id.value : "",
                                            fieldName: fieldName,
                                            contactId: contactId,
                                            contactType: contactType,                                        
                                            array: JSON.stringify(array)                                        
                                        },

                                        success: function (data) {

                                            if (data == false) {
                                                alert("Ocurrio un error al guardar el contacto");
                                            }
                                            else {
                                                var contact;

                                                $.map(data, function(item) {
                                                    contact = item;
                                                });
                                                console.log("variable filedname  ");
                                                console.log(fieldName);                                       

                                                $("#" + fieldName).val(contact.name);
                                                $("#field" + fieldName).val(contact.id);
                                                $("#" + fieldName + "contactForm").remove();

                                                $("#" + fieldName + "edit").empty();  
                                                $("#" + fieldName + "edit").append("<a href=\"javaScript:editContact('" + fieldName + "', '" + contactType + "', '" + allowEdit + "');\">Editar</a>");                                               

                                                $("#" + fieldName + "view").empty();                                                
                                            
                                                $("#" + fieldName + "view").append("<a href='" + AppConfig.baseUrl + contactType + "/" + contactType + "/Show/" + contact.id + "'>Ver</a>");                                                                                                                                        

                                                //////////////////////// se modifica enlace edit
                                                if (code.toLowerCase() == "cronos_noasignado" || code == "999999999") {
													setVisibleActions(fieldName, true, false, false, true);
												}
												else {
													setVisibleActions(fieldName, true, true, true, true);
												}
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

        // Al cancelar el guardado de una contacto
        onCancelButtonClick: function (fieldName) {

            $("#" + fieldName + "contactForm").remove();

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
                    setVisibleActions(fieldName, true, true, true, true);
                }
            }
        },

        deleteContactElement: function (id, container, fieldName) {
            fillArrSelectedIds(fieldName);

            let findPos = selectedId.indexOf(id);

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

} (jQuery, adapting));

// Nuevo contacto
function newContact(fieldName, contactType, allowEdit) {

    $("#" + fieldName + "contactForm").remove();    

    if ($("#" + fieldName).val() != "") {
        $(".ui-autocomplete").hide();
    }

    var types = contactType.split(',');
    var module = "";
    var typesSelected = "";

    if (types.length > 1) {
        typesSelected = contactType;
        contactType = "BaseContact";        
        module = "Core";        
    } else {
        module = types;
    }

    setVisibleActions(fieldName, true, false, false, false);
    openContactForm(fieldName, "", contactType, module, allowEdit, typesSelected);    
}

// Editar contacto
function editContact(fieldName, contactType, allowEdit) {

    $("#" + fieldName + "contactForm").remove();

    if ($("#" + fieldName).val() != "") {
        $(".ui-autocomplete").hide();
        //setVisibleActions(fieldName, true, false, true, true); 
        
        openContactForm(fieldName, $("#field" + fieldName).val(), contactType, contactType, allowEdit); 
    }
}

function openContactForm(fieldName, id, contactType, module, allowEdit, typesSelected = "") { 

    $("#tdfield" + fieldName).append("<div id='" + fieldName + "contactForm' style='no-repeat; height:auto; width:600px; border: 1px solid #d0d0d0; display: none;'></div>");
    $("#" + fieldName + "contactForm").load(AppConfig.baseUrl + module + "/" + contactType + "/GetContactForm", { id: id, type: contactType, fieldName: fieldName, name: $("#" + fieldName).val(), typesSelected: typesSelected, allowEdit: allowEdit }, function () {
        //$("#" + fieldName + "orgForm").show();
    });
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

function updateDialog(id, mainFieldName, innerText, fieldName) {

    let idSpan = 'target-' + mainFieldName + '_' + id + '';
    let parameter = {
        id: "" + id + "",
        container: "" + mainFieldName + ""
    };

    fillArrSelectedIds(mainFieldName);

    if ($("#picker-target-holder-" + mainFieldName).find('#' + idSpan).length === 0) {
        selectedId.push(id);
        $("#picker-target-holder-" + mainFieldName).append('<span id="' + idSpan + '" class="row tagOrg" container=\"' + parameter.container + '\" paramId=\"' + parameter.id + '\" onclick="adapting.extensions.fields.contactDataBaseLink.deleteContactElement(\'' + parameter.id + '\',\'' + parameter.container + '\', \'' + fieldName + '\');" >' + innerText + '</span>');
        updateValueHiddenInput(selectedId, mainFieldName);
    }
}

function fillArrSelectedIds(fieldName) {
    let values = $('#picker-target-holder-' + fieldName);

    if (values.length >= 1) {

        let children = values[0].children;

        for (let i = 0; i < children.length; i++) {

            let val = children[i];
            let id = $(val).attr('paramid');
            if (selectedId.indexOf(id) === -1) {
                selectedId.push(id);
            }
        }
    }
}

function updateValueHiddenInput(val, fieldName) {
    $('#' + fieldName).val(val);
}