<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Core.Web.Models.Search"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<MetadataCriteriaModel>" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>
<tr id="tr-<%=Model.Name%>">
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
        <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator))%>
        <%=Html.TextBox(string.Format("value_{0}",Model.Name),Model.SelectedValue)%>
        <%=Html.HelpTooltip("MetadataSearchHelp", 0)%>
        <%=Html.ValidationMessage(Model.Name) %>
    </td>
</tr>

