$(document).ready(function() {
    $("[role='masterListValues']").bind("change", CreateChildMasterList);
});

function CreateChildMasterList(e) {
    var masterListId = $(this).attr("masterListId");
    var fieldName = $(this).attr("Name");
    var value = $(this).val();
    var order = $(this).attr("childOrder");
    order++;
    $.ajax({
        url: '/Fields/GetChildMasterListData',
        type: 'post',
        dataType: "json",
        data: 'code=' + value + '&masterListId=' + masterListId + '&fieldName=' + fieldName,
        success: function(data) {
            if (data.length > 0) {
                $("#" + data[0].fieldId + "_" + order).remove();

                $("#td" + data[0].fieldId).append('<select name=' + data[0].fieldId + ' role="masterListValues" childOrder="' + order + '" masterListId="' + data[0].Id + '" id="' + data[0].fieldId + "_" + order + '" ></select>');
                $("#" + data[0].fieldId + "_" + order).append('<option value="">Seleccione un valor...</option>');

                $.each(data[1].elements, function(i, val) {
                    $("#" + data[0].fieldId + "_" + order).append("<option value='" + val.reference + "'>" + val.value + "</option>");
                });

                $("[role='masterListValues']").bind("change", CreateChildMasterList);
            }
            else {
                do {

                    $("#" + fieldName + "_" + order).remove();
                    order++;

                } while ($("#" + fieldName + "_" + order).length > 0)
            }
        }
    });
}

$()