<%@ Import Namespace="Adapting.Core.Web.Models.Search" %>


<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<RolesCriteriaModel>" %>

<%@ Import Namespace="Adapting.Common.Lucene" %>

<tr id="tr-<%=Model.Name%>" >
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
        <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator))%>
        <%=Html.DropDownList(string.Format("value_{0}", Model.Name), new SelectList(Model.Roles, "Id", "Name", Model.SelectedRole != null ? Model.SelectedRole.Id.ToString() : ""), Html.Resource("Core, SelectEntity",Html.Resource("Core, Role")))%>
    </td>
</tr>
