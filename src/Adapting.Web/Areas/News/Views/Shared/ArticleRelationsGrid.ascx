<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.News.Models.ArticleRelationListViewModel>" %>
<%
    Html.Grid(Model.GridItems.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
    .Columns(column =>
    {
        column.For(p => Html.CheckThis(p.Article.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
        column.For(p => Html.EditViewLink(p.Article.Title.ToString(Thread.CurrentThread.CurrentCulture.Name), "Show", "Edit", "Articles", new { Id = p.Article.Code })).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Encode(false).Named(Html.OrderbyLink<ContentRelation>(Html.Resource("Document, Title"), x => x.Position.ToString()));
        column.For(
                    p =>
                    p.IsBidirecctional
                        ? Html.Image(Url.Content("~/Content/Images/bidirectionallink.png"),Html.Resource("Document, Bidirectional"))
                        : Html.Image(Url.Content("~/Content/Images/unidirectionallink.png"),Html.Resource("Document, Unidirectional"))
                  ).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);        
        
        // Muestra icono si el documento esta archivado          
        column.For(p => Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.Article.IsArchived).Encode(false);
        
        column.For(p => p.Article.Code).Named(Html.OrderbyLink<ContentRelation>(Html.Resource("Core, Code"), x => x.Target.Code));
        column.For(p => p.Article.EntityType.Name.SingleString).Named(Html.OrderbyLink<Document>(Html.Resource("Document, DocumentType"), x => x.EntityType.Name.SingleString));
       
        column.For(p => Html.ParseDate(p.Article.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
    })
    .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFoundInDocument", Html.Resource("Document, Relations").ToLower())))
    .Render();
%>

