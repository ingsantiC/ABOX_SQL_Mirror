<%@ Import Namespace="Adapting.Core.Web.Models.Search"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<CultureStringCriteriaModel>" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<tr id="tr-<%=Model.Name%>">
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
        <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator))%>
        <%=Html.TextBox(string.Format("value_{0}",Model.Name),Model.SearchString)%>
        <%=Html.HelpTooltip("CultureStringSearchHelp", 0, true, "CultureStringSearchHelp"+Model.Name)%>
    </td>
</tr>

