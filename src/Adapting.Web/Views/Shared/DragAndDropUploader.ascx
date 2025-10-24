<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.UploadFileFormViewModel>" %>

<div class="dz-document-edit">
    <div id ="dropzoneJs" class="dropzone dz-clickable"></div>
    <%=Html.Hidden("fileTempId", Model != null ? Model.FileTempId : Guid.Empty)%>
    <%=Html.Hidden("filesTempId", "")%>
    <%=Html.Hidden("uploading")%>
    <%=Html.Hidden("submited") %>
     <%=Html.Hidden("error_TypeFile")%>
</div>


<script type="text/javascript">

    var delimiter = "";


    var maxFileSizeAbox = '<%=Model != null ? Model.MaxFileSize : 0 %>';
    if (maxFileSizeAbox > 0) {
        maxFileSizeAbox = maxFileSizeAbox / 1048576;
    } else {
        maxFileSizeAbox = 1000;
    }

    var extensionSupportedAbox = '<%=Model != null ? Model.SupportedExtensions : string.Empty %>';

    if (extensionSupportedAbox.trim().slice(-1) == ',') {
        extensionSupportedAbox = extensionSupportedAbox.trim().slice(0, -1);
    }

    //var Dropzone = require("dropzone");
    $("div#dropzoneJs").dropzone({
        url: "<%= Url.Action("UploadSwf", "SwfUploader", new {area = "Network"}) %>",
        maxFiles: '<%= Model != null ? Model.MaxFiles : 1 %>',
        //uploadMultiple: true,
        <% if (Model != null && Model.CanDelete)
           { %>
        addRemoveLinks: true,
        dictRemoveFile: "Eliminar",
        <% } %>
        parallelUploads: 99,
        dictDefaultMessage: "Seleccione/Arrastre el fichero",
        dictFileTooBig: "El tamaño máximo es: {{maxFilesize}}MiB.",
        dictInvalidFileType: "Tipo de archivo invalido",
        autoProcessQueue: true,
        acceptedFiles: extensionSupportedAbox,
        maxFilesize: maxFileSizeAbox,
        init: function () {
            //Para reemplazar el archivo, que solo se pueda subir uno a la vez
            this.on("maxfilesexceeded", function (file) {
                this.removeAllFiles();
                this.addFile(file);
            });

            /* Esto se debe mejorar para colocarle imagenes en miniatura a los documentos
            this.on('addedfile', function (file) {
                
                var ext = file.name.split('.').pop();
                var thumbnail = $('.dropzone .dz-preview.dz-file-preview:last img:last');
                if (ext == "pdf") {
                    //$(file.previewElement).find(".dz-details img").attr("src", "/Content/Images/pdf_logo.png");
                    thumbnail.css('background', 'url(/Content/Images/pdf_logo.png');
                } else if (ext.indexOf("doc") != -1) {
                    $(file.previewElement).find(".dz-details img").attr("src", "/Content/Images/word_logo.png");
                } else if (ext.indexOf("xls") != -1) {
                    $(file.previewElement).find(".dz-details img").attr("src", "/Content/Images/excel_logo.png");
                }
            });*/

            /*
            var submitButton = document.querySelector("#submit-all");
            var myDropzone = this; //closure

            submitButton.addEventListener("click", function () {
                myDropzone.processQueue(); //tell Dropzone to process all queued files
            });*/

        },/*
        complete: function (result) {
            alert("complete: " + result);
        },*/
        success: function (file, result) {
            $("#fileTempId").val(result);
            if ($("#filesTempId").val().indexOf(result) === -1) {
                $("#filesTempId").val($("#filesTempId").val() + delimiter + result);
                file.filetempid = result;
            }
            delimiter = ",";
            $("#uploading").val("false");
            file.previewElement.classList.add("dz-success");
            $("#error_TypeFile").val("ok")
            file.previewElement.classList.remove("dz-processing");
        }<% if (Model != null && Model.CanDelete)
            { %>,
        removedfile: function(file) {
            if ($("#filesTempId").val().indexOf(file.filetempid + ",") >= 0) {
                $("#filesTempId").val($("#filesTempId").val().replace(file.filetempid + ",",""));
            } else if ($("#filesTempId").val().indexOf("," + file.filetempid) >= 0) {
                $("#filesTempId").val($("#filesTempId").val().replace("," + file.filetempid, ""));
            } else if ($("#filesTempId").val().indexOf(file.filetempid) >= 0) {
                $("#filesTempId").val($("#filesTempId").val().replace(file.filetempid, ""));
            }
            $(document).find(file.previewElement).remove();
        }
        <% } %>
    });
</script>



    
