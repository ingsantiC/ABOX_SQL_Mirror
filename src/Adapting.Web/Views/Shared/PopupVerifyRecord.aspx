<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" %>

<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Core.Web.Models" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>


<asp:Content ContentPlaceHolderID="ContentBody" ID="BodyContent" runat="server">
    <form id="verifyRecord" action="#">
        <%=Html.Resource("Core, File") %> XML:<br />
        <% Html.RenderPartial("Document", "DragAndDropUploader", new UploadFileFormViewModel());%>
        <%=Html.Hidden("FolderSelect") %>
        <script type="text/javascript">
            $("div#dropzoneJs").get(0).dropzone.hiddenFileInput.style.zIndex = 1002;
            $("form#verifyRecord").attr("action", AppConfig.baseUrl + "Document/Folders/VerifyRecordByFile");
        </script>
    </form>
</asp:Content>
