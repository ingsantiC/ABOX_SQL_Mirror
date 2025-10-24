<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Core.Membership" %>


<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentListViewModel>" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">
    
    <%= Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "ListFunctions.js", "PopupSelectFolderLib.js", "BrowserFolderLib.js" }).Join().Compress().Render()%>
    
    <script type="text/javascript">
        
        $(document).ready(function () {
            const param = window.location.search;
            const pathName = window.location.pathname;
            var valueItem =  <%=Model.SelectDocumentType%>;
            $("#uidDocumentType option[value='" + valueItem + "']").attr("selected", true);
            if (valueItem == 1) {
                $('#filterDocumentType').show();
                $('#PopupDocumentType').hide();
                $("#hDocumentTypeId").attr('value', "");
                var strNone = 'Ninguno';
                $("#txthDocumentTypeId").text(strNone);
            } 


            $("#uidDocumentType").change(function () {
                if ($(this).val() == 1) {
                    $('#filterDocumentType').show();
                    $('#PopupDocumentType').hide();
                    $("#filterDocumentType").attr('value', "");
                    $("#hDocumentTypeId").attr('value', "");
                    var strNone = '<%=Html.Resource("Core, None") %>';
                    $("#txthDocumentTypeId").text(strNone);
                }
                else {
                    $('#filterDocumentType').hide();
                    $('#PopupDocumentType').show();
                    $("#filterDocumentType").attr('value', "");
                    $("#hDocumentTypeId").attr('value', "");
                    var strNone = '<%=Html.Resource("Core, None") %>';
                    $("#txthDocumentTypeId").text(strNone);
                }

            });
            
            $("#ClearDocumentType").click(function () {
                var strNone = '<%=Html.Resource("Core, None") %>';
                $("#txthDocumentTypeId").text(strNone);
                $("#hDocumentTypeId").val("");

                return false;
            });


            $("#ClearFolderParent").click(function () {
                var strNone = '<%=Html.Resource("Core, None") %>';
                $("#txthFolderId").text(strNone);
                $("#hFolderId").val("");

                return false;
            });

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

                $("#format").attr('value', "application/pdf");
                $("#documentpage").attr('value', pageValue);
                $("#documentpagesize").attr('value', pageSizeValue);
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
                    paramAux = array.filter(e => !e.includes('page'))
                    paramAux = paramAux.join('&')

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

                $("#format").attr('value', "text/plain");
                $("#documentpage").attr('value', pageValue);
                $("#documentpagesize").attr('value', pageSizeValue);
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
                    paramAux = array.filter(e => !e.includes('page'))
                    paramAux = paramAux.join('&')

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

                $("#format").attr('value', "text/xml");
                $("#documentpage").attr('value', pageValue);
                $("#documentpagesize").attr('value', pageSizeValue);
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
                $("#format").attr('value', "text/html");
                $("#documentpage").attr('value', pageValue);
                $("#documentpagesize").attr('value', pageSizeValue);
            });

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


            $("#exportcsv").click(function () {
                Csv();
            });

            $("#exportxml").click(function () {
                Xml();
            });

        });

        function Xml() {
            var xml = '<?xml version="1.0" encoding="utf-8"?>\n';

            $("#documentListContent .grid").find("tr").each(function () {

                var cells = $(".tdhidden", this);
                if (cells.length > 0) {
                    xml += "<Document>\n";
                    for (var i = 0; i < cells.length; ++i) {
                        xml += '\t<' + $(".hiddenth").eq(i).text().replace(/ /g, "").replace("(", "").replace(")", "").replace("/", "").replace(",", "") + '>' + cells.eq(i).text() + '</' + $(".hiddenth").eq(i).text().replace(/ /g, "").replace("(", "").replace(")", "").replace("/", "").replace(",", "") + '>\n';
                    }
                    xml += "</Document>\n";
                }


            });

            var xmldownload = new Blob([new Uint8Array([0xEF, 0xBB, 0xBF]), xml], {
                type: "text/xml;charset=utf8"
            });

            $("#exportxml").attr({
                download: "Documents.xml",
                href: URL.createObjectURL(xmldownload)
            });


        }

        function Csv() {
            

            var data = $("#documentListContent .grid").find("tr")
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
                download: "Documents.csv",
                href: URL.createObjectURL(csv)
            });
        }
 
        
        function exportResults(href) {
            var externalGuids = $('#externalGuids').val();
            //var preFormat = href.split("?")[1].split("=")[1];
            var format = $("#format").val();//preFormat.split("%2F")[0] + '/' + preFormat.split("%2F")[1];
            var documentpage = $("#documentpage").val();
            var documentpagesize = $("#documentpagesize").val();

            var url = '<%=Url.Action("List", "Documents")%>';
            
            $('body').append('<form id="tempFormHelper" method="post" target="_blank" action="' + url + '">' +
                    '<input id="externalIds" type="hidden" name="externalIds" value="' + externalGuids + '"></input>' +
                    '<input id="format" type="hidden" name="format" value="' + format + '"></input>' +
                    '<input id="documentpage" type="hidden" name="documentpage" value="' + documentpage + '"></input>' +
                    '<input id="documentpagesize" type="hidden" name="documentpagesize" value="' + documentpagesize + '"></input>' +
                    '</form>');

            $('#tempFormHelper').submit();
            $('#tempFormHelper').remove();
        }


        //contador de check
        function countChecked() {
            //para la lista de documentos
            if ($("input[name='toggle_check']").is(':checked')) {
                $("#countCheckDocument").parent().attr("style", "width: 40px");
                $("#countCheckDocument").attr("style", "display:");
                $("#countCheckDocument").html("(" + ($("#documentListContent input:checked").length - 1) + ")");
            } else {
                if ($("#documentListContent input:checked").length <= 0) {
                    $("#countCheckDocument").attr("style", "display:none");
                    $("#countCheckDocument").parent().removeAttr("style");
                } else {
                    $("#countCheckDocument").parent().attr("style", "width: 40px");
                    $("#countCheckDocument").removeAttr("style");
                    $("#countCheckDocument").html("(" + $("#documentListContent input:checked").length + ")");
                }
            }
            if ($("#documentListContent input:checked").length > 1) {
                $('#moreMultipleActions option[value*="/Document/Documents/MultipleMoveToHolder"]').hide();
                $('#moreMultipleActions option[value*="/Document/Documents/MultipleCopyToHolder"]').hide();
            } else {
                $('#moreMultipleActions option[value*="/Document/Documents/MultipleMoveToHolder"]').show();
                $('#moreMultipleActions option[value*="/Document/Documents/MultipleCopyToHolder"]').show();
            }
        };

        $("input[type=checkbox]").live("click", countChecked);
    </script>

