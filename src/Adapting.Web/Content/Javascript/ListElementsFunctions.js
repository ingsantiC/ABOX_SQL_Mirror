// Funciones para ordenar un listado de elementos, borrar y añadir nuevos

$(document).ready(function () {
    // Si estamos en edición cargaremos los valores de la lista
    var listValues = $("#listValues").attr("value");
    if (listValues != "") {
        var values = listValues.toString().split(',');
        $.each(values, function (val, text) {
            // El 1er elemento no lo añadimos porque ya esta pintado en la página
            if (val != "0") {
                AddListElement(text);
            }
        });
    }
    $("#ulListElements").sortable();

    $("#form").submit(function () {
        $("#listOrder").val($("#ulListElements").sortable('toArray').toString());
    });
});


var numElements = 1;

function CreateListElement(elementValue, cultureValues) {

    if (elementValue || elementValue === "" && cultureValues) {
        var numElements = $("#listElementsCount").val();
        numElements++;

        $("#ulListElements").append("<li id=\"liElementNew" + numElements + "\" class=\"item\"><span id=\"liElementNew" + numElements + "Content\"></span></li>");

        $("#liElementNew" + numElements + "Content").load(AppConfig.baseUrl + "Dialogs/CreateEmptyLocalizationPopup", { labelName: "listElementNew" + numElements, cultures: cultureValues });

        var imgDelete = " <img src='" + AppConfig.baseUrl + "Content/Images/delete.png' alt=\"Borrar elemento\" onclick=\"RemoveNewListElement('New" + numElements + "');\" />";
        $("#liElementNew" + numElements).append(imgDelete);

        var codeAndId = "<span><b> Código:</b><input id=\"listElementCodeNew" + numElements + "\" name=\"listElementCodeNew" + numElements + "\" style=\"margin-top: .2rem\" onChange=\"isValidCode('listElementCodeNew" + numElements + "','/Core/Fields/IsListElementCodeAvaliable?&code=" + numElements + "&idElement=" + numElements + "','Código no válido')\" type=\"text\" value=\"" + numElements+"\" ></span> <span> <b>Id: </b></span>";
        $("#liElementNew" + numElements).append(codeAndId);

        $("#listElementsCount").val(numElements);

        $("#listMessage").remove();
        $("#divListElements").prepend("<div id=\"listMessage\" class=\"info\" style=\"font-size:100%\">Recuerde guardar la lista para que los cambios tengan efecto.</div>");
    }

}

function RemoveListElement(numElement, validationUrl) {

    if (numElement && validationUrl) {
        $.ajax({
            url: validationUrl,
            type: 'post',
            dataType: "json",
            success: function (data) {

                if (data) {
                    if (confirm("Esta acción no se puede deshacer, ¿Desea continuar?")) {
                        $("#liElement" + numElement).remove();
                        $("#listMessage").remove();
                        $("#divListElements").prepend("<div id=\"listMessage\" class=\"info\" style=\"font-size:100%\">Recuerde guardar la lista para que los cambios tengan efecto.</div>");
                    }
                }
                else {
                    alert("No se puede eliminar esta entrada porque ya esta asociada a algún metadato");
                }
            }
        });
    }
}

function RemoveNewListElement(numElement) {
    if (numElement) {
        if (confirm("Esta acción no se puede deshacer, ¿Desea continuar?")) {
            $("#liElement" + numElement).remove();
        }
    }
}