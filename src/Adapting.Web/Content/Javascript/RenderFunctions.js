function SendForm() {
    var url = AppConfig.baseUrl + "Core/Forms/IsValidModel";
    var urlOK = AppConfig.baseUrl + "Core/Forms/InvalidModel";

    

    $.ajax({
        url: url,
        type: 'post',
        data: $("#form").find(":input").serializeArray(),
        success: function (data) {

            if (data) {
                $("#form").submit();
            } else {
                $("#renderForm").load(urlOK + " #renderForm", $("#form").serializeArray(), function () {

                    formscriptsScripts();
                });
            }
        }
    });
}



