<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.ExportModel<Adapting.News.Domain.Event, Guid>>" %>
<%@ Import Namespace="Adapting.News.Domain" %>
<div id="ListContent">
    <%
        if (Model.Items != null)
        {%>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, Events"),true, false)%>
    <div class="Caccioneslistado">
        <div class="Caccionesmultiples">
            <%=Html.Button("DownloadSelectedFileButton", Html.Resource("Core, ExportSelected"), HtmlButtonType.Button, "javaScript:DownloadFile('true');")%>
            <%=Html.Button("DownloadFileButton",Html.Resource("Core, ExportAll"),HtmlButtonType.Button,"javaScript:DownloadFile('false');") %>
        </div>
        <div class="Caccionesindependientes">
        </div>
    </div>
    <%
        Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
           .Columns(column =>
                    {
                        column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                        column.For(p => Html.ActionLink(p.Title.SingleString.Shorten(50), "Show", "Events", new { Id = p.Id, area = "News" }, new { })).Encode(false).Named(Html.OrderbyLink<Event>(Html.Resource("News, Title"), x => x.Title.SingleString));
                        column.For(p => Html.ActionLink(p.Article.Title.SingleString.Shorten(50), "Show", "Articles", new { Id = p.Article.Id, area = "News" }, new { })).Encode(false).Named(Html.OrderbyLink<Article>(Html.Resource("News, Article"), x => x.Title.SingleString));
                        column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime()))
                            .Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                        column.For(p => Html.ParseDate(p.DateModified.ToLocalTime()))
                            .Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
                    })
           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("News, Events").ToLower())))
           .Render();
    %>
    <div class="Caccioneslistado">
        <div class="Caccionesmultiples">
            <%=Html.Button("DownloadSelectedFileButton", Html.Resource("Core, ExportSelected"), HtmlButtonType.Button, "javaScript:DownloadFile('true');")%>
            <%=Html.Button("DownloadFileButton",Html.Resource("Core, ExportAll"),HtmlButtonType.Button,"javaScript:DownloadFile('false');") %>
        </div>
        <div class="Caccionesindependientes">
        </div>
    </div>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, Events"), false, false)%>
    <%} %>
</div>
<br />

