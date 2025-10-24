function ChangeForm(type) {
    if ($('#textMinMax') != null) $('#textMinMax').hide();
    if ($('#memoMinMax') != null) $('#memoMinMax').hide();
    if ($('#intMinMax') != null) $('#intMinMax').hide();
    if ($('#decimalMinMax') != null) $('#decimalMinMax').hide();
    if ($('#dateMinMax') != null) $('#dateMinMax').hide();

    if ($('#textDefaultValueSpan') != null) $('#textDefaultValueSpan').hide();
    if ($('#memoDefaultValueSpan') != null) $('#memoDefaultValueSpan').hide();
    if ($('#intDefaultValueSpan') != null) $('#intDefaultValueSpan').hide();
    if ($('#decimalDefaultValueSpan') != null) $('#decimalDefaultValueSpan').hide();
    if ($('#booleanDefaultValueSpan') != null) $('#booleanDefaultValueSpan').hide();
    if ($('#listDefaultValueSpan') != null) $('#listDefaultValueSpan').hide();
    if ($('#dateDefaultValueSpan') != null) $('#dateDefaultValueSpan').hide();
    if ($('#emailDefaultValueSpan') != null) $('#emailDefaultValueSpan').hide();
    if ($('#imageDefaultValueSpan') != null) $('#imageDefaultValueSpan').hide();
    if ($('#linkDefaultValueSpan') != null) $('#linkDefaultValueSpan').hide();
    if ($('#fileDefaultValueSpan') != null) $('#fileDefaultValueSpan').hide();
    if ($('#masterListDefaultValue') != null) $('#masterListDefaultValue').show();
    
    $("#" + type + "MinMax").toggle();

    if (type != "file" && type != "image" && type != "") {
        $('#trDefaultValue').show();
        $("#" + type + "DefaultValueSpan").toggle();
    }

    if (type == "list") {
        $("#divListElements").show();
    }
    else {
        $("#divListElements").hide();
    }

    if (type == "masterList") {
        $('#masterListTR').show();
    }
    else {
        $('#masterListTR').hide();
    }
}


