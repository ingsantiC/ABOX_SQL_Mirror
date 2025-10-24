$(document).ready(function () {
    ; (function ($) {

        var proxied = $.fn.dialog;

        $.fn.dialog = function (settings) {

            if (!settings.openUrl || !settings.dialogType) {
                return proxied.apply(this, arguments);
            }


            return proxied.call(this, $.extend({}, settings, {
                modal: true,
                open: function () {
                    $(this).load(settings.openUrl.indexOf("?") == -1
                ? settings.openUrl + "?selectedIds=" + $("#" + settings.valuecontainer).val()
                : settings.openUrl + "&" + "selectedIds=" + $("#" + settings.valuecontainer).val());
                },
                autoOpen: false,
                width: settings.width == null ? 913 : eval(settings.width),
                height: settings.height == null ? 666 : settings.heigth,
                buttons: {
                    Cancel: function () {
                        $(this).dialog('close');
                    },
                    Ok: function () {
                        OKFunction(settings.valuecontainer, settings.dialogType, settings.scriptOnClose, $(this));
                        $(this).dialog("close");
                    }
                }
            }));
        };
    })(jQuery);
});

function OKFunction(containername, resulttype, scriptOnClose, dialog) {
    
    var ids = "";
    var returnLabel = "";
    var count = 0;

    //Selecciona solo los elementos seleccionados en el popup.
    var obj = $(dialog).find("#" + containername + "-picker-target-list > .row");

    $("span[id^=target-" + containername + "]").remove();

    jQuery.each(obj, function (i, val) {
        
        var idarray = val.id.split(containername);

        var id = idarray[0];

        if (idarray.length > 0) {
            id = idarray[1];
        }
        
        if (id.indexOf('_') == 0) {

            // Si el id inicia con "_" lo elimino para tener el id limpio.
            id = id.substr(1, id.length);
        }
        
        if (i > 0) {
            ids += ',';
        }

        if ($("#picker-target-holder").find("#" + val.id).length == 0) {
            switch (resulttype.toLowerCase()) {
                case "count":
                    count = count + 1;
                    break;
                case "label":
                    returnLabel = returnLabel + "," + val.innerHTML;
                    break;
                case "labelcount":
                    returnLabel = returnLabel + "| " + val.innerHTML;
                    count = count + 1;
                    break;
            }
        }

        ids += id;
    });


    if (scriptOnClose != "") {
        scriptOnClose = "<script type=\"text/javascript\">" + scriptOnClose + "</script>";
    }

    $('#' + containername).val(ids);
    if (containername.match("^forCompress_")) {
        if (ids != "") {
            $.ajax({
                url: AppConfig.baseUrl + "Document/Compress/GetOrganizationCode",
                data: "id=" + ids,
                type: "post",
                success: function(data) {
                    $('#field_' + containername).val("{'id': '" + ids + "','code': '" + data.code + "'}");
                }
            });
        }else {
            $('#field_' + containername).val("");
        }
    }
    $("#txt" + containername).empty();

    switch (resulttype.toLowerCase()) {
        case "count":
            $("#txt" + containername).append(count);
            break;
        case "label":
            $("#txt" + containername).append(returnLabel.substring(1) + " ");
            break;
        case "labelcount":
            $("#txt" + containername).append(returnLabel.substring(1) + "| ("+count+") ");
            break;
    }
    
    if (ids == "") {
        $('#txt' + containername).append("Ninguno ");
    }

    $("#txt" + containername).append(scriptOnClose);
}

function buildPopup(itemName, result, url) {

    $(document).ready(function () {

        $('#Popup' + itemName).dialog({
            bgiframe: true,
            modal: true,
            open: function () {
                $('#Popup' + itemName).load(url.indexOf("?") == -1 ? url + "?selectedIds=" + $("#" + itemName).val() : url + "&" + "selectedIds=" + $("#" + itemName).val());
            },
            autoOpen: false,
            height: 666,
            width: 913,
            buttons: {
                Cancel: function () {
                    $(this).dialog('close');
                },
                Ok: function () {
                    $('#txt' + itemName).empty();

                    var obj = $('#Popup' + itemName + ' .item_check'); // $('input:checkbox');

                    var ids = "";
                    var returnLabel;

                    if (result == 'True') {
                        returnLabel = 0;
                    } else {
                        returnLabel = "";
                    }

                    jQuery.each(obj, function (i, val) {
                        if (val.checked) {
                            var id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                            if (result == 'True') {
                                returnLabel++;
                            }
                            else {
                                returnLabel = returnLabel + $("#" + val.id).val() + ", ";
                            }

                            ids = ids + id + ",";
                        }
                    });

                    $('#' + itemName).val(ids);
                    $("#txt" + itemName).append(returnLabel);

                    if (ids == "") {
                        $('#txt' + itemName).append("Ninguno");
                    }

                    $(this).dialog("close");
                }
            }
        });
    });
}

function buildLocalizationPopup(itemName) {
    $(document).ready(function () {

        $('#popuplocalization' + itemName).dialog({
            bgiframe: true,
            modal: true,
            open: function () {
                var obj = $('#Localization' + itemName + '> .LocalizationValue').serializeArray();
                $('#popuplocalization' + itemName).load(AppConfig.baseUrl + "Dialogs/ShowPopupLocalization", obj);
            },
            autoOpen: false,
            height: 400,
            width: 480,
            buttons: {
                Cancel: function () {
                    $(this).dialog('close');
                },
                Ok: function () {
                    var obj = $('#popuplocalization' + itemName + ' .localizationValue');
                    jQuery.each(obj, function (i, val) {
                        $('#' + val.id + '-' + itemName).val(val.value);
                    });
                    $(this).dialog("close");
                }
            }
        });
    });
}

function openDialogPopup(itemName) {
    $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
    $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    $('#Popup' + itemName).dialog("open");
}

function openDialogPopupLocalization(itemName) {
    $('#popuplocalization' + itemName).dialog("open");
}

function openPopupViewAndEdit() {
    $('#PopupViewAndEdit').dialog("open");
}
function LoadPopupViewAndEdit(id) {
    $("#PopupViewAndEdit").load("/Document/Documents/ShowPopUpViewAndEdit", { Id: id });
}


function BuildPopupViewAndEdit(id) {

    $("#PopupViewAndEdit").dialog({
        bgiframe: true,
        modal: true,
        open: LoadPopupViewAndEdit(id),
        autoOpen: false,
        height: 530,
        width: 900,
        buttons: {
            'Cancelar': function () {
            }
        }
    });
}



