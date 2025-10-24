<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.CustomAmerica.Models.ConsecutiveNotFiledSearchModel>" %>

<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">

    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"))%>

    <script type ="text/javascript">

        document.addEventListener("DOMContentLoaded", function () {

            // CONTADOR DE COMUMNAS
            var table = document.getElementById('ListContentTaskAbox').childNodes[0].nextSibling.children[1].children;
            var array = Array.from(table);
            array.map((element, i) => {

                <%if(Model.IsValid){%>
                    element.firstChild.innerHTML = (i = i + 1);
                <% } %>
                
            });

            // REPORTE csv
            var base = AppConfig.baseUrl;
            $("#reportImg").attr("src", base + "Content/Images/exportcsv.png");

            var data = $(".grid").find("tr")

                .map(function () {

                    return $(this).find("th,td").map(function () {

                        return $(this).text();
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
                download: "ConsecutivosNoUtilizados.csv",
                href: URL.createObjectURL(csv)
            });

        });        

    </script>

</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

 
    <%using (Html.BeginForm("GetConsecutiveNotFiledDocument", "ConsecutiveNotFiledSearch", new { controller = "ConsecutiveNotFiledSearch" }, FormMethod.Get, new { id = "form", name = "form", enctype = "multipart/form-data" })) { %>

    <fieldset>

        <div>

            <table class="gridddd"><br />

                <tr>
                    <span>El intervalo limite de busqueda son 2 meses</span>
                </tr>

				<tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Html.Resource("Core, ImportId")%>:</td>
                    <td class="tcolumna2">
                        <%=Html.TextBox("ImportId", Model.ImportId, new { style = "width:220px" })%>
                    </td>
                </tr>

                <tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Html.Resource("Fecha Solicitud")%> :</td>
                    <td class="tcolumna2">
                        <%--<%=Html.DateTimePicker("MinimumCreationDate", Model.MinimumCreationDate ?? DateTime.Today.AddMonths(-2))%>--%>
                        <%=Html.DateTimePicker("MinimumCreationDate", Model.MinimumCreationDate)%>
                        <%=Html.Resource("Core, To") %>
                        <%--<%=Html.DateTimePicker("MaximumCreationDate", Model.MaximumCreationDate ?? DateTime.Today)%>--%>
                        <%=Html.DateTimePicker("MaximumCreationDate", Model.MaximumCreationDate)%>
                    </td>
                </tr>

            </table>

        </div>

        <div style="margin-top: 10px; display: inline-block;">
            <button id="Btnbuscar" name="Search" type="submit"><%=Html.Resource("Core, Search")%></button>

            <%if(Model.IsValid){%>
    <a id="exportcsv" style="text-decoration: none;"> <img id="reportImg"  alt="Reporte"/>Reporte CSV</a>
    <%} %>
        </div>

    </fieldset>

    <% } %>

    
    <div id="ListContentTaskAbox">

        <%Html.Grid(Model.Items).Columns(column => {

                                    column.For(p => "").Named("#").HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                    column.For(p => p.Code).Named(Html.Resource("Core, Code")).Encode(false);
                                    column.For(p => p.ImportId).Named(Html.Resource("Core, ImportId")).Encode(false);
                                    column.For(p => p.CodeUser).Named(Html.Resource("Core, Author")).Encode(false);
                                    column.For(p => p.DateCreated).Named("Fecha Solicitud").Encode(false);

                                }).Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("No se encontró registro"))).Render(); %>

    </div>

</asp:Content>


