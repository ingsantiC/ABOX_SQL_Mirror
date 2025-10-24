 <%@ Import Namespace="System.ServiceModel.Web" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentFormViewModel>" %>

<%@ Import Namespace="Adapting.Common.Util" %>
<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
    <%= Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js", "SwfUploadFunctions.js", "FormMetadataEvents.js" }).Join().Compress().Render()%>
    <script type="text/javascript">
        var blockF5 = false;

        //Funcion que evita que el F5 recarge el proceso evitando que se creen registros duplicados
        document.onkeydown = function (e) {
            tecla = (document.all) ? e.keyCode : e.which;
            if (blockF5) {
                if (tecla === 116) {
                    alert("Opcion Deshabilitado mientras exista un proceso en ejecucion");
                    return false;
                }
            }

        }
       
        function ReloadPage() {
            $("#form").attr("method", "post");
            var folderfromUrl = $("#folderInURL").val();
            
            if (folderfromUrl!='True') {
                $("#hFolderId").val("");
            }
            
            $("#form").attr("action","<%= Url.Action("QuickNew", "Documents", new {area="Document", reload=true}) %>");
        }
        
        function getParameterByName(name, url) {
            name = name.replace(/[\[]/, "\\[").replace(/[\]]/, "\\]");
            var regex = new RegExp("[\\?&]" + name + "=([^&#]*)"),
                results = regex.exec(url ? url : window.location.href);
            return results == null ? "" : decodeURI(results[1]).replace(/\+/g, " ");
        }

        function SubmitMultiple(quantity, countToCreate, data, complete,codeFolder) {
            var URLdomain = window.location.host;
            var urlprotocol = location.protocol;
            var base = AppConfig.baseUrl;
            var urlbase = urlprotocol + "//" + URLdomain + base
            if (!complete) {
               

                $('#quantityToCreate').val(quantity)
                $('#countToCreate').val(countToCreate)
                //actualiza valores del form
                var formData = new FormData(data[0]);
                $.ajax({
                    url: urlbase + '/Document/Documents/QuickSaveMultiple',
                    dataType: 'json',
                    type: 'POST',
                    data: formData,
                    timeout: 300000,
                    success: function (value) {
                        $("#multipleResultMessages").append(value.mensaje);
                        SubmitMultiple(value.total, value.initial, data, value.final, value.folder)

                    },
                    error: function (x, t, m) {
                        $("#multipleResultMessages").append("<p>" + (new Date()).toLocaleString() + " - " + m + " </p>");

                    },
                    cache: false,
                    contentType: false,
                    processData: false
                })
            } else {
                if (codeFolder != "error")
                {
                    $("#multipleResultMessages").append("Tarea finalizada <a target='_blank' href=" + urlbase + "/Document/Browser/Explore/" + codeFolder+">Pulse aquí<a> para ir a la bandeja donde se crearon los documentos");
                }
              
            }
        }

        function CheckMetadatasNotEmpty(Url, elem, messageType, messageText, go) {
            var valid = true;
            
            $("tr[id^='trField'] > td[id^='tdfield'] > input[id^='field']").each(function (i, input) {
                if ($(input).val().trim() == "") {
                    $(input).css("background-color", "#F9D1D1");
                    valid = false;
                    //alert($(input).val());
                } else {
                    $(input).css("background-color", "#FFFFFF");
                }
            });
            if (go) {
                $("#hSaveAndContinue").val("true");
            }
            if ($("#class").val() == "") {
                $(".field-validation-error").remove(); 
                var errorclass = $("#class").parent();
                
                errorclass.append("<span class= 'field-validation-error'> El campo es obligatorio</span>")
                valid = false;
            }

            if (valid) {
                $('#submitButton').attr('disabled', true);
                $("#saveCloseAndGoButton").attr("disabled", true);
                return SubmitFormWithSwfUpload(Url, elem, messageType, messageText);
            } else {
                alert("Todos los campos son obligatorios");
                return false;
            }
        };

        $(document).ready(function () {
                $('.OnSubmit').on('submit', function (e) {
                    blockF5 = true;
                });
               <% if (ConfigurationManager.AppSettings["HideSaveButton"] != null && ConfigurationManager.AppSettings["HideSaveButton"].ToLower() == "true")
               {%>
                    $("[name='saveCloseButton']").hide();
                    $('#saveCloseButton').hide();

             <%}%>
        
         
            $("#saveCloseMultiple").click(function (event) {
                var valid = true;

                $("tr[id^='trField'] > td[id^='tdfield'] > input[id^='field']").each(function (i, input) {
                    if ($(input).val().trim() == "") {
                        $(input).css("background-color", "#F9D1D1");
                        valid = false;
                        //alert($(input).val());
                    } else {
                        $(input).css("background-color", "#FFFFFF");
                    }
                });
               
                    $("#hSaveAndContinue").val("true");
               if ($("#class").val() == "") {
                    $(".field-validation-error").remove();
                    var errorclass = $("#class").parent();

                    errorclass.append("<span class= 'field-validation-error'> El campo es obligatorio</span>")
                    valid = false;
                }

                if (valid) {
                    $("form#form").submit();
                } else {
                    alert("Todos los campos son obligatorios");
                    event.preventDefault();
                    return false;
                }
            })
           
            $("form#form").submit(function () {   
                if ($('#countToCreate').val() > 0) {
                    SubmitMultiple($('#quantityToCreate').val(), $('#countToCreate').val(), $(this), false);
                    return false;
                }
              
               
            });

            //Fin
            //Colocar Classe por defecto en el Select
            var Classvalue = "<%=Model.Item.EntityType.Class != null && Model.Item.EntityType.Class.Id != Guid.Empty ? Model.Item.EntityType.Class.Id.ToString() : Guid.Empty.ToString() %>";
            $("#class option[value='" + Classvalue + "']").attr("selected", true);


            $("head title").html('<%=Model.Item.EntityType.Name.SingleString%> - <%=Html.Resource("Document, QuickNew")%>')
           
            //Esto se hace porque al retroceder algunas variables guardan su estado anterior
            if ($('#quickNew').val() == 'true' || $('#quickNew').val() == 'True') {
                $('#hDocumentTypeId').val($('#OldDocumentTypeId').val());
            }
            if ($('#GoUrl').val() == "") {
                $("#GoUrl").val(getParameterByName("GoUrl"));
            }
            //Resaltar Editar del tipo documental
            var enlace = document.getElementById('hDocumentTypeId-link');
            if(enlace != null) enlace.style.fontWeight = "bold";


            switch('<%=Model.Item.Mode%>')
            {
            case 'In':                                              
                $('#Cencabezadocontenido h1').append('    <img alt="Entrada" src="' + '<%=Url.Content("~/Content/Images/ico_cunyo_in.png")%>' + '" title="Entrada">');  
                break;

            case 'Out':              
                $('#Cencabezadocontenido h1').append('    <img alt="Salida" src="' + '<%=Url.Content("~/Content/Images/ico_cunyo_out.png")%>' + '" title="Salida">');
                break;             
            }

        
            //Autocompletar del combo de tipos documentales
            AutocompleteDocumentType();

            $("#hDocumentTypeIdT").click(function() {
                $("#hDocumentTypeIdT").val("");
                $("#hDocumentTypeId").val("");
            });
            document.getElementById("SecundaryAnnexes").style.display = 'none';
            $(".Description").hide();

            $('#alternar-respuesta-ej5').toggle(
                // Primer click
                function (e) {
                    $('#SecundaryAnnexes').show();
                    $(this).text('<%= Html.Resource("Core, HideField") %>');
                    e.preventDefault();
                }, // Separamos las dos funciones con una coma

                // Segundo click
                function (e) {
                    $('#SecundaryAnnexes').hide();
                    $(this).text('<%= Html.Resource("Core, AddEntity", Html.Resource("Document, AnnexesSecondary")) %>');
                    e.preventDefault();
                }                
            );
            $('#alternar-descripcion-ej5').toggle(
                // Primer click
                function (e) {
                    $('.Description').show();
                    $(this).text('<%= Html.Resource("Core, HideField") %>');
                    e.preventDefault();
                }, // Separamos las dos funciones con una coma

                // Segundo click
                function (e) {
                    $('.Description').hide();
                    $(this).text('<%= Html.Resource("Core, AddEntity", Html.Resource("Core, Description")) %>');
                    e.preventDefault();
                }
            );

            //ocutal campo Titulo si viene en la URL
            var previousTitle = getParameterByName("title", document.referrer);
            if(previousTitle && $("div.error")[0]){window.history.replaceState({},"realURL",document.referrer)}
            var hiddenTitle = getParameterByName("title").toLowerCase();
            if (hiddenTitle == "none" || hiddenTitle == "false"){
                $("#title").attr("hidden", "false");
            }
            $("#class").change(function () {

                if (true) {
                    document.getElementById("pop").innerHTML = '<a href="#" id="docCode" onclick="CalculeCode()">Pendiente por asignar... </a> \n <input id="code" name="code" type="hidden" value="' + "<%=Model.Item.Code%>" + '">';
                }
                else {

                    var FolderCode ="<%= (Model.Item.Folder.Code) %>"
                    var EntityTypeCode = "<%= (Model.Item.EntityType.Code) %>"
                    var ClassCode = $("#class").val();
                    var URLD = window.location.host;
                    var urlP = location.protocol;

                    $.ajax({
                        type: "post",
                        url: urlP + "//" + URLD + "/Document/Documents/GetCode",
                        dataType: "json",
                        data: {
                            folderCode: FolderCode,
                            entityTypeCode: EntityTypeCode,
                            classCode: ClassCode
                        },
                        success: function (response) {

                            $("#docCode").html(response)
                            $("#code").val(response)


                        }


                    });

                }
                 
            });
        });

        function CalculeCode() {
            $.ajax({
                type: "post",
                url: AppConfig.baseUrl + "Document/Documents/GetCode",
                dataType: "json",
                data: { folderCode: "<%= (Model.Item.Folder.Code) %>", entityTypeCode: "<%= (Model.Item.EntityType.Code) %>", classCode: $("#class").val() },
                success: function (result) {
                    document.getElementById("docCode").remove();
                    const a = document.createElement('a');
                    a.setAttribute("id", "docCode");
                    a.textContent = result;
                    document.getElementById("pop").appendChild(a);
                },
                error: function (ee) {
                    console.log(ee);
                }
            })
        }

    </script>


    <style>
        #localizationtabs-description{
            width: calc(85% - 12px - .2em*2);
            margin-left: 5px;
        }
    </style>

