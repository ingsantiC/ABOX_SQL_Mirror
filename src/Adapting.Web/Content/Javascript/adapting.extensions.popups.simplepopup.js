(function ($) {
    var popupsExtensions = adapting.namespace("adapting.extensions.popups");
    popupsExtensions.simplepopup = popupsExtensions.simplepopup || {
        onReady: function (labelName, popupProperties) {

            popupProperties = popupProperties || {};
            popupProperties.height = popupProperties.height || 100;
            popupProperties.width = popupProperties.width || 100;
            popupProperties.title = popupProperties.title || "";
            popupProperties.modal = popupProperties.modal || false;
            popupProperties.okFunction = popupProperties.okFunction || function () { };

            popupProperties.okButtonLabel = popupProperties.okButtonLabel || "Ok";
            popupProperties.cancelButtonLabel = popupProperties.cancelButtonLabel || "Cancel";

            var popupButtons = {};
            popupButtons[popupProperties.cancelButtonLabel] = function () { $(this).dialog('close'); };
            popupButtons[popupProperties.okButtonLabel] = function () { popupProperties.okFunction($(this)); $(this).dialog('close'); };

            var dialogProperties = {
                autoOpen: false,
                height: popupProperties.height,
                width: popupProperties.width,
                modal: popupProperties.modal,
                close: function () { $(this).empty(); },
                buttons: popupButtons
            };
            dialogProperties.open = popupProperties.openFunction || function () {
                $(this).load(popupProperties.urlToLoad);
            };

            $('body').append('<div id="' + labelName + '" title="' + popupProperties.title + '"></div>');
            $('#' + labelName).dialog(dialogProperties);
        },
        open: function (labelName) {
            $('#' + labelName).dialog("open");
        }
    };
} (jQuery));