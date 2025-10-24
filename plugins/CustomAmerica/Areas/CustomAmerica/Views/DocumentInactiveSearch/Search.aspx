<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="MvcContrib.Pagination" %>



<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.CustomAmerica.Models.DocumentInactiveSearchModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script type="text/javascript" src="<%= Url.Content("~/Content/javascript/adapting.organization.filter.js") %>"></script>
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"))%>


    <script>
        (function ($) {

            $(document).ready(function () {

                var data = $("#ListContent .grid").find("tr")

                    .map(function () {

                        return $(this).find("th,td").map(function () {
                         
                            return $(this).text();
                        })
                            .get() 
                            .join(";")
                    })

                    .get() 
                    .join("\n")

                var csv = new Blob([new Uint8Array([0xEF, 0xBB, 0xBF]),data], {
                    type: "text/csv;charset=utf8"
                });

                $("#exportcsv").attr({
                    download: "DocumentsCompressed.csv",
                    href: URL.createObjectURL(csv)
                });

            });
        })(jQuery);		 	   
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            //Asignacion de fechas al momento de cargar pagina
            var dateInitial = $("#maximumCreationDate").val();
            if (dateInitial == "") {
                //Año
                year = new Date().getFullYear();
                //Mes
                var mes = new Date().getMonth() + 1
                month = (mes< 10 ? '0' : '') + mes;
                //Día
                day = (new Date().getDate() < 10 ? '0' : '') + new Date().getDate();

                hour = new Date().getHours();

                minutes = (new Date().getMinutes() < 10 ? '0' : '') + new Date().getMinutes();

                var fecha = day + "/" + month + "/" + year + " " + hour + ":" + minutes;
                $("#maximumCreationDate").datepicker("setDate", fecha);
                $("#maximumCreationDate").attr("value", fecha);

            }

    
            // mensaje de error, campos vacios
            $("#Btnbuscar").click(function (e) {

                if ($("#maximumCreationDate").val() == "" || $("#minimumCreationDate").val() == "") {
                    $(".field-validation-error").remove();
                    $("button").parent().append("<span class= 'field-validation-error'> Los campos de fechas no pueden estar vacios </span>")
                    return false;
                }

                if ($("#hDocumentsTypeCompressed").val() == "") {
                    $(".field-validation-error").remove();
                    $("button").parent().append("<span class= 'field-validation-error'> El campo tipo documental no puede estar vacio </span>")
                    $("#hDocumentsTypeCompressed").focus();
                    return false;
                }
            });

            $("#Btnbuscar").submit(function () {
                $("#Btnbuscar").prop("disabled", true);

            });

            // href a imagenes
            $("#reportImg").attr("src", AppConfig.baseUrl + "Content/Images/exportcsv.png");






        });

        


    </script>   	
	 
    <%using (Html.BeginForm("Search", "DocumentInactiveSearch", new { controller = "DocumentInactiveSearch" }, FormMethod.Get, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {
    %>

    <fieldset>
        <legend><%=Html.Resource("Core, SearchItem", Html.Resource("Document, documentcompresseds")) %></legend>
        <div>
            <table class="grid">
                <br />
                <tr>El intervalo limite de busqueda son de 1 mes, es posible consultar simultaneamente por tipo documental y fecha </tr>
                <br />
                <tr>
                    
                    <td class="tcolumna1" style="vertical-align: middle"><%=Html.Resource("Core, DateCreated")%>* :</td>
                    <td class="tcolumna2">                        
                        <%=Html.DateTimePicker("minimumCreationDate", Model.MinimumCreationDate ?? DateTime.Today)%>
                        <%=Html.Resource("Core, To") %>
                        <%=Html.DateTimePicker("maximumCreationDate", Model.MaximumCreationDate)%>
																  
                    </td>
                </tr>				


				<tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Html.Resource("Document, DocumentType")%>* :</td>
                    <td class="tcolumna2">
                        <%=Html.TextBox("hDocumentsTypeCompressed", Model.DocumentTypeValue , new { style = "width:220px" })%>
                    </td>
                </tr>
                

            </table>
        </div>
        <div style="margin-top: 10px; display: inline-block;">
            <button id="Btnbuscar" name="Search" type="submit"><%=Html.Resource("Core, Search")%></button>
        </div>
    </fieldset>

    <%}%>
     <a id="exportcsv" style="text-decoration: none;"> <img id="reportImg" src="/Content/Images/exportcsv.png"  alt="Reporte"/>Reporte</a>

     <div id="ListContent">


            <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Document, documentcompresseds"), true, true)%>
            <%
                Html.Grid(Model.PagedItems).Columns(column =>
                {
                    column.For(p => p.Code).Encode(false).Named(Html.Resource("Core, Code"));
                    column.For(p => Html.ActionLink(p.Name, "ShowCompress", "Compress", new { Id = p.Id, Area = "Document", version = p.VersionLabel }, null) ).Encode(false).Named(Html.Resource("Document, Title"));
                    column.For(p => Html.ActionLink(string.Format("{0} ({1})",p.FolderCompressed.Name, p.FolderCompressed.Code), "ShowFolderCompress", "Compress", new { Id = p.FolderCompressed.Id, Area = "Document", version = p.VersionLabel }, null)).Encode(false).Named(Html.Resource("Document, Folder"));
                    column.For(p =>  string.Format("{0} ({1})",p.DocumentTypeCompressed.Name, p.DocumentTypeCompressed.Code) ).Encode(false).Named(Html.Resource("Document, DocumentType"));
                    column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated", "document"));

                }).Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, documentcompresseds").ToLower()))).RowAttributes(x => new Dictionary<string, object> { { "dzone", "dropzoneJsDocuments" }, { "documentId", x.Item.Id }, { "draggable", "contentBrowser" } }).Render();


            %>

             <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Document, documentcompresseds"), false, false, false, "KeywordsPopup", string.Empty)%>

        </div>

 
</asp:Content>


