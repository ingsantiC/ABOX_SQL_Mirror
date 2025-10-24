(function ($) {
    var adaptingCommon = adapting.namespace("adapting.common");
    adaptingCommon.listutils = adaptingCommon.listutils || {
        checkUncheckAll: function (divId, flag) {
            if (divId == null || divId == '') divId = "Subcarpetaslistado";
            var obj = $("#" + divId + " :checkbox");
            $.each(obj, function (i, val) {
                val.checked = flag;
            });
        }
    };
} (jQuery));
