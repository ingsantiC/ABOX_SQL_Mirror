<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<BrowserViewModel>" %>

<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation"%>
<%@ Import Namespace="Adapting.Core.Membership"%>


<%--Este popup muestra los documentos de un expediente en el explorador en popups--%>
<asp:Content ContentPlaceHolderID="ScriptSetup" ID="ScriptSetup" runat="server">
    <%=Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "BrowserFolderLib.js", "ListFunctions.js", "adapting.extensions.popups.move-to-holder.js" , "jquery.fileDownload.js","adapting.common.js" }).Join().Compress().Render()%>
    <script type="text/javascript">

        var holderSelectionN = adapting.extensions.popups["move-to-holder"],
            isPopupHolderSelector = <%=Model.PopupHolderSelector.ToString().ToLower() %>,
            mainPopup = (isPopupHolderSelector)?($("#PopupHolderSelection")):($("#PopupCaseFolderMultipleSelection"));
        
        $(document).ready(function () {
          
            //Esta funcion se encuentra en SelectPopup.Master
            MoreFolderDetailAjax();

            $('#expectedDocumentsListContent input[type=checkbox]').live('click', function(){
                var parent = 'expectedDocumentsListContent .grid';
                $('#'+parent+' input[type=checkbox][checked]').removeAttr('checked');
                $('.picker-target-list').children().remove();
                $(this).attr('checked', 'checked');
            });

            var popupFolderTree = holderSelectionN["folder-tree"],
                holdersContainer = holderSelectionN["holders-container"],
                folderTreeItemClickEvent = popupFolderTree.events.itemClick('<%=Model.Prefix%>'),
                exploreResourceClickEvent = holderSelectionN.exploreResouce('<%=Model.Prefix%>', '<%=Model.SimpleCaseFolderResult %>'),
                selectedElementClickEvent = holderSelectionN.clickSelectedElement('<%=Model.Prefix%>', '<%=Model.SimpleCaseFolderResult %>'),
                holdersCheckClickEvent = holdersContainer.events.checkHolder(mainPopup, '<%=Model.SimpleCaseFolderResult %>'),

                popupTreeElementsSelector = $("#<%=Model.Prefix%>popupbrowser a"),
                elementsToExplore = mainPopup.find(".ajaxExplore"),
                selectedElements = mainPopup.find(".row"),
                holdersCheckSelector = mainPopup.find(".item_check"),
                closeFunction = function (event, ui) {
                    popupTreeElementsSelector.die("click", folderTreeItemClickEvent);
                    elementsToExplore.die("click", exploreResourceClickEvent);
                    selectedElements.die("click", selectedElementClickEvent);
                    holdersCheckSelector.die("click", holdersCheckClickEvent);
                    mainPopup.unbind("dialogclose", closeFunction);
                };

            //evento cerrar el popup
            mainPopup.bind("dialogclose", closeFunction);

            //evento click a elemento en el arbol
            popupTreeElementsSelector.live("click", folderTreeItemClickEvent);

            //evento explorar elemento
            elementsToExplore.live("click", exploreResourceClickEvent);

            //evento click elemento seleccionado
            selectedElements.live("click", selectedElementClickEvent);

            //evento check holder
            holdersCheckSelector.live("click", holdersCheckClickEvent);

            // Utilizo un campo oculto ya que como no hay post no puedo recoger el valor del checkbox por javascript
            $("#direction").click(function () {
                if ($("#hBidirectional").val() == "true") {
                    $("#hBidirectional").val("false");
                } else {
                    $("#hBidirectional").val("true");
                }
            });

            // Utilizo un campo oculto ya que como no hay post no puedo recoger el valor del checkbox por javascript
            $("#chkholdersreference").click(function () {

                var message = $("#messageToShowOnChangeTypeHolder").val();
                var isChecked = $("#chkholdersreference").is(':checked');
                
                if(isChecked) {
                    if(typeof message !== "undefined") {
                        $("#messageToShowOnChangeTypeHolder").val('El tipo documental no coincide, ¿Desea continuar?');
                    }    
                }else {
                    if(typeof message !== "undefined") {
                        $("#messageToShowOnChangeTypeHolder").val('El tipo documental no coincide, ¿Desea cambiar el tipo del documento?');
                    }    
                }

                if ($("#holdersreference").val() == "true") {
                    $("#holdersreference").val("false");
                } else {
                    $("#holdersreference").val("true");
                }
            });

            $(function () {

                $("#PopupajaxLoader").ajaxStart(function () {
                    $(this).show();
                });
                $("#PopupajaxLoader").ajaxStop(function () {
                    $(this).hide();
                });
            });

            var hideBrowser = '<%=Model.HideBrowser%>';
            
            if(hideBrowser == 'True') {
                $('#Ccontenidocontenidopopup').find('#Ctextocontenido').css("width", "98%"); 
                $('#PopupHolderSelection').find('#Ccontenidocontenidopopup').find('#Ctextocontenido').css("width", "98%"); 
            }

            // Al presionar cualquier tecla sobre el campo de Codigo Exacto
            $("#exactCaseFolderCode").keydown(function (e) {
                // BackSpace || Delete
                
                var toSearch = $("#exactCaseFolderCode").val().trim();
                if (e.which == 13 && toSearch.length > 0) {
                    $("#DoAutocomplete").val("true");
                    //alert("nene " + $("#DoAutocomplete").val() );
                    $("#exactCaseFolderCode").autocomplete( "search", toSearch);
                } else if (e.which == 8 || e.which == 46) {
                    $("#exactCaseFolderCode").autocomplete( "close" );
                    $("#DoAutocomplete").val("false");
                }else
                {
                    $("#DoAutocomplete").val("false");
                    //alert("bebe " + $("#DoAutocomplete").val() );
                }
            });

            // Submit del formulario del documento
            $("form").submit(function () {
                if ($("#exactCaseFolderCode").val() == "") {
                    $("#fieldexactCaseFolderCode").val("");
                }
            });
          
            $("#exactCaseFolderCode").autocomplete({
                // Carga el resultado de lo digitado en la caja de texto
                source: function(request, response) {
                    var doAutocomplete = $("#DoAutocomplete").val();
                    if(doAutocomplete == "True" || doAutocomplete == "true") {
                        var mainPopup1 = $("#PopupHolderSelection");
                        var smartBrowserSelectedLink1 = mainPopup.find('#casefolderSelected');
                        var chkId1 = smartBrowserSelectedLink1.attr('value')/*smartBrowserSelectedLink1.parent('li').attr('id')*/;
                        $.ajax({
                            url: AppConfig.baseUrl + "Document/CaseFolders/GetCasefolders",
                            type: 'post',
                            dataType: "json",

                            data: {
                                csfName: $("#" + "exactCaseFolderCode").val().trim(),
                                folder: chkId1  
                            },

                            success: function(data) {
                                if(data.length == 1) {
                                    if (mainPopup.attr("id") == "PopupHolderSelection") {
                                        LoadPopupCaseFolderHolder(data[0].code);
                                    } else {
                                        var obj = {
                                            label: data[0].name + " (" + data[0].code + ")",
                                            value: data[0].name,
                                            val: data[0].id,
                                            cod: data[0].code
                                        };
                                        addCaseFolder(obj);
                                    }
                                } else {
                                    $(".ui-autocomplete").css('background-color', 'white');

                                    // Si hay expedientes que comiencen con la cadena digitada
                                    if (data != "") {
                                        response($.map(data, function(item) {

                                            return {
                                                label: item.name + " (" + item.code + ")",
                                                value: item.name,
                                                val: item.id,
                                                cod: item.code
                                            };
                                        }));

                                        // Si NO hay expedientes que comiencen con la cadena digitada
                                    } else {

                                        $(".ui-autocomplete").hide();

                                        if ($("#exactCaseFolderCode").val() != "") {

                                            $("#fieldexactCaseFolderCode").val("");

                                        }
                                    }
                                }
                            }
                        });
                    }
                },
                
                // Al seleccionar uno de los expedientes
                select: function (event, ui) {
                    if (mainPopup.attr("id") == "PopupHolderSelection") {
                        LoadPopupCaseFolderHolder(ui.item.cod);
                    } else {
                        addCaseFolder(ui.item);
                    }
                }
            }); 
            smartBrowserCaseFolderToBrowser();            
        });

        function addCaseFolder(data) {      
            var chkId = '<%=Model.Prefix %>_' + data.val,
                           selectedsdiv,
                           chkIdSelector = $('#' + chkId),
                           elementsContainer;
            if (data != "") {
                if ($('#target-' + chkId).length == 0) {
                    selectedsdiv = $('#<%=Model.Prefix %>-picker-target-list');
                        //selectedsdiv.empty();
                        elementsContainer = chkIdSelector.parents("#popupContent");
                        //elementsContainer.find(".item_check").attr("checked", false);
                        chkIdSelector.attr("checked", true);
                        selectedsdiv.append('<span class="row" id="target-' + chkId + '" >' + data.value + ' </span> ');
                    }

                }
            }

        function LoadPopupCaseFolderHolder(code) {       
            $(".ui-autocomplete").hide();

            if ($("#exactCaseFolderCode").val() != "") {

                //$("#field" + "exactCaseFolderCode").val(ui.item.val);
                var url = AppConfig.baseUrl + 'Document/Browser/CaseFolderExplore/' + code ;
                var popupContents = $('#PopupHolderSelection').find("#Ccontenidocontenidopopup").find("#popupContent");
                var popupContent;

                //var holderSelector = $("#holderSelectorPopup").val();
                var prefixVal = '<%=Model.Prefix%>';

                        if (popupContents.length > 0) {
                            popupContent = popupContents[0];
                        }
                        else {
                            popupContent = $('#PopupHolderSelection').find("#Ccontenidocontenidopopup").find("#popupContent");
                        }

                        var simpleresult = '<%=Model.SimpleCaseFolderResult %>';

                        var operatorval = "?";

                        if (url.indexOf("?") != -1) {

                            operatorval = "&";
                        }

                        url = url + operatorval + "popupHolderSelector=true&prefix=" + prefixVal;
                        $(popupContent).load(url + " #popupContent", { popupCaseFolderMultiResult: true, simpleCaseFolderResult: simpleresult, relationsPopup: true, selectedDocument: $("#Id").val() }, function() {
                            //Esta funcion se encuentra en SelectPopup.Master
                            MoreFolderDetailAjax();
                        });
                        $("#exactCaseFolderCode").val("");
                    }
        }

        function resetselectedtargets() {
            mainPopup.find(".row").each(function () {
                holderSelectionN.deleteSelectedItem(this);
            });
        }

        function addCaseFolderByCode() {
                var caseFolderExactCode = $('#exactCaseFolderCode').val().trim();
                $.ajax({
                    type: "POST",
                    url: AppConfig.baseUrl + "Document/CaseFolders/GetSimpleCaseFolder",
                    data: "code=" + caseFolderExactCode,
                    success: function (data) {
                        var chkId = '<%=Model.Prefix %>_' + data.id,
                            selectedsdiv,
                            chkIdSelector=$('#' + chkId);
                        if (data != "") {
                            if ($('#' + chkId+'.row').length == 0) {
                                chkIdSelector.attr("checked", true);
                                chkIdSelector.closest("tr").addClass("gridrow_selected");
                                selectedsdiv = $('#<%=Model.Prefix %>-picker-target-list');
                                selectedsdiv.append('<span class="row" id="' + chkId + '" >' + data.name + ' </span> ');
                            }

                        }
                    }
                });
        }
        
        function searchCaseFolderByCode() {
                 
            var code = $('#exactCaseFolderCode').val().trim();
            
            if(code == '') {
                alert('Digite código');
                return;
            }

            $.ajax({
                type: "POST",
                async: true,
                url: AppConfig.baseUrl + "Document/CaseFolders/GetSimpleCaseFolder",
                data: "code=" + code,
                success: function (data) {
                    if (data != "") {
                        var url = AppConfig.baseUrl + 'Document/Browser/CaseFolderExplore/' + code;
                        var popupContents = $('#PopupHolderSelection').find("#Ccontenidocontenidopopup").find("#popupContent");
                        var popupContent;

                        //var holderSelector = $("#holderSelectorPopup").val();
                        var prefixVal = '<%=Model.Prefix%>';

                        if (popupContents.length > 0) {
                            popupContent = popupContents[0];
                        }
                        else {
                            popupContent = $('#PopupHolderSelection').find("#Ccontenidocontenidopopup").find("#popupContent");
                        }

                        var simpleresult = '<%=Model.SimpleCaseFolderResult %>';

                        var operatorval = "?";

                        if (url.indexOf("?") != -1) {

                            operatorval = "&";
                        }

                        url = url + operatorval + "popupHolderSelector=true&prefix=" + prefixVal;
                        $(popupContent).load(url + " #popupContent", { popupCaseFolderMultiResult: true, simpleCaseFolderResult: simpleresult, relationsPopup: true, selectedDocument: $("#Id").val() }, function() {
                            //Esta funcion se encuentra en SelectPopup.Master
                            MoreFolderDetailAjax();
                        });
                    }
                }
            });            
        }
		//solucion del tiquet #4812
		function smartBrowserCaseFolderToBrowser(){
			//if(!$("#PopupHolderSelection").is(":visible")){return };
            //Deshabilita carpetas de la migas que no aparecen en el arbol y Modificar las rutas de migas para expedientes, de Contents a Browser
            $("#popupContent #Ubicacion #smartBrowser li a:visible").each(function (i, e) {
                if(e.href.includes("Browser/Explore")){
                    var folderintree = $("#PopupHolderSelection #Ccontenidocontenidopopup #Cexplorador a[href='" + e.pathname + "']");
                    if (folderintree.length > 0 && !folderintree.text()) { $(e).click(function(){return false}).attr("href","#")};
                }else if (e.href.includes("CaseFolders/Contents")) {
                    $(e).attr("href",e.pathname.replace("CaseFolders/Contents", "Browser/CaseFolderExplore"));
                };
            });
            //Se añade un boton/icono que permite recargar el popup #4842
            $("#popupContent #Ubicacion #smartBrowser").filter(":visible").append('<li id="refresh">'+
                '<a href = "#" onclick = "$(\'#PopupHolderSelection\').dialog(\'close\');$(\'#PopupHolderSelection\').dialog(\'open\');" style="padding:2px" title="<%= Html.Resource("Core, GotoEntity",Html.Resource("Core, Init"))%>">'+
                '<img src="' + AppConfig.baseUrl + 'Content/Images/restart.png" style="width:12px">' +
                '</a></li>');
        }
    </script>
