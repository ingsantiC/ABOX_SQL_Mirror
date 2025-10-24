<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Web.Models.Tasks.TasksListViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Models.Tasks" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>

<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">   
<%= Html.AddScript(Url.Content("~/Content/Javascript/ui.datepicker-es.js"), Url.Content("~/Content/Javascript/ListFunctions.js"))%>

    <style>

        #searchInput{
                    padding: 1px 7px -3px 25px;
	                background: #fcfcfc url('<%=Url.Content(string.Format("~/Content/Images/search.png"))%>') no-repeat 4px 2px;
                    font-size: 11px;
        }
        
        #searchInput{
                     float:initial !important;
                    
        }

      

    </style>

    

    <script type="text/javascript">


        //contador de check
        function countChecked() {
            //para la lista de documentos
            if ($("input[name='toggle_check']").is(':checked')) {
                $("#countCheckTask").parent().attr("style", "width: 40px");
                $("#countCheckTask").attr("style", "display:");
                $("#countCheckTask").html("(" + ($("#ListContent input:checked").length - 1) + ")");
            } else {
                if ($("#ListContent input:checked").length <= 0) {
                    $("#countCheckTask").attr("style", "display:none");
                    $("#countCheckTask").parent().removeAttr("style");
                } else {
                    $("#countCheckTask").parent().attr("style", "width: 40px");
                    $("#countCheckTask").removeAttr("style");
                    $("#countCheckTask").html("(" + $("#ListContent input:checked").length + ")");
                }
            }
        };

        $("input[type=checkbox]").live("click", countChecked);

        $(document).ready(function () {
            const param = window.location.search;
            const pathName = window.location.pathname;

            var newButton = $("button[name='newTask']").first();
            newButton.after($("#searchInput"))

            $("#relatedAction-exportpdf > a ").hover(function () {
                let paramAux = '';
                var pageSizeValue = $("#DwlPager option:selected").text();
                var page = $(".pagination > strong").last().text();

                var pageValue = page.split('-')[0];
                var pageSizeValue = page.split('-')[1];

                if (param != "") {
                    let array = param.split('?')[1].split('&');
                    paramAux = array.filter(e => !e.includes('pageSize'))

                    paramAux = paramAux.toString().replaceAll(",", "&")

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

            $("#relatedAction-exportcsv > a ").hover(function () {
            
                let paramAux = '';
                var pageSizeValue = $("#DwlPager option:selected").text();
                var page = $(".pagination > strong").last().text();

                var pageValue = page.split('-')[0];
                var pageSizeValue = page.split('-')[1];

                if (param != "") {
                    let array = param.split('?')[1].split('&');
                    paramAux = array.filter(e => !e.includes('pageSize'))

                    paramAux = paramAux.toString().replaceAll(",", "&")

                    paramAux = paramAux.replace("&pageSize=0", "");
                    paramAux = paramAux.replace("pageSize=0", "");
                    paramAux = paramAux.replace("&pageSize=0#", "");
                    paramAux = paramAux.replace("pageSize=0#", "");

                    var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=text%2Fplain";
                    urlLast = urlLast.replace("?&", "?");

                    $("#relatedAction-exportcsv > a ").attr('href', urlLast);
                }
                else {

                    var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=text%2Fplain";
                    urlLast = urlLast.replace("?&", "?");

                    $("#relatedAction-exportcsv > a ").attr('href', urlLast);

                }
            });

            $("#relatedAction-exportXml > a ").hover(function () {
                let paramAux = '';
                var pageSizeValue = $("#DwlPager option:selected").text();
                var page = $(".pagination > strong").last().text();

                var pageValue = page.split('-')[0];
                var pageSizeValue = page.split('-')[1];

                if (param != "") {
                    let array = param.split('?')[1].split('&');
                    paramAux = array.filter(e => !e.includes('pageSize'))

                    paramAux = paramAux.toString().replaceAll(",", "&")

                    paramAux = paramAux.replace("&pageSize=0", "");
                    paramAux = paramAux.replace("pageSize=0", "");
                    paramAux = paramAux.replace("&pageSize=0#", "");
                    paramAux = paramAux.replace("pageSize=0#", "");

                    var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=text%2Fxml";
                    urlLast = urlLast.replace("?&", "?");

                    $("#relatedAction-exportXml > a ").attr('href', urlLast);
                }
                else {

                    var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=text%2Fxml";
                    urlLast = urlLast.replace("?&", "?");

                    $("#relatedAction-exportXml > a ").attr('href', urlLast);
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

                    paramAux = paramAux.toString().replaceAll(",", "&")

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

        var i = 0;
        function move() {
            if (i == 0) {
                i = 1;
                var id = setInterval(frame, 1000);
                function frame() {
                    $("#searchInput").keydown(function (event) {
                        //Se obvia el enter para que no haga un submit
                        if (event.keyCode == 10 || event.keyCode == 13) {
                            event.preventDefault();
                        }
                        _this = this;
                        // Show only matching TR, hide rest of them
                        $.each($("#tablelist > table > tbody > tr"), function () {
                            if ($(this).text().toLowerCase().indexOf($(_this).val().toLowerCase()) === -1)
                                $(this).hide();
                            else
                                $(this).show();
                        });
                    });
                }
            }
        }
        move();

        function Xml() {
            var xml = '<?xml version="1.0" encoding="utf-8"?>\n';

            $("#DuplicateTable .grid").find("tr").each(function () {

                var cells = $(".tdhidden", this);
                if (cells.length > 0) {
                    xml += "<Task>\n";
                    for (var i = 0; i < cells.length; ++i) {
                        xml += '\t<' + $(".hiddenth").eq(i).text().replace(/ /g, "").replace("(", "").replace(")", "").replace("/", "").replace(",", "") + '>' + cells.eq(i).text() + '</' + $(".hiddenth").eq(i).text().replace(/ /g, "").replace("(", "").replace(")", "").replace("/", "").replace(",", "") + '>\n';
                    }
                    xml += "</Task>\n";
                }


            });

            var xmldownload = new Blob([new Uint8Array([0xEF, 0xBB, 0xBF]), xml], {
                type: "text/xml;charset=utf8"
            });

            $("#exportxml").attr({
                download: "Task.xml",
                href: URL.createObjectURL(xmldownload)
            });


        }

        function Csv() {
            
 
            var data = $("#DuplicateTable .grid").find("tr")
                .map(function () {
                    return $(this).find(".hiddenth,.tdhidden").map(function () {
                        var text = $(this).text();
                        const symbol = ['"', "'", ';'];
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
                download: "Task.csv",
                href: URL.createObjectURL(csv)
            });
        }

        
    </script>
</asp:Content>


<asp:Content ID="TaskContent" ContentPlaceHolderID="MainContent" runat="server">

    <%using (Html.BeginForm("List", "Tasks", FormMethod.Get))
      {%>
    <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%= Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, "")%>
            <% if (Model.Filter.IsActive)
              { %>
                    <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, string.Format("resetFilter();location.href='ResetFilter?pageSize={0}&showAll={1}&supervise={2}'", Model.ListInfo.PageSize, Model.ShowAll, Model.Supervise))%>
             <%} %>
           <a href="javascript:;" id="showFilters" class="vermas" <% if(((TaskFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, MoreFilters") %></a>
           <a href="javascript:;" id="hideFilters" class="vermenos" <% if(!((TaskFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, HideFilters") %></a>
             
        </fieldset>
    </div>
    <%}%>

     <%using (Html.BeginForm("MultipleDelete", "Roles", FormMethod.Post, new { id = "form" }))
      { %>
      <%= Html.Hidden("showAll", Model.ShowAll) %>
    <%= Html.Hidden("supervise", Model.Supervise) %>
    <%= Html.Hidden("SkipCurrentUser", Model.SkipCurrentUser) %>
        <div id="ListContent">
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.QueryItems.RowCount(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
            <%if(Model.CanNew){%>
                <%= Html.Button("newTask", string.Format("{0} {1}", Html.Resource("Core, NewF"), Html.Resource("Core, Task")), HtmlButtonType.Button, "location.href='" + Url.Action("New", new { showAll = Model.ShowAll ? "true" : "false" , supervise = Model.Supervise ? "true" : "false" } ) + "'")%>
            <%} %>
            </div>
        </div>
        <%--=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Tasks"), true, false)--%>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, Tasks"), true, false)%>
            <input id="searchInput" style="margin-top: 9px;" type="text" class="search rounded" placeholder="Buscar...">
            <%--<div class="lighter">  </div>--%>
           
            <%--Grid de tareas--%>
            <% Html.RenderPartial("TaskGrid", Model);%>
            
        <div class="Caccioneslistado">
            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.QueryItems.RowCount(), "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                        <%if (Model.CanNew)
{%>
                <%=Html.Button("newTask",
                                  string.Format("{0} {1}", Html.Resource("Core, NewF"), Html.Resource("Core, Task")),
                                  HtmlButtonType.Button,
                                  "location.href='" +
                                  Url.Action("New", new {showAll = Model.ShowAll ? "true" : "false" , supervise = Model.Supervise ? "true" : "false"}) + "'")%>
                <%
}%>
            </div>
        </div>

        <%--=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Tasks"), false, false)--%>
            <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, Tasks"), false, false)%>
        </div>
    <%} %>

</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="TaskActionsContent" runat="server">

     <%if (GlobalSettings.Current.ReportViewerForTask) {%> 

        <div id="Cmenu1">
                <div class="Cacciones">
                    <span id="Cacciones-acciones">
                        <a id="caccionesname-acciones">Acciones</a>
                    </span>
                    <ul>
                        <li id="relatedAction-print">
                            <a rel="external">
                                <span style="background-image:url(<%= Url.Content("~/Content/Images/print.png")%>)" class="Caccionesico"></span>
                                 Imprimir
                            </a>
                        </li>

                        <li id="relatedAction-exportpdf">
                            <a rel="external">
                                <span style="background-image: url(<%= Url.Content("~/Content/Images/exportpdf.png")%>)" class="Caccionesico"></span>
                                 Reporte en PDF
                            </a>
                        </li>

                        <li>
                            <a id="exportcsv" style="text-decoration: none;"> <img id="reportcsv" src="<%= Url.Content("~/Content/Images/exportcsv.png")%>"  alt="Report"/> Reporte en Csv</a>
                        </li>
                        <li>
                             <a id="exportxml" style="text-decoration: none;"> <img id="reportxml" src="<%= Url.Content("~/Content/Images/exportXml.png")%>"  alt="Report"/> Reporte a Xml</a>
                        </li>
                    </ul>
                </div>
         </div>  
           
      <%} %>
    <%else{ %>
           <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>  
      <%} %>
       
   

</asp:Content>