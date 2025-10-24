// Javascript para el popup de schemas de metadatos (Asocia esquemas desde la gestión del tipo)
$(document).ready(function () {

    $("#PopupFiles").dialog({
        modal: true,
        open: LoadPopupFiles,
        autoOpen: false,
        height: 666,
        width: 913,
        buttons: {
            cancel: function () {
                $(this).dialog('close');
            },
            accept: function () {
                var obj = $("#PopupFiles .row");
                var id;
                var ids = "";
                jQuery.each(obj, function (i, val) {
                    id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                    ids += id + ",";
                });

                $("#ListContent").load(AppConfig.baseUrl + "Core/Banners/SaveFiles #ListContent", { Id: $("#hBannerId").val(), hSelectedFilesIds: ids });

                $(this).dialog('close');
            }
        }
    });

    $("#PopupImages").dialog({
        modal: true,
        open: LoadPopupImages,
        autoOpen: false,
        height: 666,
        width: 913,
        buttons: {
            cancel: function () {
                $(this).dialog('close');
            },
            accept: function () {
                var obj = $("#PopupImages .row");
                var id;
                var ids = "";
                jQuery.each(obj, function (i, val) {
                    id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                    ids += id + ",";
                });

                $("#ListContent").load(AppConfig.baseUrl + "Core/Banners/SaveFiles #ListContent", { Id: $("#hBannerId").val(), hSelectedFilesIds: ids });

                $(this).dialog('close');
            }
        }
    });
});

function LoadPopupFiles() {
    $.get(AppConfig.baseUrl + "Core/Downloads/ShowGallery", { bannerId: $("#hBannerId").val(), downloads: true }, function (data) {
        $("#PopupFiles").html(data);
    });

}

function LoadPopupImages() {
    $.get(AppConfig.baseUrl + "Core/Downloads/ShowGallery", { bannerId: $("#hBannerId").val(), downloads: false }, function (data) {
        $("#PopupImages").html(data);
    });

}

function SelectFile(action) {
    $("#form").attr("action", action);
    
    $('.ui-dialog-buttonpane button:contains(cancel)').html($("#cancel").val());
    $('.ui-dialog-buttonpane button:contains(accept)').html($("#accept").val());

    $('#PopupFiles').dialog("open");
}


function SelectImage(action) {
    $("#form").attr("action", action);

    $('.ui-dialog-buttonpane button:contains(cancel)').html($("#cancel").val());
    $('.ui-dialog-buttonpane button:contains(accept)').html($("#accept").val());

    $('#PopupImages').dialog("open");
}   