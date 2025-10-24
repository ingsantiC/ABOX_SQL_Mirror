<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models.Search" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<SavedSearchFormViewModel>" %>
<%@ Import Namespace="Adapting.Common.Interfaces" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Services" %>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation" %>

<asp:Content ID="ContentRoleHead" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"),
                        Url.Content("~/Content/Javascript/PopupLib.js"))%>

    <script type="text/javascript">

        function moreFilter() {
            if ($("#More").html() == "Ver filtros avanzados") {
                $("#BusquedaAvanzadaFiltros").removeAttr("Style");
                $("#More").text("Ocultar filtros avanzados");
                $('#addMetadata').css("display", "none");
            } else {
                $('#BusquedaAvanzadaFiltros').css("display", "none");
                $("#More").text("Ver filtros avanzados");
                $("#addMetadata").removeAttr("Style");
            }
            
        }        

        $(document).ready(function() {

            $(".updateInput").change(function() {
                var url = '<%=Url.Action("Update","SavedSearches",new{area="Network"}) %>';
                $("#form").attr("action", url);
                $("#form").submit();
            });

            <% if (!string.IsNullOrEmpty(Model.ReportId))
               { %>
                    $("#BusquedaAvanzadaFiltros .vermasacciones").parent().hide();
            <%
               }
            %>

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


            function LoadPopupSelectRoles() {
                $("#popupRolesPermissions").load(AppConfig.baseUrl + "Dialogs/ShowPopupRolesPermissions?selectedIds=" + $("#hRoles").val())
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
            
            
            if ($('#simpleMode').val().toLowerCase() == "true") {
                if ($('#tr-Name').length) {
                    $('#tr-Name').css("display", "none");
                }
                if ($('#tr-CodeSavedSearch').length) {
                    $('#tr-CodeSavedSearch').css("display", "none");
                }
                if ($('#tr-ModuleName').length) {
                    $('#tr-ModuleName').css("display", "none");
                }
                if ($('#tr-EntityName').length) {
                    $('#tr-EntityName').css("display", "none");
                }
                if ($('#tr-Category').length) {
                    $('#tr-Category').css("display", "none");
                }
                if ($('#tr-Visible').length) {
                    $('#tr-Visible').css("display", "none");
                }
                if ($('#tr-Editable').length) {
                    $('#tr-Editable').css("display", "none");
                }
                if ($('#tr-Criterios').length) {
                    $('#tr-Criterios').css("display", "none");
                }
                if ($('#tr-Author').length) {
                    $('#tr-Author').css("display", "none");
                }
                if ($('#tr-Description').length) {
                    $('#tr-Description').css("display", "none");
                }
                if ($('#tr-WorkflowState').length) {
                    $('#tr-WorkflowState').css("display", "none");
                }
                if ($('#tr-Keywords').length) {
                    $('#tr-Keywords').css("display", "none");
                } 
                if ($('#tr-Metadata').length) {
                    $('#tr-Metadata').css("display", "none");
                }
                if ($('#tr-VersionLabel').length) {
                    $('#tr-VersionLabel').css("display", "none");
                }
                if ($('#tr-IsDraft').length) {
                    $('#tr-IsDraft').css("display", "none");
                }
                if ($('#tr-IsRecord').length) {
                    $('#tr-IsRecord').css("display", "none");
                }
                if ($('#FieldsetAnnex').length) {
                    $('#FieldsetAnnex').css("display", "none");
                }
                //cambiar si se desea que por default esten ocultos los filtros avanzados
                if ($('#BusquedaAvanzadaFiltros').length && $("#More").html() == "Ver filtros avanzados") {
                    $('#BusquedaAvanzadaFiltros').css("display", "none");
                }
                //if ($('#BusquedaAvanzadaFiltros').length) {
                //    $('#BusquedaAvanzadaFiltros').css("display", "none");
                //}
            } else {
                if ($('#More').length) {
                    $('#More').css("display", "none");
                }
            }
            
        });

        function GetSearchString() {

            //            var params = jQuery.param($("#Busquedaavanzada :input"));
            var params = $("#Busquedaavanzada :input").serialize();
            $("#searchUrl").val(params);
        }

        //Redireccionar con metodo Post
        var myRedirect = function (redirectUrl, params) {
            var form = $('<form action="' + redirectUrl + '" method="post"></form>');
            $.each(params.split('&'), function (i, e) {
                var input = $("<input>").attr("type", "hidden").attr("name", e.split('=')[0]).val(e.split('=')[1]);
                form.append($(input));
            });
            $('body').append(form);
            $(form).submit();
        };
    </script>

</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("Save", ViewContext.RouteData.GetRequiredString("controller"), FormMethod.Post, new { id = "form", onsubmit = "GetSearchString()" }))
        {%>
    <%=Html.HiddenFor(x => x.Id)%>
    <%=Html.Hidden("searchUrl", Model.Item.SearchUrl)%>
    <%=Html.Hidden("user", Model.Item.User!=null ? Model.Item.User.Id : Guid.Empty) %>
    <%=Html.Hidden("simpleMode",Model.SimpleMode)%>
    <%=Html.Hidden("reportId",Model.ReportId)%>
    <% if(!string.IsNullOrEmpty(Model.Item.Name)){%>
    <table style="margin-left: 0px;">
        <tr>
            <td><h2><%= string.Format("{0} ({1})", Model.Item.Name, Model.Item.Code) %></h2></td>
        </tr>
        <tr>
            <td><strong><%= Html.Resource("Core, Category") %>:</strong> <%= Model.Item.SavedSearchCategory != null
                             ? Model.Item.SavedSearchCategory.Name.SingleString
                             : "" %></td>
        </tr>
    </table>
    <% } %>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr id="tr-Name">
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %>:
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("name", Model.Item.Name, new { size=106})%>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
            <tr id="tr-CodeSavedSearch">
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:
                </td>
                <td class="tcolumna2">
                    <% if (Model.IsSuperUser) { %>
                        <%=Html.UniqueCodeTextbox("code", Model.Item.Code ?? "", Url.Action("IsCodeAvaliable", "SavedSearches"))%>
                    <%} else { %>
                        <%=Html.UniqueCodeTextbox("code", Model.Item.Code ?? "", Url.Action("IsCodeAvaliable", "SavedSearches"), new { @readonly = "readonly" })%>
                    <%} %>
                    <%=Html.ValidationMessage("code")%>
                </td>
            </tr>
            <tr id="tr-ModuleName">
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Label(Model.Item, "ModuleName", Html.Resource("Core, Module")) %>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.ModuleName%>
                    <%=Html.Hidden("actualModule", Model.Item.ModuleName)%>
                    <%=Html.ValidationMessage("moduleName")%>
                </td>
            </tr>
            <tr id="tr-EntityName">
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Label(Model.Item, "EntityName", Html.Resource("Core, Entity")) %>:
                </td>
                <td class="tcolumna2">
                    <%=Html.Resource("Core, " + Model.Item.EntityName)%>
                    <%=Html.Hidden("entity", Model.Item.EntityName)%>
                    <%=Html.ValidationMessage("entityName")%>
                </td>
            </tr>
            <%if (Model.Categories.Count > 0)
            {%>
                <tr id="tr-Category">
                    <td class="tcolumna1">
                        <%=Html.Label(Model.Categories, "Name", Html.Resource("News, Categories"))%>
                    </td>
                    <td class="tcolumna2">                      
                            <%=Html.DropDownList("category",new SelectList(Model.Categories,"Id","Name.SingleString",Model.Item.SavedSearchCategory !=null? Model.Item.SavedSearchCategory.Id.ToString(): string.Empty),"Seleccione una categoría") %>
                            <br />
                        <%=Html.ValidationMessage("category")%>
                    </td>
                </tr>
            <%}%>
           
            <tr id="tr-Visible">
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Visible") %>
                </td>
                <td class="tcolumna2">
                   <%=Html.Resource("Core, Roles")%>:
                   <%=Html.ModalPopup<Role, Guid>("hViewRoles", Url.Action("ShowPopupRolesPermissions", "Roles", new { labelName = "hViewRoles" }),
                                                Html.Resource("Core, roles"), 
                                                Model.IsNew() ?
                                                new List<Role>() : Model.Item.ViewRoles.Where(x => !x.Hidden), true)%>
                    <br /> 
                   <%=Html.Resource("Core, Users")%>:
                   <%=Html.ModalPopup<User, Guid>("hViewUsers", Url.Action("ShowPopupUsers", "Users", new { labelName = "hViewUsers" }),
                                                      Html.Resource("Core, users"),
                                                      !Model.IsNew()
                                                          ? Model.Item.ViewUsers.Where(x => !x.Hidden)
                                                          : new List<User>(), DialogTypeResult.Label, true)%>
                    <br /> 
                   <%=Html.Resource("Core, Organizations")%>: 
                   <%=Html.ModalPopup<Organization, Guid>("hViewOrganizations",Url.Action("ShowPopupOrganizations", "Organizations", new { labelName = "hViewOrganizations" }),
                                                              Html.Resource("Core, organizations"),
                                                              Model.Item.ViewOrganizations ?? new List<Organization>(), true)%>
                    <br /> 
                </td>
            </tr>
            <% var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
                var user = HttpContext.Current.User;
                var statusUser = authorizationService.IsAllAccessUser(user) || user.IsInRole(Role.Admin);
           %>
            <tr id="tr-Editable" <%= !statusUser ? "hidden" : ""%>>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Editable") %>
                </td>
                <td class="tcolumna2">
                    <%=Html.Resource("Core, Roles")%>:
                    <%=Html.ModalPopup<Role, Guid>("hEditRoles", Url.Action("ShowPopupRolesPermissions", "Roles", new { labelName = "hEditRoles" }),
                                                Html.Resource("Core, roles"),
                                                Model.IsNew() ?
                                                new List<Role>() : Model.Item.EditRoles.Where(x => !x.Hidden), true)%>
                    <br /> 
                   <%=Html.Resource("Core, Users")%>:
                   <%=Html.ModalPopup<User, Guid>("hEditUsers", Url.Action("ShowPopupUsers", "Users", new { labelName = "hEditUsers" }),
                                                      Html.Resource("Core, users"),
                                                      !Model.IsNew()
                                                          ? Model.Item.EditUsers.Where(x => !x.Hidden)
                                                          : new List<User>(), DialogTypeResult.Label, true)%>
                    <br /> 
                   <%=Html.Resource("Core, Organizations")%>: 
                   <%=Html.ModalPopup<Organization, Guid>("hEditOrganizations", Url.Action("ShowPopupOrganizations", "Organizations", new { labelName = "hEditOrganizations" }),
                                                              Html.Resource("Core, organizations"),
                                                              Model.Item.EditOrganizations ?? new List<Organization>(), true)%>
                   <br />
                </td>
            </tr>
           
            <tr id="tr-Criterios">
                <td class="tcolumna1" style="width: 100px;">Criterios</td>
                <td class="tcolumna2">  <%=Html.Resource("Core, ThatHave")%>
                <%=Html.DropDownList("operator", new SelectList(Model.Operators, "Key", "Value", Model.Item.Operator))%>
                <%=Html.Resource("Core, FollowingCriterias")%>:</td>
            </tr>    
        </table>
        <div id="Busquedaavanzada">

            <%Html.RenderAction("ShowCriteriaTable", "Search", Model.CriteriaTableRouteValues); %>
        </div>
        <table class="grid">
            <%
                if (!Model.IsNew() && string.IsNullOrEmpty(Model.ReportId))
                {%>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, SearchResults")%>:
                </td>
                <td class="tcolumna2">
                    <a href="javascript:<%=string.Format("myRedirect('{0}','{1}&savedSearchId={2}')",Url.Action("AdvancedSearch","Search"),Model.CompleteUrl,Model.Item.Id) %>"
                        title="<%=Html.Resource("Core, GotoEntity",Html.Resource("Core, SearchResults"))%>">
                        <%=Html.Resource("Core, GotoEntity", Html.Resource("Core, SearchResults"))%></a>
                </td>
            </tr>
            <% } %>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <% if (string.IsNullOrEmpty(Model.ReportId))
           { %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List", "SavedSearches", new {author = this.ViewContext.HttpContext.User.Identity.Name}))) %>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <% }else{ %>
        <%= Html.Button("SaveAndGoToReport", Html.Resource("AboxReport, GenerateReport"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("ReportPreview", "AboxReports", new {id = Model.ReportId, area = "AboxReport", goToPreview = true,ReCalculate=true})))%>
        <% } %>
        <%= Html.ActionLink(Html.Resource("Core, Cancel"),"List","SavedSearches") %>
        <!--cambiar si se desea que por default esten ocultos los filtros avanzados-->
        <!--<a href="#" onclick="moreFilter();" id="More">Ver filtros avanzados</a>-->
        <a href="#" onclick="moreFilter();" id="More">Ocultar filtros avanzados</a>
    </div>
    <%
        }%>
</asp:Content>
