<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.TagModel<Adapting.Archivo.Domain.Container,Guid>>" %>

<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Archivo.Domain" %>

<script type="text/javascript">
    $(document).ready(function () {
        if ($("#txthContainerTypeId").text() == "Ninguno") {
            $("#txthContainerTypeId").text("Todos");
        }
    });
</script>

<div id="ListContent">
    <%
        if (Model.Items != null)
        {%>
            <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Archivo, Containers"),true, false)%>
    
    <div class="Caccioneslistado">
        <div class="Caccionesmultiples">
          <%=Html.Button("DownloadSelectedFileButton", Html.Resource("Core, LabeledSelected"), HtmlButtonType.Button, "javaScript:DownloadFile('true');")%>
          <%=Html.Button("DownloadFileButton",Html.Resource("Core, LabelAll"),HtmlButtonType.Button,"javaScript:DownloadFile('false');") %>
        </div>

        <div class="Caccionesindependientes">
        </div>
    </div>
    <%
        Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
           .Columns(column =>
                    {
                        column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                        column.For(p => Html.EditViewLink(p.Title.SingleString, "Show", "Edit", "Containers", new { Id = p.Id, area = "Archivo" })).Encode(false).Named(Html.OrderbyLink<Container>(Html.Resource("Archivo, Containers"), x => x.Title.SingleString));
                        column.For(p => p.Name).Named(Html.Resource("Archivo, Containers"));
                        column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime()))
                            .Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                        column.For(p => Html.ParseDate(p.DateModified.ToLocalTime()))
                            .Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
                    })
           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Archivo, Containers").ToLower())))
           .Render();
    %>
 <div class="Caccioneslistado">
        <div class="Caccionesmultiples">
          <%=Html.Button("DownloadSelectedFileButton", Html.Resource("Core, LabeledSelected"), HtmlButtonType.Button, "javaScript:DownloadFile('true');")%>
          <%=Html.Button("DownloadFileButton", Html.Resource("Core, LabelAll"), HtmlButtonType.Button, "javaScript:DownloadFile('false');")%>
          </div>
          <div class="Caccionesindependientes">
          </div>
    </div>

    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Documents"), false, false)%>
    <%  } %>
</div>
<br />

