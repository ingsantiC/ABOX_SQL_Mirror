<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.ToolsViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
   <style type="text/css">
          .ui-progressbar {
            position: relative;
          }
          .progress-label {
            position: absolute;
            left: 45%;
            top: 4px;
            font-weight: bold;
            text-shadow: 1px 1px 0 #fff;
          }
          .progress-label-lost {
            position: absolute;
            left: 45%;
            top: 4px;
            font-weight: bold;
            text-shadow: 1px 1px 0 #fff;
          }
  </style>
<script type="text/javascript">

    $(function () {

        var progressbar = $("#progressbar"),
        progressLabel = $(".progress-label");

        progressbar.progressbar({
            value: false,
            change: function () {
                progressLabel.text(progressbar.progressbar("option", "value") + "/" + progressbar.progressbar("option", "max"));
            }/*,
            complete: function () {
                progressLabel.text("Complete!");
            }*/
        });

        //Barra de progreso para la opcion de reparar contenidos sin permisos
        var progressbarLost = $("#progressbarLost"),
            progressLabelLost = $(".progress-label-lost");

        progressbarLost.progressbar({
            value: false,
            change: function () {
                progressLabelLost.text(progressbarLost.progressbar("option", "value") + "/" + progressbarLost.progressbar("option", "max"));
            }
        });


        function cleanStaticContentsWithoutDocs(newCall) {

            $.post(AppConfig.baseUrl + "Document/Documents/CleanDocuments", { newCall: newCall }, function (result) {
                $("#clean_document_deleted").val(parseInt($("#clean_document_deleted").val()) + result.docDeleted);
                $("#clean_document_errors").val(parseInt($("#clean_document_errors").val()) + result.docError);

                var pg = parseInt($("#clean_document_deleted").val()) + parseInt($("#clean_document_errors").val());
                progressbar.progressbar("option", "value", parseInt(pg));

                var text = "Errores: " + $("#clean_document_errors").val();
                $("#clean_document_result").html(text);
                if (!result.finish) {
                    if ($("#limitDate").datepicker('getDate') == null || ($("#limitDate").datepicker('getDate') > new Date())) {
                        cleanStaticContentsWithoutDocs(false);
                    }
                }
            });
        }

        $("#clean_document_count").click(function (e) {
            $.post(AppConfig.baseUrl + "Document/Documents/DocumentsToCleanCount", function (result) {
                $("#clean_document_count_result").html("<b>" + result + "</b> Inconsistencias encontradas");
                if (parseInt(result) > 0) {
                    $("#clean_document").show();
                    $("#limitDateLabel").show();
                    $("#clean_document_count").hide();
                    $("#clean_document_total").val(result);
                    progressbar.progressbar("option", "max", parseInt(result));
                    progressLabel.text("0/" + progressbar.progressbar("option", "max"));
                    $("#progressbar").show();
                }
            });
        });

        $("#clean_document").click(function (e) {
            if ($("#limitDate").datepicker('getDate') != null && ($("#limitDate").datepicker('getDate') < new Date())) {
                alert("Debe seleccionar una fecha mayor a la actual");
            } else {
                $("#clean_document").hide();
                cleanStaticContentsWithoutDocs(true);
            }            
        });

        $("#rebuild_permission_content").click(function (e) {
            if ($("#RebuildContentId").val() !== "") {
                $("#rebuild_permission_content_count_result").css("color", "");
                $("#rebuild_permission_content_count_result").html("Calculando Trabajo...");

                $.post(AppConfig.baseUrl + "Archivo/Containers/validateXMLRebuildPermission",
                    { id: $("#RebuildContentId").val(), json: true, maxRowsByBatch : $("#MaxRowsByBatch").val() },
                    function (result) {
                        if (result){
                            $("#rebuild_permission_content_count_result").html("Se ha encontrado un trabajo previo relacionado a este contenido. Desea " + 
                                "<a href='#' id='continueRebuild' onclick='RebuildPermission(\"" + $("#RebuildContentId").val() + "\", true, \""+ $("#MaxRowsByBatch").val() +"\")'>Continuar trabajo</a>" + " o " +
                                "<a href='#' id='resetRebuild' onclick='RebuildPermission(\"" + $("#RebuildContentId").val() + "\", false, \""+ $("#MaxRowsByBatch").val() +"\")'>Reiniciar recálculo</a>.");
                        }else{
                            RebuildPermission($("#RebuildContentId").val(), false, $("#MaxRowsByBatch").val());
                        }                        
                });
            }
        });

        $("#lost_permission_count").click(function (e) {
            $("#rebuild_lost_permission_result").html("");
            $("#progressbarLost").hide();

            $.post(AppConfig.baseUrl + "Document/Documents/RebuildContentLostPermissionCount", function (result) {
                
                if (result.length > 0) {
                    var links = [];
                    $(result).each(function (i, val) {
                        var content = JSON.parse(val);
                        if (content.type == "document") {
                            links.push('<a href="/Document/Documents/Show/' + content.id + '" target="_blank">' + content.code + '</a>');
                        }
                        else
                        {
                            if (content.type == "casefolder")
                            {
                                links.push('<a href="/Document/CaseFolders/Show/' + content.id + '" target="_blank">' + content.code + ' </a>');
                            }
                        }
                    });
                    links = links.join(", ");
                    $("#lost_permission_count_result").html("<b>" + result.length + "</b> contenidos encontrados: " + links);
                    $("#rebuild_lost_permission").show();
                    $("#lost_permission_count").hide();
                    progressbarLost.progressbar("option", "max", parseInt(result.length));
                    progressLabelLost.text("0/" + progressbarLost.progressbar("option", "max"));
                    $("#progressbarLost").show();
                }else {
                    $("#lost_permission_count_result").html("<b>" + result.length + "</b> contenidos encontrados");
                }
            });
        });

        $("#rebuild_lost_permission").click(function (e) {
            $.post(AppConfig.baseUrl + "Document/Documents/RebuildContentLostPermission", function (result) {
                var msgError = "";
                if (result.contError > 0) {
                    msgError = "Errores: " + result.contError + "<br>" + result.message;
                }
                $("#rebuild_lost_permission_result").html("Se han reparado <b>" + result.contRebuilded + "</b> contenidos. " + msgError);
                $("#rebuild_lost_permission").hide();
                $("#lost_permission_count").show();
                progressbarLost.progressbar("option", "value", parseInt(result.contRebuilded));
            });
        });

    });
    function RebuildPermission(_id, _continueJob, maxRowsByBatch) {
        if (!_continueJob) {
            $("#rebuild_permission_content_count_result").html("Calculando Trabajo...");
        } else {
            $("#rebuild_permission_content_count_result").html($("#rebuild_permission_content_count_result").text() + ".</br>Recalculando permisos...");
        }
        $.post(AppConfig.baseUrl + "Archivo/Containers/RebuildContentPermission",
            { id: _id, json: true, continueJob: _continueJob, maxRowsByBatch : maxRowsByBatch },
            function (result) {
                if (result == true) {
                    $("#rebuild_permission_content_count_result").html("Se ha completado el trabajo. " + 
                        "<a href='#' id='beginRebuild' onclick='RebuildPermission(\"" + _id + "\", true, \""+ maxRowsByBatch +"\")'>Iniciar Recálculo</a>.");
                } else {
                    $("#rebuild_permission_content_count_result").html(result.text);
                    if (result.text.toLowerCase().includes("error")) $("#rebuild_permission_content_count_result").css("color", "red");
                    if (!result?.completed) RebuildPermission(_id, _continueJob, maxRowsByBatch);
                }
                if (result && result.console) {
                    console.log(result.console);
                    $("#error_message").html("Se encontraron alguna incidencias. Ver la consola del navegador.")
                }
        });
    }

