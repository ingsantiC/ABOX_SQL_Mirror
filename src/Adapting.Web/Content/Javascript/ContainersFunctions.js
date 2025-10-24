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
            if (action.indexOf("MoverA") != -1) {

                $("#form").attr("action", action);
                $('#PopupContainerSelection').dialog("open");
            }
            else {

                if (action.indexOf("MoveDocumentTo") != -1 || action.indexOf("MoveCaseFolderTo") != -1) {
                    console.log("Hola", action)
                    $("#form").attr("action", action);
                    $('#PopupContainerDocsSelection').dialog("open");
                } else if (action.indexOf("IncludeContainersInBorrow") != -1) {
                        $("#form").attr("action", action);
                        $('#PopupBorrowSingleSelection').dialog("open");
                }
                else {
                    if (action.indexOf("ClearContainer") != -1) {
                        $("#form").attr("action", action);
                    } else {

                        if (action.indexOf("RemoveDocument") != -1 || action.indexOf("RemoveCaseFolder") != -1) {
                            $("#form").attr("action", action);

                        } else {
                            var blankIndex = action.indexOf("target=_blank");
                            if (blankIndex != -1) {
                                $("#form").attr("target", "_blank");
                            }
                        }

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

function activarCantDocumentos(combo) {
        
    var capacidadDoc = document.getElementById("capacityDocument");
    if(combo.checked) {
        capacidadDoc.disabled = false;
    }
    else {
        capacidadDoc.disabled = true;
        
    }
}







