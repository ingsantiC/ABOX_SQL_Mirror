<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.Search.ModeCriteriaModel>" %>

<%@ Import Namespace="Adapting.Common.Lucene" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Domain" %>

<tr id="tr-<%=Model.Name%>">
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
       <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator))%>

      <% var listItems = new List<SelectListItem>
          {
              new SelectListItem() { Text = Html.Resource("Document, In"), Value=DocumentRegistryMode.In.ToString() },
              new SelectListItem() { Text = Html.Resource("Document, Normal"), Value=DocumentRegistryMode.Normal.ToString() },
              new SelectListItem() { Text = Html.Resource("Document, Out"), Value=DocumentRegistryMode.Out.ToString() }
          };%>
           <%=Html.DropDownList(string.Format("value_{0}",Model.Name),listItems,Html.Resource("Core, None")) %>
     </td>
</tr>