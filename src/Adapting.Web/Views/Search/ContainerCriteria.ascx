<%@ Import Namespace="Adapting.Core.Web.Models.Search" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Archivo.Models.Search.ContainerCriteriaModel>" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>
<tr id="tr-<%=Model.Name%>">
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
        <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator))%>
        <%=Html.DropDownList(string.Format("value_{0}", Model.Name), new SelectList(Model.Documents, "Id", "Name", Model.Documents != null ? Model.SelectedDocument.Id.ToString() : ""), Html.Resource("Core, SelectEntity",Html.Resource("Core, Organization")))%>
    </td>
</tr>