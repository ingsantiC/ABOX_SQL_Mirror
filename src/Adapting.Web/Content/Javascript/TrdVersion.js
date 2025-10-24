$(document).ready(function () {
    //trdVersionChanges
    var highlight = function (newElem, oldElem) {
        var oldText = oldElem,
            text = '';
        newElem.split('').forEach(function (val, i) {
            if (val != oldText.charAt(i))
                text += "<span class='highlight'>" + val + "</span>";
            else
                text += val;
        });
        return text;
    };

    var diffText = function (text1, text2, diff_delete = false, diff_insert = false, diff_convert_insert_to_delete = false) {
        var dmp = new diff_match_patch();

        var diff = dmp.diff_main(text1, text2);

        dmp.diff_cleanupSemantic(diff);
        dmp.diff_text2(diff);

        return dmp.diff_prettyHtml(diff, diff_delete, diff_insert, diff_convert_insert_to_delete);
    };

    var formatTagHtml = function (value) {
        var text = "";

        if (value.startsWith("<p"))
            text = $(value).text();

        //if (text1.length >= 1) {

        //}
    };

    $("#trdVersionChanges").click(function () {

        event.preventDefault();

        let name = this.firstChild.innerText;

        var versionId = $(this).attr("versionId");

        var tag = $("<div></div>");

        var uri = AppConfig.baseUrl + 'TrdVersion/TrdVersions/GetChanges';

        $.ajax({
            url: uri,
            type: "post",
            dataType: "json",
            data: {
                id: versionId
            },
            success: function (data) {

                if (data !== null && data.length >= 1) {
                    console.log(data);
                }
            },
            error: function (error) {
                console.log(error);
            }
        });

    });

});