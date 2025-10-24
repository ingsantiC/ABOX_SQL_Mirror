(function ($, adapting) {

var fieldsOF = adapting.namespace("adapting.organization");
fieldsOF.filter = fieldsOF.filter || {
    onReady: function (url, fieldId, orgType = "") {
        var campId = "organizationFilter";
        var campHidden = "organization";
        if (fieldId !== undefined) {
            campId = campId + fieldId;
            campHidden = campHidden + fieldId;
        }

        // AutoCompletar del metadato OrganizationDataBaseLink
        $("#" + campId +"").autocomplete({
    		        // Carga el resultado de lo digitado en el metadato
    		        source: function(request, response) {
                        
    		            $.ajax({
    		                url: url,
    		                type: 'post',
    		                dataType: "json",

    		                data: {
                                orgCode: $("#" + campId + "").val(),
                                organizationTypeRolelink: orgType
    		                },

    		                success: function(data) {

    		                    $(".ui-autocomplete").css('background-color', 'white');

    		                    // Si hay organizaciones que comiencen con la cadena digitada
    		                    if (data != "") {
    		                        response($.map(data, function(item) {

    		                            return {
    		                                label: item.name + " (" + item.code + ")",
    		                                value: item.name,
    		                                val: item.id
    		                            };
    		                        }));
    		                        // Si NO hay organizaciones que comiencen con la cadena digitada
    		                    } else {
    		                        $(".ui-autocomplete").hide();
                                    if ($("#" + campId + "").val() == "") {
                                        $("#" + campHidden + "").val("");
    		                        }
    		                    }
    		                }
    		            });
    		        },

    		        // Al seleccionar una de las organizaciones
    		        select: function(event, ui) {
    		            $(".ui-autocomplete").hide();
                        if ($("#" + campId + "").val() != "") {
                            $("#" + campHidden + "").val(ui.item.val);
    		            }
    		        },
    		        delay: 750,
    		        minLength: 3
    		    });
    	}
    };

}(jQuery, adapting));