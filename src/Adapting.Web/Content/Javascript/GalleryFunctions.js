$(document).ready(function () {

    $(".addImageButton").click(function () {

        $("#selectedhtmlAreaTab").val($(this).attr("id"));

        $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
        $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());

        $("#PopupGallery").dialog("open");
    });

    $(".addDownloadButton").click(function () {

        $("#selectedhtmlAreaTab").val($(this).attr("id"));

        $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
        $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());

        $("#PopupDowloads").dialog("open");
    });

    $("#PopupGallery").dialog({
        bgiframe: true,
        modal: true,
        open: function () {
            $(this).load(AppConfig.baseUrl + "Core/Downloads/ShowGallery");
        },
        autoOpen: false,
        height: 666,
        width: 913,
        buttons: {
            Cancel: function () { $(this).dialog('close'); },
            Ok: function () { updateHtmlArea(this, false); }

        }
    });

    $("#PopupDowloads").dialog({
        bgiframe: true,
        modal: true,
        open: function () {
            $(this).load(AppConfig.baseUrl + "Core/Downloads/ShowGallery?downloads=true");
        },
        autoOpen: false,
        height: 666,
        width: 913,
        buttons: {
            Cancel: function () { $(this).dialog('close'); },
            Ok: function () { updateHtmlArea(this, true); }

        }
    });

});

