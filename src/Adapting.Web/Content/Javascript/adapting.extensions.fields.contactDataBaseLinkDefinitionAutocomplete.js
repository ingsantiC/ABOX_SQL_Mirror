(function ($, adapting) {

    var fieldsNS = adapting.namespace("adapting.extensions.fields");
    fieldsNS.contactDataBaseLinkDefinitionAutocomplete = fieldsNS.contactDataBaseLinkDefinitionAutocomplete || {  

        onReady: function (url, contactType) {

            var fieldName = "contactLinkDefaultValue"; 
            var fieldHiddenName = "ContactDataBaseLinkDefaultValue";

            // Al presionar cualquier tecla sobre el metadato
            $("#" + fieldName).keyup(function (e) {
                // BackSpace || Delete
                if (e.keyCode == 8 || e.keyCode == 46) {
                    if ($("#" + fieldName).val() == "") {

                        $("#" + fieldName + "contactForm").remove();                     
                    }
                }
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

                                    $("#" + fieldHiddenName).val("");                                 
                                }
                            }
                        }
                    });
                },

                // Al seleccionar uno de los contactos
                select: function (event, ui) {

                    $(".ui-autocomplete").hide();

                    if ($("#" + fieldName).val() != "") {
                                   
                        $("#" + fieldHiddenName).val(ui.item.val);

                        /*$("#" + fieldName + "view").empty();                  
                        $("#" + fieldName + "typeSelected").val(ui.item.typeCode);*/                    
               
                    }
                },
                delay: 750,
                minLength: 3
            });
        },           
    };

} (jQuery, adapting));

