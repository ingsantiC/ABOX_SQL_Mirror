<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Web.Models.Search" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<OrganizationsCriteriaModel>" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>

<tr id="tr-<%=Model.Name%>">
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
        <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator))%>
        <!--%=Html.DropDownList(string.Format("value_{0}", Model.Name), new SelectList(Model.Organizations, "Id", "Name", Model.SelectedOrganization != null ? Model.SelectedOrganization.Id.ToString() : ""), Html.Resource("Core, SelectEntity",Html.Resource("Core, Organization")))%-->
        
        <%=Html.ModalPopup<Organization, Guid>("parentId", Url.Action("ShowPopupOrganizations", "Organizations", new { area = "Network", singleResult = true, labelName="parentId" }),  Html.Resource("Core, organizations"), new List<Organization> { Model.SelectedOrganization })%>
        <%=Html.Hidden(string.Format("value_{0}", Model.Name))%>     
        &nbsp;
        <%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "ShowPopupOrganizations", "Organizations", new { }, new { id = "ClearOrganizationCriteria" })%>
    </td>
</tr>

<script type="text/javascript">

    $(document).ready(function () {

        var strNone = '<%=Html.Resource("Core, None") %>';

        <%if(Model.SelectedOrganization == null)
        {%>
            $("#txtparentId").text(strNone);
        <%}else{%>
            $("#txtparentId").text('<%=Model.SelectedOrganization.Name%>');
        <%}%>
        

        $("#ClearOrganizationCriteria").click(function () {
            
            $("#txtparentId").text(strNone);
            $("#parentId").val("");
            $("#value_<%=Model.Name%>").val("");

            return false;
        });
        
        $("#form").submit(function () {
            
            $("#value_<%=Model.Name%>").val($("#parentId").val());

        });
        
    })


</script>