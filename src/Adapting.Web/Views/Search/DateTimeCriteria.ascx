<%@ Import Namespace="Adapting.Core.Web.Models.Search" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<DateTimeCriteriaModel>" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<tr id="tr-<%=Model.Name%>">
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
        <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator), new { Class = "updateInput" })%>
        <%
            if (Model.SelectedOperator == OperatorSearchType.Between)
            {%>
                <%= Html.DateTimePicker("value_" + Model.Name, Model.InitDate)%>
                <%=Html.Resource("Core, To") %>
                <%= Html.DateTimePicker(string.Format("value_{0}_to", Model.Name), Model.EndDate)%>
            <% }
            else
            {
                if (Model.SelectedOperator == OperatorSearchType.Relative)
                {%>
                    <%=Html.DropDownList("operator_relative_" + Model.Name, new SelectList(Model.RelativeOperators ?? new Dictionary<OperatorRelativeSearchType, string>(), "Key", "Value", Model.SelectedRelativeOperator), new { Class = "updateInput" })%>
                    <%if (Model.SelectedRelativeOperator == OperatorRelativeSearchType.In ||
                          Model.SelectedRelativeOperator == OperatorRelativeSearchType.DaysAgo ||
                          Model.SelectedRelativeOperator == OperatorRelativeSearchType.InLessThan ||
                          Model.SelectedRelativeOperator == OperatorRelativeSearchType.InMoreThan ||
                          Model.SelectedRelativeOperator == OperatorRelativeSearchType.LessThanDaysAgo ||
                          Model.SelectedRelativeOperator == OperatorRelativeSearchType.MoreThanDaysAgo)
                      {%>
                            <%=Html.NumberBox(string.Format("value_days_{0}",Model.Name),Model.Days,
                                                                                "$('#Buscar').click(function(e){if($('.numberBoxZone .input-validation-error').length){alert(\"" + Html.Resource("Core, NumberBoxButtonValidateMessage") + "\");e.preventDefault();}})")%>
                            <%=Html.Resource("Core, Days") %>
                    <%}
                      else if (Model.SelectedRelativeOperator == OperatorRelativeSearchType.Between)
                    {%>
                        <%=Html.DropDownList("operator_between_relative_" + Model.Name, new SelectList(Model.RelativeBetweenOperators ?? new Dictionary<OperatorRelativeSearchType, string>(), "Key", "Value", Model.SelectedRelativeBetweenOperator))%>
                        <%= Html.TimePicker(string.Format("value_time_{0}", Model.Name), Model.InitTime != null ? Model.InitTime.Value.ToString("HH:mm") : "00:00")%>
                        <%=Html.Resource("Core, To") %>
                        <%=Html.DropDownList("operator_between_to_relative_" + Model.Name, new SelectList(Model.RelativeBetweenToOperators ?? new Dictionary<OperatorRelativeSearchType, string>(), "Key", "Value", Model.SelectedRelativeBetweenToOperator), new { Class = "updateInput" })%>
                        <% if (Model.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.Today ||
                               Model.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.Yesterday || Model.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastMonday ||
                               Model.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastTuesday || Model.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastWednesday ||
                               Model.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastThursday || Model.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastFriday ||
                               Model.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastSaturday || Model.SelectedRelativeBetweenToOperator == OperatorRelativeSearchType.LastSunday)
                        {%>
                            <%= Html.TimePicker(string.Format("value_time_{0}_to", Model.Name), Model.EndTime != null ? Model.EndTime.Value.ToString("HH:mm") : "23:59")%>    
                        <%
                        }%>
                    <%
                    }%>
                <%
                }else
                {%>
                    <%= Html.DateTimePicker("value_" + Model.Name,(object) ((Model.InitDate!=null)?Model.InitDate.Value.ToShortDateString():string.Empty))%>
                <%}
            }%>
    </td>
</tr>
