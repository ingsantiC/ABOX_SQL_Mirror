<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ViewAndEdit.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentFormViewModel>" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleDocument" runat="server">
    <h1>
        <%= Html.Resource("Document, Document") %>:
        <%= Model.Item == null ? string.Empty : Model.Item.Name %>
    </h1>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="Annex" runat="server">
    
    <script type="text/javascript">
        $(document).ready(function() {
            var myPDF = new PDFObject({
                url: "<%= Url.Action("GetPdf", "File", new RouteValueDictionary(new{id=Model.Item.MainFile.Id, area="Network"})) %>",
                width: "510px",
                height: "490px",
                pdfOpenParams: { view: 'FitH', navpanes: '0', toolbar: '1', pagemode:'thumbs' }
            }).embed("pdf_doc");
        });
    </script>

    <style type="text/css">
        #pdf_doc object
        {
            z-index: 0;
        }
        
        #pdf_doc
        {
            z-index: 0;
        }
    </style>

    <%if (System.IO.File.Exists(this.ViewContext.HttpContext.Request.MapPath(string.Format("~/Data/Document/{0}", Model.Item.MainFile.Path))))
    {%>
        <div id="pdf_doc">
            <a href="<%= Url.Action("GetPdf", "File", new RouteValueDictionary(new{id=Model.Item.MainFile.Id, area="Network"})) %>">Descargar PDF</a>
        </div>
    <%}%>

</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="MainContent" runat="server">
    
    <%using (Html.BeginForm("Save", "Documents", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
    {%>

    <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.Hidden("fileTempId", Model.FileTempId) %>
    <%= Html.Hidden("fileTempName", Model.FileTempName) %>
    <%= Html.Hidden("versionSerieId", Model.Item.VersionSerieId) %>
    <%= Html.Hidden("versionLabel", Model.Item.VersionLabel) %>
    <%= Html.Hidden("versionDetail", Model.Item.VersionDetail) %>
    <%= Html.Hidden("latestVersion", Model.Item.IsActiveVersion) %>
    <%= Html.Hidden("hSaveAndContinue") %>

    <%= Html.Hidden("Holder", Model.Holder) %>
    <%= Html.Hidden("caseFolderId", Model.CaseFolderId) %>
    <%= Html.Hidden("caseFolderElementId", Model.CaseFolderElementId) %>

    <%= Html.CustomFieldTabsWithComments(Model.Item.EntityType, Model.Item, true)%>
    
    <% if (!Model.IsNew())
    {%>
        <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%}%>
   
    <% Html.RenderPartial("DocumentEdit"); %>
   
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <% if (Model.CanEditContent)
        { %>
            <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action(Model.Item.Parent != null && Model.Item.Parent.GetType() == typeof (CaseFolder) ? "CaseFolderExplore" : "Explore", "Browser", new {Id = Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty}))) %>
            <%= Html.Button("saveContinueButton", Html.Resource("Core, SaveAndContinue"), HtmlButtonType.Submit, string.Format("saveCloseMethod(\'{0}\');$(\"#hSaveAndContinue\").val(\"true\");", Url.Action("ViewAndEdit", "Documents", new {Id = Model.Item.Id}))) %>
     <% } %>
        <%= Html.ActionLink(Html.Resource("Core, Cancel"),"Show","Documents",new {Id=Model.Item.Code}, new {}) %>
        
        
        <% if (Model.CancelAction != null)
           {%>
       <%= Html.ActionLink(Model.CancelAction.ActionName, Model.CancelAction.Action,
                                                   Model.CancelAction.RouteValues) %>
    <% } %>
    </div>

    <%}%>

</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
