(function ($) {
    var aboxReportType = adapting.namespace("adapting.aboxreport.aboxreporttype");
    aboxReportType.metadata = aboxReportType.metadata || {

        createPopup: function (popupName, completeUrl) {

            $('#' + popupName).dialog({
                bgiframe: true,
                modal: true,
                open: function () { $(this).load(completeUrl); },
                autoOpen: false,
                height: 666,
                width: 913,
                buttons: {

                    Cancel: function () { $(this).dialog('close'); },

                    Ok: function () {

                        var obj = $("#" + popupName + " .row");
                        var id;
                        var ids = "";

                        jQuery.each(obj, function (i, val) {

                            id = val.id.substr(val.id.indexOf('-') + 1, val.id.length - val.id.indexOf('-') - 1);
                            ids += id + ",";

                        });

                        $("#AjaxGrid").load(AppConfig.baseUrl + "AboxReport/AboxReportTypes/SaveFields", { Id: $("#Id").val(), SelectedFieldsIds: ids });

                        $(this).dialog('close');

                    }
                }
            });
        },

        openPopup: function (popupName) {
            $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
            $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
            $("#" + popupName).dialog("open");
        },

        onReady: function (initialValues) {
            this.createPopup('PopupMetadataSelector', initialValues.showPopupMetadataSelectorUrl);
            $("#AjaxGrid").load(initialValues.loadMetadataUrl, { id: initialValues.id });
        },

        moveField: function (urlToExecute, id) {
            $("#AjaxGrid").load(urlToExecute, { Id: $('#Id').val(), fieldId: id });
        }

    };
} (jQuery));

function ToggleChecksMetadata(check) {

    var divId = "ListContentMetadata";
    var obj = $("#" + divId + " .item_check:checkbox");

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

function showOrHide(id, value, url) {

    var obj = $('input:checkbox');

    jQuery.each(obj, function (i, val) {

        var split = val.id.split("_");

        if (split[0] == "aboxReportTypeFields") {
            if (split[1] == id) {
                if (value.toLowerCase() == "false") {
                    value = "true";
                    $('#aboxReportTypeFields_' + id).val(value);
                    $("#aboxReportTypeFields_" + id).attr("onClick", "showOrHide('" + id + "', '" + value + "', '" + url + "')");
                }
                else {
                    value = "false";
                    $("#aboxReportTypeFields_" + id).val(value);
                    $("#aboxReportTypeFields_" + id).attr("onClick", "showOrHide('" + id + "', '" + value + "', '" + url + "')");
                }
            }
        }
    });

    $.ajax({

        type: "POST",
        url: url,
        data: "{id: '" + id + "', value: '" + value + "' }",
        contentType: "application/json; charset=utf-8",
        dataType: "json",

        success: function (response) {
            
        }
    });

}