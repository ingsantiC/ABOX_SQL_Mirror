// Función para añadir o eliminar un elemento de una lista
function AddElementToList(idElement, fieldName, listName) {
    var strIdElements = document.getElementById(listName).value;

    if (document.getElementById(fieldName + idElement).checked) {
        // Añadimos el elemento a la lista (si ya estaba no lo añado)
        if (strIdElements.indexOf("," + idElement + ",") == -1 && strIdElements.indexOf(idElement + ",") != 0) {
            strIdElements = strIdElements + idElement + ",";
        }
    }
    else {
        // Quitamos el elemento de la lista        
        var strABuscarId = idElement + ',';
        var posId = strIdElements.indexOf(strABuscarId);
        if (posId != -1) {
            strIdElement = idElement.toString();
            strIdElements = strIdElements.substring(0, posId) + strIdElements.substring(posId + ((strIdElement.length) + 1), strIdElements.length);
        }
    }
    document.getElementById(listName).value = strIdElements;
}

// Función que selecciona todos los elementos checkBox de una lista
function SelectAllElements(nameId, checkAllId, listName) {
    var obj = $('input:checkbox');
    jQuery.each(obj, function (i, val) {
        if (val.id.indexOf(nameId) != -1) {

            if (document.getElementById(checkAllId).checked) {
                document.getElementById(val.id).checked = true;
            }
            else {
                document.getElementById(val.id).checked = false;
            }
            AddElementToList(val.id.substring(nameId.length, val.id.length), nameId, listName);
        }
    });
}

// Función que selecciona todos los elementos de un listado
function ToggleChecks(check, divId) {

    if (divId == null || divId == '') divId = "ListContent";

    var obj = $("#" + divId + " :checkbox");
    $.each(obj, function (i, val) {
        val.checked = check;
        var parentTrClass = val.parentNode.parentNode.className;
        if (check) {
            if (parentTrClass.indexOf("gridrow_selected") == -1) {
                parentTrClass = parentTrClass + " gridrow_selected";
            }
        }
        else {
            if (parentTrClass.indexOf("gridrow_selected") != -1) {
                parentTrClass = parentTrClass.substring(0, parentTrClass.indexOf("gridrow_selected"));
            }
        }

        val.parentNode.parentNode.className = parentTrClass;
    });
}

function CheckSelectedItems() {
    var obj = $('.item_check');
    var flag = false;

    $.each(obj, function (i, val) { flag = flag || val.checked; });

    return flag;
}



$(function () {
    $(".item_check").click(function () {
        $(this).parents("tr").toggleClass("gridrow_selected");
    });
});

//Función que se ejecuta al hacer click en un enlace del paginador.
$(function () {
    $(".pagination a").live("click", function () {

        var url = $(this).attr("href");

        var aClass = $(this).attr("class");

        var prefix = aClass.substring("prefixListContent_".length, aClass.length);

        var listContentId = prefix + "ListContent";

        var isPopupList = $(this).parents("#Ccontenidocontenidopopup");

        if (isPopupList.length > 0) {
            //En el caso que sea un listado de un popup, se le tiene q pasar los ids seleccionados.

            var selectedIdsIndex = url.indexOf("selectedIds=");

            var nexampIndex = url.indexOf("&", selectedIdsIndex);
            
            if (selectedIdsIndex != -1 && nexampIndex != -1) {

                //Elimina de la ruta actual el parametro selectedIds;

                var selectedidsStr = url.substring(selectedIdsIndex - 1, nexampIndex);
                
                var urlWithoutSelectedIds = url.replace(selectedidsStr, "");
                
                //alert(urlWithoutSelectedIds);


                var objs = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list > .row");
                var ids = "";
                jQuery.each(objs, function (i, val) {
                    
                    //Crea un string con los items q estan seleccionados
                    var id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);

                    if (i > 0) {
                        ids += ',';
                    }

                    ids += id;
                });

                //Reconstruye la url antes de paguinar.
                var newUrl = urlWithoutSelectedIds + "&selectedIds=" + ids;

                //alert(newUrl);

                url = newUrl;
            }

        }


        if ($("#" + listContentId).length > 0) {
            $("#" + listContentId).load(url + " #" + listContentId, function () {
                $(".listContentTemp").show();
            });
            return false;
        }

    });
});



// Función para paginar por AJAX
function pagination(url, prefix) {

    if ($(document).find("#" + prefix + "ListContent").length > 0) {
        $("#" + prefix + "ListContent").load(url + " #" + prefix + "ListContent", function () {
            $(".listContentTemp").show();
        });
    }
    else {
        location.href = url;
    }
}


// Filtros
$(document).ready(function () {
    $('#showFilters').live("click", function () {
        $('.trAdvancedFilter').show();
        $('#showFilters').hide();
        $('#hideFilters').show();
        $('#filterTable').removeClass();
        $('#filterTable').addClass("grid");
    });

    $('#hideFilters').live("click", function () {
        $('.trAdvancedFilter').hide();
        $('#showFilters').show();
        $('#hideFilters').hide();
        $('#filterTable').removeClass();
        $('#filterTable').addClass("grid dosfields");
    });
});

function resetFilter() {
}

//function EnableMultipleOptions(dropdownName) {
//    var cheks = CheckSelectedItems();
//    jQuery.each($("#" + dropdownName + ">option"), function(ii, val1) {
//        val1.disabled = !cheks.enable;
//    });
//}


function RequestActionConfirmation(message, action, notItemSelectedMessage) {
    if (CheckSelectedItems()) {

        if (confirm(message)) {
            SubmitFormAction(action);
        }
    }
    else {
        alert(notItemSelectedMessage);
    }
}

function ExecuteAction(action, notItemSelectedMessage, notMultipleSelected) {
    if (action != "") {

        if (action.indexOf("isNotMultiple") != -1) {

            if ($("#form input:checkbox:checked").length == 0) {
                alert(notItemSelectedMessage);
                return false;
            }

            if ($("#form input:checkbox:checked").length > 1) {
                alert(notMultipleSelected);
                return false;
            }

        }

        if (CheckSelectedItems()) {
            if (action.indexOf("CopyTo") != -1) {
                $("#form").attr("action", action);

                $('#PopupFolderCopySelection').dialog("open");
            }
            else {
                if (action.indexOf("MoveTo") != -1) {
                    $("#form").attr("action", action);

                    $('#PopupFolderSelection').dialog("open");
                }
                else {
                    var blankIndex = action.indexOf("target=_blank");
                    if (blankIndex != -1) {
                        $("#form").attr("target", "_blank");
                    }

                    SubmitFormAction(action);
                }
            }
        }
        else {
            $("#moreMultipleActions").value = "";
            alert(notItemSelectedMessage);
        }
    }

}

function SubmitFormAction(action) {
    $('#form').attr("action", action);
    $('#form').submit();
}
