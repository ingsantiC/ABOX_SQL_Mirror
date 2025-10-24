var controller = "DocumentAnnexes";
var area ="Document";

// Función para mover un elemento de un listado
function Move(direction, id, param) {

    // Esta variable nos indica si ya se está ordenando algún elemento, lo que podría causar una inconsistencia: #2354
    if ($("#isMoving").val() == "true") {
        alert("Espere a que termine la petición anterior, gracias.");
        return;
    }
    
    $("#isMoving").val("true");

    $.ajax({
        type: "POST",
        url: AppConfig.baseUrl + area + "/" + controller + "/Move" + direction,
        data: "id=" + id + param,
        dataType: "html",
        success: function (msg) {
            $("#ajaxGrid").html(msg);

            // Borramos mensaje (si había)
            $("#message").remove();

            // Mostramos mensaje de modificación correcta
            $("#Cencabezadocontenido").prepend("<div id=\"message\" class=\"success Cmessage\">Orden modificado correctamente.</div>");

            // Resaltamos la fila
            $("#row" + id).addClass("gridrow_updated");

            $("#isMoving").val("");
        }

    });
}