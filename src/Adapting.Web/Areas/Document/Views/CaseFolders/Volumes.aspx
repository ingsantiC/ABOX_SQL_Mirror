<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.CaseFolderFormViewModel>" %>

<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Core.Application" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation" %>

<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">
       <%= Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "ListFunctions.js", "PopupSelectFolderLib.js", "BrowserFolderLib.js","adapting.america.extensions.tab.js" }).Join().Compress().Render()%>
    
	<script type="text/javascript" src="<%=Url.Content("~/Content/Syncfusion/javascript/ej.culture.es-ES.min.js")%>"></script>
    <script type="text/javascript" src="<%=Url.Content("~/Content/Javascript/PopupCreateZipCasefolderLib.js")%>"></script>
    <script type="text/javascript">
        var areYouSureChangeDocumentType = "<%=Html.Resource("Messages, AreYouSureChangeDocumentType")%>";
        
        $(document).ready(function () {
            $("#table_fbody > table > tbody").attr("id", "fbody");
            $("#ShowFormat").change(function () {
                if (this.value != "") // Solo modifique esta linea
                {
                    //split the current value of searchInput
                    var data = this.value.split(" ");
                    //create a jquery object of the rows
                    var jo = $("#fbody").find("tr");

                    if (this.value == "" || this.value == "0") {

                        jo.show();
                        return;
                    }

                    //hide all the rows
                    jo.hide();

                    //Recusively filter the jquery object to get results.
                    jo.filter(function (i, v) {
                        var $t = $(this);

                        let img = $(this).find('.file_format')

                        for (var d = 0; d < data.length; ++d) {

                            if (img != null && img.length > 0) {
                                if (img[0].id == data[d]) {
                                    return true;
                                }
                            }
                        }
                        return false;
                    })
                        //show the rows that match.
                        .show();
                }
            })


        });

        function ChangeFolder() {
            $('#PopupFolderSelection').dialog("open");
        }

        function SelectDocument(action) {
            $("#form").attr("action", action);
            $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
            $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
            $('#PopupDocumentSelection').dialog("open");
        }

        function LoadDocumentSelector() {
            $("#PopupDocumentSelection").load('<%= Url.Action("Explore", "Browser", new {popupResult = "true", id = Model.Item.Parent.Id}) %>', function () {
                smartBrowserDocumentToBrowser();
            });
        }

        function showHolder(item, holderId) {
            if ("<%=Model.CfBrowser.SelectedFolder == null%>".toLowerCase() === "true") {
                if (holderId === 'all') {
                    $("#ListCaseFolderContent > .grid > tbody > tr").show();
                    $(".treeFooter").show();
                    $("#tabCfStructure > ul > li > ul .e-item").show();
                } else if (holderId === 'toClasify') {
                    $("#ListCaseFolderContent > .grid > tbody > tr[holderid]").hide();
                    $("#ListCaseFolderContent > .grid > tbody > tr:not([holderid])").show();
                    $(".treeFooter").hide();
                    $(".holder-complete").hide();
                } else {
                    $("#ListCaseFolderContent > .grid > tbody > tr[holderid!='" + holderId + "']").hide();
                    $("#ListCaseFolderContent > .grid > tbody > tr[holderid='" + holderId + "']").show();
                    $(".treeFooter").hide();
                    $(item).find(".treeFooter").show();
                }
            }
        }

        function setParam(uri, key, val) {
            return uri
                .replace(RegExp("([?&]" + key + "(?=[=&#]|$)[^#&]*|(?=#|$))"), "&" + key + "=" + encodeURIComponent(val))
                .replace(/^([^?&]+)&/, "$1?");
        }

        function gup(name, url) {
            if (!url) url = location.href;
            name = name.replace(/[\[]/, "\\\[").replace(/[\]]/, "\\\]");
            var regexS = "[\\?&]" + name + "=([^&#]*)";
            var regex = new RegExp(regexS);
            var results = regex.exec(url);
            return results == null ? null : results[1];
        }

        function showFolder(item, folderId) {
            window.location.href = setParam(setParam(window.location.href, "st", $(window).scrollTop()), "fids", folderId);
        }

        $(function () {
            var targetClicked;
            var timerViewPDF;
            var delayViewPDF = 2000;

            $('#dialogviewer').dialog({
                autoOpen: false
            });

            checkArchivedInTree();

            $("img[alt='Descargable']").hover(function (e) {
                timerViewPDF = setTimeout(function () {

                    var url = $(e.target).parent().attr('href').replace("Documents", "File").replace("Document", "Core").replace("GetFile", "GetPdfWithoutMarkAsDowloaded").replace("?repository=Document", "").replace(/[{(]?[0-9A-F]{8}[-]?([0-9A-F]{4}[-]?){3}[0-9A-F]{12}[)}]?$/i, $(e.target).parent().attr('docid'));
                    var titlea = $(e.target).parent().attr('title');
                    url = url.replace("GetPdfWithoutMarkAsDowloaded", "ViewPdfWithMarkAsDowloaded");
                    url = url.replace($(e.target).parent().attr('docid'), "");
                    url = url + titlea + '?idFile=' + $(e.target).parent().attr('docid');

                    var verificationExt = titlea.toLowerCase().indexOf(".pdf") !== -1 ||
                        titlea.toLowerCase().indexOf(".mht") !== -1 ||
                        titlea.toLowerCase().indexOf(".mhtml") !== -1 ||
                        titlea.toLowerCase().indexOf(".eml") !== -1 ||
                        titlea.toLowerCase().indexOf(".msg") !== -1 ||
                        titlea.toLowerCase().indexOf(".tif") !== -1 ||
                        titlea.toLowerCase().indexOf(".doc") !== -1 ||
                        titlea.toLowerCase().indexOf(".docx") !== -1 ||
                        titlea.toLowerCase().indexOf(".ppt") !== -1 ||
                        titlea.toLowerCase().indexOf(".pptx") !== -1 ||
                        titlea.toLowerCase().indexOf(".pps") !== -1 ||
                        titlea.toLowerCase().indexOf(".ppsx") !== -1 ||
                        titlea.toLowerCase().indexOf(".xls") !== -1 ||
                        titlea.toLowerCase().indexOf(".xlsx") !== -1;

                    if (verificationExt) {

                        var d = $('#dialogviewer').clone().appendTo('body');
                        d.dialog({
                            //modal: true,
                            title: titlea,
                            width: 540,
                            height: 550,
                            show: { effect: 'fade', duration: 250 },
                            //hide: { effect: 'transfer', to: e.target, duration: 5000 },
                            beforeClose: function () {

                                var $this = $(this);

                                $this
                                    .dialog("widget")
                                    .effect("transfer", {
                                        to: $(e.target),
                                        className: "ui-effects-transfer"

                                    }, 500, function () {

                                        //$this.remove(); 

                                    });

                            },
                            /*buttons: {
                            Cancel: function () {
                                $(this).dialog('close');
                            }
                        },*/
                            open: function () {
                                var object = "<iframe src=\"" + url + "\" width = \"100%\" height = \"98%\"></iframe>";
                                /*                            object += "If you are unable to view file, you can download from <a href = \"{FileName}\">here</a>";
                                                            object += " or download <a target = \"_blank\" href = \"http://get.adobe.com/reader/\">Adobe PDF Reader</a> to view the file.";*/
                                d.html(object);
                            },
                            close: function (e, ui) {
                                $(this).dialog('destroy').remove();
                            }
                        });
                    }
                }, delayViewPDF);
            }, function () {
                // on mouse out, cancel the timer
                clearTimeout(timerViewPDF);
            });

            $("#tabCfStructure, #tabCaseFolderElements").ejTreeView();
            $("#tableCaseFolderElements").parent().replaceWith("<div>" + $("#tableCaseFolderElements").parent().html() + "</div>");

            //Atributos para Drag&Drop
            $("#Ccontenidocontenido3columnas > #Ctextocontenido").attr("folderid", "<%=(Model.CfBrowser.SelectedFolder != null ? Model.CfBrowser.SelectedFolder.Id : Model.Item.Id)%>");
            $("#Ccontenidocontenido3columnas > #Ctextocontenido").attr("dzone", "dropzoneJsFoldersIcons");
            $("#Ccontenidocontenido3columnas > #Ctextocontenido").attr("droppable", "documentOnHolder");

            //DragAndDrop Huecos de expedientes
            var ajaxText = $("#ajax-indicator > span").text();
            $("tr[dzone='dropzoneJs']").dropzone({
                url: "<%=Url.Action("QuickSaveDragAndDrop", "Documents", new {area = "Document"})%>",
                maxFiles: 1,
                dictDefaultMessage: "Seleccione/Arrastre el fichero",
                dictFileTooBig: "El tamaño máximo es: {{maxFilesize}}MiB.",
                dictInvalidFileType: "Tipo de archivo invalido",
                autoProcessQueue: true,
                previewTemplate: "<div></div>",
                //acceptedFiles: extensionSupportedAbox,
                //maxFilesize: maxFileSizeAbox,
                init: function () {
                    //Para reemplazar el archivo, que solo se pueda subir uno a la vez
                    this.on("maxfilesexceeded", function (file) {
                        this.removeAllFiles();
                        this.addFile(file);
                    });
                    this.on('sending', function (file, xhr, formData) {
                        formData["__RequestAntiForgeryToken"] = $(document.getElementsByName("__RequestVerificationToken")).val();
                        formData.append('quickNew', 'true');
                        formData.append('hSaveAndContinue', 'false');
                        formData.append('caseFolderId', '<%=Model.CfBrowser.SelectedFolder != null ? Model.CfBrowser.SelectedFolder.Id : Model.Item.Id%>');
                        formData.append('mode', 'Normal');
                        formData.append('FolderDefined', 'true');
                        formData.append('hFolderId', '<%=Model.CfBrowser.SelectedFolder != null ? Model.CfBrowser.SelectedFolder.Id : Model.Item.Id%>');
                        formData.append('hDocumentTypeId', $(file.previewElement).parent().attr('holderDoctypeId'));
                        formData.append('author', '<%=this.ViewContext.HttpContext.User.Identity.Name%>');
                        formData.append('code', 'ddcode');
                        formData.append('versionTextBox', '1.0');
                    });
                },
                accept: function (file, done) {
                    if ($(file.previewElement).parent().find("a[href*='/Document/Documents/QuickNew']").length) {
                        done();
                    } else {
                        alert("No puede crear documentos en este hueco");
                    }
                },
                success: function (file, result) {
                    if (!result.error) {
                        location.reload();
                    } else {
                        alert(result.reason);
                        location.reload();
                    }
                },
                processing: function () {
                    $("#ajax-indicator > span").text("Creando documento...");
                    $("#ajax-indicator").show();
                },
                error: function () {
                    $("#ajax-indicator > span").text(ajaxText);
                    $("#ajax-indicator").hide();
                }
            });

            //DragAndDrop Carpetas y explorador
            $("div[dzone='dropzoneJsFoldersIcons']").dropzone({
                url: "<%=Url.Action("QuickSaveDragAndDropMultiple", "Documents", new {area = "Document"})%>",
                maxFiles: 50,
                parallelUploads: 50,
                dictDefaultMessage: "Seleccione/Arrastre el fichero",
                dictFileTooBig: "El tamaño máximo es: {{maxFilesize}}MiB.",
                dictInvalidFileType: "Tipo de archivo invalido",
                dictMaxFilesExceeded: "Solo puede subir {{maxFiles}} documentos.",
                autoProcessQueue: true,
                uploadMultiple: true,
                clickable: false,
                previewTemplate: "<div></div>",
                //acceptedFiles: extensionSupportedAbox,
                //maxFilesize: maxFileSizeAbox,
                init: function () {
                    this.on('sendingmultiple', function (file, xhr, formData) {
                        //formData["__RequestAntiForgeryToken"] = $(document.getElementsByName("__RequestVerificationToken")).val();
                        formData.append('quickNew', 'true');
                        formData.append('hSaveAndContinue', 'false');
                        formData.append('mode', 'Normal');
                        formData.append('FolderDefined', 'true');
                        formData.append('hFolderId', $(file[0].previewElement).parent().attr('folderid'));
                        formData.append('hDocumentTypeId', 'RootDocumentType');
                        formData.append('author', '<%=this.ViewContext.HttpContext.User.Identity.Name%>');
                        formData.append('code', 'ddcode');
                        formData.append('versionTextBox', '1.0');
                    });
                },
                processingmultiple: function () {
                    $("#ajax-indicator > span").text("Creando documentos...");
                    $("#ajax-indicator").show();
                },
                successmultiple: function (file, result) {
                    if (!result.url || !result.url.trim()) {
                        alert(result.reason);
                        location.reload();
                    } else {
                        //window.location = result.url;
                        location.reload();
                    }
                },
                errormultiple: function () {
                    $("#ajax-indicator > span").text(ajaxText);
                    $("#ajax-indicator").hide();
                }
            });

            //DragAndDrop documentos fuera del hueco
            $("tr[dzone='dropzoneJsDocuments']").dropzone({
                url: "<%=Url.Action("AttachFileDragAndDrop", "Documents", new {area = "Document"})%>",
                maxFiles: 1,
                dictDefaultMessage: "Seleccione/Arrastre el fichero",
                dictFileTooBig: "El tamaño máximo es: {{maxFilesize}}MiB.",
                dictInvalidFileType: "Tipo de archivo invalido",
                autoProcessQueue: true,
                previewTemplate: "<div></div>",
                //acceptedFiles: extensionSupportedAbox,
                //maxFilesize: maxFileSizeAbox,
                init: function () {
                    //Para reemplazar el archivo, que solo se pueda subir uno a la vez
                    this.on("maxfilesexceeded", function (file) {
                        this.removeAllFiles();
                        this.addFile(file);
                    });
                    this.on('sending', function (file, xhr, formData) {
                        //formData["__RequestAntiForgeryToken"] = $(document.getElementsByName("__RequestVerificationToken")).val();
                        formData.append('id', $(file.previewElement).parent().attr('documentId'));
                    });
                },
                processing: function () {
                    $("#ajax-indicator > span").text("Creando documento...");
                    $("#ajax-indicator").show();
                },
                success: function (file, result) {
                    if (!result.error) {
                        location.reload();
                    } else {
                        alert(result.reason);
                        $("#ajax-indicator").hide();
                    }
                },
                error: function () {
                    $("#ajax-indicator > span").text(ajaxText);
                    $("#ajax-indicator").hide();
                }
            });

            $("#dialog-confirm").dialog({
                resizable: false,
                height: 145,
                modal: true,
                autoOpen: false,
                closeOnEscape: true
            });


            $("#PopupDocumentSelection").dialog({
                bgiframe: true,
                modal: true,
                open: LoadDocumentSelector,
                autoOpen: false,
                height: 530,
                width: 900,
                buttons: {
                    Cancel: function () {
                        $(this).dialog('close');
                    },
                    Ok: function () {
                        var obj = $("#PopupDocumentSelection .row");
                        var id;
                        jQuery.each(obj, function (i, val) {
                            id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                        });

                        $("#hHolderDocumentId").val(id);

                        $('#form').submit();
                    }
                }
            });

            //Sorting the tree data based on ascending order
            function sortResults(data, fieldName, ascOrder) {
                return data.sort(function (a, b) {
                    if (ascOrder) return (a[fieldName] > b[fieldName]);
                    else return (b[fieldName] > a[fieldName]);
                });
            }

            $("#tabCfFolders").ejTreeView({
                fields: { id: "id", text: "text", hasChild: "hasChildren", expanded: "expanded"/*, linkAttribute: "href"*/, imageUrl: "imageurl", onclick: "text", code: "code" },
                loadOnDemand: true,
                //showCheckbox: true,
                beforeExpand: function (args) {
                    var currentTarget = args.currentElement;
                    var parentId = $(currentTarget)[0].id;

                    if (parentId !== "" && ($(currentTarget).find(' > ul li').length === 0 || $(currentTarget).find(' > ul li').text() === "")) {
                        var treeObj = $("#tabCfFolders").data("ejTreeView");

                        var url = '<%=Url.Action("GetChildContents","Browser",new {area="Document"}) %>';
                        //alert(url);

                        $.ajax({
                            url: url,
                            type: 'post',
                            dataType: "json",
                            data: "root=" + parentId + "&folderId=" + parentId + "&showArchived=" + sessionStorage.getItem("checkArchived"),
                            success: function (child) {

                                //alert("bien pelao");
                                //alert((child[0].length !== 0) ? child[0].imageurl : "");

                                //Object for TreeView is created

                                //treeviewObj = $("#tree").data("ejTreeView");

                                //use this following method to add collection of nodes
                                /*var obj = [{ id: "temp", name: "New node", imageUrl: "http://cdn.syncfusion.com/13.3.0.7/js/web/flat-azure/images/ajax-loader.gif" }, { id: "temp1", name: "New node1" }];*/
                                /*
                                        ImageProperty = new Dictionary<string, string>() {
                                            { "width", "20px" },
                                            { "height", "20px" }
                                        }*/
                                //http://jsplayground.syncfusion.com/x22bdpgl
                                child = sortResults(child, "code", true);
                                treeObj.addNodes(child, currentTarget);
                                if ($("#" + parentId + "_fake").length) {
                                    treeObj.removeNode($("#" + parentId + "_fake"));
                                }
                                linkExternalImage(currentTarget);

                                currentTarget.find('.e-load').removeClass('e-load');
                                //window.tree = $("#tabCfFolders").data("ejTreeView");

                            }
                        });
                        /*
                                alert(parentID);
                                alert($(currentTarget).find(' > ul li').length == 0);*/
                    }

                },
                nodeClick: function (args) {
                    if ($(args.currentElement).is("a")) {
                        showFolder(this, $(args.currentElement).parent().parent().attr("id"));
                    }
                }
            });

            var holderselected = gup("holderfilter", window.location.href);
            if (holderselected) {
                showHolder(this, holderselected);
            }

            var st = gup("st", window.location.href);
            if (st) {
                $(window).scrollTop(st);
            }

            /*Busqueda en Grid*/

            $("#searchInput").keydown(function (event) {

                /*Se obvia el enter para que no haga un submit*/
                if (event.keyCode == 10 || event.keyCode == 13) {
                    event.preventDefault();
                }

                //split the current value of searchInput
                var data = this.value.split(" ");
                //create a jquery object of the rows
                var jo = $("table[isDataBody='true'] > tbody > tr");
                if (this.value == "") {
                    jo.show();
                    return;
                }
                //showHolder(this, 'all');
                //hide all the rows
                jo.hide();

                //Recusively filter the jquery object to get results.
                jo.filter(function (i, v) {
                    var $t = $(this);
                    for (var d = 0; d < data.length; ++d) {
                        if ($t.text().toLowerCase().indexOf(data[d].toLowerCase()) > -1) {
                            return true;
                        }
                        //return $(this).text().toLowerCase().indexOf(this.value.toLowerCase()) > -1;
                        /*if ($t.is(":contains('" + data[d] + "')")) {
                            return true;
                        }*/
                    }
                    return false;
                })
                    //show the rows that match.
                    .show();
            }).focus(function () {
                this.value = "";
                $(this).css({
                    "color": "black"
                });
                $(this).unbind('focus');
            }).css({
                "color": "#C0C0C0"
            });

            //Inicio click derecho
            /*Menú click derecho*/
            /*$("#treeviewMenu").ejMenu({
                menuType: ej.MenuType.ContextMenu,
                openOnClick: false,
                contextMenuTarget: "#tabCfFolders",
                showArrow: true,
                click: "menuclick",
                beforeOpen: "beforeOpen",
                close: "onClose"
            });*/
            // Fin click derecho


            treeviewObj = $("#tabCfFolders").data("ejTreeView");
            contextMenuObj = $("#treeviewMenu").data("ejMenu");

            /*
            treeviewObj = sortResults(treeviewObj, "code", true);
            tree.model.fields.dataSource = treeviewObj;
            tree.refresh();*/

            $("#lognForm").ejDialog(
                {
                    //width: 550,
                    //minWidth: 310,
                    //minHeight: 215,			
                    showOnInit: false,
                    position: { X: $(window).scrollLeft() + 553, Y: $(window).scrollTop() + 282 },
                    enableModal: true,
                }
            );

            function positioned() {

                var windowpostop = $(window).scrollTop();

                var windowposleft = $(window).scrollLeft();

                $("#lognForm").ejDialog({ position: { X: windowposleft + 553, Y: windowpostop + 282 } });

            }

            $(window).scroll(function () {
                positioned();
            });

            $("#downloadBtn").ejButton({ size: "medium", "click": "clickpopup", type: "button", height: 30, width: 120 });
            //Se añade icono y alt al expediente raiz, el cual redireciona a Expediente padre del subexpediente. Tiquet #4811.
            if ('<%=Model.Item.Parent is CaseFolder ? "isCaseFolderParent" : "isFolderParent"%>' == "isCaseFolderParent") {
                $("#folderTree li[name='CaseFolderRoot'] > div a").attr("title","<%=Html.Resource("Core, BackTo",Html.Resource("Document, CaseFolderRoot")) %>").attr("href", "<%=Url.Action("Contents","CaseFolders",new {Id=Model.Item.Parent.Code}) %>").append("<span style=\"background-image: url('<%=Url.Content("~/Content/Images/return-action.png")%>');width: 16px;height: 16px;display: inline-block;\"></span>");
            }
        });

        var tabIndex = 1, treeviewObj, contextMenuObj, childMenu, selectedNode;

        function clickpopup() {
            treeviewObj.addNode({ imageurl: "<%=Url.Content(string.Format("~/Content/Images/{0}", "folder.gif"))%>", text: $("#txtName").val() }, selectedNode);
            tabIndex++;
            $("#lognForm").ejDialog("close");
        }

        function onClose(args) {
            args.events.preventDefault();
        }

        function beforeOpen(args) {
            childMenu = contextMenuObj.element.children();
            if ($(args.target).hasClass('e-node-disable')) {
                $(childMenu).addClass('e-disable-item');
                $(childMenu[3]).removeClass('e-disable-item');
            }
            else if ($(args.target).hasClass('e-text')) {
                $(childMenu).removeClass('e-disable-item');
                $(childMenu[3]).addClass('e-disable-item');
            }
            if (!$(args.target).hasClass("e-text"))
                args.cancel = true;
            else {
                selectedNode = $(args.target).closest('.e-item');
                if (!$(args.target).hasClass('e-node-disable'))
                    treeviewObj.selectNode(selectedNode);
            }
        }
        function menuclick(args) {
            if (args.events.text == "Crear carpeta") {
                $("#lognForm").ejDialog("open");
            }
            else if (args.events.text == "Remove Item") {
                treeviewObj.removeNode(selectedNode);
            }
            else if (args.events.text == "Disable Item") {
                treeviewObj.disableNode(selectedNode);
            }
            else if (args.events.text == "Enable Item") {
                treeviewObj.enableNode(selectedNode);
            }
        }

        //solucion del tiquet #4812
        function smartBrowserDocumentToBrowser() {
            //if(!$("#PopupFolderSelection").is(":visible")){return };
            //Deshabilita carpetas de la migas que no aparecen en el arbol y Modificar las rutas de migas para expedientes, de Contents a Browser
            $("#popupContent #Ubicacion #smartBrowser li a:visible").each(function (i, e) {
                if (e.href.includes("Browser/Explore")) {
                    var folderintree = $("#PopupDocumentSelection #Ccontenidocontenidopopup #Cexplorador a[href='" + e.pathname + "']");
                    if (folderintree.length > 0 && !folderintree.text()) { $(e).click(function () { return false }).attr("href", "#") };
                } else if (e.href.includes("CaseFolders/Contents")) {
                    $(e).attr("href", e.pathname.replace("CaseFolders/Contents", "Browser/CaseFolderExplore"));
                };
            });
            //Se añade un boton/icono que permite recargar el popup #4842
            $("#popupContent #Ubicacion #smartBrowser").filter(":visible").append('<li id="refresh">' +
                '<a href = "#" onclick = "$(\'#PopupDocumentSelection\').dialog(\'close\');$(\'#PopupDocumentSelection\').dialog(\'open\');" style="padding:2px" title="<%= Html.Resource("Core, GotoEntity",Html.Resource("Core, Init"))%>">' +
                '<img src="' + AppConfig.baseUrl + 'Content/Images/restart.png" style="width:12px">' +
                '</a></li>');
        }

        /*
                function onBeforeExpand(args) {

                    var currentTarget = args.currentElement;

                    var parentID = $(currentTarget)[0].id;

                    //Child elements will be fetched only if the parent has the "e-icon e-plus" class

                    if ($(currentTarget).find(' > ul li').length == 0) {

                        $.ajax({

                            url: '/Home/GetChildItems?id=' + parentID,

                            type: 'POST',

                            datatype: 'json',

                            success: function (child) {

                                //Object for TreeView is created

                                treeviewObj = $("#tree").data("ejTreeView");

                                //use this following method to add collection of nodes

                                treeviewObj.addNode(child, currentTarget);

                                currentTarget.find('.e-load').removeClass('e-load');

                            }

                        })

                    }

                }*/


        //contador de check
        function countChecked() {
            //para la lista de documentos

            var count = $("#ListCaseFolderContent input:checked").length;
            if ($("input[name='toggle_check']").is(':checked')) {
                count = $("#ListCaseFolderContent input:checked").length - 1;
            }

            $("#countCheckDocument").html("(" + count + ")");
            //para la lista de folders
            if ($("#Subcarpetas input:checked").length <= 0) {
                $("#countCheckFolder").attr("style", "display:none");
                $("#countCheckFolder").parent().removeAttr("style");
            } else {

                $("#countCheckFolder").removeAttr("style");
                $("#countCheckFolder").html("(" + $("#Subcarpetas input:checked").length + ")");
            }

        };

        $("input[type=checkbox]").live("click", countChecked);

        function sortResults(data, fieldName, ascOrder) {
            return data.sort(function (a, b) {
                if (ascOrder) return (a[fieldName] > b[fieldName]);
                else return (b[fieldName] > a[fieldName]);
            });
        }

        function linkExternalImage(elemSeleted) {
            var elems = elemSeleted ? elemSeleted.find("ul li div a.e-text img") : $("#tabCfFolders ul li ul li div a.e-text img");
            elems.each(function (index, elem) {
                var id = $(elem).parents("li.e-item").first().attr("id");
                $.ajax({
                    url: AppConfig.baseUrl + 'Document/Documents/GetFolderInfo',
                    type: 'post',
                    dataType: "json",
                    data: 'Id=' + id,
                    success: function (folder) {
                        var isCaseFolder = folder.type == "CaseFolder";
                        if (!folder.error) {
                            var link = "<a href=\"<%= Url.Content("~/Document") %>/" + (isCaseFolder ? "CaseFolders" : "Folders") + "/" + (isCaseFolder ? "Contents" : "Show") + "/" + id + "\" style=\"display: inline-flex;\" target=\"_blank\">" +
                                (folder.isClosed ? "<span style=\"background-image: url('" +
                                    (folder.isRecord ? "<%= Url.Content("~/Content/Images/closedCertified.png")%>" : "<%= Url.Content("~/Content/Images/closed.png")%>") +
                                "'); width: 10px; height: 16px;background-size: 10px;background-repeat: no-repeat;background-position: bottom;\" title=\"" + "<%=Html.Resource("Document, closed")%>" + "\"></span>" : "") +
                                (folder.isArchived ? "<span style=\"background-image: url('" +
                                    "<%=Url.Content("~/Content/Images/archive.png")%>" +
                                "'); width: 10px; height: 16px;background-size: 10px;background-repeat: no-repeat;background-position: bottom;\" title=\"" + "<%=Html.Resource("Document, archived")%>" + "\"></span>" : "") +
                                "<span style=\"background-image: url('<%= Url.Content( "~/Content/Images/workflow-action.png") %>'); width: 16px; height: 16px;\" title=\"" + (isCaseFolder ? '<%=Html.Resource("Document, OpenEntityinNewBrowserTab", Html.Resource("Document, Subcasefolder"))%>' : '<%=Html.Resource("Document, OpenEntityinNewBrowserTab", Html.Resource("Document, SubFolder"))%>') + "\"></span> " +
                                "</a>";
                            $(elem).parent().children('a').remove();
                            $(elem).parent().append(link);
                        }
                    }
                });
            });
        }

        function checkArchived(self) {
            if ($(self).is(':checked')) {
                //$(self).siblings("[name='checkArchived_Input']").val("true");
                sessionStorage.setItem("checkArchived", "true");
                $("#tabCfFolders ul li[archived='true']").fadeIn();
            } else {
                //$(self).siblings("[name='checkArchived_Input']").val("false");
                sessionStorage.setItem("checkArchived", "false");
                $("#tabCfFolders ul li[archived='true']").fadeOut();
            }


            //if (false) {
            var currentTarget = $("#tabCfFolders ul li:first")[0];
            var parentId = "<%=(Model.Item.Id)%>";
            var treeObj = $("#tabCfFolders").data("ejTreeView");
            var url = '<%=Url.Action("GetChildContents","Browser",new {area="Document"}) %>';

            $.ajax({
                url: url,
                type: 'post',
                dataType: "json",
                data: "root=" + parentId + "&folderId=" + parentId + "&showArchived=" + sessionStorage.getItem("checkArchived"),
                success: function (child) {

                    child = sortResults(child, "code", true);
                    //treeObj.collapseNode(currentTarget);
                    $(currentTarget).children("ul").children().remove();
                    treeObj.addNodes(child, currentTarget);
                    treeObj.expandNode(currentTarget);
                    linkExternalImage();


                    /* if ($("#" + parentId + "_fake").length) {
                         treeObj.removeNode($("#" + parentId + "_fake"));
                     }*/

                    //currentTarget.find('.e-load').removeClass('e-load');
                }
            });
            //}

        };

        function checkArchivedInTree() {

            if (sessionStorage.getItem("checkArchived") == "true") {
                $("#checkArchived").attr('checked', 'true');
                $("#tabCfFolders ul li[archived='true']").show();
            } else {
                $("#tabCfFolders ul li[archived='true']").hide();
            }
        }

        function changeArchivedImage() {
            $("#tabCfFolders ul li[archived='true']").each(function (index) {
                $(this).children("div").children("a").children("img").attr("src","<%=Url.Content("~/Content/Images/archive.png")%>");
            });
        }

        function insertParamCore(uri, key, value) {
            var re = new RegExp("([?&])" + key + "=.*?(&|$)", "i");
            var separator = uri.indexOf('?') !== -1 ? "&" : "?";
            if (uri.match(re)) {
                return uri.replace(re, '$1' + key + "=" + value + '$2');
            }
            else {
                return uri + separator + key + "=" + value;
            }
        }

    </script>
            
            	<!--Add-->
                <!--Extension para etiquetado-->
                <script type="text/javascript">
                    $(document).ready(function () {
                        var a = $('#Cmenu1>div[class=Cacciones]').find('a[href*="/Tags/CreateLabel/"]');
                        a.click(function (e) {
                            e.preventDefault();
                            $("#popupLabelOptions").dialog("open");
                            document.getElementById('ui-dialog-title-popupLabelOptions').innerHTML = 'Etiqueta nuevo radicado';
                        });
                    });
                </script>
                <%= Html.DrawPopupLabelOptions("popupLabelOptions", 
                    "(function(firstPosition,elementsAmount,printers){ "+
                        "var action='"+Url.Action("CreateLabel", "CustomTags", new { area = "Network", Id = Model.Item.Code, entity = "document"})+"';"+
                        "if(action.indexOf(\"?\")!=-1){"+
                                "action+=\"&firstPosition=\"+firstPosition+\"&elementsAmount=\"+elementsAmount+\"&printers=\"+printers" +
                        "}else{"+
                                "action+=\"?firstPosition=\"+firstPosition+\"&elementsAmount=\"+elementsAmount+\"&printers=\"+printers" +
                        "}"+
                        "window.location.href = action;"+
                         "$('#popupLabelOptions').dialog('close');" +
                        "return true;"+
                    "})",
                     "function(){$('#popupLabelOptions').dialog('close');}", true, true)%>
    
                <!--Generar etiquetas de metadatos OrganizationDataBaseLink-->
                <%= Html.DrawPopupLabelOptions("popupLabelMetadataOptions", "javaScript:fCreateLabelForMetadata();",
                                  "function(){$('#popupLabelMetadataOptions').dialog('close');}", true, true)%>
                <%= Html.Hidden("orgId") %>
                <%= Html.Hidden("code", Model.Item.Code) %>
            <!--EndAdd-->

    <% if (!Model.Item.IsClosed)
           { %>    
                <script type="text/javascript">

                    $(function () {

                        //DragAndDropHTML Documento libre a Hueco
                        $("tr[droppable='documentWitoutHolder']").droppable({
                            accept: $("tr[draggable='documentWitoutHolder']"),
                            hoverClass: "ui-state-active",
                            drop: function (event, ui) {
                                $("#dialog-confirm").dialog({
                                    buttons: {
                                        Aceptar: function () {
                                            $.ajax({
                                                type: "POST",
                                                url: AppConfig.baseUrl + "Document/Documents/ChangeDocumentType",
                                                data: "Id=" + $(ui.draggable).attr("documentid") + "&hDocumentTypeId=" + $(event.target).attr("holderdoctypeid"),
                                                success: function (data) {
                                                    if (!data.error) {
                                                        location.reload();
                                                    } else {
                                                        $("#dialog-confirm").dialog("close");
                                                        alert(data.result);
                                                    }
                                                }
                                            });
                                        },
                                        Cancelar: function () {
                                            $(this).dialog("close");
                                        }
                                    }
                                });
                                $("#dialog-confirm").html("<p>" + areYouSureChangeDocumentType + "</p>");
                                $("#dialog-confirm").dialog("open");
                            }
                        });




                        $("li[droppable='documentWitoutHolder']").droppable({
                            accept: $("tr[draggable='documentWitoutHolder']"),
                            hoverClass: "ui-state-active",
                            drop: function (event, ui) {

                                $(ui.draggable).css("background-color", "wheat");
                                $(event.target).find(".cont-list-mandatory, .cont-list").css("background-color", "wheat");
                                $(event.target).find(".cont-list-complete, .cont-list").css("background-color", "wheat");

                                $("#dialog-confirm").dialog({
                                    buttons: {
                                        Aceptar: function () {
                                            $.ajax({
                                                type: "POST",
                                                url: AppConfig.baseUrl + "Document/Documents/ChangeDocumentType",
                                                data: "Id=" + $(ui.draggable).attr("documentid") + "&hDocumentTypeId=" + $(event.target).attr("holderdoctypeid"),
                                                success: function (data) {
                                                    if (!data.error) {
                                                        //location.reload();
                                                        window.location.href = setParam(setParam(window.location.href, "st", $(window).scrollTop()), "holderfilter", "toClasify");
                                                    } else {
                                                        $(ui.draggable).css("background-color", "");
                                                        $(event.target).find(".cont-list-mandatory, .cont-list").css("background-color", "");
                                                        $(event.target).find(".cont-list-complete, .cont-list").css("background-color", "");
                                                        $("#dialog-confirm").dialog("close");
                                                        alert(data.result);
                                                    }
                                                }
                                            });
                                        },
                                        Cancelar: function () {
                                            $(ui.draggable).css("background-color", "");
                                            $(event.target).find(".cont-list-mandatory, .cont-list").css("background-color", "");
                                            $(event.target).find(".cont-list-complete, .cont-list").css("background-color", "");
                                            $(this).dialog("close");
                                        }
                                    }
                                });
                                $("#dialog-confirm").html("<p>" + areYouSureChangeDocumentType + "</p>");
                                $("#dialog-confirm").dialog("open");
                            }
                        });


                        $("tr[draggable='documentWitoutHolder']").draggable({
                            cancel: "span.notdraggablezone",
                            //containment: $("#ListCaseFolderContent").find(".grid"),
                            cursor: "move",
                            scroll: true,
                            cursorAt: { top: 0, left: ($(this).width() / 4) },
                            helper: function () {
                                var cloned = $(this).clone();
                                cloned.find("td:empty, td:first").remove();
                                return cloned;
                            },
                            start: function (event, ui) {
                                ui.helper.css('opacity', '0.6');
                            },
                            stop: function (event, ui) {
                                $("tr[draggable='documentWitoutHolder']").draggable("option", { revert: false });
                            }
                        });
                    });

                </script>
            
        <% } %>
    <!--Ajuste para nuevo paginado para volúmenes de documentos-->
        <script type="text/javascript">
            $(function () {
                if ($(".pagination span").length > 0) {
                    $(".pagination").append("<p style='text-align: center;float: right;width: min-content;color: black;padding-bottom: 0px;padding-top: 9px;'>" + $(".pagination:first")[0].innerText.split("\n")[0] + "</p>");
                    $(".pagination").contents().filter(function (i, e) {
                        return this.nodeName == "STRONG" || this.nodeName == "#text";
                    }).remove()
                    $(".pagination span").prepend("<p style='padding: 0px;text-align: center;color: black;'><%=Html.Resource("Core, Volumes").ToString()%></p>");
                } else {
                    $(".pagination").hide();
                };
            });
        </script>

