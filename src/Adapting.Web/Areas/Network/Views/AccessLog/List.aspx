<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Portal.AccessLogViewModel>" %>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),
     Url.Content("~/Content/javascript/adapting.organization.filter.js"))%>
      
    <%using (Html.BeginForm("List", "AccessLog", FormMethod.Get))
      {%>             
        <div id="Filtros">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
        </div>
    <%} %>  
    <div id="AccessLogListContent"> 
    <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, AccessLogs"), true, Model.Filter.IsActive)%>   
          <%
             Html.Grid(Model.PagedItems)
                .Columns(column =>
                         {
                             //column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(style => "width:3%"));                             
                             column.For(p => p.User.Hidden ? p.User.FullName : Html.ActionLink(p.User.FullName, "Show", "Users", new { Id = p.User.UserName }, null).ToString()).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, User"), "User"));
                             column.For(p => p.Action).Named(Html.OrderbyLink(Html.Resource("Core, Action"), "Action"));
                             column.For(p => p.Date.ToLocalTime()).Named(Html.OrderbyLink(Html.Resource("Core, Date"), "Date"));
                             column.For(p => p.IP).Named(Html.OrderbyLink("IP", "IP")); 
                             column.For(p => p.IsSuccess).Attributes(style => "display:none").Named("IsSuccess").HeaderAttributes(style => "display:none");
                             column.For(p => p.Reason).Attributes(style => "display:none").Named("Reason").HeaderAttributes(style => "display:none");
                         })
                .Empty(string.Format("<span class=\"tdempty\" >{0}</span>",Html.Resource("Core, NoEntityFound", Html.Resource("Core, AccessLogs").ToLower())))
                .Render();
           %>
    <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, AccessLogs"), false, Model.Filter.IsActive)%>
    </div>           
    
    <script>
        $(document).ready(function () {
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

            var organizationfilter = adapting.organization.filter;

            var url = AppConfig.baseUrl + "Users/GetOrganizationsFilter";
            $("#organizationFilter").live("input", function () {

                if ($("#organizationFilter").val() == "") {
                    $("#organization").val("");
                } else {
                    organizationfilter.onReady(url);
                }
            });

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
            var data = $("#AccessLogListContent .grid").find("tr")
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
                download: "AccessLog.csv",
                href: URL.createObjectURL(csv)
            });
        }

        function Xml() {
            var xml = '<?xml version="1.0" encoding="utf-8"?>\n';
            xml += "<entities>\n";

            $("#AccessLogListContent .grid").find("tr").each(function () {
                var cells = $("td", this);
                if (cells.length > 0) {
                    xml += "    <accesslog>\n";
                    for (var i = 0; i < cells.length; ++i) {
                        var columnName = $("th").eq(i).text().replace(/ /g, "").replace("(", "").replace(")", "").replace("/", "").replace(",", "");

                        // Eliminar el caracter '▲' de los nombres de las columnas
                        columnName = columnName.replace(/▲/g, "").replace(/▼/g, "");

                        var cellValue = cells.eq(i).text();

                        // Limpiar los signos '<' y '>' y también eliminar el '▲' de los valores
                        cellValue = cellValue.replace(/[<>▲]/g, "");

                        xml += '    \t<' + columnName + '>' + cellValue + '</' + columnName + '>\n';
                    }
                    xml += "    </accesslog>\n";
                }
            });

            xml += "</entities>\n";

            var xmldownload = new Blob([new Uint8Array([0xEF, 0xBB, 0xBF]), xml], {
                type: "text/xml;charset=utf8"
            });

            $("#exportxml").attr({
                download: "AccessLog.xml",
                href: URL.createObjectURL(xmldownload)
            });
        }
    </script>
    
</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="AccessLogActionsContent" runat="server">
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
                            <a href="/Core/AccessLog/ResetStats" title="resetStats"> Resetear estadísticas</a>

                        </li>
                    </ul>
                </div>
         </div>
       <%-- <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>--%>
</asp:Content>