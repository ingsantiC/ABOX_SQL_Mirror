<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models" %>
<%@ Import Namespace="Adapting.GenericSqlCodeGenerator.Domain" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<ExportModelNotEntityBase<Evaluator,Guid>>" %>
<div id="ListContent">
    <%
        if (Model.Items != null )
        {
            IEnumerable<Evaluator> evaltotal = Enumerable.Empty<Evaluator>();
            if (!string.IsNullOrEmpty(Model.Evaluator))
            {
                 evaltotal = Model.Items.Where(x => x.CodeGenerator != null && x.CodeGenerator.Id == Guid.Parse(Model.Evaluator));
            }else{
                 evaltotal = Model.Items;
            }%>
            

    <%=Html.ExtendedPager(evaltotal.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("GenericXmlCodeGenerator, Evaluators"),true, false)%>
    <div class="Caccioneslistado">
        <div class="Caccionesmultiples">
            <%=Html.Button("DownloadSelectedFileButton", Html.Resource("Core, ExportSelected"), HtmlButtonType.Button, "javaScript:DownloadFile('true');")%>
            <%=Html.Button("DownloadFileButton",Html.Resource("Core, ExportAll"),HtmlButtonType.Button,"javaScript:DownloadFile('false');") %>
        </div>
        <div class="Caccionesindependientes">
        </div>
    </div>
    <%
        Html.Grid(evaltotal.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
           .Columns(column =>
                    {
                        column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                        column.For(p => Html.ActionLink(p.Name, "Show", "Evaluators", new { Id = p.Id, area = "GenericSqlCodeGenerator" }, new{})).Encode(false).Named(Html.OrderbyLink<Evaluator>(Html.Resource("Document, Title"), x => x.Name));
                        column.For(p => p.Mode2 ); 
                        column.For(p => p.FolderCode ); 
                        column.For(p => p.TypeCode );
                        column.For(p => p.Clase ); 
                        column.For(p => p.Separator );
                        column.For(p => p.ModeIn );
                        column.For(p => p.ModeOut );
                        column.For(p => p.ModeNormal );
                        column.For(p => p.ModeHistorical );
                        column.For(p => p.Reset );
                    })
           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, Evaluator").ToLower())))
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
    <%=Html.ExtendedPager(evaltotal.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("GenericXmlCodeGenerator, Evaluators"), false, false)%>
    <%  } %>
</div>
<br />
