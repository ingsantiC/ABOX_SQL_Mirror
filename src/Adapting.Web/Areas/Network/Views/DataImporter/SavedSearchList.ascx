<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models" %>

<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<ExportModel<Adapting.Core.Search.SavedSearch,Guid>>" %>
<div id="ListContent">
    <%
        if (Model.Items != null)
        {%>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Documents"),true, false)%>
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
                        column.For(p => Html.ActionLink(p.Name, "Show", "SavedSearches", new { Id = p.Id, area = "Network"}, null).ToHtmlString()).Encode(false).Named(Html.OrderbyLink<Adapting.Core.Search.SavedSearch>(Html.Resource("Core, Name"), x => x.Name)).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col"));
                                column.For(p => p.Code).Named(Html.OrderbyLink(Html.Resource("Core, Code"), "Code"));
                                column.For(p => Html.Resource("Core, " + p.EntityName)).Named(Html.Resource("Core, Entity")).HeaderAttributes(new Hash(Class => "tcolumnamed"));
                                column.For(p => (p.SavedSearchCategory != null) ? p.SavedSearchCategory.Name.ToString() : "").Named(Html.Resource("Core, Category")).HeaderAttributes(new Hash(Class => "tcolumnamed"));
                                column.For(p => p.User.UserName).Named(Html.Resource("Core, UserName"));
                                column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                                column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
                    })
           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, Folders").ToLower())))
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
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Folders"), false, false)%>
    <%  } %>
</div>
<br />
