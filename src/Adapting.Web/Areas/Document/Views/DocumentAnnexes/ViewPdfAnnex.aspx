<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ViewFlash.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentAnnexFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MasterHead" runat="server">
    <% if (!string.IsNullOrWhiteSpace(Model.JsonSignInfo))
       { %>

        <style type="text/css">
            #Cencabezadocontenido {
                margin: 0 -157px 0 157px;
            }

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
</asp:Content>

<asp:Content ID="Content5" ContentPlaceHolderID="TitleDocument" runat="server">
    
    <div>
    <table style="margin-left: 0px;">
        <tr>
            <td>
               <div style="display: flex; align-items: center;">
                  <%if(Model.PreviousAnnex != Guid.Empty){%>
                    <%= Html.ImageActionLink(Url.Content("~/Content/Images/back.png"),Html.Resource("Document, back"),"ViewAndEditDocument","DocumentAnnexes",new { area = "Document", id = Model.PreviousAnnex, itemId = Model.Document.Id }) %>  
                  <%}else{%>
                    <%= Html.Image(Url.Content("~/Content/Images/back-stop.png"),Html.Resource("Document, back")) %>  
                  <% } %>
                  
                     &nbsp;<%= Model.CountPager %>&nbsp;

                   <%if(Model.NextAnnex != Guid.Empty){%>
                    <%= Html.ImageActionLink(Url.Content("~/Content/Images/forward.png"),Html.Resource("Document, forward"),"ViewAndEditDocument","DocumentAnnexes",new { area = "Document", id = Model.NextAnnex, itemId = Model.Document.Id }) %>  
                   <%}else{%>
                    <%= Html.Image(Url.Content("~/Content/Images/forward-stop.png"),Html.Resource("Document, forward")) %>  
                   <% } %>         

                   <h1 style="padding-right: 8px;padding-left: 8px;">
                   <%= Html.Resource("Document, SecondaryAnnex") %>: <%= Model.Item == null ? string.Empty : Model.Item.Name %>
                   <%=Html.ImageActionLink(Url.Content("~/Content/Images/downloadv.png"),"descarga","GetFile","File",string.Format("{0}: {1}",Html.Resource("Core, Download"), Model.Item == null ? string.Empty : Model.Item.Name),new { area = "Network", id = Model.Id, repository = Model.Item.RepositoryName })%>
                   (<%=Model.Item.Size.ParseFileSize()%>)
                   </h1>
               </div>
            </td>
            <td>
                <% if (DocumentSettings.Current.HasDocumentWorkflow && !string.IsNullOrEmpty(Model.Document.WorkflowState))
                    { %>
                <span style="font-size: small;">
                    <strong>
                        <%= Html.Resource("Core, State") %>:
                        <%= Html.Resource("Workflow, " + Model.Document.WorkflowState).SanitizeWorkflow() %>
                    </strong>
                    <%= Html.ParseDate(Model.Document.WorkflowStateDate.ToLocalTime()) %>
                </span>
                <% } %>
            </td>
            <td>
                <%=Html.ImageActionLink(Url.Content("~/Content/Images/cancel.png"), "", "New","DocumentAnnexes",Html.Resource("Core, Cancel"),new{itemId=Model.Document.Code}) %>
            </td>
        </tr>
    </table>
    </div>
    <% if (!string.IsNullOrWhiteSpace(Model.ConformanceInfo))
       { %> 
        <div class="pdfaMessage">   
            <span><img alt="info" src="<%=Url.Content("~/Content/Images/Workflow/CBOX/informes.png") %>" /> El archivo cumple el estándar PDF/A </span>
        </div>      
    <% } %>
    <% if (!string.IsNullOrWhiteSpace(Model.JsonSignInfo))
       { %>
        <div style="font-size: 12px; display: inline; background-color: lightblue;padding: 10px">
            <%= Html.Image(Url.Content("~/Content/Images/signed.png")) %>
            <strong>Firmas:</strong>
            <select id="signs" name="signs"></select>
            <a id="seeMore" name="seeMore" onclick="ShowInfoSign($('#signs').find('option:selected').val());" href="#" style="font-size: 12px; vertical-align: super">Ver</a>
            <span id="notValidSignMessage" style="margin-left: 5px; color: red;"></span>
        </div>
    <% } %>
    <br/>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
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
            #Cencabezadocontenido{
                width: 100%;
            }
            #pdf_doc{
                text-align: center;
            }      
     </style>
     
     <div id="pdf_doc">
         <%
            string fileName = Model.Item.Name.Length > 100 
            ? Model.Item.Name.Substring(0, 100) 
            : Model.Item.Name;
             fileName = fileName.Replace(" ", "-");
            fileName = System.Text.RegularExpressions.Regex.Replace(fileName, "[^a-zA-Z0-9_-]", "");

        %>
	     	<iframe src="<%= Url.Action("ViewPdfWithMarkAsDowloaded", "File",new RouteValueDictionary(new {id=fileName, idFile=Model.Item.Id, area = "Network"})) %>" width="98%" height="750"></iframe>
	 </div>
     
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
</asp:Content>

