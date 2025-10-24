<%@ Import Namespace="Adapting.Network.Models"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<CriteriaModel>" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>

<td class="tcolumna1">
    <%=Html.Hidden("criterions" + Model.criteria, Model.criteria, new { Name = "criterions" })%>
    <%=Model.CriteriaName%>
</td>
<td class="tcolumna2">
    <%=Html.DropDownList("operator_" + Model.criteria, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator ?? ""))%>
    <span id="dvValue_<%=Model.criteria %>">
        <%=Html.DropDownList("value_" + Model.criteria, new SelectList(Model.Values, "Key", "Value", Model.SelectedValue ?? ""), Html.Resource("Core, SelectEntity",Html.Resource("Core, UserGroup")))%>
    </span>(<a href="#" onclick="javascript:DeleteCriteria('<%=Model.criteria %>');return false"><%=Html.Resource("Core, Delete") %></a>)
</td>
