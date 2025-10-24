<%@ Import Namespace="Adapting.Document.Models" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ViewFlash.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentFormViewModel>" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleDocument" runat="server">
    <div style="display: table">
    <h1>
        <%= Html.Resource("Document, Document") %>: <%= Model.Item == null ? string.Empty : Model.Item.Name %>
    </h1>

		 <%= Html.ImageActionLink(Url.Content("~/Content/Images/download.png"), Html.Resource("Core, Download"), "GetFile", "Documents", Html.Resource("Core, Download"), new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel })%>
		 
         <%= Html.ActionLink(Html.Resource("Core, Download"), "GetFile", "Documents", new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel }, new {style="margin-right: 10px;"})%> 
		 
		 <%= Html.ImageActionLink(Url.Content("~/Content/Images/return.png"), Html.Resource("Core, Returntab"), "Show", "Documents", Html.Resource("Core, Returntab"), new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel })%>
		 
         <%= Html.ActionLink(Html.Resource("Core, Returntab"), "Show", "Documents", new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel }, new {style="margin-right: 10px;"})%> 
			
</div>
     <br/>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
     <style type="text/css" media="screen"> 
			html, body	{ height:100%; }
			body { margin:0; padding:0; overflow:auto; }
        </style> 
    <div id="office_doc" align="center">
        <% if (Model.CreatedByForm)
           { %>
        <iframe src='<%= ("https://view.officeapps.live.com/op/embed.aspx?src=" + Uri.EscapeDataString(Url.Action("GetFileWithoutAuth", "File", new {id = Model.Item.MainFile.Id, repository = "Document", tempAuthentication = Model.AuthorName, onlyShow = true, area = "Network"}, Request.Url.Scheme)) + "&wdStartOn=1&wdPrint=1&wdEmbedCode=0") %>' width='50%' height='700px' frameborder='0'></iframe>
        <% }
           else
           { %>
        <iframe src='<%= ("https://docs.google.com/viewer?url=" + Uri.EscapeDataString(Url.Action("GetFileWithoutAuth", "File", new {id = Model.Item.MainFile.Id, repository = "Document", tempAuthentication = Model.AuthorName, onlyShow = true, area = "Network"}, Request.Url.Scheme)) + "&embedded=true") %>' width='70%' height='700px' frameborder='0'></iframe>
        <% } %>
    </div>
   
</asp:Content>


