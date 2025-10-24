<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<BrowserViewModel>" %>

<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>


<%--Este popup muestra los documentos de un expediente en el explorador en popups--%>
<asp:Content ContentPlaceHolderID="ScriptSetup" ID="ScriptSetup" runat="server">
    
    <%=Html.Include().Scripts(new[] { "jquery-ui-treeview.js", 
                                      "jquery.treeview.async.js", 
                                      "BrowserFolderLib.js", 
                                      "ListFunctions.js",
                                      "adapting.common.js", 
                                      "adapting.extensions.popups.folder-selection-with-filter.js",
                                      "jquery.fileDownload.js"
                                    }).Join().Compress().Render()%>

    <script type="text/javascript">
        
        var folderSelectionN = adapting.extensions.popups["folder-selection-with-filter"];
        //var casefolderField = casefolderField || adapting.extensions.fields.CaseFolderLink;
        
        $(document).ready(function () {
            
            //Esta funcion se encuentra en SelectPopup.Master
            MoreFolderDetailAjax();
            
            var allowSelectOnlyCaseFoldersF=<%=Model.AllowSelectOnlyCaseFolders.ToString().ToLower() %>,
                allowOnlyFoldersF=<%=Model.AllowOnlyFolders.ToString().ToLower() %>,
                mainPopup = $("#Popup<%=Model.PopupName %>"),
                popupFolderExplorer = folderSelectionN["folder-explorer"],
                popupFolderFilter = folderSelectionN["folder-filter"],
                popupFolderTree = folderSelectionN["folder-tree"],
                popupFolderPaginator = folderSelectionN["folder-paginator"],
                folderExplorerItemClickEvent = popupFolderExplorer.events.itemClick('<%=Model.SimpleCaseFolderResult %>', '<%=Model.Prefix%>', mainPopup),
                applyfilterEvent = popupFolderFilter.events.applyFilter('<%=Model.SimpleCaseFolderResult %>', '<%=Model.Prefix%>', allowOnlyFoldersF, mainPopup, true,{allowSelectOnlyCaseFolders:allowSelectOnlyCaseFoldersF}),
                resetfilterEvent = popupFolderFilter.events.resetFilter('<%=Model.SimpleCaseFolderResult %>', '<%=Model.Prefix%>', allowOnlyFoldersF, mainPopup, true,{allowSelectOnlyCaseFolders:allowSelectOnlyCaseFoldersF}),
                folderTreeItemClickEvent = popupFolderTree.events.itemClick('<%=Model.Prefix%>', allowOnlyFoldersF, mainPopup, true, {allowSelectOnlyCaseFolders:allowSelectOnlyCaseFoldersF}),
                exploreResourceClickEvent = folderSelectionN.exploreResouce('<%=Model.SimpleCaseFolderResult %>', '<%=Model.Prefix%>', allowOnlyFoldersF, mainPopup, true,{allowSelectOnlyCaseFolders:allowSelectOnlyCaseFoldersF}),
                folderPaginatorItemClickEvent = popupFolderPaginator.events.itemClick('<%=Model.Prefix%>', mainPopup,{allowSelectOnlyCaseFolders:allowSelectOnlyCaseFoldersF}),
                
                folderExplorerItemsSelector = mainPopup.find(".item_check"),
                filterApplyButtonSelector = mainPopup.find('#Filtros [name="Apply"]'),
                filterResetButtonSelector = mainPopup.find('#Filtros [name="Remove"]'),
                folderExplorerPaginatorItemsSelector = mainPopup.find('#Subcarpetas').find('.prefixListContent_folder'),
                itemsSelectedSelector = mainPopup.find(".row"),
                popupTreeElementsSelector = $("#<%=Model.Prefix%>popupbrowser a"),
                elementsToExplore = mainPopup.find(".ajaxExplore"),

                closeFunction = function (event, ui) {
                    folderExplorerItemsSelector.die("click", folderExplorerItemClickEvent);
                    folderExplorerPaginatorItemsSelector.die("click", folderPaginatorItemClickEvent);
                    itemsSelectedSelector.die("click", selectedRowClickEvent);
                    popupTreeElementsSelector.die("click", folderTreeItemClickEvent);
                    elementsToExplore.die("click", exploreResourceClickEvent);
                    mainPopup.unbind("dialogclose", closeFunction);
                },

                selectedRowClickEvent = function () {
                    folderSelectionN.deleteTarget(this);
                };

            

            filterResetButtonSelector.hide();

            //evento cerrar el popup
            mainPopup.bind("dialogclose", closeFunction);

            //evento click en elemento del explorador de carpetas
            folderExplorerItemsSelector.live("click", folderExplorerItemClickEvent);

            //evento aplicar filtro
            filterApplyButtonSelector.click(applyfilterEvent);

            //evento resetear filtro
            filterResetButtonSelector.click(resetfilterEvent);

            //evento click en item del paginador
            folderExplorerPaginatorItemsSelector.live("click", folderPaginatorItemClickEvent);

            //evento click en los elementos seleccionados
            itemsSelectedSelector.live("click", selectedRowClickEvent);

            //evento click a elemento en el arbol
            popupTreeElementsSelector.live("click", folderTreeItemClickEvent);

            //evento explorar elemento
            elementsToExplore.live("click", exploreResourceClickEvent);

            $(function () {

                $("#PopupajaxLoader").ajaxStart(function () {
                    $(this).show();
                });
                $("#PopupajaxLoader").ajaxStop(function () {
                    $(this).hide();
                });
            });

            var selectedsdiv = mainPopup.find("#Ccontenidocontenidopopup").find(".picker-target-list");
            var smartBrowserSelectedLink = mainPopup.find('#Ubicacion .liactivo .ajaxExplore');
            var chkId = smartBrowserSelectedLink.parent('li').attr('id');
            if(!allowSelectOnlyCaseFoldersF){
                selectedsdiv.append('<span class="row" id="<%=Model.Prefix %>_' + chkId + '" >' + smartBrowserSelectedLink.text() + ' </span> ');
            }   
            
            var hideBrowser = '<%=Model.HideBrowser%>';
            
            if(hideBrowser == 'True') {
                $('#Ccontenidocontenidopopup').find('#Ctextocontenido').css("width", "98%"); 
            }


            // Al presionar cualquier tecla sobre el metadato CasefolderLink
            $("#" + "exactCaseFolderCode").keydown(function (e) {
                // BackSpace || Delete
                var toSearch = $("#exactCaseFolderCode").val();
                if (e.which == 13 && toSearch.length > 0) {
                    $("#DoAutocomplete").val("true");
                    $("#exactCaseFolderCode").autocomplete( "search", toSearch);
                } else if (e.which == 8 || e.which == 46) {
                    $("#exactCaseFolderCode").autocomplete( "close" );
                    $("#DoAutocomplete").val("false");
                }else
                {
                    $("#DoAutocomplete").val("false");
                }
            });

            // Submit del formulario del documento
            $("form").submit(function () {
                if ($("#" + "exactCaseFolderCode").val() == "") {
                    $("#field" + "exactCaseFolderCode").val("");
                }
                //$("#" + fieldName + "orgForm").remove();
            });
          
            $("#" + "exactCaseFolderCode").autocomplete({
                // Carga el resultado de lo digitado en el metadato
                source: function (request, response) {
                    var doAutocomplete = $("#DoAutocomplete").val();
                    if(doAutocomplete == "True" || doAutocomplete == "true") {
                        //$("#" + fieldName + "orgForm").remove();
                        var mainPopup1 = $("#Popup<%=Model.PopupName %>");
                        var smartBrowserSelectedLink1 = mainPopup1.find('#casefolderSelected');
                        var chkId1 = smartBrowserSelectedLink1.attr('value')/*.parent('li').attr('id')*/;
                        
                        $.ajax({
                            url: AppConfig.baseUrl + "Document/CaseFolders/GetCasefoldersWithFilterType",
                            type: 'post',
                            dataType: "json",

                            data: {
                                csfName: $("#" + "exactCaseFolderCode").val(),
                                folder: chkId1,
                                caseFolderTypeId: $("#CaseFolderType").val()
                            },

                            success: function(data) {
                                if(data.length == 1) {
                                    addCaseFolderByCode(data[0]);
                                } else {
                                    $(".ui-autocomplete").css('background-color', 'white');

                                    //setVisibleActions(fieldName, true, false, false, false);

                                    // Si hay expedientes que comiencen con la cadena digitada
                                    if (data != "") {
                                        response($.map(data, function(item) {

                                            return {
                                                label: item.name + " (" + item.code + ")",
                                                name: item.name + " (" + item.code + ")",
                                                value: item.name,
                                                id: item.id
                                                
                                            }
                                        }));

                                        // Si NO hay expedientes que comiencen con la cadena digitada
                                    } else {

                                        $(".ui-autocomplete").hide();

                                        if ($("#" + "exactCaseFolderCode").val() != "") {

                                            $("#field" + "exactCaseFolderCode").val("");

                                        }
                                    }
                                }
                            }
                        });
                    }
                },
                
                // Al seleccionar uno de los expedientes
                select: function (event, ui) {

                    $(".ui-autocomplete").hide();

                    if ($("#" + "exactCaseFolderCode").val() != "") {
                        addCaseFolderByCode(ui.item);
                    }
                }
            }); 
        
           smartBrowserFolderToBrowser();

        });

            function addCaseFolderByCode(data) {
                //var caseFolderExactCode = $('#exactCaseFolderCode').val();
                //$.ajax({
                    //type: "POST",
                    //url: AppConfig.baseUrl + "Document/CaseFolders/GetSimpleCaseFolder",
                    //data: "code=" + caseFolderExactCode,
                //success: function (data) {
                        //alert(data.id);
                        var chkId = '<%=Model.Prefix %>_' + data.id,
                        selectedsdiv,
                        elementsContainer,
                        chkIdSelector=$('#' + chkId);
                        if (data != "") {
                            if ($('#' + chkId+'.row').length == 0) {
                                selectedsdiv = $('#<%=Model.Prefix %>-picker-target-list');
                                console.log('selectedsdiv: ',selectedsdiv);
                                selectedsdiv.empty();
                                elementsContainer = chkIdSelector.parents("#popupContent");
                                elementsContainer.find(".item_check").attr("checked", false);
                                chkIdSelector.attr("checked", true);
                                selectedsdiv.append('<span class="row" id="' + chkId + '" >' + data.name + ' </span> ');
                            }

                        }
                    //}
                //});
            }
        
        
        function addFolderByCode() {
            
            var documentExactCode = $('#exactFolderCode').val();
            
            $.ajax({
                
                type: "POST",
                url: AppConfig.baseUrl + "Document/Folders/GetSimpleFolder",
                data: "code=" + documentExactCode,
                
                success: function (data) {
                    
                    var chkId = '<%=Model.Prefix %>_' + data.id,
                            selectedsdiv,
                            chkIdSelector=$('#' + chkId);
                    
                        if (data != "") {
                            if ($('#FolderSelection_' + chkId).length == 0) {
                                chkIdSelector.attr("checked", true);
                                chkIdSelector.closest("tr").addClass("gridrow_selected");
                                selectedsdiv = $('#<%=Model.Prefix %>-picker-target-list');
                                selectedsdiv.empty();
                                selectedsdiv.append('<span class="row" id="' + chkId + '" >' + data.name + ' </span> ');
                            }
                        }
                    }
                });
        }
        

        function deletetarget(p) {
            var thisId = $(p).attr("Id");
            var Id = thisId.substring(7, thisId.length);

            $(p).parents("#Ccontenidocontenidopopup").find("#" + Id).attr("checked", false);
            $(p).parents("#Ccontenidocontenidopopup").find("#check_all").attr('checked', false);
            $(p).remove();
        }

        function resetselectedtargets() {

            $(".picker-target-list > .row").each(function () {
                deletetarget(this);
            });

        }
		//solucion del tiquet #4812
		function smartBrowserFolderToBrowser(){
			//if(!$("#PopupFolderSelection").is(":visible")){return };
            //Deshabilita carpetas de la migas que no aparecen en el arbol y Modificar las rutas de migas para expedientes, de Contents a Browser
            $("#popupContent #Ubicacion #smartBrowser li a:visible").each(function (i, e) {
                if(e.href.includes("Browser/Explore")){
                    var folderintree = $("#PopupFolderSelection #Ccontenidocontenidopopup #Cexplorador a[href='" + e.pathname + "']");
                    if (folderintree.length > 0 && !folderintree.text()) { $(e).click(function(){return false}).attr("href","#")};
                }else if (e.href.includes("CaseFolders/Contents")) {
                    $(e).attr("href",e.pathname.replace("CaseFolders/Contents", "Browser/CaseFolderExplore"));
                };
            });
            //Se añade un boton/icono que permite recargar el popup #4842
            $("#popupContent #Ubicacion #smartBrowser").filter(":visible").append('<li id="refresh">'+
                '<a href = "#" onclick = "$(\'#PopupFolderSelection\').dialog(\'close\');$(\'#PopupFolderSelection\').dialog(\'open\');" style="padding:2px" title="<%= Html.Resource("Core, GotoEntity",Html.Resource("Core, Init"))%>">'+
                '<img src="' + AppConfig.baseUrl + 'Content/Images/restart.png" style="width:12px">' +
                '</a></li>');
        }
    </script>
