function _scrollTo(selector, yOffset = 0) {
    const select = document.querySelector(selector);
    const Ejey = select.getBoundingClientRect().top + window.pageYOffset + yOffset;

    window.scrollTo({ top: Ejey, behavior: 'smooth' });
}

function goodScroll(id) {
    document.getElementById(`shortMenu-${id}`).addEventListener("click", () => {
        document.getElementsByName(id)[0].style.display = "none";
        _scrollTo(`#caption-${id}`, -100);
    })

}

function tooltype() {
    $('.tooltipMeta').each(function () {
        $(this).tooltipster({
            interactive: true,
            theme: 'tooltipster-custom',
            multiple: true,
            delay: 1000,
            animation: 'grow',
        })
    })
}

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

    $("#UserHistory").removeClass("selected");
}

$(document).ready(function () {
    tooltype();
    //Cambiamos el color del menú de anclas, para aquellos esquemas que tengan errores de validación
    $.each($('.schema_table'), function (index, value) {
        $.each($(value).find(':input[class*="input-validation-error"]'), function () {
            var tableId = $(value).attr("id");
            var split = tableId.split('-');
            var id = split[2];

            $("#shortMenu-" + id + '> a').css("color", "#FF0000");
            $("#caption-" + id).addClass("CompulsoryCaption");
        });
    });

    var schemaId;

    // Cambiamos el color de las pesatañas que tengan errores
    $.each($(".input-validation-error"), function () {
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

function DisplaySchema(id, visible) {
    var estilo = $('#sec-table-' + id).css('display');

    if (estilo == 'none' || (visible != null && visible == true)) {
        $('#sec-table-' + id).removeClass('hidden_schema_table');
        $('#sec-table-' + id).addClass('visible_schema_table');
        $('#sec-table-' + id).show();
        $('#cap-' + id).removeClass();
        $('#cap-' + id).toggleClass('desplegado');
        goodScroll(id); //Llamar funcion goodScroll
    }
    else {
        $('#sec-table-' + id).removeClass('visible_schema_table');
        $('#sec-table-' + id).addClass('hidden_schema_table');
        $('#cap-' + id).removeClass();
        $('#cap-' + id).toggleClass('despliega');
        goodScroll(id); //Llamar funcion goodScroll
    }
}
function DisplaySchemaColums(id, visible) {
    
    var estilo = $('#sec-table-' + id).css('display');
    
    if (estilo == 'none' || (visible != null && visible == true)) {
        $('#sec-table-' + id).removeClass('hidden_schema_tableColumns');
        $('#sec-table-' + id).addClass('visible_schema_tableColumns');
        $('#sec-table-' + id).show();
        $('#cap-' + id).removeClass();
        $('#cap-' + id).toggleClass('desplegado');
    }
    else {
        $('#sec-table-' + id).removeClass('visible_schema_tableColumns');
        $('#sec-table-' + id).addClass('hidden_schema_tableColumns');
        $('#cap-' + id).removeClass();
        $('#cap-' + id).toggleClass('despliega');
    }
}

function DisplaySchemaAjax(id, contentId, visible) {
    var estilo = $('#sec-table-' + id).css('display');

    if (estilo == 'none' || (visible != null && visible == true)) {
        if ($('#sec-table-' + id).html() == "") {
            $(`#cap-${id}`).css({"pointer-events":"none"});
            $.ajax({
                url: AppConfig.baseUrl + 'Schemas/DrawFieldsBySection',
                type: 'post',
                dataType: "json",
                data: 'id=' + id + '&contentId=' + contentId,
                success: function (data) {
                    if (data.data.length > 0) {
                        $(`#cap-${id}`).css({ "pointer-events": "auto" });
                        $('#sec-table-' + id).append(data.data);
                        if(typeof tooltips == "function") tooltips();
                        $("a#fancyBoxElastic,a.fancyBoxElastic").fancybox({

                            'transitionIn': 'elastic',
                            'transitionOut': 'elastic',
                            'overlayShow': false,
                        });

                        $('.tooltipMeta').each(function () {
                            $(this).tooltipster({
                                interactive: true,
                                theme: 'tooltipster-custom',
                                multiple: true,
                                delay: 1000,
                                animation: 'grow',
                            })
                        })
                    }
                    else {
                        $('#sec-table-' + id).append("<div>error</div>");
                    }
                }
            });

            //alert('<%= Html.Image("~/Content/Images/help.png") %>');

        }
        $('#sec-table-' + id).removeClass('hidden_schema_table');
        $('#sec-table-' + id).addClass('visible_schema_table');
        $('#sec-table-' + id).show();
        $('#cap-' + id).removeClass();
        $('#cap-' + id).toggleClass('desplegado');
        goodScroll(id); //llamar funcion goodScroll
    }
    else {
        $('#sec-table-' + id).removeClass('visible_schema_table');
        $('#sec-table-' + id).addClass('hidden_schema_table');
        $('#cap-' + id).removeClass();
        $('#cap-' + id).toggleClass('despliega');
        goodScroll(id); //llamar funcion goodScroll
    }
}


function DisplaySchemaAjaxFeatured(id, contentId, visible) {
    var sectTable = $('#sec-table-' + id + '-featured');
    var cap = $(`#cap-${id}`);
    var estilo = sectTable.css('display');

    if (estilo == 'none' || (visible != null && visible == true)) {
        if (sectTable.html() == "") {
            cap.css({ "pointer-events": "none" });
            $.ajax({
                url: AppConfig.baseUrl + 'Schemas/DrawFieldsBySectionFeatured',
                type: 'post',
                dataType: "json",
                data: 'id=' + id + '&contentId=' + contentId,
                success: function (data) {
                    if (data.data.length > 0) {
                        cap.css({ "pointer-events": "auto" });
                        sectTable.append(data.data);
                        if (typeof tooltips == "function") tooltips();
                        $("a#fancyBoxElastic,a.fancyBoxElastic").fancybox({

                            'transitionIn': 'elastic',
                            'transitionOut': 'elastic',
                            'overlayShow': false,
                        });

                        $('.tooltipMeta').each(function () {
                            $(this).tooltipster({
                                interactive: true,
                                theme: 'tooltipster-custom',
                                multiple: true,
                                delay: 1000,
                                animation: 'grow',
                            })
                        })
                    }
                    else {
                        sectTable.append("<div>error</div>");
                    }
                }
            });

            //alert('<%= Html.Image("~/Content/Images/help.png") %>');

        }
        sectTable.removeClass('hidden_schema_table');
        sectTable.addClass('visible_schema_table');
        sectTable.show();
        cap.removeClass();
        cap.toggleClass('desplegado');
        goodScroll(id); //llamar funcion goodScroll
    }
    else {
        sectTable.removeClass('visible_schema_table');
        sectTable.addClass('hidden_schema_table');
        cap.removeClass();
        cap.toggleClass('despliega');
        goodScroll(id); //llamar funcion goodScroll
    }
}

function copy(id_elemento) {
    let code = $(id_elemento).attr("value");
    var aux = document.createElement("input");
    aux.setAttribute("value", code);
    document.body.appendChild(aux);
    aux.select();
    document.execCommand("copy");
    document.body.removeChild(aux);
}