<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Document.Models.Search.KeywordCriteriaModel>" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Common.Lucene" %>

<tr id="tr-<%=Model.Name%>">
    <td class="tcolumna1">
        <%=Html.Resource(Model.Label) %>
    </td>
    <td class="tcolumna2">
        <%=Html.DropDownList("operator_" + Model.Name, new SelectList(Model.Operators ?? new Dictionary<OperatorSearchType, string>(), "Key", "Value", Model.SelectedOperator))%>

       <%= Html.ModalPopup<Keyword, Guid>("keywords", Url.Action("ShowKeywordsPopup", "Keywords",new{area="Document"}), Html.Resource("Document, Keywords"), Model.SelectedKeywords)%>
               &nbsp;
        <%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Show", "Keywords", new { }, new { id = "ClearKeywordCriteria" })%>

    </td>
</tr>
    <script type="text/javascript">

        $(document).ready(function () {

            $('#Popupkeywords').bind('dialogopen', function (event, ui) {
                $("#Popupkeywords").dialog('option', 'width', 450)
                $('#Popupkeywords').dialog('option', 'position', 'center');
            });

            $("#ClearKeywordCriteria").click(function () {

                var strNone = '<%=Html.Resource("Core, None") %>';

                $("#txtkeywords").text(strNone);
                $("#keywords").val("");

                return false;
            });
        });
    </script>