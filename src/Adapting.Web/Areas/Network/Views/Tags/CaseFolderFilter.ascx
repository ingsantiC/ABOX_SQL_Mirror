<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Document.FilterTags.CaseFolderFilterTag>" %>

<%@ Import Namespace="Adapting.Core.Metadata" %>


    <script type="text/javascript">

        $(document).ready(function () {

            $("#ClearCaseFolderType").click(function () {

                var strNone = '<%=Html.Resource("Core, All") %>';

                $("#txthCaseFolderTypeId").text(strNone);
                $("#hCaseFolderTypeId").val("");

                return false;
            });
        });
    </script>


<tr>
    <td class="tcolumna1">
        <label for="filterString">
            <%= Html.Resource("Document, CaseFolderType") %></label>
    </td>
    <td class="tcolumna2">
        <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hCaseFolderTypeId", Url.Action("ShowPopupCaseFolderTypeSelection", "CaseFolderTypes", new {area="Document"}), Html.Resource("Core, SelectType"), Model.CaseFolderType,"740", "500")%>
         &nbsp;
       <%=Html.ActionLink(string.Format("({0})", Html.Resource("Core, Clear")), "Show", "CaseFolders", new { }, new { id = "ClearCaseFolderType" })%>
    </td>
</tr>

