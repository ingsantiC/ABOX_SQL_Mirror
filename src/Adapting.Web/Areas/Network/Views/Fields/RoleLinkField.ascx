<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Web.Metadata" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>


<script type="text/javascript" src="<%= Url.Content("~/Content/javascript/adapting.organization.filter.js") %>"></script>
<script type="text/javascript" src="<%= Url.Content("~/Content/javascript/adapting.common.js") %>"></script>
<script type="text/javascript">

    var organizationfilter = adapting.organization.filter;
    var url = AppConfig.baseUrl + "Users/GetOrganizationsFilter";

    $(document).ready(function () {
        var mainFieldName = "DefaultValueT",
            rolesAtTheContentCreationTimeKeyword='<%=RoleLinkField.RolesAtTheContentCreationTimeKeyword %>',
            RolesAtTheContentCreationTimeValue = $('#RoleLinkDefaultValue'),
            checkSetRolesAtTheContentCreationTime = RolesAtTheContentCreationTimeValue.val() == '<%=RoleLinkField.RolesAtTheContentCreationTimeKeyword %>';

        var dato=$('#RoleLinkDefaultValue').val();
        $('[name^="save"][name$="Button"]').mouseenter(function () {
            if(RolesAtTheContentCreationTimeValue.val()!=rolesAtTheContentCreationTimeKeyword){
                createValueToSave_RoleLinkField(mainFieldName,'RoleLinkDefaultValue');
            }
            var roles = $("#roles").val().split(',');
            var listRoles = "";
            roles.forEach(function(role) {
                if (role != "") {
                
                    if (listRoles === "") {
                        listRoles = "r_" + role;
                    } else {
                        listRoles = listRoles + ";r_" + role;
                    }
                }
            });
            var value = $("#RoleLinkMinValueUserType").val() + ";" + listRoles;
            if (value.startsWith(";")) {
                value = value.substring(1);
            }
            if (value.endsWith(";")) {
                value = value.slice(0, -1);
            }
            $("#RoleLinkMinValue").val(value);

            var valueMax = "";
            if ($("#RoleLinkMaxValueOrgType").children("option:selected").val() != "") {
                valueMax = "t_"+$("#RoleLinkMaxValueOrgType").children("option:selected").val();
            }
            if ($("#organization").val() != "") {
                if (valueMax === "") {
                    valueMax = "o_"+$("#organization").val();
                } else {
                    valueMax = valueMax + ",o_" + $("#organization").val();
                }
            }
            if ($("#maxUsers").val() != "") {
                if (valueMax === "") {
                    valueMax = "nu_"+$("#maxUsers").val();
                } else {
                    valueMax = valueMax + ",nu_" + $("#maxUsers").val();
                }
            }

            if ($("#usersInRolelinkFilter").val() != "") {
                if (valueMax === "") {
                    valueMax = "uro_" + $("#usersInRolelinkFilter").val();
                } else {
                    valueMax = valueMax + ",uro_" + $("#usersInRolelinkFilter").val();
                }
            }
            
            $("#RoleLinkMaxValue").val(valueMax);

        });

        $('#RoleLinkMinValue').change(function () {
            if ($(this).val() != "") {
                $('#picker-target-holder-' + mainFieldName + ' >[id^="target-role"],#picker-target-holder-' + mainFieldName + ' >[id^="target-user"]').remove();
            }
        });

        $('#RoleLinkMaxValueOrgType').change(function () {
            if ($(this).val() != "") {
                $('#picker-target-holder-' + mainFieldName + ' >[id^="target-organization"]').remove();
            }
        });

        //

        $('#SetRolesAtTheContentCreationTime').attr('checked', checkSetRolesAtTheContentCreationTime);
        var rolelinkDefaultValueTmp=RolesAtTheContentCreationTimeValue.val();
        var picker_target_holder_DefaultValue_t_tmp=$("#picker-target-holder-DefaultValueT").html();
        $('#SetRolesAtTheContentCreationTime').change(function () {
            $('#RoleLinkDefaultValue').val('');
            $("#picker-target-holder-DefaultValueT").empty();
            if ($(this).attr("checked")) {
                $('#mainContainerDefaultValueT').hide();
                $('#RoleLinkDefaultValue').val('<%=RoleLinkField.RolesAtTheContentCreationTimeKeyword%>');     
            }
            else {
                $('#mainContainerDefaultValueT').show();
            }
        }).change();
        if(!checkSetRolesAtTheContentCreationTime){
            $('#RoleLinkDefaultValue').val(rolelinkDefaultValueTmp);
            $("#picker-target-holder-DefaultValueT").html(picker_target_holder_DefaultValue_t_tmp);
        }
    });

    $("#organizationFilter").live("input", function () {
        if ($("#organizationFilter").val() == "") {
            $("#organization").val("");
        } else {
            organizationfilter.onReady(url);
        }
    });

    <%=Html.DrawCommonScript() %>