</asp:Content>
<asp:Content ContentPlaceHolderID="ContentBody" ID="BodyContent" runat="server">
    <div id="Ccontenidocontenidopopup">
            
            <%=Html.Hidden("showClosedFolders",false) %>
            <%= Html.Hidden("browserHasCaseFolders",false)%>
            <%= Html.Hidden("holderSelectorPopup",Model.PopupHolderSelector)%>
            <%= Html.Hidden("PopupFolderSelection") %>
            <%= Html.Hidden("DoAutocomplete", false) %>
            <%= Html.Hidden("CaseFolderType", Model.caseFolderTypeFilter == null ? string.Empty : Model.caseFolderTypeFilter.Id.ToString()) %>
        

        <% if(!Model.HideBrowser)
        { %>
        <div id="Cexplorador">
            <h2><%= Html.Resource("Document, Browser") %></h2>
                <%= Html.RenderFolderTree(string.Format("{0}popupbrowser",Model.Prefix), "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.Roots, c => ("<a href='" + Url.Action("Explore", "Browser", new { area = "Document", Id = c.Code }) + "'>" + Html.Label(c.Name) + "</a>"), x=>x==Model.ExceptionFolder || x.IsArchived || x.IsClosed,false)%>
        </div>
        <%}%>
        
        <div id="Ctextocontenido" class="<%= Model.HideBrowser ? "explorador-expanded" : "explorador"%>">
                    <div id="Filtros">
                        <%= Html.Hidden("PopupFolderSelectionWithFilter") %>
                        <%= Html.Partial("PopupFolderSelectionFilter", Model.Filter)%>
                    </div>
            <div id="popupContent">
                <%=Html.Hidden("casefolderSelected",Model.Item.Id) %>
                <h2>
                    <%=Html.Label(Model.Item.Name) %></h2>
                <div id="Busqueda">
                </div>
                <div id="Ubicacion">
                    <%=Html.SmartBrowser("smartBrowser", Model.Item, false,true) %>
                </div>
     
                <div id="folderListContent">
                    <div id="Subcarpetas">
                        <h3>
                            <%=string.Format("{0}/{1}", Html.Resource("Document, Folders"),Html.Resource("Document, CaseFolders"))%></h3>
                        <% Html.Grid(Model.SubFoldersPaged)
                            .Columns(column =>
                        {

                            column.For(p => (Html.ShowFolderCheck(p, Model.AllowOnlyFolders,Model.AllowSelectOnlyCaseFolders,Model.PreventSelectClosedFolders)) ? Html.CheckThis(string.Format("{0}_{1}", Model.Prefix, p.Id)) : null).Attributes(new Func<object, object>[] { Class => "checksubcarpeta" }).Encode(false);

                            column.For(p => Html.SubfolderImageLink(p, true)).
                                Attributes(new Func<object, object>[] { Class => "imagensubcarpeta" }).
                                Encode(false);
                            column.For(p => (p as CaseFolder) != null ? Html.CaseFolderRelationInformationLink(Url, p, true, Model.Prefix) : Html.SubfolderInformationLink(p, true, Model.Prefix)).
                                                     Attributes(new Func<object, object>[] { Class => "nombresubcarpeta", Moredetails => "Document/Documents/GetMinFolderInfo" }).
                                                     Encode(false);
                            /*column.For(
                                 p => (p as CaseFolder) != null
                                 ? string.Format("({0}/{1} + {2} docs)", (p as CaseFolder).GetLinkedDocuments().Count(), (p as CaseFolder).CaseFolderHolders.Count, (p as CaseFolder).Documents.Where(x => x.IsActiveVersion).Except((p as CaseFolder).GetLinkedDocuments()).Count())
                                 : string.Empty).
                                 Attributes(new Func<object, object>[] { Class => "contenidosubcarpeta" }).
                                 Encode(false);*/

                        })
                        .RenderUsing(new SubFolderGridRenderer())
                        .Empty(Html.Resource("Document, NoEntityFound", Html.Resource("Document, CaseFolders").ToLower()))
                        .Render();
                        %>
                        <%=Html.ExtendedPager(Model.SubFoldersPaged, Html.Resource("Document, CaseFolders"),false,Model.Filter!=null && Model.Filter.FolderFilter.IsActive, true, "folder")%>
                    </div>
                </div>
            </div>
            <div style="display: none; width: 100%; text-align: center;" id="PopupajaxLoader">
                <br />
                <img src="<%= this.ResolveUrl("~/Content/Images/ajax-loader.gif") %>" alt="loading" />
            </div>
                        <h3>
                <%=Html.Resource("Core, Selected") %>:</h3>
            <div id="Popupseleccionados">
                <div id="<%=Model.Prefix%>-picker-target-list" class="picker-target-list">
                </div>
            </div>
            <div style="margin-left: 5px;">
            <%if (Model.AllowSelectOnlyCaseFolders && Model.SimpleCaseFolderResult)
              {%>
                <b style="border-left-width: 1px;"><%=Html.Resource("Core, ExactCaseFolderCode")%>: </b>
                <%=Html.TextBox("exactCaseFolderCode", "", new { style = "margin-left: 8px;" })%>
                <%=Html.HelpTooltip(Html.Resource("Helps, exactCaseFolderCodeHelp"), 0,false,"exactCaseFolderCodeHelp", Html.S("exactCaseFolderCodeHelp", "Helps"))%>
                <!--input type="submit" name="addExactCode" onclick="javaScript:addCaseFolderByCode()" value="<--%=Html.Resource("Core, AddEntity", new object[] {""})%>"/--> 
                               
                <%
              }%>
                
            <!--<div style="margin-left: 5px;">
                    <b style="border-left-width: 1px;"><%=Html.Resource("Core, ExactCode") %>: </b>
                    <%=Html.TextBox("exactFolderCode", "", new { style = "margin-left: 8px;" })%>
                    <input type="submit" name="addExactCode" onclick="javaScript:addFolderByCode();" value="<%=Html.Resource("Core, AddEntity",new object[]{""}) %>"/>   
                          
                    <input type="submit" name="Borrar" onclick="javaScript:resetselectedtargets();" value="<%=Html.Resource("Core, ClearSelectedElements") %>"/> 
            </div>-->
                
            </div>
            <%--<input name="Borrar" type="submit" onclick="javaScript:folderSelectionN.resetselectedtargets();" value="Borrar selección" />--%>
        </div>
    </div>
        <%--</div>--%>
    <%=Html.Hidden("browserHasCaseFolders", true)%>
</asp:Content>