</asp:Content>
<asp:Content ID="ContentEditDocument" ContentPlaceHolderID="MainContent" runat="server">
    <%
    using (Html.BeginForm((Model.MultipleCreate ? "QuickSaveMultiple" : "QuickSave"), "Documents", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data", Class ="OnSubmit"}))
    {
    %>
    <%= Html.Hidden("quickNew", true) %>
    <%= Html.Hidden("hSaveAndContinue", false) %>
    <%= Html.Hidden("hasNotLinkedDocumentTypes", true)%>
    <%=Html.Hidden("uploading")%>
    <%=Html.Hidden("submited") %>
    <!--%=Html.Hidden("holder",Model.Holder) %-->
    <!--%= Html.Hidden("Holder", string.IsNullOrEmpty(Model.Holder) ? Model.Holder.Id.ToString() : "") %-->
    <%= Html.Hidden("Holder", Model.Holder) %>
    <%= Html.Hidden("caseFolderId", Model.CaseFolderId) %>
    <%= Html.Hidden("caseFolderElementId", Model.CaseFolderElementId) %>
    <%= Html.Hidden("GoUrl", Model.GoUrl) %>
    <%= Html.Hidden("multipleCreate", Model.MultipleCreate) %>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table id="uploadFileTable">
            <tbody>
                <%if(Model.Item.EntityType.Class != null && Model.Item.EntityType.Class.Id != Guid.Empty) {%>
                 <%=Html.Hidden("mode", Model.Item.EntityType.Class.Mode)%>
                    <%}else{%>
                    <%= Html.Hidden("mode", Model.Item.Mode)%>
                    <%}%>
                
                <%= Html.Hidden("hFolderId", string.Empty) %>
                <%= Html.Hidden("FolderDefined", Model.IsFolderDefined)%>
                <%= Html.Hidden("folderInURL", Model.FolderInUrl) %>
                <%if (Model.Item.Mode != DocumentRegistryMode.Normal)
    {%>
                <tr>
                    <%if(Model.Item.EntityType.Class ==null || Model.Item.EntityType.Class.Id == Guid.Empty) {%>  
                    <td class="tcolumna1" style="width: 100px;" >
                        <%=Html.Resource("Document, Mode")%>
                    </td>
                    <td class="tcolumna2" >
                    <%= Html.Resource(string.Format("Document, {0}", Model.Item.Mode))%>
                    <%}%>
                      <%--<%= Html.Resource(string.Format("Document, {0}", Model.Item.Mode))%>--%>
                    </td>
                </tr>
                <%} %>
                <tr>
                    <td class="tcolumna1" style="width: 100px;">
                        <%= Html.Resource("Document, DocumentType")%>
                    </td>
                    <td class="tcolumna2">
                        <%if (Model.Item.EntityType != null && Model.Item.EntityType.Name != null && (Model.IsDocumentTypeFixed || !Model.Item.EntityType.Children.Any()))
    {%>
                            <%=Model.Item.EntityType.Name.SingleString%>
                        <%=Html.ShowImage(Model.Item.EntityType.Image, Adapting.Core.Contents.FileRepository.ImageTypeRepository, Model.Item.EntityType.Name.SingleString, new Guid(DocumentType.DefaultDocTypeImageId)) %>   
                        <% if (Model.Item.EntityType.IsLocked)
    { %>
                        <%= Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked"))%>
                        <% } %>
                            <%=Html.Hidden("hDocumentTypeId", Model.Item.EntityType.Id)%>
                            <%=Html.Hidden("OldDocumentTypeId", Model.Item.EntityType.Id)%>
                        <%} else {%>
                        <% if (DocumentSettings.Current.ChooseDocumentTypeByTree)
    { %>   
                        <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "DocumentTypes", new { id = Model.Item.EntityType.Id, newMode = Model.IsNew(), hasNotLinkedDocumentTypes = true, modeType = Model.Item.Mode }), Html.Resource("Core, SelectType"), Model.Item.EntityType, "720", "500") %>
                        <%=Html.Image("~/Content/Images/help.png", Html.Resource("Document, EditDocumentType")) %> 
                        <%=Html.ShowImage(Model.Item.EntityType.Image, Adapting.Core.Contents.FileRepository.ImageTypeRepository, Model.Item.EntityType.Name.SingleString, new Guid(DocumentType.DefaultDocTypeImageId)) %>   
                        <% if (Model.Item.EntityType.IsLocked)
    { %>
                        <%= Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, locked"))%>
                        <% } %>
                        <% }
    else
    { %>
                            <%= Html.TextBox("hDocumentTypeIdT", Model.Item.EntityType.Code + " - " + Model.Item.EntityType.Name.SingleString, new { size = "40%" }) %> 
                        <%=Html.HelpTooltip("DocumenttypeAutocomplete") %>
                        <%=Html.Hidden("hDocumentTypeId", Model.Item.EntityType.Id)%>
                        <% } %>    
                        <%=Html.Hidden("OldDocumentTypeId", Model.Item.EntityType.Id)%>
                        <%}%>
                        
                        
                        <%=Html.Hidden("copyDocumentTypeId", Model.Item.EntityType.Id)%>

                        <%=Html.ValidationMessage("hDocumentTypeId")%>
                        <%=Html.Hidden("entityTypeName", Model.Item.EntityType.Name.ToString())%>
                    </td>
                </tr>
                <tr>
                     <%if(Model.Item.EntityType.Class !=null && Model.Item.EntityType.Class.Id != Guid.Empty) {%>
                    <td class="tcolumna1">
                        <%=Html.Resource("Core, Class")%></td>
                    <td class="tcolumna2">
                         
                            <% var list = Model.GetClassByMode(Model.Item.EntityType.Class.Mode.ToString(),Html);
                                if (list.Count != 1)
                                {            %>
                            <%=Html.DropDownList("class", list, "Seleccionar Clase-Modo") %>
                            <%}else { %>
                              <%=Html.Label(list.FirstOrDefault().Text) %>
                                <%= Html.Hidden("class",list.FirstOrDefault().Value) %>
                             <%}%>
                        <%}%>
                         <%=Html.ValidationMessage("class")%>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Core, Code")%>
                    </td>
                    <td class="tcolumna2" id="pop">
                        <% if (Model.IsNew() && Model.IsCodeEditable)
                       { %>
                        <%= Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "Documents", new { oldCode = Model.Item.Code ?? "" }), new { maxlength = 50 })%>
                        <%= Html.Hidden("generatedCode", Model.Item.Code) %>
                       <%}else{ %>
                        <a  href="#" id='docCode' onclick ="CalculeCode()"><%= Model.Item.Code %></a>
                        <%= Html.Hidden("code", Model.Item.Code) %>
                    <%} %>
                    </td>
                </tr>
                
                <tr id="title">
                    <td class="tcolumna1">
                        <%= Html.Label(Model.Item, "Title", Html.Resource("Document, Title"))%>
                    </td>
                    <td class="tcolumna2">
                        <%  var hiddenTitle = Request.QueryString["title"];
                            var valueTitle = "";
                            if (!string.IsNullOrEmpty(hiddenTitle) && (hiddenTitle.ToLower() == "none" || hiddenTitle.ToLower() == "false" || hiddenTitle.ToLower() == "true"))
                            {
                                valueTitle = Model.Item.EntityType.Name.SingleString;
                            }
                            else
                            {
                                valueTitle = Model.Item.Title.SingleString;
                            }
                        %>
                        <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "title", value = new CultureString(Thread.CurrentThread.CurrentCulture.Name, valueTitle), cultures = Model.Cultures, hideOtherCultures = true }); %>
                        <br />
                        <%=Html.ValidationMessage("Title")%>
                    </td>
                </tr>
                
                <tr id="versionTr" style="<%=Html.ShowVersionRow(Model)%>">
                    <td class="tcolumna1">
                        <%=Html.Resource("Document, Version")%>
                        <%=Html.HelpTooltip("WrongVersion", 0) %>
                    </td>
                    <td class="tcolumna2">
                        <%=Html.TextBox("versionTextBox", Html.GetVersion(Model))%>
                    </td>
                </tr>

                <!-- prueba RLJ de meter descripción en QuickNew -->
                <tr>
                    <td colspan="1" class="tcolumna1">
                        <strong><a href="#" id="alternar-descripcion-ej5"><%= Html.Resource("Core, AddEntity", Html.Resource("Core, Description"))%></a></strong>
                    </td>
                </tr>
                <tr class="Description">
                    <td colspan="1" class="tcolumna1">
                        <strong><%= Html.Resource("Core, Description")%></strong><br />
                        <%= Html.HelpTooltip(Html.Resource("Core,DescriptionHelp"), 50, false,"helpFieldHelp",Html.Resource("Core,DescriptionHelp"))%>
                    </td>
                    <td class="Description" colspan="2" class="tcolumna2">
                        <%= Html.LocalizedContent("description", Model.Item.Description, Model.Cultures)%>                       
                        <%= Html.ValidationMessage("description")%>
                    </td>
                </tr> 
                
                <% if (!Model.MultipleCreate)
                   { %>

                    <tr>
                        <td class="tcolumna1">
                            <%= Html.Resource("Document, MainAnnex") %>
                            <%=Html.HelpTooltip("UploadFile", 0,true,"help1",Html.Resource("Helps, UploadFileHelp",Html.Resource("Document, MaxFileSize"),Model!=null ? Model.UploadFileForm.MaxFileSize.ParseFileSize() : string.Empty,Html.Resource("Document, SupportedExtensions"),
                                    Model.UploadFileForm.SupportedExtensions.Length > 50 ? Model.UploadFileForm.SupportedExtensions.Length > 100 ? Model.UploadFileForm.SupportedExtensions.Length > 150 ? Model.UploadFileForm.SupportedExtensions.Insert(51," ").Insert(101," ").Insert(151," ") : Model.UploadFileForm.SupportedExtensions.Insert(51," ").Insert(101," ") : Model.UploadFileForm.SupportedExtensions.Insert(51," ") : Model.UploadFileForm.SupportedExtensions ))%>
                        </td>
                        <td class="tcolumna2">
                            <%--<input type="file" id="mainFile" name="mainFile" value="" size="50" />--%>
                            <div id='uploader'>
                                <% if (Model.IsNew() && Model.Item.EntityType != null && (Model.Item.EntityType as DocumentType) != null && (Model.Item.EntityType as DocumentType).OnlyForms)
                                   { %>
                                        <div id="message">El anexo principal no es requerido o será generado a través de un formulario</div>
                                <% }
                                   else
                                   { %>
                                         <div id="selectFile">
                                             <!-- Html.RenderPartial("SwfUploader", Model.UploadFileForm);%-->
                                             <% Html.RenderPartial("DragAndDropUploader", Model.UploadFileForm); %>
                                         </div> 
                                <% } %>
                            </div>
                        </td>
                    </tr>
                
                <% }
                   else
                   { %>

                    <tr id="Cantidad">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, Quantity") %>
                        </td>
                        <td class="tcolumna2">
                            <%= Html.NumberBox("quantityToCreate", 1) %>
                            <%=Html.Image("~/Content/Images/help.png", string.Format("{0} {1}",Html.Resource("Document,LimitMultipleCreate "),  ConfigurationManager.AppSettings["LimitFormActionsMultiples"]) ) %> 
                             <%= Html.Hidden("countToCreate",1) %>
                        </td>
                    </tr>
                
                <% } %>
                <tr>
                    <td colspan="1" class="tcolumna1">
                        <strong><a href="#" id="alternar-respuesta-ej5"><%= Html.Resource("Core, AddEntity", Html.Resource("Document, AnnexesSecondary")) %></a></strong>
                    </td>
                </tr>
                <tr id="SecundaryAnnexes">
                    <td class="tcolumna1"><%= Html.Resource("Document, AnnexesSecondary") %>
                        <%=Html.HelpTooltip("UploadFileAnnexs", 0,true,"help2",Html.Resource("Helps, UploadFileHelpFormat",Html.Resource("Helps, InfoUploadFileHelp"),Html.Resource("Document, MaxFileSize"),Model!=null ? Model.UploadFileForm.MaxFileSize.ParseFileSize() : string.Empty,Html.Resource("Document, SupportedExtensions"),
                        Model.UploadFileForm.SupportedExtensions != null ? Model.UploadFileForm.SupportedExtensions.Length > 50 ? Model.UploadFileForm.SupportedExtensions.Length > 100 ? Model.UploadFileForm.SupportedExtensions.Length > 150 ? Model.UploadFileForm.SupportedExtensions.Insert(51," ").Insert(101," ").Insert(151," ") : Model.UploadFileForm.SupportedExtensions.Insert(51," ").Insert(101," ") : Model.UploadFileForm.SupportedExtensions.Insert(51," ") : Model.UploadFileForm.SupportedExtensions : null))%>
                    </td>
                    <td class="tcolumna2">
                        <% Html.RenderPartial("DragAndDropUploaderAnnexSecundary", Model.UploadFileForm); %>
                    </td>
                </tr>
            </tbody>
        </table>
        <div id="formMetadata" class="formMetadata">
            <% =Html.DrawCompulsoryMetadatasFromEntityType(Model.Item.EntityType, Model.Item) %>
        </div>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("fileName", string.Empty)%>
        <%= Html.Hidden("author", this.ViewContext.HttpContext.User.Identity.Name)%>
       
        <% if (Model.MultipleCreate)
           {%>
                <%=Html.SubmitButton("saveCloseMultiple", Html.Resource("Core, Save"))%>
        <% }else
           {%>
                <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Button, string.Format("javaScript:CheckMetadatasNotEmpty(\'{0}\',this,\'{1}\',\'{2}\', false);", string.Empty, MessageType.Info, Html.Resource("Core, WaitUploadingFile")))%>
                <%= Html.Button("saveCloseAndGoButton", Html.Resource("Core, SaveAndContinue"), HtmlButtonType.Button, string.Format("javaScript:CheckMetadatasNotEmpty(\'{0}\',this,\'{1}\',\'{2}\', true);", string.Empty, MessageType.Info, Html.Resource("Core, WaitUploadingFile")))%> 
        <% }%>
       
      
        <%= Html.Button("goBack", Html.Resource("Core, Back"), HtmlButtonType.Button, "history.go(-1);") %>

      
    </div>
    <%} %>



      <ul id="multipleResultMessages">
      </ul>
</asp:Content>
