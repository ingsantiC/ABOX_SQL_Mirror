<%@ Import Namespace="Adapting.Core.Web.Models.Search"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<StringCriteriaModel>" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<tr id="tr-<%=Model.Name%>">
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
        <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator))%>
        <%=Html.TextBox(string.Format("value_{0}",Model.Name),Model.SearchString)%>
        <%=Html.HelpTooltip(string.Format("StringSearchHelp_{0}",Model.Name), 0, true, "StringSearchHelp"+Model.Name)%>
    </td>
</tr>

