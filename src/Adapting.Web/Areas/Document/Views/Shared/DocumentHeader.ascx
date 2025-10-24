<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Document.Domain.Document>" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>



<style type="text/css"> 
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
        var base = AppConfig.baseUrl;
        var ulrfull = base + "Document/Documents/Show/<%= Model.Code%>"

        <%if (!Model.IsActiveVersion)
                { 
                    %>$("#datodocumento2").append("<a href ='"+ulrfull+"' title ='<%=Html.Resource("Document, GoActiveVersion")%>'><%=Html.Resource("Document, GoActiveVersion")%></a>")
                        
                <%} %>



        var fechalocal = "<%=Model.LocalDate%>";
        fechalocal = fechalocal === "";

        // -------------   M�DULO DE ARCHIVO  (Primer bloque) -----------------------------------
		// Este c�digo se encarga de verificar si el documento esta almacenado en un contenedor
<%--        <%if (Model.Id != Guid.Empty) {%>
            var url2 = '<%=Url.Action("UbicarEnContenedor","Containers",new {area="Archivo"}) %>';
            $.getJSON(url2, { documentId: '<%=Model.Id %>' }, function (data) {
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
	// -------------   M�DULO DE ARCHIVO  (Finaliza Primer bloque) -----------------------------------

        if (fechalocal != true) {
            function zero(n) {
                return (n > 9 ? '' : '0') + n;
            }
            var fecha1 = moment("<%=Model.WorkflowStateDate.ToLocalTime()%>", "DD-MM-YYYY HH:mm" );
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
                    if (days==0) {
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
            $.ajax({
                url: url,
                type: 'post',
                dataType: "json",
                data: 'id=' + $("#mainFileId").val(),
                success: function (data) {
                    if (!data) {
                        $("#Datosdocumento").addClass("recordno");
                        $("#Datosdocumento").attr("title", "<%=Html.Resource("Document, FailVerifyAnnexes")%>");
                    }
                    else {
                        $("#Datosdocumento").addClass("recordyes");
                        $("#Datosdocumento").attr("title", "Anexo original verificado");

                        // Actualizamos fecha de comprobaci�n del Hash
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

        var a = $('#datodocumento1').find('a[href*="/Documents/UnmarkAsDownloaded/"]');
        a.click(function (e) {
            e.preventDefault();
            var url1 = $(this).attr('href');
            $.ajax({
                url: url1,
                type: 'post',
                dataType: "json"
            });
        });

        
        //var attributesTabs = '<%=CustomFieldExtensions.GetColorAssignPermissions(Html, Model)%>';
        //Valida si la entidad tiene asignado un metadato tipo "InfoRiskAssessment" para modificar el estilo de "tabs". #4859 
        //var attributesTabs = '<%=CustomFieldExtensions.GetAttributesMetadataInfoRiskAssessment(Html, Model)%>';
        //if (attributesTabs) {
            //$.each(JSON.parse(attributesTabs), function (i, e) {
                //$(".tabs").attr(i, e);
            //});
        //}

    });
</script>

<%=Html.Hidden("IsRecord", Model.IsRecord) %>
<%=Html.Hidden("mainFileId", Model.MainFile != null ? Model.MainFile.Id.ToString() : string.Empty ) %>
<div id="Datosdocumento">
    <div id="imagendocumento">
    
    <%--<% if (Model.IsLocked && this.ViewContext.HttpContext.User.Identity.Name.ToLower() != Model.LockedBy.ToLower() && this.ViewContext.HttpContext.User.Identity.Name.ToLower() != Model.Author.ToLower() && !this.ViewContext.HttpContext.User.IsInRole(Role.Admin) && !this.ViewContext.HttpContext.User.IsInRole(Role.Partner) && !this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser))
    {%>
           <%= Html.Image(MimeHelper.MimeTypeImageSource(Model.MainFile != null ? Model.MainFile.MimeType : string.Empty, false), Model.MainFile != null ? Model.MainFile.Name : string.Empty)%>
    <% } else
       {%>
           <%=Html.DrawDocumentMainFileImageLink(Model)%>
    <%} %>--%>
        <%=Html.DrawDocumentMainFileImageLink(Model)%>
    </div>
    <%  if(Model.Class!= null  && Model.Class.Id != Guid.Empty  &&!String.IsNullOrEmpty(Model.Class.Icon)){%>
         <%= Html.Image(Url.Content("~/Content/Images/"+Model.Class.Icon+""),Model.Class.Name, new {id="Cunyo"})%>
     <%}%>

    <% else if (Model.Mode != DocumentRegistryMode.Normal){%>
        <div title="abox <%= Model.Mode %>" class="<%= Model.Mode == DocumentRegistryMode.In ? "entrada" : "salida" %>" id="Cunyo"></div>
    <%}%>
    <%-------------   M�DULO DE ARCHIVO  (Segundo bloque) -----------------------------------%>
    <%--Division donde se incluye el icono del contenedor--%>
    <div id="DivDocInArchive">
    </div>
    <%-------------   M�DULO DE ARCHIVO  (Finaliza segundo bloque) -----------------------------------%>
    <div id="datodocumento1">
        <%= Html.Encode(Model.Title != null ? Model.Title.ToString(Thread.CurrentThread.CurrentCulture.Name) : "")%>
        <%if (Model.IsLocked)
          { %>
        <%= Html.Image(Url.Content("~/Content/Images/doclocked.png"), Model.LockedBy.ToLower() != this.ViewContext.HttpContext.User.Identity.Name.ToLower() ? string.Format("Documento bloqueado por el usuario {0}", Model.LockedBy) : "Usted esta bloqueando este documento")%>
        <%} %>
        <%if (Model.IsArchived)
          { %>
        <%= Html.Image(Url.Content("~/Content/Images/archive.png"), "El documento esta archivado")%>
        <%} %>        
        <% if(Model.MainFile != null && Model.MainFile.DownloadedUsers.Any(y => y.UserName.ToLower() == this.ViewContext.HttpContext.User.Identity.Name.ToLower()))
           {%>
        <%= Html.ImageActionLink(Url.Content("~/Content/Images/downloaded.gif"), Html.Resource("Core, UnmarkAsDownloaded"), "UnmarkAsDownloaded", "Documents", Html.Resource("Core, UnmarkAsDownloaded"), new { area = "Document", id = Model.Code, version = Model.VersionLabel }, new { onClick = "javascript:if($(this) != null){$(this).hide();}" })%>
        <% } %>
        <%if (Model.Folder.IsClosed)
          { %>
        <%= Html.Image(Url.Content("~/Content/Images/closed.png"), "Documento retenido por cierre de carpeta/expediente padre")%>
        <%} %> 

    </div>
    
    <div id="datodocumento2">
        <%= Model.Code%>
        <% if (Model.Id != Guid.Empty && DocumentSettings.Current.HasVersions && Model.IsDocumentTypeVersionable)
           { %>
            <span>v.
                <%= Model.VersionLabel%>
            </span>
                
        
        <% } %>
        
        <% if (GlobalSettings.Current.AvailableCultures.Count() > 1)
           {%>
            <span><%=Html.DisplayLanguageName(Model.Language)%></span>
        <% }%>
           
    </div>
       <div id="datodocumento3">

        <ul>  
           <% if (Model.MainFile != null)
           { %>         
            <li>
            <%--<% if (Model.IsLocked && this.ViewContext.HttpContext.User.Identity.Name.ToLower() != Model.LockedBy.ToLower() && this.ViewContext.HttpContext.User.Identity.Name.ToLower() != Model.Author.ToLower() && !this.ViewContext.HttpContext.User.IsInRole(Role.Admin) && !this.ViewContext.HttpContext.User.IsInRole(Role.Partner) && !this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser))
               {%>
                <%= Model.MainFile.Name.Shorten(30) %>
            <%}else
               { %>--%>
                <%= Html.ImageActionLink(Url.Content("~/Content/Images/download.png"), Html.Resource("Core, Download"), "GetFile", "Documents", Html.Resource("Core, Download"), new { area = "Document", id = Model.Code, version = Model.VersionLabel })%>
                <%= Html.ActionLink(string.IsNullOrEmpty(Model.MainFile.Name) ? "File" : Model.MainFile.Name.Shorten(30), "GetFile", "Documents", new { area = "Document", id = Model.Code, version = Model.VersionLabel }, null)%> 
           <%--<%} %>--%>
            </li>
            <li>(<%= Model.MainFile.Size.ParseFileSize()%>)</li>
            <%}else
           { %>
                <li>Anexo principal pendiente de asignación</li>
        <%} %>
            <% if (DocumentSettings.Current.HasDocumentWorkflow && !string.IsNullOrEmpty(Model.WorkflowState))
               { %>
            <li>
                <strong>
                <%= Html.Resource("Workflow, " + Model.WorkflowState).SanitizeWorkflow() %>
                <% if (Model.EntityType.Workflow != null && Model.EntityType.Workflow.IsFrozen)
                   {%>
                     <%= Html.Label("workflowFrozenLbl",  "("+Html.Resource("Document, WorkflowFrozen")+")") %>
                   <%} %>
                    
                </strong>
                <%= Html.ParseDate(Model.WorkflowStateDate.ToLocalTime())%>
            </li>
                <%= Html.Hidden("workflowTooltipText", Model.WorkflowName)%>
                <%= Html.Hidden("workflowGroupTag", Html.Resource("Document, WorkflowBoxTitle"))%>
                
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

</div>
