<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.PermissionReportModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
<%= Html.AddScript(
    Url.Content("~/Content/Javascript/jquery-ui-treeview.js"), 
    Url.Content("~/Content/Javascript/ListFunctions.js"), 
    Url.Content("~/Content/Javascript/PopupsPermission.js"))%>

<script type="text/javascript">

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
                Ok: function () { updateUsersPopup(this); }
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
                Ok: function () { updateRolesPopup(this); }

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


function modifyButtons() {
    $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
    $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
}

function openDialogPopupUsers() {
    modifyButtons();
    $('#popupUsers').dialog("open");
}

function loadPopupUsersContent() {
    openPopupDialog(AppConfig.baseUrl + "Core/Users/ShowPopupUsers", "popupUsers", "#hUsers", "hUsers");
}

function updateUsersPopup(dialog) {
    updatePopupDialog("user", dialog, "hUsers");
}

// Fucniones para el popup de roles.

function openDialogPopupRolesPermissions() {
    modifyButtons();
    $('#popupRolesPermissions').dialog("open");
}

function loadPopupRolesPermissionsContent() {
    openPopupDialog('<%=Url.Action("ShowPopupRolesPermissions","Roles",new{area="Network"}) %>', "popupRolesPermissions", "#hRoles", "hRoles");
}
function updateRolesPopup(dialog) {
    updatePopupDialog("role", dialog, "hRoles");
}

function openDialogPopupOrganizations() {
    modifyButtons();
    $('#PopuphOrganizations').dialog("open");
}

function loadPopupOrganizationsContent() {
    openPopupDialog(AppConfig.baseUrl + "Core/Organizations/ShowPopupOrganizations", "PopuphOrganizations", "#hOrganizations", "hOrganizations");
}
function updateOrganizationsPopup(dialog) {
    updatePopupDialog("organization", dialog, "hOrganizations");
}
function openPopupDialog(url, dialog, idContainer) {
    openPopupDialog(url, dialog, idContainer, "");
}

function openPopupDialog(url, dialog, idContainer, labelName) {
    $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
    $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
    $("#" + dialog).load(url + "?singleResult=true&labelName=" + labelName + "&selectedIds=" + $(idContainer).val());
}

function updatePopupDialog(itemName, dialog, dialogId) {
    
    var obj = $("#" + dialogId + "-picker-target-list > .row");
    var ids = "";

    $("span[id*=target-" + itemName + "]").remove();

    $("#picker-target-holder > span").remove();
    
    if (obj.length == 1) {
        var val = obj[0];
        var id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
        ids = id;
        // $("#picker-target-holder").append("<span id='" + val.id + "' class='row' onclick=\"deleteElement(" + id + ",'" + itemName + "', '" + dialogId + "');\">" + val.innerHTML + "</span> ");

        var span = "<span id=\"" + val.id + "\" class=\"row\" onclick=\"deleteElement('" + id + "','" + itemName + "', '" + dialogId + "');\">" + val.innerHTML + "</span>";
        
        $("#picker-target-holder").append(span);        
    }
 
    $("#selectedEntityName").val(itemName);
    $("#selectedEntityId").val(ids);
    
    $("#" + dialogId).val(ids);

    $(dialog).dialog("close");
}
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("Report", ViewContext.RouteData.GetRequiredString("controller"), FormMethod.Post, new { id = "form" }))
        {%>
        <%= Html.Hidden("hOrganizations") %>
        <%= Html.Hidden("hUsers") %>
        <%= Html.Hidden("hRoles") %>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">1.
                <%=Html.Resource("Document, SelectEntity")%></a> </li>
            <li><a href="#tabBasicData" id="a1">2.
                <%=Html.Resource("Document, PermissionsReport")%></a> </li>                
        </ul>
    </div>
    
    <div id="tabBasicData" class="tab-content">    
      <div id="Criteriospermisos">
        Seleccione un usuario o un role o una organización para mostrar el informe de permisos del arbol de carpetas.
      </div>     
    <div id="Cselectorpermisos">
        <div class="columnaselectorpermisos">
            <a href="#" onclick="openDialogPopupRolesPermissions();return false;"><%=Html.Resource("Core, SelectEntityPermissions", Html.Resource("Core, Roles").ToLower())%></a>
        </div>
        <div class="columnaselectorpermisos">
            <a href="#" onclick="openDialogPopupUsers();return false;"><%=Html.Resource("Core, SelectEntityPermissions", Html.Resource("Core, Users").ToLower())%></a>
        </div>
        <div class="columnaselectorpermisos">
            <a href="#" onclick="openDialogPopupOrganizations();return false;"><%=Html.Resource("Core, SelectEntityPermissions", Html.Resource("Core, Organizations").ToLower())%></a>
        </div>    
    </div>
    <b>
        <%= Html.Resource("Core, Selected")%></b>
    <div id="Permisosseleccionados">
        <%=Html.Hidden("selectedEntityName", Model.SelectedEntity)%>
        <%= Html.Hidden("selectedEntityId", Model.SelectedEntity!=null?Model.SelectedEntity.Id.ToString():string.Empty)%>
        <span id="picker-target-title"></span>
        <div style="min-height: 50px; min-width: 100px;" class="picker-target-list" id="picker-target-holder">
        </div>
        <%=Html.ValidationMessage("selectedEntityId")%>
    
    </div>    
            
    <div id="popupUsers" title="Users">
    </div>
    <div id="popupRolesPermissions" title="Roles">
    </div>
    <div id="PopuphOrganizations" title="Organizations">
    </div>
    </div>
          <%=Html.SubmitButton("ContinueButton",Html.Resource("Core, Continue")) %>
        <%=Html.ActionLink(Html.Resource("Core, Cancel"),"Explore","Browser",new{area="Document"},null) %>    

    <%} %>
</asp:Content>
