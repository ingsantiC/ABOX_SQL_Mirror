<%@ Page Language="C#" MasterPageFile="~/Views/Shared/Site.Master" Inherits="System.Web.Mvc.ViewPage<CaseFolderBrowserViewModel>" %>

<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Core.Contents" %>

<asp:Content ID="browserHeader" ContentPlaceHolderID="MasterHead" runat="server">
    
    <%=Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "ListFunctions.js", "BrowserFolderLib.js", "PopupSelectFolderLib.js", "adapting.america.extensions.tab.js" }).Join().Compress().Render()%>
    
    <% if (!Model.Item.IsClosed)
       { %>
            <%=Html.Include().Scripts(new[] {"DragAndDropBrowser.js"}).Join().Compress().Render()%>
    <% } %>

    <script type="text/javascript">



        var areYouSureMoveContent = "<%=Html.Resource("Messages, AreYouSureMoveContent")%>";

        $(document).ready(function () {
            $("#ShowFormat").css("margin-top", "10px");
            $(".grid > tbody").attr("id", "fbody");
            $("#Filtroscampos1 > .grid > tbody").attr("id", "tbody");
            $("#fbody  label").css("display", "none");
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
            $("#PopupDocumentSelection").load('<%= Url.Action("Explore", "Browser", new {popupResult = "true", id = Model.Item.Parent.Id}) %>');
        }

        $(document).ready(function () {

            var timerViewPDF;
            var delayViewPDF = 2000;

            $('#dialogviewer').dialog({
                autoOpen: false
            });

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

            $(".Subcarpetasacciones>.Subcarpetasaccionesmultiples").prepend('<label id="countCheckFolder"  for="countCheckDocument">(0)</label> ');

            $(function () {
                $("#ajaxLoader").ajaxStart(function () {
                    $(this).show();
                });
                $("#ajaxLoader").ajaxStop(function () {
                    $(this).hide();
                });
                //resaltar los holders obligatorios
                $("#ListCaseFolderContent tbody tr").find('td:eq(11)').each(function () {

                    //obtenemos el valor de la celda
                    valor = $(this).html();

                    if (valor == "Sí") {
                        if ($(this).parent().attr("class") == "gridrow vacia") {
                            $(this).parent().attr('style', 'background-color:#F6CECE');
                        }
                    }
                });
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

            $("#moreMultipleActions>option[value*='Restore']").hide();


            //var maxFileSizeAbox = 'Model.MaxFileSize';
            /*if (maxFileSizeAbox > 0) {
                maxFileSizeAbox = maxFileSizeAbox / 1048576;
            } else {
                maxFileSizeAbox = 1000;
            }
    
            var extensionSupportedAbox = '=Model.SupportedExtensions';*/

            //var Dropzone = require("dropzone");
            //Dropzone.autoDiscover = false;

            //DragAndDrop Huecos de expedientes
            var ajaxText = $("#ajax-indicator > span").text();
            $("tr[dzone='dropzoneJs']").dropzone({
                url: "<%=Url.Action("QuickSaveDragAndDrop", "Documents", new {area = "Document"})%>",
                maxFiles: 1,
                dictDefaultMessage: "Seleccione/Arrastre el fichero",
                dictFileTooBig: "El tamaño máximo es: {{maxFilesize}}MiB.",
                dictInvalidFileType: "Tipo de archivo invalido2",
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
                        formData.append('Holder', 'true');
                        formData.append('caseFolderId', '<%=Model.Item.Id%>');
                        formData.append('caseFolderElementId', $(file.previewElement).parent().attr('holderId'));
                        formData.append('mode', 'Normal');
                        formData.append('FolderDefined', 'true');
                        formData.append('hFolderId', '<%=Model.Item.Id%>');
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
                dictInvalidFileType: "Tipo de archivo invalido3",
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
                        window.location = result.url;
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

            //ampliar imagen
            var timerViewPDF;
            var delayViewPDF = 1000;

            $('#dialogviewercover').dialog({
                autoOpen: false
            });

            $("img[alt='Portada']").hover(function (e) {
                timerViewPDF = setTimeout(function () {
                    var jQueryItem = $(e.target);
                    var src = jQueryItem.attr('src');

                    var titlea = $("#namecasefolder").val();

                    var d = $('#dialogviewercover').clone().appendTo('body');

                    d.dialog({
                        //modal: true,
                        title: titlea,
                        //width: 540,
                        //height: 550,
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

                                });

                        },
                        open: function () {
                            var object = "<img src=\"" + src + "\">";
                            d.html(object);
                        },
                        close: function (e, ui) {
                            $(this).dialog('destroy').remove();
                        }
                    });

                }, delayViewPDF);
            }, function () {
                // on mouse out, cancel the timer
                clearTimeout(timerViewPDF);
            });

        });

        function resetFilter() {
            window.location.href = '<%=Url.Action("ResetFilter","Browser",new{ itemId = Model.Item.Id, actionToReturn = "CaseFolderExplore"}) %>';
            return false;
        }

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

        function validateCheckListDocuments(link) {
            var checkedDocs = $("#ListCaseFolderContent table.grid .item_check:checkbox:visible:checked");
            var limit = <%=GlobalSettings.Current.CaseFolderVolumeSize > 0 ? (GlobalSettings.Current.CaseFolderVolumeSize/4) : 0%>;
            if (checkedDocs.length > 0 && checkedDocs.length > limit) {
                alert("<%=Html.Resource("Messages, MaximumNumberOfDocumentsToSendIs","{}")%>".replace("{}", limit));
                return true;
            }
            return false;
        }

        function TestToShowPopupExportCsv() {
            $("#PopupExportCsv").dialog({
                bgiframe: true,
                modal: true,
                open: loadPopupExportCsv(),
                autoOpen: false,
                height: 270,
                width: 480,
                position: "right",
                buttons: {
                    Aceptar: function () {
                        $("#formExportCsvByDate").submit();
                        $(this).dialog("close");
                    },
                    Cancelar: function () {
                        $(this).dialog('close');
                    }
                }
            });
        }

        function loadPopupExportCsv() {
            var url = AppConfig.baseUrl + "Document/Browser/ShowPopupExportCsv";
            $("#PopupExportCsv").load(url);
        }

        function openPopupExportCsv() {
            TestToShowPopupExportCsv();
            $("#PopupExportCsv").dialog("open");
        }



        function TestToShowPopupExportXml() {
            $("#PopupExportXml").dialog({
                bgiframe: true,
                modal: true,
                open: loadPopupExportXml(),
                autoOpen: false,
                height: 270,
                width: 480,
                position: "right",
                buttons: {
                    Aceptar: function () {
                        if ($(".Modified").is(":checked") || $(".Created").is(":checked")) {
                            $("#formExportXmlByDate").submit();
                            $(this).dialog("close");
                        }
                        else {
                            $(".field-validation-error").remove();
                            $("#Date").append("<span class= 'field-validation-error'> Debe seleccionar al menos una de las opciones </span>")
                            return false;
                        }
                    },
                    Cancelar: function () {
                        $(this).dialog('close');
                    }
                }

            });
        }

        function loadPopupExportXml() {
            var url = AppConfig.baseUrl + "Document/Browser/ShowPopupExportXml";
            $("#PopupExportXml").load(url);
        }

        function openPopupExportXml() {
            TestToShowPopupExportXml();
            $("#PopupExportXml").dialog("open");
        }
    </script>

</asp:Content>
<asp:Content ID="CaseFolderBrowserContent" ContentPlaceHolderID="ContentWrapper" runat="server">
    
     <%= Html.DrawPopupLabelOptions("popupLabelOptionsDocument",
            "(function(firstPosition,elementsAmount){ " +
                        "tagUtil.actionToExectute('" + Url.Action("MultipleLabeled", "CustomTags", new { area = "Network", Id = "", entity = "document"}) + "');" +
                    "$('#popupLabelOptionsDocument').dialog('close');"+
        "})",
         "function(){$('#popupLabelOptionsDocument').dialog('close');}", true, true)%>

    <%= Html.Hidden("browserHasCaseFolders",false)%>
    <%= Html.Hidden("namecasefolder",Model.Item.Name)%>
    <div id="Ccontenidocontenido2columnas">
        
        <% if (!Model.HideBrowser) {%>
        <div id="Cexplorador">
                      
            <h2><%=Html.Resource("Document, Browser") %></h2>            
            <%= Html.RenderFolderTree("browser", "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.Roots, c => ("<a href='" + Url.Action("Explore", "Browser", new { area = "Document", Id = c.Code }) + "'>" + c.Name + "</a>"), Model.SelectedPathFolders, Model.ExcludeFolders)%>        
        </div>
        <%} %>

        <div id="Ctextocontenido" folderid="<%=Model.Item.Id%>" dzone="dropzoneJsFoldersIcons" droppable="documentOnHolder" class="<%= Model.HideBrowser ? "explorador-expanded" : "explorador" %>">
            <%using (Html.BeginForm("Search", "Search", new { area = "Network" }, FormMethod.Get))
              {%>
            <div id="Busqueda">
                <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module = "Document", entity = "Document" });%>
            </div>
            <%}%>
            <div id="Ubicacion">
                <%= Html.SmartBrowser("smartBrowser", Model.Item, false)%>
            </div>
            <table style="width:100%;">
            <tr>
                <%if(DocumentExtensions.ExistImageCaseFolder(Model.Item.Id.ToString())){%>
                <td style="width: 8%">
                <div id="imagencasefolder"><img src="<%=Url.Action("LoadImageCaseFolder","CaseFolders",new {area="Document", caseFolderId=Model.Item.Id}) %>" class="whitradius" alt="Portada"/></div> 
                    <%}else{%>
                    <td style="width: 5px"><%
                        var hasEntityTypeFixedImage = DocumentExtensions.HasEntityTypeFixedImage(
                              Model.Item.EntityType,
                              CaseFolderType.LargeEmptyCaseFolderImage);
                          if (hasEntityTypeFixedImage)
                          {
                              var image = Html.ShowImageByEntity(
                                  (Model.Item.EntityType != null) ? Model.Item.EntityType.Id.ToString() : string.Empty,
                                  CaseFolderType.LargeEmptyCaseFolderImage, FileRepository.ImageTypeRepository,
                                  CaseFolderType.DefaultLargeEmptyFolderImageSource, string.Empty, string.Empty);%>
                        <%= image %>
                        <% }else{%>
                        <%= Html.Image("~/Content/Images/mycasefolders_logo.png") %>
                        <%}
                }%>
                <%--<%=Html.Image(Url.Content("~/Content/Images/emptycasefolder.png"))%>--%>
                <!--img src="/Content/Images/emptycasefolder.png"-->
            </td>
            <td>
             <h2>
                <%=Html.ActionLink(Model.Item.Name + " ["+Model.Item.Code+"]","Contents","CaseFolders",new{Id=Model.Item.Id},new{}) %>
                <% if (!Model.Item.IsClosed)
                   { %>
                <%=Html.ImageActionLink(Url.Content("~/Content/Images/folder_edit_big.png"),Html.Resource("Core, Edit").ToLower(), "Edit", "CaseFolders",Html.Resource("Core, Edit").ToLower(), new { Id = Model.Item.Id })%>
                <%} %>
                <%=Html.ImageActionLink(Url.Content("~/Content/Images/folder_info_big.png"), Html.Resource("Document, CaseFolderInfo"), "Show", "CaseFolders", new { Id = Model.Item.Id })%>
                <%if (Model.Item.IsClosed)
                  { %>
                <%=Html.Image(Url.Content(string.Format("~/Content/Images/closed{0}.png", (Model.Item.IsRecord) ? "Certified" : "")), Html.Resource("Document, closed"))%>
                <%} %>
                <%if (Model.Item.IsArchived)
                  { %>
                <%=Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"))%>
                <%} %>
                <%if (Model.Item.IsCompleted)
                  { %>
                <%=Html.Image(Url.Content("~/Content/Images/casefolder_completed.png"), Html.Resource("Document, completed"))%>
                <%} %>
            </h2>
            </td>
            <td>
            <% if (DocumentSettings.Current.HasDocumentWorkflow && !string.IsNullOrEmpty(Model.Item.WorkflowState))
               { %>
                                   
                    <strong>
                        <%= Html.Resource("Workflow, " + Model.Item.WorkflowState).SanitizeWorkflow() %>
                    </strong>
                    (<%= Html.ParseDate(Model.Item.WorkflowStateDate.ToLocalTime())%>)        
             <% } %>
            </td>
            </tr>
            </table>
            <%using (Html.BeginForm("CaseFolderExplore", "Browser", new { Id = Model.Item.Id }, FormMethod.Get))
             {%>
                <div id="Filtros">
                    <%
                        Html.RenderPartial("CaseFolderFilter", Model.Filter);%>
                </div>
            <%}%>
            
            <%using (Html.BeginForm("MultipleDelete", "Documents", FormMethod.Post, new { id = "form" }))
              { %>
            <%=Html.Hidden("currentFolder",Model.Item.Id) %>
            <%=Html.Hidden("destinationFolder", Model.Item.Id)%>
            <%=Html.Hidden("currentEnvironmentFolder", Model.Item.Parent.Id)%>
            <%=Html.Hidden("hHolderDocumentId") %>
             <%=Html.Hidden("hHoldersId")%>
              <%=Html.Hidden("hholdersReference")%>
             <%=Html.Hidden("usingDocFree",false)%>
            
            <div id="Subcarpetas">
                <%if(Model.ShowSubFoldersList){%><h3><%=Html.Resource("Document, Subfolders") %></h3> <%} %>
               <div class="Subcarpetasacciones">
                    <%if(Model.ShowSubFoldersList){%>
                    <%=Html.DrawMultipleActions(Url, Model.SubfolderButtonActions, Model.SubfolderDropDownActions, 1,
                                           "Subcarpetasaccionesmultiples", "Subcarpetas")%>
                    <%} %>
                    <div class="Subcarpetasaccionesindependientes">

                    <%  //Ocultar botones de ALTA EXPEDIENTE/ ALTA DOCUMENTO/ ALTA CARPETA cuando los metadatos de la carpeta padre NO permiten ninguna creación #4387
                        var notPermitNewFolder = ViewData["NotPermitNewFolder"] != null && ViewData["NotPermitNewFolder"].Equals(true);
                        var notPermitNewCaseFolder = ViewData["NotPermitNewCaseFolder"] != null && ViewData["NotPermitNewCaseFolder"].Equals(true);
                        var notPermitNewDocument = ViewData["NotPermitNewDocument"] != null && ViewData["NotPermitNewDocument"].Equals(true);
                        if (!Model.Item.IsClosed && Model.CanNewFolder && !notPermitNewFolder)
                        { %>
                    <%=Html.Button("newFolder",
                        Html.Resource("Core, NewF") + " " + Html.Resource("Document, folder").ToLower(),
                        HtmlButtonType.Button,
                        string.Format("location.href=\"{0}\"",
                                    Url.Action("New", "Folders", new { parentId = Model.Item.Id })))%>
            
                    <%} %>

                    <% if (!Model.Item.IsClosed)
                    {%>
                    <% if (DocumentSettings.Current.HasCaseFolders && Model.CanNewCaseFolder && !notPermitNewCaseFolder)
                                   {%>
                        <%if (Model.ParentFolderCurrentRelatedCaseFolderType != null)
                            { %>
                                <%=Html.Button("newCaseFolder", Html.Resource("Core, New") + " " + Html.Resource("Document, CaseFolder").ToLower(), HtmlButtonType.Button, string.Format("location.href=\"{0}\"", Url.Action("QuickNew", "CaseFolders", new { hFolderId = Model.Item.Id , hCaseFolderTypeId = Model.ParentFolderCurrentRelatedCaseFolderType.Id.ToString() , IsCaseFolderTypeFixed = Model.IsParentFolderCurrentRelatedCasefolderTypeFixed})))%>
                            <%}else{ %>
                                <%=Html.Button("newCaseFolder", Html.Resource("Core, New") + " " + Html.Resource("Document, CaseFolder").ToLower(), HtmlButtonType.Button, string.Format("location.href=\"{0}\"", Url.Action("QuickNew", "CaseFolders", new { hFolderId = Model.Item.Id })))%>
                            <%} %>
                                <% } %>    
                            <%} %>

                        <% if (notPermitNewCaseFolder || notPermitNewFolder) { %>
                            <%=Html.HelpTooltip(HttpUtility.HtmlEncode(Html.Resource("Core,NotPermitNewContentsBySpecialMetadata")), 0, false,"helpFieldHelp1",Html.Resource("Core,NotPermitNewContentsBySpecialMetadata"))%>
                            <%} %>
                    </div>
                   
                </div>
                 <%if(Model.ShowSubFoldersList){%>
                <div class="topPagination" style="float:right; padding-right: 33px;">
                    <%=Html.SimplePager(Model.SubFoldersPaged,Html.Resource("Document , Folders"))%>
                </div>
                <% Html.RenderPartial("Document", "SubFolderList", Model); %>
                <%=Html.ExtendedPager(Model.Item.Folders.AsPagination(Model.SubFoldersListInfo.Page, Model.SubFoldersListInfo.PageSize), Html.Resource("Document, Folders"),false, Model.Filter.IsActive, "folder")%>
            <%} %>
            </div>
            
            <h3>
                <%= Html.Resource("Document, CaseFolderElements") %>
                 <%=Html.CaseFolderInformation(Model.Item) %>
            </h3>
            <div id="ListCaseFolderContent">
                    <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.GridItems.Count(), "Caccionesmultiples", "ListCaseFolderContent")%>
                    <div class="Caccionesindependientes">
                      <%if (!Model.Item.IsClosed && Model.CanNewDocument)
                          {
                              if (!notPermitNewDocument)
                              {%>
                            <%if (Model.ParentFolderCurrentRelatedDocumentType != null)
                               { %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = Model.Item.Id, hDocumentTypeId = Model.ParentFolderCurrentRelatedDocumentType.Id.ToString(), isDocumentTypeFixed = Model.IsParentFolderCurrentRelatedDocumentTypeFixed })))%>
                            <%}
                               else
                               { %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = Model.Item.Id })))%>
                            <%}
                               }else{ %>
                                    <%=Html.HelpTooltip(HttpUtility.HtmlEncode(Html.Resource("Core,NotPermitNewContentsBySpecialMetadata")), 0, false,"helpFieldHelp3",Html.Resource("Core,NotPermitNewContentsBySpecialMetadata"))%>
                            <%} %>
                            <%=Html.GetMoveFromAndCopyFromLink(Model.Item, Model.CanNewDocument, Model.CanEditContent, Model.CanCopyDocument, true)%>
                        <%} %>
                        <% if (Model.Item.Documents.Any() || Model.Item.CaseFolderHolders.Any())
                           {%>
                        <%=Html.Button("ViewAndEditListDocuments", Html.Resource("Document, ViewAndEditListDocuments"), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("ViewAndEditListDocuments", "CaseFolders", new { Id = Model.Item.Id })))%>
                    <% } %>
                    </div>
                
              <%if (DocumentSettings.Current.ShowDocumentFormatInCasefolderContentsView == true ) {%> 
                <div> 
                    <% var ListOptions=CustomFieldExtensions.ShowFormat(); %>
                                    <%=Html.DropDownList("ShowFormat", ListOptions,new { @class="form-control"})%> 
                </div>
                   <%}%>                       
                              
                
               
                <%=Html.ExtendedPager(Model.GridItems.AsPagination(Model.DocumentsListInfo.Page, Model.DocumentsListInfo.PageSize), Html.Resource("Document, Documents"), true, false, "document")%>
                <%
                    Html.Grid(Model.GridItems.AsPagination(Model.DocumentsListInfo.Page, Model.DocumentsListInfo.PageSize)).Columns(column =>
                                                                        {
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
                                                                            
                                                                            // holder options
                                                                            column.For(
                                                                                p => Html.DrawHolderOrOptions(p, Model.Item, Model.CanEditContent, Model.CanNewDocument, Model.CanCopyDocument, true)
                                                                                ).Named(Html.OrderbyLink<Document>(Html.Resource("Core, Document"), x => x.Title.ToString())).Encode(false)
                                                                                .HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col"));
                                                                            
                                                                            // code
                                                                            column.For(p =>
                                                                                       p.isExpectedDocument
                                                                                           ? p.Holder.IsFilled
                                                                                                   ? "<span id='code' class='notdraggablezone'>" + p.Document.Code + "</span>"
                                                                                                   : string.Empty
                                                                                           : "<span class='notdraggablezone'>" + p.Document.Code + "</span>"
                                                                                ).Named(Html.Resource("Core, Code"))
                                                                                .HeaderAttributes(new Hash(scope => "col"))
                                                                                .Encode(false);

                                                                            // Muestra icono si se trata de una referencia al documento
                                                                            column.For(p => Html.Image(Url.Content("~/Content/Images/document_reference.png"), "Este documento es una referencia al documento original, que se encuentra en otra ubicación" )).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(p => p.Holder != null && p.Holder.IsReference && p.Holder.IsFilled).Encode(false);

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
                                                                                            ? new MvcHtmlString(string.Format("{0} {1} {2}", Html.ShowImage(p.Document.EntityType.Image, FileRepository.ImageTypeRepository, string.Format("{1} [{0}]",p.Document.EntityType.Code , p.Document.EntityType.Name.SingleString), new Guid(DocumentType.DefaultDocTypeImageId)).ToHtmlString(), p.Document.EntityType.Name.SingleString, p.Document.EntityType.IsLocked ? Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked")).ToString() : string.Empty))
                                                                                            : new MvcHtmlString(string.Format("{0} {1} {2}", Html.ShowImage(p.Holder.CaseFolderElement.DocumentType.Image, FileRepository.ImageTypeRepository, string.Format("{1} [{0}]", p.Holder.CaseFolderElement.DocumentType.Code , p.Holder.CaseFolderElement.DocumentType.Name.SingleString), new Guid(DocumentType.DefaultDocTypeImageId)).ToHtmlString(), p.Holder.CaseFolderElement.DocumentType.Name.ToString(), p.Holder.CaseFolderElement.DocumentType.IsLocked ? Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked")).ToString() : string.Empty))
                                                                                          : new MvcHtmlString(string.Format("{0} {1} {2}", Html.ShowImage(p.Document.EntityType.Image, FileRepository.ImageTypeRepository, string.Format("{1} [{0}]", p.Document.EntityType.Code, p.Document.EntityType.Name.SingleString), new Guid(DocumentType.DefaultDocTypeImageId)).ToHtmlString(), p.Document.EntityType.Name.ToString(), p.Document.EntityType.IsLocked ? Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked")).ToString() : string.Empty))
                                                                                ).Named(Html.OrderbyLink<Document>(Html.Resource("Core, Type"), x => x.EntityType.ToString()))
                                                                                .HeaderAttributes(new Hash(scope => "col"))
                                                                                .Encode(false);

                                                                            // mandatory
                                                                            column.For(p =>
                                                                                       p.isExpectedDocument
                                                                                           ?
                                                                                               p.Holder.CaseFolderElement.Mandatory
                                                                                                   ? Html.Resource("Core, Yes")
                                                                                                   : Html.Resource("Core,No")
                                                                                           : "").Named(Html.Resource("Core, Compulsory"))
                                                                                .HeaderAttributes(new Hash(scope => "col"))
                                                                                .Encode(false);

                                                                            // workflowState
                                                                            column.For(p =>
                                                                                       p.isExpectedDocument
                                                                                           ?
                                                                                               p.Holder.IsFilled
                                                                                                   ? Html.Resource("Workflow, " + p.Document.WorkflowState).SanitizeWorkflow()
                                                                                                   : ""
                                                                                           :
                                                                                              Html.Resource("Workflow, " + p.Document.WorkflowState).SanitizeWorkflow()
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
                                                                                        ?
                                                                                            p.Holder.IsFilled
                                                                                                ? Html.ParseDate(p.Document.DateCreated.ToLocalTime())
                                                                                                : ""
                                                                                        :
                                                                                            Html.ParseDate(p.Document.DateCreated.ToLocalTime())
                                                                              ).Named(Html.Resource("Core, DateCreated"))
                                                                              .HeaderAttributes(new Hash(scope => "col"))
                                                                              .Encode(false);

                                                                            // OfficialDate
                                                                            if(GlobalSettings.Current.ShowOfficialDate && DocumentSettings.Current.OrderOfficialDate)
                                                                            {
                                                                                column.For(p =>
                                                                                    p.isExpectedDocument ? p.Holder.IsFilled ? string.IsNullOrEmpty(((StaticContent)p.Document).OfficialDate.ToString()) ? "" : DateTime.Parse(((StaticContent)p.Document).OfficialDate.ToString()).ToLocalTime().ToString()
                                                                                            : ""
                                                                                        : string.IsNullOrEmpty(((StaticContent)p.Document).OfficialDate.ToString()) ? "" : DateTime.Parse(((StaticContent)p.Document).OfficialDate.ToString()).ToLocalTime().ToString()
                                                                                    ).Named(Html.Resource("Document, OfficialDateDocument"))
                                                                                    .HeaderAttributes(new Hash(scope => "col"))
                                                                                    .Encode(false);
                                                                            }

                                                                            
                            //Formato del documento
                               column.For(p=> Model.GetFormat(Html, Url, p.Document)).Encode(false);
                                                                        })
                        .RenderUsing(new ExpectedDocumentGridRenderer())
                        .Attributes(@id => "Doc-grid")
                        .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFound", Html.Resource("Core, Document").ToLower())))
                        .Render();
              
                %>
                    <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.GridItems.Count(), "Caccionesmultiples", "ListCaseFolderContent")%>
                
                    <div class="Caccionesindependientes">
                     <%if (!Model.Item.IsClosed && Model.CanNewDocument && !notPermitNewDocument)
                          { %>
                            <%if (Model.ParentFolderCurrentRelatedDocumentType != null)
                            { %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = Model.Item.Id, hDocumentTypeId =  Model.ParentFolderCurrentRelatedDocumentType.Id.ToString(), isDocumentTypeFixed=Model.IsParentFolderCurrentRelatedDocumentTypeFixed })))%>
                            <%}else{ %>
                                <%=Html.Button("newDocument", Html.Resource("Core, New") + " " + Html.Resource("Document, document").ToLower(), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("QuickNew", "Documents", new { hFolderId = Model.Item.Id })))%>
                            <%} %>
                            <%=Html.GetMoveFromAndCopyFromLink(Model.Item, Model.CanNewDocument, Model.CanEditContent, Model.CanCopyDocument, true)%>
                        <%} %>
                         <% if (Model.Item.Documents.Any())
                        { %>
                        <%=Html.Button("ViewAndEditListDocuments", Html.Resource("Document, ViewAndEditListDocuments"), HtmlButtonType.Button, string.Format("location.href='{0}'", Url.Action("ViewAndEditListDocuments", "CaseFolders", new { Id = Model.Item.Id })))%>
                    <% } %>
                    </div>
                    <%=Html.ExtendedPager(Model.GridItems.AsPagination(Model.DocumentsListInfo.Page, Model.DocumentsListInfo.PageSize), Html.Resource("Document, Documents"), false, false, "document")%>
                
                 </div>
                </div>
                
            </div>
            <%} %>

    <%= Html.AntiForgeryToken() %>
    <div id="dialog-confirm" title="<%=Html.Resource("Messages, ConfirmationRequired")%>"></div>
    <div id="popupLabelOptionsDocument" title="sleccione"></div>
    <div id="PopupFolderSelection" title="Seleccione una carpeta"></div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta"></div>
    <div id="PopupDocumentSelection" title="Seleccione un documento"></div>
    <div id="PopupHolderSelection" title="Seleccione un documento esperado"></div>
    <div id="dialogviewer"></div>
    <div id="dialogviewercover"></div>
    <div id="PopupExportCsv" title="Reporte en CSV"></div>
    <div id="PopupExportXml" title="Reporte en Xml"></div>
    <div id="PopupValidateToDeleteMultiple"></div>
</asp:Content>
