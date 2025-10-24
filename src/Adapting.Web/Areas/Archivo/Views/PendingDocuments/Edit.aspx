<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentFormViewModel>" %>

<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
    <%= Html.Include().Scripts(new[] { "ui.datepicker-es.js", "EditFunctions.js", "TabFunctions.js", "PopupLib.js", "ListFunctions.js", "SwfUploadFunctions.js" }).Join().Compress().Render()%>
    <script type="text/javascript">
        function viewAndEditMethod(url) {
            $("#form").attr("action", url);
            $("#form").submit();
        }
   
    </script>
</asp:Content>
<asp:Content ID="ContentEditDocumentHeader" ContentPlaceHolderID="LocationWrapper"
    runat="server">
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Folder, false) %>
    </div>
    <% if (Model.IsNew())
       {
           Html.RenderPartial("Document", "DocumentNewHeader", Model);
       }
       else
       {
           Html.RenderPartial("Document", "DocumentHeader", Model.Item);
       }%>
</asp:Content>
<asp:Content ID="ContentEditDocument" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("Save", "Documents", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {
    %>
    <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.Hidden("currentFolder", Model.Item.Folder != null ? Model.Item.Folder.Id : Guid.Empty) %>
    <%= Html.Hidden("fileTempName", Model.FileTempName) %>
    <%= Html.Hidden("versionSerieId", Model.Item.VersionSerieId) %>
    <%= Html.Hidden("versionLabel", Model.Item.VersionLabel) %>
    <%= Html.Hidden("versionDetail", Model.Item.VersionDetail) %>
    <%= Html.Hidden("latestVersion", Model.Item.IsActiveVersion) %>
    <%= Html.Hidden("isDraft", Model.Item.IsDraft) %>
    <%= Html.Hidden("Holder", Model.Holder != null ? Model.Holder.Id.ToString() : "") %>
    <%= Html.Hidden("formNew", Model.IsFormNew) %>
    <%= Html.Hidden("hSaveAndContinue") %>
    <%= Html.CustomFieldTabs(Model.Item.EntityType, Model.Item, true) %>
    <% if (!Model.IsNew())
       { %>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%} %>
    <%  Html.RenderPartial("DocumentEdit", Model); %>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("selectedTab",Model.SelectedTab)%>
        <%= Html.SubmitButton("saveCloseButton", Html.Resource("Core, Save"), new { onclick = "javaScript:SubmitFormWithSwfUpload(\'" + Model.ActionToRedirect + "\',this,\'" + MessageType.Info + "\',\'" + Html.Resource("Core, WaitUploadingFile") + "\');" })%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue"), new { onclick = "$(this).attr(\'disabled\', true);$(\"#hSaveAndContinue\").val(\"true\");" + string.Format("SubmitFormWithSwfUpload(\'{0}\',this,\'{1}\',\'{2}\');", string.Empty, MessageType.Info, Html.Resource("Core, WaitUploadingFile")) })%>
        <% if (!Model.IsNew() && Model.ShowViewAndEdit)
           { %>
        <%= Html.Button("ViewAndEdit", Html.Resource("Core, ViewAndEdit"), HtmlButtonType.Submit, string.Format("javaScript:viewAndEditMethod(\'{0}\');", Url.Action("ViewAndEditFlash", new { Id = Model.Item.Code })))%>
        <%} %>
        <%= Html.ActionLink(Html.Resource("Core,BackTo", Html.Resource("Document, Browser").ToLower()),Model.Item.Parent!=null&& Model.Item.Parent.GetType()==typeof(CaseFolder)?"CaseFolderExplore": "Explore", "Browser", new { Id = Model.Item.Parent != null ? ((StaticContent)Model.Item.Parent).Code : string.Empty }, new { })%>
    </div>
    <%} %>
    <div id="PopupFolderSelection" title="Seleccione una carpeta">
    </div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta">
    </div>
    <div id="PopupViewAndEdit" title="Edite el documento">
    </div>
    <script type="text/javascript">

        $(document).ready(function () {
            $('#Popupkeywords').bind('dialogopen', function () {
                $("#Popupkeywords").dialog('option', 'width', 450);
                $('#Popupkeywords').dialog('option', 'position', 'center');
            });

        });
    </script>
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
