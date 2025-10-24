<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<DocumentAnnexListViewModel>" %>
<%
    Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
        .Columns(column =>
                     {
                         column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                         column.For(p => Html.FileImageActionLink(p, "GetFile", "File", new { area = "Network", id = p.Id, repository = p.RepositoryName })).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
                         column.For(p => Html.EditViewLink(p.Name, "Show", "Edit", "DocumentAnnexes", new { Id = p.Id, itemId = Model.Document.Code, version = Model.Document.VersionLabel }, !Model.Document.IsRecord)).Encode(false).Named(Html.OrderbyLink<File>(Html.Resource("Core, Name"), x => x.Name));
                         if (Model.Document.IsRecord)
                         {
                            column.For(p => Model.GetRecord(Html, Url, p, Model.Document.IsRecord)).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
                         }
                         column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                         column.For(p => p.Size.ParseFileSize()).Named(Html.OrderbyLink(Html.Resource("Core, Size"), "Size"));
                         column.For(p => p.Description).Named(Html.OrderbyLink(Html.Resource("Core, Description"), "Description"));
                     })
                     .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFoundInDocument", Html.Resource("Document, Annexes").ToLower())))
                     .Render();
%>