</script>
<div>
    <table class="grid">
       <tr id="trUserType">
            <td class="tcolumna1">
                <%=Html.Resource("Core,UserType") %>
            </td>
            <td class="tcolumna2">
                <%=Html.DropDownUserTypes(Model.Id != 0 && !string.IsNullOrEmpty(Model.Item.MinValue) ? Model.Item.MinValue : "")%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Core, MaxUsers") %>
            </td>
            <td class="tcolumna2">
                <%=Html.TextBox("maxUsers", Model.Item.MaxValue.Contains("nu_") ? Regex.Match(Model.Item.MaxValue, @"(?<=nu_)\d+").Value : "")%>                
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Core, Organization") %>
            </td>
            <td class="tcolumna2">
                <%=Html.TextBox("organizationFilter",((RoleLinkField)Model.Item).GetOrganizationNameFilter())%>
                <%= Html.Hidden("organization",((RoleLinkField)Model.Item).GetOrganizationIdFilter()) %>
                <%= Html.Hidden("RoleLinkMaxValue","") %>
            </td>
        </tr>
        <tr id="trRoleApprov">
            <td class="tcolumna1">
                <%=Html.Resource("Core,RoleApprov") %>
            </td>
            <td class="tcolumna2">
                <%=Html.ModalPopupRolesInMetadata<Role, Guid>("roles", Url.Action("ShowPopupRoles", "Roles", new {}), Html.Resource("Core, roles"), Model.Item.MinValue)%>
                <br />
                <%=Html.ValidationMessage("roles")%>
                <%= Html.Hidden("RoleLinkMinValue",Model.Item.MinValue) %>
            </td>
        </tr>
        <tr id="trOrganizationTypes">
            <td class="tcolumna1">
                <%=Html.Resource("Core,OrganizationType") %>
            </td>
            <td class="tcolumna2">
                 <%=Html.DropDownOrganizationTypes(Model.Id != 0 && !string.IsNullOrEmpty(Model.Item.MaxValue) ? ((RoleLinkField)Model.Item).GetOrgTypeIdFilter() : "")%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                <%= string.Format("{3} {4} {0} {1} {2}", Html.Resource("Core, Roles"), Html.Resource("Core, And"), Html.Resource("Core, Organizations"), Html.Resource("Core, Users"), Html.Resource("Core, In")) %>
                <%= Html.HelpTooltip(Html.Resource("Core, HelpUsersInRolelinkFilterHelp"), 0, false,"helpUsersInRolelinkFieldFilterHelp",Html.Resource("Core, HelpUsersInRolelinkFieldFilterHelp"))%>
            </td>
            <td class="tcolumna2">
                <%=Html.UniqueCodeTextbox("usersInRolelinkFilter", Model.Item.MaxValue.Contains("uro_") ? ((RoleLinkField)Model.Item).GetRoleLinkFilterCode() : "", Url.Action("IsCodeNotAvaliable", "Fields", new{}))%>
                <%=Html.ValidationMessage("code")%>
            </td>
        </tr>
        <tr id="tr1">
            <td class="tcolumna1">
                <%=Html.Resource("Core, DefaultValue") %>
            </td>
            <td class="tcolumna2">
                <%=Html.CheckBox("SetRolesAtTheContentCreationTime", false)%> <%=Html.Resource("Core, SetEntityAtTheContentCreationTimeP",Html.Resource("Core, User").ToLower())%>
                <br />
                <div id="mainContainerDefaultValueT">
                    <%= Html.Hidden("RoleLinkDefaultValue", Model.Id != 0 && !string.IsNullOrEmpty(((RoleLinkField)Model.Item).DefaultValueRaw) ? ((RoleLinkField)Model.Item).DefaultValueRaw : "") %>
                    <span id="Cselectorpermisos" style="text-align: left;">
                        <%=Html.DrawRolePopUp("DefaultValueT","popupRoles","Core/Roles/ShowPopupRolesPermissions","role",Html.Resource("Core, Roles").ToLower(),"RoleLinkMinValue","userType") %>
                        <%=Html.DrawRolePopUp("DefaultValueT","popupUsers","Core/Users/ShowPopupUsers","user",Html.Resource("Core, Users").ToLower(),"RoleLinkMinValue","userType") %>
                        <%=Html.DrawRolePopUp("DefaultValueT", "Popuporganization", "Core/Organizations/ShowPopupOrganizations", "organization", Html.Resource("Core, Organizations").ToLower(), "RoleLinkMaxValue", "organizationType")%>
                    </span>
                    <br /><br />
                    <b><%= Html.Resource("Core, Selected") %></b>
                    <div id="Permisosseleccionados">
                        <div id="picker-target-holder-DefaultValueT" class="picker-target-list" style="min-height: 50px;min-width: 100px;">
                            <%=Html.GetRoles(Model.Item.DefaultValue,"DefaultValueT")%>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
    </table>
</div>
