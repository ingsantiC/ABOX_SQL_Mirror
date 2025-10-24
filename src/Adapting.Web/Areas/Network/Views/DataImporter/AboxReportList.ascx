<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models" %>
<%@ Import Namespace="Adapting.AboxReport.Domain" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<ExportModelNotEntityBase<AboxReport,Guid>>" %>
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
                        column.For(p => Html.ActionLink(p.Code, "Show", "AboxReport", new { Id = p.Id, area = "AboxReport" }, new { })).Encode(false).Named(Html.Resource("AboxReport, Code"));
                        column.For(p => Html.Label(p.AboxReportType.Code)).Encode(false).Named(
                            Html.Resource("AboxReport, AboxReportType"));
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
