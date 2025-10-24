$(document).ready(function () {
    $("li[id^='relatedAction'] > a[href*=\"Workflow/Confirmation\"]").each(function (i, val) {
        var statecode = $(this).parent().attr("id");
        if (statecode.indexOf("relatedAction-") >= 0) {
            var statetag = $(this).parent();
            var statevector = statecode.split("-");
            var actioncode = statevector[statevector.length - 1];
            $("li[id='relatedAction-" + actioncode + "'] > a:not([href*=\"Workflow/Confirmation\"])").each(function (i, val) {
                //Cambia_todo el tag
                //$(statetag).html($(this).parent().html());
                //Cambia solo el link de la acción
                $(statetag).find(">:first-child").attr('href', $(this).attr('href'));
                $(statetag).find(">:first-child").attr('class', $(this).attr('class'));
                $(statetag).find(">:first-child").attr('onclick', $(this).attr('onclick'));
                //Cambia solo la imagen de la acción
                $(statetag).find(">:first-child").find(">:first-child").attr('style', $(this).find(">:first-child").attr('style'));
            });
        }
    });
    $("div[id=\"Workflowestados\"]").find('a[href*=\"Workflow/Confirmation\"]').each(
  function () {
      var statecode = $(this).text().replace("Workflow, ", "").trim();
      if ($(this).text().indexOf("Workflow,") >= 0) {
          var statevector = statecode.split("-");
          var actioncode = statevector[statevector.length - 1];
          var statetag = $(this).parent();
          $("li[id='relatedAction-" + actioncode + "'] > a:not([href*=\"Workflow/Confirmation\"])").each(function (i, val) {
              //Cambia_todo el tag
              //$(statetag).html($(this).parent().html());
              //Cambia solo el link de la acción
              $(statetag).find(">:first-child").attr('href', $(this).attr('href'));
              $(statetag).find(">:first-child").attr('class', $(this).attr('class'));
              $(statetag).find(">:first-child").attr('onclick', $(this).attr('onclick'));
              //Cambia solo la imagen de la acción
              $(statetag).find(">:first-child").find(">:first-child").attr('style', $(this).find(">:first-child").attr('style'));
          });
      }
  });

    $(".actionClass").click(function () {
        var action = $(this).attr("href");
        if (action.indexOf("MoveToDefault") != -1) {
            $("#form").attr("action", action.replace("Default", ""));
            $('#PopupFolderSingleSelection').dialog("open");
        } else {
            $("#form").attr("action", action);
            $('#PopupFolderSelection').dialog("open");
        }
        return false;
    });

    $(".copyActionClass").click(function () {
        var action = $(this).attr("href");
        if (action.indexOf("CopyToDefault") != -1) {
            $("#form").attr("action", action.replace("Default", ""));
            $('#PopupFolderSingleSelection').dialog("open");
        } else {
            $("#form").attr("action", action);
            $('#PopupFolderCopySelection').dialog("open");
        }
        return false;
    });

    $(".holderActionClass").click(function () {
        var action = $(this).attr("href");
        $("#form").attr("action", action);
        $('#PopupHolderSelection').dialog("open");
        return false;
    });

    $("#popupLabelOptionsDocument").dialog({
        bgiframe: true,
        modal: true,
        autoOpen: false,
        buttons: {
            'Aceptar': function () {
                var firsPosition = $("#popupLabelOptionsDocumentfirstPosition option:selected").text();
                $("#firstPosition").val(firsPosition);
                $("#elementsAmount").val($("#popupLabelOptionsDocumentelementsAmount").val());
                var url = $("#form").attr('action');
                url += "?firstPosition=" + firsPosition + "&elementsAmount=" + $("#popupLabelOptionsDocumentelementsAmount").val() + "&entity=document&Printers=" + $("#popupLabelOptionsDocumentprinters").val();
                $("#form").attr("action", url);
                $("#form").submit();
                $(this).dialog('close');
            },
            'Cancelar': function () {
                $(this).dialog('close');
            }
        }
    });

    $("#PopupFolderSelection").dialog({
        bgiframe: true,
        modal: true,
        open: LoadPopupFolder,
        autoOpen: false,
        /*height: 530,
        width: 350,*/
        height: 400,
        width: 900,
        buttons: {
            Ok: function () {
                var selectedTmp = $('#PopupFolderSelection #Popupseleccionados .row');
                if (selectedTmp.length > 0) {
                    var first = $(selectedTmp[0]);
                    var splitString = first.attr('id').split('_');
                    var folderId = splitString[splitString.length - 1];
                    $("#destinationFolder").val(folderId);
                    $("#form").submit();
                }
                
            },
            'Cancelar': function () {
                $(this).dialog('close');
            }
        }
    });
    
    $("#PopupFolderSingleSelection").dialog({
        bgiframe: true,
        modal: true,
        open: LoadPopupSingleSelection,
        autoOpen: false,
        height: 200,
        width: 300,
        buttons: {
            Ok: function () {
                var selectedTmp = $('#PopupFolderSingleSelection #Popupseleccionados .row');
                if (selectedTmp.length > 0) {
                    var first = $(selectedTmp[0]);
                    var splitString = first.attr('id').split('_');
                    var folderId = splitString[splitString.length - 1];
                    $("#destinationFolder").val(folderId);
                    $("#form").submit();
                }
            },
            'Cancelar': function () {
                $(this).dialog('close');
            },
            'Explorar': function () {
                var redirect = $("#form").attr("action");
                if (redirect.indexOf('MoveTo') != -1) {
                    $('#PopupFolderSelection').dialog("open");
                } else {
                    $('#PopupFolderCopySelection').dialog("open");
                }
                $(this).dialog('close');
            }
        }
    });

    $("#PopupMotiveAction").dialog({
        bgiframe: true,
        modal: true,
        open: LoadPopupMotiveAction,
        autoOpen: false,
        height: 200,
        width: 315,
        buttons: {
            Ok: function () {
                
                if ($("#msgAudit").val().trim() == "") {
                    alert("El texto no puede estar vacio.");
                } else {
                    $("#auditValue").val($("#msgAudit").val().trim());
                    $("#form").submit();
                    $(this).dialog('close');
                }
                
            },
            'Cancelar': function () {
                $(this).dialog('close');
            }
        }
    });

    $("#PopupFolderCopySelection").dialog({
        bgiframe: true,
        modal: true,
        open: LoadPopupFolderCopy,
        autoOpen: false,
        /*height: 530,
        width: 350,*/
        height: 400,
        width: 900,
        buttons: {
            Ok: function () {
                var selectedTmp = $('#PopupFolderCopySelection #Popupseleccionados .row');
                if (selectedTmp.length > 0) {
                    var first = $(selectedTmp[0]);
                    var splitString = first.attr('id').split('_');
                    var folderId = splitString[splitString.length - 1];
                    //var name = first.text();
                    $("#destinationFolder").val(folderId);
                    //$()
                    $("#form").submit();
                }
            },
            'Cancelar': function () {
                $(this).dialog('close');
            }
        }
    });

    $("#PopupFolderVerifyRecord").dialog({
        bgiframe: true,
        modal: true,
        open: LoadPopupFolderVerifyRecord,
        autoOpen: false,
        height: 300,
        width: 400,
        buttons: {
            Ok: function () {
                var selectedTmp = $('#Subcarpetas #Subcarpetaslistado .item_check:checked');
                if (selectedTmp.length > 0) {
                    var first = $(selectedTmp[0]);
                    $("#FolderSelect").val(first.attr('id'));
                    $.post($("form#verifyRecord").attr("action"), $("form#verifyRecord").serialize(), function (data) {
                        if (data.error) {
                            alert(data.result);
                        }else if (data.success) {
                            $("#PopupFolderVerifyRecord").html("<h2 style='text-align: center; margin: auto 0px; padding-top: 50px; color: seagreen;'>" +
                                data.result + "</h2><div style='text-align: center;'><img src='" + AppConfig.baseUrl + "Content/Images/Check-Verde.png'></div>");
                            $("#PopupFolderVerifyRecord").parent().find("button:contains(" + $("#accept").val() + ")").hide();
                        } else {
                            var fileRecordText = diffText(data.fileTemp, data.fileRecord, false, true, false).replace(/&para;/g, "").replace(/<br>/g, "");
                            var fileTempText = diffText(data.fileRecord, data.fileTemp, false, true, false).replace(/&para;/g, "").replace(/<br>/g, "");

                            $("#PopupFolderVerifyRecord").html("<h2 style='text-align: center; margin: auto 0px;'>Se detectaron las siguientes diferencias</h2><br><table><tr>" +
                                "<td><pre style='background-color: inherit;width: 400px;float: left;white-space: normal;margin: 10px;'><h3 style='text-align: center;'>Fichero original</h3><code class='text'>"
                                + fileRecordText + "</code></pre></td><td><pre style='background-color: inherit;width: 400px;float: left;white-space: normal;margin: 10px;'><h3 style='text-align: center;'>Fichero ingresado</h3><code class='text'>" + fileTempText + "</code></pre></td></tr>");
                            $("#PopupFolderVerifyRecord").parent().css({ "width": "900px" });
                            $("#PopupFolderVerifyRecord").css({ "height": "500px" });
                            $("#PopupFolderVerifyRecord").parent().find("button:contains(" + $("#accept").val() + ")").hide();
                        }
                        
                    },
                        'json' // I expect a JSON response
                    );
                }
            },
            'Cancelar': function () {
                $(this).dialog('close');
            }
        }
    });

    $("#PopupHolderSelection").dialog({
        bgiframe: true,
        modal: true,
        open: LoadPopupHolder,
        autoOpen: false,
        height: 530,
        width: 900,
        buttons: {
            Cancel: function () {
                $(this).dialog('close');
            },
            Ok: function () {
                var obj = $("#holders-picker-target-list .row");
                var doctype = $("#hDocumentTypeId").val();
                var changedoctype = false;
                var id;
                var ids = "";
                var hdoctype;
                var usingDocFree = $("#docFree").is(':checked');
                var newDocTypeToDocFree = $("#new_doctype_DocFree").val();

                jQuery.each(obj, function (i, val) {
                    hdoctype = $('input[id='+val.id+']').attr('holderdoctype');
                    id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);

                    if (doctype != null && hdoctype != null) {
                        changedoctype = doctype == hdoctype;
                    }

                    if (ids == "") {

                        ids = id + ",";
                    }
                    else {
                        ids = ids + id + ",";
                    }
                });

                var message = $("#messageToShowOnChangeTypeHolder").val();
                if (message == null || changedoctype || usingDocFree || confirm(message)) {
                    $("#hHoldersId").val(ids);

                    $("#hholdersReference").val($("#holdersreference").val());

                    var destinationfolder = $("#casefolderSelected").val();

                    $("#usingFreeDocs").val($("#freeDocs").val());

                    $("#destinationFolder").val(destinationfolder);

                    $("#usingDocFree").val(usingDocFree);
                    
                    $("#newDocTypeToDocFree").val(newDocTypeToDocFree);

                    $('#form').submit();
                }
            },
            ToReference: function () {
                var obj = $("#holders-picker-target-list .row");
                var doctype = $("#hDocumentTypeId").val();
                var changedoctype = false;
                var id;
                var ids = "";
                var hdoctype;
                var usingDocFree = $("#docFree").is(':checked');
                var newDocTypeToDocFree = $("#new_doctype_DocFree").val();

                jQuery.each(obj, function (i, val) {
                    hdoctype = $('input[id=' + val.id + ']').attr('holderdoctype');
                    id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);

                    if (doctype != null && hdoctype != null) {
                        changedoctype = doctype == hdoctype;
                    }

                    if (ids == "") {

                        ids = id + ",";
                    }
                    else {
                        ids = ids + id + ",";
                    }
                });
                
                var message = $("#messageToShowOnChangeTypeHolder").val();
                
                if (typeof message !== "undefined") {
                    message = 'El tipo documental no coincide, ¿Desea continuar?';
                }

                if (message == null || changedoctype || usingDocFree || confirm(message)) {
                    $("#hHoldersId").val(ids);

                    $("#hholdersReference").val(true);

                    var destinationfolder = $("#casefolderSelected").val();

                    $("#usingFreeDocs").val($("#freeDocs").val());

                    $("#destinationFolder").val(destinationfolder);

                    $("#usingDocFree").val(usingDocFree);

                    $("#newDocTypeToDocFree").val(newDocTypeToDocFree);

                    $('#form').submit();
                }
            }
        }
    });
});


