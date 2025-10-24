$(document).ready(function () {

    $("#popupUsers").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupUsersContent,
        autoOpen: false,
        height: 666,
        width: 913,
        buttons: {
            Cancel: function () { $(this).dialog('close'); },
            Ok: function () { updateUsersPopup(this, "hUsers"); }

        }
    });

    $("#popupRoles").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupRolesContent,
        autoOpen: false,
        height: 400,
        width: 300,
        buttons: {
            Cancel: function () { $(this).dialog('close'); },
            Ok: function () { updateRolesPopup(this); }

        }
    });

    $("#popupRolesPermissions").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupRolesPermissionsContent,
        autoOpen: false,
        height: 666,
        width: 913,
        buttons: {
            Cancel: function () { $(this).dialog('close'); },
            Ok: function () { updateRolesPopup(this, $("#labelName").val()); }

        }
    });

    $("#PopuphOrganizations").dialog({
        bgiframe: true,
        modal: true,
        open: loadPopupOrganizationsContent,
        autoOpen: false,
        height: 666,
        width: 913,
        buttons: {
            Cancel: function () { $(this).dialog('close'); },
            Ok: function () { updateOrganizationsPopup(this); }

        }
    });
});

// Funciones para el popup de usuarios

function openDialogPopupUsers() {

    $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
    $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    $('#popupUsers').dialog("open");
}

function loadPopupUsersContent() {
    openPopupDialog(AppConfig.baseUrl + "Core/Users/ShowPopupUsers", "popupUsers", "#hUsers", "#hUsers");
}

function updateUsersPopup(dialog) {
    updatePopupDialog("user", dialog, "hUsers");
}

function updateUsersPopup(dialog, labelName) {
    updatePopupDialog(labelName, dialog, "hUsers");
}

// Fucniones para el popup de roles.

function openDialogPopupRoles() {
    $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
    $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    $('#popupRoles').dialog("open");
}

function loadPopupRolesContent() {
    openPopupDialog(AppConfig.baseUrl + "Core/Roles/ShowPopupRoles", "popupRoles", "#hRoles");
}

function updateRolesPopup(dialog) {
    updatePopupDialog("role", dialog, "hRoles");
}

function updateRolesPopup(dialog, labelName) {
    updatePopupDialog(labelName, dialog, "hRoles");
}

// Fucniones para el popup de roles para asignación de permisos.

function openDialogPopupRolesPermissions() {
    $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
    $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    $('#popupRolesPermissions').dialog("open");
}

function loadPopupRolesPermissionsContent() {
    openPopupDialog(AppConfig.baseUrl + "Core/Roles/ShowPopupRolesPermissions", "popupRolesPermissions", "#hRoles", "hRoles");
}

// Funciones para el popup de organizaciones

function openDialogPopupOrganizations() {
    $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
    $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    $('#PopuphOrganizations').dialog("open");
}

function loadPopupOrganizationsContent() {
    openPopupDialog(AppConfig.baseUrl + "Core/Organizations/ShowPopupOrganizations", "PopuphOrganizations", "#hOrganizations", "hOrganizations");
}

function updateOrganizationsPopup(dialog) {
    updatePopupDialog("hOrganizations", dialog, "hOrganizations");
}

function openPopupDialog(url, dialog, idContainer) {
    openPopupDialog(url, dialog, idContainer, "");
}

function openPopupDialog(url, dialog, idContainer, labelName) {
    $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
    $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    $("#" + dialog).load(url + "?selectedIds=" + $(idContainer).val() + "&labelName=" + labelName);
}

function updatePopupDialog(itemName, dialog, dialogId) {
 
    var obj = $("#" + dialogId + "-picker-target-list > .row");
    var ids = "";

    $("span[id*=target-" + itemName + "]").remove();

    jQuery.each(obj, function (i, val) {

        var id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);

        if ($("#picker-target-holder").find("#" + val.id).length == 0) {

            var imageName;
            switch (dialogId) {
                case 'hRoles':
                    imageName = "roles_16x16.png";
                    break;
                case 'hOrganizations':
                    imageName = "organizations_16x16.png";
                    break;
                default:
                    imageName = "user.png";
            }

            var icon = "<img src='" + AppConfig.baseUrl + "Content/Images/" + imageName + "' alt='" + itemName + "' />";

            $("#picker-target-holder").append("<span id='" + val.id + "' class='row' onclick=\"deleteElement('" + id + "','" + itemName + "', '" + dialogId + "');\">" + icon + " " + val.innerHTML + "</span> ");
        }

        ids += id + ",";
    });

    $("#" + dialogId).val(ids);

    $(dialog).dialog("close");
}

function deleteElement(id, itemName, container) {

    var elems = $("#" + container).val();
    var velems = elems.split(",");

    var ids = "";
    jQuery.each(velems, function (i, val) {
        if (val != id) {
            ids += val + ",";
        }
    });

    $("#" + container).val(ids);

    $("#target-" + itemName + "_" + id).remove();
}
