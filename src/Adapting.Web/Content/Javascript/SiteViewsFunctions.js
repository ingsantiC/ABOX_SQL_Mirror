$(document).ready(function() {

    if ($("#moduleName").val() != "") {
        var action = $("#contentAction").val();
        var actionAction = $("#actionAction").val();
        LoadDropDownList(action, "moduleName", "controllerName", "controllerSelected");
        if ($("#controllerSelected").val() != null) {
            LoadDropDownList(actionAction, "controllerSelected", "actionName", "actionSelected");
        }

    }

    $("#moduleName").change(function() {
        $("#controllerSelected").val("");
        $("#parameters").val("");
        var action = $("#contentAction").val();
        LoadDropDownList(action, "moduleName", "controllerName", "controllerSelected");
    });

    $("#controllerName").change(function() {
        $("#actionSelected").val("");
        $("#parameters").val("");
        var action = $("#actionAction").val();
        LoadDropDownList(action, "controllerName", "actionName", "actionSelected");
    });
});

// sourceId : id del combo de origen
// targetId : id del combo a cargar
// targetIdSelected : id del elemento del combo que aparecerá seleccionado
function LoadDropDownList(action, sourceId, targetId, targetIdSelected) {
    var sourceName = $("#" + sourceId).val();
    var module = $("#moduleName").val();
    $.ajax({
        url: action,
        type: 'post',
        dataType: "json",
        data: 'sourceName=' + sourceName + '&module=' + module,
        success: function(data) {
            $("#" + targetId + " >option").remove();
            $("#" + targetId + "").append($('<option></option').val("").html("Ninguna"));
            $.each(data, function(val, item) {
                if (item.Key == $("#" + targetIdSelected).val()) {
                    $("#" + targetId).append($('<option selected="selected"></option>').val(item.Key).html(item.Value));
                } else {
                    $("#" + targetId).append($('<option></option>').val(item.Key).html(item.Value));
                }
            });
        }
    });
}


// Muestra en texto los parámetros que se tienen que pasar para formar el link correctamente
function ShowRequiredParameters() {
    var controllerName = $("#controllerName").val();
    var action = $("#actionName").val();
    var moduleName = $("#moduleName").val();
    var urlAction = $("#getRequiredParametersAction").val();
    //var controllerName = action.split('.')[0];
    var actionName = action;
    $.post(urlAction, { 'controllerName': controllerName, 'actionName': actionName, 'moduleName': moduleName }, function(data) {
        $("#requiredParameters").text("");
        if (data.toString() != "") {
            $("#requiredParameters").append("Parámetros: " + data.toString());
        }
    });
}