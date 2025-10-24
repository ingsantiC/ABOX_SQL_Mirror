(function ($) {
    var adaptingExtensions = adapting.namespace("adapting.extensions");
    adaptingExtensions.numberbox = adaptingExtensions.numberbox ||
    {
        onPageReady: function (numberboxid) {
            $('#' + numberboxid + "_error").hide();
            $('#' + numberboxid).keyup(this.onKeyUpInput);
            adaptingExtensions.numberbox.initialAction();
        },
        onKeyUpInput: function (event) {
            var success = true;
            if ($(this).val() != "") {
                var value = $(this).val().replace(/^\s\s*/, '').replace(/\s\s*$/, '');
                var intRegex = /^-?\d+$/;
                if (!intRegex.test(value)) {
                    success = false;
                }
            } else {
                success = false;
            }
            if (success) {                
                $(this).removeClass('input-validation-error');                
                $(this).qtip('api').destroy(true);
                $('.qtip:visible').remove();
            } else {
                $(this).addClass('input-validation-error');
                $(this).qtip({ content: $('#' + $(this).attr('id') + "_error").html(), style: { name: 'red'} });
            }
        },
        initialAction: function () { }
    };
} (jQuery));