</asp:Content>

<asp:Content ContentPlaceHolderID="LocationWrapper" ID="CaseFolderLocationContent" runat="server">
    <div id="Ubicacion">
        <label><%= Html.Resource("Document, Location") %>: </label>
        <%= Html.SmartBrowser("smartBrowser", Model.Item.Parent, false) %>
    </div>
    <% Html.RenderPartial("Document", "CaseFolderHeader", Model.Item); %>
    
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <div id="tabBasicData" class="tab-content">

        <!--table><tbody><tr><td><span class="featuredField">Destacados</span><hr></td></tr></tbody></!--table>
        <table id="grid1" class="grid"><caption>Datos venta</caption><tbody><tr id="trfield6242_20"><td class="tcolumna1" style="width: 220px;">Metadato buscable:</td><td class="tcolumna2"> prueba busqueda</td></tr></tbody></table>
        <table id="grid2" class="grid"><caption>Datos venta</caption><tbody><tr id="trfield6242_21"><td class="tcolumna1" style="width: 220px;">Metadato buscable:</td><td class="tcolumna2"> prueba busqueda</td></tr></tbody></table-->
        

        <%--<%=Html.CustomSignFields(Model.Item.EntityType, Model.Item,false)%>
        <%=Html.CustomFeaturedFields(Model.Item.EntityType, Model.Item, false)%>--%>

        <div id="Cfexplorador" class="cfexplorer">
            <%  //Ocultar botones de ALTA EXPEDIENTE/ ALTA DOCUMENTO/ ALTA CARPETA cuando los metadatos de la carpeta padre NO permiten ninguna creación #4387
                var notPermitNewFolder = ViewData["NotPermitNewFolder"] != null && ViewData["NotPermitNewFolder"].Equals(true);
                var notPermitNewCaseFolder = ViewData["NotPermitNewCaseFolder"] != null && ViewData["NotPermitNewCaseFolder"].Equals(true);
                var notPermitNewDocument = ViewData["NotPermitNewDocument"] != null && ViewData["NotPermitNewDocument"].Equals(true);
                %>
            <div class="content-container-fluid cfexplorer-content">
                <div class="row">
                    <div class="cols-sample-area">
                        <div id="folderTree" style="width: 100%; max-width: 100%; padding-bottom: 3px;">
                            <span style="padding-left: 10px;">
                                <%if (Model.CfBrowser.SelectedFolder != null && !Model.CfBrowser.SelectedFolder.IsClosed && !Model.Item.IsClosed)
                                    { %>
                                <a href="#" onclick="javaScript:RequestActionConfirmation('Atención, esta acción de borrado no se puede deshacer <%=(Model.CfBrowser.SelectedFolder != null ? Model.CfBrowser.SelectedFolder.Code : "No hay carpeta seleccionada")%>, ¿desea continuar?','/Document/<%=(Model.CfBrowser.SelectedFolder != null ? (Model.CfBrowser.SelectedFolder.EntityDiscriminator == "casefolder" ? "CaseFolders" : "Folders") : "CaseFolders")%>/Delete/<%=(Model.CfBrowser.SelectedFolder != null ? Model.CfBrowser.SelectedFolder.Id : Model.Item.Id)%>','Disculpe, debe seleccionar algún elemento de la lista');" style="font-size: 11px;">Borrar</a><% } else {%><span style="font-size:11px">Borrar</span><% } %>
                                 - 
                                <%if (((Model.CfBrowser.SelectedFolder != null && !Model.CfBrowser.SelectedFolder.IsClosed) || (Model.CfBrowser.SelectedFolder == null)) && !Model.Item.IsClosed && !notPermitNewFolder)
    { %>
                                <a href="<%=Url.Action("New_Step1", "Folders", new { parentId = (Model.CfBrowser.SelectedFolder != null ? Model.CfBrowser.SelectedFolder.Id : Model.Item.Id), GoUrl = HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()) }) %>" style="font-size: 11px;">Nueva carpeta</a>
                                <% } else {%><span style="font-size:11px" title="<%=notPermitNewFolder?HttpUtility.HtmlEncode(Html.Resource("Core,NotPermitNewContentsBySpecialMetadata")):string.Empty%>">Nueva carpeta</span><% } %>
                                 - 
                                <%if (((Model.CfBrowser.SelectedFolder != null && !Model.CfBrowser.SelectedFolder.IsClosed) || (Model.CfBrowser.SelectedFolder == null)) && !Model.Item.IsClosed && !notPermitNewCaseFolder)
    { %>
                                <a href="<%=Url.Action("QuickNew", "CaseFolders", new { hFolderId = Model.CfBrowser.SelectedFolder != null ? Model.CfBrowser.SelectedFolder.Id : Model.Item.Id, hCaseFolderTypeId = Model.CfBrowser.ParentFolderCurrentRelatedCaseFolderType != null ? Model.CfBrowser.ParentFolderCurrentRelatedCaseFolderType.Id.ToString() : "", isCaseFolderTypeFixed = Model.CfBrowser.IsParentFolderCurrentRelatedCasefolderTypeFixed, GoUrl = HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()) }) %>" style="font-size: 11px;">Nuevo expediente</a>
                                <% } else {%><span style="font-size:11px" title="<%=notPermitNewCaseFolder?HttpUtility.HtmlEncode(Html.Resource("Core,NotPermitNewContentsBySpecialMetadata")):string.Empty%>">Nuevo expediente</span><% } %>
                                <span style="float: right">
                                <%=Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"))%>
                                <%=Html.CheckBox("checkArchived", false, new { onclick = "checkArchived(this)" }) %>
                                </span>
                            </span>
                            <div id="tabCfFolders">
                                <ul style="width: 100%;">
                                    <li class="expanded" name="CaseFolderRoot"><%=Html.Resource("Document, CaseFolderRoot")%>
                                        <%=Html.RenderTreeContentsHierarchy(Model.Item, Model.CfBrowser.SelectedFolder, null) %>
                                        <%--<ul>
                                            <% foreach (var folder in Model.Item.Folders)
                                               { %>
                                                   <li id="<%=folder.Id%>">
                                                       <a href="#">
                                                       <span style="background-image: url('<%=Url.Content(string.Format("~/Content/Images/{0}", folder.GetType() == typeof(CaseFolder) ? "file.gif" : "folder.gif"))%>'); width: 16px; height: 16px; vertical-align: sub; display: inline-block">
                                                       </span><%=folder.Name%></a>
                                                       <ul><li id="<%=folder.Id + "_fake"%>"></li></ul>
                                                   </li>
                                            <% } %>
                                        </ul>--%>
                                   </li>
                                </ul>
                            </div>
                            <div>
                                <ul id="treeviewMenu" style="display: none;">
                                    <li><a href="#">Crear carpeta</a></li>
                                    <li><a href="#">Crear expediente</a></li>
                                    <li><a href="#"><span style="margin-left: 5px; margin-top: 1px;" class="remove-ico"></span>Borrar</a></li>
                                    <%--<li><a href="#">Disable Item</a></li>
                                    <li><a href="#">Enable Item</a></li>--%>
                                </ul>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="content-container-fluid cfexplorer-content">
                <div class="row">
                    <div class="cols-sample-area">
                        <div style="width: 280px; max-width:100%">
                            <div id="tabCfStructure">
                                <ul>
                                    <% var numDocs = Model.CfBrowser.GridItems.Count; var numPages = Convert.ToInt32(Math.Ceiling((decimal)numDocs / (decimal)Model.CfBrowser.DocumentsListInfo.PageSize));%>
                                    <li class="expanded"><span><%=Html.Resource("Core, Volumes")%>&nbsp;<%="(" + numDocs + " docs)" %><br /></span>
                                        <ul>
                                            <%for (int i = numPages; i > 0; i--)
    {
                                               %>
                                                    <li holderId="" style="padding-bottom: 2px;" class="">
                                                        <div>
                                                        <a href="<%=Model.CfBrowser.DocumentsListInfo.Page != i ? string.Format("javascript:location.href = insertParamCore(insertParamCore(location.href, '{0}', '{1}'), '{2}', '{3}')", "documentpage", i, "documentpageSize", Model.CfBrowser.DocumentsListInfo.PageSize) : "#"%>">
                                                        <div class="cont-list" style="<%=Model.CfBrowser.DocumentsListInfo.Page == i ? "background-color: #fcf4ab" : ""%>">
                                                        <div class="cont-details">
                                                            <b><%=string.Format("{0} {1}", Html.Resource("Core, Volume"), i.ToString())%></b><br />
                                                            <span style="float: left;"></span>
                                                            <span style="float: right;"><%=(i - 1) * Model.CfBrowser.DocumentsListInfo.PageSize + 1%> - <%= (i == numPages ? numDocs : i * Model.CfBrowser.DocumentsListInfo.PageSize)%>&nbsp;</span>
                                                        </div>
                                                        <div class="treeFooter" style="<%=Model.CfBrowser.DocumentsListInfo.Page == i ? "display:block" : "display:none"%>"></div>
                                                        </div>
                                                        </a>
                                                        </div>
                                                    </li>
                                            <% } %>
                                        </ul>
                                   </li>
                                </ul>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="content-container-fluid cfexplorer-content">
                <div class="row">
                    <div class="cols-sample-area">
                        <div style="width: 98%; max-width:100%">
                            <div id="tabCaseFolderElements">
                                <ul>                                    
                                    <li class="expanded"><span><%=Html.Resource("Document, CaseFolderElements")%><br /></span>
                                        <ul>
                                            <li>
                                            <%Html.Grid(Model.CfBrowser.GridCaseFolderElements.Count > 0 ? Model.CfBrowser.GridCaseFolderElements : null)
                                                .Columns(column => {
                                                    // Type
                                                    column.For(p =>
                                                            p.isExpectedDocument
                                                                ? p.Holder.IsFilled
                                                                    ? new MvcHtmlString(string.Format("{0} {1}", Html.ShowImage(p.Document.EntityType.Image, FileRepository.ImageTypeRepository, string.Format("{1} [{0}]", p.Document.EntityType.Code, p.Document.EntityType.Name.SingleString), new Guid(DocumentType.DefaultDocTypeImageId)).ToHtmlString(), p.Document.EntityType.IsLocked ? Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked")).ToString() : string.Empty))
                                                                    : new MvcHtmlString(string.Format("{0} {1}", Html.ShowImage(p.Holder.CaseFolderElement.DocumentType.Image, FileRepository.ImageTypeRepository, string.Format("{1} [{0}]", p.Holder.CaseFolderElement.DocumentType.Code, p.Holder.CaseFolderElement.DocumentType.Name.SingleString), new Guid(DocumentType.DefaultDocTypeImageId)).ToHtmlString(), p.Holder.CaseFolderElement.DocumentType.IsLocked ? Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked")).ToString() : string.Empty))
                                                                : new MvcHtmlString(string.Format("{0} {1}", Html.ShowImage(p.Document.EntityType.Image, FileRepository.ImageTypeRepository, string.Format("{1} [{0}]", p.Document.EntityType.Code, p.Document.EntityType.Name.SingleString), new Guid(DocumentType.DefaultDocTypeImageId)).ToHtmlString(), p.Document.EntityType.IsLocked ? Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked")).ToString() : string.Empty))
                                                            )
                                                            .Encode(false);
                                                    if (Model.CfBrowser.SelectedFolder == null || Model.CfBrowser.SelectedFolder is CaseFolder)
                                                    {
                                                      // holder options
                                                      column.For(
                                                                p => Html.DrawHolderOrOptions(p, Model.CfBrowser.SelectedFolder != null ? (CaseFolder)Model.CfBrowser.SelectedFolder : Model.Item, Model.CanEditContent, Model.CfBrowser.CanNewDocument, Model.CfBrowser.CanCopyDocument, true, HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()))
                                                                ).Encode(false);
                                                    }
                                                    else
                                                    {
                                                      // folder name
                                                      column.For(
                                                                p => Html.DrawHolderOrOptions(p, Model.Item, Model.CanEditContent, Model.CfBrowser.CanNewDocument, Model.CfBrowser.CanCopyDocument, true, HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()))
                                                                ).Encode(false);
                                                    }                                                  
                                                })
                                        .RenderUsing(new ExpectedDocumentGridRenderer())
                                        .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFound", Html.Resource("Core, Document").ToLower()))).Attributes(Id => "tableCaseFolderElements", Style => "font-size: x-small" ).Render();
                                                %>
                                            </li>
                                        </ul>
                                   </li>
                                </ul>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <script type="text/javascript">
                //Oculta y cambia los links de huecos para no crear docuentos en ellos. Script para mejora #4957
                $("#tableCaseFolderElements td a").each(function (index) {

                    if ($(this).attr("onclick")) {
                        $(this).attr("onclick", $(this).attr("onclick").replace("Holder=True", "").replace(/caseFolderElementId=(\w+)/, ""));
                        if ($(this).attr("onclick").includes("MoveToLinkHolder") || $(this).attr("onclick").includes("CopyToLinkHolder")) {
                            $(this).hide();
                            $(this).get(0).previousSibling.remove();
                            if ($(this).get(0).nextSibling.nodeValue == ")") {
                                $(this).get(0).nextSibling.remove();
                                if ($(this).get(0).nextSibling.nodeName == "BR") $(this).get(0).nextSibling.remove();
                            }
                        }
                    } else {
                        if ($(this).attr("href")) $(this).attr("href", $(this).attr("href").replace("Holder=True", "").replace(/caseFolderElementId=(\w+)/, "") + "&es-ES-title=" + $(this).siblings("span.nombrehueco").text().replace(":", ""));
                    }
                });

            </script>
            <style>
                
                .e-treeview .e-active {
                    color: #333;
                }

                #tabCfFolders .e-item img.e-align {
                    vertical-align: inherit;
                    margin: 0px 3px 0px 0px;
                }

                #tabCfFolders .e-treeview-ul {
                    margin-left: 0px;
                }

                #tabCfFolders li div a.e-text.CanSelect{
                    white-space: initial;
                }

                .cfexplorer {
                    font-size: 75%;	
	                /*! text-align: justify; */
	                /*! padding: 0px; */	
	                width: 24.5%;
	                margin: 5px;
	                float: left;
	                opacity:1;
	                filter:alpha(opacity=100);
                }
                /*Color.css*/
                .cfexplorer-content {
	                color: #032e00;	
	                /*! background:#b3c0b2 url(images/caption_fondo.png) repeat-x scroll left top; */
	                border: #ccd5cc  1px solid;
                }

                 .e-treeview .e-item {
                     padding: 0px;
                 }

                .e-treeview .e-node-hover, .e-treeview .e-active {
                    background: transparent;
                    border-color: transparent;
                }

                .e-treeview .e-node-hover {
                    opacity: 0.8;
                }

                .con-img {
                    float: left;
                }

                .cont-list-complete {
                    background: none repeat scroll 0 0 white;
                    border: 1px solid #74a247;
                    /*height: 50px;*/
                    width: 215px;
                    color: #5c5c5c;
                    border-radius: 0px 3px 3px 0px;
                }

                .cont-list-mandatory {
                    background: none repeat scroll 0 0 white;
                    border: 1px solid #F67C7C;
                    /*height: 50px;*/
                    width: 215px;
                    color: #5c5c5c;
                    border-radius: 0px 3px 3px 0px;
                }

                .cont-list {
                    background: none repeat scroll 0 0 white;
                    border: 1px dotted #BBBCBB;
                    /*height: 50px;*/
                    width: 215px;
                    color: #5c5c5c;
                    border-radius: 0px 3px 3px 0px;
                    /*line-height: 17px;*/
                }

                .cont-details {
                    /*margin-top: 12px;*/
                    font-size: 11px;
                    margin-left: 5px;
                    overflow: hidden;
                }

                .uk-style, .material .e-treeview > ul > li > div > .e-text {
                    background-color: #74A247 !important;
                    color: #FFFFFF !important;
                }

                .usa-style, .material .e-treeview > ul > li + li > div > .e-text {
                    background-color: #12A99A !important;
                    color: #FFFFFF !important;
                }

                .cont-del {
                    background-position: -6px -10px;
                    background-repeat: no-repeat;
                    float: right;
                    height: 16px;
                    width: 16px;
                    cursor: pointer;
                }

                .treeFooter {
                    height: 5px;
                    width: 100%;
                    /*clear: right;*/
                }

                .cont-list-complete .treeFooter {
                    background-color: #ACDA7F;
                }

                .cont-list-mandatory .treeFooter {
                    background-color: #F6CECE;
                }

                .cont-list .treeFooter {
                    background-color: gray;
                }
                
                .material .e-treeview{
                    width:350px !important;
                }

                .remove-ico {
                    background-image: URL(<%=Html.Theming().Image("reject.png") %>);
                    height: 16px;
                    left: 2px;
                    top: 4px;
                    width: 16px;
                }

                .holder-incomplete {
                    border-left: 3px solid #f6cece;
                }

                /*SearchBox*/
                .rounded { 
	                border-radius:15px; 
	                -moz-border-radius:15px; 
	                -webkit-border-radius:15px; 
                }

                .lighter input[type=text]{
                    padding: 1px 10px 2px 25px;
	                margin: 1px;
	                background: #fcfcfc url('<%=Url.Content(string.Format("~/Content/Images/search.png"))%>') no-repeat 4px 2px;
                    float: right;
                    font-size: 11px;
                }         

                    /*Efecto de ocultar popup*/
                 .ui-effects-transfer { border: 2px dotted gray; } 

                 /*Ajuste para nuevo paginado para volúmenes de documentos*/
                 #ListCaseFolderContent .pagination{
                    margin-right: 0;
                    width:auto;
                    color: black !important;
                    padding-top: 0px;
                 }
                 #ListCaseFolderContent .lighter input{
                     float:initial !important;
                     margin-top: 9px !important;
                 }
                 #ListCaseFolderContent .lighter{
                     text-align: end;
                 }
                 #ListCaseFolderContent .pagination span a, #ListCaseFolderContent .pagination span b{
                     border-radius: 10px;
                     color: black !important;
                     margin: 2px;
                 }
                 #ListCaseFolderContent .pagination span b{
                     border: 2px solid black;
                     height: 18px;
                     width: 18px;
                     display: flex;
                     justify-content: center;
                     align-items: center;                     
                 }
                 #ListCaseFolderContent .pagination strong{
                     color: black !important;
                 }
                 #ListCaseFolderContent .pagination span{
                     padding-bottom: 0px;
                     position: static;
                 }

            </style>
        </div>
        <div id="Ctextocontenido" class="explorador">
            
            
            <% // Formulario necesario para ejecutar acciones relacionadas como Copiar a, o Mover %>
    <%using (Html.BeginForm("View", "CaseFolders", FormMethod.Post, new { id = "form", name = "form" }))
       {%>

            <div id="datodocumento1" style="padding: 0;">
            <%
                var actualFolder = Model.CfBrowser.SelectedFolder ?? Model.Item;
                var isCaseFolder = Model.CfBrowser.SelectedFolder == null || Model.CfBrowser.SelectedFolder.GetType() == typeof(CaseFolder);
                var goUrl = HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString());    
            
                if (Model.CfBrowser.SelectedFolder != null)
                { %>
                    <div style="float: left">
                        <%=Html.ShowImageByEntity((Model.CfBrowser.SelectedFolder != null) ? Model.CfBrowser.SelectedFolder.EntityType.Id.ToString(): string.Empty,isCaseFolder ? CaseFolderType.SmallEmptyCaseFolderImage : FolderType.SmallEmptyFolderImage, FileRepository.ImageTypeRepository, isCaseFolder ? CaseFolderType.DefaultSmallEmptyFolderImageSource : FolderType.DefaultSmallEmptyFolderImageSource, string.Empty, "height: 16px; width: 16px; float: left; margin-right: 5px;'")%>
                        <%=Html.ActionLink(Model.CfBrowser.SelectedFolder.Title.SingleString + " (" + Model.CfBrowser.SelectedFolder.Code + ")", isCaseFolder ? "Contents" : "Show" ,isCaseFolder ? "CaseFolders" : "Folders", new{ Id = Model.CfBrowser.SelectedFolder.Code },new{ target = "_blank"})%>
                        <span><%if (Model.CfBrowser.SelectedFolder is CaseFolder && ((CaseFolderType)Model.CfBrowser.SelectedFolder.EntityType).IsStorageType)
                                  {%>
                                      <%=string.Format("({0} docs)", Model.CfBrowser.AllowedDocuments.TotalCount())%>
                            <%} else { %>
                                      <%=Html.FolderAndCaseFolderInformation(Model.CfBrowser.SelectedFolder) %>
                            <%} %>
                        </span>
                        <%if (Model.CfBrowser.SelectedFolder.IsClosed){%>
                            <%=Html.Image(Url.Content(string.Format("~/Content/Images/closed{0}.png", (Model.CfBrowser.SelectedFolder.IsRecord) ? "Certified" : "")), Html.Resource("Document, closed"))%>
                        <%}if (Model.CfBrowser.SelectedFolder.IsArchived){%>
                            <%=Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"))%>
                        <%} %>
                        
                        <%=Html.ImageActionLink(Url.Content("~/Content/Images/workflow-action.png"),"", isCaseFolder ? "Contents" : "Show" ,isCaseFolder ? "CaseFolders" : "Folders", Model.CfBrowser.SelectedFolder.Title.SingleString + " (Abre en ventana independiente)", new{ Id = Model.CfBrowser.SelectedFolder.Id },new{ target = "_blank", style = "width: 16px; height: 16px;"})%>
                        <%--sb.Append("<a href=\"" + href + "\" style=\"display: inline-flex; float: right;\" target=\"_blank\"><span style=\"background-image: url('" +
                                  htmlHelper.ResolveUrl("~/Content/Images/workflow-action.png") +
                                  "'); width: 16px; height: 16px;\"></a>");--%>
                    </div>

                  <%
                }
            %>
                
            </div>
            
            <div id="ListCaseFolderContent" style="clear: both;">                               

            <%=Html.DrawMultipleActions(Url, Model.CfBrowser.ButtonActions, Model.CfBrowser.DropDownActions, Model.CfBrowser.GridItems.Count(x => (Model.CfBrowser.SelectedFolder != null && !x.IsFirstChild) || (Model.CfBrowser.SelectedFolder == null && x.IsFirstChild)), "Caccionesmultiples", "ListCaseFolderContent")%>
                <%if (!actualFolder.IsClosed && Model.CanEditContent)
                    { %>
                <script type="text/javascript">$(".Caccionesmultiples").append('<%= Html.Button("multipleMoveToHolderLight", Html.Resource("Core, MoveToCaseFolder"), HtmlButtonType.Button, string.Format("if($('.item_check:checked').length > 0){2}$(\"#form\").attr(\"action\", \"{0}\");$(\"#PopupHolderSelection\").dialog(\"open\"){3}else{2}alert('{1}'){3}", Url.Action("multipleMoveToHolderLight", "Documents"), Html.Resource("Core, NoItemSelected"), "{", "}")) %>')</script>    
                <%} %>
            <div class="Caccionesindependientes">                
                <% if (isCaseFolder)
                   { %>
                <% if (!actualFolder.IsClosed && Model.CfBrowser.CanNewDocument)
                   { %>
                    <% if (!notPermitNewDocument)
                        {
                            if (Model.CfBrowser.ParentFolderCurrentRelatedDocumentType != null)
                            { %>
                        <%= Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new {hFolderId = actualFolder.Id, hDocumentTypeId = Model.CfBrowser.ParentFolderCurrentRelatedDocumentType.Id.ToString(), isDocumentTypeFixed = Model.CfBrowser.IsParentFolderCurrentRelatedDocumentTypeFixed, GoUrl = goUrl}))) %>
                    <% }
                       else
                       { %>
                        <%= Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new {hFolderId = actualFolder.Id, GoUrl = goUrl}))) %>
                    <% }
                        } else{ %>
                            <%=Html.HelpTooltip(HttpUtility.HtmlEncode(Html.Resource("Core,NotPermitNewContentsBySpecialMetadata")), 0, false,"helpFieldHelp3",Html.Resource("Core,NotPermitNewContentsBySpecialMetadata"))%>
                        <%} %>
                    <%= Html.GetMoveFromAndCopyFromLink(null, Model.CfBrowser.CanNewDocument, Model.CfBrowser.CanEditContent, Model.CfBrowser.CanCopyDocument, true) %>
                <% } %>
                 <% if (Model.CfBrowser.Filter != null && Model.CfBrowser.Filter.CanViewArchived)
                     {
                         var archived = Model.CfBrowser.Filter.IsActive && Model.CfBrowser.Filter.IsArchived != null && Model.CfBrowser.Filter.IsArchived.Value;%>
                        <%if(archived){ %>
                                <script type="text/javascript">if (!location.href.includes("archived")) history.pushState(null, "", insertParamCore(location.href, 'archived', 'true'));</script>
                        <%} %>
                    <%= Html.CheckBox("ViewArchived", archived , new { onclick = string.Format("location.href=insertParamCore(location.href, 'archived', '{0}')", archived ? "false" : "true"), style = "vertical-align: text-bottom"}) %>
                    <%= Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, ViewArchived"), new { style = "vertical-align: text-bottom" }) %>
                <%} %>
                <% }
                   else
                   { %>
                        <%if (!actualFolder.IsClosed && Model.CfBrowser.CanNewDocument)
                          { 
                            if (Model.CfBrowser.ParentFolderCurrentRelatedDocumentType != null)
                            { %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = actualFolder.Id, hDocumentTypeId =  Model.CfBrowser.ParentFolderCurrentRelatedDocumentType.Id.ToString(), isDocumentTypeFixed=Model.CfBrowser.IsParentFolderCurrentRelatedDocumentTypeFixed, GoUrl = goUrl })))%>
                            <%}else{ %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = actualFolder.Id, GoUrl = goUrl })))%>
                            <%} %>
                        <%} %>
                <% } %>
            </div>
            <div class="lighter">
                <input id="searchInput" type="text" class="search rounded" placeholder="Buscar...">
                  <%if (DocumentSettings.Current.ShowDocumentFormatInCasefolderContentsView == true ) {%>
            <span> <% var ListOptions=CustomFieldExtensions.ShowFormat(); %>
                            <%=Html.DropDownList("ShowFormat", ListOptions,new { @class="form-control"})%> 
                 <%}%></span>
            </div>
