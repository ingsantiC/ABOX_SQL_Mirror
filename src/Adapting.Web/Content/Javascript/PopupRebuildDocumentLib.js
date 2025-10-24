/*$(document).ready(function () {
    $("#PopupRebuildDocument").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupRebuildDocument(),
        autoOpen: false,
        height: 150,
        width: 350,
        position: "center",
        buttons: {
            Ok: function () {
                //$("#form").submit();
                //$("a.RebuildDocumentLink").click();
                if ($("#PopupRebuildDocument #template").val() == "") {
                    alert("Debe seleccionar una plantilla");
                } else {
                    var url = $("a.RebuildDocumentLink").attr("href");
                    var operatorval = "?";

                    if (url.indexOf("?") != -1) {

                        operatorval = "&";
                    }
                    url = url + operatorval + "template=" + $("#PopupRebuildDocument #template").val() + "&hDocumentTypeId=" + $("#hDocumentTypeId").val();
                    window.location = url;
                }
            },
            'Cancelar': function () {
                $(this).dialog('close');
            }
        }
    });

});*/

function TestToShowPopupRebuildDocument() {
    $("#PopupRebuildDocument").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupRebuildDocument(),
        autoOpen: false,
        height: 205,
        width: 350,
        position: "center",
        buttons: {
            Ok: function () {
                //$("#form").submit();
                //$("a.RebuildDocumentLink").click();
                if ($("#PopupRebuildDocument #template").val() == "" && $('#dynamicTemplateUpload').val() == "") {
                    alert("Debe seleccionar una plantilla");
                } else {

                    if ($('#dynamicTemplateUpload').val()) {

                        var formData = new FormData();
                        jQuery.each(jQuery('#dynamicTemplateUpload')[0].files,
                            function(i, file) {
                                formData.append('file-' + i, file);
                            });

                        $.ajax({
                            url: AppConfig.baseUrl + "Document/Documents/UploadDynamicTemplateFile",
                            type: "post",
                            data: formData,
                            processData: false,
                            contentType: false,
                            success: function (data) {
                                console.log(data);
                                if (data == "Tipo de archivo no válido") {
                                    alert(data)
                                    return;
                                }
                                var url = $("a.RebuildDocumentLink").attr("href");
                                var operatorval = "?";
                                if (url.indexOf("?") != -1) {
                                    operatorval = "&";
                                }
                                url = url +
                                    operatorval +
                                    "template=" +
                                    $("#PopupRebuildDocument #template").val() +
                                    "&hDocumentTypeId=" +
                                    $("#hDocumentTypeId").val() +
                                    "&dynamicFileTempId=" +
                                    data + "&allowMoveAnnex=" + $("#allowMoveAnnex").is(':checked');
                                console.log(url);
                                
                                window.location = url;
                            },
                            error: function (error) {
                                console.log("Error", error);
                            }
                        });
                    } else {
                        var url = $("a.RebuildDocumentLink").attr("href");
                        var operatorval = "?";

                        if (url.indexOf("?") != -1) {

                            operatorval = "&";
                        }

                        url = url + operatorval + "template=" + $("#PopupRebuildDocument #template").val() + "&hDocumentTypeId=" + $("#hDocumentTypeId").val() + "&allowMoveAnnex=" + $("#allowMoveAnnex").is(':checked');
                     
                        window.location = url;
                    }
                }
            },
            'Cancelar': function () {
                $(this).dialog('close');
            }
        }
    });
}

function loadPopupRebuildDocument() {
    var code = $("#Code").val();
    var documentType = $("#hDocumentTypeId").val();
    var url = AppConfig.baseUrl + "Document/Documents/ShowPopupRebuildDocument";
    $("#PopupRebuildDocument").load(url, { Id: code, hDocumentTypeId: documentType }, function () {
        $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
        $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    });

}
function openPopupRebuildDocument(dynamicIsActive = false) {

    if ($("#DocumentFormTemplate").val() == null || dynamicIsActive) {
        TestToShowPopupRebuildDocument();
        //var action = $("a.RebuildDocumentLink").attr("href");
        //$("#form").attr("action", action);
        $("#PopupRebuildDocument").dialog("open");
        //$("#PopupRebuildDocument").dialog('option', 'buttons', { "Aceptar": function () { window.location = "Document/Documents/ShowPopupRebuildDocument?" }, "Cancelar": function () { $(this).dialog("close"); } });
        //$("#link").select();
    } else {
        var url = $("a.RebuildDocumentLink").attr("href");
        var operatorval = "?";

        if (url.indexOf("?") != -1) {

            operatorval = "&";
        }
        url = url + operatorval + "template=" + $("#DocumentFormTemplate").val() + "&hDocumentTypeId=" + $("#hDocumentTypeId").val() + "&allowMoveAnnex=" + $("#allowMoveAnnex").is(':checked');
        
        window.location = url;
    }
}

