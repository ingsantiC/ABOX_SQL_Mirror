<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Portal.MenuFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="Adapting.Core.Web.Metadata" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Network.Models.Portal" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Core.Portal" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<%=Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js", "SiteViewsFunctions.js" }).Join().Compress().Render()%>

    <script type="text/javascript">

        function SubmitForm() {
            $("ul").each(function() {
                if (this.id != "") {
                    if (this.id.substring(0, 7) == "entries") {
                        $("#h_" + this.id).val($("#" + this.id).sortable('toArray').toString());
                    }
                }
            });
        }
        
        $(document).ready(function () {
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


        <%=Html.DrawCommonScript() %>
    </script>

    <%
        using (Html.BeginForm("Save", "Menus", FormMethod.Post, new { id = "form", onsubmit = "SubmitForm()" }))
        {%>
    <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.Hidden("position",Model.Item.Position) %>
    <%= Html.Hidden("siteview",Model.Item.SiteView.Id) %>
    <%= Html.Hidden("contentAction",Url.Action("GetContents", "Menus") )%>
    <%= Html.Hidden("actionAction",Url.Action("GetActions", "Menus") )%>
    <%= Html.Hidden("getRequiredParametersAction",Url.Action("GetRequiredParameters", "Menus") )%>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%= Html.Resource("Core, BasicData") %></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <%if (false)
              { %>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "SiteView", Html.S("SiteView")) %>:
                </td>
                <td class="tcolumna2">
                    <%= Html.DropDownList("SiteView", Model.SiteViews) %>
                    <%=Html.ValidationMessage("SiteView")%>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("code", Model.Item.Code)%>
                    <%=Html.ValidationMessage("code")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %>:
                </td>
                <td class="tcolumna2">
                    <%Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "name", value = Model.Item.Name ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = GlobalSettings.Current.AvailableCultures, hideOtherCultures = false }); %>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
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
                    <%--=Html.ModalPopup<Role, Guid>("hRoles", Url.Action("ShowPopupRolesPermissions", "Roles", new { labelName = "hRoles" }), Html.Resource("Core, roles"), Model.Item.ViewRoles ?? new List<Role>(), true)--%>
                </td>
            </tr>                      
            <tr>
                <td class="tcolumna1">
                    <%= Html.S("DefaultRouteMenu") %>
                </td>
                <td class="tcolumna2">
                    <%=Html.RadioButton("linkType", LinkType.Internal, Model.LinkType == LinkType.Internal,
                                                       new { onclick = "$(\"#tExternalLink\").hide();$(\"#tInternalLink\").show();$(\"#tWebPageLink\").hide();" })%>
                    Enlace interno <br />
                    <%=Html.RadioButton("linkType", LinkType.External, Model.LinkType == LinkType.External,
                                                       new { onclick = "$(\"#tExternalLink\").show();$(\"#tInternalLink\").hide();$(\"#tWebPageLink\").hide();" })%>
                    Web externa <br />
                     <%=Html.RadioButton("linkType", LinkType.WebPage, Model.LinkType == LinkType.WebPage,
                                                       new { onclick = "$(\"#tExternalLink\").hide();$(\"#tInternalLink\").hide();$(\"#tWebPageLink\").show();" })%>
                    <%=Html.Resource("Core, WebPage") %> <br />

                    <%=Html.RadioButton("linkType", LinkType.NoContent, Model.LinkType == LinkType.NoContent,
                                                                   new { onclick = "$(\"#tExternalLink\").hide();$(\"#tInternalLink\").hide();$(\"#tWebPageLink\").hide();" })%>
                    <%=Html.Resource("Core, NoAction") %>
                    <%=Html.HelpTooltip("NonActionMenuHelp", 0)%>
                </td>
            </tr>
        </table>
        <table class="grid" id="tExternalLink" <% if(Model.LinkType != LinkType.External){ %> style="display: none" <%} %>>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "url", Html.Resource("Core, url"))%> *
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("url", Model.Item.DefaultRoute)%>
                    <%=Html.ValidationMessage("url")%> <br />
                    (Ejemplo: http://www.adapting.com)
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                </td>
                <%--<td class="tcolumna2">
                    <%= Html.CheckBox("defaultRouteTarget", Model.Item.DefaultRouteTarget == "_blank") %>
                    Abrir en nueva ventana                    
                </td>--%>
            </tr>
        </table>
        <table class="grid" id="tInternalLink" <% if(Model.LinkType != LinkType.Internal){ %> style="display: none" <%} %>>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "ModuleName", Html.S("Module"))%>*:
                </td>
                <td class="tcolumna2">
                    <%=Html.DropDownList("moduleName", Model.ModuleNames, "Seleccione un módulo")%>
                    <%=Html.ValidationMessage("moduleName")%>
                </td>
            </tr>            
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "controllerName", Html.Resource("Core, Content")) %>
                    *
                </td>
                <td class="tcolumna2">
                    <%= Html.Hidden("controllerSelected", Model.ControllerName) %>
                    <%=Html.DropDownList("controllerName", Model.ControllerNames, Html.Resource("Core, None"))%>
                    <%=Html.ValidationMessage("controllerName")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "actionName", Html.Resource("Core, Action"))%>
                </td>
                <td class="tcolumna2">
                    <%= Html.Hidden("actionSelected", Model.ActionName) %>
                    <select id="actionName" name="actionName" onchange="ShowRequiredParameters()">
                    </select>
                    <span id="requiredParameters"></span>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "parameters", Html.Resource("Core,Parameters"))%>
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("parameters", Model.ParameterNames)%>
                    <%= Html.ValidationMessage("parameters")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                </td>
                <%--<td class="tcolumna2">
                    <%= Html.CheckBox("defaultRouteTarget", Model.Item.DefaultRouteTarget == "_blank") %>
                    Abrir en nueva ventana                    
                </td>--%>
            </tr>
        </table>
         <table class="grid" id="tWebPageLink" <% if(Model.LinkType != LinkType.WebPage){ %> style="display: none" <%} %>>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%= Html.Label(Model.Item, "WebPage", Html.Resource("Core, WebPage"))%>
                    *
                </td>
                <td class="tcolumna2">
                    <%=Html.ModalPopupWithUniqueResult<StaticContent, Guid>("webPage", Url.Action("ShowPopupMenuWebPages", "WebPages", new { area = "News" }), Html.Resource("News, WebPages"), Model.Item.StaticContent,"1003","600")%>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1">
                </td>
                <%--<td class="tcolumna2">
                    <%= Html.CheckBox("defaultRouteTarget", Model.Item.DefaultRouteTarget == "_blank") %>
                    Abrir en nueva ventana                    
                </td>--%>
            </tr>
        </table>
        <table class="grid">
        <tr>
                 <td class="tcolumna1">
                </td>
                 <td class="tcolumna2">
                    <%= Html.CheckBox("defaultRouteTarget", Model.Item.DefaultRouteTarget == "_blank") %>
                    Abrir en nueva ventana                    
                </td>
             </tr>
        </table>
        <br />
        <table class="grid" id="menuEntries">
            <%
                if (Model.Item.RootEntry != null)
                {
            %>
            <tr>
                <td>
                    <b>
                        <%=Html.Resource("Core, MenuEntries") %></b>:
                    <%= Html.ImageActionLink("~/Content/Images/menuEntry_add.png", Html.Resource("Core, AddEntity", Html.Resource("Core, SubMenuEntry")), "New", "MenuEntries", Html.Resource("Core, AddEntity", Html.Resource("Core, SubMenuEntry")), new { menuId = Model.Item.Id, parentId = Model.Item.RootEntry.Id, moduleName = Model.ModuleNames.SelectedValue })%>
                    &nbsp;
                    <%=Html.Resource("Core, AddEntry") %>
                </td>
            </tr>
            <%
                if (Model.Item.RootEntry.ChildEntries.Count > 0 && Model.Item.Id > 0)
                {
            %>
            <tr>
                <td class="tcolumna2">
                    <input type="hidden" name="h_entriesLevel1" id="h_entriesLevel1" value="" />
                    <div id="Entradasmenu">
                        <ul id="entriesLevel1" class="dragdroplist">
                            <%
                                // TODO :: limitado a 3 niveles de entradas, estudiar hacerlo recursivo en un futuro
                                // **************** Nivel 1 *****************
                                foreach (MenuEntry entryLevel1 in Model.Item.RootEntry.ChildEntries)
                                {
                            %>
                            <li id="li_<%= entryLevel1.Id %>" class="item">
                                <div class="header">
                                    <span class="entryleveltitle">
                                        <%= entryLevel1.Name.ToString(Thread.CurrentThread.CurrentCulture.Name) %>
                                        <%= !entryLevel1.Active ? "[Activo]" : "[Inactivo]" %>
                                    </span><span class="entrylevelactions">
                                        <%= Html.ImageActionLink("~/Content/Images/ChangeStateMasive.png", Html.Resource("Core,ChangeStateMasive"), "ChangeStateMasive", "MenuEntries",Html.Resource("Core,ChangeStateMasive"), new { id = entryLevel1.Id, menuId = Model.Item.Id, state  =  (bool)entryLevel1.Active, alt = Html.Resource("Core,ChangeStateMasive") })%>
                                        <%= Html.ImageActionLink("~/Content/Images/duplicateReport.png", Html.Resource("Core,Duplicate"), "DuplicateMenuEntry", "MenuEntries",Html.Resource("Core,Duplicate"), new { id = entryLevel1.Id, menuId = Model.Item.Id, alt = Html.Resource("Core,Duplicate") })%>
                                        <%= Html.ImageActionLink("~/Content/Images/pencil.png", Html.Resource("Core,Edit"), "Edit", "MenuEntries",Html.Resource("Core,Edit"), new { id = entryLevel1.Id, menuId = Model.Item.Id, parentId = entryLevel1.Parent.Id, alt = Html.Resource("Core,Edit") })%>
                                        <%= Html.ImageActionLink("~/Content/Images/delete.png", Html.Resource("Core, Delete"), "Delete", "MenuEntries", Html.Resource("Core, Delete"), new { id = entryLevel1.Id, actionToRedirect=Url.Action("Edit","Menus",new {id=Model.Item.Id}) }, new { onclick = "javascript:if (!confirm('" + Html.Resource("Core,AlertDelete") + "')){return false;} " })%>
                                        <%= Html.ImageActionLink("~/Content/Images/menuEntry_add.png", Html.Resource("Core, AddEntity", Html.Resource("Core, SubMenuEntry")), "New", "MenuEntries",Html.Resource("Core, AddEntity", Html.Resource("Core, SubMenuEntry")), new { menuId = Model.Item.Id, parentId = entryLevel1.Id })%>
                                        &nbsp;
                                        <input type="hidden" name="h_entriesLevel2_<%= entryLevel1.Id %>" id="h_entriesLevel2_<%= entryLevel1.Id %>"
                                            value="" />
                                    </span>
                                </div>
                                <div class="content">
                                    <% if (entryLevel1.ChildEntries.Count != 0)
                                       {%>
                                    <ul id="entriesLevel2_<%= entryLevel1.Id %>">
                                        <%  // **************** Nivel 2 *****************
                                            foreach (MenuEntry entryLevel2 in entryLevel1.ChildEntries)
                                            {
                                        %>
                                        <li id="li_<%= entryLevel2.Id %>"><span class="entryleveltitle">
                                            <%= entryLevel2.Name.ToString(Thread.CurrentThread.CurrentCulture.Name)%>
                                            <%= !entryLevel2.Active ? "[Activo]" : "[Inactivo]" %>
                                        </span><span class="entrylevelactions">
                                            <%= entryLevel2.ChildEntries.Count != 0 
                                                ? Html.ImageActionLink("~/Content/Images/ChangeStateMasive.png", Html.Resource("Core,ChangeStateMasive"), "ChangeStateMasive", "MenuEntries", Html.Resource("Core,ChangeStateMasive"), new { id = entryLevel2.Id, menuId = Model.Item.Id,  state  = (bool)entryLevel2.Active, alt = Html.Resource("Core,ChangeStateMasive") }) 
                                                : MvcHtmlString.Empty %>
                                            <%= Html.ImageActionLink("~/Content/Images/duplicateReport.png", Html.Resource("Core,Duplicate"), "DuplicateMenuEntry", "MenuEntries",Html.Resource("Core,Duplicate"), new { id = entryLevel2.Id, menuId = Model.Item.Id, alt = Html.Resource("Core,Duplicate") })%>
                                            <%= Html.ImageActionLink("~/Content/Images/pencil.png",  Html.Resource("Core, Edit"), "Edit", "MenuEntries",Html.Resource("Core, Edit"), new { id = entryLevel2.Id, menuId = Model.Item.Id, parentId = entryLevel2.Parent.Id })%>
                                            <%= Html.ImageActionLink("~/Content/Images/delete.png", Html.Resource("Core, Delete"), "Delete", "MenuEntries", Html.Resource("Core, Delete"), new { id = entryLevel2.Id, actionToRedirect = Url.Action("Edit", "Menus", new { id = Model.Item.Id }) }, new { onclick = "javascript:if (!confirm('" + Html.Resource("Core,AlertDelete") + "')){return false;}" })%>
                                            <%= Html.ImageActionLink("~/Content/Images/menuEntry_add.png", Html.Resource("Core, AddEntity", Html.Resource("Core, SubMenuEntry")), "New", "MenuEntries",Html.Resource("Core, AddEntity", Html.Resource("Core, SubMenuEntry")), new { menuId = Model.Item.Id, parentId = entryLevel2.Id })%>
                                            &nbsp;
                                            <input type="hidden" name="h_entriesLevel3_<%= entryLevel2.Id %>" id="h_entriesLevel3_<%= entryLevel2.Id %>"
                                                value="" />
                                        </span>
                                            <% if (entryLevel2.ChildEntries.Count != 0)
                                               {%>
                                            <ul id="entriesLevel3_<%= entryLevel2.Id %>">
                                                <%
                                                    // **************** Nivel 3 *****************
                                                    foreach (MenuEntry entryLevel3 in entryLevel2.ChildEntries)
                                                    {
                                                %>
                                                <li id="li_<%= entryLevel3.Id %>"><span class="entryleveltitle">
                                                    <%= entryLevel3.Name.ToString(Thread.CurrentThread.CurrentCulture.Name)%>
                                                    <%= !entryLevel3.Active ? "[Activo]" : "[Inactivo]" %>
                                                </span><span class="entrylevelactions">
                                                    <%= Html.ImageActionLink("~/Content/Images/duplicateReport.png", Html.Resource("Core,Duplicate"), "DuplicateMenuEntry", "MenuEntries",Html.Resource("Core,Duplicate"), new { id = entryLevel3.Id, menuId = Model.Item.Id, alt = Html.Resource("Core,Duplicate") })%>
                                                    <%= Html.ImageActionLink("~/Content/Images/pencil.png", Html.Resource("Core, Edit"), "Edit", "MenuEntries",Html.Resource("Core, Edit"), new { id = entryLevel3.Id, menuId = Model.Item.Id, parentId = entryLevel3.Parent.Id })%>
                                                    <%= Html.ImageActionLink("~/Content/Images/delete.png", Html.Resource("Core, Delete"), "Delete", "MenuEntries", Html.Resource("Core, Delete"), new { id = entryLevel3.Id, actionToRedirect = Url.Action("Edit", "Menus", new { id = Model.Item.Id }) }, new { onclick = "javascript:if (!confirm('" + Html.Resource("Core,AlertDelete") + "')){return false;}" })%>
                                                </span></li>
                                                <%
                                                    }
                                                %>
                                            </ul>

                                            <script type="text/javascript">
                                                $("#entriesLevel3_<%= entryLevel2.Id %>").sortable({ revert: true, connectWith: '.ui-sortable' });
                                            </script>

                                            <%}%>
                                        </li>
                                        <%
                                            }
                                        %>
                                    </ul>

                                    <script type="text/javascript">
                                        $("#entriesLevel2_<%= entryLevel1.Id %>").sortable({ revert: true, connectWith: '.ui-sortable' });
                                    </script>

                                    <%}%>
                                </div>
                            </li>
                            <%
                                }
                            %>
                        </ul>
                    </div>
                </td>
            </tr>
            <%}
                } %>
           
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List", "Menus", new {siteview=Model.Item.SiteView.Id})))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", "Menus", new {siteview= Model.Item.SiteView.Id }, null)%>
    </div>

    <%} %>
    <% // persist order: http://ui.jquery.com/latest/demos/functional/#ui.sortable %>

    <script type="text/javascript">
        $("#entriesLevel1").sortable({ revert: true, connectWith: '.ui-sortable' });
    </script>

    <%/* TODO :: no se puede ubicar una entrada de menú en una lista diferente a la actual, para poderlo
hacer gráficamente se puede utilizar el atributo "tree:true" pero a la hora de persistirlo no se diferenciar
los diferentes niveles. Para ver las propiedades de los sortables: http://docs.jquery.com/UI/Sortables/sortable */%>
</asp:Content>
