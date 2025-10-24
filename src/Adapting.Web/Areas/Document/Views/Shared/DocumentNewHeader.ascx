<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Document.Models.DocumentFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Common.Util" %>


<%=Html.Hidden("mainFileId", Model.FileTempId) %>

<div id="Datosdocumento">
    <div id="imagendocumento">
        <%= Html.FileImageActionLink(Model.Item.MainFile, "GetFile", "Documents", new { area = "Document", fileTempId = Model.FileTempId, version = Model.Item.VersionLabel }, false)%>
    </div>
    <% if (Model.Item.Mode != DocumentRegistryMode.Normal)
       {%>
        <div title="abox <%= Model.Item.Mode %>" class="<%= Model.Item.Mode == DocumentRegistryMode.In ? "entrada" : "salida" %>" id="Cunyo"></div>
    <%}%>
   
    <div id="datodocumento2">
        <%= Model.Item.Code%>
        <% if (Model.Id != Guid.Empty && DocumentSettings.Current.HasVersions && ((DocumentType)Model.Item.EntityType).Versionable)
           { %>
        <span>v.
            <%= Model.Item.VersionLabel%>
            <% if (!Model.Item.IsActiveVersion)
               { %>
            &nbsp;(Versión no activa)<%} %>
        </span>
        <% } %>
        
        <% if (GlobalSettings.Current.AvailableCultures.Count() > 1)
           {%>
            <span><%=Html.DisplayLanguageName(Model.Item.Language)%></span>
        <% }%>
           
    </div>
    <div id="datodocumento3">
        <% if (Model.Item.MainFile != null)
           { %>
        <ul>           
            <li>
                <%= Html.ActionLink(string.IsNullOrEmpty(Model.Item.MainFile.Name) ? "File" : Model.Item.MainFile.Name.Shorten(30), "GetFile", "Documents", new { area = "Document", fileTempId = Model.FileTempId, version = Model.Item.VersionLabel }, null)%>
            </li>
            <li>(<%= Model.Item.MainFile.Size.ParseFileSize()%>)</li>
        </ul>
        <%}
           else
           { %>
                Anexo principal pendiente de asignación
        <%} %>
    </div>
</div>