<div id="table_fbody">
        <%
            var ConfigurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
            var colorsConfigurationEntry = ConfigurationService.FindAllConfigurationEntries().ToList().Find(j => j.Keyword == "CustomizeBackgroundColorByStates");
            var colorsEntry = colorsConfigurationEntry != null && colorsConfigurationEntry.Value != null ? colorsConfigurationEntry.Value : "";

            Html.Grid(Model.CfBrowser.GridItems.Count > 0 ? Model.CfBrowser.GridItems.AsPagination(Model.CfBrowser.DocumentsListInfo.Page, Model.CfBrowser.DocumentsListInfo.PageSize) : null)
                      .Columns(column => {
                              // check
                              column.For(
                                  p =>
                                  p.isExpectedDocument
                                      ? p.Holder.IsFilled
                                              ? "<span class='notdraggablezone'>" + Html.CheckThis(p.Holder.Document.Id) + "</span>"
                                              : string.Format("<img alt=\"{0}\" src=\"{1}\" title=\"{0}\" />", Html.Resource("Workflow, Pending"), Url.Content("~/Content/Images/empty_expecteddocument.png"))
                                      : "<span class='notdraggablezone'>" + Html.CheckThis(p.Document.Id) + "</span>")
                                  .Named(Html.CheckAll("ListCaseFolderContent")).Encode(false).
                                  HeaderAttributes(
                                  new Hash(Class => "tcolumnapeq", scope => "col"));

                              // file
                              column.For(
                                      p =>
                                      p.isExpectedDocument
                                          ? p.Holder.IsFilled && p.Holder.Document.MainFile != null
                                                  ? Html.FileImageActionLink(p.Holder.Document.MainFile, "GetFile", "Documents", new { id = p.Holder.Document.Id, repository = DocumentModule.DocumentRepository, area = "Document" }, new { docid = p.Holder.Document.MainFile.Id, title = p.Holder.Document.MainFile.Name }, true).ToString()
                                                  : string.Empty
                                          : p.Document.MainFile != null
                                                  ? Html.FileImageActionLink(p.Document.MainFile, "GetFile", "Documents", new { id = p.Document.Id, repository = DocumentModule.DocumentRepository, area = "Document" }, new { docid = p.Document.MainFile.Id, title = p.Document.MainFile.Name }, true).ToString()
                                                  : string.Empty
                                      ).HeaderAttributes(
                                      new Hash(Class => "tcolumnapeq", scope => "col")).Named(Html.Label("countCheckDocument", "(0)", new { id = "countCheckDocument" }).ToString()).Encode(false);

                          if (Model.CfBrowser.SelectedFolder == null || Model.CfBrowser.SelectedFolder is CaseFolder)
                          {
                                  // holder options
                                  column.For(
                                          p => Html.DrawHolderOrOptions(p, Model.CfBrowser.SelectedFolder != null ? (CaseFolder)Model.CfBrowser.SelectedFolder : Model.Item, Model.CanEditContent, Model.CfBrowser.CanNewDocument, Model.CfBrowser.CanCopyDocument, true, HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()))
                                          ).Named(Html.OrderbyLink<Document>(Html.Resource("Core, Document"), x => x.Title.ToString())).Encode(false)
                                          .HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col"));
                          }
                          else
                          {
                                  // folder name
                                  column.For(
                                          p => Html.DrawHolderOrOptions(p, Model.Item, Model.CanEditContent, Model.CfBrowser.CanNewDocument, Model.CfBrowser.CanCopyDocument, true, HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()))
                                          ).Named(Html.OrderbyLink<Document>(Html.Resource("Core, Document"), x => x.Title.ToString())).Encode(false)
                                          .HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col"));
                          }

                              // code
                              column.For(p =>
                                      p.isExpectedDocument
                                          ? p.Holder.IsFilled
                                              ? "<span class='notdraggablezone'>" + p.Document.Code + "</span>"
                                              : string.Empty
                                          : "<span class='notdraggablezone'>" + p.Document.Code + "</span>"
                                      ).Named(Html.Resource("Core, Code"))
                                      .HeaderAttributes(new Hash(scope => "col"))
                                      .Encode(false);

                              // Muestra icono si se trata de una referencia al documento
                              column.For(p => Html.Image(Url.Content("~/Content/Images/document_reference.png"), "Este documento es una referencia al documento original, que se encuentra en otra ubicación")).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(p => p.Holder != null && p.Holder.IsReference && p.Holder.IsFilled).Encode(false);

                              // Muestra icono si el documento es de entrada/salida
                              column.For(p => p.Document.Mode == DocumentRegistryMode.In ? Html.Image(Url.Content("~/Content/Images/ico_cunyo_in.png"), Html.Resource("Document, IN")) : p.Document.Mode == DocumentRegistryMode.Out ? Html.Image(Url.Content("~/Content/Images/ico_cunyo_out.png"), Html.Resource("Document, OUT")) : new MvcHtmlString(string.Empty)).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => (!x.isExpectedDocument || x.Holder.IsFilled) && (x.Document.Mode == DocumentRegistryMode.In || x.Document.Mode == DocumentRegistryMode.Out)).Encode(false);

                              // Muestra icono si el documento esta bloqueado
                              column.For(p => Html.Image(Url.Content("~/Content/Images/doclocked.png"), p.Document.LockedBy.ToLower() != this.ViewContext.HttpContext.User.Identity.Name.ToLower() ? string.Format("Documento bloqueado por el usuario {0}", p.Document.LockedBy) : "Usted esta bloqueando este documento")).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => (!x.isExpectedDocument || x.Holder.IsFilled) && x.Document.IsLocked).Encode(false);

                              // Muestra icono si el documento esta archivado          
                              column.For(p => Html.Image(Url.Content("~/Content/Images/archive.png"), "El documento esta archivado")).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => (!x.isExpectedDocument || x.Holder.IsFilled) && x.Document.IsArchived).Encode(false);

                              // Muestra icono si el documento no ha sido descargado por el usuario actual
                              column.For(p => Html.Image(Url.Content("~/Content/Images/downloaded.gif"), Html.Resource("Core, Downloaded"))).CellCondition(x => x.Holder != null && x.Holder.IsFilled && x.Document != null && x.Document.MainFile != null && x.Document.MainFile.DownloadedUsers.Any(y => y.UserName.ToLower() == this.ViewContext.HttpContext.User.Identity.Name.ToLower())).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);

                              // Muestra icono si el documento es un record
                              column.For(p => Html.Image(Url.Content("~/Content/Images/record.png"), Html.Resource("Document, Record")).ToString()).CellCondition(x => (!x.isExpectedDocument || x.Holder.IsFilled) && x.Document.IsRecord).Encode(false);

                              // Type
                              column.For(p =>
                                      p.isExpectedDocument
                                          ? p.Holder.IsFilled
                                              ? new MvcHtmlString(string.Format("{0} {1} {2}", Html.ShowImage(p.Document.EntityType.Image, FileRepository.ImageTypeRepository, string.Format("{1} [{0}]", p.Document.EntityType.Code, p.Document.EntityType.Name.SingleString), new Guid(DocumentType.DefaultDocTypeImageId)).ToHtmlString(), p.Document.EntityType.Name.SingleString, p.Document.EntityType.IsLocked ? Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked")).ToString() : string.Empty))
                                              : new MvcHtmlString(string.Format("{0} {1} {2}", Html.ShowImage(p.Holder.CaseFolderElement.DocumentType.Image, FileRepository.ImageTypeRepository, string.Format("{1} [{0}]", p.Holder.CaseFolderElement.DocumentType.Code, p.Holder.CaseFolderElement.DocumentType.Name.SingleString), new Guid(DocumentType.DefaultDocTypeImageId)).ToHtmlString(), p.Holder.CaseFolderElement.DocumentType.Name.ToString(), p.Holder.CaseFolderElement.DocumentType.IsLocked ? Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked")).ToString() : string.Empty))
                                          : new MvcHtmlString(string.Format("{0} {1} {2}", Html.ShowImage(p.Document.EntityType.Image, FileRepository.ImageTypeRepository, string.Format("{1} [{0}]", p.Document.EntityType.Code, p.Document.EntityType.Name.SingleString), new Guid(DocumentType.DefaultDocTypeImageId)).ToHtmlString(), p.Document.EntityType.Name.ToString(), p.Document.EntityType.IsLocked ? Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked")).ToString() : string.Empty))
                                      ).Named(Html.OrderbyLink<Document>(Html.Resource("Core, Type"), x => x.EntityType.ToString()))
                                      .HeaderAttributes(new Hash(scope => "col"))
                                      .Encode(false);

                              // mandatory
                              column.For(p =>
                                      p.isExpectedDocument
                                          ? p.Holder.CaseFolderElement.Mandatory
                                              ? Html.Resource("Core, Yes")
                                              : Html.Resource("Core,No")
                                          : "").Named(Html.Resource("Core, Compulsory"))
                                      .HeaderAttributes(new Hash(scope => "col"))
                                      .Encode(false);

                              // workflowState
                              column.For(p =>
                                      p.isExpectedDocument
                                          ? p.Holder.IsFilled
                                              ? string.Format("<span {0}>{1}</span>", p.Document.WorkflowState!=null && !string.IsNullOrEmpty(Array.Find(colorsEntry.Split(';'), n => Regex.IsMatch(p.Document.WorkflowState, n.Split(',')[0]))) ? " style='background: " + Array.Find(colorsEntry.Split(';'), n => Regex.IsMatch(p.Document.WorkflowState, n.Split(',')[0])).Split(',').ToArray().Last() + ";padding: 1px;border-radius: 5px;'" : "", Html.Resource("Workflow, " + p.Document.WorkflowState).SanitizeWorkflow())
                                              : ""
                                          : string.Format("<span {0}>{1}</span>", p.Document.WorkflowState!=null && !string.IsNullOrEmpty(Array.Find(colorsEntry.Split(';'), n => Regex.IsMatch(p.Document.WorkflowState, n.Split(',')[0]))) ? " style='background: " + Array.Find(colorsEntry.Split(';'), n => Regex.IsMatch(p.Document.WorkflowState, n.Split(',')[0])).Split(',').ToArray().Last() + ";padding: 2px;border-radius: 5px;'" : "", Html.Resource("Workflow, " + p.Document.WorkflowState).SanitizeWorkflow())
                                      ).Named(Html.Resource("Core, State"))
                                      .HeaderAttributes(new Hash(scope => "col"))
                                      .Encode(false);

                              // versiones
                              if (DocumentSettings.Current.HasVersions)
                          {
                              column.For(p => p.Document.IsDocumentTypeVersionable ? p.Document.VersionLabel : string.Empty).Encode(false).Named(Html.Resource("Document, Version")).CellCondition(x => !x.isExpectedDocument || x.Holder.IsFilled).Encode(false);
                          }

                              // dateCreated
                              column.For(p =>
                                  p.isExpectedDocument
                                      ? p.Holder.IsFilled
                                          ? Html.ParseDate(p.Document.DateCreated.ToLocalTime())
                                          : ""
                                      : Html.ParseDate(p.Document.DateCreated.ToLocalTime())
                                  ).Named(Html.Resource("Core, DateCreated"))
                                  .HeaderAttributes(new Hash(scope => "col"))
                                  .Encode(false);
                            
                           //Formato del documento                          if (DocumentSettings.Current.ShowDocumentFormatInCasefolderContentsView)                          {                              column.For(p => Model.GetFormat(Html, Url, p.Document)).Encode(false);                          }

                      })
                    .RenderUsing(new ExpectedDocumentGridRenderer())
                    .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFound", Html.Resource("Core, Document").ToLower()))).Attributes(@isDataBody => "true").Render();

                %>
    </div>
        </div>
            <%= Html.Hidden("currentFolder", Model.Item.Id)%>
            <%--<%= Html.Hidden("destinationFolder", "") %>--%>    
            <%=Html.Hidden("Code", Model.Item.Code)%>
            <%--=Html.Hidden("GoUrl", HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()))--%>
            <%=Html.Hidden("destinationFolder", Model.CfBrowser.SelectedFolder == null ? Model.Item.Id : Model.CfBrowser.SelectedFolder.Id)%>
            <%=Html.Hidden("currentEnvironmentFolder", Model.Item.Parent.Id)%>
            <%=Html.Hidden("hHolderDocumentId") %>
            <%=Html.Hidden("hHoldersId")%>
            <%=Html.Hidden("hholdersReference")%>
            <%=Html.Hidden("usingDocFree",false)%>
            <%=Html.Hidden("auditValue", "")%>
            <%--<%=Html.Hidden("GoUrl",HttpUtility.UrlEncode(Url.RequestContext.HttpContext.Request.Url.ToString()))%>
            <%=Html.Hidden("currentFolder", /*Model.CfBrowser.SelectedFolder == null ? */Model.Item.Id/* : Model.CfBrowser.SelectedFolder.Id*/)%>--%>
            <%}%>
        </div>
        
        <div id="lognForm" title="Crear Carpeta" style="display: none">
		    <form id="form1">
                <table>
                <tr>
                    <td>
                        Tipo
                    </td>
                    <td>
                        <%=Html.DropDownList("folderType", new SelectList(Model.AllCaseFolderTypes,"Id", "Name.SingleString",
                                                      Model.Item.EntityType == null
                                                          ? Guid.Empty
                                                          : Model.Item.EntityType.Id)).ToString() %>
                    </td>
                </tr>
                <tr>
                    <td>
                        Nombre
                    </td>
                    <td>
                        <input type="text" id="txtName" name="txtName" class="ejinputtext" required />
                    </td>
                </tr>
            </table>
            <table>
                <tr>
                    <td align="center">
                        <br/>
                        <input type="button" id="downloadBtn" value="Crear carpeta" class="e-btn" />
					    <label class="error" for="btn" generated="false"></label>
                    </td>
                </tr>
            </table>
		</form>
    </div>

        

    </div>
    
    <% if (GlobalSettings.Current.HasUserComments){%>
        <div id="tabComments" class="tab-content hidden_tabcontent">
            <div id="share" <% if (GlobalSettings.Current.TwitterUser.IsNullOrEmpty()) { %>style="display: none" <% } %>></div>
        </div>
    <% } %>

    <% Html.RenderPartial("CaseFoldersViewActions", Model); %>

    <div id="dialog-confirm" title="<%=Html.Resource("Messages, ConfirmationRequired")%>"></div>
    <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
    <div id="PopupHolderSelection" title="Seleccione un documento esperado"></div>
    <div id="popupLabelOptionsDocument" title="sleccione"></div>
    <div id="PopupDocumentSelection" title="Seleccione un documento"></div>
    <div id="dialogviewer"></div>
    <div id="PopupMotiveAction" title="<%= Html.Resource("Core, MotiveAction") %>"></div>
    <div id="PopupCreateZip" title="<%= Html.Resource("Document, CreateZip") %>"></div>
        <div id="PopupExportToXml" title="<%= Html.Resource("Core, ExportXml") %>"></div>
</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>