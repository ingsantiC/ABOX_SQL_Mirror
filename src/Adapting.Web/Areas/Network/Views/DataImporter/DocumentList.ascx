<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<ExportModel<Document,Guid>>" %>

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
                        column.For(p => Html.EditViewLink(p.Title.SingleString, "Show", "Edit", "Documents", new { Id = p.Id , area="Document"})).Encode(false).Named(Html.OrderbyLink<Document>(Html.Resource("Document, Title"), x => x.Title.SingleString));
                        column.For(p => Html.Image(Url.Content("~/Content/Images/document_reference.png"), "Este documento es una referencia al documento original, que se encuentra en otra ubicación")).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(p => !string.IsNullOrEmpty(Model.ParentCode) && !p.Folder.Code.Contains(Model.ParentCode)).Encode(false);

        column.For(p => p.Folder.Title.SingleString).Named(Html.Resource("Document, Folder"));
                        column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime()))
                            .Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                        column.For(p => Html.ParseDate(p.DateModified.ToLocalTime()))
                            .Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
                    })
           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, Documents").ToLower())))
           .Render();
    %>
 <div class="Caccioneslistado">
        <div class="Caccionesmultiples">
          <%=Html.Button("DownloadSelectedFileButton", Html.Resource("Core, ExportSelected"), HtmlButtonType.Button, "javaScript:DownloadFile('true');")%>
          <%=Html.Button("DownloadFileButton", Html.Resource("Core, ExportAll"), HtmlButtonType.Button, "javaScript:DownloadFile('false');")%>
          </div>
          <div class="Caccionesindependientes">
          </div>
    </div>

    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Documents"), false, false)%>
    <%  } %>
</div>
<br />
    
