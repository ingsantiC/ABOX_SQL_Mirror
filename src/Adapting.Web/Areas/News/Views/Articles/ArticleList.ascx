<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.News.Models.ArticleListViewModel>" %>

<%@ Import Namespace="Adapting.News" %>
<%@ Import Namespace="Adapting.News.Domain"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Common.Util" %>

<%
        Html.Grid(Model.PagedItems)
            .Columns(column =>
                         {
                             column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                             column.For(p => Html.EditViewLink(p.Title.SingleString, "Show", "Edit", "Articles", new { Id = p.Code }, Model.CanEditArticles)).Encode(false)
                                 .Named(Html.OrderbyLink<Article>(Html.Resource("Core, Name"), x => x.Title.SingleString));
                             column.For(p => Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsArchived).Encode(false);
                             column.For(p => p.Code).Named(Html.Resource("News, Code"));
                             column.For(p => p.Category).Named(Html.Resource("News, Category"));
                             if (NewsSettings.Current.HasArticleWorkflow)
                             {
                                 column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Named(Html.OrderbyLink<Article>(Html.Resource("Core, State"), x => x.WorkflowState, "article")).CellCondition(p => !string.IsNullOrEmpty(p.WorkflowState));
                             }
                             column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "PublishDate"));
                             
                             column.For(p =>p.PublishDate==null? string.Empty : Html.ParseDate(p.PublishDate.Value)).Named(Html.OrderbyLink(Html.Resource("News, PublishDate"),"PublishDate"));
                         })
                         .Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, Articles")))
                         .Render();
           %>  
         
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Document, Documents"), true, Model.Filter.IsActive)%>
