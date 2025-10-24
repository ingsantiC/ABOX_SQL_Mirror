(function ($, adapting) {

    var fieldsNS = adapting.namespace("adapting.extensions.fields");
    fieldsNS.SigninContent = fieldsNS.SigninContent || {
        Signin: function (FileId, ContentId, urlAction) {
            var obj = $("input[id='file"+FileId+"']").filter(":visible");
            var $file = obj[0];
            var formData = new FormData();;
            if ($file != null && $file.files.length > 0) {
                formData.append("File", $file.files[0]);
            } else {
                var select = $("select[id='" + FileId + "certificate']").filter(":visible");
                if (select.val() != "") {
                    formData.append("path", select.val());
                } else {
                    return alert("Valor ingresado erroneo");
                }
                
            }
            formData.append("pass", $("input[id='pass" + FileId + "']").filter(":visible").val());
            formData.append("contentId", ContentId);
            formData.append("field_schema", FileId);
            $.ajax({
                url: urlAction,
                type: 'post',
                data: formData,
                dataType: 'json',
                processData: false,
                contentType: false,
                success: function (response) {
                    if (response != null && response.success) {
                        
                        if ($("td[id='tdfield" + FileId + "']").filter(":visible").length) {
                            $("td[id='tdfield" + FileId + "']").filter(":visible").load(AppConfig.baseUrl + "Document/SigninContent/ShowSigninMetadata", { contentId: ContentId, fieldId: FileId });
                        } else {
                            $("tr[id='trfield" + FileId + "']").filter(":visible").find(".tcolumna2").load(AppConfig.baseUrl + "Document/SigninContent/ShowSigninMetadata", { contentId: ContentId, fieldId: FileId });
                        }
                    } else {
                        // DoSomethingElse()
                        alert(response.responseText);
                    }
                },
                error: function (response) {
                    alert("ERROR!!!");
                }
            });
        },
    ValidateSignin: function (idContent, idField) {
        var url = AppConfig.baseUrl + "Document/SigninContent/ValidateSigning";
        $.ajax({
            url: url,
            type: 'post',
            dataType: 'json',
            data: {contentId:idContent,fieldId:idField},
            success: function (data) {
                var result = JSON.parse(data);
                var div = $("div[id='" + idField + "divValidateSign']").filter(":visible");
                div.empty();
                $.each(result, function (i, response) {
                    if (response != null) {
                        switch (response.Entity) {
                            case "contenido":
                                if (response.Success) {
                                    //$("input[id='" + idField + "divValidateSign']").filter(":visible")
                                    div.append("contenido: <img src='" + AppConfig.baseUrl + "Content/Images/approve.png'>  ");
                                } else {
                                    if (response.responseText != "") {
                                        div.append("contenido: <img src='" + AppConfig.baseUrl + "Content/Images/reject.png'> : " + response.responseText + "  ");
                                    } else {
                                        div.append("contenido: <img src='" + AppConfig.baseUrl + "Content/Images/reject.png'>  ");
                                    }
                                }
                                break;
                            case "certificado":
                                if (response.Success) {
                                    div.append("certificado: <img src='" + AppConfig.baseUrl + "Content/Images/approve.png'>  ");
                                } else {
                                    if (response.responseText != "") {
                                        div.append("certificado: <img src='" + AppConfig.baseUrl + "Content/Images/reject.png'>" + ": " + response.responseText + "  ");
                                    } else {
                                        div.append("certificado: <img src='" + AppConfig.baseUrl + "Content/Images/reject.png'>  ");
                                    }
                                }
                                break;
                            case "ambos":
                                    if (response.responseText != "") {
                                        div.append("certificado: <img src='" + AppConfig.baseUrl + "Content/Images/reject.png'>" + ": " + response.responseText + "  ");
                                        div.append("contenido: <img src='" + AppConfig.baseUrl + "Content/Images/reject.png'>" + ": " + response.responseText + "  ");
                                    } else {
                                        div.append("certificado: <img src='" + AppConfig.baseUrl + "Content/Images/reject.png'>  ");
                                        div.append("contenido: <img src='" + AppConfig.baseUrl + "Content/Images/reject.png'>  ");
                                    }
                            break;
                        }
                    }
                });
                
            },  
            error: function (response) {
                alert("ERROR!!!");
            }
        });
    }
    };
}(jQuery, adapting));


