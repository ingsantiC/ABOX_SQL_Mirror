$(document).ready(function () {

    $(".actionClass").click(function () {
        var action = $(this).attr("href");
        if (action.indexOf("MoverA") != -1) {
            $("#form").attr("action", action);
            $('#PopupContainerSelection').dialog("open");
        }
        if (action.indexOf("IncludeContainersInBorrow") != -1) {
            $("#form").attr("action", action);
            $('#PopupBorrowSingleSelection').dialog("open");
        }
        return false;
    });
    //Popup de explorador para seleccionar uno solo
    $("#PopupContainerSelection").dialog({
        bgiframe: true,
        modal: true,
        open: LoadPopupContainer,
        autoOpen: false,
        height: 500,
        width: 800,
        buttons: {
            Ok: function () {
                var obj = $("#PopupContainerSelection .row");
                var id;
                var ids = "";
                jQuery.each(obj, function (i, val) {

                    id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                    ids += id + ",";
                });
                $("#destinationContainer").val(ids);
                $('#form').submit();
            },
            Cancel: function () {
                $(this).dialog('close');
            }
//            'Cancelar': function () {
//                $("mode").val("");
//                $(this).dialog('close');
//            }
        }
    });
    
    $("#PopupFolderCopySelection").dialog({
        bgiframe: true,
        modal: true,
        open: LoadPopupFolderCopy,
        autoOpen: false,
        height: 530,
        width: 350,
        buttons: {
            'Cancelar': function () {
                $(this).dialog('close');
            }
        }
    
});
    function LoadPopupContainer() {
        var url = AppConfig.baseUrl + "Archivo/Containers/ShowPopupContainerSelectionWithFilter/" + $("#currentContainer").val() + "?moveMode=true";
        $("#PopupContainerSelection").load(url);
    }

    $("#PopupContainerDocsSelection").dialog({
        bgiframe: true,
        modal: true,
        open: LoadPopupDocument,
        autoOpen: false,
        height: 500,
        width: 800,

        buttons: {
            Cancel: function () {
                $("mode").val("");
                $(this).dialog('close');
                
            },
            Ok: function () {
                $("mode").val("");
                var obj = $("#popupbrowsercontainer .row");
                var id;
                var ids = "";
                jQuery.each(obj, function (i, val) {
                    id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                    ids += id + ",";
                });


                $('#form').submit();
            }
        }
    });
    
    $("#PopupBorrowSingleSelection").dialog({
        bgiframe: true,
        modal: true,
        open: LoadPopupBorrowSingleSelection,
        autoOpen: false,
        height: 120,
        width: 250,

        buttons: {
            Cancel: function () {
                $(this).dialog("destroy");
            },
            Ok: function () {
                $("#CodeBorrow").val($("#txtBorrow").val().substring($("#txtBorrow").val().lastIndexOf('(')+1, $("#txtBorrow").val().lastIndexOf(')')));
                $('#form').submit();
            }
        }
    });
    function LoadPopupDocument() {
        $("mode").val("capDocs");
        $("#PopupContainerDocsSelection").load(AppConfig.baseUrl + "Archivo/Containers/ShowPopupContainerSelection/" + $("#currentContainer").val() + "?newMode=True&ArchiveMode=True&SelectedId=" + $("#currentContainer").val());

    }
    function LoadPopupFolderCopy() {
        var url = AppConfig.baseUrl + "Archivo/Containers/ShowPopupContainerSelection/" + $("#currentFolder").val() + "?copyMode=true";
        $("#PopupFolderCopySelection").load(url);
    }
    
    function LoadPopupBorrowSingleSelection() {
        var url = AppConfig.baseUrl + "Archivo/Containers/ShowPopupBorrowSingleSelection";
        $("#PopupBorrowSingleSelection").load(url);
    }

}); 