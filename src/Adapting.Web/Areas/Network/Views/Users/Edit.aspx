<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Controllers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Membership.UserFormViewModel>" %>

<asp:Content ID="ContentUserHead" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),
                        Url.Content("~/Content/Javascript/EditFunctions.js"),
                        Url.Content("~/Content/Javascript/jquery-ui-treeview.js"),
                        Url.Content("~/Content/Javascript/TabFunctions.js"),
                        Url.Content("~/Content/JavaScript/jquery.tooltip.min.js"),
                        Url.Content("~/Content/Javascript/PopupLib.js"),
                        Url.Content("~/Content/Javascript/FormMetadataEvents.js")) %>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#treeview").treeview({ animated: "fast" });

            $("#ChangeUserTypeLink").click(function () {
                alert('<%=Html.Resource("Messages, ChangeUserTypeWarning") %>');
                $(this).hide();
                $("#CurrentUserTypeLabelValue").hide();
                $("#userTypeContent").show();
                $("#changeUserTypeButton").show();

                return false;
            });
            
            //Esto xq cuando viene código en vez de guid no lo selecciona
            document.getElementById("userType").value = "<%= Model.Item.UserType == null ? "" : Model.Item.UserType.Id.ToString()%>";
        });

        function DeletePhotoUser(userId, message) {
            if (confirm(message)) {
                $.post('/Users/DeleteUserPhoto/' + userId);
                $('#userPhoto').remove();
                $('#photoUser').empty();
                $('#photoUser').append('<input type="file" id="photo" name="photo"  />');
            }
        }

    </script>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div id="Previsualizar">
        <a href="#" class="vermas">
            <%=Html.Resource("Core,Preview") %></a>
    </div>
    <%
        using (Html.BeginForm("Save", "Users", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {
    %>
    <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.Hidden("previousState", Model.Item.Enabled) %>
    <%= Html.Hidden("content", Model.Item.Content) %>
    <%= Html.Hidden("quickNew", Model.IsNew()) %>
    <%= Html.CustomFieldTabs(Model.Item.UserType, Model.Item.Content, true)%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <% if (GlobalSettings.Current.HasUserTypes)
               { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "UserType", Html.Resource("Core, userType"))%>
                </td>
                <td class="tcolumna2">
                    <% if (Model.IsNew())
                       { %>
                    <%= Html.DropDownList("userType", 
                        new SelectList(Model.UserTypes, "Id", "Name.SingleString"), "Tipo genérico",
                                                new { onchange = string.Format("ChangeType(this.id,'{0}');", Url.Action("SelectUserType")) })%>                   
                    <% }
                       else
                       { %>
                       
                    <%= Model.Item.UserType.Name.SingleString %>
                    <%= Html.Hidden("userType", Model.Item.UserType == null ? UserType.RootId : Model.Item.UserType.Id.ToString()) %>
                    
                    <% } %>
                    <%= Html.ValidationMessage("userType")%>
                </td>
            </tr>
            <% } %>
               
           
            <tr>
                <td class="tcolumna1">
                    <strong>
                        <%=Html.Label(Model.Item, "UserName", Html.Resource("Core, Username"))%></strong>
                </td>
                <td class="tcolumna2">
                    <% // No permitimos cambiar el código de usuario (motivos: auditoria, IPrincipal)
                    if (Model.IsNew())
                    {%>
                    <%=Html.UniqueCodeTextbox("UserName", Model.Item.UserName ?? "",
                                                 Url.Action("IsUsernameAvailable", "Users",
                                                            new {oldUsername = Model.Item.UserName ?? ""}),
                                                 Html.S("InvalidCode"), new {size = "30"})%>
                    <%=Html.ValidationMessage("UserName", new {id = "errorMsg"})%>
                    <%=Html.HelpTooltip("UserNameHelp", 0)%>
                    <%
                    }
                    else
                    {%>
                        <strong>
                            <%=Model.Item.UserName%></strong>
                        <%=Html.Hidden("UserName", Model.Item.UserName)%>
                    <%
                    }%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "LastName", Html.Resource("Core, lastName"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("lastName", Model.Item.LastName ?? "", new {size = "60", maxlength = "255"})%>
                    <%=Html.ValidationMessage("lastName")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "FirstName", Html.Resource("Core, firstName"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("firstName", Model.Item.FirstName ?? "", new {size = "60", maxlength = "255"})%>
                    <%=Html.ValidationMessage("firstName")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Photo", Html.Resource("Core, Photo"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.ShowImageWithDeleteLink(Model.Item.Photo, Adapting.Network.NetworkModule.UserPhotoRepository,
                                                   "Users", "DeleteUserPhoto", Model.Item.Id.ToString(),
                                                   " " + Html.Resource("Core, DeletePhoto"), Model.Item.UserName,
                                                   new Guid(Adapting.Core.Membership.User.DefaultPhotoId), "Network",
                                                   string.Empty)%>
                    <input type="file" id="photo" name="photo" value="<%=Model.Item.Photo%>" size="60"/>
                    (Máx. 300 kb)
                    <%=Html.ValidationMessage("photo")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Email", Html.Resource("Core, email"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("email", Model.Item.Email ?? "", new {size = "60", maxlength = "255"})%>
                    <%=Html.ValidationMessage("email")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Password", Html.Resource("Core, password"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.Password("password",
                                    Model.IsNew() ? string.Empty : Adapting.Core.Membership.User.DefaultPassword,
                                    new {size = "30"})%>
                    <%=Html.ValidationMessage("password")%>
                    <%=Html.HelpTooltip("PasswordHelp", 0, true, "PasswordHelp",
                                       Html.Resource("Helps, PasswordHelp", GlobalSettings.Current.PasswordMinLength,
                                                     GlobalSettings.Current.PasswordMaxLength))%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "confirmPassword", Html.Resource("Core, ConfirmPassword"))%>
                    *
                </td>
                <td class="tcolumna2">
                    <%=Html.Password("confirmPassword",
                                    Model.IsNew() ? string.Empty : Adapting.Core.Membership.User.DefaultPassword,
                                    new {size = "30"})%>
                    <%=Html.ValidationMessage("confirmPassword")%>
                    <%=Html.HelpTooltip("ConfirmPasswordHelp", 0)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label("GeneratePassword", Html.Resource("Core, GeneratePassword"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("CanGeneratePassword", new { onclick="GenerateCode(this)"})%>
                    <%=Html.HelpTooltip("GeneratePasswordHelp", 0)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "ExpirationOptions", Html.Resource("Core, ExpirationOptions"))%>
                </td>
                <td class="tcolumna2">

                    <%=Html.DropDownList("expirationOption", Model.ExpirationOptions)%>

                </td>
            </tr>
            <tr <%= string.IsNullOrEmpty(Model.Item.ExpirationOption) || Model.Item.ExpirationOption == "Date" ? string.Empty : "hidden" %> id="tr_ExpirationLogOnDate">
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "ExpirationLogOnDate", Html.Resource("Core, LogOnExpirationDate"))%>
                </td>
                <td class="tcolumna2">
                    <%
                    if (Model.IsNew())
                    {
                        Model.Item.LogOnExpirationDate = GlobalSettings.Current.PasswordExpirationDays == 0
                                                             ? (DateTime?)null
                                                             : DateTime.Now.AddDays(GlobalSettings.Current.PasswordExpirationDays);
                    }%>
                    <%=Html.DateTimePicker("logOnExpirationDate",
                                      Model.Item.LogOnExpirationDate == null
                                                      ? Model.Item.LogOnExpirationDate
                                          : Model.Item.LogOnExpirationDate.Value)%>
                    <%=Html.ValidationMessage("logOnExpirationDate")%>
                </td>
            </tr>
            <tr <%= Model.Item.ExpirationOption == Model.IntervalDay ? string.Empty : "hidden" %> id="tr_<%= Model.IntervalDay%>">
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Interval", Html.Resource("Core, Interval"))%>
                </td>
                <td class="tcolumna2">
                    <%=Model.DrawHtmlInterval(Model.IntervalDay, Model.Item.ExpirationIntervalNumber)%>
                </td>
            </tr>
            <tr <%= Model.Item.ExpirationOption == Model.IntervalMonth ? string.Empty : "hidden" %> id="tr_<%= Model.IntervalMonth%>">
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Interval", Html.Resource("Core, Interval"))%>
                </td>
                <td class="tcolumna2">
                    <%=Model.DrawHtmlInterval(Model.IntervalMonth, Model.Item.ExpirationIntervalNumber)%>
                </td>
            </tr>
            <tr <%= Model.Item.ExpirationOption == Model.IntervalYear ? string.Empty : "hidden" %> id="tr_<%= Model.IntervalYear%>">
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Interval", Html.Resource("Core, Interval"))%>
                </td>
                <td class="tcolumna2">
                    <%=Model.DrawHtmlInterval(Model.IntervalYear, Model.Item.ExpirationIntervalNumber)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "DeactivationDate", Html.Resource("Core, DeactivationDate"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.DateTimePicker("deactivationDate",
                                      Model.Item.DeactivationDate == null
                                                      ? Model.Item.DeactivationDate
                                          : Model.Item.DeactivationDate.Value)%>
                    <%=Html.HelpTooltip("DeactivationDateHelp", 0)%>
                    <%=Html.ValidationMessage("deactivationDate")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                     <%=Html.Label(Model.Item, "LoginMode", Html.Resource("Core, LoginMode"))%>
                </td>
                <td>
                    <div style="width: 30%;">
                        <%=Html.Hidden("membershipProviders_hide",Model.Item.MembershipProviders) %>
                        <%=Model.DrawHtmlDropDownList("membershipProviders",Model.Item.MembershipProviders) %>
                    </div>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Label(Model.Item, "defaultLanguage", Html.Resource("Core, language"))%>:
                </td>
                <td class="tcolumna2">
                    <%=Html.DropDownList("defaultLanguage", Model.AvailableLanguages)%>
                </td>
            </tr>            
            <%if (!Model.IsExcludedLicenseUser)
{%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Enabled", Html.Resource("Core, State"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("enabled", Model.Item.Enabled)%>
                    <%=Html.Resource("Core, Active")%>
                    <%=Html.ValidationMessage("enabled")%>
                </td>
            </tr>
            <%
}%>            
            <%
    if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner))
    {
            %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "IsProtected", Html.Resource("Core, Protected"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("isProtected", Model.Item.IsProtected)%>&nbsp;
                    <%=Html.HelpTooltip("IsProtectedHelp", 0)%>
                </td>
            </tr>
            <%
    }%>

    <%if (Model.Item.UserType == null || !Model.Item.UserType.IsPassive)
              { %>
            <%
                 if (Model.Roles.Count > 0)
                 {
            %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Roles, "Name", Html.Resource("Core, Roles"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.ModalPopup<Role, Guid>("roles", Url.Action("ShowPopupRoles", "Roles", new { userType = Model.Item.UserType == null ? UserType.RootId : Model.Item.UserType.Id.ToString() }), Html.Resource("Core, roles"), Model.Item.Roles.Where(x => !x.Hidden))%>
                    <br />
                    <%=Html.ValidationMessage("roles")%>
                    <% //=Html.Hidden("hRoles", Model.Item.Roles.Where(x => x.Hidden).ToList().ToIdList()) %><% // contiene roles ocultos del usuario %>
                </td>
            </tr>
            <%
    }
             }

              if (Model.Organizations.Count > 0 && GlobalSettings.Current.HasOrganizations)
              {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Organizations")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ModalPopup<Organization, Guid>("hOrganizations", Url.Action("ShowPopupOrganizations", "Organizations"), Html.Resource("Core, organizations"), Model.Item.Organizations)%>
                    <br />
                    <%=Html.ValidationMessage("organizations")%>
                </td>
            </tr>
            <%}

            if (Model.UserGroups.Count > 0 && GlobalSettings.Current.HasUserGroups)
            {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, UserGroups")%>:
                    <%=Html.ValidationMessage("listUserGroups")%>
                </td>
                <td class="tcolumna2">
                    <%--<%= Html.CheckBoxList((IList)Model.UserGroups, (IList)Model.Item.UserGroups, "idUserGroup", "listUserGroups")%>--%>
                    <%=Html.CheckBoxList("userGroups", Model.UserGroups, Model.Item.UserGroups)%>
                </td>
            </tr>
            <%}%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, receiveNotifications")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.CheckBox("allowMailing", Model.Item.AllowMailing) %>
                    <%= Html.Resource("Core, ReceiveNotificationsAccount") %>
                </td>
            </tr>
            
            <%  if ((User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner)) && !Model.IsNew())
                {%>
                    <tr>
                        <td class="tcolumna1">
                            <%= Html.Label(Model.Item, "EulaAccepted", Html.Resource("Core, EulaAccepted")) %>
                        </td>
                        <td class="tcolumna2" moredetails="Core/AccessLog/GetAccessLogInfo">
                            <%= Html.CheckBox("isEulaAccepted", Model.Item.IsEulaConfirmed) %>
                            <% if (Model.Item.IsEulaConfirmed && Model.Item.EulaConfirmedIdLog != 0)
                               { %>
                            <%= Html.Image("~/Content/Images/help.png", new {Id = Model.Item.EulaConfirmedIdLog}) %>
                            <% } %>
                        </td>
                    </tr>
                <%
                }%>
                <tr>
                    <td class="tcolumna1"></td>
                    <td class="tcolumna2">
                        <%= Html.CheckBox("sendInfoToUser", Model.Item.AllowInfoToUser) %>
                        <%= Html.Resource("Core, sendInfoToUser") %>
                    </td>
                </tr>
        </table>
    </div>
<%if (Model.IsExcludedLicenseUser)
{%>
    <%=Html.Hidden("enabled", Model.Item.Enabled)%>  
    <%
}%>
    <%= Html.CustomFields(Model.Item.UserType, Model.Item.Content, true)%>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("selectedTab", Model.SelectedTab)%>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List")))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <%= Html.ActionLink<UsersController>(x => x.List(null), Html.Resource("Core, Cancel"))%>
    </div>
    <%}%>
    <script type="text/javascript">


        function GenerateCode(e) {
            let pass = $('input[id="password"]').val()
            let confiPass = $('input[id="confirmPassword"]').val()
            if (pass == "" && confiPass == "") {
                if ($(e).is(':checked')) {
                    $("#ajaxLoader").show();
                    $.ajax({
                        type: 'POST',
                        url: AppConfig.baseUrl + "Core/Users/GenerateCode",
                        completed: $("#ajaxLoader").hide(),
                        cache: false,
                        success: function (data) {
                            $('input[id="password"]').val(data)
                            $('input[id="confirmPassword"]').val(data)
                        },
                        error: function () {
                            alert('Surgio un error');
                        }
                    })
                }
            } else {
                alert("Elimine las contraseñas para generar una aleatoria");
                $(e).attr('checked', false);
                return;
            }
        }

        window.addEventListener("load", function () {
            form.IntervalDay.addEventListener("keypress", soloNumeros, false);
            form.IntervalMonth.addEventListener("keypress", soloNumeros, false);
            form.IntervalYear.addEventListener("keypress", soloNumeros, false);
            form.expirationOption.addEventListener("change", changeOption, false);
            showOrHideElements(form.expirationOption.value);
        });

        //Solo permite introducir numeros.
        function soloNumeros(e) {
            var key = window.event ? e.which : e.keyCode;
            if (key < 48 || key > 57) {
                e.preventDefault();
            }
        }

        function changeOption() {
            showOrHideElements(this.value);
        }

        function showOrHideElements(value) {
            let trIntervalMonth = document.getElementById('tr_IntervalMonth');
            let trIntervalDay = document.getElementById('tr_IntervalDay');
            let trIntervalYear = document.getElementById('tr_IntervalYear');
            let trExpirationLogOnDate = document.getElementById('tr_ExpirationLogOnDate');

            switch (value) {
                case "IntervalDay":
                    trIntervalDay.removeAttribute("hidden");
                    trIntervalMonth.setAttribute("hidden", "");
                    trIntervalYear.setAttribute("hidden", "");
                    trExpirationLogOnDate.setAttribute("hidden", "");
                    break;
                case "IntervalMonth":
                    trIntervalMonth.removeAttribute("hidden");
                    trIntervalDay.setAttribute("hidden", "");
                    trIntervalYear.setAttribute("hidden", "");
                    trExpirationLogOnDate.setAttribute("hidden", "");
                    break;
                case "IntervalYear":
                    trIntervalYear.removeAttribute("hidden");
                    trIntervalMonth.setAttribute("hidden", "");
                    trIntervalDay.setAttribute("hidden", "");
                    trExpirationLogOnDate.setAttribute("hidden", "");
                    break;
                case "Date":
                    trExpirationLogOnDate.removeAttribute("hidden");
                    trIntervalMonth.setAttribute("hidden", "");
                    trIntervalYear.setAttribute("hidden", "");
                    trIntervalDay.setAttribute("hidden", "");
                    break;
                default:
                    trExpirationLogOnDate.removeAttribute("hidden");
                    trIntervalMonth.setAttribute("hidden", "");
                    trIntervalYear.setAttribute("hidden", "");
                    trIntervalDay.setAttribute("hidden", "");
                    break;
            }
        }

        var target;


        $(function () {
            var providers = '<%=Model.MembershipProviders %>';
            if (providers) {
                var arrayProviders = JSON.parse(providers).providers;

                $("#membershipProviders").ejDropDownList({
                    dataSource: arrayProviders,
                    fields: { text: "name", value: "code" },
                    showCheckbox: true,
                    width: "100%",
                    change: "Check",
                    watermarkText: "Seleccione un Membership Provider",
                    multiSelectMode: "visualmode",
                });

                target = $('#membershipProviders').data("ejDropDownList");
            }
        });

        function Check(args) {
            membershipProviders_hide.value = membershipProviders.value;
        }
    </script>

	<script type="text/javascript">

				$(document).ready(function () {

					$(".schema_table").css("width", "170vh");
					$(".schema_table").css("position", "relative");
					$(".schema_table").css("overflow", "auto");
					
				});

	</script>
</asp:Content>
