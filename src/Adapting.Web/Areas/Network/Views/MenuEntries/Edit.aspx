<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Portal.MenuEntryViewModel>" %>

<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="Adapting.Core.Portal" %>
<%@ Import Namespace="Adapting.Core.Web.Metadata" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Controllers" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%=Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js", "ListFunctions.js", "MicrosoftAjax.js" }).Join().Compress().Render()%>
    <script type="text/javascript">
        $(document).ready(function () {

            $("#controllerName").change(function () {
                document.getElementById("actionSelected").value = "";
                LoadActions();
            });

            if ($("#controllerName").val() != "") {
                LoadActions();
            }

            $("#popupRolesPermissions").dialog({
                bgiframe: true,
                modal: true,
                open: LoadPopupSelectRoles,
                autoOpen: false,
                height: 400,
                width: 300,
                buttons: {
                    Ok: function () { ClosePopupSelectRoles(); },
                    Cancel: function () { $(this).dialog('close'); }
                }

            });

            var mainFieldName = "hRoles",
                rolesAtTheContentCreationTimeKeyword = '<%=RoleLinkField.RolesAtTheContentCreationTimeKeyword %>',
            RolesAtTheContentCreationTimeValue = $('#RoleLinkDefaultValue'),
            checkSetRolesAtTheContentCreationTime = RolesAtTheContentCreationTimeValue.val() == '<%=RoleLinkField.RolesAtTheContentCreationTimeKeyword %>';

            var dato = $('#RoleLinkDefaultValue').val();
            $('[name^="save"][name$="Button"]').mouseenter(function () {
                if (RolesAtTheContentCreationTimeValue.val() != rolesAtTheContentCreationTimeKeyword) {
                    createValueToSave_RoleLinkField(mainFieldName, 'RoleLinkDefaultValue');
                }
            });

        });


        function LoadActions() {
            var controllerName = $("#controllerName").val();
            $.ajax({
                url: '<%= Url.Action("GetActions","MenuEntries", new {area="Network"}) %>',
                type: 'post',
                dataType: "json",
                data: 'controllerName=' + controllerName,
                success: function (data) {

                    $("#actionName >option").remove();
                    $('#actionName').append($('<option></option').val("").html("Ninguna"));

                    $.each(data, function (val, item) {

                        if (item.Key == $("#actionSelected").val()) {
                            $('#actionName').append(
                        $('<option selected="selected"></option').val(controllerName + "." + item.Key).html(item.Value)
                            );
                        } else {
                            $('#actionName').append(
                        $('<option></option').val(controllerName + "." + item.Key).html(item.Value)
                            );
                        }

                    });
                }
            });
        }

        // Muestra en texto los parámetros que se tienen que pasar para formar el link correctamente
        function ShowRequiredParameters() {
            var action = $("#actionName").val();
            var controllerName = action.split('.')[0];
            var actionName = action.split('.')[1];
            $.post('<%= Url.Action("GetRequiredParameters","MenuEntries") %>', { 'controllerName': controllerName, 'actionName': actionName }, function (data) {
                $("#requiredParameters").text("");
                if (data.toString() != "") {
                    $("#requiredParameters").append("Parámetros: " + data.toString());
                }
            });
        }


        function openDialogPopupSelectRoles() {

            $('#popupRolesPermissions').dialog("open");
        }

        function LoadPopupSelectRoles() {

            $("#popupRolesPermissions").load(AppConfig.baseUrl + "Dialogs/ShowPopupRolesPermissions?selectedIds=" + $("#hRoles").val());
        }

        function ClosePopupSelectRoles() {
            var obj = $("#role-picker-target-list > .row");
            var ids = "";
            var roles = "";
            $("#rolesName").remove();

            jQuery.each(obj, function (i, val) {
                var id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                roles = roles + ", " + val.innerHTML;
                ids += id + ",";
            });



            $("#popupRolesPermissions").dialog("close");

            $("#rolesName").append(roles);
        }

        <%=Html.DrawCommonScript() %>

    </script>
    <%      
        using (Html.BeginForm(Model.FormAction, ViewContext.RouteData.GetRequiredString("controller"), FormMethod.Post, new { id = "form", name = "form" }))
        {
    %>
    <%=Html.Hidden("menuId", Model.CurrentMenu == null ? "" : Model.CurrentMenu.Id.ToString())%>
    <%=Html.Hidden("parentId", Model.Item.Parent == null ? "" : Model.Item.Parent.Id.ToString())%>
    <%= Html.Hidden("moduleName", Model.ModuleName) %>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%=Html.Resource("Core, BasicData")%></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Label(Model.Item, "code", Html.Resource("Core, Code"))%>
                </td>
                <td class="tcolumna2">
                    <%= Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "MenuEntries", new { oldCode = Model.Item.Code ?? "" }), new { maxlength = 50 })%>                    
                    <%= Html.ValidationMessage("code") %>
                </td>
            </tr>
                <tr>
                    <td class="tcolumna1" style="width: 100px;">
                        <%= Html.Label(Model.Item, "active", Html.Resource("Core, IsActive")) %>
                    </td>
                    <td class="tcolumna2">
                        <input type="checkbox" 
                               name="active" 
                               value="true" 
                               <%= Model.Item.Active ? "checked='checked'" : "" %> />
                        <%= Html.HelpTooltip("IsactiveMenu", 0) %>
                    </td>
                </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name"))%>
                </td>
                <td class="tcolumna2">
                    <%
            Html.RenderAction<DialogsController>(
                x =>
                x.CreateLocalizationPopup("name",
                                          Model.Item.Name ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""),
                                          Model.Cultures, false));%>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Type")%>
                </td>
                <td class="tcolumna2">
                    <%=Html.RadioButton("type", "internal", ((ActionMenuEntry)Model.Item).LinkType == MenuLinkType.Internal, new { onclick = "$(\"#tExternalLink\").hide();$(\"#tInternalLink\").show();$(\"#tInternalLink2\").show();$(\"#tWebPageLink\").hide();" })%>
                    Enlace interno
                    <%=Html.RadioButton("type", "external", ((ActionMenuEntry)Model.Item).LinkType == MenuLinkType.External, new { onclick = "$(\"#tExternalLink\").show();$(\"#tInternalLink\").hide();$(\"#tInternalLink2\").hide();$(\"#tWebPageLink\").hide();" })%>
                    Web externa
                    <%=Html.RadioButton("type", "webPage", ((ActionMenuEntry)Model.Item).LinkType == MenuLinkType.WebPage, new { onclick = "$(\"#tExternalLink\").hide();$(\"#tInternalLink\").hide();$(\"#tWebPageLink\").show();$(\"#tInternalLink2\").show();" })%>
                    <%=Html.Resource("Core, WebPage") %>                    
                    <%=Html.RadioButton("type", MenuLinkType.NoAction, ((ActionMenuEntry)Model.Item).LinkType == MenuLinkType.NoAction, new { onclick = "$(\"#tExternalLink\").hide();$(\"#tInternalLink\").hide();$(\"#tWebPageLink\").hide();$(\"#tInternalLink2\").hide();" })%>
                    <%=Html.Resource("Core, NoAction") %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                </td>
                <td class="tcolumna2">
                   <%= Html.CheckBox("target", Model.Item.Target == "_blank") %>
                    Abrir en nueva ventana
                    <%= Html.ValidationMessage("target") %>                    
                </td>
            </tr>
        </table>
        <table class="grid" id="tInternalLink" <%if(((ActionMenuEntry)Model.Item).LinkType != MenuLinkType.Internal){ %> style="display: none" <%} %>>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Label(Model.Item, "controllerName", Html.Resource("Core, Content"))%>
                    *
                </td>
                <td class="tcolumna2">
                    <%=Html.DropDownList("controllerName", Model.ControllersNames, Html.Resource("Core, None"))%>
                    <%=Html.ValidationMessage("controllerName")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "actionName", Html.Resource("Core, Action"))%>
                    
                </td>
                <td class="tcolumna2">
                    <%=Html.Hidden("actionSelected", Model.ActionSelected)%>
                    <select id="actionName" name="actionName" onchange="ShowRequiredParameters()">
                    </select>
                    <span id="requiredParameters"></span>

                     <%=Html.ValidationMessage("actionName")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "parameters", Html.Resource("Core,Parameters"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("parameters", Model.Item.Parameters,new {size="90"})%>
                    <%=Html.ValidationMessage("parameters")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, FriendlyUrl") %>:
                </td>
                <td class="tcolumna2">
                    <%Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "friendlyurl", value = Model.Item.FriendlyUrl ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = GlobalSettings.Current.AvailableCultures, hideOtherCultures = false }); %>
                    <%=Html.ValidationMessage("friendlyurl")%>
                </td>
            </tr>
        </table>        
        <table class="grid" id="tExternalLink" <% if(((ActionMenuEntry)Model.Item).LinkType != MenuLinkType.External){ %>
            style="display: none" <%} %>>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%= Html.Label(Model.Item, "url", Html.Resource("Core, url"))%>
                    *
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("url", ((ActionMenuEntry)Model.Item).Url)%>
                    <%=Html.ValidationMessage("url")%><br />
                    (Ejemplo: http://www.adapting.com)
                </td>
            </tr>
        </table>
        <table class="grid" id="tWebPageLink" <% if(((ActionMenuEntry)Model.Item).LinkType != MenuLinkType.WebPage){ %> style="display: none" <%} %>>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%= Html.Label(Model.Item, "WebPage", Html.Resource("Core, WebPage"))%>
                    *
                </td>
                <td class="tcolumna2">
                    <%=Html.ModalPopupWithUniqueResult<StaticContent, Guid>("webPage", Url.Action("ShowPopupMenuWebPages", "WebPages", new { area = "News" }), Html.Resource("News, WebPages"), ((ActionMenuEntry)Model.Item).StaticContent,"1003","600")%>
                </td>
            </tr>
           </table>
        <table class="grid" id="tInternalLink2" <%if(((ActionMenuEntry)Model.Item).LinkType != MenuLinkType.Internal && ((ActionMenuEntry)Model.Item).LinkType != MenuLinkType.WebPage){ %> style="display: none" <%} %>>
           <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Visible")%>
                </td>
                <td class="tcolumna2">
                    <div id="mainContainerhRoles">
                        <%= Html.Hidden("RoleLinkDefaultValue", "") %>
                        <span id="Cselectorpermisos" style="text-align: left;">
                            <%=Html.DrawRolePopUp("hRoles","popupRoles","Core/Roles/ShowPopupRolesPermissions","role",Html.Resource("Core, Roles").ToLower(),"RoleLinkMinValue","userType") %>
                            <%=Html.DrawRolePopUp("hRoles","popupUsers","Core/Users/ShowPopupUsers","user",Html.Resource("Core, Users").ToLower(),"RoleLinkMinValue","userType") %>
                            <%=Html.DrawRolePopUp("hRoles", "Popuporganization", "Core/Organizations/ShowPopupOrganizations", "organization", Html.Resource("Core, Organizations").ToLower(), "RoleLinkMaxValue", "organizationType")%>
                        </span>
                        <br /><br />
                        <b><%= Html.Resource("Core, Selected") %></b>
                        <div id="Permisosseleccionados">
                            <div id="picker-target-holder-hRoles" class="picker-target-list" style="min-height: 50px;min-width: 100px;">
                                <%=Html.DrawRolsOnRoleLinkView(Model.ViewRolesString,"hRoles")%>
                            </div>
                        </div>
                    </div>
                    <%--=Html.ModalPopup<Role, Guid>("hRoles", Url.Action("ShowPopupRolesPermissions", "Roles", new { labelName = "hRoles" }), Html.Resource("Core, roles"), Model.Item.ViewRoles,true)--%>
                </td>
            </tr>             
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "")%>
        <%= Html.Hidden("accept",Html.Resource("Core, Accept")) %>
        <%= Html.Hidden("cancel",Html.Resource("Core, Cancel")) %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("Edit", "Menus", new { Id = Model.CurrentMenu == null ? "" : Model.CurrentMenu.Id.ToString() })))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <% // TODO :: no funciona %>
        <%= Html.ActionLink("Cancelar", "Edit", "Menus", new { id = Model.CurrentMenu.Id }, null)%>
    </div>
    <% 
        } %>
</asp:Content>
