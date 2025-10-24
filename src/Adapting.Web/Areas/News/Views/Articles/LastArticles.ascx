<%@ Import Namespace="Adapting.News.Domain" %>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.News.Models.ArticleListViewModel>" %>
<table>
    <tr>
        <td>
            <h1>
                <%//=Html.Resource("News, LatestArticles", Model.Category.Name)%></h1>
            <div id="noticias">
                <%
                    if (Model.Items.Count() > 0)
                    {
                        foreach (Article article in Model.Items.Take(Model.ListInfo.PageSize))
                        {%>
                <div class="noticia">
                    <div class="imagennoticia">
                    </div>
                    <div class="fechanoticia">
                        <%=article.PublishDate.Value.ToShortDateString() %>
                    </div>
                    <div class="titularnoticia">
                        <%= Html.ActionLink(article.Title.SingleString, "Show", "Articles", new { Id = article.Id }, null)%>
                    </div>
                </div>
                <% }
                    }

                %>
            </div>
            <div id="vermas">
                <%=Html.ActionLink(Html.Resource("News, ShowPublished"), "ListPublished", "Articles")%>
            </div>
        </td>
    </tr>
</table>
