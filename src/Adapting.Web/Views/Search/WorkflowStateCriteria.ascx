<%@ Import Namespace="System.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Models.Search" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<WorkflowStateCriteriaModel>" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<% if(Model.States != null)
    {%>
        <script type="text/javascript">
            $(document).ready(function () {
                var states = <% = Html.Raw(Json.Encode(Model.States.SelectedValue)) %>;
                states.forEach(function(state) {
                    $('#value_WorkflowState > option[value=' + state + ']').attr("selected","selected");
                });

            });
        </script>
    <%
     }
%>
<tr id="tr-<%=Model.Name%>">
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
        <%=Html.DropDownList(string.Format("drw{0}", Model.Name), new SelectList(Model.Workflows, "Id", "Name.SingleString", Model.SelectedWorkflow != null ? Model.SelectedWorkflow.Id.ToString() : ""), Html.Resource("Core, SelectEntity", Html.Resource("Core, Workflow")), new { Class = "updateInput" })%>
        <%
            if (Model.States != null)
            {%>
                <%=Html.Resource("Core, The").ToLower() %>
                <%=Html.Resource("Core, WorkflowState").ToLower()%>
                <%=Html.Resource("Core, Is").ToLower()%>
                
                <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator))%>
                
                <%=Html.ListBox(string.Format("value_{0}", Model.Name), Model.States, Html.Resource("Core, SelectEntity", Html.Resource("Core, WorkflowState")))%>
        
        <% } %>
        <%=Html.HelpTooltip("WorkflowStateSearchHelp", 0)%>
    </td>
</tr>
