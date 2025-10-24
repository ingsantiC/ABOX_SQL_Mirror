<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.CaseFolderListViewModel>" %>

<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Core.Membership" %>


<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">
       <%= Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "ListFunctions.js", "PopupSelectFolderLib.js", "BrowserFolderLib.js" }).Join().Compress().Render()%>
    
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

            <% if (!GlobalSettings.Current.UseRecycleBin || !(Request.QueryString["includeRemoved"] ?? string.Empty).Contains("true"))
              { %>
                    $("#moreMultipleActions>option[value*='Restore']").hide();
            <% }
              else
              { %>
                    $("#moreMultipleActions>option").not("[value*='Restore']").hide();
           <% } %>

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


                $("#format").attr('value', "application/pdf");
                $("#casefolderpage").attr('value', pageValue);
                $("#casefolderpagesize").attr('value', pageSizeValue);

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
                $("#casefolderpage").attr('value', pageValue);
                $("#casefolderpagesize").attr('value', pageSizeValue);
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
                $("#casefolderpage").attr('value', pageValue);
                $("#casefolderpagesize").attr('value', pageSizeValue);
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
                $("#casefolderpage").attr('value', pageValue);
                $("#casefolderpagesize").attr('value', pageSizeValue);
            });

            $("#exportcsv").click(function () {
                Csv();
            });

            $("#exportxml").click(function () {
                Xml();
            });

        });

        function Xml() {
            var xml = '<?xml version="1.0" encoding="utf-8"?>\n';

            $("#ListContent .grid").find("tr").each(function () {

                var cells = $(".tdhidden", this);
                if (cells.length > 0) {
                    xml += "<CaseFolder>\n";
                    for (var i = 0; i < cells.length; ++i) {
                        xml += '\t<' + $(".hiddenth").eq(i).text().replace(/ /g, "").replace("(", "").replace(")", "").replace("/", "").replace(",", "") + '>' + cells.eq(i).text() + '</' + $(".hiddenth").eq(i).text().replace(/ /g, "").replace("(", "").replace(")", "").replace("/", "").replace(",", "") + '>\n';
                    }
                    xml += "</CaseFolder>\n";
                }


            });

            var xmldownload = new Blob([new Uint8Array([0xEF, 0xBB, 0xBF]), xml], {
                type: "text/xml;charset=utf8"
            });

            $("#exportxml").attr({
                download: "CaseFolders.xml",
                href: URL.createObjectURL(xmldownload)
            });


        }

        function Csv() {
            

            var data = $("#ListContent .grid").find("tr")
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
                download: "CaseFolders.csv",
                href: URL.createObjectURL(csv)
            });
        }


        function exportResults(href) {
            
            var externalGuids = $('#externalGuids').val();
            //var preFormat = href.split("?")[1].split("=")[1];
            var format = $("#format").val();//preFormat.split("%2F")[0] + '/' + preFormat.split("%2F")[1];
            var casefolderpage = $("#casefolderpage").val();
            var casefolderpagesize = $("#casefolderpagesize").val();

            var url = '<%=Url.Action("List", "CaseFolders")%>';
            
            $('body').append('<form id="tempFormHelper" method="post" target="_blank" action="' + url + '">' +
                    '<input id="externalIds" type="hidden" name="externalIds" value="' + externalGuids + '"></input>' +
                    '<input id="format" type="hidden" name="format" value="' + format + '"></input>' +
                    '<input id="casefolderpage" type="hidden" name="casefolderpage" value="' + casefolderpage + '"></input>' +
                    '<input id="casefolderpagesize" type="hidden" name="casefolderpagesize" value="' + casefolderpagesize + '"></input>' +
                    '</form>');

            $('#tempFormHelper').submit();
            $('#tempFormHelper').remove();
        }
        

        //contador de check
        function countChecked() {
            //para la lista de expedientes
            if ($("input[name='toggle_check']").is(':checked')) {
                $("#countCheckCaseFolder").parent().attr("style", "width: 40px");
                $("#countCheckCaseFolder").attr("style", "display:");
                $("#countCheckCaseFolder").html("(" + ($("#ListContent input:checked").length - 1) + ")");
            } else {
                if ($("#ListContent input:checked").length <= 0) {
                    $("#countCheckCaseFolder").attr("style", "display:none");
                    $("#countCheckCaseFolder").parent().removeAttr("style");
                } else {
                    $("#countCheckCaseFolder").parent().attr("style", "width: 40px");
                    $("#countCheckCaseFolder").removeAttr("style");
                    $("#countCheckCaseFolder").html("(" + $("#ListContent input:checked").length + ")");
                }
            }
        };

        $("input[type=checkbox]").live("click", countChecked);
    </script>

