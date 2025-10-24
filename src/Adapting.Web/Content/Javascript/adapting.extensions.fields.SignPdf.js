function openDialogPopup_SignPdfField(popup, mainFieldName, loadFunction, label, title, idField, idDocument, isSigned = false, hasDigitalSignature = false) {
	var stateSign = GetStateSign(idDocument);

	if (!stateSign) {
		if (!isSigned && !hasDigitalSignature)
		{
			createPopup_SignPdfField(popup, mainFieldName, loadFunction, label, title, idField, idDocument);

			$("#" + popup + mainFieldName).dialog("open");
		}
		else if (!hasDigitalSignature)
		{
			createPopup_SignPdfField_custom(popup, mainFieldName, loadFunction, label, title, idField, idDocument);

			$("#" + popup + mainFieldName).dialog("open");
		}

		if (hasDigitalSignature) {
			createPopup_SignPdfFieldDigitalSignature(popup, mainFieldName, loadFunction, label, title, idField, idDocument);

			$("#" + popup + mainFieldName).dialog("open");
        }
	}
	else {
		alert("Este documento esta siendo utilizado.");
    }
}

function createPopup_SignPdfField(popup, mainFieldName, path, label, title, idField, idDocument) {
	setTimeout(function () {		
		alert("Han pasado 3 minutos el proceso de firma será cancelado")
		$("#" + popup + mainFieldName).dialog('close');
		window.location.reload();
		RemoveStateSign(idDocument);
	}, 180000);
	var popupName = popup + mainFieldName;

	$('#mainContainer' + mainFieldName).append('<div id="' + popupName + '" title="' + title + '"></div>');

	$("#" + popup + mainFieldName).dialog({
		resizable:false,
		bgiframe: true,
		modal: true,
		open: function () { openPopupDialog_SignPdfField(path, popup + mainFieldName, idField, idDocument); },
		autoOpen: false,
		height: 1050,
		width: 1200,
		close: function () {$('#mainContainer' + mainFieldName+' #Cselectorpermisos').hide();  deletePopup_SignPdfField(this, idDocument); },
		buttons: {
			Cancel: function () { RemoveStateSign(idDocument); $(this).dialog('close');   window.location.reload();  },
			Ok: function () {
				
				if (!$("#sign").val().toLowerCase().includes("mecánica")) {
					if ($(".passwordsign").val() == "") {
						$("#passwordsignDiv").show();

					} else {
						var pswrd = $(".passwordsign").val();
						if (pswrd != null && pswrd != "" && pswrd.trim().length > 0) {
							$("#pswrd").val(pswrd)
							signPdf();
							RemoveStateSign(idDocument);
							$(this).dialog('close');
							
						} else {
							alert("Debe introducir una contraseña para la firma");
						}
					}
				} else {
					signPdf();
					RemoveStateSign(idDocument);
					$(this).dialog('close');
				}
				

				
				
			},
			"Reject": function () {
				
				if (confirm("¿Está seguro de rechazar la acción que acaba de ejecutar sobre el documento?")) {
					SignatureRejected(idDocument, idField);
					$(this).dialog('close');
				} 
				
			}
		}
	});
}

function createPopup_SignPdfField_custom(popup, mainFieldName, path, label, title, idField, idDocument) {
	var popupName = popup + mainFieldName;

	$('#mainContainer' + mainFieldName).append('<div id="' + popupName + '" title="' + title + '"></div>');

	$("#" + popup + mainFieldName).dialog({
		resizable:false,
		bgiframe: true,
		modal: true,
		open: function () { openPopupDialog_SignPdfField(path, popup + mainFieldName, idField, idDocument, true); },
		autoOpen: false,
		height: 1050,
		width: 1200,
		close: function () {$('#mainContainer' + mainFieldName+' #Cselectorpermisos').hide(); deletePopup_SignPdfField(this, idDocument);  window.location.reload();},
		buttons: {
			Cancel: function () { $(this).dialog('close'); },
			Ok: function () {
				signPdf();
				RemoveStateSign(idDocument);
				$(this).dialog('close');
			//	setTimeout(function(){window.location.reload();},100); 
			}
		}
	});
}

