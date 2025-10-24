function SubmitFormWithSwfUpload(Url, elem, messageType, messageText) {
    return SubmitFormWithSwfUploadWithName(Url, elem, messageType, messageText, "form");
}

function SubmitFormWithSwfUploadWithName(Url, elem, messageType, messageText, formulario) {
    var message = '<div style="display: block;" id="message" class="' + messageType + '" Cmessage">' + messageText + '</div>';
    $("#actionToRedirect").val(Url);
    var isUploading = $("#uploading").val();

    if (isUploading == "true") {

        $("#message").remove();
        $("#Cencabezadocontenido").append(message);

        $("#submited").val(false);

        return false;
    }
    else { $("#submited").val(true); }
    $("#"+formulario).submit();
    return false;

}

function LoadSwfUpload(url, selectFileText) {
     var swfu = new SWFUpload({
	        // Backend Settings
	            upload_url: url,
	            post_params: {
	                "ASPSESSID": "<%=Session.SessionID %>"
	            },

	            // File Upload Settings
	            file_size_limit: "102400",	// 100MB
	            file_types: "*.*",
	            file_types_description: "All Files",
	            file_queue_limit: "0",
	            file_upload_limit: "0",    // Zero means unlimited

	            // Event Handler Settings - these functions as defined in Handlers.js
	            //  The handlers are not part of SWFUpload but are part of my website and control how
	            //  my website reacts to the SWFUpload events.
	            file_queue_error_handler: fileQueueError,
	            file_dialog_complete_handler: fileDialogComplete,
	            upload_progress_handler: uploadProgress,
	            upload_error_handler: uploadError,
	            upload_success_handler: uploadSuccess,
	            upload_complete_handler: uploadComplete,
	            upload_start_handler: uploadStart,

	            // Button settings
	            button_image_url: AppConfig.baseUrl + "Content/swfupload/images/SmallSpyGlassWithTransperancy_17x18.png",
	            button_placeholder_id: "spanButtonPlaceholder",
	            button_width: 180,
	            button_height: 18,
	            button_text: '<span class="button">' + selectFileText + '</span></span>',
	            button_text_style: '.button { font-family: Helvetica, Arial, sans-serif; font-size: 12pt; } .buttonSmall { font-size: 10pt; }',
	            button_text_top_padding: 0,
	            button_text_left_padding: 18,
	            button_window_mode: SWFUpload.WINDOW_MODE.TRANSPARENT,
	            button_cursor: SWFUpload.CURSOR.HAND, 

	            // Flash Settings
	            flash_url: AppConfig.baseUrl + "Content/swfupload/swfupload/swfupload.swf", // Relative to this file

	            custom_settings: {
	                upload_target: "divFileProgressContainer"
	            },

	            // Debug Settings
	            debug: false
	        });
}
