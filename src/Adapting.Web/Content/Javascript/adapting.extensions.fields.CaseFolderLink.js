(function ($, adapting) {

    var fieldsNS = adapting.namespace("adapting.extensions.fields");
    fieldsNS.CaseFolderLink = fieldsNS.CaseFolderLink ||  {

        onReady: function (fieldName, url, csfType, csfParent) {

            // Al presionar cualquier tecla sobre el metadato CaseFolderLink
            $("#" + fieldName).keyup(function (e) {
                // BackSpace || Delete
                if (e.keyCode == 8 || e.keyCode == 46) {
                    if ($("#" + fieldName).val() == "") {
                        //$("#" + fieldName + "orgForm").remove();
                        //setVisibleActions(fieldName, true, false, false, false);
                    }
                }
            });

            // Submit del formulario del documento
            $("form").submit(function () {
                if ($("#" + fieldName).val() == "") {
                    $("#field" + fieldName).val("");
                }
                //$("#" + fieldName + "orgForm").remove();
            });

            var resultsLimit = 300;
            // AutoCompletar del metadato CaseFolderLink
            $("#" + fieldName).autocomplete({
                // Carga el resultado de lo digitado en el metadato
                source: function (request, response) {
					//Minimo 4 caracteres para continuar la busqueda
					if(this.term.length < 4){ return };
					
                    //$("#" + fieldName + "orgForm").remove();

                    $.ajax({

                        url: url,
                        type: 'post',
                        dataType: "json",

                        data: {
                            csfName: $("#" + fieldName).val(),
                            caseFolderTypeId: csfType,
                            folder: csfParent,
                            resultsLimit: resultsLimit
                        },

                        success: function (data) {

                            $(".ui-autocomplete").css('background-color', 'white');
                            //setVisibleActions(fieldName, true, false, false, false);

                            // Si hay organizaciones que comiencen con la cadena digitada
                            if (data != "") {
                                response($.map(data, function (item) {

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
                                    //openOrgForm(fieldName, "", csfType,csfParent);
                                    //setVisibleActions(fieldName, true, false, false, false);
                                }
                            }
                        }
                    });
                },

                // Al seleccionar uno de las organizaciones
                select: function (event, ui) {

                    $(".ui-autocomplete").hide();

                    if ($("#" + fieldName).val() != "") {

                       $("#field" + fieldName).val(ui.item.val);

                        //$("#" + fieldName + "view").empty();
                        //$("#" + fieldName + "view").append("<a href='" + AppConfig.baseUrl + "Core/Organizations/Show/" + ui.item.val + "'>Ver</a>");

                        //$("#" + fieldName + "print").empty();
                        //$("#" + fieldName + "print").append("<a href=\"javaScript:generateTag('" + fieldName + "');\">Etiquetar</a>");

                        //setVisibleActions(fieldName, true, false, true, true);
                    }
                }
            });
        },
    };

}(jQuery, adapting));








