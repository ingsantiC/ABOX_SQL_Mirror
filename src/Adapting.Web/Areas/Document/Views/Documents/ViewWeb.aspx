<%@ Import Namespace="Adapting.Document.Models" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ViewFlash.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentFormViewModel>" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleDocument" runat="server">
    <div style="display: table">
    <h1>
        <%= Html.Resource("Document, Document") %>: <%= Model.Item == null ? string.Empty : Model.Item.Name %>
    </h1>
</div>
     <%= Html.ImageActionLink(Url.Content("~/Content/Images/download.png"), Html.Resource("Core, Download"), "GetFile", "Documents", Html.Resource("Core, Download"), new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel })%>
     <%= Html.ActionLink(Html.Resource("Core, Download"), "GetFile", "Documents", new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel }, null)%>
     <%= Html.ImageActionLink(Url.Content("~/Content/Images/return.png"), Html.Resource("Core, Returntab"), "Show", "Documents", Html.Resource("Core, Returntab"), new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel }) %>
     <%= Html.ActionLink(Html.Resource("Core, Returntab"), "Show", "Documents", new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel }, new {style="margin-right: 10px;"}) %>
     <br/>
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
        <script type="text/javascript">
            $(document).ready(function () {
                $('#framehtm').contents().find('body').html($('#TextContent').html());
            });
        </script>

        <div id="TextContent" style="display:none;">
            <pre><%= Model.PlainTextViewAndEdit %></pre>
        </div>

        <div align="center" id="plainText_doc">
            <iframe id="framehtm"  width="100%" height="550" frameborder="1" align="middle"></iframe>
        </div>
</asp:Content>