</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <form name="searchForm" action="<%= Url.Action("Search", "Search", new {area="Network"}) %>" method="get">    
        <div id="Busqueda">
            <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module = "Document", entity = "Document" });%>        
        </div>    
    </form>
    
     <%using (Html.BeginForm("List", "Documents", FormMethod.Get))
    {%>     
              <% var url = HttpContext.Current.Request.Url.ToString();
                  bool havePermission = HttpContext.Current.User.IsInRole(Role.Partner) || HttpContext.Current.User.IsInRole(Role.Admin) || HttpContext.Current.User.IsInRole(Role.SuperUser);

                  if (!url.ToLower().Contains("list?includeremoved=true"))
                  { %>
    
                      <%=Html.RenderDocumentFilter((DocumentFilter)Model.Filter, Model.BaseUrl, false) %>
                <%  } %>
                  

    <%}%>
    
    <%=Html.Hidden("externalGuids", Html.GetExternalGuids(Model.ExternalGuids))%>

    <%using (Html.BeginForm("MultipleDelete", "Documents", FormMethod.Post, new { id = "form", name = "form" }))
      {%>
    <%=Html.Hidden("destinationFolder")%>

        <%-- Document format--%>
      <%=Html.Hidden("format")%>
      <%=Html.Hidden("documentpage")%>
      <%=Html.Hidden("documentpagesize")%>
      <%=Html.Hidden("usingDocFree",false)%>
        <%=Html.Hidden("hHoldersId")%>
     
    <% if(Model.CanChangeDocumentTypeOnHolder)
        {%>
            <%= Html.Hidden("changeDocumentTypeFromHolder", true) %>
    <% }else
        { %>
            <%= Html.Hidden("changeDocumentTypeFromHolder", false) %>
    <% } %>
      
    <div id="documentListContent">

        <div class="Caccioneslistado">
            <% var url = HttpContext.Current.Request.Url.ToString();
                bool havePermission = HttpContext.Current.User.IsInRole(Role.Partner) || HttpContext.Current.User.IsInRole(Role.Admin) || HttpContext.Current.User.IsInRole(Role.SuperUser);

                if (url.ToLower().Contains("list?includeremoved=true"))
                {
                    if (havePermission)
                    { %>
                         <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.QueryItems.RowCount(), "Caccionesmultiples")%>
                        <div class="Caccionesindependientes">
                           <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { GoUrl = HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()) })))%>         
                        </div>
                  <%  }
                }
                else
                { %>
                     <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.QueryItems.RowCount(), "Caccionesmultiples")%>
                    <div class="Caccionesindependientes">
                       <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { GoUrl = HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()) })))%>         
                    </div>

               <% } %>  
           
        </div>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Document, Documents"), true, Model.Filter.IsActive, "document")%>
        <% Html.RenderPartial("Document", "DocumentsGrid", new DocumentListViewModel{Items = Model.PagedItems,ListInfo =  Model.ListInfo, ShowParent = true}); %>
        <div class="Caccioneslistado">
            <%  if (url.ToLower().Contains("list?includeremoved=true"))
                {
                    if (havePermission)
                    { %>
                         <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.QueryItems.RowCount(), "Caccionesmultiples")%>
                        <div class="Caccionesindependientes">
                           <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { GoUrl = HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()) })))%>         
                        </div>
                  <%  }
                }
                else
                { %>
                     <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.QueryItems.RowCount(), "Caccionesmultiples")%>
                    <div class="Caccionesindependientes">
                       <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { GoUrl = HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()) })))%>         
                    </div>

               <% } %>    
        </div>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Document, Documents"), false, Model.Filter.IsActive, "document")%>
    </div>
    <%}%>
    <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
      <div id="PopupFolderSingleSelection" title="Seleccione una carpeta"></div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
    <div id="PopupHolderSelection" title="Seleccione un documento esperado"></div>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="DocumentActionsContent"
    runat="server">
    <%if (GlobalSettings.Current.ReportViewerForTask) {%> 

        <div id="Cmenu1">
                <div class="Cacciones">
                    <span id="Cacciones-acciones">
                        <a id="caccionesname-acciones">Acciones</a>
                    </span>
                    <ul>
                        <li id="relatedAction-print">
                            <a rel="external">
                                <span style="background-image: url(<%= Url.Content("~/Content/Images/print.png")%>)" class="Caccionesico"></span>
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
    <div id="PopupValidateToDeleteMultiple"></div>

</asp:Content>
