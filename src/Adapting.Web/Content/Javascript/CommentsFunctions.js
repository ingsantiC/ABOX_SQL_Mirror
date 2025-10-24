function AddComment(e) {

    if ($("#commentText").val() == "") {
        alert("No has introducido ningún texto");
        return;
    }
    $(e.target).attr('disabled', true);
    $("#ajaxLoader").show();
    $.ajax({
        type: "POST",
        url: AppConfig.baseUrl + "Core/Comments/AddComment/" + $("#commentContentId").val(),
        data: "commentText=" + $("#commentText").val() + "&IdAnnex=" + $("#IdAnnex").val(),
        dataType: "html",
        completed: $("#ajaxLoader").hide(),
        success: function (result) {
            var domObj = $(decodeHTML(result)); // create element from result html                 
            $(".presentationComments").append(domObj); // append to end of comment list 
            $(e.target).removeAttr('disabled');
            deleteAnnex();
            $("#commentText").val("");
            $("#IdAnnex").val("");
            try {
                var text = $("#atabComments").text().split('(')[0];
                $("#atabComments").text(text + "(" + (parseInt($("#atabComments").text().split("(")[1].split(")")[0], 10) + 1) + ")");
            } catch (e) {
            }
        },
        error: function (error) {
            alert("Disculpe, ha ocurrido un error interno");
            $(e.target).removeAttr('disabled');
        }
    });

    
}

function decodeHTML(string){
	var response = string.replace(/&amp;/g, '&');
	var elem = document.createElement('textarea');
	elem.innerHTML = response;
	var decoded = elem.value;
	return decoded;
}

function showComment(spanExpand) {
	$(spanExpand).parent().siblings("span.Comment").children("p").toggleClass("showComment").toggleClass("reduceText");
}

function showFileName(fileName) {
    $(fileName).parent().children("div").toggleClass("showFullName").toggleClass("reduceFileName");
}

function DeleteComment(commentId) {
    
    if (commentId != null) {

        $("#ajaxLoader").show();

        $.ajax({
            type: "POST",
            url: AppConfig.baseUrl + "Core/Comments/DeleteComment/",
            data: "commentId=" + commentId,
            dataType: "json",
            completed: $("#ajaxLoader").hide(),
            success: function (result) {
                if (result.success) {
                    if(result.text != "") {
                        $("#comment_" + commentId + " .Comment").html(result.text);
                    } else {
                        $("#comment_" + commentId).remove();
                    }
                }
            },
            error: function (error) {
                alert("Disculpe, ha ocurrido un error interno");
            }
        });
    }
}

function deleteAnnex(e) {
    var selectedsdiv = $("#post_comment").find(".row");
    $("#Popupseleccionados").css({ 'display': 'none' });
    selectedsdiv.remove(); 
}