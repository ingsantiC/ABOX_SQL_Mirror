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

    var obj = $("#" + divId + " table.grid :checkbox:visible");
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

/*function CheckSelectedItems() {
    var obj = $('.item_check');
    var flag = false;

    $.each(obj, function (i, val) { flag = flag || val.checked; });

    return flag;
}*/

function CheckSelectedItems(contentDiv) {
    var obj;
    if (contentDiv == null) {
        obj = $('.item_check');
    } else
    {obj = $('#'+contentDiv).find('.item_check'); }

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

var adapting = adapting || {};
adapting.common = adapting.common || {};
adapting.common.events = adapting.common.events || {};
adapting.common.events.paginator = adapting.common.events.paginator || {};
adapting.common.events.paginator.itemClick = adapting.common.events.paginator.itemClick || function () {
    
    var url = $(this).attr("href");

    var aClass = $(this).attr("class");

    var prefix = aClass.substring("prefixListContent_".length, aClass.length);

    var listContentId = prefix + "ListContent";

    var isPopupList = $(this).parents("#Ccontenidocontenidopopup");

    if (isPopupList.length > 0) {
        //En el caso que sea un listado de un popup, se le tiene q pasar los ids seleccionados.

        var selectedIdsIndex = url.indexOf("selectedIds=");

        var nexampIndex = url.indexOf("&", selectedIdsIndex);

        var objs = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list > .row");

        var ids = "";

        jQuery.each(objs, function (i, val) {

            //Crea un string con los items q estan seleccionados
            var id = val.id.substr(val.id.lastIndexOf('_') + 1, val.id.length - val.id.lastIndexOf('_') - 1);

            if (i > 0) {
                ids += ',';
            }

            ids += id;
        });

        var urlWithoutSelectedIds = url.replace(/([?|&]selectedIds=)[^\&]+/, '');

        //Reconstruye la url antes de paguinar.
        var newUrl = urlWithoutSelectedIds + "&selectedIds=" + ids;

        url = newUrl;

    }

    // Busca el div donde se debe recargar el contenido del listado despues de paginar, esto se hace para que en los popups recarge
    // en el contenido que toca.
    var listContentwrapper = $(this).parents("#parent" + listContentId);
    
    if (listContentwrapper.length <= 0) {
        listContentwrapper = $(this).parents("#" + listContentId);
    }
    
    if (listContentwrapper.length > 0) {
        $(listContentwrapper).load(url + " #" + listContentId, function () {
            $(".listContentTemp").show();

            DocumentGridUtil();
         
        });
        return false;
    }
};

$(function () {
    var paginatorItemSelector = $(".pagination a"),
        paginatorClickEvent = adapting.common.events.paginator.itemClick;
    paginatorItemSelector.die("click", paginatorClickEvent);
    paginatorItemSelector.live("click", paginatorClickEvent);
});



// Función para paginar por AJAX
function pagination(url, prefix) {
    var listContentId = prefix + "ListContent";
    var param = new Object();
    var listContentwrapper = $(this).parents("#parent" + listContentId);

    if (listContentwrapper.length <= 0) {
        listContentwrapper = $(this).parents("#" + listContentId);
    }
    if ($("#externalGuids").length > 0) {
        param["externalIds"] = $("#externalGuids").val();
    }
    if (listContentwrapper.length > 0) {
        if ($.isEmptyObject(param)) {
            listContentwrapper.load(url + " #" + listContentId, function() {
                $(".listContentTemp").show();
                DocumentGridUtil();
            });
        } else {
            listContentwrapper.load(url + " #" + listContentId, param, function() {
                $(".listContentTemp").show();
                DocumentGridUtil();
            });
        }
        
    }
    else {
        if ($("#" + listContentId).length > 0) {
            if ($.isEmptyObject(param)) {
                $("#" + listContentId).load(url + " #" + listContentId, function () {
                $(".listContentTemp").show();
                DocumentGridUtil();
            });
            } else {
                $("#" + listContentId).load(url + " #" + listContentId, param, function () {
                    $(".listContentTemp").show();
                    DocumentGridUtil();
                });
            }
            
        } else if ($("#Resultadosbusqueda").length > 0) {
            $("form[action*='" + url.slice(0, url.indexOf('?')) + "']").attr("action",url).submit();
        } else {
            location.href = url;
        }
    }    
}
function pageNumber(url,prefix,e) {
    pagination(url, prefix);
    e.stopPropagation();
}

//al interactuar con el paginador se perdian acciones del documentgrid
function DocumentGridUtil() {
    $("[moredetails] > a[Id] ,[moredetails] > img[Id]").tooltipster({
        animation: "fade",
        delay: 500,
        theme: "my-custom-theme",
        position: "top-right",
        content: $("<strong> Cargando...<strong>"),
        functionBefore: function (origin, continueTooltip) {

            // we'll make this function asynchronous and allow the tooltip to go ahead and show the loading notification while fetching our data
            continueTooltip();

            var method = origin.parent().attr("Moredetails");
            if (method.indexOf("/") === -1) {
                method = "Document/Documents/GetMinFolderInfo";
            }

            // next, we want to check if our data has already been cached
            if (origin.data("ajax") !== "cached") {
                $.ajax({
                    type: "POST",
                    url: AppConfig.baseUrl + method,
                    data: "Id=" + origin.attr("Id"),
                    dataType: "json",
                    success: function (data) {
                        origin.tooltipster("content", $(data.reason)).data("ajax", "cached");
                    }
                });
            }
        }
    });

    var a = $('#documentListContent>table').find('a[href*="/Tags/CreateLabel/"]');
    a.click(function (e) {
        e.preventDefault();
        var code = this.id;
        $("#popupLabelOptions").dialog("option", "buttons",
        [{
            text: "Aceptar", click: function (firstPosition, elementsAmount, printers) {
                var action = AppConfig.baseUrl + 'Core/CustomTags/CreateLabel/' + code + '?entity=document';
                var first = $("#popupLabelOptionsfirstPosition").val();
                //var first = $("#firstPosition").select().val();
                var amount = $("#popupLabelOptionselementsAmount").val();
                //var amount = $("#elementsAmount").val();
                var printer = $("#popupLabelOptionsprinters").val();
                //var printer = $("#printers").select().val();
                if (action.indexOf("?") != -1) {
                    action += "&firstPosition=" + first + "&elementsAmount=" + amount + "&printers=" + printer;
                } else {
                    action += "?firstPosition=" + first + "&elementsAmount=" + amount + "&printers=" + printer;
                }
                window.location.href = action;
                $('#' + code).css('visibility', 'hidden');
                $('#popupLabelOptions').dialog('close');
            }
        },
        { text: "Cancelar", click: function () { $('#popupLabelOptions').dialog('close'); } }]);
        $("#popupLabelOptions").dialog("open");
        document.getElementById('ui-dialog-title-popupLabelOptions').innerHTML = 'Etiqueta nuevo radicado';
    });

    //DragAndDrop listado de documentos
    var ajaxText = $("#ajax-indicator > span").text();
    $("tr[dzone='dropzoneJsDocuments']").dropzone({
        url: AppConfig.baseUrl + "Document/Documents/AttachFileDragAndDrop",
        maxFiles: 1,
        dictDefaultMessage: "Seleccione/Arrastre el fichero",
        dictFileTooBig: "El tamaño máximo es: {{maxFilesize}}MiB.",
        dictInvalidFileType: "Tipo de archivo invalido",
        autoProcessQueue: true,
        previewTemplate: "<div></div>",
        //acceptedFiles: extensionSupportedAbox,
        //maxFilesize: maxFileSizeAbox,
        init: function () {
            //Para reemplazar el archivo, que solo se pueda subir uno a la vez
            this.on("maxfilesexceeded", function (file) {
                this.removeAllFiles();
                this.addFile(file);
            });
            this.on('sending', function (file, xhr, formData) {
                //formData["__RequestAntiForgeryToken"] = $(document.getElementsByName("__RequestVerificationToken")).val();
                formData.append('id', $(file.previewElement).parent().attr('documentId'));
            });
        },
        success: function (file, result) {
            if (!result.error) {
                location.reload();
            } else {
                alert(result.reason);
                $("#ajax-indicator > span").text(ajaxText);
                $("#ajax-indicator").hide();
            }
        },
        processing: function () {
            $("#ajax-indicator > span").text("Creando documento...");
            $("#ajax-indicator").show();
        },
        error: function () {
            $("#ajax-indicator > span").text(ajaxText);
            $("#ajax-indicator").hide();
        }
    });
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


/*function RequestActionConfirmation(message, action, notItemSelectedMessage) {
    if (CheckSelectedItems()) {

        if (confirm(message)) {
            SubmitFormAction(action);
        }
    }
    else {
        alert(notItemSelectedMessage);
    }
}*/

function RequestConfirmation(message, action) {
    if (confirm(message)) {
        if ($('#form').length > 0) {
            SubmitFormAction(action);
        } else {
            location.href = action;
        }
    }
}

function RequestActionConfirmation(message, action, notItemSelectedMessage, divContainer) {
    if (CheckSelectedItems(divContainer)) {
        if (confirm(message)) {
            if (ConfirmDeleteDocument() == "True" && !action.includes("Reference") && (action.includes("Documents/Delete") || action.includes("Documents/MultipleDelete"))) {
                $("#PopupValidateToDeleteMultiple").dialog("open");
                $("#PopupValidateToDeleteMultiple").dialog({
                    bgiframe: true,
                    modal: true,
                    open: LoadPopupValidateToDeleteMultiple(),
                    autoOpen: true,
                    height: 300,
                    width: 913,
                    buttons: {
                        Cancel: function () { $(this).dialog('close'); }

                    }
                });
            }
            else {
                SubmitFormAction(action);
            }
        }
    }
    else {
        alert(notItemSelectedMessage);
    }
}
function LoadPopupValidateToDeleteMultiple() {
    
    $("#PopupValidateToDeleteMultiple").load(AppConfig.baseUrl + "Document/Documents/ShowPopupValidateToDeleteMultiple", {Id:"s" }, function () { });
}

function ExecuteAction(action, notItemSelectedMessage, notMultipleSelected) {
    if (action == "/Core/Users/MultipleNotificationToUser") {
        alert("Esta accion modifica la contraseña del usuario");
    }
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

        if (action.indexOf("ExportCsvByDate") != -1) {
            openPopupExportCsv();
            return false;
        } 

        if (action.indexOf("ExportXmlByDate") != -1) {
            openPopupExportXml();
            return false;
        }

        if (CheckSelectedItems()) {

            if (confirm($("#MessageToConfirmAction").val())) {


                if (action.indexOf("MultipleCopyToHolder") != -1) {

                    $("#form").attr("action", action);
                    $('#PopupHolderSelection').dialog("open");
                }
                else if (action.indexOf("CopyTo") != -1) {
                    if (action.indexOf("CopyToDefault") != -1) {
                        $("#form").attr("action", action.replace("Default", ""));
                        $('#PopupFolderSingleSelection').dialog("open");
                    } else {
                        $("#form").attr("action", action);
                        $('#PopupFolderCopySelection').dialog("open");
                    }
                }
                else if (action.indexOf("MultipleMoveToHolder") != -1) {

                    $("#form").attr("action", action);

                    $('#PopupHolderSelection').dialog("open");
                }
                else if (action.indexOf("MoveTo") != -1) {
                    if (action.indexOf("MoveToDefault") != -1) {
                        $("#form").attr("action", action.replace("Default", ""));
                        $('#PopupFolderSingleSelection').dialog("open");
                    } else {
                        $("#form").attr("action", action);
                        $('#PopupFolderSelection').dialog("open");
                    }
                }
                else if (action.indexOf("MultipleLabeled") != -1) {

                    $("#form").attr("action", action);

                    $('#popupLabelOptionsDocument').dialog("open");
                }
                else if (action.indexOf("VerifyRecordByFile") != -1) {

                    if ($('#Subcarpetas #Subcarpetaslistado .item_check:checked').length > 1) {
                        alert("Debe seleccionar un solo elemento de la lista.");
                        return false;
                    }

                    if ($('#Subcarpetas #Subcarpetaslistado .item_check:checked:first')
                        .parents(".subcarpeta")
                        .find("img[certified='True']").length == 0) {
                        alert("Contenido sin record.");
                        return false;
                    }

                    $('#PopupFolderVerifyRecord').dialog("open");
                }
                else {
                    var blankIndex = action.indexOf("target=_blank");
                    if (blankIndex != -1) {
                        $("#form").attr("target", "_blank");

                        var amptarget = action.indexOf("&target=_blank");

                        var action1 = action;

                        if (amptarget != -1) {
                            action1 = action.replace("&target=_blank", "");
                        }
                        else {
                            action1 = action.replace("target=_blank", "");
                        }
                        action = action1;
                    } else {
                        var externalIndex = action.indexOf("rel=external");

                        if (externalIndex != -1) {

                            $("#form").attr("target", "_blank");
                        }
                    }

                    if (action.indexOf("ViewAndEditListDocuments") != -1 && typeof validateCheckListDocuments == "function") {
                        if (validateCheckListDocuments(action)) return false;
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


function ExecuteActionContents(action, notItemSelectedMessage, notMultipleSelected) {
	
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

        if (action.indexOf("ExportCsvByDate") != -1) {
            openPopupExportCsv();
            return false;
        } 

        if (CheckSelectedItems()) {

            if (confirm($("#MessageToConfirmAction").val())) {


                if (action.indexOf("MultipleCopyToHolder") != -1) {

                    $("#form").attr("action", action);
                    $('#PopupHolderSelection').dialog("open");
                }
                else if (action.indexOf("CopyTo") != -1) {
                    if (action.indexOf("CopyToDefault") != -1) {
                        $("#form").attr("action", action.replace("Default", ""));
                        $('#PopupFolderSingleSelection').dialog("open");
                    } else {
                        $("#form").attr("action", action);
                        $('#PopupFolderCopySelection').dialog("open");
                    }
                }
                else if (action.indexOf("MultipleMoveToHolder") != -1) {

                    $("#form").attr("action", action);

                    $('#PopupHolderSelection').dialog("open");
                }
                else if (action.indexOf("MoveTo") != -1) {
                    if (action.indexOf("MoveToDefault") != -1) {
                        $("#form").attr("action", action.replace("Default", ""));
                        $('#PopupFolderSingleSelection').dialog("open");
                    } else {
                        $("#form").attr("action", action);
                        $('#PopupFolderSelection').dialog("open");
                    }
                }
                else if (action.indexOf("MultipleLabeled") != -1) {

                    $("#form").attr("action", action);

                    $('#popupLabelOptionsDocument').dialog("open");
                }
                else if (action.indexOf("VerifyRecordByFile") != -1) {

                    if ($('#Subcarpetas #Subcarpetaslistado .item_check:checked').length > 1) {
                        alert("Debe seleccionar un solo elemento de la lista.");
                        return false;
                    }

                    if ($('#Subcarpetas #Subcarpetaslistado .item_check:checked:first')
                        .parents(".subcarpeta")
                        .find("img[certified='True']").length == 0) {
                        alert("Contenido sin record.");
                        return false;
                    }

                    $('#PopupFolderVerifyRecord').dialog("open");
                }
                else {
                    var blankIndex = action.indexOf("target=_blank");
                    if (blankIndex != -1) {
                        $("#form").attr("target", "_blank");

                        var amptarget = action.indexOf("&target=_blank");

                        var action1 = action;

                        if (amptarget != -1) {
                            action1 = action.replace("&target=_blank", "");
                        }
                        else {
                            action1 = action.replace("target=_blank", "");
                        }
                        action = action1;
                    } else {
                        var externalIndex = action.indexOf("rel=external");

                        if (externalIndex != -1) {

                            $("#form").attr("target", "_blank");
                        }
                    }

                    if (action.indexOf("ViewAndEditListDocuments") != -1 && typeof validateCheckListDocuments == "function") {
                        if (validateCheckListDocuments(action)) return false;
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
function ConfirmDeleteDocument() {
    var result = "";
    $.ajax({
        type: "POST",
        url: AppConfig.baseUrl + "Document/Documents/GetConfirmationDeleteDocument",
        async: false,
        success: function (data) {
            result = data
        }, error: function (e) {
            console.log(e)
            alert(e.message)
        }
    });
    return result;
}
