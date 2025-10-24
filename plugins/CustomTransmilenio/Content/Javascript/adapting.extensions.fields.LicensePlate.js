(function ($, adapting) {

    var fieldsNS = adapting.namespace("adapting.extensions.fields");
    fieldsNS.LicensePlate = fieldsNS.LicensePlate || {
        updateLicensePlateValue: function (nameField) {
            var value1 = $("#value_1_" + nameField).val().replace("-", "").toUpperCase();
            var value2 = $("#value_2_" + nameField).val().replace("-", "").toUpperCase();
            $("#value_1_" + nameField).val(value1);
            $("#value_2_" + nameField).val(value2);
            if (value1.length == 0 || value2.length == 0) {
                $("#field" + nameField).val("");
            } else {
                $("#field" + nameField).val(value1 + '-' + value2);
            }
        },
        documentReady: function (nameField, regex_1, regex_2) {
            if ($("#field" + nameField).hasClass("input-validation-error")) {
                $("#value_1_" + nameField).addClass("input-validation-error");
                $("#value_2_" + nameField).addClass("input-validation-error");
            }

            $("#value_1_" + nameField).keypress(function (e) {
                if (!RegExp(regex_1.replace(/[^{]*,[^}\w]*/, "1,")).test(this.value + String(e.key).toUpperCase())) {
                    return false;
                }                
            });

            $("#value_2_" + nameField).keypress(function (e) {
                if (!RegExp(regex_2.replace(/[^{]*,[^}\w]*/, "1,")).test(this.value + String(e.key).toUpperCase())) {
                    return false;
                }
            });
        }        
    };
    
}(jQuery, adapting));