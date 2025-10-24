<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Metadata" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<script type="text/javascript">
    $(document).ready(function () {
        var firstTime = true,
            noneLabel = '<%= Html.Resource("Core, None")%>';
        var dato = $('#OrganizationDefaultValue').val();
        var checkSetOrganizationAtTheContentCreationTimeElement = $('#OrganizationMinValue'),
            checkSetOrganizationAtTheContentCreationTime = checkSetOrganizationAtTheContentCreationTimeElement.val() == '<%=OrganizationField.OrganizationAtTheContentCreationTimeKeyword %>';
        $('#SetOrganizationAtTheContentCreationTime').attr('checked', checkSetOrganizationAtTheContentCreationTime);
        $('#SetOrganizationAtTheContentCreationTime').change(function () {
            if (!firstTime) {
                $('#OrganizationDefaultValue').val('');
                $('#OrganizationMinValue').val('');
            }
            if ($(this).attr("checked")) {
                $('#txtOrganizationDefaultValue').text(noneLabel);
                $('#SuppierFieldDefaultValueSpan').hide();
                $('#OrganizationMinValue').val('<%=OrganizationField.OrganizationAtTheContentCreationTimeKeyword %>');
            }
            else {
                $('#SuppierFieldDefaultValueSpan').show();
            }
            firstTime = false;
        }).change();
    });
</script> 
<div>
    <table class="grid">
        <tr id="trDefaultValue">
            <td class="tcolumna1">
                <%=Html.Resource("Core, DefaultValue") %>
            </td>
            <td class="tcolumna2">
                <%=Html.CheckBox("SetOrganizationAtTheContentCreationTime", false)%> <%=Html.Resource("Core, SetEntityAtTheContentCreationTimeP",Html.Resource("Core, Organization").ToLower())%>
                <%=Html.Hidden("OrganizationMinValue", Model.Item.MinValue)%>
                <br />
                <span id="SuppierFieldDefaultValueSpan">
                    
                    <%=OrganizationField.DrawDefaultValuePopup(Html, Url, Model.Item.MinValue !=OrganizationField.OrganizationAtTheContentCreationTimeKeyword?Model.Item.DefaultValue:string.Empty, Model.Item.MaxValue)%>

                    <%=Html.ValidationMessage("OrganizationDefaultValue")%>
                </span>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1">
                <%=Html.Resource("Core, OrganizationType") %>
            </td>
            <td  class="tcolumna2">
                <%=Html.TreeDropDownList<EntityTypeBase>(OrganizationField.RootOrganizationTypes, x => x.Id, x => x.Name, "OrganizationMaxValue", Model.Item.MaxValue, Html.Resource("Core, AllOrganizationTypes"))%>
            </td>
        </tr>
    </table>
</div>
