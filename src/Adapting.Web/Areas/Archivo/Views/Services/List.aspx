<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ServiceListViewModel>" %>

<%@ Import Namespace="Adapting.Document.Models" %>
<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
    <%= Html.Include().Scripts(new[] { "PopupLib.js", "ListFunctions.js" }).Join().Compress().Render()%>
    <script type="text/javascript">

        $(document).ready(function () {

            var externalGuids = $('#externalGuids').val();

            if (externalGuids != "") {

                $('#Cmenu1>div[class=Cacciones]:has([id=Cacciones-acciones])').find('a[rel*="external"]').each(function () {
                    $(this).unbind("click").click(function (event) {
                        event.preventDefault();
                        var href = $(this).attr('href');
                        exportResults(href);
                    });
                });

            }
        });

        function exportResults(href) {

            var externalGuids = $('#externalGuids').val();
            var preFormat = href.split("?")[1].split("=")[1];
            var format = preFormat.split("%2F")[0] + '/' + preFormat.split("%2F")[1];

            var url = '<%=Url.Action("List", "Services")%>';

            $('body').append('<form id="tempFormHelper" method="post" target="_blank" action="' + url + '">' +
                    '<input id="externalIds" type="hidden" name="externalIds" value="' + externalGuids + '"></input>' +
                    '<input id="format" type="hidden" name="format" value="' + format + '"></input>' +
                    '</form>');

            $('#tempFormHelper').submit();
            $('#tempFormHelper').remove();
        }
        
    </script>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%-- <form name="searchForm" action="<%= Url.Action("Search", "Search", new {area="Network"}) %>" method="get">--%>
    <%-- <div id="Busqueda">
       <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module = "Document", entity = "folder" });%>    </div>    
    </form>--%>
   
   <%=Html.Hidden("externalGuids", Html.GetExternalGuids(Model.ExternalGuids))%>

    <%using (Html.BeginForm("List", "Services", FormMethod.Get))
      {%>
    <div id="Filtros">
        <%Html.RenderPartial("ListFilter", Model.Filter);%>
    </div>
    <%}%>
    <%using (Html.BeginForm("List", "Services", FormMethod.Post, new { id = "form", name = "form" }))
      {%>
    <%= Html.Hidden("GoUrl", HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString())) %>
    <div id="ListContent">
        <div class="Caccioneslistado">
            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.PagedItems.TotalItems, "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%=Html.Button("newService",
                                           Html.Resource("Core, New") + " " + Html.Resource("Archivo, Service").ToLower(),
                                                     HtmlButtonType.Button, "location.href='" + Url.Content("~/Archivo/Services/New_Step1") + "'")%>
            </div>
        </div>
        <%--DESCOMENTAR AL TRABAJAR CON IQUERYOVER--%>
        <%--<%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Archivo, Services"), true, Model.Filter.IsActive)%>
        <% Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))%>--%>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Archivo, Services"), true, Model.Filter.IsActive)%>
         <% Html.Grid(Model.PagedItems)
              .Columns(column =>
                           {
                               column.For(p => (!p.Code.Equals("RootService") ? Html.CheckThis(p.Id) : string.Empty)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                               column.For(p => Html.EditViewLink(p.Name, "Show", (!p.IsClosed && !p.IsArchived) ? "Edit" : "Show", "Services",
                                                                 new { Id = p.Code })).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"),
                                                                 "Name"));
                               // Muestra icono si el expediente esta archivado          
                               // column.For(p => Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsArchived).Encode(false);

                               // Muestra icono si el expediente esta archivado          
                               // column.For(p => Html.Image(Url.Content("~/Content/Images/closed.png"), Html.Resource("Document, closed"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsClosed).Encode(false);


                               column.For(p => p.Code).Named(Html.OrderbyLink(Html.Resource("Core, Code"), "Code"));

                               // Muestra icono si el documento esta bloqueado
                               column.For(p => Html.Image(Url.Content("~/Content/Images/closed.png"), "Cerrado")).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsClosed).Encode(false);
                               
                               //column.For(p => Html.ActionLink(string.Format("{0}/{1}",
                               //                                p.CountDocumentosPrestados(), p.ServiceDocumentStatesQO.Count()),
                               //                                 "EscogerDocumentos", "Services",
                               //                                 new { Id = p.Code }, null)).Encode(false).Named(Html.Resource("Archivo, DocsLentTotalInService") + Html.HelpTooltip("spcrDoc", 0, true, "spcrDoc", "Prestados/Total"));

                               column.For(p => Html.ActionLink(string.Format("{0}/{1}",
                                                               p.CountContenedoresPrestados(), p.ServiceContainerStatesQO.Count()),
                                                                "EscogerContenedores", "Services",
                                                                new { Id = p.Code }, null)).Encode(false).Named(Html.Resource("Archivo, ContsLentTotalInService") + Html.HelpTooltip("spcrCont", 0, true, "spcrCont", "Prestados/Total"));

                               //column.For(p => Html.ActionLink(string.Format("{0}/{1}/{2}/{3}",
                               //                                p.GetDocumentosPrestados().Count, p.GetDocumentosCerrados().Count, p.GetDocumentosRechazados().Count, p.GetDocumentosSolicitados().Count),
                               //                                 "EscogerDocumentos", "Services",
                               //                                 new { Id = p.Code }, null)).Encode(false).Named(Html.Resource("Archivo, DocsLentTotalInService") + Html.HelpTooltip("spcrDoc", 0, true, "spcrDoc", "Prestados/Total"));

                               //column.For(p => Html.ActionLink(string.Format("{0}/{1}/{2}/{3}",
                               //                                p.GetContenedoresPrestados().Count, p.GetContenedoresCerrados().Count, p.GetContenedoresRechazados().Count, p.GetContenedoresSolicitados().Count),
                               //                                 "EscogerContenedores", "Services",
                               //                                 new { Id = p.Code }, null)).Encode(false).Named(Html.Resource("Archivo, ContsLentTotalInService") + Html.HelpTooltip("spcrCont", 0, true, "spcrCont", "Prestados/Total"));

                               column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Named(Html.Resource("Core, State"));
                               column.For(p => p.EntityType.Name.SingleString).Named(Html.Resource("Archivo, ServiceType"));
                               column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                           })
                           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Archivo, Services").ToLower())))
                           .Render();
        %>
        <div class="Caccioneslistado">
            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.PagedItems.TotalItems, "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                <%=Html.Button("newService",
                                           Html.Resource("Core, New") + " " + Html.Resource("Archivo, Service").ToLower(),
                                                     HtmlButtonType.Button, "location.href='" + Url.Content("~/Archivo/Services/New_Step1") + "'")%>
            </div>
        </div>
        <%--<%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Archivo, Services"), false, Model.Filter.IsActive)%>--%>
        <%--DESCOMENTAR AL TRABAJAR CON IQUERYOVER--%>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Archivo, Services"), true, Model.Filter.IsActive)%>
    </div>
    <%}%>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="DocumentActionsContent"
    runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
