var monthEvents;

function isEventDay(date) {
    for (i = 0; i < monthEvents.length; i++) {
        var initDate = new Date(monthEvents[i].StartDate);
        var endDate = new Date(monthEvents[i].EndDate);
        if ((date >= initDate) && (date <= endDate)) {
            return [true, ''];
        }
    }
    return [false, ''];
}
function showEvent(date) {
    var numevents = 0;
    var strreturn = "";
    for (i = 0; i < monthEvents.length; i++) {
        var initDate = new Date(monthEvents[i].StartDate);
        var endDate = new Date(monthEvents[i].EndDate);
        if ((date >= initDate) && (date <= endDate)) {
            if (numevents == 0) {
                strreturn = "<b>Events info </b>:<br>" + monthEvents[i].Description;
            }
            else {
                strreturn = strreturn + ",<br>" + monthEvents[i].Description;
            }
            numevents++;
        }
    }
    return strreturn;
}
function openEventDay(date) {
    $("#eventDaySelected").val(date);
    var frm = document.getElementById("EventsCalendarForm");
    frm.submit();
}