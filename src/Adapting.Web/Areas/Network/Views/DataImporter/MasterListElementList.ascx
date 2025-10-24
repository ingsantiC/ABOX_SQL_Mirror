<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Models" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<ExportModelNotEntityBase<Adapting.Core.Metadata.MasterListElement,Int32>>" %>
<div id="ListContent">
    <%
        if (Model.Items != null)
        {%>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, MasterListElement"),true, false)%>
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
                             column.For(p => p.Value.SingleString).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Value"), "Value"));
                             column.For(p => p.Code).Named(Html.OrderbyLink(Html.Resource("Core, Code"), "Code"));
                             column.For(p => p.MasterList == null ? string.Empty : p.MasterList.Name).Named(Html.Resource("Core, MasterList"));
                             column.For(p => p.ChildList == null ? string.Empty : p.ChildList.Name).Named(Html.Resource("Core, AsociatedList"));
                         })
                     .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, MasterListElement").ToLower())))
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
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, MasterListElement"), false, false)%>
    <%} %>
</div>
<br />
