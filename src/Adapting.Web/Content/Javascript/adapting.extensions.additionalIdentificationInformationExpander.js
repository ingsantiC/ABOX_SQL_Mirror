(function ($) {
    var extensions = adapting.namespace("adapting.extensions");
    extensions.additionalIdentificationInformationExpander = extensions.additionalIdentificationInformationExpander ||
    {
        imageDimension: 16,
        imagePlus: function () {
            var imageDimension = extensions.additionalIdentificationInformationExpander.imageDimension;
            return '<img style="margin-bottom: -3px;" id="plusImageExpander" src="'+ AppConfig.baseUrl +'Content/Images/plus.png" width="' + imageDimension + '" height="' + imageDimension + '"/>';
        },
        imageMinus: function () {
            var imageDimension = extensions.additionalIdentificationInformationExpander.imageDimension;
            return '<img style="margin-bottom: -3px;" id="minusImageExpander" src="' + AppConfig.baseUrl + 'Content/Images/minus.png" width="' + imageDimension + '" height="' + imageDimension + '"/>';
        },
        onClickExpander: function (thisT) {
            var currentElement = $(thisT);
            currentElement.fadeOut("slow", function () {

                if (currentElement.find('#plusImageExpander').length) {
                    $("#additionalIdentificationInformationBlock").fadeIn("slow");
                    currentElement.html(extensions.additionalIdentificationInformationExpander.imageMinus);
                } else {
                    $("#additionalIdentificationInformationBlock").fadeOut("slow");
                    currentElement.html(extensions.additionalIdentificationInformationExpander.imagePlus);
                }
            }).fadeIn("slow");
        }
    };
} (jQuery));