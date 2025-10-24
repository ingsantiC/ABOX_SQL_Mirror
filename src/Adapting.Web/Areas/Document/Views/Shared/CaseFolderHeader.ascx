<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<CaseFolder>" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Microsoft.Practices.ServiceLocation" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Services" %>
<style> 
       #myProgress {
            width: 130px;
            background-color: #dfdfdff0;
            float: left;
            margin: 0 5px 0 0;
            border: 0.4px solid white;
        }

        #myBar {
          width: 1%;
          height: 15px;
          background-color: #64FF37;
          text-align: center;
          color: white;
         
        }
        #datodocumento4 ul li {
        display: block;
        
        }
        #date{
            font-size:13px !important;
            margin: 0 5px 10px 6px !important;
            border: 2px solid;
        }
</style>
<script type="text/javascript">
    $(document).ready(function () {
        var fechalocal = "<%=Model.LocalDate%>";
        fechalocal = fechalocal === "";

        // -------------   MÓDULO DE ARCHIVO  (Primer bloque) -----------------------------------
        // Este código se encarga de verificar si el documento esta almacenado en un contenedor
        <%--<%if (Model.Id != Guid.Empty && Model.GetFieldValue("Exp.UbicFisica.Signatura") != null && Model.GetFieldValue("Exp.UbicFisica.Signatura").RawValue != "")
          {%>
            var url2 = '<%=Url.Action("IsCaseFolderArchive","Containers",new {area="Archivo"}) %>';
            $.getJSON(url2, { caseFolderId: '<%=Model.Id %>' }, function(data) {
                if (data[0].isArchived == true) {
                    var division = document.getElementById("DivDocInArchive");
                    var enlace = document.createElement("a");
                    enlace.href = data[0].href;
                    var imagen = document.createElement("img");
                    imagen.src = data[0].isBorrowing == false ? "../../../Content/images/Containers_logo.png" : "../../../Content/images/docPrestado.png";
                    imagen.alt = data[0].alt;
                    imagen.title = imagen.alt;
                    enlace.appendChild(imagen);
                    division.appendChild(enlace);
                }
            });
        <%}%>--%>
        // -------------   MÓDULO DE ARCHIVO  (Finaliza Primer bloque) -----------------------------------

        if (fechalocal != true) {
            function zero(n) {
                return (n > 9 ? '' : '0') + n;
            }
            var fecha1 = moment("<%=Model.WorkflowStateDate.ToLocalTime()%>", "DD-MM-YYYY HH:mm");
            var fecha2 = moment("<%=Model.LocalDate%>", "DD-MM-YYYY HH:mm");
            var i = 0;
            function move() {
                if (i == 0) {
                    i = 1;
                    var elem = document.getElementById("myBar");
                    var id = setInterval(frame, 1000);
                    function frame() {
                        var date = new Date();
                        var now = date.getFullYear() + "-" + zero(date.getMonth() + 1) + "-" + zero(date.getDate()) + " " + zero(date.getHours()) + ":" + zero(date.getMinutes()) + ":" + zero(date.getSeconds());
                        var actual = moment(now);
                        var diffactual = actual.diff(fecha1, 'seconds');
                        var diff = fecha2.diff(fecha1, 'seconds');
                        var valor = (diffactual * 100) / diff;
                        var width = valor;
                        var porcentaje = parseInt(width);
                        var element = document.getElementById("myBar").textContent;
                        if (element == "100%") {
                            document.getElementById("myBar").innerHTML = "100%";
                            $("#myBar").css("background-color", "#FF0000");
                            clearInterval(id);
                        } else {
                            document.getElementById("myBar").innerHTML = porcentaje + "%";
                        }
                        if (width >= 100) {
                            document.getElementById("myBar").innerHTML = "100%";
                            clearInterval(id);
                            i = 0;
                        } else {

                            if (porcentaje < 0) {
                                document.getElementById("myBar").innerHTML = "100%";
                                $("#myBar").css("background-color", "#FF0000");
                                clearInterval(id);
                            }
                            else {
                                elem.style.width = width + "%";
                                if (width > 100) {
                                    $("#myBar").css("background-color", "#FF0000");
                                    document.getElementById("myBar").innerHTML = fecha2;
                                    $("#myBar").css("color", "white");
                                }
                            }
                        }
                    }
                }
            }
            move();

            var countDownDate = new Date(fecha2).getTime();

            var x = setInterval(function () {


                var now = new Date().getTime();


                var distance = countDownDate - now;


                var days = Math.floor(distance / (1000 * 60 * 60 * 24));
                var hours = Math.floor((distance % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
                var minutes = Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60));
                var seconds = Math.floor((distance % (1000 * 60)) / 1000);


                document.getElementById("localdate").innerHTML = days + "d " + hours + "h "
                    + minutes + "m " + seconds + "s ";


                if (distance < 0) {
                    clearInterval(x);
                    document.getElementById("localdate").innerHTML = "<%=Model.LocalDate%>";
                    $("#myBar").css("background-color", "#FF0000");
                    $("#myBar").css("width", "100%");
                    $("#myBar").css("color", "white");
                    document.getElementById("myBar").innerHTML = "100%";
                }
                else {
                    if (days == 0) {
                        $("#myBar").css("background-color", "#FFF064");
                        $("#myBar").css("color", "black");
                    }
                }
            }, 1000);

        }
        else {

            $("#datodocumento4").css("display", "none");
        }

        var isRecord = $("#IsRecord").val();
        var url = '<%=Url.Action("CheckFileHash","File",new {area="Network"}) %>';

        if (isRecord == "True") {
            if ($("#recordFileId").val() == "") {
                $("#Datoscasefolder").addClass("recordno");
                $("#Datoscasefolder").attr("title", "Fallo en verificación de índice");
            } else {
                $.ajax({
                    url: url,
                    type: 'post',
                    dataType: "json",
                    data: 'id=' + $("#recordFileId").val(),
                    success: function(data) {
                        if (!data) {
                            $("#Datoscasefolder").addClass("recordno");
                            $("#Datoscasefolder").attr("title", "Fallo en verificación de índice");
                            $("#DivRecord").empty();
                            $("#DivRecord").append("<img src=\"<%= Url.Content("~/Content/Images/warning-casefolder.png")%>\" />");
                        } else {
                            $("#Datoscasefolder").addClass("recordyes");
                            $("#Datoscasefolder").attr("title", "Índice original verificado");
                            $("#DivRecord").empty();
                            $("#DivRecord").append("<img src=\"<%= Url.Content("~/Content/Images/aprobado_casefolder.png")%>\" />");
                            // Actualizamos fecha de comprobación del Hash
                            /*$.ajax({
                            url: '<!--%=Url.Action("UpdateRecordCheckHashDate","Documents", new {area="Document", id = Model.Id}) %>',
                            type: 'post',
                            dataType: "json",
                            data: '',
                            success: function (data) {
                                if (data) {
                                    $("#tdRecordDateHashChecked").html("<!--%=DateTime.Now.ToLocalTime()%>");
                                }
                            }
                        });*/
                        }
                    }
                });
            }
        }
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
                            var object = "<img src=\"" + src +"\">";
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

        //Valida si la entidad tiene asignado un metadato tipo "InfoRiskAssessment" para modificar el estilo de "tabs". #4859 
        //var attributesTabs = '<%=CustomFieldExtensions.GetColorAssignPermissions(Html, Model)%>';
        //var attributesTabs = '<%=CustomFieldExtensions.GetAttributesMetadataInfoRiskAssessment(Html, Model)%>';
        //if (attributesTabs) {
         //   $.each(JSON.parse(attributesTabs), function (i, e) {
           //     $(".tabs").attr(i, e);s
           // }
        //}
    });
       