</asp:Content>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <form name="searchForm" action="<%= Url.Action("Search", "Search", new {area="Network"}) %>" method="get">
    <div id="Busqueda">
       <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module = "Document", entity = "folder" });%>    </div>    
    </form>
    
    <%using (Html.BeginForm("List", "CaseFolders", FormMethod.Get))
    {%>          
    
    <%=Html.Hidden("externalGuids", Html.GetExternalGuids(Model.ExternalGuids))%>


        <% var url = HttpContext.Current.Request.Url.ToString();

            if (!url.ToLower().Contains("list?includeremoved=true"))
            { %>
                <div id="Filtros">
                        <fieldset id="Filtroscampos1">
                            <% Html.RenderPartial("ListFilter", Model.Filter); %>
                            <%= Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
                
                            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, "")%>
                
                            <%if (Model.Filter.IsActive)
                            { %>
                                <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, string.Format("resetFilter();location.href='{0}'", Url.Action("ResetFilter", new { area = "Document", paseSize = Model.ListInfo.PageSize })))%>
                            <%} %>

                            <a href="javascript:;" id="showFilters" class="vermas" <% if(((CaseFolderFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, MoreFilters") %></a>
                            <a href="javascript:;" id="hideFilters" class="vermenos" <% if(!((CaseFolderFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, HideFilters") %></a>
            
                        </fieldset>
                 </div>

            <% } %>
          
    <%}%>    
    
    <%using (Html.BeginForm("List", "CaseFolders", FormMethod.Post, new { id = "form", name = "form" }))
      {%>
      <%=Html.Hidden("destinationFolder")%>
       <%-- casefolder format--%>
      <%=Html.Hidden("format")%>
      <%=Html.Hidden("casefolderpage")%>
      <%=Html.Hidden("casefolderpagesize")%>

    <div id="ListContent">
        <div class="Caccioneslistado">

            <% var url = HttpContext.Current.Request.Url.ToString();
                bool havePermission = HttpContext.Current.User.IsInRole(Role.Partner) || HttpContext.Current.User.IsInRole(Role.Admin) || HttpContext.Current.User.IsInRole(Role.SuperUser); 
                
                if (url.ToLower().Contains("list?includeremoved=true"))
                {
                    if (havePermission)
                    { %>

                       <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.PagedItems.TotalItems, "Caccionesmultiples")%>

                  <%  }
                }
                else
                { %>

                  <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.PagedItems.TotalItems, "Caccionesmultiples")%>

               <% } %>  

            <div class="Caccionesindependientes">
            <% if (Model.CanNewCaseFolder)
               { %>
                 <%=Html.Button("newCaseFolder",Html.Resource("Core, New") + " " + Html.Resource("Document, caseFolder").ToLower(),HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "CaseFolders", new { hCaseFolderTypeId = "RootCaseFolderType", isCaseFolderTypeFixed = "false", GoUrl = HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()) })))%>
                <%
                }%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Document, CaseFolders"), true, false)%>
        <%
            Html.Grid(Model.PagedItems)
                .Columns(column =>
                             {
                                 var listHidden = DocumentSettings.Current.ListPropertiesHiddenForCaseFolder ?? string.Empty;
                                 bool isRemoved = url.ToLower().Contains("list?includeremoved=true"); 

                                 column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll("ListContent") + Html.Label("countCheckCaseFolder", "(0)", new { id = "countCheckCaseFolder", style = "display:none" })).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                                 
                                 if (Model.IsShowColumn("Name", listHidden)) column.For(p => p.IsClosed ? Html.ActionLink(p.Name, "Contents", "CaseFolders", new { Id = p.Code }, null).ToHtmlString() : Html.EditViewLink(p.Name, "Contents", "Edit", "CaseFolders", new { Id = p.Code })).Attributes(Class => "tdhidden").Encode(false).Named(isRemoved ? Html.Resource("Core, Name") : Html.OrderbyLink(Html.Resource("Core, Name"), "Name")).HeaderAttributes(new Hash(Class => "hiddenth"));

                                 column.For( p => Html.SubfolderInformationImage(p, false, true)).Attributes(new Func<object, object>[] { Class => "nombresubcarpeta", Moredetails => "true" }).Encode(false);
                                 
                                 // Muestra icono si el expediente esta completo
                                 //column.For(p => Html.Image(Url.Content("~/Content/Images/casefolder_completed.png"), Html.Resource("Document, completed"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsCompletedWithService(true)).Encode(false);

                                 // Muestra icono si el expediente esta archivado          
                                 column.For(p => Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsArchived).Encode(false);

                                 // Muestra icono si el expediente esta cerrado          
                                 column.For(p => Html.Image(Url.Content(string.Format("~/Content/Images/closed{0}.png", (p.IsRecord) ? "Certified" : "")), Html.Resource("Document, closed"))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsClosed).Encode(false);
                                 
                                  if (Model.IsShowColumn("Code", listHidden))  column.For(p => p.Code).Attributes(Class => "tdhidden").Named(isRemoved ? Html.Resource("Core, Code") : Html.OrderbyLink<CaseFolder>(Html.Resource("Core, Code"), x => x.Code)).HeaderAttributes(new Hash(Class => "hiddenth"));

                                  if (Model.IsShowColumn("Author", listHidden))  column.For(p => !p.Author.IsNullOrEmpty()
                                    ? string.Format("{0}", Html.ActionLink(p.Author, "Show", "Users", new { Id = p.Author, Area = "Network" }, null) ) : "").Attributes(Class => "tdhidden").Encode(false).Named(Html.Resource("Core, Author")).HeaderAttributes(new Hash(Class => "hiddenth"));

                                 if (Model.IsShowColumn("Description", listHidden))  column.For(p => p.Description!=null? p.Description.SingleString : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(isRemoved ? Html.Resource("Core, Description") : Html.OrderbyLink<CaseFolder>(Html.Resource("Core, Description"), x => x.Code)).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));

                                 //Muestra los documentos dentro del expediente (Se quita por tema de rendimiento y se reemplaza por un popup)
                                 /*column.For(p => Html.ActionLink(Html.CaseFolderInformation(p).ToHtmlString(), "CaseFolderExplore", "Browser", new { Id = p.Id }, null)).Encode(false).Named(Html.Resource("Documents", "Document"));*/
                                 
                                 if (GlobalSettings.Current.UseRecycleBin && (Request.QueryString["includeRemoved"] ?? string.Empty).Contains("true"))
                                 {
                                     column.For(p => p.IsRemoved ? Html.ActionLink(p.Folder.Title.SingleString, "Explore", "Browser", new { Id = p.Folder.Code }, null) : MvcHtmlString.Empty).Encode(false).Named(Html.Resource("Document, Folder"));
                                     //column.For(p => p.Author).Encode(false).Named(Html.Resource("Document, Author"));
                                 }
                                 
                                 if (Model.IsShowColumn("WorkflowState", listHidden)) column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Attributes(Class => "tdhidden").Named(Html.Resource("Core, State")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                 if (Model.IsShowColumn("WorkflowStateDate", listHidden)) column.For(p => Html.Resource("Workflow, " + p.WorkflowStateDate).SanitizeWorkflow()).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, WorkflowStateDate")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                 column.For(p => Html.DrawFolderImageByType(p, CaseFolderType.SmallEmptyCaseFolderImage, CaseFolderType.DefaultSmallEmptyFolderImageSource, CaseFolderType.SmallFilledCaseFolderImage, CaseFolderType.DefaultSmallFilledFolderImageSource, "Show", "CaseFolderTypes", new { Id = p.EntityType.Id }))
                                     .Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));

                                if (Model.IsShowColumn("EntityType", listHidden)) column.For(p => p.EntityType.Name.SingleString + "["+ p.EntityType.Code + "]").Attributes(Class => "tdhidden").Named(Html.Resource("Document, CaseFolderType")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                if (Model.IsShowColumn("Location", listHidden)) column.For(p => p.Folder != null ? p.Folder.Code : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Folder")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("Relations", listHidden)) column.For(p => p.HasRelations).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, Relations")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("Record", listHidden)) column.For(p => p.IsRecord).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Document, Record")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("RecordDateCreated", listHidden)) column.For(p => p.RecordDateCreated != null? p.RecordDateCreated.Value.ToLocalTime().ToString() : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Document, RecordDateCreated")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("RecordAuthor", listHidden)) column.For(p => !string.IsNullOrEmpty(p.RecordAuthor) ? p.RecordAuthor : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Document, RecordAuthor")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("RecordDateHashChecked", listHidden)) column.For(p => p.RecordDateHashChecked != null? p.RecordDateHashChecked.Value.ToLocalTime().ToString() : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Document, RecordDateHashChecked")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("RecordFile", listHidden)) column.For(p => p.RecordFile != null ? p.RecordFile.Name : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Document, RecordFile")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("CaseFolderHolders", listHidden)) column.For(p => p.CaseFolderHolders!=null? Model.CaseFolderHolder(p.CaseFolderHolders):string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("CaseFolderHolders")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("Completed", listHidden)) column.For(p => p.IsCompleted).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Document, Completed")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("Labeled", listHidden)) column.For(p => p.IsLabeled).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, Labeled")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("LabeledDate", listHidden)) column.For(p => p.LabeledDate != null? p.LabeledDate.Value.ToLocalTime().ToString() : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Document, LabeledDate")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("WorkflowId", listHidden)) column.For(p => p.WorkflowId).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Workflow,WorkflowId")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("WorkflowName", listHidden)) column.For(p => !string.IsNullOrEmpty(p.WorkflowName)? p.WorkflowName : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Workflow,WorkflowName")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("EntityDiscriminator", listHidden)) column.For(p => p.EntityDiscriminator).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Document, EntityDiscriminator")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("Language", listHidden)) column.For(p => !string.IsNullOrEmpty(p.Language)? p.Language : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, Language")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("MetaTitle", listHidden)) column.For(p => !string.IsNullOrEmpty(p.MetaTitle.SingleString)? p.MetaTitle.SingleString : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, MetaTitle")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("MetaDescription", listHidden)) column.For(p => p.MetaDescription != null ? p.MetaDescription.SingleString : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, MetaDescription")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("MetaKeyWords", listHidden)) column.For(p => Model.MetaKeyWords(p.MetaKeyWords)).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, KeyWords")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("RiskLevelInformation", listHidden)) column.For(p => !string.IsNullOrEmpty(p.RiskLevelInformation) ? p.RiskLevelInformation : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, CaptionLevelRiskPermission")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("MotiveRiskInformation", listHidden)) column.For(p => !string.IsNullOrEmpty(p.MotiveRiskInformation) ? p.MotiveRiskInformation : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, LabelMotiveRiskPermission")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("MotiveRiskInformation", listHidden)) column.For(p => !string.IsNullOrEmpty(p.ExpiryDateRiskInformation) ? p.ExpiryDateRiskInformation : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, LabelExpiryDateRiskPermission")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("AssingPermission", listHidden)) column.For(p => p.IsAssingPermission).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Document, IsAssingPermission")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("ExecutePermission", listHidden)) column.For(p => p.IsExecutePermission).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Document, IsExecutePermission")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("GlobalDate", listHidden)) column.For(p => !string.IsNullOrEmpty(p.GlobalDate) ? p.GlobalDate : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, GlobalDate")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("LocalDate", listHidden)) column.For(p => !string.IsNullOrEmpty(p.LocalDate) ? p.LocalDate : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, LocalDate")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("Removed", listHidden)) column.For(p => p.IsRemoved).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, IsRemoved")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                 
                                if (Model.IsShowColumn("DateCreated", listHidden)) column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Attributes(Class => "tdhidden").Named(isRemoved ?  Html.Resource("Core, DateCreated") : Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                if (Model.IsShowColumn("DateModified", listHidden)) column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Attributes(Class => "tdhidden").Named(isRemoved ? Html.Resource("Core, DateModified") :Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified", "document")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                if (Model.IsShowColumn("OfficialDate", listHidden)) column.For(p => p.OfficialDate != null ? p.OfficialDate.Value.ToLocalTime().ToString() : string.Empty).Attributes(Class => "tdhidden", style => "display:none").Named(isRemoved ? Html.Resource("Core, OfficialDate"): Html.OrderbyLink(Html.Resource("Core, OfficialDate"), "OfficialDate", "document")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("TrdVersionId", listHidden)) column.For(p => Model.ConvertIdVersionTrd(p.TrdVersionId)).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, VersionTrd")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                if (Model.IsShowColumn("TrdEntityType", listHidden)) column.For(p => Model.ConvertIdTrdEntityType(p.TrdEntityType)).Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, TrdEntityType")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                             })
                             .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, CaseFolders").ToLower())))
                             .Render();
        %>
        
        <div class="Caccioneslistado">
            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.PagedItems.TotalItems, "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                        <% if (Model.CanNewCaseFolder)
                        {%>
                            <%=Html.Button("newCaseFolder",Html.Resource("Core, New") + " " + Html.Resource("Document, caseFolder").ToLower(),HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "CaseFolders", new { GoUrl = HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()) })))%>
                        <%}%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Document, CaseFolders"), false, false)%>
    </div>
    <%}%>
    
     <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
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