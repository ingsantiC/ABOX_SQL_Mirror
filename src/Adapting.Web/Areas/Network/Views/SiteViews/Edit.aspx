<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Controllers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Portal.SiteViewViewModel>" %>

<%@ Import Namespace="Adapting.Network" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="Adapting.Network.Controllers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%=Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js", "ListFunctions.js","TabFunctions.js", "SiteViewsFunctions.js", "ListElementsFunctions.js" }).Join().Compress().Render()%>
    <script src="<%= Url.Content("~/Content/Components/jquery-palette/jquery.miniColors.min.js") %>"
        type="text/javascript"></script>
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Components/jquery-palette/jquery.miniColors.css")%>"
        type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $("#allLanguages").change(function () {
                var checked = $(this).attr("checked");
                $(this).parents("td").find("input:checkbox").attr("checked", checked);
            });

            ShowColors();

            $("#theme").change(function () {
                $("#trSoftColor").hide();
                $("#trStrongColor").hide();

                ShowColors();
            });
            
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
                rolesAtTheContentCreationTimeKeyword = '@RoleLinkField.RolesAtTheContentCreationTimeKeyword',
            RolesAtTheContentCreationTimeValue = $('#RoleLinkDefaultValue'),
            checkSetRolesAtTheContentCreationTime = RolesAtTheContentCreationTimeValue.val() == '@RoleLinkField.RolesAtTheContentCreationTimeKeyword';

            var dato = $('#RoleLinkDefaultValue').val();
            $('[name^="save"][name$="Button"]').mouseenter(function () {
                if (RolesAtTheContentCreationTimeValue.val() != rolesAtTheContentCreationTimeKeyword) {
                    createValueToSave_RoleLinkField(mainFieldName, 'RoleLinkDefaultValue');
                }
            });
        });

        // Muestra las paletas para elegir colores si la css lo admite
        function ShowColors() {
            var url = '<%=Url.Action("GetThemeColorTemplate","SiteViews") %>';
            $.ajax({
                url: url,
                type: 'post',
                dataType: "json",
                data: 'area=Core&themeName=' + $("#theme").val(),
                success: function (data) {
                    if (data != null && data != "") {
                        $("#trSoftColor").show();
                        $("#trStrongColor").show();

                        $(".color-picker").miniColors();
                    }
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
        <%=Html.DrawCommonScript()%>
    </script>
    
    <%
        using (Html.BeginForm(Model.FormAction, ViewContext.RouteData.GetRequiredString("controller"), FormMethod.Post, new { id = "form", enctype = "multipart/form-data" }))
        {        
    %>
    <%= Html.Hidden("contentAction",Url.Action("GetContents", "Menus") )%>
    <%= Html.Hidden("actionAction",Url.Action("GetActions", "Menus") )%>
    <%= Html.Hidden("getRequiredParametersAction",Url.Action("GetRequiredParameters", "Menus") )%>
    <%= Html.EntityTabs(null,Model.Item,true,"BasicData",string.Empty,"SeoData")%>
    <% if (Model.Id != 0)
       { %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <%} %>
    <div id="tabBasicData" class="tab-content">
        <%= Html.Hidden("languagesList") %>
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %>
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("name", Model.Item.Name ?? "")%>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Theme", Html.Resource("Core, Theme"))%>
                </td>
                <td class="tcolumna2">
                    <%= Html.DropDownList("theme", new SelectList(Model.Themes, "Name", "DisplayName", Model.Item.Theme))%>
                    <%=Html.ValidationMessage("theme")%>
                </td>
            </tr>
            <tr id="trSoftColor" <%= string.IsNullOrEmpty(Model.ColorTemplatePath) ? "style='display:none'" : string.Empty %>>
                <td class="tcolumna1">
                    Color
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("strongThemeColor", Model.StrongThemeColor, new { @class = "color-picker" }) %>
                    <%= Html.Hidden("softThemeColor", string.IsNullOrEmpty(Model.SoftThemeColor) ? "#ffffff" : Model.SoftThemeColor) %>
                    <%= Html.HelpTooltip("ThemeColorHelp", 0) %>
                    <%= Html.ValidationMessage("color") %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Domain", Html.Resource("Core, Domain")) %>
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("domain", Model.Item.Domain ?? "")%>
                    <%=Html.ValidationMessage("domain")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "DefaultRoute", Html.Resource("Core, DefaultRoute"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("defaultRoute", Model.Item.DefaultRoute ?? "")%>
                    <%=Html.ValidationMessage("defaultRoute")%>
                </td>
            </tr>
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner))
               { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "IsProtected", Html.Resource("Core, Protected"))%>
                </td>
                <td class="tcolumna2">
                    <%= Html.CheckBox("isProtected", Model.Item.IsProtected) %>&nbsp;
                    <%= Html.HelpTooltip("IsProtectedHelp", 0)%>
                </td>
            </tr>
            <%}
               else
               {%>
            <%= Html.Hidden("isProtected", Model.Item.IsProtected) %>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "Languages", Html.Resource("Core,AvailableLanguages")) %>
                </td>
                <td class="tcolumna2">
                    <label for="allLanguages">
                        <input type="checkbox" name="allLanguages" id="allLanguages" />
                        <b>
                            <%= Html.Resource("Core,SelectAll") %></b>
                    </label>
                    <br />
                    <%
            foreach (var culture in Model.Cultures)
            {
                    %>
                    <%= Html.CheckBox("languagesList", Model.Item.Cultures.Contains(culture), new { value=culture.Name })%>
                    <%= culture.DisplayName %>
                    <br />
                    <%
            }
                    %>
                    <%=Html.ValidationMessage("availableLanguages")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "DefaultLanguage", Html.Resource("Core,DefaultLanguage")) %>
                </td>
                <td class="tcolumna2">
                    <%=Html.DropDownList("defaultLanguage", new SelectList(Model.Cultures, "Name", "DisplayName", Model.Item.DefaultLanguage), Html.Resource("Core, SelectLanguage"))%>
                    <%=Html.ValidationMessage("defaultLanguage")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Roles, "Name", Html.Resource("Core, Roles")) %>
                </td>
                <td class="tcolumna2">
                    <%--<%=Html.ModalPopup<Role, Guid>("hRoles", Url.Action("ShowPopupRolesPermissions", "Roles", new {labelName="hRoles"}), Html.Resource("Core, roles"), Model.Item.Roles)%>--%>
                    <%--<%=Html.DrawRolsOnRoleLinkView(Model.RolesIds,"hRoles") %>--%>
                    <div id="mainContainerhRoles">
                        <%=Html.Hidden("RoleLinkDefaultValue", "")%>
                        <span id="Cselectorpermisos" style="text-align: left;">
                            <%=Html.DrawRolePopUp("hRoles","popupRoles","Core/Roles/ShowPopupRolesPermissions","role",Html.Resource("Core, Roles").ToLower(),"RoleLinkMinValue","userType")%>
                            <%=Html.DrawRolePopUp("hRoles","popupUsers","Core/Users/ShowPopupUsers","user",Html.Resource("Core, Users").ToLower(),"RoleLinkMinValue","userType")%>
                            <%=Html.DrawRolePopUp("hRoles", "Popuporganization", "Core/Organizations/ShowPopupOrganizations", "organization", Html.Resource("Core, Organizations").ToLower(), "RoleLinkMaxValue", "organizationType")%>
                        </span>
                        <br /><br />
                        <b><%=Html.Resource("Core, Selected")%></b>
                        <div id="Permisosseleccionados">
                            <div id="picker-target-holder-hRoles" class="picker-target-list" style="min-height: 50px;min-width: 100px;">
                                <%= Html.DrawRolsOnRoleLinkView(Model.RolesIds,"hRoles")%>
                            </div>
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Image", Html.Resource("Core, Logo")) %>
                </td>
                <td class="tcolumna2">
                    <%if (Model.Item.Logo != null)
                      {	%>
                        <%=Html.ShowImageWithDeleteLink(Model.Item.Logo!=null?Model.Item.Logo.Id:Guid.Empty, NetworkModule.SiteViewLogoRepository, "SiteViews", "DeleteLogo", Model.Item.Id.ToString(), " " + Html.Resource("Core, Delete"), string.Empty, Guid.Empty,"Network", string.Empty) %>
                    <%} %>
                    <input type="file" id="Logo" name="Logo" value="<%= Model.Item!=null&&Model.Item.Logo!=null?Model.Item.Logo.Id:Guid.Empty %>" />
                    <%=Html.ValidationMessage("Image")%>
                </td>
            </tr>
        </table>
    </div>
    <div id="tabSeoData" class="tab-content hidden_tabcontent">
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "MetaTitle", Html.Resource("Core, Title")) %>:
                </td>
                <td class="tcolumna2">
                    <%Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "title", value = Model.Item.MetaTitle ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = GlobalSettings.Current.AvailableCultures, hideOtherCultures = false }); %>
                    <%=Html.ValidationMessage("MetaTitle")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "MetaDescription", Html.Resource("Core, Description")) %>:
                </td>
                <td class="tcolumna2">
                    <%Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "description", value = Model.Item.MetaDescription ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = GlobalSettings.Current.AvailableCultures, hideOtherCultures = false }); %>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "KeyWords", Html.Resource("Core, MetaKeyWords"))%>:
                </td>
                <td class="tcolumna2">
                    <div id="divListElements">
                        <table class="grid">
                            <tr>
                                <td class="tcolumna2" colspan="2">
                                    <b>
                                        <%=Html.Resource("Core, ListElements") %>
                                    </b>
                                    <input type="button" class="iBoton1" name="Button" value="Nuevo elemento" onclick="javascript:CreateListElement('','<%=GlobalSettings.Current.AvailableCultures.ParseArrayStringToString() %>');" />
                                    <br />
                                    <input type="hidden" name="listValues" id="listValues" value="" /><br />
                                    <ul id="ulListElements" class="dragdroplist">
                                        <%
                                        var item = Model.Item;
                                        if (item != null && item.MetaKeyWords.Count > 0)
                                        {
                                            foreach (var element in item.MetaKeyWords)
                                            {
                                        %>
                                                <li id="liElement<%=element.Id%>" class="item">
                                                    <% Html.RenderAction<DialogsController>(x => x.CreateLocalizationPopup("listElement" + element.Id, element.Value, GlobalSettings.Current.AvailableCultures, false));%>                                            
                                                    <img src="<%= Url.Content("~/Content/Images/delete.png") %>" alt="Borrar elemento" onclick="RemoveListElement('<%=element.Id %>', '<%= Url.Action("CanRemoveEntry", "MasterLists", new { entryId = element.Id, isMasterList = "False"}) %>');" />
                                                    <span><b>Código:</b><%= Html.TextBox("listElementCode"+element.Id, string.IsNullOrEmpty(element.Code) ? element.Id.ToString() : element.Code, new { style = "margin-top: .2rem", onChange = "isValidCode('listElementCode"+element.Code+"','/Core/Fields/IsListElementCodeAvaliable?&code="+element.Code+"&idElement="+element.Id+"','Código no válido')"}) %></span> <span> <b>Id: </b><%= element.Id %></span>
                                                </li>
                                        <%
                                            }
                                        }
                                        else
                                        {%>
                                            <li id="liElementNew1" class="item">
                                                <% Html.RenderAction<DialogsController>(x => x.CreateLocalizationPopup("listElementNew1", new CultureString(Thread.CurrentThread.CurrentCulture.Name,""), GlobalSettings.Current.AvailableCultures, false));%>                                
                                                <span><b>Código:</b><%= Html.TextBox("listElementCodeNew1", 1, new { style = "margin-top: .2rem", onChange = "isValidCode('listElementCodeNew1','/Core/Fields/IsListElementCodeAvaliable?&code=1&idElement=1','Código no válido')"}) %></span> <span> <b>Id: </b></span>
                                            </li>
                                        <%}%>
                                    </ul>
                                    <input type="hidden" name="listOrder" id="listOrder" value="<%=Model.MetatagsOrder %>" />
                                    <% if (item != null)
                                       {%>
                                    <input type="hidden" name="listElementsCount" id="listElementsCount" value="<%= item.MetaKeyWords.Count == 0 ? 1 : item.MetaKeyWords.Count %>" />
                                    <% }
                                       else
                                       { %>
                                    <input type="hidden" name="listElementsCount" id="listElementsCount" value="0" />
                                    <% } %>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "NotFoundImage", Html.Resource("Core, NotFoundImage"))%>
                </td>
                <td class="tcolumna2">
                    <%if (Model.Item != null)
                      {	%>
                    <%= Html.ShowImageWithDeleteLink(Model.Item.NotFoundImage != null ? Model.Item.NotFoundImage.Id : Guid.Empty, NetworkModule.SiteViewLogoRepository, "SiteViews", "DeleteNotFoundImage", Model.Item.Id.ToString(), " " + Html.Resource("Core, Delete"), string.Empty, Guid.Empty, "Network", string.Empty)%>
                    <%} %>
                    <input type="file" id="NotFoundImage" name="NotFoundImage" value="<%= Model.Item!=null&&Model.Item.NotFoundImage!=null?Model.Item.NotFoundImage.Id:Guid.Empty %>" />
                    <%=Html.ValidationMessage("NotFoundImage")%>

                    <%=Html.HelpTooltip("notfoundImageHelp",0,true,"NotfoundImageHelp",Html.Resource("Core, NotfoundImageHelp"))%>

                </td>
            </tr>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("accept",Html.Resource("Core, Accept")) %>
        <%= Html.Hidden("cancel",Html.Resource("Core, Cancel")) %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List")))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <%= Html.ActionLink<SiteViewsController>(x => x.List(null), Html.Resource("Core,Cancel"))%>
    </div>
    <%} %>
</asp:Content>
