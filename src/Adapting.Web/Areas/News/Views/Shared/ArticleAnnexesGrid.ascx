<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.News.Models.ArticleAnnexListViewModel>" %>
<%@ Import Namespace="Adapting.News" %>
<%
    Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
        .Columns(column =>
                     {
                         column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll().ToString()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                         column.For(p => Html.FileImageActionLink(p, "GetFile", "File", new { area = "Network", id = p.Id, repository = NewsModule.NewsRepository })).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
                         column.For(p => Html.EditViewLink(p.Name, "Show", "Edit", "ArticleAnnexes", new { Id = p.Id, itemId = Model.Article.Code })).Encode(false).Named(Html.OrderbyLink<File>(Html.Resource("Core, Name"), x => x.Name));
                         column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                         column.For(p => p.Size.ParseFileSize()).Named(Html.OrderbyLink(Html.Resource("Core, Size"), "Size"));
                         column.For(p => p.MimeType).Named(Html.OrderbyLink(Html.Resource("Core, MimeType"), "MimeType"));
                     })
                     .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFoundInDocument", Html.Resource("Document, Annexes").ToLower())))
                     .Render();
%>

