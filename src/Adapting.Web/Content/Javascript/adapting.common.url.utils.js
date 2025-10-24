(function ($) {
    var urlN = adapting.namespace("adapting.common.url");
    urlN.utils = urlN.utils || {
        getNextQuerySeparatorByUrl: function (url) {
            var operatorval = "?";

            if (url.indexOf("?") != -1) {

                operatorval = "&";
            }
            return operatorval;
        }
    };
} (jQuery));