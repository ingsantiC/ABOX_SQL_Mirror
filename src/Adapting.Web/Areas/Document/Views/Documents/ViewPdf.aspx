<%@ Import Namespace="Adapting.Document.Models" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ViewFlash.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MasterHead" runat="server">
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
                        function () {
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

       <asp:Content ID="Content2" ContentPlaceHolderID="TitleDocument" runat="server">
       <div style="display: table">
       <h1 style="margin-bottom: 5px">
       <%= Html.Resource("Document, Document") %>: <%= Model.Item == null ? string.Empty : Model.Item.Name %>
        </h1>

         <%= Html.ImageActionLink(Url.Content("~/Content/Images/download.png"), Html.Resource("Core, Download"), "GetFile", "Documents", Html.Resource("Core, Download"), new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel })%>
		 
         <%= Html.ActionLink(Html.Resource("Core, Download"), "GetFile", "Documents", new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel }, new {style="margin-right: 10px;"})%> 
		 
		 <%= Html.ImageActionLink(Url.Content("~/Content/Images/return.png"), Html.Resource("Core, Returntab"), "Show", "Documents", Html.Resource("Core, Returntab"), new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel })%>
		 
         <%= Html.ActionLink(Html.Resource("Core, Returntab"), "Show", "Documents", new { area = "Document", id = Model.Code, version = Model.Item.VersionLabel }, new {style="margin-right: 10px;"})%> 
			
		 <% if (!string.IsNullOrWhiteSpace(Model.ConformanceInfo))
              { %> 
               <div class="pdfaMessage">   
                   <span><img alt="info" src="<%=Url.Content("~/Content/Images/Workflow/CBOX/informes.png") %>" /> El archivo cumple el estándar PDF/A </span>
               </div>      
         <% } %>
         <% if (!string.IsNullOrWhiteSpace(Model.JsonSignInfo))
         { %>
             <div style="font-size: 12px; display: inline; background-color: lightblue; padding: 10px">   
                <%= Html.Image(Url.Content("~/Content/Images/signed.png")) %>
                <strong>Firmas:</strong>
                <select id="signs" name="signs"></select>
                <a id="seeMore" name="seeMore" onclick="ShowInfoSign($('#signs').find('option:selected').val());" href="#" style="font-size: 12px; vertical-align: super">Ver</a>
                <span id="notValidSignMessage" style="margin-left: 5px; color: red;"></span>
             </div>
         <% } %>
    </div>
    <br/>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
     <style type="text/css" media="screen"> 
         html, body	{ height:100%; }
         body { margin:0; padding:0; overflow:auto; }
         #pdf_doc{
                text-align: center;
            }         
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
    
    <div id="pdf_doc">
        <%
            string fileName = Model.Item.MainFile.Name.Length > 100 
            ? Model.Item.MainFile.Name.Substring(0, 100) 
            : Model.Item.MainFile.Name;
             
            fileName = fileName.Replace(" ", "-");
            fileName = System.Text.RegularExpressions.Regex.Replace(fileName, "[^a-zA-Z0-9_-]", "");
        %>
        <iframe  src="<%=Url.Action("ViewPdfWithMarkAsDowloaded", "File", new{ id=fileName , idFile=Model.Item.MainFile.Id,  area="Network"})%>" width="98%" height="750"></iframe>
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


