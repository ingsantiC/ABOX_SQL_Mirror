<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Metadata" %>

<script type="text/javascript" src="<%= Url.Content("~/Content/javascript/adapting.organization.filter.js") %>"></script>
<script type="text/javascript" src="<%= Url.Content("~/Content/javascript/adapting.common.js") %>"></script>
<script type="text/javascript">

    var organizationfilter = adapting.organization.filter;
    var url = AppConfig.baseUrl + "Users/GetOrganizationsFilter";

    $(document).ready(function () {
        var checkSetUserAtTheContentCreationTimeElement = $('#UserMinValue'),
            checkSetUserAtTheContentCreationTime = checkSetUserAtTheContentCreationTimeElement.val() == '<%=UserField.SetUserAtTheContentCreationTimeKeyword %>';
        $('#SetUserAtTheContentCreationTime').attr('checked', checkSetUserAtTheContentCreationTime);
        $('#SetUserAtTheContentCreationTime').change(function () {
            $('#UserDefaultValue').val('');
            $('#UserMinValue').val('');
            if ($(this).attr("checked")) {
                $('#UserLinkTypes').hide();
                $('#UserMinValue').val('<%=UserField.SetUserAtTheContentCreationTimeKeyword %>');
            }
            else {
                $('#UserLinkTypes').show();
            }
        }).change();

        $('[name^="save"][name$="Button"]').mouseenter(function () {

            var value = "";
            if ($("#UserTypeMaxValue").children("option:selected").val() != "") {
                value = "u_"+$("#UserTypeMaxValue").children("option:selected").val();
            }
            if ($("#organization").val() != "") {
                if (value === "") {
                    value = "o_"+$("#organization").val();
                } else {
                value = value + ",o_" + $("#organization").val();
                }
            }
            
            $("#UserMaxValue").val(value);
        });
    });

    $("#organizationFilter").live("input", function () {
        if ($("#organizationFilter").val() == "") {
            $("#organization").val("");
        } else {
            organizationfilter.onReady(url);
        }
    });
</script>
<div>
    <table class="grid">
        <tr id="tr1">
            <td class="tcolumna1">
                <%=Html.Resource("Core, DefaultValue") %>
            </td>
            <td class="tcolumna2">
                <%=Html.CheckBox("SetUserAtTheContentCreationTime", false)%> <%=Html.Resource("Core, SetEntityAtTheContentCreationTimeP",Html.Resource("Core, User").ToLower())%>
                <%=Html.Hidden("UserMinValue", Model.Item.MinValue)%>
                <br />
                <span id="UserLinkTypes">
                    <%=UserField.DefaultValuePopup(Html, Url, Model.Item.DefaultValue, ((UserField)Model.Item).GetUserTypeIdFilter(), ((UserField)Model.Item).GetOrganizationIdFilter())%>
                    <%=Html.ValidationMessage("UserLinkDefaultValue")%>
                </span>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Core, Organization") %>
            </td>
            <td class="tcolumna2">
                <%=Html.TextBox("organizationFilter",((UserField)Model.Item).GetOrganizationNameFilter())%>
                <%= Html.Hidden("organization",((UserField)Model.Item).GetOrganizationIdFilter()) %>
                <%= Html.Hidden("UserMaxValue","") %>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Core, UserType") %>
            </td>
            <td class="tcolumna2">
                <%=Html.DropDownList("UserTypeMaxValue",new SelectList(UserField.RootUserTypes,"Id","Name.SingleString",((UserField)Model.Item).GetUserTypeIdFilter()),Html.Resource("Core, UserType"))%>
            </td>
        </tr>
    </table>
</div>
