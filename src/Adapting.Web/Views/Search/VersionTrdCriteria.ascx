<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.Search.VersionTrdCriteriaModel>" %>

<%@ Import Namespace="Adapting.Common.Lucene" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<tr id="tr-<%=Model.Name%>">
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
       <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator))%>
         <% var ListOptions=CaseFoldersController.TrdVersionlist(true); %>
     
           <%=Html.DropDownList(string.Format("value_{0}",Model.Name),ListOptions,Html.Resource("Core, None")) %>
     </td>
</tr>