(function ($) {
    var aboxReport = adapting.namespace("adapting.aboxreport.aboxreport");
    aboxReport.edit = aboxReport.edit || {

        populateAboxReportTypes: function (url) {

            $.ajax({

                type: "POST",
                url: url,
                data: "{entityCode: '" + $('#entity').val() + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (response) {

                    $("#aboxreporttype>option").remove();
                    $('#aboxreporttype').append('<option value=""> -- Tipos de informes --</option>');

                    for (var i = 0; i < response.length; i++) {
                        var val = response[i].key;
                        var text = response[i].value;
                        $('#aboxreporttype').append('<option value="' + val + '">' + text + '</option>');
                    }
                }
            });
        },

        populateSearchs: function (url) {

            $.ajax({

                type: "POST",
                url: url,
                data: "{entityCode: '" + $('#entity').val() + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (response) {

                    $("#savedsearch>option").remove();
                    $('#savedsearch').append('<option value=""> -- Busquedas --</option>');

                    for (var i = 0; i < response.length; i++) {
                        var val = response[i].key;
                        var text = response[i].value;
                        $('#savedsearch').append('<option value="' + val + '">' + text + '</option>');
                    }
                }
            });

        },

        populateFields: function (url) {

            $.ajax({

                type: "POST",
                url: url,
                data: "{aboxReportTypeId: '" + $('#aboxreporttype').val() + "' }",
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (response) {

                    $("#groupby>option").remove();
                    $('#groupby').append('<option value=""> -- Seleccione --</option>');

                    $("#order1>option").remove();
                    $('#order1').append('<option value=""> -- Seleccione --</option>');                    

                    $("#order2>option").remove();
                    $('#order2').append('<option value=""> -- Seleccione --</option>');

                    $("#order3>option").remove();
                    $('#order3').append('<option value=""> -- Seleccione --</option>');

                    $("#order1sorttype option[value='']").attr("selected",true);
                    $("#order2sorttype option[value='']").attr("selected",true);
                    $("#order3sorttype option[value='']").attr("selected",true);                    

                    for (var i = 0; i < response.length; i++) {
                        var val = response[i].key;
                        var text = response[i].value;
                        $('#groupby').append('<option value="' + val + '">' + text + '</option>');
                    }

                    for (var i = 0; i < response.length; i++) {
                        var val = response[i].key;
                        var text = response[i].value;
                        $('#order1').append('<option value="' + val + '">' + text + '</option>');
                    }

                    for (var i = 0; i < response.length; i++) {
                        var val = response[i].key;
                        var text = response[i].value;
                        $('#order2').append('<option value="' + val + '">' + text + '</option>');
                    }

                    for (var i = 0; i < response.length; i++) {
                        var val = response[i].key;
                        var text = response[i].value;
                        $('#order3').append('<option value="' + val + '">' + text + '</option>');
                    }
                }
            });
        },

    };
} (jQuery));