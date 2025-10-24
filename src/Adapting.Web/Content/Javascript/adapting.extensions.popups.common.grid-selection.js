(function ($) {

    var popupsCommon = adapting.namespace("adapting.extensions.popups.common");

    popupsCommon["grid-selection"] = popupsCommon["grid-selection"] || {

        checkElement: function (mainContainerId, element) {

            var mainPopup = $("#" + mainContainerId),
                selectedElementContainer = mainPopup.find(".picker-target-list"),
                selectedElement = $(element),
                existentElement = selectedElement.find("#target-" + selectedElement.attr('id'));
            console.log(selectedElement);
            if (selectedElement.is(':checked')) {

                if (existentElement.length == 0) {
                    selectedElementContainer.append('<span class="row" id="target-' + selectedElement.attr('id') + '" >' + selectedElement.val() + ' </span> ');
                }
            }
            else {
                existentElement.remove();
            }
        }

    };

} (jQuery));