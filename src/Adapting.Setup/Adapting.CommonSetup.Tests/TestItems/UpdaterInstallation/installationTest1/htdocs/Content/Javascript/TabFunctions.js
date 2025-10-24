function ShowTab(tabId) {

    var elements = $("#" + tabId).parents("#Ctextocontenido").length == 0 ? $("div") : $("#" + tabId).parents("#Ctextocontenido").find(".tab-content");

    jQuery.each(elements, function (i, div) {

        if (div.id.indexOf("tab") != -1) {
            if (div.id == tabId) {
                $("#" + div.id).removeClass("hidden_tabcontent");
                $("#" + div.id).addClass("visible_tabcontent");
                $("#a" + div.id).addClass("selected");
            }
            else {
                $("#" + div.id).removeClass("visible_tabcontent");
                $("#" + div.id).addClass("hidden_tabcontent");
                $("#a" + div.id).removeClass("selected");
            }

            $("#selectedTab").val(tabId);

        }
    });
}

$(document).ready(function() {

    var schemaId;

    // Cambiamos el color de las pesatañas que tengan errores
    $.each($(".input-validation-error"), function() {
        if (jQuery.inArray("_", this.id) == -1) {
            // La primera pestaña tiene el id 0
            schemaId = "BasicData";
        }
        else {
            // Obtengo el id de la sección
            schemaId = "Metadata";
            //sectionId = this.id.substr(this.id.indexOf("_") + 1, this.id.length - this.id.indexOf("_") - 1);
        }

        $("#atab" + schemaId).css("background-color", "#FFEEEE");
        $("#atab" + schemaId).css("border-top", "1px solid #FF0000");
        $("#atab" + schemaId).css("border-left", "1px solid #FF0000");
        $("#atab" + schemaId).css("border-right", "1px solid #FF0000");
    });

    if (schemaId == null && $("#selectedTab").length > 0) {

        var selectedTab = $("#selectedTab").val();


        if (selectedTab != "") {
            schemaId = selectedTab.substring(3, selectedTab.length);
        }
    }

    if (schemaId != null) {
        ShowTab("tab" + schemaId);
    }
});

function DisplaySchema(id) {

    var estilo = $('#sec-table-' + id).css('display');

    if (estilo == 'none') {
        $('#sec-table-' + id).removeClass('hidden_schema_table');
        $('#sec-table-' + id).addClass('visible_schema_table');
        $('#cap-' + id).removeClass();
        $('#cap-' + id).toggleClass('desplegado');
    }
    else {
        $('#sec-table-' + id).removeClass('visible_schema_table');
        $('#sec-table-' + id).addClass('hidden_schema_table');
        $('#cap-' + id).removeClass();
        $('#cap-' + id).toggleClass('despliega');
    }
}