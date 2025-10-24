
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.ExportModelNotEntityBase<Adapting.Core.Portal.ActionMenuEntry, Guid>>" %>
<%@ Import Namespace="Adapting.Core.Portal" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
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
                        column.For(p => p.Module).Named(Html.OrderbyLink(Html.Resource("Core, Module"), "Module"));
                        column.For(p => Html.Resource(p.Module + ", " + p.ControllerName)).Named(Html.Resource("Core, Controller"));
                        column.For(p => Html.Resource(p.Module + ", " + p.ActionName)).Named(Html.Resource("Core, Action")); 
                        column.For(p => Html.ActionLink(p.Name.SingleString, "Edit", "MenuEntries", new { Id = p.Id, area = "Network", parentId = p.Parent != null ? p.Parent.Id+"" : "" }, new { })).Encode(false).Named(Html.Resource("Document, Title"));
                        column.For(p => p.Parent!=null?p.Parent.Name.SingleString:"").Named(Html.OrderbyLink(Html.Resource("Core, Parent"), "Parent"));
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
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, MenuEntries"), false, false)%>
    <%  } %>
</div>
<br />
