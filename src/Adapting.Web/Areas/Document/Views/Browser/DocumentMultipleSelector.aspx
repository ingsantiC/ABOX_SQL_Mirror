<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.BrowserViewModel>" %>
<%@ Import Namespace="Adapting.Common.Util" %>

<asp:Content ContentPlaceHolderID="ContentBody" ID="BodyContent" runat="server">
   
   <%=Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "BrowserFolderLib.js", "ListFunctions.js","jquery.ui.autocomplete.scroll.min.js" }).Join().Compress().Render()%>
    
    <div id="Ccontenidocontenidopopup">
        <script type="text/javascript">
            $(document).ready(function () {

                //Esta funcion se encuentra en SelectPopup.Master
                MoreFolderDetailAjax();

                $("#toggle_check").live("click", function () {
                    var checked = $(this).attr("checked");

                    var selectedsdiv = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list");
                    if (checked) {
                        selectedsdiv.empty();
                    }

                    jQuery.each($("#documentListContent .item_check"), function (i, val) {
                        if (checked) {
                            $(val).attr("checked", true);
                            selectedsdiv.append('<span class="row" id="target-' + $(val).attr("value") + '" >' + $("#line-" + $(val).attr("value")).text() + ' </span> ');
                        }
                        else {
                            $(val).attr("checked", false);
                            selectedsdiv.empty();
                        }
                    });
                });



                $(".item_check").live("click", function () {

                    var checked = $(this).attr("checked");
                    var chkId = $(this).attr("value");

                    var selectedsdiv = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list");

                    if (checked) {
                        if ($('#target-' + chkId).length == 0) {
                            $(this).attr("checked", true);
                            selectedsdiv.append('<span class="row" id="target-' + chkId + '" >' + $("#line-" + chkId).text() + ' </span> ');
                        }
                    }
                    else {
                        selectedsdiv.find("#target-" + chkId).remove();
                    }

                });

                // Utilizo un campo oculto ya que como no hay post no puedo recoger el valor del checkbox por javascript
                $("#direction").click(function () {
                    if ($("#hBidirectional").val() == "true") {
                        $("#hBidirectional").val("false");
                    } else {
                        $("#hBidirectional").val("true");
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

            });

            $("#<%=Model.Prefix%>popupbrowser a").live("click", function () {
                var url = $(this).attr("href");
                $("#Popup<%=Model.Prefix%> #popupContent").load(url + " #popupContent", { popupMultiResult: true, relationsPopup: true, prefix: "<%=Model.Prefix%>", selectedDocument: $("#Id").val() }, function() {
                    //Esta funcion se encuentra en SelectPopup.Master
                    MoreFolderDetailAjax();
                });
                $('span').removeClass("selected");
                
                $(this).parent().addClass("selected");
                
                return false;
            });

            $(".row").live("click", function () {
                deletetarget(this);
            });

            $(".ajaxExplore").live("click", function () {
                var url = $(this).attr("href");
                url = url.replace('/CaseFolders/Contents/', '/Browser/Explore/');
                $("#Popup<%=Model.Prefix %> #popupContent").load(url + " #popupContent", { popupMultiResult: true, relationsPopup: true, prefix: "<%=Model.Prefix%>", selectedDocument: $("#Id").val() }, function() {
                    //Esta funcion se encuentra en SelectPopup.Master
                    MoreFolderDetailAjax();
                });
                return false;
            });

            //Función para borrar un item seleccionado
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

            // Al presionar cualquier tecla sobre el campo de Codigo Exacto
            $("#exactDocumentCode").keydown(function (e) {
                
                var toSearch = $("#exactDocumentCode").val().trim();
                if (e.which == 13 && toSearch.length > 0) {
                    $("#DoAutocomplete").val("true");
                    $("#exactDocumentCode").autocomplete("search", toSearch);
                    $("#exactDocumentCode").autocomplete("close");
                } else if (e.which == 8 || e.which == 46) {
                    $("#DoAutocomplete").val("false");
                } else {
                    $("#DoAutocomplete").val("false");
                }
            });

            function addDocument(data) {
                var chkId = '<%=Model.Prefix %>_' + data.id,
                               selectedsdiv,
                               chkIdSelector = $('#' + chkId),
                               elementsContainer;
                if (data != "") {
                    if ($('#target-' + chkId).length == 0) {
                        selectedsdiv = $('#<%=Model.Prefix %>-picker-target-list');
                     selectedsdiv.empty();
                     elementsContainer = chkIdSelector.parents("#popupContent");
                     elementsContainer.find(".item_check").attr("checked", false);
                     chkIdSelector.attr("checked", true);
                     selectedsdiv.append('<span class="row" id="target-' + chkId + '" >' + data.name + ' </span> ');
                 }

             }
         }

            $("#exactDocumentCode").autocomplete({
                maxShowItems: 5,
            // Carga el resultado de lo digitado en la caja de texto
                source: function (request, response) {
                    var doAutocomplete = $("#DoAutocomplete").val();
                    if (doAutocomplete == "True" || doAutocomplete == "true") {
                        var tagFolder = $("#PopupDocumentMultipleSelection").find('#folderSelected');
                        var folderId = tagFolder.attr('value')/*smartBrowserSelectedLink1.parent('li').attr('id')*/;
                        $.ajax({
                            url: AppConfig.baseUrl + "Document/Documents/GetDocumentsForPopup",
                            type: 'post',
                            dataType: "json",

                            data: {
                                nameCodeDoc: $("#exactDocumentCode").val().trim(),
                                folderCode: folderId
                            },

                            success: function (data) {
                                if (data.length == 1) {
                                    addDocument(data[0]);
                                } else {
                                    $(".ui-autocomplete").css('background-color', 'white');

                                    // Si hay documentos que comiencen con la cadena digitada
                                    if (data != "") {
                                        response($.map(data, function (item) {

                                            return {
                                                label: item.name + " (" + item.code + ")",
                                                name: item.name,
                                                id: item.id,
                                                cod: item.code
                                            };
                                        }));
                                        // Si NO hay expedientes que comiencen con la cadena digitada
                                    } else {
                                        $(".ui-autocomplete").hide();
                                    }
                                }
                            }
                        });
                    }
                },

                // Al seleccionar uno de los expedientes
                select: function (event, ui) {
                    addDocument(ui.item);
                }
            });

            function addDocumentByCode() {
                var documentExactCode = $('#exactDocumentCode').val().trim();
                $.ajax({
                    type: "POST",
                    url: AppConfig.baseUrl + "Document/Documents/GetSimpleDocument",
                    data: "code=" + documentExactCode,
                    success: function (data) {
                        var chkId = '<%=Model.Prefix %>_' + data.id,
                            selectedsdiv,
                            chkIdSelector=$('#' + chkId);
                        if (data != "") {
                            if ($('#target-' + chkId).length == 0) {
                                chkIdSelector.attr("checked", true);
                                chkIdSelector.closest("tr").addClass("gridrow_selected");
                                selectedsdiv = $('#<%=Model.Prefix %>-picker-target-list');
                                selectedsdiv.append('<span class="row" id="target-' + chkId + '" >' + data.name + ' </span> ');
                            }

                        }
                    }
                });
            }
        </script>
        <div id="Cexplorador">
            <%= Html.Hidden("DoAutocomplete", false)  %>
            <h2>
            <%=Html.Resource("Document, Browser") %></h2>
            <%= Html.Hidden("browserSpecialRenderActual", false) %>
            <%= Html.Hidden("browserHasCaseFolders",false)%>
            <%= Html.RenderFolderTree(string.Format("{0}popupbrowser", Model.Prefix), "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.Roots, c => ("<a href='" + Url.Action("Explore", "Browser", new { area = "Document", Id = ((Folder)c).Code }) + "'>" + c.Name + "</a>"), false)%>
        </div>
        <div id="Ctextocontenido" class="explorador">
            <div id="ListContent">
                <div id="popupContent">
                    <%=Html.Hidden("folderSelected",Model.Item.Id) %>
                    <h2>
                        <%=Model.Item.Name %></h2>
                    <div id="Busqueda">
                    </div>
                    <div id="Ubicacion">
                        <%=Html.SmartBrowser("smartBrowser", Model.Item, false,true) %>
                    </div>
                    <div id="folderListContent">
                        <div id="Subcarpetas">
                            <h3>
                                <%=Html.Resource("Document, SubFolders")%></h3>
                            <%
                                Html.Grid(Model.SubFoldersPaged)
                                    .Columns(column =>
                                                 {

                                                     column.For(p => Html.SubfolderImageLink(p, true)).
                                                         Attributes(new Func<object, object>[] { Class => "imagensubcarpeta" }).
                                                         Encode(false);
                                                     column.For(
                                                         p => Html.SubfolderInformationLink(p, true)).
                                                         Attributes(new Func<object, object>[] { Class => "nombresubcarpeta", Moredetails => "Document/Documents/GetMinFolderInfo" }).
                                                         Encode(false);
                                                     /*column.For(
                                                           p => Html.FolderAndCaseFolderInformation(p)).
                                                           Attributes(new Func<object, object>[] { Class => "contenidosubcarpeta" }).
                                                           Encode(false);*/

                                                 })
                                    .RenderUsing(new SubFolderGridRenderer())
                                    .Empty(Html.Resource("Document, NoEntityFound", Html.Resource("Document, Folders").ToLower()))
                                    .Render();
                            %>
                            <%=Html.ExtendedPager(Model.SubFoldersPaged, Html.Resource("Document, Folders"), false, Model.Filter.FolderFilter.IsActive, true, "folder")%>
                        </div>
                    </div>
                    <h3>
                        <%= Html.Resource("Document, Documents") %></h3>
                    <div id="documentListContent">
                        <%
                            Html.Grid(Model.DocumentsPaged).Columns(column =>
                              {
                                  column.For(p => Html.CheckThis(string.Format("{0}_", Model.Prefix) + p.Id)).Named(Html.CheckAll("documentListContent")).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col"));
                                  column.For(p => Html.FileImageActionLink(p.MainFile, "GetFile", "Documents", new { id = p.Id, repository = DocumentModule.DocumentRepository,area="Document" })).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
                                  column.For(p => string.Format("<span id=\"line-{2}_{0}\">{1}</span>", p.Id, p.Title.ToString(Thread.CurrentThread.CurrentCulture.Name),Model.Prefix)).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Named(Html.OrderbyLink<Document>(Html.Resource("Document, Title"), x => "title"));
                                  column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                                  column.For(p => p.EntityType.Name.SingleString).Named(Html.Resource("Document, DocumentType"));
                                  if (DocumentSettings.Current.HasVersions)
                                  {
                                      column.For(p => p.VersionLabel).Named(Html.Resource("Document, Version"));
                                  }
                                  if (DocumentSettings.Current.HasDocumentWorkflow)
                                  {
                                      column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Named(Html.Resource("Core, State"));
                                  }
                                  column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.Resource("Core, DateModified"));
                              })
                          .Empty("<span class=\"tdempty\"> No se han encontrado documentos en esta ubicación </span>")
                          .Render();
                        %>
                        <%=Html.ExtendedPager(Model.DocumentsPaged, Html.Resource("Document, Documents"), false, Model.Filter.DocumentFilter.IsActive, true, "document")%>
                    </div>
                        <%
                            if (Model.RelationsPopup)
                            {%>
                        <div id="relationTypesGroupDiv" style="margin-top: 25px;display:none">
                            <label for=""><%=Html.Resource("Core, SelectAType")%>:</label>
                            <%=Html.DropDownList("relationTypesGroup", new SelectList(Model.RelationTypesGroup, "Id", "Name", Model.RelationTypesGroup), new { onchange = "$('#relationTypeGroup').val(this.value)" })%>
                            <%=Html.HelpTooltip("relationTypesGroupHelp",0)%>
                            </div>
                            <img onload="if(typeof changeForContentRelation == 'function') changeForContentRelation();" src="<%=Url.Content("~/Content/Images/ajax-loader.gif")%>" hidden/>
                        <%}
                        %>                    
                </div>
            </div>
            <div style="display: none; width: 100%; text-align: center;" id="PopupajaxLoader">
                <br />
                <img src="<%= this.ResolveUrl("~/Content/Images/ajax-loader.gif") %>" alt="loading" />
            </div>
            <h3>
                Seleccionados:</h3>
            <div id="Popupseleccionados">
                <div id="<%=Model.Prefix %>-picker-target-list" class="picker-target-list">
                </div>
            </div>
            <div style="margin-left: 5px;">
                <b style="border-left-width: 1px;"><%=Html.Resource("Core, ExactCode") %>: </b>
                <%=Html.TextBox("exactDocumentCode", "", new { style = "margin-left: 8px;" })%>
                <%= Html.HelpTooltip("exactCaseFolderCodeHelp",0)%>
                <input type="submit" name="addExactCode" onclick="javaScript:addDocumentByCode();" value="<%=Html.Resource("Core, Search",new object[]{""}) %>"/>
                <input type="submit" name="Borrar" onclick="javaScript:resetselectedtargets()" value="<%=Html.Resource("Core, ClearSelectedElements") %>"/> 
            </div>            
        </div>
    </div>
</asp:Content>
