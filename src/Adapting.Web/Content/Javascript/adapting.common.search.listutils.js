(function ($) {
    var searchCommon = adapting.namespace("adapting.common.search");
    searchCommon.listutils = searchCommon.listutils || {
        exportResultAsListClickEvent: function (mainAreaContainer, completePath) {

            ids = $('.' + mainAreaContainer + ' .item_search_result').map(function (index, element) {
                return element.id;
            }).get().join(',');

            var areaName = $('#entityArea').val();
            if (areaName == null || areaName == "") areaName = "Document";
            var url = completePath + areaName + "/" + $('.' + mainAreaContainer + ' #entityController').val() + "/List?";

            $('body').append('<form id="tempFormHelper" method="post" action="' + url + '">' +
                    '<input id="externalIds" type="hidden" name="externalIds" value="' + ids + '"></input>' +
                    '</form>');

            $('#tempFormHelper').submit();

        }
    };
} (jQuery));