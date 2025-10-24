<%@ Import Namespace="Adapting.Core.Web.Models"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.CriteriaModel>" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>

<td class="tcolumna1">
    <%=Html.Hidden("criterions" + Model.criteria, Model.criteria, new { Name = "criterions" })%>
    <%=Model.CriteriaName%>
</td>
<td class="tcolumna2">
    <%=Html.DropDownList("operator_" + Model.criteria, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator ?? ""))%>

<%if (Model.Property == typeof(DateTime))
  {%>

    <span id="dvValue_<%=Model.criteria %>">
        <%= Html.DatePicker("value_" + Model.criteria, string.IsNullOrEmpty(Model.SelectedValue) ? DateTime.Now.AddDays(-15).ToShortDateString(): Model.SelectedValue.Split('_')[0])%>
        <%=Html.Resource("Core, To") %>

    <%= Html.DatePicker("value_" + Model.criteria + "_to", string.IsNullOrEmpty(Model.SelectedValue) ? DateTime.Now.ToShortDateString() : Model.SelectedValue.Split('_')[1])%>
</span>
<%}
  else
  {%>

    <span id="dvValue_<%=Model.criteria %>">
        <%=Html.TextBox("value_" + Model.criteria,Model.SelectedValue)%>
    </span>

<%}
%>
    (<a href="#" onclick="javascript:DeleteCriteria('<%=Model.criteria %>');return false"><%=Html.Resource("Core, Delete") %></a>)
</td>
<%= new ScriptContainer(Html.ViewContext.HttpContext).ToString() %>