function TestToShowPopupRebuildDocumentImport() {
    $("#PopupRebuildDocument").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupRebuildDocumentImport(),
        autoOpen: false,
        height: 205,
        width: 350,
        position: "center",
        buttons: {
            Ok: function () {
                if ($("#PopupRebuildDocument #template").val() == "" && $('#dynamicTemplateUpload').val() == "") {
                    alert("Debe seleccionar una plantilla");
                } else {

                    if ($('#dynamicTemplateUpload').val()) {
                        var formData = new FormData();
                        jQuery.each(jQuery('#dynamicTemplateUpload')[0].files,
                            function (i, file) {
                                formData.append('file-' + i, file);
                            });

                        $.ajax({
                            url: AppConfig.baseUrl + "Document/Documents/UploadDynamicTemplateFileMasivas",
                            type: "post",
                            data: formData,
                            processData: false,
                            contentType: false,
                            success: function (data) {
                                $("#TempFileTemplate").val(data.Id);
                                $("#FileTempTemplateView").attr("value", data.Code);
                                $("#TempFileTemplateLabel").html($('#dynamicTemplateUpload')[0].files[0].name);
                                $(".ImageTemplate").remove();
                                $("#Image").append($('<a class=\"ImageTemplate\"><img id="imageHoverTemplate" alt=\"Descargable\" src="" title=\"Descargable\"></a>'));
                                $("#imageHoverTemplate").attr("src", AppConfig.baseUrl + "Content/Images/pdf.png");
                                $('#Image').show();
                                $("#PopupRebuildDocument").dialog('close');
                                //var url = $("a.RebuildDocumentLink").attr("href");
                                //var operatorval = "?";
                                //if (url.indexOf("?") != -1) {
                                //    operatorval = "&";
                                //}
                                //url = url +
                                //    operatorval +
                                //    "template=" +
                                //    $("#PopupRebuildDocument #template").val() +
                                //    "&hDocumentTypeId=" +
                                //    $("#hDocumentTypeId").val() +
                                //    "&dynamicFileTempId=" +
                                //    data;

                                //window.location = url;
                            },
                            error: function (error) {
                                console.log("Error", error);

                            }
                        });
                    } else {
                        console.log($("#PopupRebuildDocument #template").val());
                        var template = $("#PopupRebuildDocument #template").val();
                        $('#FileTempTemplateView').val(template);
                        $("#TempFileTemplate").val($("#PopupRebuildDocument #template").val());
                        $("#TempFileTemplateLabel").html($("#PopupRebuildDocument #template  option:selected").text());
                        $("#PopupRebuildDocument").dialog('close');
                        $(".ImageTemplate").remove();
                        $("#Image").append($('<a class=\"ImageTemplate\"><img id="imageHoverTemplate" alt=\"Descargable\" src="" title=\"Descargable\"></a>'));
                        $("#imageHoverTemplate").attr("src", AppConfig.baseUrl + "Content/Images/pdf.png");
                        $('#Image').show();
                    }
                }
            },
            'Cancelar': function () {
                $(this).dialog('close');
            }
        }
    });
}
function loadPopupRebuildDocumentImport() {
    var code = $("#Code").val();
    var documentType = $("#hDocumentTypeId").val();
    var url = AppConfig.baseUrl + "Document/Documents/ShowPopupRebuildDocuments";
    $("#PopupRebuildDocument").load(url, { Id: code, hDocumentTypeId: documentType }, function () {
        $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
        $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    });

}
function openPopupRebuildDocumentImport(dynamicIsActive = true) {   
    if ($("#DocumentFormTemplate").val() == null || dynamicIsActive) {
        TestToShowPopupRebuildDocumentImport();
        //var action = $("a.RebuildDocumentLink").attr("href");
        //$("#form").attr("action", action);
        $("#PopupRebuildDocument").dialog("open");
        //$("#PopupRebuildDocument").dialog('option', 'buttons', { "Aceptar": function () { window.location = "Document/Documents/ShowPopupRebuildDocument?" }, "Cancelar": function () { $(this).dialog("close"); } });
        //$("#link").select();
    } else {
        var url = $("a.RebuildDocumentLink").attr("href");
        var operatorval = "?";

        if (url.indexOf("?") != -1) {

            operatorval = "&";
        }
        url = url + operatorval + "template=" + $("#DocumentFormTemplate").val() + "&hDocumentTypeId=" + $("#hDocumentTypeId").val() + "&allowMoveAnnex=" + $("#allowMoveAnnex").is(':checked');
        
        window.location = url;
    }
}