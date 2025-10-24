// TODO :: Generalizar a DropDownCascade
$(document).ready(function() {
    var module = $("#moduleFilter").val();
    if (module != "") {
        FillDropDownEntities();
    }

    $("#moduleFilter").change(function() {
        $("#entitySelected").val("");
        module = $("#moduleFilter").val();
        FillDropDownEntities();
    });

    function FillDropDownEntities() {
        $.ajax({
            url: entitiesURL,
            type: 'post',
            dataType: "json",
            data: 'moduleFilter=' + module,
            success: function(data) {
                $("#entityFilter >option").remove();
                $('#entityFilter').append($('<option></option').val("").html("Todas"));
                var myOptions = data.toString().split(',');
                $.each(myOptions, function(i, text) {
                    if (text == $("#entitySelected").val()) {
                        $('#entityFilter').append(
                    $('<option selected="selected"></option').val(text.toString().split(':')[0]).html(text.toString().split(':')[1]));
                    } else {
                        $('#entityFilter').append(
                    $('<option></option').val(text.toString().split(':')[0]).html(text.toString().split(':')[1]));
                    }
                });
            }
        });
    }

});