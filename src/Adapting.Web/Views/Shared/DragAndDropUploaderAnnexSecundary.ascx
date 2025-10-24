<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.UploadFileFormViewModel>" %>

<div class="dz-document-edit">
    <div id ="dropzoneJsAnnex" class="dropzone"></div>
    <%=Html.Hidden("fileAnnexTempId", Model.FileTempId)%>
    <%=Html.Hidden("filesAnnexsTempId", "")%>
    <%=Html.Hidden("uploadingAnnexs")%>
    <%=Html.Hidden("submited") %>
</div>


<script type="text/javascript">
    var delimiter = "";

    var maxFileSizeAbox = '<%=Model.MaxFileSize%>';
    if (maxFileSizeAbox > 0) {
        maxFileSizeAbox = maxFileSizeAbox / 1048576;
    } else {
        maxFileSizeAbox = 1000;
    }

    var extensionSupportedAbox = '<%=Model.SupportedExtensions%>';

    if (extensionSupportedAbox.trim().slice(-1) == ',') {
        extensionSupportedAbox = extensionSupportedAbox.trim().slice(0, -1);
    }
    
    //anexos secundarios multiples
    $("div#dropzoneJsAnnex").dropzone({
        url: "<%= Url.Action("UploadSwf", "SwfUploader", new {area = "Network"}) %>",
        maxFiles: 99,
        //uploadMultiple: true,
        addRemoveLinks: true,
        dictRemoveFile: "Eliminar",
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
        },
        success: function (file, result) {
            $("#fileAnnexTempId").val(result);
            if ($("#filesAnnexsTempId").val().indexOf(result) === -1) {
                $("#filesAnnexsTempId").val($("#filesAnnexsTempId").val() + delimiter + result);
                file.filetempid = result;
            }
            delimiter = ",";
            $("#uploadingAnnexs").val("false");
            file.previewElement.classList.add("dz-success");
            file.previewElement.classList.remove("dz-processing");
        },
        removedfile: function (file) {
            if ($("#filesAnnexsTempId").val().indexOf(file.filetempid + ",") >= 0) {
                $("#filesAnnexsTempId").val($("#filesAnnexsTempId").val().replace(file.filetempid + ",", ""));
            } else if ($("#filesAnnexsTempId").val().indexOf("," + file.filetempid) >= 0) {
                $("#filesAnnexsTempId").val($("#filesAnnexsTempId").val().replace("," + file.filetempid, ""));
            } else if ($("#filesAnnexsTempId").val().indexOf(file.filetempid) >= 0) {
                $("#filesAnnexsTempId").val($("#filesAnnexsTempId").val().replace(file.filetempid, ""));
            }
            $(document).find(file.previewElement).remove();
        }
    });
</script>



    
