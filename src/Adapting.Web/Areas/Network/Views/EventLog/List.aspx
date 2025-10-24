<%@ Import Namespace="Adapting.Network.Models.Portal" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    Inherits="System.Web.Mvc.ViewPage<EventLogListViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Models.Portal" %>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ui.datepicker-es.js"),
                       Url.Content("~/Content/Javascript/ListFunctions.js"))%>

    <script type="text/javascript">
         $(document).ready(function () {
            $('#moduleFilter').on('change', function() { 
             
                var url = '<%=Url.Action("GetEntitysByModule","EventLog") %>';
                $.ajax({
                    url: url,
                    type: 'post',
                    dataType: "json",
                    data: 'module=' + $(this).val(),
                    success: function (data) {

                        var selectText = '<%= Html.Resource("Core, SelectTemplateEntity") %>';

                        $("#entityFilter").empty();
                        $("#entityFilter").append("<option value=''>" + selectText + "</option>");
                        $.each(data, function (i, val) {
                            $("#entityFilter").append("<option value='" + val.Name + "'>" + val.Text + "</option>");
                        });
                    }
                });
        
            });

             let startDateEmpty = "<%=Model.GetFilterStarDateAndFilterActive(Model)%>";
             var dateInitial = $("#startDate").val();
             if (startDateEmpty == 'True' && dateInitial == "") {
                 // Obtener la fecha actual
                 var fechaActual = new Date();

                 fechaActual.setDate(fechaActual.getDate() - 7);

                 var year = fechaActual.getFullYear();
                 var mes = fechaActual.getMonth() + 1;
                 var day = fechaActual.getDate();

                 // Formatear el mes y el día con un cero a la izquierda si es necesario
                 month = (mes < 10 ? '0' : '') + mes;
                 day = (day < 10 ? '0' : '') + day;

                 var hour = fechaActual.getHours();
                 var minutes = (fechaActual.getMinutes() < 10 ? '0' : '') + fechaActual.getMinutes();

                 // Crear la fecha en formato "dd/mm/yyyy hh:mm"
                 var fecha = day + "/" + month + "/" + year + " " + hour + ":" + minutes;

                 // Establecer la fecha en el campo de fecha
                 $("#startDate").datepicker("setDate", fecha);
                 $("#startDate").attr("value", fecha);

             }

             const param = window.location.search;
             const pathName = window.location.pathname;

             $("#relatedAction-exportpdf > a ").hover(function () {
                 let paramAux = '';
                 var pageSizeValue = $("#DwlPager option:selected").text();
                 var page = $(".pagination > strong").last().text();

                 var pageValue = page.split('-')[0];
                 var pageSizeValue = page.split('-')[1];

                 if (param != "") {
                     let array = param.split('?')[1].split('&');
                     paramAux = array.filter(e => !e.includes('pageSize'))
                     paramAux = array.filter(e => !e.includes('page'))
                     paramAux = paramAux.join('&')

                     paramAux = paramAux.replace("&pageSize=0", "");
                     paramAux = paramAux.replace("pageSize=0", "");
                     paramAux = paramAux.replace("&pageSize=0#", "");
                     paramAux = paramAux.replace("pageSize=0#", "");

                     var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=application%2Fpdf";
                     urlLast = urlLast.replace("?&", "?");

                     $("#relatedAction-exportpdf > a ").attr('href', urlLast);
                 }
                 else {

                     var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=application%2Fpdf";
                     urlLast = urlLast.replace("?&", "?");

                     $("#relatedAction-exportpdf > a ").attr('href', urlLast);

                 }
             });

             $("#relatedAction-print > a ").hover(function () {
                 let paramAux = '';
                 var pageSizeValue = $("#DwlPager option:selected").text();
                 var page = $(".pagination > strong").last().text();

                 var pageValue = page.split('-')[0];
                 var pageSizeValue = page.split('-')[1];

                 if (param != "") {

                     let array = param.split('?')[1].split('&');
                     paramAux = array.filter(e => !e.includes('pageSize'))
                     paramAux = array.filter(e => !e.includes('page'))
                     paramAux = paramAux.join('&')

                     paramAux = paramAux.replace("&pageSize=0", "");
                     paramAux = paramAux.replace("pageSize=0", "");
                     paramAux = paramAux.replace("&pageSize=0#", "");
                     paramAux = paramAux.replace("pageSize=0#", "");

                     var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=text%2Fhtml";
                     urlLast = urlLast.replace("?&", "?");

                     $("#relatedAction-print > a ").attr('href', urlLast);
                 }
                 else {
                     var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=text%2Fhtml";
                     urlLast = urlLast.replace("?&", "?");

                     $("#relatedAction-print > a ").attr('href', urlLast);
                 }

             });

             $("#exportcsv").click(function () {
                 Csv();
             });

             $("#exportxml").click(function () {
                 Xml();
             });

         });

        function Csv() {
            var data = $("#EventLogListContent .grid").find("tr")
                .map(function () {
                    return $(this).find("th,td").map(function () {
                        var text = $(this).text();
                        const symbol = ['"', "'", ';', '▼', '▲'];
                        for (var i = 0; i < symbol.length; i++) {
                            while (text.includes(symbol[i])) {
                                text = text.replace(symbol[i], "")
                            }
                        }
                        return text;

                    })
                        .get()
                        .join(";")
                })

                .get()
                .join("\n")

            var csv = new Blob([new Uint8Array([0xEF, 0xBB, 0xBF]), data], {
                type: "text/csv;charset=utf8"
            });

            $("#exportcsv").attr({
                download: "EventLog.csv",
                href: URL.createObjectURL(csv)
            });
        }

        function Xml() {
            var xml = '<?xml version="1.0" encoding="utf-8"?>\n';
            xml += "<entities>\n";

            $("#EventLogListContent .grid").find("tr").each(function () {
                var cells = $("td", this);
                if (cells.length > 0) {
                    xml += "    <eventlog>\n";
                    for (var i = 0; i < cells.length; ++i) {
                        var columnName = $("th").eq(i).text().replace(/ /g, "").replace("(", "").replace(")", "").replace("/", "").replace(",", "");

                        // Eliminar el caracter '▲' de los nombres de las columnas
                        columnName = columnName.replace(/▲/g, "").replace(/▼/g, "");

                        var cellValue = cells.eq(i).text();

                        // Limpiar los signos '<' y '>' y también eliminar el '▲' de los valores
                        cellValue = cellValue.replace(/[<>▲]/g, "");

                        xml += '    \t<' + columnName + '>' + cellValue + '</' + columnName + '>\n';
                    }
                    xml += "    </eventlog>\n";
                }
            });

            xml += "</entities>\n";

            var xmldownload = new Blob([new Uint8Array([0xEF, 0xBB, 0xBF]), xml], {
                type: "text/xml;charset=utf8"
            });

            $("#exportxml").attr({
                download: "EventLog.xml",
                href: URL.createObjectURL(xmldownload)
            });
        }
    </script>

    <%using (Html.BeginForm("List", "EventLog", FormMethod.Get))
      {%>    
    
    <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%= Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, "")%>
            <% if (Model.Filter.IsActive)
               { %>
            <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, string.Format("resetFilter();location.href='{0}'", Url.Action("ResetFilter", new { paseSize = Model.ListInfo.PageSize})))%>
            <%} %>
            <a href="javascript:;" id="showFilters" class="vermas" <% if(((EventLogFilter)Model.Filter).ShowFullFilter){%>
                style="display: none" <%} %>>
                <%= Html.Resource("Core, MoreFilters") %></a> <a href="javascript:;" id="hideFilters"
                    class="vermenos" <% if(!((EventLogFilter)Model.Filter).ShowFullFilter){%> style="display: none"
                    <%} %>>
                    <%= Html.Resource("Core, HideFilters") %></a>
        </fieldset>
    </div>
    <%}%>
    <div id="EventLogListContent">
        <%--=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, EventLog"), true, Model.Filter.IsActive)--%>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, EventLog"), true, Model.Filter.IsActive)%>
        <%
            Html.Grid(Model.PagedItems)
               .Columns(column =>
                        {
                            column.For(p => p.Description).Attributes(style => "display:none").Named(Html.Resource("Core, Description")).HeaderAttributes(style => "display:none");
                            column.For(p => p.UserName == "Web service" ? p.UserName : Html.ActionLink(p.UserName, "Show", "Users", new { Id = p.UserName }, null).ToHtmlString()).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, User"), "UserName"));
                            column.For(p => Html.ActionLink(Html.Resource("Core, " + p.Action.ToString()), "Show", "EventLog", new { Id = p.Id }, null)).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Action"), "Action"));

                            column.For(p => Html.GetTargetName(p)).Named(Html.Resource("Core, EntityType"));

                            column.For(p => Html.GetEventLogLink(p)).Encode(false).Named(Html.Resource("Core, Entity"));

                            column.For(p => p.Date.ToLocalTime()).Named(Html.OrderbyLink(Html.Resource("Core, Date"), "Date"));
                            column.For(p => p.Target).Attributes(style => "display:none").Named("Target").HeaderAttributes(style => "display:none");
                            column.For(p => p.TargetName).Attributes(style => "display:none").Named("TargetName").HeaderAttributes(style => "display:none");
                            column.For(p => p.TargetId).Attributes(style => "display:none").Named("TargetId").HeaderAttributes(style => "display:none");
                            column.For(p => p.Module).Attributes(style => "display:none").Named("Module").HeaderAttributes(style => "display:none");
                            column.For(p => p.Ip).Named(Html.OrderbyLink("Ip", "Ip"));
                            column.For(p => Html.ParseEventParams(p)).Attributes(style => "display:none").Named(Html.Resource("Core, Parameters")).HeaderAttributes(style => "display:none").Encode(false);
                        })
               .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, AccessLogs").ToLower())))
               .Render();
        %>
        <%--=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, EventLog"), false, Model.Filter.IsActive)--%>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, EventLog"), false, Model.Filter.IsActive)%>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="EvenLogActionsContent"
    runat="server">
      <div id="Cmenu1">
                <div class="Cacciones">
                    <span id="Cacciones-acciones">
                        <a id="caccionesname-acciones">Acciones</a>
                    </span>
                    <ul>
                        <li id="relatedAction-print">
                            <a rel="external">
                                <span style="background-image: url(/Content/Images/print.png);" class="Caccionesico"></span>
                                 Imprimir
                            </a>
                        </li>

                        <li id="relatedAction-exportpdf">
                            <a rel="external">
                                <span style="background-image: url(/Content/Images/exportpdf.png);" class="Caccionesico"></span>
                                 Reporte en PDF
                            </a>
                        </li>

                        <li>
                            <a id="exportcsv" style="text-decoration: none;"> <img id="reportcsv" src="/Content/Images/exportcsv.png"  alt="Report"/> Reporte en Csv</a>
                        </li>
                        <li>
                             <a id="exportxml" style="text-decoration: none;"> <img id="reportxml" src="/Content/Images/exportXml.png"  alt="Report"/> Reporte a Xml</a>
                        </li>
                        <li class="" id="relatedAction-">
                            <a href="/Core/EventLog/ResetStats" title="resetStats"> Resetear estadísticas</a>

                        </li>
                    </ul>
                </div>
         </div> 
    <%--<%=Html.DrawRelatedActionBox(Model.RelatedActions)%>--%>
</asp:Content>
