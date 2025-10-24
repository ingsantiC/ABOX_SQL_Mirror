(function ($) {
    var aboxReportType = adapting.namespace("adapting.aboxreport.aboxreporttype");
    aboxReportType.popupmetadataselector = aboxReportType.popupmetadataselector || {

        onReady: function (object) {
            $("#AjaxMetadataGrid").load(object.loadSchemasMetadataUrl, { id: object.id });
        },

        getSchemaFields: function (loadSchemasMetadataUrl, schemaId) {
            $("#AjaxMetadataGrid").load(loadSchemasMetadataUrl, { Id: $('#Id').val(), entityCode: $('#entityCode').val(), SchemaId: schemaId });
        }

    };
} (jQuery));