<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Document.FilterTags.DocumentFilterTag>" %>

<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Document.Domain" %>

    <script type="text/javascript">

        $(document).ready(function () {

            $("#ClearDocumentType").click(function () {

                var strNone = '<%=Html.Resource("Core, All") %>';

                $("#txthDocumentTypeId").text(strNone);
                $("#hDocumentTypeId").val("");

                return false;
            });
        });
    </script>

<tr>
    <td class="tcolumna1">
        <label for="filterString">
            <%= Html.Resource("Document, DocumentType") %></label>
    </td>
    <td class="tcolumna2">
       <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "DocumentTypes", new { area = "Document" }), Html.Resource("Core, SelectType"), Model.GetEntityType(), "720", "500")%>
       &nbsp;
       <%=Html.ActionLink(string.Format("({0})", Html.Resource("Core, Clear")), "Show", "Documents", new { }, new { id = "ClearDocumentType" })%>
    </td>
</tr>
<tr>
    <td class="tcolumna1">
        <%= Html.Label(Html.Resource("Document, Mode"))%>
    </td>
    <td class="tcolumna2">
        <%= Html.RadioButton("mode", DocumentRegistryMode.In, Model.Mode == DocumentRegistryMode.In)%>
        <%=Html.Resource("Document, In")%>
        <%= Html.RadioButton("mode", DocumentRegistryMode.Out, Model.Mode == DocumentRegistryMode.Out)%>
        <%=Html.Resource("Document, Out")%>
        <%= Html.RadioButton("mode", DocumentRegistryMode.Normal, Model.Mode == DocumentRegistryMode.Normal)%>
        <%=Html.Resource("Document, Normal")%>
    </td>
</tr>