function createPopup_SignPdfFieldDigitalSignature(popup, mainFieldName, path, label, title, idField, idDocument) {
	var popupName = popup + mainFieldName;

	$('#mainContainer' + mainFieldName).append('<div id="' + popupName + '" title="' + title + '"></div>');

	$("#" + popup + mainFieldName).dialog({
		resizable:false,
		bgiframe: true,
		modal: true,
		open: function () { openPopupDialog_SignPdfField(path, popup + mainFieldName, idField, idDocument, false, true); },
		autoOpen: false,
		height: 1050,
		width: 1200,
		close: function () {$('#mainContainer' + mainFieldName+' #Cselectorpermisos').hide(); deletePopup_SignPdfField(this, idDocument); },
		buttons: {
			Cancel: function () { $(this).dialog('close'); },
			Ok: function () {
				$.ajax({
					type: "POST",
					url: urlSaveSignatureValueInMetadata,
					data: { idDocument: idDocument, idField: idField },
				})
				.done(function (response) {   });

				RemoveStateSign(idDocument);
				$(this).dialog('close');
				
			},
			"Reject": function () {
				SignatureRejected(idDocument, idField);
				$(this).dialog('close');
				
			}
		}
	});
}

function openPopupDialog_SignPdfField(url, dialog, idField, idDocument, isSigned = false, hasDigitalSignature = false) {
	
	$('.ui-dialog-buttonpane button:contains(Ok)').html(signatureButtonPopup);
	
	$(".ui-icon-closethick").parent().hide()
	if (!isSigned) {
		$('.ui-dialog-buttonpane button:contains(Reject)').attr('style', 'float: left;');
		$('.ui-dialog-buttonpane button:contains(Reject)').html(rejectButtonPopup);
	}

	$('.ui-dialog-buttonpane button:contains(Cancel)').html(cancelSignatureButtonPopup);
	if (!hasDigitalSignature) {
		$("#" + dialog)
			.load(url + "?&idField=" + idField + "&idDocument=" + idDocument,
				function () {
					//updatePopupSelectedItems_AboxSignPdfField(dialog, label, mainFieldName, filterElementRefId, filterId)
				});
	}
	else {
		$("#" + dialog).html("<div style='display:flex; justify-content:center; align-items: center; height:100%;'><h2>" + messageAlert +"</h2></div>");
    }
}

function deletePopup_SignPdfField(popup, idDocument) {
	$(popup).dialog("destroy");
	$(popup).remove();
	RemoveStateSign(idDocument);
}

function GetStateSign(idDocument) {
	let result = false;
	$.ajax({
		type: "POST",
		url: urlGetState,
		async: false,
		data: { id: idDocument }
	})
	.done(function (data) {
		result = data.result;
	});

	return result;
}

function RemoveStateSign(idDocument) {
	$.ajax({
		type: "POST",
		url: urlRemoveState,
		data: { id: idDocument }
	})
	.done(function (data) {});
}

function SignatureRejected(idDocument, idField) {
	$.ajax({
		type: "POST",
		url: urlSignatureRejected,
		data: { idDocument: idDocument, idField: idField }
	})
		.done(function (data) {
 setTimeout(function () { window.location.reload(); }, 100);
		});
}

function deleteDataSignature(idSpan,idDocument, idField, username) {
	
	$.ajax({
		type: "POST",
		url: urlSignPdfRemoveUserSigner,
		async: false,
		data: { idDocument, idField, username }
	})
	.done(function (data) {
		if (data.result) {
			$("span[id='" + idSpan + "']").remove();
			setTimeout(function () { window.location.reload(); }, 100);
		} else {
			alert(data.message);
		}
	});
}

$(document).ready(function () {
	
	$("span[signpdfbody]").tooltipster({
		contentAsHTML: true,
		interactive: true,
		theme: "my-custom-theme",
		content: 'Loading...',
		functionBefore: function (instance, helper) {

			var element = $(this);
			
			var signpdfbody = element[0].attributes['signpdfbody'].value;
			
			var arraySignBdy = signpdfbody.split(',');
			var idDocument = null;
			var idField = null;
			var username = null;
			var result = null;

			helper();
			
			if (arraySignBdy.length === 3) {
				idDocument = arraySignBdy[0];
				idField = arraySignBdy[1];
				username = arraySignBdy[2];
            }

	
			$.ajax({
				type: "POST",
				url: urlSignPdfTooltip,
				async: false,
				data: { idDocument, idField, username }
			})
			.done(function (data) {
				if (data.result) {

					result = data.resultHTML;
				} else {
					result = "";
                }
			});

			instance.tooltipster('content', result).data('ajax', 'cached');
			
        }
    })
});