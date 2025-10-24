/* Inicialización en ingles USA para la extensión 'UI date picker' para jQuery. */
/* Traducido por Vester (xvester@gmail.com). */
jQuery(function($) {
    $.datepicker.regional['en'] = {
        clearText: 'Limpiar', clearStatus: '',
        closeText: 'Cerrar', closeStatus: '',
        prevText: '', prevStatus: '',
        prevBigText: '', prevBigStatus: '',
        nextText: '', nextStatus: '',
        nextBigText: '', nextBigStatus: '',
        currentText: 'Hoy', currentStatus: '',
        monthNames: ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'], // Names of months for drop-down and formatting
        monthNamesShort: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'], // For formatting
        monthStatus: '', yearStatus: '',
        weekHeader: 'Sm', weekStatus: '',
        dayNames: ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'], // For formatting
        dayNamesShort: ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'], // For formatting
        dayNamesMin: ['Su', 'Mo', 'Tu', 'We', 'Th', 'Fr', 'Sa'], // Column headings for days starting at Sunday
        dayStatus: 'DD', dateStatus: 'D, M d',
        dateFormat: 'mm/dd/yy', firstDay: 0,
        initStatus: '', isRTL: false
    };
    $.datepicker.setDefaults($.datepicker.regional['en']);
});