</script>
<%=Html.Hidden("IsRecord", Model.IsRecord) %>
<%=Html.Hidden("recordFileId", Model.RecordFile != null ? Model.RecordFile.Id.ToString() : string.Empty ) %>
<%=Html.Hidden("namecasefolder", Html.Encode(Model.Name)) %>
<table id="Datoscasefolder">
    <tr>
        <td id="cellimagecasefolder">
            <div id="imagencasefolder">
                <% var compressDataPath = ConfigurationManager.AppSettings["compressDataPath"];
                    var AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
                    var CompressService = ServiceLocator.Current.GetInstance<ICompressService>();
                    var inactivo = CompressService.GetFolderCompressedByAboxId(Model.Id); %>
            <%if(DocumentExtensions.ExistImageCaseFolder(Model.Id.ToString()))
                    {
                       %><img src="<%=Url.Action("LoadImageCaseFolder","CaseFolders",new {area="Document", caseFolderId=Model.Id}) %>" class="whitradius" alt="Portada"/> <%
                    }
              else
              {
                    var hasEntityTypeFixedImage = DocumentExtensions.HasEntityTypeFixedImage(Model.EntityType,
                                                                                                    CaseFolderType.LargeEmptyCaseFolderImage);
                    if (hasEntityTypeFixedImage)
                        {
                            var image = Html.ShowImageByEntity(
                                (Model.EntityType != null) ? Model.EntityType.Id.ToString() : string.Empty,
                                CaseFolderType.LargeEmptyCaseFolderImage, FileRepository.ImageTypeRepository,
                                CaseFolderType.DefaultLargeEmptyFolderImageSource, string.Empty, string.Empty);
                           if(inactivo != null && Adapting.Document.DocumentSettings.Current.ShowFinderTab) 
                            {
                              if (!compressDataPath.IsNullOrEmpty())
                             {
                                 if (AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Compress_View" }))
                                   {%>
                                    <div style="position:relative">
                                        <a href="<%= Url.Action("SearchFromCasefolder", "Compress", new { controller = "Compress", area = "Document", code = Model.Code }) %>" target="_blank">
                                            <%--<%=Html.ImageActionLink(image, string.Empty, "CaseFolderExplore", "Browser", new { Id = Model.Id, area = "Document" })%>--%>
                                            <%=image %>
                                            <div style="position:absolute; bottom:0;left:80%;">
                                                <%=Html.Image("~/Content/Images/Compress.png","Visor combinado", new { style = "width: 1.5rem;" })  %>
                                            </div>
                                        </a>
                                    </div>
                                 <%} else { %>
                                   <%=Html.ImageActionLink(image, string.Empty, "CaseFolderExplore", "Browser", new { Id = Model.Id, area = "Document" })%>
                                 <%} %>
                             <%} else { %>
                                   <%=Html.ImageActionLink(image, string.Empty, "CaseFolderExplore", "Browser", new { Id = Model.Id, area = "Document" })%>
                             <%}%>
                           <%} else {%>
                                    <%=Html.ImageActionLink(image, string.Empty, "CaseFolderExplore", "Browser", new { Id = Model.Id, area = "Document" })%>
                           <%}%>
                        <%}
                        else
                        {%>
                         
                            <%=Html.ImageActionLink("~/Content/Images/mycasefolders_logo.png", string.Empty, "CombinedContents",
                                                                        "CaseFolders", new { Id = Model.Code, area = "Document"})%>
                        
                        <%
                        }
            }%>
            </div>
        </td>
        <td colspan="2">
            <div id="datocasefolder1">
                <% if(!string.IsNullOrEmpty(Model.Name)){ %> <%=Html.ActionLink(Model.Name,"CaseFolderExplore", "Browser", new { Id = Model.Id, area = "Document" },null) %><%} %>
                <%if (Model.IsClosed)
                { %>
                    <%= Html.Image(Url.Content(string.Format("~/Content/Images/closed{0}.png", (Model.IsRecord) ? "Certified" : "")), Html.Resource("Document, CaseFolderClosed"))%>
                <%} %>
                <%if (Model.IsArchived)
                {%>
                    <%= Html.Image(Url.Content("~/Content/Images/archive.png"), "El expediente esta archivado")%>
                <%} %>
                <%if (Model.IsCompleted)
                {%>
                    <%= Html.Image(Url.Content("~/Content/Images/casefolder_completed.png"), Html.Resource("Document, completed"))%>
                <%} %>

            </div>
            <div id="datocasefolder2">
            <%= Model.Code %>
            </div>
            <div id="datocasefolder3">
                <ul>
                    <li>
                        <%= Html.Encode(Model.EntityType.Name.SingleString) %>
                    </li>
                     <% if (DocumentSettings.Current.HasDocumentWorkflow && !string.IsNullOrEmpty(Model.WorkflowState))
                       { %>
                    <li>                                    
                            <strong>
                                <%= Html.Resource("Workflow, " + Model.WorkflowState).SanitizeWorkflow() %>
                                <%//=Model.IsComplete ? Html.Resource("Document, Complete") : Html.Resource("Document, Incomplete")%>
                                <% if (Model.EntityType.Workflow != null && Model.EntityType.Workflow.IsFrozen)
                           {%>
                             <%= Html.Label("workflowFrozenLbl",  "("+Html.Resource("Document, WorkflowFrozen")+")") %>
                           <%} %>
                            </strong>
                            (<%= Html.ParseDate(Model.WorkflowStateDate.ToLocalTime())%>) 
                            <%= Html.Hidden("workflowTooltipText", Model.WorkflowName)%>
                            <%= Html.Hidden("workflowGroupTag", Html.Resource("Document, WorkflowBoxTitle"))%>       
                    </li> 
                    <% } %>
                </ul>
            </div>
<%if(!string.IsNullOrEmpty(Model.LocalDate)) { %>
        <div id="datodocumento4">

        <ul> 

            <li>
                <img  id="icon" hidden="true" title="Tiempo" src="/Content/Images/time.png"></li>
           <li> 
               <div id="myProgress">
                  <div id="myBar"></div>
                </div>
             </li>
            <li>
                 <p id="local" style="margin-top: -4px;">Limite: <%=Model.LocalDate%></p>

            </li>
            <li>
                  <p id="localdate" style="margin-top :-15px;">
            </li>

           
        </ul>

    </div>
            <%} %>
        </td>
        <td>
            <table id="TableRecord" class="tablerecord">
                <tr>
                    <td>
                        <%-------------   MÓDULO DE ARCHIVO  (Segundo bloque) -----------------------------------%>
                        <%--Division donde se incluye el icono del contenedor--%>
                        <div id="DivDocInArchive"></div>
                        <%-------------   MÓDULO DE ARCHIVO  (Finaliza segundo bloque) -----------------------------------%></td>
                    <td><div id="DivRecord" class="divrecord"></div></td>
                </tr>
            </table>
        </td>
    </tr>
    
</table>
<div id="dialogviewercover"></div>