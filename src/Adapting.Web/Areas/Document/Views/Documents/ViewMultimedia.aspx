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

     <br/>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
     <style type="text/css" media="screen"> 
			html, body	{ height:100%; }
			body { margin:0; padding:0; overflow:auto; }
        </style>     
    <div id="multimedia_doc" align="center">
        <video controls autoplay>
            <source src="<%=Url.Action("GetFile","Documents", new {id=Model.Item.Id, repository="Document",area="Document", onlyShow=true})%>">
        </video>
    </div>
   
</asp:Content>


