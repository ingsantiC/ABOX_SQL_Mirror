<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Core.Web.Models.Search.AuthorCriteriaModel>" %>

<%@ Import Namespace="Adapting.Common.Lucene" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<tr id="tr-<%=Model.Name%>">
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
       <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator), new { Class = "updateAuthorInput" })%>

       <%if (Model.SelectedOperator != OperatorSearchType.Current)
         {%>

           <% if (Model.SelectedOperator == OperatorSearchType.Someone)
              {%>
                <%=Html.ModalPopup<User, Guid>("hUsers",
                                                      Url.Action("ShowPopupUsers", "Users", new {Area = "Network"}),
                                                      Html.Resource("Core, users"), Model.SelectedUsers,
                                                      DialogTypeResult.Label, x => x.FullName)%>      
            <% } %>
           <% else %>
           <%{%>
                <%=Html.ModalPopup<User, Guid>("hUsers",
                                                      Url.Action("ShowPopupUsers", "Users",
                                                                 new {singleResult = true, Area = "Network"}),
                                                      Html.Resource("Core, users"), Model.SelectedUsers,
                                                      DialogTypeResult.Label, x => x.FullName)%>      
           <% }%>
              &nbsp;
       <%=Html.ActionLink(string.Format("({0})", Html.Resource("Core, Clear")), "Show", "Users", new { }, new { id = "ClearAuthorCriteria" })%> 
         <%}%>

       

    </td>
</tr>
    <script type="text/javascript">

        $(document).ready(function () {

            $("#ClearAuthorCriteria").click(function () {

                var strNone = '<%=Html.Resource("Core, None") %>';

                $("#txthUsers").text(strNone);
                $("#hUsers").val("");

                return false;
            });

            $(".updateAuthorInput").change(function () {
                var strNone = '<%=Html.Resource("Core, None") %>';

                $("#txthUsers").text(strNone);
                $("#hUsers").val("");

                $("#update").val("true");
                $("#form").submit();
            });
        });
    </script>