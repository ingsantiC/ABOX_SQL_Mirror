$(document).ready(function () {
    var url2 = '<%=Url.Action("UbicarEnContenedor","Containers",new {area="Archivo"}) %>';
    $.getJSON(url2, { documentId: '<%=Model.Id %>' }, function (data) {
        if (data[0].isArchived == true) {
            //                var inArchivo = document.getElementById("Datosdocumento");
            //                var division = document.createElement("div");
            //                division.id = "DivDocInArchive";
            var division = document.getElementById("DivDocInArchive");
            var enlace = document.createElement("a");
            enlace.href = data[0].href;
            var imagen = document.createElement("img");
            imagen.src = "/Themes/AdminBlue/Images/Containers_logo.png";
            enlace.appendChild(imagen);
            division.appendChild(enlace);
            //                inArchivo.appendChild(division);
        }
    });
});