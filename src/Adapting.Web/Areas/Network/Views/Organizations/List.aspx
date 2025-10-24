<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Models.Membership" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<OrganizationListViewModel>" %>

<asp:Content ContentPlaceHolderID="ContentWrapper" ID="OrganizationTypeListContent" runat="server">
    <%=Html.Include().Scripts(new[] { "BrowserOrganizationLib.js","jquery.treeview.async.js", "jquery-ui-treeview.js"}).Join().Compress().Render()%>
    <%= Html.AddScript("~/Content/Javascript/ListFunctions.js")%>
    <script type="text/javascript">
        $(document).ready(function () {

            const param = window.location.search;
            const pathName = window.location.pathname;

            var actionbox = document.querySelector("#contenedor div#envoltorio div#cuerpo div#Cmenu1 div.Cacciones ul");
            var li = document.createElement('li');
            li.id = "relatedAction-folder_small";
            li.innerHTML = "<a href=\"#\" onclick=\"javaScript:RequestConfirmation('Atención, esta acción de creación de estructura de carpeta no se puede deshacer, ¿desea continuar?','<%= Url.Action("CreateEntityHierarchy", "CreateEntityHierarchyFromOrganization",new {area = "CreateEntityHierarchyFromOrganization", orgcode = ((OrganizationsFilter)Model.Filter).Parent != null ? ((OrganizationsFilter)Model.Filter).Parent.Code : Model.RootParents[0].Code})%>')\"><span class=\"Caccionesico\" style=\"background-image: url(<%=Url.Content("~/Content/Images/folder_small.png")%>);\"></span> Crear Jerarquia</a>";
            actionbox.appendChild(li);

            (function () {
                let nodeListA = Array.from(document.querySelectorAll('ul >li > span >a'));
                nodeListA.map(e => {
                    return e.href = e.href.replace('/ListFrag?', '/List?');
                })
            })();

            //CSV

            $("#exportcsv").click(function () {
                Csv();
            })

            //XML
            $("#exportxml").click(function () {
                Xml();
            });

            // Imprimir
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

            //PDF
            $("#relatedAction-exportpdf > a ").hover(function () {
                let paramAux = '';
                var pageSizeValue = $("#DwlPager option:selected").text();
                var page = $(".pagination > strong").last().text();

                var pageValue = page.split('-')[0];
                var pageSizeValue = page.split('-')[1];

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

            //CVS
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
            });

            
            let filterActiveAndSendState = "<%=Model.GetFilterIsActiveAndSendState(Model)%>";
            let filterstate = "<%=Model.GetFilterState(Model)%>";
            if (filterActiveAndSendState == 'True' && filterstate == '') {
                 $("#state option[value='enabled']").attr("selected", true);
            }
            else
            {
                $("#state option[value='"+filterstate+"']").attr("selected", true);
        }

        });


        function Csv() {
            var data = $("#ListContent .grid").find("tr")
                .map(function () {
                    return $(this).find(".hiddenth,.tdhidden").map(function () {

                        return $(this).text();

                    }).get().join(";")
                }).get().join("\n")

            var csv = new Blob([new Uint8Array([0xEF, 0xBB, 0xBF]), data], {
                type: "text/csv;charset=utf8"
            });

            $("#exportcsv").attr({
                download: "Organizations.csv",
                href: URL.createObjectURL(csv)
            });
        }

        function Xml() {
            var xml = '<?xml version="1.0" encoding="utf-8"?>\n';

            $("#ListContent .grid").find("tr").each(function () {

                var cells = $(".tdhidden", this);
                if (cells.length > 0) {
                    xml += "<Organization>\n";
                    for (var i = 0; i < cells.length; ++i) {
                        xml += '\t<' + $(".hiddenth").eq(i).text().replace(/ /g, "").replace("(", "").replace(")", "").replace("/", "").replace(",", "") + '>' + cells.eq(i).text() + '</' + $(".hiddenth").eq(i).text().replace(/ /g, "").replace("(", "").replace(")", "").replace("/", "").replace(",", "") + '>\n';
                    }
                    xml += "</Organization>\n";
                }


            });

            var xmldownload = new Blob([new Uint8Array([0xEF, 0xBB, 0xBF]), xml], {
                type: "text/xml;charset=utf8"
            });

            $("#exportxml").attr({
                download: "Organization.xml",
                href: URL.createObjectURL(xmldownload)
            });
        }
        
        //contador de check
        function countChecked() {
            //para la lista de organizaciones
            var countOrg = $("#ListContent input:checked").length;
            if ($("input[name='toggle_check']").is(':checked')) {
                countOrg = countOrg - 1;
            }
            $("#countCheckOrg").html("(" + countOrg + ")");
        };
        
        $("input[type=checkbox]").live("click", countChecked);
    </script>
    
    <div id="Ccontenidocontenido3columnas">
        <div id="Cexplorador">
            <h2>
                <%= Html.Resource("Document, Browser")%>
                <span style="display: block; width: 100%; text-align: right;">
                    <%= Html.ActionLink(Html.Resource("Core, AllOrganizations"), "List", "Organizations", new { all = true, parentId = "null" }, new { })%>
                </span>
            </h2>
          
                <%=Html.RenderTree<Organization, Guid>("browser", "tipodoc", "filetree treeview-famfamfam", "Organizations", "List", GlobalSettings.Current.ExplorerMaxLevel, Model.RootParents, c => c.Name, ((OrganizationsFilter)Model.Filter).SelectedParentsOrganizations,false,true)%> 
        </div>
        
        <div id="Ctextocontenido" class="explorador">
            <%using (Html.BeginForm("Search", "Search", FormMethod.Get))
              {%>
            <div id="Busqueda">
               <%=Html.Hidden("module", "Core")%>
               <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module = "Network", entity = "Organization" });%>            </div>
            <%}%>
            <% Html.RenderPartial("ListTitle", Model.Filter); %>
            <div id="Filtros">
                <%using (Html.BeginForm("List", "Organizations", FormMethod.Get))
                  {%>
                <fieldset id="Filtroscampos1">
                    <% Html.RenderPartial("ListFilter", Model.Filter); %>
                    <%= Html.SubmitButton("Apply", Html.Resource("Core, ApplyFilter"))%>
                    
                    <%if (Model.Filter.IsActive)
                    { %>
                        <%= Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, string.Format("resetFilter();location.href='{0}'", Url.Action("ResetFilter", new { paseSize = Model.ListInfo.PageSize})))%>
                    <%} %>
                    
                    <a href="javascript:;" id="showFilters" class="vermas" <% if (((OrganizationsFilter)Model.Filter).ShowFullFilter){%> style="display: none;" <%}%>><%= Html.Resource("Core, MoreFilters") %></a>
                    <a href="javascript:;" id="hideFilters" class="vermenos" <% if (!((OrganizationsFilter)Model.Filter).ShowFullFilter){%> style="display: none;" <%}%>><%= Html.Resource("Core, HideFilters") %></a>
                </fieldset>
                <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
                <%} %>
            </div>
            
            <%using (Html.BeginForm("MultipleDelete", "Organizations", FormMethod.Post, new { id = "form" }))
              {%>
                <div id="ListContent">
                    <div class="Caccioneslistado">
                        <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                        <div class="Caccionesindependientes">
                            <%= Html.Button("newOrganization", Html.Resource("Core, NewF") + " " + Html.Resource("Core, Organization").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New", "Organizations", new {parentId=((OrganizationsFilter)Model.Filter).Parent==null ?"":((OrganizationsFilter)Model.Filter).Parent.Id.ToString(),organizationType=((OrganizationsFilter)Model.Filter).OrganizationType==null ?"":((OrganizationsFilter)Model.Filter).OrganizationType.Id.ToString()}) + "'")%>
                        </div>
                    </div>
                    <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, Organizations"), true, Model.Filter.IsActive)%>
                    <% Html.Grid(Model.PagedItems)
                                .Columns(column =>
                                {

                                    column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll() +" "+ Html.Label("countCheckOrg", "(0)", new { id = "countCheckOrg" })).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnamed"));
                                    column.For(p => Html.EditViewLink(p.Name, "Show", "Edit", "Organizations", new { Id = p.Code }, new { Id = p.Code }) + (Html.ImageActionLink(Url.Content("~/Content/Images/folder_info.gif"), p.Name, "Show", "Organizations", new { Id = p.Code }))).Attributes(Class => "tdhidden").Encode(false).Named(Html.OrderbyLink<Organization>(Html.Resource("Core, Name"), x => x.Name)).HeaderAttributes(new Hash(Class => "hiddenth"));
                                    column.For(p => p.Code).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.Resource("Core, Code"),"Code")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                    column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                    column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Attributes(Class => "tdhidden").Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified")).HeaderAttributes(new Hash(Class => "hiddenth"));
                                    column.For(p => p.Enabled ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.Resource("Core, Enabled"));
                                    column.For(p => p.Enabled ? "Si" :"No").Attributes(Class => "tdhidden", style => "display:none").Named(Html.Resource("Core, Enabled")).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                    column.For(p => Html.ActionLink(p.GetNotHiddenUsers().Count().ToString(), "List",  "Users", new { organization=p.Id.ToString(), area = "Network"},null)).Attributes(Class => "tdhidden").Encode(false).Named(Html.Resource("Core, NumEntity", Html.Resource("Core, Users"))).HeaderAttributes(new Hash(Class => "hiddenth"));
                                    column.For(p => p.Roles).Attributes(Class => "tdhidden", style => "display:none").Named("Roles").HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                    column.For(p => p.OrganizationGroups).Attributes(Class => "tdhidden", style => "display:none").Named("Grupo de organizaciones").HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                    column.For(p => p.OrganizationType).Attributes(Class => "tdhidden", style => "display:none").Named("Tipo de organizacion").HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                    column.For(p => p.Parent).Attributes(Class => "tdhidden", style => "display:none").Named("Padre").HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));
                                    
                                    if (!string.IsNullOrEmpty(GlobalSettings.Current.MetadataForOrganization))
                                    {
                                        foreach (var metadata in GlobalSettings.Current.MetadataForOrganization.Split(','))
                                        {
                                            if (!string.IsNullOrEmpty(metadata))
                                            {
                                                column.For(p => Model.metadataOrganization(p, metadata)).Attributes(Class => "tdhidden", style => "display:none").Named("Info.empresa."+metadata).HeaderAttributes(new Hash(Class => "hiddenth", style => "display:none"));;
                                        
                                            }
                                        }     
                                    }

                               }).Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, Organizations").ToLower()))).Render(); %>
                        <div class="Caccioneslistado">
                            <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                            <div class="Caccionesindependientes">
                                <%= Html.Button("newOrganization", Html.Resource("Core, NewF") + " " + Html.Resource("Core, Organization").ToLower(), HtmlButtonType.Button, "location.href='" + Url.Action("New", "Organizations", new {parentId=((OrganizationsFilter)Model.Filter).Parent==null ?"":((OrganizationsFilter)Model.Filter).Parent.Id.ToString(),organizationType=((OrganizationsFilter)Model.Filter).OrganizationType==null ?"":((OrganizationsFilter)Model.Filter).OrganizationType.Id.ToString()}) + "'")%>
                            </div>
                        </div>
                <%=Html.ExtendedPager(Model.PagedItems.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Organizations"), false, Model.Filter.IsActive)%>
                </div>
            <%}%>
    </div>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="MenuPlaceHolder" ID="MenuWrapper" runat="server">
            <div id="Cmenu1">
                <div class="Cacciones">
                    <span id="Cacciones-acciones">
                        <a id="caccionesname-acciones">Acciones</a>
                    </span>
                    <ul>
                        <li id="relatedAction-print">
                            <a rel="external"><span style="background-image: url(/Content/Images/print.png);" class="Caccionesico"></span>Imprimir</a>
                        </li>
                        <li id="relatedAction-exportpdf">
                            <a rel="external"><span style="background-image: url(/Content/Images/exportpdf.png);" class="Caccionesico"></span>Reporte en PDF</a>
                        </li>
                        <li id="relatedAction-exportcsv">
                            <a id="exportcsv"><span style="background-image: url(/Content/Images/exportcsv.png);" class="Caccionesico"></span>Reporte en Csv</a>
                        </li>
                        <li id="relatedAction-exportxml">
                            <a id="exportxml"><span style="background-image: url(/Content/Images/exportXml.png);" class="Caccionesico"></span>Reporte en Xml</a>
                        </li>
                    </ul>
                </div>
            </div>
    <script type="text/javascript">
        $('#relatedAction-generateFolders').click(function() {
            var result = confirm('ATENCIÓN: Esta acción crea o actualiza la jerarquía completa de carpetas de su repositorio a partir del árbol actual de organizaciones. ¿Está seguro de continuar? Esta acción podría demorar bastantes minutos y bloquear al resto de usuarios');
            if (result == false) {
                return false;
            }
        });
    </script>

    <!-- fin #Cmenu1 -->
</asp:Content>
