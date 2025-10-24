(function ($) {
    var aboxReportType = adapting.namespace("adapting.aboxreport.aboxreporttype");
    aboxReportType.edit = aboxReportType.edit || {

        validate: function () {
            
            if ($("#code").val() == "") {
                $("#errorCodeMessagge").text("Digite el código");
                $("#errorCodeMessagge").show();
            }

            /*if (aboxReportsService.GetAboxReportTypeByCodeExceptActual(Item.Code, Id) != null) {
            controller.ModelState.AddModelError("code", controller.S("SameCode", "AboxReport"));
            }*/

            if ($("#name").val() == "") {
                $("#errorNameMessagge").text("Digite el nombre");
                $("#errorNameMessagge").show();
            }

            if ($("#entity").val() == "") {
                $("#errorEntityMessagge").text("Digite el nombre");
                $("#errorEntityMessagge").show();
            }

            //$("#AjaxMetadataGrid").load(loadSchemasMetadataUrl, { Id: $('#Id').val(), entityCode: $('#entityCode').val(), SchemaId: schemaId });
        }

    };
} (jQuery));