</script>
<input type="hidden" id="clean_document_total" value="0"/>
<input type="hidden" id="clean_document_deleted" value="0"/>
<input type="hidden" id="clean_document_errors" value="0"/>
    <fieldset>
    <legend ><%=Html.Resource("Core, Contents") %></legend>
        <div>
            <table class="grid" style="width: 61%">

                        <tr>
                            <td class="tcolumna1">Reparar contenidos sin permisos:</td>
                            <td class="tcolumna2">
                                <a href="#" id="lost_permission_count">Comprobar<br/></a>
                                <span id="lost_permission_count_result"></span>
                                <br/>
                                <a href="#" id="rebuild_lost_permission" style="display: none;">Reparar</a>
                                <span id="rebuild_lost_permission_result"></span>
                            </td>
                        </tr>

            </table>
        </div>
        <table style="width: 98%">
            <tr>
                <td>
                    <div id="progressbarLost" style="display: none">
                        <div class="progress-label-lost"></div>
                    </div>
                </td>
            </tr>
        </table>
    </fieldset>
    <%if (HttpContext.Current.User.IsInRole(Role.Partner) || HttpContext.Current.User.IsInRole(Role.SuperUser)) { %>
         <fieldset>
         <legend ><%=Html.Resource("Document, Documents") %></legend>
             <div>
                 <div>
                     <table>
                             <tr>    
                                <td class="tcolumna1">Recalcular permisos</td>
                                <td class="tcolumna2">
                                    <span>Id/Código del contenido:</span>
                                    <span style="margin-left: 116px;">Tamaño por lote:</span>
                                    <br/>
                                    <%=Html.TextBox("RebuildContentId", null, new { style="width:220px;" })%>
                                    <input id="MaxRowsByBatch" type="number" name="MaxRowsByBatch" value="200" style="width:82px;border: 1px solid #5574db;padding: 4px;"/>
                                    <a href="#" id="rebuild_permission_content">Ejecutar<br/></a>
                                    <span id="rebuild_permission_content_count_result"></span><br />
                                    <span id="error_message"></span>
                                </td>
                            </tr>
                     </table>
                     <table class="grid" id="grid1">
                         <tr>
                             <td class="tcolumna1">Depurar ficheros</td>
                             <td class="tcolumna2">
                                 <a href="#" id="clean_document_count">Comprobar<br/></a>
                 
                                 <span id="clean_document_count_result"></span>
                                 <br/>
                                 <a href="#" id="clean_document" style="display: none;">Reparar</a>
                                 <span id="clean_document_result"></span>
                             </td>
                         </tr>
                     </table>
                     <table class="grid" id="grid2">
                         <tr id="limitDateLabel" style="display: none">
                             <td class="tcolumna1">Fecha limite para ejecución: </td>
                             <td class="tcolumna2">
                                 <%=Html.DateTimePicker("limitDate")%>
                             </td>
                         </tr>
                     </table>
                 </div>
                 <table style="width: 98%">
                     <tr>
                         <td>
                             <div id="progressbar" style="display: none">
                                <div class="progress-label"></div>
                             </div>
                         </td>
                     </tr>
                 </table>
             </div>
         </fieldset>
    <%}; %>
</asp:Content>


