<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Document.Models.Search.FolderCriteriaModel>" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>

<tr id="tr-<%=Model.Name%>">
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
        <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator))%>
        <%--<%=Html.ModalPopupWithUniqueResult<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelection", "Folders", new { id =Model.SelectedFolder!=null? Model.SelectedFolder.Id:Guid.Empty, newMode=  false , Area="Document"}), "Selección de carpeta ", Model.SelectedFolder, "250", "400")%>--%>
         <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelectionWithFilter", "Folders",
                                                       new { id = Model.SelectedFolder != null ? Model.SelectedFolder.Id : Guid.Empty, newMode = false ,Area="Document", popupHolderSelector = false, allowOnlyFolders = true, SimpleCaseFolderResult = true, prefix = "hFolderId", popupName = "hFolderId" }),
                                                                    "Selección de carpeta ", Model.SelectedFolder, "900", "400")%>
        &nbsp;
        <%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Show", "Folder", new { }, new { id = "ClearFolderCriteria" })%>
    </td>
</tr>
<script type="text/javascript">

    $(document).ready(function () {

        $("#ClearFolderCriteria").click(function () {

            var strNone = '<%=Html.Resource("Core, None") %>';

            $("#txthFolderId").text(strNone);
            $("#hFolderId").val("");

            return false;
        });

    });
</script>
