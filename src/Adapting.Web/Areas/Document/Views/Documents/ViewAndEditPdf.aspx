<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ViewAndEdit.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentFormViewModel>" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
    
    <% if (!string.IsNullOrWhiteSpace(Model.JsonSignInfo))
       { %>

        <style type="text/css">
            .red-option {background:red;} 
        </style>

            <script type="text/javascript">
                
                var singInfoJSON = JSON.parse('<%= Model.JsonSignInfo %>');

                $(document).ready(function () {

                    $("#signMoreInfoDialog").dialog({
                        modal: true,
                        autoOpen: false,
                        height: 400,
                        width: 500,
                        buttons: {
                            Ok: function() {
                                $(this).dialog("close");
                            }
                        }
                    });

                    $("#signInfoDialog").dialog({
                        modal: true,
                        autoOpen: false,
                        height: 525,
                        width: 600,
                        buttons: {
                            Ok: function() {
                                $(this).dialog("close");
                            }
                        }
                    });

                    var $dropdown = $("#signs");
                    var notValidSigns = 0;
                    $.each(singInfoJSON,
                        function() {
                            if (this.WasValid != "" && this.WasValid == "Valida") {
                                $dropdown.append($("<option />").val(this.Id).text(this.NameSubjectDn));
                            }
                            else
                            {
                                $dropdown.append($("<option class='red-option' />").val(this.Id).text(this.NameSubjectDn));
                                notValidSigns++;
                            }
                        });

                    if (notValidSigns == 1) {
                        $("#notValidSignMessage").text("Alguna de las firmas presenta problemas.");
                    }
                    else
                    {
                        if (notValidSigns > 1) {
                            $("#notValidSignMessage").text("Algunas de las firmas presentan problemas.");
                        }
                    }


                });


                function ShowInfoSign(id) {
                    var idInt = parseInt(id);
                    $("#signSubjectDn").html(singInfoJSON[idInt].SubjectDn + "<br/><a href='#' onClick='openMoreInfo(0);'>Ver más</a>");
                    $("#signIssuerDn").html(singInfoJSON[idInt].IssuerDn);
                    $("#signDate").html(singInfoJSON[idInt].SignDate);
                    $("#signReason").html(singInfoJSON[idInt].Reason);
                    $("#signWasValid").html(singInfoJSON[idInt].WasValid);
                    $("#signValidNow").html(singInfoJSON[idInt].ValidNow);

                    $("#certifications").html("");
                    if (singInfoJSON[idInt].Certifications) {
                        $.each(singInfoJSON[idInt].Certifications,
                            function (index) {
                                $("#certifications").append("<fieldset><legend>" + this.Name + "</legend><table style='margin-top: 15px;'><tbody>" +
                                    (this.Valid ? "<tr><td class=\"tcolumna1\"><strong>Validez:</strong></td><td class=\"tcolumna2\"><strong>" + this.Valid + "</strong></td></tr>" : "") +
                                    "<tr><td class=\"tcolumna1\"><strong>Certificado:</strong></td><td class=\"tcolumna2\"><strong>" + this.SubjectDn + "<br/><a href='#' onClick='openMoreInfo(" + idInt + "," + index + ")'>Ver más</a></strong></td></tr>" +
                                    "<tr><td class=\"tcolumna1\"><strong>Emitido por:</strong></td><td class=\"tcolumna2\"><strong>" + this.IssuerDn + "</strong></td></tr>" +
                                    "<tr><td class=\"tcolumna1\"><strong>Válido desde:</strong></td><td class=\"tcolumna2\"><strong>" + this.NotBefore + "</strong></td></tr>" +
                                    "<tr><td class=\"tcolumna1\"><strong>Válido hasta:</strong></td><td class=\"tcolumna2\"><strong>" + this.NotAfter + "</strong></td></tr>" +
                                    "</tbody></table></fieldset>");
                            });
                    }
                    $("#signInfoDialog").dialog('option', 'title', "Información de la firma (" + singInfoJSON[idInt].Name  + ")");
                    $( "#signInfoDialog" ).dialog( "open" );
                }

                function openMoreInfo(sign, certificate) {
                    if (certificate) {
                        $("#signMoreInfo").html(singInfoJSON[sign].Certifications[certificate].MoreInfo);
                        $("#signMoreInfoDialog").dialog('option', 'title', singInfoJSON[sign].Certifications[certificate].Name);
                    } else {
                        $("#signMoreInfo").html(singInfoJSON[sign].MoreInfo);
                        $("#signMoreInfoDialog").dialog('option', 'title', singInfoJSON[sign].Name);
                    }
                    $( "#signMoreInfoDialog" ).dialog( "open" );
                }

            </script>
			
        <% } %>

    <script>

        <%if(Model.IsEnabledSigning) {%>

            var urlGetState = '/Document/SignPdf/GetStateSign';
            var urlSaveSignatureValueInMetadata = '/Document/SignPdf/SaveSignatureValueInMetadata';
            var urlRemoveState = '/Document/SignPdf/RemoveStateSign';
            var urlSignatureRejected = '/Document/SignPdf/SignatureRejected';
            var urlSignPdfTooltip = '/Document/SignPdf/GetTooltip';
            var urlSignPdfRemoveUserSigner = '/Document/SignPdf/RemoveSignatureRejected';
            var rejectButtonPopup = 'Rechazar la firma';
            var signatureButtonPopup = 'Confirmar firma';
            var cancelSignatureButtonPopup = 'Cancelar firma';
            var messageAlert = 'El documento se firmará sin imagen, ya que posee una firma digital';
            var idDocument = "<%=Model.Item.Id%>";

            function BloquearDocumentoParaFirmar() {

                try {

                    $.ajax({
                        url: AppConfig.baseUrl + "Document/SignPdf/AddStateSign/" + idDocument,
                        type: "POST",
                        success: function (result) {

                            if (!result.IsSuccessful) {
                                return alert(result.Msg);
                            }

                            $("#botones-firma").html("<button type='submit' onclick='EjecutarFirma()'><%=Html.Resource("Core, ConfirmSignature")%></button>");

                        },
                        error: function (xhr, status, error) {
                            console.error("Error en la petición: " + status + " - " + error);
                            RemoveStateSign(idDocument);
                            alert("¡ups! ocurrio un error tratando de bloquear el documento, por favor recargar la pagina.");
                        }
                    });

                } catch (e) {
                    RemoveStateSign(idDocument);
                    console.error(e);
                    alert("¡ups! ocurrio un error tratando de bloquear el documento, por favor recargar la pagina.");
                }

            }

            function EjecutarFirma() {

                try {

                    //alert("firmar el documento");
                    signPdf();
                    
                } catch (e) {
                    RemoveStateSign(idDocument);
                    console.error(e);
                    alert("¡ups! ocurrio un error tratando de firmar el documento, por favor recargar la pagina.");
                }

            }

        <% } %>
        
        $(document).ready(function () {

            <%if(Model.IsEnabledSigning) {%>

                $.ajax({
                    url: "<%=Model.UriSigning%>",
                    type: "GET",
                    success: function (data) {

                        $("#main-container-firma").html(data);

                        if (document.getElementById("passwordsignDiv") !== null) {
                            $("#passwordsignDiv").css("position", "");
                            $("#passwordsignDiv").css("float", "");
                            $("#passwordsignDiv").css("text-align", "center");
                        }
                        

                    },
                    error: function (xhr, status, error) {
                        // En caso de error, puedes manejarlo aquí
                        console.error("Error en la petición Firma: " + status + " - " + error);
                    }
                });

            <% } %>
            

            $("#relatedAction-ReferenciaMultiple").click(function () {
                var action = AppConfig.baseUrl +"/Document/Documents/MultipleReferences/?Code<%=Model.Item.Code%>";
                        $("#form").attr("action", action);
                        $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
                        $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());
                        $('#PopupCaseFolderMultipleSelection').dialog("open");
                        return false;
            });

            $("#PopupCaseFolderMultipleSelection").dialog({
                bgiframe: true,
                modal: true,
                open: LoadDocumentMultipleSelector,
                autoOpen: false,
                height: 600,
                width: 900,
                buttons: {
                    Cancel: function () {
                        $(this).dialog('close');
                    },
                    Ok: function () {
                        var obj = $("#PopupCaseFolderMultipleSelection .row");
                        var id;
                        var ids = "";
                        jQuery.each(obj, function (i, val) {

                            id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                            ids += id + ",";
                        });

                        $("#directional").val($("#hBidirectional").val());
                        $("#targetCaseFolder").val(ids);

                        $('#form').submit();
                    }
                }
            });

        });

        function LoadDocumentMultipleSelector() {
            var targetCaseFolder = $("#targetCaseFolder").val();
            var id = $("#Id").val();
            $("#PopupCaseFolderMultipleSelection").load(
                AppConfig.baseUrl + "Document/Browser/Explore",
                {
                    prefix: "CaseFolderMultipleSelection",
                    popupCaseFolderMultiResult: true,
                    relationsPopup: true,
                    popupSelectedCaseFolders: targetCaseFolder,
                    selectedFolder: id,
                    id: "<%=Model.Item != null ? Model.Item.Parent.Id.ToString() : string.Empty%>"
                }
            );
        }

    </script>

    <!--Generar etiquetas del documento-->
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
        <%if(!Model.IsNew())
          {%>
        <%=Html.DrawPopupLabelOptions("popupLabelMetadataOptions", "javaScript:fCreateLabelForMetadata();",
                                                      "function(){$('#popupLabelMetadataOptions').dialog('close');}", true,
                                                      true)%>
        <%=Html.Hidden("orgId")%>
         <%=Html.Hidden("code", Model.Item.Code)%>
         <% } %>
    <!--EndAdd-->
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleDocument" runat="server">
    
        <table style="margin-left: 0px;">
            <tr>
                <td>
              <% var nameParent = Model.Item.Parent.Name; var icon = Model.Item.Parent as CaseFolder != null ? "emptycasefolder.png" : "emptyfolder.png";%>
              <%=Html.ImageActionLink(Url.Content("~/Content/Images/"+icon), "", Model.Item.Parent as CaseFolder != null ? "Contents": "Explore", Model.Item.Parent as CaseFolder != null ? "CaseFolders": "Browser",nameParent,new{id=Model.Item.Parent.Id}) %>

                </td>
                <td style="width: auto;">
                    <div style="display: flex; align-items: center;">
                    <% var nameDoc = (Model.Item == null ? string.Empty : Model.Item.Name); %>
        
            <!-- Añadido botones de avanzar y retroceder --> 
            <%
                //botones de avanzar y retroceder
                //a partir del item actual podemos saber cual es el item anterior y siguiente
                 var strTitle = Html.Resource("Document, CasefolderContent");

                 if (Model.RelatedActions != null )
                 {
                     var docsRelacionados = Model.RelatedActions.FirstOrDefault(x => x.Title == strTitle || x.Title == Html.Resource("Document, OtherDocuments"));
                     if (docsRelacionados != null)
                     {
                         var relatedDocuments = docsRelacionados.RelatedActions;
                         for (int i = 0; i < relatedDocuments.Count; i++)
                         {
                             var relatedDocument = relatedDocuments[i];
                             var linkDoc = relatedDocument.LinkUrl;

                             if (string.Equals(linkDoc, "#")) //significa que es el item actual!!!
                             {
                                 //buscamos el item anterior para poner el boton anterior
                                 if (i - 1 >= 0)
                                 {
                                     //pintamos el botón anterior
                                     var prevDocument = relatedDocuments[i - 1];
                                     var linkPrevDocument = prevDocument.LinkUrl;%>
                                 <a href="<%= linkPrevDocument %>"><img border="0" alt="<%=Html.Resource("Document, back")%>" title="<%=Html.Resource("Document, back")%>" src="<%=Url.Content("~/Content/Images/back.png") %>"></a>
                             <% }
                                 else
                                 {%>
                                     <img border="0" alt="<%=Html.Resource("Document, back")%>" title="<%=Html.Resource("Document, back")%>" src="<%=Url.Content("~/Content/Images/back-stop.png") %>">
                                <%}%>
                                    &nbsp;<%= string.Format("({0}/{1})",i + 1,relatedDocuments.Count) %>&nbsp;
                                 <%//buscamos el item siguiente para poner el boton siguiente
                                 if (i + 1 < relatedDocuments.Count)
                                 {
                                     //pintamos el botón siguiente
                                     var nextDocument = relatedDocuments[i + 1];
                                     var linkNextDocument = nextDocument.LinkUrl;%>
                                <a href="<%= linkNextDocument %>" style="margin-left:.3em;"><img border="0" alt="<%=Html.Resource("Document, forward")%>" title="<%=Html.Resource("Document, forward")%>" src="<%=Url.Content("~/Content/Images/forward.png") %>"></a>
                             <% }else
                                 {%>
                                <img border="0" alt="<%=Html.Resource("Document, forward")%>" title="<%=Html.Resource("Document, forward")%>" src="<%=Url.Content("~/Content/Images/forward-stop.png") %>">
                                 <%}
                                 break;
                             }
                         }
                     }
                 } %>
            <!-- fin añadido -->
             
        <h1 style="padding-right: 8px;padding-left: 8px;">
              <%= Html.Resource("Document, Document") %> : 
              <%= Html.ActionLink(nameDoc,"Show","Documents",new {Id=Model.Item.Code}, new {}) %>
              <% if (Model.Item.MainFile != null)
               { %>
                   <%= Html.ImageActionLink(Url.Content("~/Content/Images/downloadv.png"), Html.Resource("Core, Download"), "GetFile", "Documents", string.Format("{0}: {1}",Html.Resource("Core, Download"),Model.Item.MainFile.Name), new { area = "Document", id = Model.Item.Code, version = Model.Item.VersionLabel })%>
            (<%=Model.Item.MainFile.Size.ParseFileSize()%>)
             <%} %> 
        </h1>

                </div>
                </td>
                <td>
                    <% if (DocumentSettings.Current.HasDocumentWorkflow && !string.IsNullOrEmpty(Model.Item.WorkflowState))
                        { %>
                    <span style="font-size: small;">
                        <strong>
                            <%= Html.Resource("Core, State") %>:
                            <%= Html.Resource("Workflow, " + Model.Item.WorkflowState).SanitizeWorkflow() %>
                        </strong>
                        <%= Html.ParseDate(Model.Item.WorkflowStateDate.ToLocalTime()) %>
                    </span>
                    <% } %>
                </td>
                <td> <%=Html.ImageActionLink(Url.Content("~/Content/Images/cancel.png"), "", "Show","Documents",Html.Resource("Core, Cancel"),new{id=Model.Item.Code, version = Model.Item.VersionLabel}) %></td>
                <%if (Model.Item.Parent.Parent is CaseFolder)
                { %>
                    <td><%=Html.ImageActionLink(Url.Content("~/Content/Images/return-action.png"), "", "Contents","CaseFolders",Html.Resource("Core, BackTo",Html.Resource("Document, CaseFolderRoot")),new{id=Model.Item.Parent.Parent.Id}) %></td>
               <% } %>
            </tr>
        </table>
    <% if (!string.IsNullOrWhiteSpace(Model.ConformanceInfo))
       { %> 
        <div class="pdfaMessage">   
            <span><img alt="info" src="<%=Url.Content("~/Content/Images/Workflow/CBOX/informes.png") %>" /> El archivo cumple el estándar PDF/A </span>
        </div>
    <% } %>
    <% if (!string.IsNullOrWhiteSpace(Model.JsonSignInfo))
       { %>
        <div style="font-size: 12px; background-color: lightblue; padding: 10px; display: inline-block; padding-top: 5px; padding-bottom: 3px">
            <%= Html.Image(Url.Content("~/Content/Images/signed.png")) %>
            <strong>Firmas:</strong>
            <select id="signs" name="signs"></select>
            <a id="seeMore" name="seeMore" onclick="ShowInfoSign($('#signs').find('option:selected').val());" href="#" style="font-size: 12px; vertical-align: super">Ver</a>
            <span id="notValidSignMessage" style="margin-left: 5px; color: red;"></span>
        </div>
    <% } %>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="Annex" runat="server">
     <style type="text/css" media="screen"> 
			html, body	{ height:100%; }
			body { margin:0; padding:0; overflow:auto; }  
            .pdfaMessage{             
               display: inline-grid;               
               margin-right: 10px;
            }
            .pdfaMessage span{
                background-color: lightblue;                
                font-size: 12px;
                padding: 10px;   
                padding-bottom: 7px;                
            }
            .pdfaMessage span img{
                vertical-align: middle;
                padding-right: 8px;
            } 
     </style>
    
    <%if(Model.IsEnabledSigning) {%>
        
        <p><%=Model.StringMetadataSig%></p>

        <div id="botones-firma">
            <button type="submit" onclick="BloquearDocumentoParaFirmar()" ><%=Html.Resource("Core, BlockDocumentToSign")%></button>
        </div>
        <br />

        <div id="main-container-firma"> 

        </div>
        

    <% } else {%>

        <div id="pdf_doc"> 
            
             <% if (Model.Item.MainFile != null && !Guid.Empty.Equals(Model.Item.MainFile.Id))
             { %> 
                    <%
                    string fileName = Model.Item.MainFile.Name.Length > 100 
                    ? Model.Item.MainFile.Name.Substring(0, 100) 
                    : Model.Item.MainFile.Name;
                        fileName = fileName.Replace(" ", "-");
                       fileName = System.Text.RegularExpressions.Regex.Replace(fileName, "[^a-zA-Z0-9_-]", "");
                    %>
                  <iframe src="<%=Url.Action("ViewPdfWithMarkAsDowloaded", "File", new RouteValueDictionary(new{id=fileName, idFile=Model.Item.MainFile.Id, area="Network"}))%>" width="100%" height="750px"></iframe>
           <%} else { %>
                <img src="<%=Url.Content("~/Content/Images/MainfileEmpty.png")%>" style="width:98%" />
          <% }%>
	     	
	    </div>


    <% } %>
     
   
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="MainContent" runat="server">
    <% if(Model.CanChangeDocumentTypeOnHolder)
        {%>
            <%= Html.Hidden("messageToShowOnChangeTypeHolder",Html.Resource("Messages, ChangeTypeForHolder")) %> 
     <% }%>

 <%using (Html.BeginForm("Save", "Documents", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
 {%>

    <%= Html.HiddenFor(x => x.Id) %>

    <%= Html.Hidden("destinationFolder","") %>
    <%= Html.Hidden("currentEnvironmentFolder", Model.Item.Parent == null ? Guid.Empty : Model.Item.Parent.Id)%>
    <%= Html.Hidden("hHoldersId")%>
    <%=Html.Hidden("ids_check",Model.Item.Id)%>

    <% if(Model.CanChangeDocumentTypeOnHolder)
    {%>
        <%= Html.Hidden("changeDocumentTypeFromHolder", true) %>
    <% }else
    { %>
        <%= Html.Hidden("changeDocumentTypeFromHolder", false) %>
    <% } %>

    <%=Html.Hidden("usingDocFree",false)%>
    <%=Html.Hidden("newDocTypeToDocFree",string.Empty)%>

    <%= Html.Hidden("version", Model.Item.VersionLabel)%>
    <%= Html.Hidden("currentFolder", Model.Item.Folder != null ? Model.Item.Folder.Id : Guid.Empty) %>

    <%-- <%= Html.Hidden("fileTempId", Model.FileTempId) %>  --%>      
    <%= Html.Hidden("fileTempName", Model.FileTempName) %>
                
    <%= Html.Hidden("versionSerieId", Model.Item.VersionSerieId) %>
    <%= Html.Hidden("versionLabel", Model.Item.VersionLabel) %>
    <%= Html.Hidden("versionDetail", Model.Item.VersionDetail) %>    
    <%= Html.Hidden("latestVersion", Model.Item.IsActiveVersion) %>  
    <%= Html.Hidden("hSaveAndContinue") %>   
    <%= Html.Hidden("Holder", Model.Holder) %>
    <%= Html.Hidden("caseFolderId", Model.CaseFolderId) %>
    <%= Html.Hidden("caseFolderElementId", Model.CaseFolderElementId) %>
    <%= Html.Hidden("targetCaseFolder")%>
    <%= Html.Hidden("bidirectional")%>
        
    <%= Html.CustomFieldTabsWithComments(Model.Item.EntityType, Model.Item, true)%>
    
        
    <% if (!Model.IsNew())
    { %>
        <% var listActionsAnnexos = Model.RigthTabsActions[0]; %>
        
        <div class="tabs1" style="width: auto"><ul><li><a target="_blank" href="<%= listActionsAnnexos.LinkUrl %>"><%= listActionsAnnexos.LinkName %></a></li></ul></div>
    <%} %>
    
    <% Html.RenderPartial("DocumentEdit"); %>
            
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <% if (Model.CanEditContent)
           { %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action(Model.Item.Parent != null && Model.Item.Parent.GetType() == typeof (CaseFolder) ? "CaseFolderExplore" : "Explore", "Browser", new {Id = Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty}))) %>
        <%= Html.Button("saveContinueButton", Html.Resource("Core, SaveAndContinue"), HtmlButtonType.Submit, string.Format("saveCloseMethod(\'{0}\');$(\"#hSaveAndContinue\").val(\"true\");", Url.Action("ViewAndEditPdf", "Documents", new {Id = Model.Item.Id, ShowMenuOtherDocuments = string.IsNullOrEmpty(Model.DocumentsCodeListToShow) ?  Model.ShowMenuOtherDocuments+"" : "", DocumentsCodes = Model.DocumentsCodeListToShow }))) %>        
        <% } %>
        <%= Html.ActionLink(Html.Resource("Core, Cancel"),"Show","Documents",new {Id=Model.Item.Code, version = Model.Item.VersionLabel}, new {}) %>
        <% if (Model.CancelAction != null)
           {%>
       <%= Html.ActionLink(Model.CancelAction.ActionName, Model.CancelAction.Action,
                                                   Model.CancelAction.RouteValues) %>
    <% } %>
    </div>
<%} %>
    <% if (!string.IsNullOrWhiteSpace(Model.JsonSignInfo))
       { %>
        <div id="signInfoDialog" title="Información de la firma">
            <table style="padding-bottom: 20px;"><tbody>
                <tr><td class="tcolumna1"><strong>Certificado:</strong></td><td class="tcolumna2"><strong id="signSubjectDn"></strong></td></tr>
                <tr><td class="tcolumna1"><strong>Emitido por:</strong></td><td class="tcolumna2"><strong id="signIssuerDn"></strong></td></tr>
                <tr><td class="tcolumna1"><strong>Razón:</strong></td><td class="tcolumna2"><strong id="signReason"></strong></td></tr>
                <tr><td class="tcolumna1"><strong>Firmado el:</strong></td><td class="tcolumna2"><strong id="signDate"></strong></td></tr>
                <tr><td class="tcolumna1"><strong>Estado fecha de firma:</strong></td><td class="tcolumna2"><strong id="signWasValid"></strong></td></tr>
                <tr><td class="tcolumna1"><strong>Estado ahora:</strong></td><td class="tcolumna2"><strong id="signValidNow"></strong></td></tr>
                </tbody></table>
            <div id="certifications"></div>
        </div>
        <div id="signMoreInfoDialog" title="">
            <div style="white-space: pre-wrap" id="signMoreInfo"></div>
        </div>
    <%
       } %>
    <div id="PopupCaseFolderMultipleSelection" title="Seleccione los expedientes a relacionar"></div>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
    <div style="display: none;" id="ajax-indicator"><span>Cargando...</span></div>
</asp:Content>

