<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.Search.BooleanCriteriaModel>" %>

<%@ Import Namespace="Adapting.Common.Lucene" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Domain" %>

<tr id="tr-<%=Model.Name%>">
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
       <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator))%>
            <span>                  
                <%= Html.RadioButton(string.Format("value_{0}",Model.Name), "true", Model.SearchString.ToLower() == "true")%>
                <%= Html.Resource("Core, Yes") %>&nbsp;
                <%= Html.RadioButton(string.Format("value_{0}",Model.Name), "false", Model.SearchString.ToLower() == "false")%>
                <%= Html.Resource("Core, No") %>
            </span>
              &nbsp;
       <%=Html.ActionLink(string.Format("({0})", Html.Resource("Core, Clear")), "Show", "Documents", new { }, new { id = "Clear"+string.Format("value_{0}",Model.Name) })%> 
         

       

    </td>
</tr>
    <script type="text/javascript">
        $(document).ready(function () {

            $("#Clear" + '<%=string.Format("value_{0}",Model.Name)%>').click(function () {
                $("#"+'<%=string.Format("value_{0}",Model.Name)%>').attr('checked', false);
                return false;
            });
        });
    </script>