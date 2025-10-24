$(document).ready(function () {
    
    //DragAndDropHTML Drag para carpetas y expedientes
    $("div[draggable='contentBrowser']").draggable({
        cancel: "span.notdraggablezone",
        //containment: $("#Ctextocontenido"),
        cursor: "move",
        scroll: true,
        cursorAt: { top: 15, left: 0 },
        helper: function () {
            var cloned = $(this).clone();
            cloned.find("td:empty, td:first").remove();
            return cloned;
        },
        start: function (event, ui) {
            ui.helper.css('opacity', '0.6');
        },
        stop: function (event, ui) {
            $("tr[draggable='contentBrowser']").draggable("option", { revert: false });
        }
    });

    //DragAndDropHTML Drag para documentos hacia carpetas y expedientes
    $("tr[draggable='contentBrowser']").draggable({
        cancel: "span.notdraggablezone",
        //containment: $("#Ctextocontenido"),
        cursor: "move",
        scroll: true,
        cursorAt: { top: 15, left: 0 },
        helper: function () {
            var cloned = $(this).clone();
            cloned.find("td:empty, td:first").remove();
            return cloned;
        },
        start: function (event, ui) {
            ui.helper.css('opacity', '0.6');
        },
        stop: function (event, ui) {
            $("tr[draggable='contentBrowser']").draggable("option", { revert: false });
        }
    });

    //DragAndDropHTML Drop para carpetas y expedientes
    $("div[droppable='contentBrowser']").droppable({
        accept: $("tr[draggable='contentBrowser'], div[draggable='contentBrowser'], tr[draggable='documentWitoutHolder']"),
        //hoverClass: "ui-state-active",
        hoverClass: "dz-drag-hover",
        tolerance: "pointer",
        drop: function (event, ui) {
            $("#dialog-confirm").dialog({
                buttons: {
                    Aceptar: function () {
                        $(this).dialog("close");
                        var idToMove;
                        var ctller;
                        if ($(ui.draggable).attr("documentid")) {
                            idToMove = $(ui.draggable).attr("documentid");
                            ctller = "Documents";
                        } else {
                            idToMove = $(ui.draggable).find("div.imagensubcarpeta").attr("folderId");
                            ctller = "Folders";
                        }

                        $.ajax({
                            type: "POST",
                            url: AppConfig.baseUrl + "Document/" + ctller + "/MoveJson",
                            data: "ids_check=" + idToMove + "&currentFolder=" + $("#currentFolder").val() + "&destinationFolder=" + $(event.target).find("div.imagensubcarpeta").attr("folderId"),
                            success: function (data) {
                                if (!data.error) {
                                    location.reload();
                                } else {
                                    $("#dialog-confirm").dialog("close");
                                    alert(data.result);
                                }
                            }
                        });
                    },
                    Cancelar: function () {
                        $(this).dialog("close");
                    }
                }
            });
            $("#dialog-confirm").html("<p>" + areYouSureMoveContent + "</p>");
            $("#dialog-confirm").dialog("open");
        }
    });

    //DragAndDropHTML Drop para el rastro de migas
    $("li[droppable='contentBrowser']").droppable({
        accept: $("tr[draggable='contentBrowser'], div[draggable='contentBrowser'], tr[draggable='documentWitoutHolder']"),
        //hoverClass: "ui-state-active",
        hoverClass: "dz-drag-hover",
        tolerance: "pointer",
        drop: function (event, ui) {
            $("#dialog-confirm").dialog({
                buttons: {
                    Aceptar: function () {
                        $(this).dialog("close");
                        var idToMove;
                        var ctller;
                        if ($(ui.draggable).attr("documentid")) {
                            idToMove = $(ui.draggable).attr("documentid");
                            ctller = "Documents";
                        } else {
                            idToMove = $(ui.draggable).find("div.imagensubcarpeta").attr("folderId");
                            ctller = "Folders";
                        }

                        $.ajax({
                            type: "POST",
                            url: AppConfig.baseUrl + "Document/" + ctller + "/MoveJson",
                            data: "ids_check=" + idToMove + "&currentFolder=" + $("#currentFolder").val() + "&destinationFolder=" + $(event.target).attr("id"),
                            success: function (data) {
                                if (!data.error) {
                                    location.reload();
                                } else {
                                    $("#dialog-confirm").dialog("close");
                                    alert(data.result);
                                }
                            }
                        });
                    },
                    Cancelar: function () {
                        $(this).dialog("close");
                    }
                }
            });
            $("#dialog-confirm").html("<p>" + areYouSureMoveContent + "</p>");
            $("#dialog-confirm").dialog("open");
        }
    });


    //CaseFolder

    //DragAndDropHTML Documento libre a Hueco
    $("tr[droppable='documentWitoutHolder']").droppable({
        accept: $("tr[draggable='documentWitoutHolder']"),
        hoverClass: "ui-state-active",
        drop: function (event, ui) {
            $("#dialog-confirm").dialog({
                buttons: {
                    Aceptar: function () {
                        $.ajax({
                            type: "POST",
                            url: AppConfig.baseUrl + "Document/Documents/MoveToHolder",
                            data: "documentId=" + $(ui.draggable).attr("documentid") + "&caseFolderId=" + $("#currentFolder").val() + "&holderId=" + $(event.target).attr("holderId"),
                            success: function (data) {
                                if (!data.error) {
                                    location.reload();
                                } else {
                                    $("#dialog-confirm").dialog("close");
                                    alert(data.result);
                                }
                            }
                        });
                    },
                    Cancelar: function () {
                        $(this).dialog("close");
                    }
                }
            });
            $("#dialog-confirm").html("<p>" + areYouSureMoveContent + "</p>");
            $("#dialog-confirm").dialog("open");
        }
    });
    /*
    var isLeftButtonPressed = false;
    $(document).mousedown(function (e) {
        if (e.which === 1) isLeftButtonPressed = true;
    });
    $(document).mouseup(function (e) {
        if (e.which === 1) isLeftButtonPressed = false;
    });

    $(document).keyup(function (e) {
        if (isLeftButtonPressed && (e.which === 27 || e.keyCode === 27)) {
            //HolderIn
            //HolderOut

            $("tr[droppable='documentWitoutHolder']").droppable("option", "accept", "#none");
            $("div[droppable='documentOnHolder']").droppable("option", "accept", "#none");

            $("tr[draggable='documentWitoutHolder']").draggable({ 'revert': true });//.trigger('mouseup');
            $("tr[draggable='documentOnHolder']").draggable({ 'revert': true }).trigger('mouseup');

            $("tr.ui-state-active").removeClass("ui-state-active");
            $("div.ui-state-active").removeClass("ui-state-active");

            $("tr[droppable='documentWitoutHolder']").droppable("option", "accept", $("tr[draggable='documentWitoutHolder']"));
            $("div[droppable='documentOnHolder']").droppable("option", "accept", $("tr[draggable='documentOnHolder']"));
        }
    });

    $(document).mousedown(function (e) {
        if (isLeftButtonPressed && (e.which === 3)) {
            //HolderIn
            $("tr[droppable='documentWitoutHolder']").droppable("option", "accept", "#none");
            $("tr[draggable='documentWitoutHolder']").draggable({ 'revert': true }).trigger('mouseup');
            $("tr.ui-state-active").removeClass("ui-state-active");
            $("tr[droppable='documentWitoutHolder']").droppable("option", "accept", $("tr[draggable='documentWitoutHolder']"));

            //HolderOut
        }
    });*/

    $("tr[draggable='documentWitoutHolder']").draggable({
        cancel: "span.notdraggablezone",
        //containment: $("#ListCaseFolderContent").find(".grid"),
        cursor: "move",
        scroll: true,
        cursorAt: { top: 15, left: 0 },
        helper: function () {
            var cloned = $(this).clone();
            cloned.find("td:empty, td:first").remove();
            return cloned;
        },
        start: function (event, ui) {
            ui.helper.css('opacity', '0.6');
        },
        stop: function (event, ui) {
            $("tr[draggable='documentWitoutHolder']").draggable("option", { revert: false });
        }
    });


    //DragAndDropHTML Documento en hueco a Libre
    $("div[droppable='documentOnHolder']").droppable({
        accept: $("tr[draggable='documentOnHolder']"),
        hoverClass: "ui-state-active",
        drop: function (event, ui) {
            $("#dialog-confirm").dialog({
                buttons: {
                    Aceptar: function () {
                        $.ajax({
                            type: "POST",
                            url: AppConfig.baseUrl + "Document/Documents/HolderOutDocument",
                            data: "documentId=" + $(ui.draggable).attr("documentid"),
                            success: function (data) {
                                if (!data.error) {
                                    location.reload();
                                } else {
                                    $("#dialog-confirm").dialog("close");
                                    alert(data.result);
                                }
                            }
                        });
                    },
                    Cancelar: function () {
                        $(this).dialog("close");
                    }
                }
            });
            $("#dialog-confirm").html("<p>" + areYouSureMoveContent + "</p>");
            $("#dialog-confirm").dialog("open");
        }
    });

    $("tr[draggable='documentOnHolder']").draggable({
        cancel: "span.notdraggablezone",
        containment: $("#Ctextocontenido"),
        cursor: "move",
        scroll: true,
        cursorAt: { top: 15, left: 0 },
        helper: function () {
            var cloned = $(this).clone();
            cloned.find("td:empty, td:first").remove();
            return cloned;
        },
        start: function (event, ui) {
            ui.helper.css('opacity', '0.6');
        },
        stop: function (event, ui) {
            $("tr[draggable='documentOnHolder']").draggable("option", { revert: false });
        }
    });

});