</asp:Content>
<asp:Content ContentPlaceHolderID="ContentBody" ID="BodyContent" runat="server">
    <div id="Ccontenidocontenidopopup">
        
            <%= Html.Hidden("browserHasCaseFolders",false)%>
            <%= Html.Hidden("holderSelectorPopup",Model.PopupHolderSelector)%>
            <%= Html.Hidden("DoAutocomplete", false)  %>
        

        <% if(!Model.HideBrowser)
        { %>
        <div id="Cexplorador">
            <h2><%= Html.Resource("Document, Browser") %></h2>
            <%= Html.RenderFolderTree(string.Format("{0}popupbrowser",Model.Prefix), "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.Roots, c => ("<a href='" + Url.Action("Explore", "Browser", new { area = "Document", Id = c.Code }) + "'>" + c.Name + "</a>"), x=> x == Model.ExceptionFolder || x.IsArchived || x.IsClosed, false)%>
        </div>
        <%}%>

        <div id="Ctextocontenido" class="<%= Model.HideBrowser ? "explorador-expanded" : "explorador"%>">
            <div id="popupContent">
                <%=Html.Hidden("casefolderSelected",Model.Item.Id) %>
                <h2>
                    <%=Model.Item.Name %> [<%= Model.Item.Code %>]</h2>
                <div id="Busqueda">
                </div>
                <div id="Ubicacion">
                    <%=Html.SmartBrowser("smartBrowser", Model.Item, false,true) %>
                    <%if (ServiceLocator.Current.GetInstance<IAuthorizationService>().CheckAccess(HttpContext.Current.User, new[] { "CaseFolder_New" }) && !HttpContext.Current.Request.QueryString["docId"].IsNullOrEmpty())
                      {%>
                            <%=Html.ImageActionLink(Url.Content("~/Content/Images/casefolder_small.png"), "", "QuickNew", "CaseFolders", Html.Resource("Core, CreateCaseFolderHere"), new {
                                hFolderId = Model.Item.Id,
                                hCaseFolderTypeId = Model.Item.GetFieldValue("relatedCaseFolderType") != null ? Model.Item.GetFieldValue("relatedCaseFolderType").Value : "",
                                isCaseFolderTypeFixed = Model.Item.GetFieldValue("isCaseFolderTypeFixed") != null ? Model.Item.GetFieldValue("isCaseFolderTypeFixed").Value : "",                                
                                hDocumentToMoveId = HttpContext.Current.Request.QueryString["docId"] }, 
                                new { style = "float: right;margin-top: -17px;padding-right: 5px;" }) %>
                    <%} %>
                </div>
               <div id="folderListContent">
                    <div id="Subcarpetas">
                        <h3>
                            <%=string.Format("{0}/{1}", Html.Resource("Document, Folders"),Html.Resource("Document, CaseFolders"))%></h3>
                        <% Html.Grid(Model.SubFoldersPaged)
                            .Columns(column =>
                        {
                            if (!Model.PopupHolderSelector)
                            {
                                column.For(p => (Html.ShowFolderCheck(p,Model.AllowOnlyFolders, Model.AllowSelectOnlyCaseFolders, Model.PreventSelectClosedFolders)) ? Html.CheckThis(string.Format("{0}_{1}", Model.Prefix, p.Id)):null).Attributes(new Func<object, object>[] { Class => "checksubcarpeta" })
    .Encode(false);
                            }


                      column.For(p => Html.SubfolderImageLink(p, true, false,Model.PopupMultiCaseFolderResult ? new { popupMultiCaseFolderResult = true}:null)).
                                Attributes(new Func<object, object>[] { Class => "imagensubcarpeta" }).
                                Encode(false); 
                           
                            column.For(p => DocumentExtensions.IsCaseFolder(p.Id.ToString()) ? ( p.IsClosed ? Html.CaseFolderRelationInformation(p, true, Model.Prefix) : Html.CaseFolderRelationInformationLink(Url, p, true, Model.Prefix,true)) : Html.SubfolderInformationLink(p, true,"",true)).
                                                     Attributes(new Func<object, object>[] { Class => "nombresubcarpeta", Moredetails => "Document/Documents/GetMinFolderInfo" }).
                                                     Encode(false);
                            /*column.For(
                                 p => Html.FolderAndCaseFolderInformation(p)).
                                 Attributes(new Func<object, object>[] { Class => "contenidosubcarpeta" }).
                                 Encode(false);*/

                        })
        .RenderUsing(new SubFolderGridRenderer())
        .Empty(Html.Resource("Document, NoEntityFound", Html.Resource("Document, CaseFolders").ToLower()))
        .Render();
                        %>
                        <%=Html.ExtendedPager(Model.SubFoldersPaged, Html.Resource("Document, CaseFolders"),false,Model.Filter!=null && Model.Filter.FolderFilter.IsActive, true, "folder")%>
                        <%if (ServiceLocator.Current.GetInstance<IAuthorizationService>().CheckAccess(HttpContext.Current.User, new[] { "CaseFolder_New" }) && !HttpContext.Current.Request.QueryString["docId"].IsNullOrEmpty())
                         {%>
                            <%=Html.ActionLink(Html.Resource("Core, CreateCaseFolderHere"), "QuickNew", "CaseFolders",
                                new { hFolderId = Model.Item.Id,
                                    hCaseFolderTypeId = Model.Item.GetFieldValue("relatedCaseFolderType") != null ? Model.Item.GetFieldValue("relatedCaseFolderType").Value : "",
                                    isCaseFolderTypeFixed = Model.Item.GetFieldValue("isCaseFolderTypeFixed") != null ? Model.Item.GetFieldValue("isCaseFolderTypeFixed").Value : "", 
                                    hDocumentToMoveId = HttpContext.Current.Request.QueryString["docId"] }, 
                                new { style = "float: left;padding-right: 5px;" }) %>
                        <%} %>
                    </div>
                   <div moredetails=""></div>
                   <%
                if (Model.RelationsPopup)
                {%>
                    <div id="relationTypesGroupDiv" style="margin-top: 25px;display:none;">
                        <label for=""><%=Html.Resource("Core, SelectAType")%>:</label>
                        <%=Html.DropDownList("relationTypesGroup", new SelectList(Model.RelationTypesGroup, "Id", "Name", Model.RelationTypesGroup), new { onchange = "$('#relationTypeGroup').val(this.value)" })%>
                        <%=Html.HelpTooltip("relationTypesGroupHelp",0)%>
                    </div>
                    <img onload="if(typeof changeForContentRelation == 'function') changeForContentRelation();" src="<%=Url.Content("~/Content/Images/ajax-loader.gif")%>" hidden/>
                   <%}%>
                </div>
            </div>
            <div style="display: none; width: 100%; text-align: center;" id="PopupajaxLoader">
                <br />
                <img src="<%= this.ResolveUrl("~/Content/Images/ajax-loader.gif") %>" alt="loading" />
            </div>
            <h3>
                Seleccionados:</h3>
            <div id="Popupseleccionados">
                <div id="<%=Model.Prefix%>-picker-target-list" class="picker-target-list">
                </div>
            </div>

            <%
                if (Model.RelationsPopup)
                {%>
                <div style="margin-left: 5px;">
                <b style="border-left-width: 1px;"><%=Html.Resource("Core, ExactCode") %>: </b>
                <%=Html.TextBox("exactCaseFolderCode", "", new { style = "margin-left: 8px;" })%>
                <%= Html.HelpTooltip("exactCaseFolderCodeHelp",0)%>
                <input type="submit" name="addExactCode" onclick="javaScript:addCaseFolderByCode()" value="<%=Html.Resource("Core, Search",new object[]{""}) %>"/>               
                <input type="submit" name="Borrar" onclick="javaScript:resetselectedtargets()" value="<%=Html.Resource("Core, ClearSelectedElements") %>"/>
            </div>
            <%= Html.Hidden("selectedFolder", Model.SelectedFolder !=null ? Model.SelectedFolder.Id : new Guid()) %>
            <%}%>
            <!--
            <% /*if (Model.PopupHolderSelector)
               {*/%>
            <label for="reference">
                <%= Html.CheckBox("chkholdersreference", false) %>
                <b>
                    <%= Html.Hidden("holdersreference", "false") %>
                    <%= Html.Resource("Core, Reference") %>.</b></label>
            <% /*}*/ %>-->
            <%
                if (!Model.RelationsPopup)
                {%>
                    <div style="margin-left: 5px;">
                            <b style="border-left-width: 1px;"><%=Html.Resource("Core, exactCaseFolderCode") %>: </b>
                            <%=Html.TextBox("exactCaseFolderCode", "", new { style = "margin-left: 8px;" })%>
                            <%= Html.HelpTooltip("exactCaseFolderCodeHelp",0)%>
                            <input type="submit" name="addExactCode" onclick="javaScript:searchCaseFolderByCode();" value="<%=Html.Resource("Core, Search",new object[]{""}) %>"/>               
                            <input type="submit" name="Borrar" onclick="javaScript:resetselectedtargets();" value="<%=Html.Resource("Core, ClearSelectedElements") %>"/> 
                    </div>
                <%}%>
        </div>
    </div>
        
    <%=Html.Hidden("browserHasCaseFolders", true)%>
</asp:Content>