function LoadPopupSingleSelection() {

   var url = AppConfig.baseUrl + "Document/Folders/ShowSingleSelection";
    var currentEnvironmentFolder = $("#currentEnvironmentFolder");
    if (currentEnvironmentFolder.length > 0) {
        url += "/" + currentEnvironmentFolder.val();
    }
    $("#PopupFolderSingleSelection").load(url, function () {
        var redirect = $("#form").attr("action");
        if (redirect.indexOf('MoveTo') != -1) {
            $(this).parent().find(".ui-dialog-buttonpane button:contains(Ok)").html("Mover");
        } else {
            $(this).parent().find(".ui-dialog-buttonpane button:contains(Ok)").html($("#accept").val());
        }
        $('.ui-dialog-buttonpane button:contains(Explorar)').attr("style", "float:left");
        $(this).parent().find('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
        $(this).parent().find('.ui-dialog-buttonpane button:contains(Explorar)').html("Explorar");
        
    });
}

function LoadPopupMotiveAction() {
    
    var url = AppConfig.baseUrl + "Document/Folders/ShowPopupMotiveAction";

    $("#PopupMotiveAction").load(url, function () {
        $(this).parent().find(".ui-dialog-buttonpane button:contains(Ok)").html($("#accept").val());
        $(this).parent().find('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    });
}

function LoadPopupHolder() {
   
    $('.ui-dialog-buttonpane button:contains(ToReference)').attr("style", "float:left");
    $('.ui-dialog-buttonpane button:contains(ToReference)').html($("#toReference").val());
   
    
    var url = AppConfig.baseUrl + "Document/Browser/Explore";
    var currentEnvironmentFolder = $("#currentEnvironmentFolder");
    if (currentEnvironmentFolder.length > 0) {
        url += "/" + currentEnvironmentFolder.val();
    }
    url += "?popupHolderSelector=true&popupResult=true&prefix=holders";
     /*Cambiar texto de los botones del popup de selección de hueco*/
    $("#PopupHolderSelection").load(url, function () {
        $(this).parent().find(".ui-dialog-buttonpane button:contains(Ok)").html("Mover");
        $(this).parent().find('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    });
}

function LoadPopupFolder() {
    //var url = AppConfig.baseUrl + "Document/Folders/ShowPopupFolderSelection/" + $("#currentFolder").val() + "?moveMode=true";
    //var url = AppConfig.baseUrl + "Document/Folders/ShowPopupFolderSelectionWithFilter" + /*$("#currentFolder").val() + */"?newMode=False&popupHolderSelector=False&allowOnlyFolders=False&SimpleCaseFolderResult=True&prefix=FolderSelection&popupName=FolderSelection";
    var url = AppConfig.baseUrl + "Document/Folders/ShowPopupFolderSelectionWithFilter";
    var currentEnvironmentFolder = $("#currentEnvironmentFolder");
    if (currentEnvironmentFolder.length > 0) {
        url += "/" + currentEnvironmentFolder.val();
    }
    url += "?newMode=False&popupHolderSelector=False&allowOnlyFolders=False&SimpleCaseFolderResult=True&prefix=FolderSelection&popupName=FolderSelection";
    var exceptionFolderId = $("#exceptionFolder").val();
    if (exceptionFolderId != null) {
        url += '&exceptionFolder=' + exceptionFolderId;
    }
    /*Cambiar texto de los botones del popup de selección de folder*/
    $("#PopupFolderSelection").load(url, function () {
        $(this).parent().find(".ui-dialog-buttonpane button:contains(Ok)").html($("#accept").val());
        $(this).parent().find('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    });
}

function LoadPopupFolderCopy() {
    //var url = AppConfig.baseUrl + "Document/Folders/ShowPopupFolderSelection/" + $("#currentFolder").val() + "?copyMode=true";
    var url = AppConfig.baseUrl + "Document/Folders/ShowPopupFolderSelectionWithFilter";
    var currentEnvironmentFolder = $("#currentEnvironmentFolder");
    if (currentEnvironmentFolder.length > 0) {
        url += "/" + currentEnvironmentFolder.val();
    }
    url += "?newMode=False&popupHolderSelector=False&allowOnlyFolders=False&SimpleCaseFolderResult=True&prefix=FolderCopySelection&popupName=FolderCopySelection";
    /*Cambiar texto de los botones del popup de selección de foldeCopy*/
    $("#PopupFolderCopySelection").load(url, function () {
        $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
        $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    });
}

function LoadPopupFolderVerifyRecord() {
    //var url = AppConfig.baseUrl + "Document/Folders/ShowPopupFolderSelection/" + $("#currentFolder").val() + "?copyMode=true";
    var url = AppConfig.baseUrl + "Document/Folders/ShowPopupVerifyRecord";
    var currentEnvironmentFolder = $("#currentEnvironmentFolder");
    $("#PopupFolderVerifyRecord").parent().find("button:contains(" + $("#accept").val() + ")").show();
    $("#PopupFolderVerifyRecord").parent().find("button:contains(" + $("#cancel").val() + ")").show();

    /*Cambiar texto de los botones del popup de selección de foldeCopy*/
    $("#PopupFolderVerifyRecord").load(url, function () {
        $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
        $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    });
}

var diffText = function (text1, text2, diff_delete = false, diff_insert = false, diff_convert_insert_to_delete = false) {
    var dmp = new diff_match_patch();

    var diff = dmp.diff_main(text1, text2);

    dmp.diff_cleanupSemantic(diff);
    dmp.diff_text2(diff);

    return dmp.diff_prettyHtml(diff, diff_delete, diff_insert, diff_convert_insert_to_delete);
};

        