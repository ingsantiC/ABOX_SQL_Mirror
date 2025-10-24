(function ($) {
    var tabExtensionsNS = adapting.namespace("adapting.america.extensions.tab");
    tabExtensionsNS.massiveLabel = tabExtensionsNS.massiveLabel || {
        actionToExectute: function () { },
        labeledSelected: function (url, firstPosition, elementsAmount) {
            var elements = $('#ListContent').find(":checkbox.item_check:checked");
            this.printElements(url, elements, firstPosition, elementsAmount);
        },
        labelAll: function (url, firstPosition, elementsAmount) {
            var elements = $('#ListContent').find(":checkbox.item_check");
            this.printElements(url, elements, firstPosition, elementsAmount);
        },
        openLabelOptionsPopup: function (okAction, selectedElements, popup) {
            var selectedElements = selectedElements || [];
            this.actionToExectute = okAction;
            if (selectedElements.length > 0) {
                $('#' + popup).dialog('open');
            } else {
                alert('No hay elementos para etiquetar.');
            }
        },
        printElements: function (action, elements, firstPosition, elementsAmount) {
            var arrayResult = new Array();
            firstPosition = firstPosition || 1;
            $.each(elements, function (i, item) {
                arrayResult[i] = item.id;
            });
            if (arrayResult.length > 0) {
                var result = arrayResult.join(",");
                if (action.indexOf("?") != -1) {
                    action += "&firstPosition=" + firstPosition + "&selectedIdsToPrint=" + result;
                } else {
                    action += "?firstPosition=" + firstPosition + "&selectedIdsToPrint=" + result;
                }
                if (elementsAmount) {
                    action += "&elementsAmount=" + elementsAmount;
                }
                window.location.href = action;
            } else {
                alert('No hay elementos para etiquetar.');
            }
        }
    };
} (jQuery));