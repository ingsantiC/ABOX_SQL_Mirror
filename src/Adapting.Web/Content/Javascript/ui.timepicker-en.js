/* English translation for the jQuery Timepicker Addon */
(function ($) {
    $.datetimepicker.regional['en'] = {
        timeOnlyTitle: 'Elegir una hora',
        monthNames: ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'], // Names of months for drop-down and formatting
        timeText: 'Hora',
        hourText: 'Horas',
        minuteText: 'Minutos',
        secondText: 'Segundos',
        millisecText: 'Milisegundos',
        timezoneText: 'Huso horario',
        currentText: 'Ahora',
        closeText: 'Cerrar',
        timeFormat: 'hh:mm',
        amNames: ['a.m.', 'AM', 'A'],
        pmNames: ['p.m.', 'PM', 'P'],
        ampm: false
    };
    $.timepicker.setDefaults($.timepicker.regional['en']);
})(jQuery);