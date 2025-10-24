function LoadDownload(type, popupId, selectFileText) {
    var url = AppConfig.baseUrl + "Core/Downloads/AddDownload?fileType=" + type;
    $("#" + popupId + " #Ccontenidocontenidopopup").load(url + " #Ctextocontenido", function () {
        var urlSwfUpload = AppConfig.baseUrl + "Core/SwfUploader/UploadSwf";
        LoadSwfUpload(urlSwfUpload, selectFileText);
    });
}

function LoadListDownloads(popupId, selectFileText) {
    var url = AppConfig.baseUrl + "Core/Downloads/SaveAddedDownload";
    var urlOK = AppConfig.baseUrl + "Core/Downloads/ShowGallery";
    $.ajax({
        url: url,
        type: 'post',
        data: $("#formPopup").serializeArray(),
        success: function (data) {
            var ss = data.toString();
            var ss1 = ss.substring(0, 7);

            if (ss1 == "[object") {
                $("#" + popupId + " #Ccontenidocontenidopopup").load(urlOK + " #Ctextocontenido", { "downloads": data[0].downloads });
            } else {

                var html = jQuery("<div>").append(data);
                var ctextocontenido = html.find("#Ccontenidocontenidopopup").html();

                $("#" + popupId + " #Ccontenidocontenidopopup").empty();

                $("#" + popupId + " #Ccontenidocontenidopopup").append(ctextocontenido);

                if ($("#spanButtonPlaceholder").length > 0) {
                    var urlSwfUpload = AppConfig.baseUrl + "Core/SwfUploader/UploadSwf";
                    LoadSwfUpload(urlSwfUpload, selectFileText);
                }
            }
        }
    });
} 